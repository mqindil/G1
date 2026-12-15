using System;

namespace GrowingStreet
{
    // Serialized IDs are append-only. A task advances only after the animation or
    // handoff has finished. Closing mid-action replays the last safe checkpoint.
    enum TaskId
    {
        Door, Garden, CleanKit, Pickup, Sort, Pool, Pump, PlantKit, Dig, Place,
        Cover, Fill, Irrigate, Home, Sleep, Visit, Collection, Choose, Travel, Done
    }

    [Serializable]
    sealed class Restoration
    {
        public const int Count = 6;
        public int version = 1, sorted, carried = -1, delivered, choice = -1;
        public TaskId task;
        public int guide;
        // Missing fields in older v1 saves default to false. Old harvest
        // counters alone never reveal the end of the new story.
        public bool harvestedLater, packedLater;
        public bool NurseryResults=>harvestedLater && (Effects&3)==3;
        public bool StreetResults=>packedLater && (Effects&12)==12;
        public bool MarkLaterVisit(bool lunch)
        {
            if(!Complete || (lunch?packedLater:harvestedLater)) return false;
            if(lunch) packedLater=true;
            else harvestedLater=true;
            return true;
        }
        public bool HasGrabber => task >= TaskId.Pickup;
        public bool HasKit => task >= TaskId.Dig;
        public bool TankFull => task >= TaskId.PlantKit && delivered < 4;
        public bool Night => task == TaskId.Home || task == TaskId.Sleep;
        public bool Restored => task >= TaskId.Collection;
        public bool Complete => task == TaskId.Done;
        public int Points => (Restored ? 50 : 0) + delivered * 15;
        public int Effects => (1 << delivered) - 1;
        public int Deposits
        {
            get { int n=0; for(int mask=sorted;mask>0;mask>>=1) n+=mask&1; return n; }
        }
        public bool Available(int item) => item>=0 && item<Count && item!=carried && (sorted & (1<<item))==0;
        public bool InBin(int item) => (sorted & (1<<item))!=0 && item%3>=delivered;
        // Material order: paper, bottle, film, tank. The options swap sides.
        public bool ServiceRoute => task==TaskId.Travel && choice==(delivered&1);

        public bool Valid()
        {
            if(guide<0 || guide>11 || version!=1 || task<TaskId.Door || task>TaskId.Done || sorted<0 || sorted>=1<<Count ||
                delivered<0 || delivered>4 || Complete!=(delivered==4)) return false;
            if(!Complete && (harvestedLater || packedLater)) return false;
            if(task<TaskId.Pickup && sorted!=0 || (task>TaskId.Sort)!=(Deposits==Count)) return false;
            if(task==TaskId.Sort ? carried<0 || carried>=Count || (sorted & (1<<carried))!=0 : carried!=-1) return false;
            if(task<TaskId.Choose && delivered!=0) return false;
            return task==TaskId.Travel ? choice==0 || choice==1 : choice==-1;
        }

        public bool Advance(TaskId expected,int input=-1)
        {
            if(task!=expected || Complete) return false;
            switch(task)
            {
                case TaskId.Door:
                    if(guide>0 && guide<7) return false;
                    if(guide==7) guide=8;
                    task=TaskId.Garden;
                    break;
                case TaskId.Pickup:
                    if(!Available(input)) return false;
                    carried=input;
                    task=TaskId.Sort;
                    break;
                case TaskId.Sort:
                    if(input!=carried%3) return false;
                    sorted|=1<<carried;
                    carried=-1;
                    task=Deposits==Count?TaskId.Pool:TaskId.Pickup;
                    break;
                case TaskId.Choose:
                    if(input<0 || input>1) return false;
                    choice=input;
                    task=TaskId.Travel;
                    break;
                case TaskId.Travel:
                    if(ServiceRoute) delivered++;
                    choice=-1;
                    task=delivered==4?TaskId.Done:TaskId.Choose;
                    break;
                default: task++; break;
            }
            return true;
        }
    }
}

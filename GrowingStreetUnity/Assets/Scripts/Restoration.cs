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
        // Keep all six material slots for v1 saves. In the new route only
        // five are loose litter. The adult deals with the blocked grate.
        public const int Count = 6;
        public bool drainLesson;
        public int LitterCount=>drainLesson?5:Count;
        public bool GreenKey=>drainLesson && task>=TaskId.PlantKit;
        public int version = 1, sorted, carried = -1, delivered, choice = -1;
        public TaskId task;
        public int guide;
        // The new profile starts at the same bedroom position on each attempt.
        // Require a short deliberate walk, not gravity, an idle stick or a blocked push.
        public bool PracticedMove(float input,float distanceFromWake) =>
            task==TaskId.Door && guide==1 && input>.05f && distanceFromWake>=.18f;
        // Append-only v1 extension. No gameplay inventory or score is stored
        // in a film. pendingReview is one-based so old records read as idle.
        public int waterPlan, seen, pendingReview;
        public const int WaterDecision=4;
        public static int Film(int decision)=>decision==WaterDecision?3:decision;
        public bool Watched(int decision)=>(seen & (1<<Film(decision)))!=0;
        public bool CanReplayChoice(int decision)=>pendingReview==0 &&
            (decision==WaterDecision ? task==TaskId.Pump && waterPlan==0 :
                decision>=0 && decision<WaterDecision && task==TaskId.Choose && decision==delivered) &&
            Watched(decision);

        public bool RecordFilm(int decision)
        {
            if(decision<0 || decision>WaterDecision || Watched(decision)) return false;
            bool wrong=decision==WaterDecision ? task==TaskId.Pump && waterPlan==2 :
                task==TaskId.Travel && !ServiceRoute && delivered==decision;
            if(!wrong && pendingReview!=decision+1) return false;
            seen|=1<<Film(decision);
            return true;
        }
        public bool CloseReview(int decision)
        {
            if(pendingReview==0 || pendingReview!=decision+1 || !Watched(decision)) return false;
            pendingReview=0;
            return true;
        }
        public bool ReadyForNextLevel=>Complete && pendingReview==0;
        public int UnlockedStages(int saved)=>ReadyForNextLevel?Math.Max(1,saved):0;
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
        public bool Available(int item) => item>=0 && item<LitterCount && item!=carried && (sorted & (1<<item))==0;
        public bool InBin(int item) => (sorted & (1<<item))!=0 && item%3>=delivered;
        // Material order: paper, bottle, film, tank. The options swap sides.
        // Both water decisions reuse one imaginary prop. The bottle route
        // carries the original sorted tote. These flags never enter the save.
        public bool RiverToken=>task==TaskId.Pump && waterPlan==2 ||
            task==TaskId.Travel && delivered==3 && !ServiceRoute;
        public bool AtRiverBranch=>RiverToken || task==TaskId.Travel && delivered==1 && !ServiceRoute;
        public bool ServiceRoute => task==TaskId.Travel && choice==(delivered&1);

        public bool Valid()
        {
            if(guide<0 || guide>11 || version!=1 || task<TaskId.Door || task>TaskId.Done || sorted<0 || sorted>=1<<LitterCount ||
                delivered<0 || delivered>4 || Complete!=(delivered==4)) return false;
            if(waterPlan<0 || waterPlan>3 || task!=TaskId.Pump && waterPlan!=0 ||
                seen<0 || seen>15 || pendingReview<0 || pendingReview>5) return false;
            if(pendingReview!=0 && (pendingReview==5 ? task!=TaskId.PlantKit :
                (task!=TaskId.Choose && !Complete) || pendingReview!=delivered)) return false;
            if(guide>0 && (guide<=7 && task!=TaskId.Door || guide>=8 && guide<=10 && task!=TaskId.Garden)) return false;
            if(!Complete && (harvestedLater || packedLater)) return false;
            if(task<TaskId.Pickup && sorted!=0 || (task>TaskId.Sort)!=(Deposits==LitterCount)) return false;
            if(task==TaskId.Sort ? carried<0 || carried>=LitterCount || (sorted & (1<<carried))!=0 : carried!=-1) return false;
            if(task<TaskId.Choose && delivered!=0) return false;
            return task==TaskId.Travel ? choice==0 || choice==1 : choice==-1;
        }

        public bool Advance(TaskId expected,int input=-1)
        {
            if(task!=expected || Complete || pendingReview!=0) return false;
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
                    task=Deposits==LitterCount?TaskId.Pool:TaskId.Pickup;
                    break;
                case TaskId.Pump:
                    if(waterPlan==0 && (input==0 || input==1)) waterPlan=input+1;
                    else if(waterPlan==1 && input==2) waterPlan=3;
                    else if(waterPlan==2 && input==4)
                    {
                        seen|=1<<Film(WaterDecision);
                        waterPlan=0;
                    }
                    else if(waterPlan==3 && input==3)
                    {
                        task=TaskId.PlantKit;
                        waterPlan=0;
                        pendingReview=WaterDecision+1;
                    }
                    else return false;
                    break;
                case TaskId.Garden:
                    if(guide>0 && guide<11) return false;
                    task=TaskId.CleanKit;
                    break;
                case TaskId.Choose:
                    if(input<0 || input>1) return false;
                    choice=input;
                    task=TaskId.Travel;
                    break;
                case TaskId.Travel:
                    if(ServiceRoute) pendingReview=++delivered;
                    else seen|=1<<Film(delivered);
                    choice=-1;
                    task=delivered==4?TaskId.Done:TaskId.Choose;
                    break;
                default: task++; break;
            }
            return true;
        }
    }
}

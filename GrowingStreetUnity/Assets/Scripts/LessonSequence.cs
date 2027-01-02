using System;

namespace GrowingStreet
{
    // Session-only activity models. The real harvest and lunch gates stay authoritative.
    sealed class CornerProject
    {
        readonly System.Collections.Generic.List<(string key,string title)> actions=new(24);
        // Named approaches in the existing PatioRoute survey, in world metres.
        public static readonly (float x,float z)[] Stops=
        {
            (-6.20f,-8.70f), // downstairs, facing the dining table
            (-1.55f,-17.13f), // west aisle of the repair bench, separate from the fruit counter
            (-7.90f,-8.59f), // dry floor outside the kitchen counter
            (-3.70f,-9.67f), // dry side facing the rocker on the stair wall
            (-6.76f,-8.28f), // packing shelf beside the open door
            (-8.86f,-9.12f), // far end of the open lounge aisle
            (-11.70f,2.25f), // landward kerb
            (-18.40f,2.25f), // marked crossing exit
            (-18.72f,3.50f), // visiting collection service, beyond the crossing
            (-19.02f,9.14f), // shaded bench beyond the palm
            (-19.46f,-.40f), // behind the Nile rail, existing lookout
            (-19.46f,1.15f), // a second observation angle
            (-3.57f,3.03f), // courtyard side of the seed table
        };
        public int Stop=>Number switch
        {
            3=>0,
            4=>1,
            5=>AtLight?3:2,
            6=>4,
            7=>5,
            8=>Phase<2?6:7,
            9=>8,
            10=>9,
            11=>OtherView?11:10,
            12=>WalkingHome?0:12,
            _=>-1
        };
        public void ResumeFromMeal(bool meal)
        {
            if(meal && Number==2 && !Finished)
            {
                actions.Clear();
                Phase=0;
                Feedback=null;
                Number=3;
                Revision++;
            }
        }

#if (DEVELOPMENT_BUILD && (UNITY_ANDROID || ZAR3A_CAPTURE) && !UNITY_EDITOR) || ZAR3A_STATION_TEST
        internal void DebugStation(int number)
        {
            if(number<3 || number>12) throw new System.ArgumentOutOfRangeException(nameof(number));
            Number=number;
            if(number>6)
            {
                // Same packing choices as a completed C06. No progress or
                // points are awarded and only this test profile is affected.
                slots[0]=0; slots[1]=1; slots[2]=2;
            }
            ExtremeHeat=number==10 && Grade>=5;
            Revision++;
        }
#endif
        public int Number { get; private set; }=2;
        public int Grade { get; private set; }=2;
        public bool Guided=>Grade<=2;
        public int Revision { get; private set; }
        public int Phase { get; private set; }
        public string Feedback { get; private set; }
        public string Result { get; private set; }
        public bool Finished=>Result!=null;
        public bool SoilDone { get; private set; }
        public int Dry { get; private set; }
        public int Overflow { get; private set; }=-1;
        public int Samples=>Grade>=5?3:2;
        int round, sampleBed=-1, sampleDay=-1;
        // The optional exercise cannot water a crop. Once solved, read the
        // real plot stage for the child standing beside it.
        public string BedCondition(int stage)
        {
            if(Number!=2 || !SoilDone || Finished) return null;
            return stage switch { 3=>"Dry soil", 4 or 5=>"Damp soil", _=>null };
        }

        public void Support(int grade)
        {
            if(grade<1 || grade>6 || Finished) return;
            Grade=grade;
            if(!BoxReady && (Number<4 || Number==4 && Phase==0)) Fit=grade%2;
            Revision++;
            if(Number==2) { Dry%=Samples; Overflow=-1; }
        }

        public void StartSoil(int bed,int day)
        {
            if(Number!=2 || Finished || SoilDone) return;
            if(sampleBed==bed && sampleDay==day) return;
            sampleBed=bed;
            sampleDay=day;
            Phase=round=0;
            Feedback=null;
            Overflow=-1;
            Dry=(bed+day)%Samples;
            Revision++;
        }

        public void BedAction((string key,string title) text,bool harvest)
        {
            if(Number!=2 || Finished) return;
            if(actions.Count<40 || harvest) actions.Add(text);
            if(harvest) Result="Take the basket to market";
        }

        public void CopyTo(MissionLedger book)
        {
            if(Finished) book.Present(Number,actions);
        }

        public void Advance()
        {
            if(!Finished) return;
            actions.Clear();
            Result=Feedback=null;
            Phase=0;
            if(Number==12)
            {
                Phase=9; // read-only visit, never a thirteenth station
                Revision++;
                return;
            }
            Number++;
            if(Number==10) ExtremeHeat=Grade>=5;
            Revision++;
        }

        public string Prompt=>Number switch
        {
            2=>SoilDone?"Ready":Phase==0?"Check the soil":"Water the dry soil",
            3=>Phase switch {0=>"Serve one per guest",1=>"Save food",2=>"Sort the peel",_=>"Grandma adds dry leaves"},
            4=>Phase switch {0=>"Check the box",1=>"Match the piece",2=>"Ask for repair",_=>"Try a light load"},
            5=>AtLight?"Switch off":Phase==0?"Find the drip":"Report the leak",
            6=>Phase==0?"Pack your bag":"Carry, write, drink",
            7=>Phase==0?"Move the sign":"Test the sign",
            8=>Phase switch {0=>"Meet Grandpa",1=>"Point the arrow",_=>"Follow the sign"},
            9=>Phase switch {0=>"Compare the air",1=>"Match the bag",_=>"Ask the collector"},
            10=>Phase==0?"Choose a rest spot":Later?"A cooler time":"Drink from your bottle",
            11=>Phase switch {0=>"Watch from the rail",1=>"Watch for movement",_=>"Plant life"},
            12=>Phase switch
            {
                0=>"Choose dry seeds",1=>"Add a label",2=>"Keep some seeds",
                3=>"Set up the stand",4=>"Check the route",5=>"Choose a rest spot",
                6=>GuestReady?"Give to the neighbour":CanLeavePacket?"Leave on the table":"Waiting for the neighbour",7=>"The same envelope!",8=>"A few days later",
                _=>WalkingHome?"Go home":"Another visit"
            },
            _=>null
        };

        // A button belongs to the exact state in which it was painted.
        public void Act(int slot,int revision)
        {
            if(Finished || Visiting || revision!=Revision || slot<0 || slot>7 || Prompt==null) return;
            string line=Prompt;
            Revision++;
            Feedback=null;
            switch(Number)
            {
                case 4: Repair(slot); break;
                case 5: Leak(slot); break;
                case 6: Packing(slot); break;
                case 7: Sign(slot); return;
                case 8: Crossing(slot); break;
                case 9: Air(slot); break;
                case 10: Rest(slot); break;
                case 11: Wildlife(slot); break;
                case 12: Exchange(slot); break;
                case 2: Soil(slot); break;
                case 3: Table(slot); break;
            }
            if(Feedback==null && actions.Count<40) actions.Add((null,line));
        }

        public int Served { get; private set; }
        public int Guests { get; private set; }=2;
        public bool CompostStarted { get; private set; }

        void Table(int slot)
        {
            if(Phase==0)
            {
                if(slot<3)
                {
                    int bit=1<<slot;
                    if((Served&bit)!=0) { Feedback="Ready"; return; }
                    if(slot>=Guests) { Feedback="Keep good food"; return; }
                    Served|=bit;
                    if(Served==(1<<Guests)-1)
                    {
                        if(Grade==6 && Guests==2) Guests++;
                        else Phase=1;
                    }
                    return;
                }
                Feedback="Serve one per guest";
            }
            else if(Phase==1)
            {
                if(slot==3) Phase=2;
                else Feedback="Keep good food";
            }
            else if(Phase==2)
            {
                if(slot==4) Phase=3;
                else Feedback="Sort the peel";
            }
            else if(slot==5)
            {
                CompostStarted=true;
                Result="Compost takes time";
            }
            else Feedback="Dry leaves";
        }

        public bool Spare { get; private set; }
        public bool BoxReady { get; private set; }
        public int Fit { get; private set; }
        public int Rejected { get; private set; }=-1;
        // The box stays at the workshop through inspection and the load test.
        public bool PegSeated=>BoxReady || (Number==4 && Phase>=2);
        public bool PegChecked=>BoxReady || (Number==4 && Phase>=3);
        void Repair(int slot)
        {
            if(Phase==0 && slot==0) Phase=1;
            else if(Phase==1 && slot<2)
            {
                Rejected=slot;
                if(slot!=Fit) { Feedback="It does not fit"; return; }
                Rejected=-1;
                Phase=2;
            }
            else if((Phase==1 || Phase==2) && slot==2)
            {
                Spare=true;
                Rejected=-1;
                Phase=3;
                actions.Add((null,"Use a spare"));
                Feedback="Adult checked";
            }
            else if(Phase==2 && slot==3) Phase=3;
            else if(Phase==3 && slot==4)
            {
                BoxReady=true;
                Result="Box ready";
            }
            else Feedback=Prompt;
        }

        // Reporting schedules adult attention. Neither the report nor the
        // light switch repairs the tap, including on the later visit home.
        public bool Dripping=>Number>=5;
        public const float DripPeriod=2.6f, FallTime=.18f;
        public static (float height,float radius) DripAt(float phase)
        {
            // Three centimetre bead, from the aerator lip to the basin floor.
            float t=Math.Clamp(phase/FallTime,0f,1f);
            float ripple=(phase-FallTime)/.51f;
            return (1.0465f-.1625f*t*t,ripple>=0 && ripple<1?.016f+.092f*ripple:0);
        }

        public bool AtLight { get; private set; }
        public bool Reported { get; private set; }
        public bool LightOff { get; private set; }
        public bool CanReorder=>Number==5 && Phase==0 && !Reported && !LightOff;

        public void OtherRoom()
        {
            if(!CanReorder) return;
            AtLight=!AtLight;
            Revision++;
        }

        void Leak(int slot)
        {
            if(slot==3)
            {
                Reported=LightOff=true;
                actions.Add((null,"Ask for both"));
                Feedback="Reported";
            }
            else if(AtLight && slot==2)
            {
                LightOff=true;
                AtLight=false;
            }
            else if(!AtLight && slot==0 && Phase==0) Phase=1;
            else if(!AtLight && Phase==1 && slot==1)
            {
                Reported=true;
                AtLight=true;
            }
            else { Feedback=AtLight?"Empty room":"Still dripping"; return; }
            if(Reported && LightOff) Result="Reported";
        }

        public bool Borrowed { get; private set; }
        readonly int[] slots={-1,-1,-1};
        public int AtSlot(int position)=>slots[position];
        public bool ExtraPencil(int position)
        {
            if(slots[position]!=1 && slots[position]!=3) return false;
            for(int i=0;i<position;i++) if(slots[i]==1 || slots[i]==3) return true;
            return false;
        }
        public static readonly string[] Items={"Envelope","Pencil","Bottle","Pencil"};
        public bool Packed=>Array.IndexOf(slots,0)>=0 && Array.IndexOf(slots,2)>=0 &&
            (Array.IndexOf(slots,1)>=0 || Array.IndexOf(slots,3)>=0);

        void Packing(int slot)
        {
            if(Phase==0)
            {
                if(slot>1) { Feedback=Prompt; return; }
                Borrowed=slot==1;
                Phase=1;
                actions.Add((null,Borrowed?"Borrow a case":"Use your bag"));
                Feedback="Carry, write, drink";
                return;
            }
            if(slot==7)
            {
                if(!Packed) { Feedback=Array.IndexOf(slots,-1)<0?"Remove a spare":"Carry, write, drink"; return; }
                Result="Ready";
                actions.Add((null,"Check the list"));
                Feedback="Ready";
                return;
            }
            if(slot>=4)
            {
                slots[slot-4]=-1;
                Feedback="Carry, write, drink";
                return;
            }
            int free=Array.IndexOf(slots,-1);
            if(Array.IndexOf(slots,slot)>=0) { Feedback="Check the list"; return; }
            if(free<0) { Feedback="Remove a spare"; return; }
            slots[free]=slot;
            if(Guided && Packed) Feedback="Check the list";
        }

        public bool Evening { get; private set; }
        public bool SignAtWindow { get; private set; }
        public bool Lamp { get; private set; }
        public bool Readable=>Lamp || SignAtWindow && !Evening;
        public bool InvitationReady { get; private set; }
        bool timeSet, compared;
        int testedPositions;
        public void SampleLight(bool evening)
        {
            if(Number!=7 || timeSet) return;
            timeSet=true;
            Evening=evening;
        }

        void Sign(int slot)
        {
            if(slot<2) { SignAtWindow=slot==1; Phase=1; }
            else if(slot==2) Lamp=!Lamp;
            else if(slot==3 && Phase==1)
            {
                testedPositions|=SignAtWindow?2:1;
                if(!Readable) { Feedback="Too dark"; return; }
                // A shaded sign would become unreadable if the child simply
                // switched off the reading lamp. Move it into daylight first.
                if(!Evening && Lamp)
                {
                    Feedback=SignAtWindow?"Switch off":"Move the sign";
                    return;
                }
                if(Grade==4 && testedPositions!=3)
                {
                    Feedback=SignAtWindow?"Shade":"Window";
                    return;
                }
                actions.Add((null,Evening?"Evening":"Daylight"));
                actions.Add((null,Lamp?"Lamp":"Window"));
                if(Grade>=5 && !compared)
                {
                    compared=true;
                    testedPositions=0;
                    Feedback="Omar can read it";
                    Evening=!Evening;
                    Phase=0;
                    Lamp=SignAtWindow=false;
                    return;
                }
                InvitationReady=true;
                Result="Omar can read it";
                actions.Add((null,Result));
            }
            else Feedback="Move the sign";
        }

        public bool WithAdult { get; private set; }
        public bool Assisted { get; private set; }
        public bool SignPlaced { get; private set; }
        public bool Arrived { get; private set; }
        public bool InRange(float x,float y,float z)
        {
            if(Stop<0 || y>.39f || y<-.25f) return false;
            var point=Stops[Stop];
            float dx=x-point.x,dz=z-point.z;
            if(dx*dx+dz*dz>=.74f*.74f) return false;
            if(Number==11 && x< -20.05f) return false;
            // Approach from the east. Preserve the visitor lane and enough clearance to unfold the table.
            if(Number==12 && Stop==12 && dx<-.38f) return false;
            if(Number==8)
                return Math.Abs(z-PatioRoute.CrossZ)<=PatioRoute.HalfCross-.34f &&
                    (Phase<2?x>=PatioRoute.NearCurb+.28f:x<=PatioRoute.FarCurb-.28f);
            return true;
        }

        void Crossing(int slot)
        {
            if(Phase==0 && slot==0)
            {
                WithAdult=true;
                Phase=1;
            }
            else if(Phase==1 && slot is 1 or 2)
            {
                Assisted=slot==2;
                SignPlaced=true;
                Phase=2;
            }
            else if(Phase==2 && slot==3 && WithAdult && SignPlaced)
            {
                Arrived=true;
                Result=Assisted?"Get adult help":"Clear path";
            }
            else Feedback="Steps ahead";
        }

        public bool SeenSmoke { get; private set; }
        public bool SmokePreview { get; private set; }
        public bool PaperWaiting=>Number>=9 && !Collected;
        public bool ForAdult { get; private set; }
        public bool Collected { get; private set; }
        public bool Booked { get; private set; }

        void Air(int slot)
        {
            if(Phase==0 && slot==0)
            {
                SeenSmoke=true;
                SmokePreview=!SmokePreview;
                Feedback=SmokePreview?"Smoke spreads":"Paper";
                return;
            }
            if(Phase==0 && slot==1) { SmokePreview=false; Phase=1; }
            else if(Phase==1 && slot==2) Phase=2;
            else if(Phase==1 && slot==3)
            {
                ForAdult=true;
                Feedback="Ask the collector";
            }
            else if(Phase==2 && (slot==4 || slot==5))
            {
                Collected=slot==4;
                Booked=!Collected;
                Result=Collected?"Paper collected":"Waiting for pickup";
                actions.Add((null,Collected?"Hand it over":"Book collection"));
                actions.Add((null,Result));
                Feedback=Result;
            }
            else Feedback=Prompt;
        }

        public bool Later { get; private set; }
        public bool Shaded { get; private set; }
        public bool ExtremeHeat { get; private set; }
        public bool Rested { get; private set; }
        public float RestTime { get; private set; }

        void Rest(int slot)
        {
            if(Phase==0)
            {
                if(slot==0) { Feedback=ExtremeHeat?"Go later":"Rest in shade"; return; }
                if(slot==1 && ExtremeHeat) { Feedback="Go later"; return; }
                if(slot!=1 && slot!=2) { Feedback=Prompt; return; }
                Later=slot==2;
                Shaded=!Later;
                Phase=1;
                Feedback=Later?"Go later":"Rest in shade";
                return;
            }
            if(slot!=(Later?4:3) || !Packed) { Feedback=Prompt; return; }
            Rested=true;
            Result=Later?"A cooler time":"Rest in shade";
            actions.Add((null,Later?"Go later":"Rest in shade"));
            actions.Add((null,Later?"A cooler time":"Drink from your bottle"));
            Feedback=Result;
        }

        public bool LiveObservation=>Number==11 && Phase>0 && !PictureMode && !Finished;
        public static (float x,float y,float z,float vx,float vz) RiverFlight(float time)
        {
            float a=time*.87f;
            return (-22.98f+1.21f*MathF.Cos(a),1.77f+.246f*MathF.Sin(a*2),
                .36f+2.05f*MathF.Sin(a),-1.21f*.87f*MathF.Sin(a),2.05f*.87f*MathF.Cos(a));
        }

        public bool OtherView { get; private set; }
        public bool PictureMode { get; private set; }
        public bool SawBird { get; private set; }
        public bool SawPlant { get; private set; }
        public float WatchTime { get; private set; }
        public void ChangeView()
        {
            if(Number!=11 || Phase!=0) return;
            OtherView=!OtherView;
            Revision++;
        }

        public void Watch(float elapsed)
        {
            if(Number==10 && Later && Phase==1 && elapsed>0)
                RestTime=Math.Min(1.4f,RestTime+Math.Min(elapsed,.08f));
            if(Number==11 && Phase==1 && elapsed>0)
                WatchTime=Math.Min(2,WatchTime+Math.Min(elapsed,.08f));
        }

        void Wildlife(int slot)
        {
            if(Phase==0 && (slot==0 || slot==1))
            {
                PictureMode=slot==1;
                Phase=1;
                return;
            }
            if(slot==1 && (Phase==1 || Phase==2))
            {
                PictureMode=true;
                Feedback="Picture";
                return;
            }
            if(Phase==1 && slot==2 && (PictureMode || WatchTime>=.65f))
            {
                SawBird=true;
                Phase=2;
            }
            else if(Phase==2 && slot==3) SawPlant=true;
            else { Feedback=Prompt; return; }
            if(SawBird && (SawPlant || Grade==1)) Result="Watch from a distance";
        }

        public int Kept { get; private set; }
        public int Shared { get; private set; }
        public bool CaseStand { get; private set; }
        public bool ReceptionLeft { get; private set; }
        public bool CoolVisit { get; private set; }
        public bool Given { get; private set; }
        public bool GuestReady { get; private set; }
        public bool LeftForPickup { get; private set; }
        float waiting;
        public bool CanLeavePacket=>waiting>=8 && !GuestReady;
        public void ObserveGuest(bool atTable,float playSeconds)
        {
            if(Number!=12 || Phase!=6 || Given || Finished) return;
            bool wasReady=GuestReady, wasFallback=CanLeavePacket;
            GuestReady=atTable;
            if(!atTable && playSeconds>0) waiting+=Math.Min(playSeconds,.25f);
            if(wasReady==GuestReady && wasFallback==CanLeavePacket) return;
            Feedback=null;
            Revision++; // invalidate a tap painted for a different recipient state
        }
        public bool SeedlingVisible=>Number==12 && Given && (Finished || Visiting);
        public bool WalkingHome { get; private set; }
        public bool Visiting=>Number==12 && Phase==9;

        public void Visit(bool home)
        {
            if(!Visiting) return;
            WalkingHome=home;
            Revision++;
        }

        void Exchange(int slot)
        {
            // ProjectTap checks distance and sight. Only an explicit transfer consumes the gift.
            switch(Phase)
            {
                case 0:
                    if(slot!=1) { Feedback="Damp seeds"; return; }
                    break;
                case 1:
                    if(slot!=2) { Feedback="Add a label"; return; }
                    if(Grade<=2) { Kept=Shared=1; Phase=3; return; }
                    break;
                case 2:
                    if(slot!=0 && slot!=1) { Feedback=Prompt; return; }
                    if(slot==0) Kept++; else Shared++;
                    if(Kept+Shared<3) { Feedback=Kept==0?"Keep":Shared==0?"Share":"Ready"; return; }
                    if(Kept==0 || Shared==0)
                    {
                        Feedback=Kept==0?"Keep some seeds":"Share";
                        Kept=Shared=0;
                        return;
                    }
                    actions.Add((null,"Share"));
                    break;
                case 3:
                    if(slot!=0 && slot!=1) { Feedback=Prompt; return; }
                    if(slot==0 && !BoxReady) { Feedback="Borrow a case"; return; }
                    CaseStand=slot==1;
                    actions.Add((null,CaseStand?"Borrow a case":"Box ready"));
                    break;
                case 4:
                    if(slot!=1 && slot!=2) { Feedback="Steps ahead"; return; }
                    ReceptionLeft=slot==2;
                    actions.Add((null,ReceptionLeft?"Get adult help":"Clear path"));
                    break;
                case 5:
                    if(slot!=1 && slot!=2) { Feedback=Prompt; return; }
                    if(slot==1 && ExtremeHeat) { Feedback="Go later"; return; }
                    CoolVisit=slot==2;
                    actions.Add((null,CoolVisit?"A cooler time":"Rest in shade"));
                    break;
                case 6:
                    if(Given || Kept==0 || Shared==0 || !(slot==6 && GuestReady || slot==5 && CanLeavePacket))
                    { Feedback=Prompt; return; }
                    LeftForPickup=slot==5;
                    Given=true;
                    break;
                case 7:
                    if(slot!=7) { Feedback=Prompt; return; }
                    break;
                case 8:
                    if(slot!=7) { Feedback=Prompt; return; }
                    Result="A new corner grows";
                    return;
            }
            Phase++;
        }

        void Soil(int slot)
        {
            if(SoilDone || slot>=Samples) { Feedback="Check again"; return; }
            Overflow=-1;
            if(Phase==0)
            {
                Phase=1;
                Feedback=slot==Dry?"Dry soil":"Damp soil";
                actions.Add((null,"Check the soil"));
                return;
            }
            if(slot!=Dry) { Overflow=slot; Feedback="Too much water"; return; }
            if(++round<(Grade==6?2:1))
            {
                Dry=(Dry+1)%Samples;
                Phase=1;
            }
            else SoilDone=true;
        }
    }

    // An absolute film sample makes pause, replay and the result camera agree.
    static class RiverMotion
    {
        public static (float x,float z,float yaw) Sample(int index,float time)
        {
            float t=time-.039f*index;
            const float start=.34f, duration=.28f, speed=1.31f;
            const float turn=151, radius=speed*duration/(turn*MathF.PI/180);
            float degrees=turn*Math.Clamp((t-start)/duration,0,1);
            float angle=degrees*MathF.PI/180;
            float run=Math.Max(0,t-start-duration);
            float travel=speed*run+1.48f*run*run;
            float x=.26f-.54f*index-radius*(1-MathF.Cos(angle))-travel*MathF.Sin(angle);
            float z=-.97f+.39f*index+speed*Math.Min(t,start)+radius*MathF.Sin(angle)+travel*MathF.Cos(angle);
            return (x,z,-degrees);
        }
    }

    // References to in-engine choreography, never serialized into the save.
    enum Clip
    {
        Gloves, Lift, Sort, Clear, StandBack, Supervise, Sealed,
        Dig, Set, Cover, Fill, Pour, Moist, Reuse, Recycle, Dispose, Separate,
        Sow, Mornings, Pick, Basket, Portion, PackLunch, Reopen, BringTank, Site
    }

    // Independent of the serialized story. Post-restoration practice never adds a task ID.
    enum Practice { Story, Beans, Harvest, Lunch }

    readonly struct LessonStep
    {
        public readonly Clip motion;
        public readonly int item;
        public readonly string label;
        public readonly float duration, fieldOfView;
        public LessonStep(Clip motion,string label,float duration,float fieldOfView=43,int item=-1)
        {
            this.motion=motion;
            this.item=item;
            this.label=label;
            this.duration=duration;
            this.fieldOfView=fieldOfView;
        }
    }

    // The final shot is the expected result. This cursor cannot advance a Restoration.
    sealed class LessonSequence
    {
        public readonly TaskId objective;
        LessonStep[] shots;
        readonly LessonStep[] library;
        public bool Short=>shots!=library;
        public bool CanReview=>Short && Result && Phase>=1 && !Finished;
        public void ReviewAll()
        {
            if(!CanReview) return;
            shots=library;
            Index=0;
            Replay();
        }
        public int Index { get; private set; }
        public float Phase { get; private set; }
        public int Count=>shots.Length;
        public bool Paused { get; private set; }
        public readonly Practice activity;
        public int ShotIndex { get; private set; }
        public float MotionTime { get; private set; }
        public LessonStep Current=>shots[ShotIndex];
        public bool Recapping=>ShotIndex!=Index;
        public bool Result=>Index==Count-1;
        public bool Finished { get; private set; }

        public LessonSequence(TaskId task,Practice practice=Practice.Story,bool brief=false)
        {
            if((task==TaskId.Done)!=(practice!=Practice.Story)) throw new ArgumentException(nameof(practice));
            activity=practice;
            objective=task;
            shots=task switch
            {
                TaskId.Garden=>new LessonStep[]{
                    new(Clip.Gloves,"Gloves on",2.6f),
                    new(Clip.Lift,"Pick up",3.5f,49,0),
                    new(Clip.Sort,"Sort",3.1f,47,0),
                    new(Clip.Lift,"Pick up",3.5f,49,1),
                    new(Clip.Sort,"Sort",3.1f,47,1),
                    new(Clip.Lift,"Pick up",3.5f,49,2),
                    new(Clip.Sort,"Sort",3.1f,47,2),
                    new(Clip.Clear,"Clean ground",1.6f,49)},
                TaskId.Pool=>new LessonStep[]{
                    new(Clip.StandBack,"Stay back",2.3f,51),
                    new(Clip.BringTank,"Bring the tank",4.8f,52),
                    new(Clip.Supervise,"Watch the adult",3.8f,53),
                    new(Clip.Sealed,"Sealed tank",1.7f)},
                TaskId.PlantKit=>new LessonStep[]{
                    new(Clip.Site,"Trowel",2.5f,44),
                    new(Clip.Dig,"Dig",3.2f,42),
                    new(Clip.Set,"Plant the fig",3.1f),
                    new(Clip.Cover,"Cover roots",2.8f),
                    new(Clip.Fill,"Fill at clean tap",3.1f,47),
                    new(Clip.Pour,"Water, then stop",3.6f,46),
                    new(Clip.Moist,"Moist soil",1.9f)},
                TaskId.Fill=>new LessonStep[]{
                    new(Clip.Fill,"Fill at clean tap",3.1f,47),
                    new(Clip.Pour,"Water once",3.6f,46),
                    new(Clip.Moist,"Moist soil",1.9f)},
                TaskId.Collection=>new LessonStep[]{
                    new(Clip.Reuse,"Reuse",3),
                    new(Clip.Recycle,"Recycle",3),
                    new(Clip.Dispose,"Dispose safely",2.6f),
                    new(Clip.Separate,"Keep separate",1.7f)},
                TaskId.Done when activity==Practice.Lunch=>new LessonStep[]{
                    new(Clip.Portion,"Take two",3.1f),
                    new(Clip.PackLunch,"Pack",3.6f),
                    new(Clip.Reopen,"Use again",3.3f)},
                TaskId.Done when activity==Practice.Harvest=>new LessonStep[]{
                    new(Clip.Mornings,"Two mornings",4.6f,43),
                    new(Clip.Pick,"Pick a ripe bean",3.6f,41),
                    new(Clip.Basket,"Collected",2.1f)},
                TaskId.Done=>new LessonStep[]{
                    new(Clip.Dig,"Dig",3.1f),new(Clip.Sow,"Plant a bean",3.1f),
                    new(Clip.Cover,"Cover",3.1f),new(Clip.Fill,"Fill at clean tap",3.2f,47),
                    new(Clip.Pour,"Water once",3.8f),new(Clip.Moist,"Moist soil",2.1f)},
                _=>throw new ArgumentOutOfRangeException(nameof(task))
            };
            library=shots;
            if(brief)
                shots=task switch
                {
                    TaskId.Garden=>new[]{library[0],library[1],library[2]},
                    TaskId.Pool=>new[]{library[0],library[2],library[3]},
                    TaskId.PlantKit=>new[]{library[1],library[2],library[3]},
                    TaskId.Collection=>new[]{library[0],library[1],library[2]},
                    _=>library
                };
        }

        // The manual result step recaps the same clips before holding the outcome.
        // Its progress bar spans the entire recap. A clip has its own local clock.
        const float RecapSeconds=1.24f;
        bool Recap=>Result && !Short && objective!=TaskId.Fill;
        public float Duration=>shots[Index].duration+(Recap?RecapSeconds*Index:0);
        public void TogglePause()
        {
            if(!Finished && Phase<1) Paused=!Paused;
        }
        void Seek(float phase)
        {
            Phase=phase;
            float elapsed=phase*Duration;
            ShotIndex=Recap?Math.Min(Index,(int)(elapsed/RecapSeconds)):Index;
            MotionTime=Recap?Math.Min(1,(elapsed-ShotIndex*RecapSeconds)/
                (Recapping?RecapSeconds:Current.duration)):phase;
            if(Phase>=1) MotionTime=1;
        }
        public void Tick(float seconds)
        {
            if(!Paused && !Finished && seconds>0 && Phase<1) Seek(Math.Min(1,Phase+seconds/Duration));
        }
        public void Previous()
        {
            if(Finished || Index==0) return;
            Index--;
            Replay();
        }
        public void Replay()
        {
            if(Finished) return;
            Paused=false;
            Seek(0);
        }
        public void Next()
        {
            if(Finished || Phase<1) return;
            if(Result) Finished=true;
            else { Index++; Replay(); }
        }
        public bool Ready(TaskId current,Practice currentActivity=Practice.Story) =>
            current==objective && currentActivity==activity && Finished;
    }
}

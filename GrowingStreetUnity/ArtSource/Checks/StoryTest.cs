using System;
using System.Text.Json;
using GrowingStreet;

static class StoryTest
{
    static void Check(bool result,string name) { if(!result) throw new Exception(name); }
    static int Orders(int mask)
    {
        if(mask==63) return 1;
        int paths=0;
        for(int id=0;id<Restoration.Count;id++)
        {
            var state=new Restoration {task=TaskId.Pickup,sorted=mask};
            Check(state.Valid(),"pickup inventory");
            if((mask&(1<<id))!=0)
            {
                Check(!state.Advance(TaskId.Pickup,id),"already sorted");
                continue;
            }
            Check(state.Advance(TaskId.Pickup,id) && state.Valid(),"carry");
            Check(!state.Advance(TaskId.Sort,(id+2)%3) && state.carried==id,"keep on wrong tray");
            Check(state.Advance(TaskId.Sort,id%3) && state.InBin(id) && state.Valid(),"deposit");
            Check((state.task==TaskId.Pool)==(state.Deposits==6),"water unlock");
            paths+=Orders(state.sorted);
        }
        return paths;
    }

    static void RejectInvalidSaves()
    {
        var invalid=new Restoration[]{
            new(){pendingReview=2}, new(){seen=16}, new(){waterPlan=1}, new(){guide=10},
            new(){task=TaskId.Pump,sorted=63,waterPlan=-1}, new(){harvestedLater=true}, new(){packedLater=true}, new(){version=2}, new(){task=(TaskId)99}, new(){task=(TaskId)(-1)},
            new(){task=TaskId.Sort,carried=2,sorted=4}, new(){task=TaskId.Sort,carried=6},
            new(){task=TaskId.Pickup,sorted=63}, new(){task=TaskId.Pickup,sorted=-1},
            new(){task=TaskId.Door,sorted=4}, new(){task=TaskId.Home,sorted=62},
            new(){task=TaskId.Visit,sorted=63,delivered=1},
            new(){task=TaskId.Choose,sorted=63,choice=1},
            new(){task=TaskId.Travel,sorted=63,choice=2},
            new(){task=TaskId.Done,sorted=63,delivered=3},
            new(){task=TaskId.Choose,sorted=63,delivered=4}
        };
        foreach(var item in invalid) Check(!item.Valid(),"invalid save accepted "+item.task);
        Console.WriteLine($"Rejected {invalid.Length} invalid checkpoint states");
    }

    public static void Routes(string file)
    {
        var layouts=JsonSerializer.Deserialize<float[][][][]>(System.IO.File.ReadAllText(file));
        int paths=0,links=0;
        var grid=new PatioRoute();
        foreach(var layout in layouts)
        {
            var fixtures=layout[0];
            var points=layout[1];
            grid.Reset();
            foreach(var box in fixtures) grid.Block(box[0],box[1],box[2],box[3]);
            float Error(int i,float[] at)
            {
                var dx=PatioRoute.X(i)-at[0];
                var dz=PatioRoute.Z(i)-at[1];
                return MathF.Sqrt(dx*dx+dz*dz);
            }
            // Replan from sub-cell positions, including a brief wait on the
            // near sidewalk. This is a planar steering test, not Unity physics.
            var observer=Array.Find(points,p=>Math.Abs(p[0]-.16f)<.01f && Math.Abs(p[1]-3.79f)<.01f);
            var quay=Array.Find(points,p=>p[0]<-19);
            Check(observer!=null && quay!=null,"Missing decision endpoints");
            // Sample the actual companion steering in both directions.
            foreach(int hz in new[]{24,30,60,90,120})
            {
                float x=-4.5f,z=-1.7f;
                void Escort(float gx,float gz)
                {
                    grid.Plan(gx,gz);
                    int delay=0;
                    for(int i=0;i<hz*28;i++)
                    {
                        if(MathF.Sqrt((x-gx)*(x-gx)+(z-gz)*(z-gz))<.085f) return;
                        bool wait=x>=PatioRoute.NearCurb && x<PatioRoute.NearCurb+.2f && delay++<hz;
                        grid.CompanionStep(x,z,gx,gz,1f/hz,!wait,out float dx,out float dz);
                        x+=dx; z+=dz;
                        if(wait) Check(x>=PatioRoute.NearCurb,"companion crossed during wait");
                        if(x<PatioRoute.NearCurb && x>PatioRoute.FarCurb)
                            Check(Math.Abs(z-PatioRoute.CrossZ)<.91f,"companion left zebra");
                        foreach(var f in fixtures)
                        {
                            float u=Math.Max(0,Math.Abs(x-f[0])-f[2]);
                            float v=Math.Max(0,Math.Abs(z-f[1])-f[3]);
                            Check(u*u+v*v>.299f*.299f,$"companion cuts {f[0]},{f[1]} at {x},{z}");
                        }
                    }
                    throw new Exception($"companion stalled at {x},{z} for {gx},{gz}");
                }
                Escort(PatioRoute.WaitX,PatioRoute.WaitZ);
                Escort(PatioRoute.QuayX,PatioRoute.QuayZ);
                Escort(-4.5f,-1.7f);
                if(Array.Exists(fixtures,f=>Math.Abs(f[0]+4.62f)<.001f && Math.Abs(f[1]-3.03f)<.001f))
                {
                    x=9.14f; z=5.85f;
                    Escort(-5.36f,3.27f);
                    Escort(-5.36f,2.79f);
                    x=8.84f; z=-5.12f;
                    Escort(-5.36f,2.79f);
                }
            }
            grid.Plan(quay[0],quay[1]);
            foreach(int hz in new[]{24,30,60,90,120})
            {
                float x=observer[0],z=observer[1];
                int wait=0;
                for(int frame=0;;frame++)
                {
                    int at=grid.Start(x,z);
                    Check(frame<hz*38 && at>=0,$"Stalled at {x},{z}");
                    int next=grid.FirstTurn(at,x,z);
                    float dx=(grid.Next(at)==at?quay[0]:PatioRoute.X(next))-x;
                    float dz=(grid.Next(at)==at?quay[1]:PatioRoute.Z(next))-z;
                    float distance=MathF.Sqrt(dx*dx+dz*dz);
                    float scale=MathF.Min(1.9f,.67f/MathF.Max(.001f,distance))*2.12f/hz;
                    dx*=scale; dz*=scale;
                    if(x+dx<PatioRoute.NearCurb && wait<hz) wait++;
                    PatioRoute.Crossing(x,z,ref dx,ref dz,wait>=hz);
                    x+=dx; z+=dz;
                    foreach(var f in fixtures)
                    {
                        float u=Math.Max(0,Math.Abs(x-f[0])-f[2]);
                        float v=Math.Max(0,Math.Abs(z-f[1])-f[3]);
                        Check(u*u+v*v>GardenReach.ControllerRadius*GardenReach.ControllerRadius,
                            $"Steering cuts {f[0]},{f[1]} at {x},{z} ({hz} Hz)");
                    }
                    if(Math.Abs(x-quay[0])<.12f && Math.Abs(z-quay[1])<.12f) break;
                }
                Check(wait==hz,"Skipped traffic hold");
            }
            foreach(var to in points)
            {
                grid.Plan(to[0],to[1]);
                foreach(var from in points)
                {
                    if(from==to) continue;
                    int i=grid.Start(from[0],from[1]);
                    Check(i>=0 && Error(i,from)<.32f,$"No local route from {from[0]},{from[1]} to {to[0]},{to[1]}");
                    int hops=0;
                    for(int a=i;grid.Next(a)!=a;)
                    {
                        int b=grid.Straight(a);
                        Check(b>=0 && a!=b && ++hops<256,"Broken line of sight");
                        for(int sample=0;sample<=32;sample++)
                        {
                            float t=sample/32f;
                            float px=PatioRoute.X(a)*(1-t)+PatioRoute.X(b)*t;
                            float pz=PatioRoute.Z(a)*(1-t)+PatioRoute.Z(b)*t;
                            if(px<PatioRoute.NearCurb && px>PatioRoute.FarCurb)
                                Check(Math.Abs(pz-PatioRoute.CrossZ)<.91f,"Shortcut left crossing");
                            foreach(var f in fixtures)
                            {
                                float u=Math.Max(0,Math.Abs(px-f[0])-f[2]);
                                float v=Math.Max(0,Math.Abs(pz-f[1])-f[3]);
                                if(u*u+v*v<=GardenReach.ControllerRadius*GardenReach.ControllerRadius)
                                    throw new Exception($"Shortcut {px},{pz} cuts {f[0]},{f[1]} from {PatioRoute.X(a)},{PatioRoute.Z(a)} to {PatioRoute.X(b)},{PatioRoute.Z(b)}");
                            }
                        }
                        a=b;
                    }
                    bool crossed=false,west=false,zebra=false;
                    for(int length=0;;length++)
                    {
                        int next=grid.Next(i);
                        Check(next>=0 && length<1024,"Broken survey or loop");
                        if(next==i) break;
                        float x=PatioRoute.X(i),z=PatioRoute.Z(i);
                        float dx=PatioRoute.X(next)-x,dz=PatioRoute.Z(next)-z;
                        Check(Math.Abs(dx)<=.25f && Math.Abs(dz)<=.25f,"GPS jump");
                        if(Math.Abs(z-PatioRoute.MarketGateZ)<.16f && Math.Abs(x)<.65f) crossed=true;
                        if(Math.Abs(x+10.82f)<.16f && Math.Abs(z-PatioRoute.GateZ)<.64f) west=true;
                        if(x<PatioRoute.NearCurb && x>PatioRoute.FarCurb)
                        {
                            Check(Math.Abs(z-PatioRoute.CrossZ)<=PatioRoute.HalfCross-.34f,"Exited zebra into traffic");
                            if(Math.Abs(x+15)<.13f) zebra=true;
                        }
                        foreach(var f in fixtures)
                        {
                            float u=Math.Max(0,Math.Abs(x+dx*.5f-f[0])-f[2]);
                            float v=Math.Max(0,Math.Abs(z+dz*.5f-f[1])-f[3]);
                            Check(u*u+v*v>GardenReach.ControllerRadius*GardenReach.ControllerRadius,
                                "Controller intersects fixture between cells");
                        }
                        i=next;
                        links++;
                    }
                    Check(Error(i,to)<.32f,$"Unreachable endpoint {to[0]},{to[1]}");
                    if(Math.Min(from[0],to[0])<-18.6f && Math.Max(from[0],to[0])>-10.3f)
                        Check(west && zebra,"Bypassed west gate or zebra");
                    if(from[1]>PatioRoute.MarketGateZ && to[1]<-13) Check(crossed,$"Route bypassed market gate {from[0]},{from[1]} to {to[0]},{to[1]}");
                    paths++;
                }
            }
        }
        foreach(int side in new[]{1,-1})
        foreach(int rate in new[]{24,30,60,90,120})
        {
            float x=side==1?-18:-12, z=PatioRoute.CrossZ;
            for(int frame=0;frame<rate*3;frame++)
            {
                float dx=side*3.22f/rate,dz=frame>=rate?1.1f/rate:0;
                PatioRoute.Crossing(x,z,ref dx,ref dz,frame>=rate);
                x+=dx; z+=dz;
                if(x<PatioRoute.NearCurb && x>PatioRoute.FarCurb)
                    Check(frame>=rate && Math.Abs(z-PatioRoute.CrossZ)<.901f,"Unsafe crossing");
            }
            Check(side>0?x>PatioRoute.NearCurb:x<PatioRoute.FarCurb,"Failed to cross");
        }
        int extra=CornerProject.Stops.Length;
        Check(layouts.Length==8 && paths==4*(29+extra)*(28+extra)+4*(26+extra)*(25+extra),
            "Incomplete reachability matrix");
        Console.WriteLine($"PatioRoute passed {paths} directed trips, {links} checked links, {layouts.Length*5} observer-to-quay traces including traffic holds, both trolley locations with and without crop beds and the C12 table");
    }

    static void PlaybackTests()
    {
        int disposed=0;
        System.Collections.IEnumerator Frames(bool fail)
        {
            try
            {
                yield return null;
                if(fail) throw new InvalidOperationException("Injected film fault");
                while(true) yield return null;
            }
            finally { disposed++; }
        }
        System.Collections.IEnumerator Outer(bool fail)
        {
            try { yield return Frames(fail); }
            finally { disposed++; }
        }
        for(int mode=0;mode<3;mode++)
        {
            var run=new DecisionPlayback(Outer(mode==1));
            Check(run.Next(.01f,false,out _),"start nested film");
            if(mode==0)
                for(int i=0;i<900;i++) Check(run.Next(.1f,true,out _),"unlimited comparison wait");
            else
            {
                bool caught=false;
                try { for(int i=0;i<460;i++) run.Next(.1f,false,out _); }
                catch(InvalidOperationException ex) when(mode==1 && ex.Message=="Injected film fault") { caught=true; }
                catch(TimeoutException) when(mode==2) { caught=true; }
                Check(caught,"fault and timeout recovery");
            }
            run.Dispose();
            run.Dispose();
            Check(disposed==2*(mode+1) && !run.Next(0,true,out _),"cancel closes each iterator once");
        }
        System.Collections.IEnumerator BrokenCleanup()
        {
            try { yield return null; }
            finally { throw new InvalidOperationException("cleanup"); }
        }
        bool restored=false;
        System.Collections.IEnumerator Host()
        {
            try { yield return BrokenCleanup(); }
            finally { restored=true; }
        }
        var broken=new DecisionPlayback(Host());
        broken.Next(.01f,false,out _);
        try { broken.Dispose(); }
        catch(InvalidOperationException e) when(e.Message=="cleanup") { }
        Check(restored && !broken.Next(0,true,out _),"restore even after nested cleanup failure");
        Console.WriteLine("Nested playback passed cancel, 90 s choice, exception, watchdog and double disposal");
    }

    public static void Run()
    {
        StationTest.Corner();
        PlaybackTests();
        foreach(float w in new[]{128f,240f,432f})
        foreach(float x in new[]{-60f,0,87f})
        foreach(float y in new[]{-72f,0,71f})
        for(int i=0;i<360;i++)
        {
            float dx=900*MathF.Cos(i*MathF.PI/180),dy=900*MathF.Sin(i*MathF.PI/180);
            float t=StreetNavigation.EdgeFraction(x,y,dx,dy,w,108);
            float edgeX=Math.Abs(x+t*dx),edgeY=Math.Abs(y+t*dy);
            Check(t>0 && t<1 && edgeX<=w+.001f && edgeY<=108.001f &&
                (Math.Abs(edgeX-w)<.001f || Math.Abs(edgeY-108)<.001f),"clipped route changed bearing");
        }
        Check(StreetNavigation.EdgeFraction(0,0,0,0,1,1)==1 &&
            StreetNavigation.EdgeFraction(.5f,.5f,-1,-1,1,1)==1,"inside radar");
        Console.WriteLine("9720 edge bearings and interior segments passed");
        var review=new ReviewInput();
        Check(review.AllowsButtons(false,false) && review.AllowsButtons(true,true)
            && !review.AllowsButtons(true,false) && !review.Release(false),"motion input lock");
        for(int id=0;id<=4;id++)
        {
            foreach(bool replay in new[]{true,true,false})
            {
                review.Open(id);
                Check(review.AllowsButtons(true,false) && review.Decision==id,"comparison input while busy");
                Check(review.RefreshPictures(false) && !review.RefreshPictures(true) &&
                    review.RefreshPictures(false) && !review.RefreshPictures(false) &&
                    review.Waiting && review.Decision==id,"bounded picture repair while waiting");
                Check(review.Release(replay) && !review.Release(!replay) && review.Replay==replay &&
                    !review.AllowsButtons(true,false) && !review.RefreshPictures(false),"single touch wins");
                review.Reset();
                Check(review.Decision==-1 && !review.Waiting && !review.Replay,"review closes");
            }
        }
        Console.WriteLine("5 busy comparisons passed replay twice, continue, duplicate releases and reset");
        Check(Orders(0)==720,"all orderings");
        RejectInvalidSaves();
        for(int i=0;i<5;i++)
        {
            for(int tap=0;tap<5;tap++)
            {
                Check(StreetNavigation.Preview(i,tap,tap,1,1,24,false,false)==tap,"tap");
                Check(StreetNavigation.Opens(i,tap,tap,false,false)==(i==tap),"confirm selected only");
                Check(!StreetNavigation.Opens(i,i,tap,true,false),"drag must not open");
                Check(!StreetNavigation.Opens(i,tap,i,false,true),"cancel must not open");
                Check(!StreetNavigation.Opens(i,-1,tap,false,false),"gap must not open");
            }
            Check(StreetNavigation.Preview(i,1,0,-90,5,24,true,false)==(i+1)%5,"swipe left");
            Check(StreetNavigation.Preview(i,0,1,90,-8,24,true,false)==(i+4)%5,"swipe right");
            Check(StreetNavigation.Preview(i,1,2,80,95,24,true,false)==i,"diagonal");
            Check(StreetNavigation.Preview(i,1,1,1,1,24,true,false)==i,"drag back");
            Check(StreetNavigation.Preview(i,1,2,80,1,24,true,true)==i,"cancel");
            Check(StreetNavigation.Preview(i,-1,-1,2,2,24,false,false)==i,"gap");
        }
        var focus=new GardenFocus();
        var beds=new[]{1,3,2};
        for(int site=0;site<4;site++)
        {
            focus.Select(site);
            for(int other=0;other<4;other++)
            {
                focus.Nearby=other;
                Check(focus.Destination(beds,1,true)==site,"walking changed destination");
                Check(focus.Destination(beds,0,true)==(site==1?3:site),"clean water diversion");
            }
        }
        Console.WriteLine("155 carousel assertions, 16 pinned/nearby pairs and water diversion passed");
        foreach(var task in new[]{TaskId.Garden,TaskId.Pool,TaskId.PlantKit,TaskId.Fill,TaskId.Collection})
        {
            foreach(bool expand in new[]{false,true})
            {
                var lesson=new LessonSequence(task,brief:true);
                float seconds=0;
                Check(lesson.Count<=3,"short lesson shot limit");
                for(int i=0;i<lesson.Count;i++)
                {
                    seconds+=lesson.Duration;
                    lesson.Tick(20);
                    Check(!lesson.Recapping && lesson.MotionTime==1,"unexpected recap");
                    if(!lesson.Result) lesson.Next();
                }
                Check(seconds<=12,"short lesson duration");
                if(expand && lesson.CanReview)
                {
                    lesson.ReviewAll();
                    Check(lesson.Index==0 && !lesson.Short && !lesson.Finished,"optional review");
                    for(int i=0;i<lesson.Count;i++){ lesson.Tick(20); lesson.Next(); }
                }
                else lesson.Next();
                Check(lesson.Ready(task),"return to the actual objective");
            }
        }
        Console.WriteLine("Five short lessons and optional full reviews passed");
        int clips=0;
        foreach(var sequence in new[]{new LessonSequence(TaskId.Garden),new LessonSequence(TaskId.Pool),
            new LessonSequence(TaskId.PlantKit),new LessonSequence(TaskId.Collection),
            new LessonSequence(TaskId.Done,Practice.Beans),new LessonSequence(TaskId.Done,Practice.Harvest),
            new LessonSequence(TaskId.Done,Practice.Lunch)})
        {
            var task=sequence.objective;
            for(int i=0;i<sequence.Count;i++)
            {
                Check(i==sequence.Index && sequence.Phase==0,"step reset");
                if(task==TaskId.Garden && i>0 && i<7)
                    Check(sequence.Current.item==(i-1)/2 && sequence.Current.motion==(i%2==1?Clip.Lift:Clip.Sort),"category and action order");
                sequence.Tick(sequence.Duration*.5f);
                sequence.TogglePause();
                float phase=sequence.Phase, motion=sequence.MotionTime;
                sequence.Tick(42);
                Check(sequence.Phase==phase && sequence.MotionTime==motion && sequence.Paused,"pause drift");
                sequence.TogglePause();
                sequence.Next();
                Check(sequence.Index==i && !sequence.Finished,"early skip");
                sequence.Replay();
                Check(sequence.Phase==0,"replay");
                if(i>0)
                {
                    sequence.Previous();
                    Check(sequence.Index==i-1,"back");
                    sequence.Tick(20);
                    sequence.Next();
                }
                Check(sequence.Index==i && sequence.Result==(i==sequence.Count-1),"result position");
                if(sequence.Result)
                {
                    for(int shot=0;shot<i;shot++)
                    {
                        Check(sequence.ShotIndex==shot && sequence.Recapping,"recap order");
                        while(sequence.ShotIndex==shot && sequence.Phase<1) sequence.Tick(.1f);
                    }
                }
                sequence.Tick(20);
                Check(sequence.ShotIndex==i && sequence.MotionTime==1 && !sequence.Recapping,"final frame");
                sequence.Next();
                clips++;
            }
            Check(sequence.Ready(task,sequence.activity) && !sequence.Ready(TaskId.Door,sequence.activity),"objective binding");
            foreach(Practice kind in Enum.GetValues<Practice>())
                Check(sequence.Ready(task,kind)==(kind==sequence.activity),"wrong practice activity");
        }
        Check(clips==35,"lesson coverage");
        Console.WriteLine("7 lessons and 35 clips passed pause, recap, replay, back, early skip and result checks");
        var save=new JsonSerializerOptions{IncludeFields=true};
        var intro=new Restoration {guide=1};
        Check(!intro.PracticedMove(0,.9f) && !intro.PracticedMove(.7f,0) &&
              !intro.PracticedMove(.8f,.17f) && !new Restoration().PracticedMove(1,.5f),"deliberate movement only");
        foreach(int hz in new[]{24,30,60,90,120})
        {
            float walked=0;
            for(int frame=0;frame<hz && intro.guide==1;frame++)
            {
                walked+=.32f/hz;
                if(intro.PracticedMove(.42f,walked)) intro.guide++;
            }
            Check(intro.guide==2 && walked>=.18f && walked<.20f && !intro.PracticedMove(1,.4f),"first walk once");
            intro.guide=1;
        }
        Console.WriteLine("First-walk threshold passed at five rates, including blocked and idle input");
        for(int i=1;i<7;i++)
        {
            intro.guide=i;
            Check(!intro.Advance(TaskId.Door),"intro bypass");
        }
        intro.guide=7;
        Check(intro.Advance(TaskId.Door) && intro.guide==8,"family intro");
        intro=JsonSerializer.Deserialize<Restoration>(JsonSerializer.Serialize(intro,save),save);
        Check(intro.Valid() && intro.guide==8,"resume guide");
        intro.guide=12;
        Check(!intro.Valid(),"guide bounds");
        Console.WriteLine("New and legacy introductions, family checkpoint and guide bounds passed");
        foreach(bool wrong in new[]{true,false})
        {
            var water=new Restoration{task=TaskId.Pump,sorted=63};
            Check(!water.Advance(TaskId.Pump,3),"no child operation");
            if(wrong)
            {
                Check(water.Advance(TaskId.Pump,1) && water.RiverToken && water.AtRiverBranch &&
                    JsonSerializer.Deserialize<Restoration>(JsonSerializer.Serialize(water,save),save).RiverToken &&
                    !water.Advance(TaskId.Pump,3) &&
                    water.Advance(TaskId.Pump,4) && water.waterPlan==0 && !water.RiverToken && water.sorted==63,"return to water checkpoint");
            }
            Check(water.CanReplayChoice(4)==wrong && !water.CanReplayChoice(3) && water.Points==0,
                "only watched water can replay from the pump decision");
            Check(water.Advance(TaskId.Pump,0) && water.Advance(TaskId.Pump,2) &&
                  water.Advance(TaskId.Pump,3) && water.Valid() && water.TankFull,"adult only");
            Check(!water.RecordFilm(0),"wrong lesson mark");
            if(!wrong) Check(!water.CloseReview(4) && water.RecordFilm(4),"require water viewing");
            Check(water.Watched(4) && water.CloseReview(4) && water.Watched(3),"shared water film");
            for(int k=0;k<4;k++)
            {
                var test=new Restoration{task=TaskId.Choose,sorted=63,delivered=k};
                if(wrong)
                {
                    Check(test.Advance(TaskId.Choose,1-k%2) && test.AtRiverBranch==(k==1 || k==3) &&
                        test.RiverToken==(k==3) && test.Advance(TaskId.Travel) && !test.AtRiverBranch &&
                        test.delivered==k && test.Watched(k) && (k==3?test.TankFull:test.InBin(k)),"restore failed delivery");
                }
                Check(test.CanReplayChoice(k)==wrong && !test.CanReplayChoice(4) &&
                    !test.CanReplayChoice(-1) && !test.CanReplayChoice(5),"replay only at matching choice");
                Check(test.Advance(TaskId.Choose,k%2) && !test.AtRiverBranch && test.Points==50+15*k && test.Advance(TaskId.Travel),"real service");
                test=JsonSerializer.Deserialize<Restoration>(JsonSerializer.Serialize(test,save),save);
                Check(test.Valid() && !test.CanReplayChoice(k) && test.Watched(k)==wrong && test.pendingReview==k+1 &&
                    !test.Advance(TaskId.Choose,1) && !test.CloseReview(4) && !test.ReadyForNextLevel,"resume interrupted film");
                if(!wrong) Check(!test.CloseReview(k) && test.RecordFilm(k),"require first view");
                test=JsonSerializer.Deserialize<Restoration>(JsonSerializer.Serialize(test,save),save);
                Check(test.UnlockedStages(3)==0,"saved count bypassed comparison");
                Check(!test.RecordFilm(k) && test.pendingReview==k+1 && test.Watched(k),"resume after movie");
                Check(test.CloseReview(k) && !test.CloseReview(k) && test.Points==65+15*k &&
                    test.Watched(k) && test.Valid() && test.ReadyForNextLevel==(k==3),"exactly one reward");
                Check(test.UnlockedStages(0)==(k==3?1:0) && test.UnlockedStages(3)==(k==3?3:0),
                    "finished stages were lost or released early");
            }
        }
        Console.WriteLine("Five decisions, both first choices, interrupted reviews, shared film and no duplicate awards passed");
        var s=new Restoration();
        void Do(TaskId task,int value=-1)
        {
            Check(s.Advance(task,value),"transition "+task);
            s=JsonSerializer.Deserialize<Restoration>(JsonSerializer.Serialize(s,save),save);
            Check(s.Valid(),"reload "+s.task);
        }
        Check(!s.Advance(TaskId.Sleep),"skip");
        Do(TaskId.Door); Do(TaskId.Garden); Do(TaskId.CleanKit);
        foreach(int i in new[]{3,1,5,2,4,0})
        {
            Do(TaskId.Pickup,i);
            Check(!s.Advance(TaskId.Sort,(i+1)%3),"mixed");
            Do(TaskId.Sort,i%3);
            Check(!s.Advance(TaskId.Pickup,i),"duplicate pickup");
        }
        for(TaskId t=TaskId.Pool;t<=TaskId.Collection;t++)
        {
            Check(!s.MarkLaterVisit(true) && !s.MarkLaterVisit(false),"premature result");
            Check(!s.TankFull || t>=TaskId.PlantKit,"water");
            Check(s.Points==(t==TaskId.Collection?50:0),"early points");
            if(t==TaskId.Pump)
            {
                Do(t,0); Do(t,2); Do(t,3);
                Check(s.RecordFilm(4) && s.CloseReview(4),"water review");
            }
            else Do(t);
        }
        for(int i=0;i<4;i++)
        {
            for(int k=0;k<3;k++)
            {
                Do(TaskId.Choose,1-i%2);
                Check(!s.ServiceRoute,"choice");
                Do(TaskId.Travel);
                Check(s.delivered==i && s.Points==50+15*i && s.TankFull && !s.Complete,"retry");
            }
            Do(TaskId.Choose,i%2);
            Check(s.ServiceRoute && s.delivered==i,"handoff required");
            Do(TaskId.Travel);
            Check(!s.Advance(TaskId.Travel),"duplicate reward");
            Check(s.CloseReview(i),"service review");
        }
        Check(s.Complete && s.Effects==15 && !s.TankFull && s.Points==110,"completion");
        Check(!s.NurseryResults && !s.StreetResults,"delayed results");
        Check(s.MarkLaterVisit(false) && s.NurseryResults && !s.StreetResults,"after harvest");
        Check(!s.MarkLaterVisit(false) && s.MarkLaterVisit(true),"after lunch");
        s=JsonSerializer.Deserialize<Restoration>(JsonSerializer.Serialize(s,save),save);
        Check(s.Valid() && s.NurseryResults && s.StreetResults && s.Points==110,"retained results");
        Check(!s.MarkLaterVisit(true),"duplicate lunch");
        var old=JsonSerializer.Deserialize<Restoration>(
            "{\"version\":1,\"task\":19,\"carried\":-1,\"choice\":-1,\"sorted\":63,\"delivered\":4}",save);
        Check(old.Valid() && old.Complete && !old.NurseryResults && !old.StreetResults,"v1 upgrade");
        Check(old.MarkLaterVisit(true) && !old.NurseryResults && old.StreetResults,"old profile visits lunch first");
        Console.WriteLine("Delayed nursery and street results pass both orders and old v1 load");
        foreach(int fps in new[]{24,30,60,90,120})
        {
            float distance=1.31f;
            for(int frame=0;frame<(int)(.38f*fps);frame++)
                distance-=GardenReach.ApproachSpeed(distance,false,.65f)/fps;
            Check(distance>=.65f && distance<=.815f,"desk approach "+fps);
        }
        var route=new PatioRoute();
        route.Block(0,0,2,.3f);
        Check(route.Plan(0,3),"initial route");
        route.Reset();
        route.Block(0,0,2,.3f);
        Check(!route.Plan(0,3),"reuse identical field");
        int a=route.Start(0,-3),hops=0;
        Check(a>=0,"route");
        for(;route.Next(a)!=a;a=route.Next(a))
        {
            Check(++hops<80,"loop");
            Check(Math.Abs(PatioRoute.X(a))>2.3f || Math.Abs(PatioRoute.Z(a))>.6f,"blocked");
        }
        Check(PatioRoute.Z(a)==3,"target");
        Check(route.Plan(0,4),"new goal");
        route.Reset();
        route.Block(0,0,12,.6f);
        Check(route.Plan(0,4) && route.Start(0,-3)<0,"blocked path");
        route.Reset();
        Check(route.Plan(0,4) && route.Start(0,-3)>=0,"reopen route");
        Console.WriteLine("Story: 720 pickup orders, 6 deposits, 12 retries, 4 handoffs, 110 points, save round trips and obstacle detour passed");
    }
}

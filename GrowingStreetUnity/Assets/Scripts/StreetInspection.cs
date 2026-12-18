#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        public enum Inspection
        {
            Off, LobbyPlay, LobbyMap, LobbyInventory, LobbyProgress, LobbyChallenge,
            Bedroom, Staircase, Hall, Arrival, CleaningDemo, Cleaning, Sorting, PumpDemo,
            PlantingDemo, Dig, Fill, Water, WasteDemo, Resume, BeanDemo, HarvestDemo, FullMap, FullInventory, LocalReady, Kitchen, LobbyProfile, LobbyBack, LunchDemo, StairRun, PatioRun, GripView, Onboarding, BrothersBalcony, GrandparentsRoom,
            PumpChoice, AdultRoute, PumpRun, DisposalCards, FirstDelivery, RetryDelivery,
            PendingReview, AirFilm, BottleFilm, DrainFilm, ClinicFilm, WaterRetry, GrabberView, CanView, FigView, FirstWalk, FinalReview, ReviewTouch, RetryToPlant, MeetOmar, MeetGrandma, MeetGrandpa,
            MapReturn, GrandparentsBalcony, GateRoute, NileRoute, SleepRoute, FigPractice, PumpTransit, ReviewResume, PatioSide, PatioFront, NileWalk, NearCurb, FarCurb, RiverRecovery,
            ReviewPaper, ReviewPlastic, ReviewDrain, ReviewTank, OpenLawn, DoorMarker, MapResume, GardenGPS, CourtyardLight, FirstProfile
#if UNITY_EDITOR
            , PlasticPreview
#endif
        }

        Inspection inspect;
        int inspectStep;
        bool capturePending;
        float previousDelta;

#if DEVELOPMENT_BUILD && UNITY_ANDROID && !UNITY_EDITOR
        // Real play only. No fixed inspection clock, cloud upload or player identifiers.
        sealed class PhoneFrames
        {
            readonly int[] times=new int[1001];
            int count,slowest,stalls;
            long peak;
            public void Record(float seconds)
            {
                int ms=(int)(seconds*1000+.5f);
                times[System.Math.Clamp(ms,0,1000)]++;
                count++;
                slowest=System.Math.Max(slowest,ms);
                if(seconds>.25f) stalls++;
            }
            public void Memory(long bytes)=>peak=System.Math.Max(peak,bytes);
            string Percentile(int percent)
            {
                if(count==0) return "n/a";
                long rank=((long)count*percent+99)/100;
                for(int i=0;i<times.Length;i++)
                    if((rank-=times[i])<=0) return i==1000?">=1000":i.ToString();
                return "n/a";
            }
            public string Summary()=>
                $"frames={count} ms p50={Percentile(50)} p95={Percentile(95)} max={slowest} over250={stalls} UnityPeakMiB={peak/1048576}";
        }

        readonly PhoneFrames phoneFrames=new();
        readonly Queue<string> phoneEvents=new();
        string reportCaption="Copy report";
        bool skipPhoneFrame=true;
        float sampleAt,reportUntil;
        void SamplePhone()
        {
            if(inspect!=Inspection.Off || applicationPaused) return;
            if(!skipPhoneFrame) phoneFrames.Record(Time.unscaledDeltaTime);
            skipPhoneFrame=false;
            if(Time.unscaledTime>=reportUntil) reportCaption="Copy report";
            if(Time.unscaledTime<sampleAt) return;
            sampleAt=Time.unscaledTime+1;
            phoneFrames.Memory(UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong());
        }

        void PhoneTrace(string phase,int id)
        {
            if(inspect!=Inspection.Off) return;
            if(phoneEvents.Count>=32) phoneEvents.Dequeue();
            phoneEvents.Enqueue($"{Time.realtimeSinceStartup:F3} {phase} id={id} buttons={buttons.Count} ready={(StillReady(0)?1:0)}{(StillReady(1)?1:0)}");
        }

        void CopyPhoneReport()
        {
            string summary=$"Street {Application.version} Unity {Application.unityVersion} {Screen.width}x{Screen.height} target={Application.targetFrameRate}\n"+
                $"{phoneFrames.Summary()}\n{Step} sorted={story.Deposits} delivered={story.delivered} pending={story.pendingReview} points={story.Points}\n"+
                string.Join("\n",phoneEvents);
            try
            {
                GUIUtility.systemCopyBuffer=summary;
                reportCaption="Copied";
            }
            catch(System.Exception) { reportCaption="Copy failed"; }
            reportUntil=Time.unscaledTime+2;
        }
#endif

        // Only shadows PlayerPrefs inside GardenGame in development. Choose the store
        // before language migration, legacy reads, story deserialization or autosave.
        static class PlayerPrefs
        {
            static Dictionary<string,int> numbers;
            static Dictionary<string,string> records;
            public static void Begin(bool isolated)
            {
                numbers=isolated?new():null;
                records=isolated?new():null;
            }
            public static int GetInt(string key,int fallback=0)=>numbers==null?
                UnityEngine.PlayerPrefs.GetInt(key,fallback):numbers.TryGetValue(key,out var n)?n:fallback;
            public static string GetString(string key)=>records==null?
                UnityEngine.PlayerPrefs.GetString(key):records.TryGetValue(key,out var s)?s:string.Empty;
            public static bool HasKey(string key)=>records==null?
                UnityEngine.PlayerPrefs.HasKey(key):records.ContainsKey(key)||numbers.ContainsKey(key);
            public static void SetInt(string key,int value)
            {
                if(numbers==null) UnityEngine.PlayerPrefs.SetInt(key,value);
                else numbers[key]=value;
            }
            public static void SetString(string key,string value)
            {
                if(records==null) UnityEngine.PlayerPrefs.SetString(key,value);
                else records[key]=value;
            }
            public static void Save() { if(records==null) UnityEngine.PlayerPrefs.Save(); }
        }

        void PrepareInspection()
        {
            string name=null;
            var args=System.Environment.GetCommandLineArgs();
            for(int i=1;i<args.Length-1;i++)
            {
                if(args[i]=="-streetInspect") name=args[i+1];
                if(args[i]=="-streetStep") int.TryParse(args[i+1],out inspectStep);
            }
#if UNITY_EDITOR
            const string key="GrowingStreet.Inspect";
            if(UnityEditor.SessionState.GetString(key,"")!="")
            {
                name=UnityEditor.SessionState.GetString(key,"");
                inspectStep=UnityEditor.SessionState.GetInt(key+".step",1);
                UnityEditor.SessionState.EraseString(key);
            }
#endif
            PlayerPrefs.Begin(!string.IsNullOrEmpty(name));
            if(string.IsNullOrEmpty(name)) return;
            // Existing captures start from a configured, isolated profile.

            if(!System.Enum.TryParse(name,true,out inspect) || !System.Enum.IsDefined(typeof(Inspection),inspect)
                || inspect==Inspection.Off)
            {
                Debug.LogError("Unknown street inspection. This session has temporary saves only.");
                inspect=Inspection.Off;
                return;
            }
            if(inspect==Inspection.FirstProfile)
            {
                capturePending=true;
                previousDelta=Time.captureDeltaTime;
                return;
            }
            PlayerPrefs.SetInt(LanguageKey,0);
            PlayerPrefs.SetInt(GradeKey,2);
            var task=inspect switch {
#if UNITY_EDITOR
                Inspection.PlasticPreview=>TaskId.Choose,
#endif
                Inspection.GardenGPS or Inspection.BeanDemo or Inspection.HarvestDemo or Inspection.LunchDemo or Inspection.FinalReview=>TaskId.Done,
                Inspection.LobbyInventory or Inspection.FullInventory or Inspection.Dig or Inspection.GripView=>TaskId.Dig,
                Inspection.LobbyProgress or Inspection.WasteDemo=>TaskId.Collection,
                Inspection.Arrival or Inspection.CleaningDemo or Inspection.MeetOmar or Inspection.MeetGrandma or Inspection.MeetGrandpa=>TaskId.Garden,
                Inspection.Cleaning or Inspection.Resume or Inspection.GrabberView=>TaskId.Pickup,
                Inspection.Sorting=>TaskId.Sort,
                Inspection.PumpDemo=>TaskId.Pool,
                Inspection.PumpChoice or Inspection.AdultRoute or Inspection.PumpRun or Inspection.RiverRecovery or Inspection.WaterRetry or Inspection.RetryToPlant=>TaskId.Pump,
                Inspection.FirstDelivery or Inspection.RetryDelivery or Inspection.GateRoute=>TaskId.Travel,
                Inspection.NileWalk or Inspection.NearCurb or Inspection.FarCurb or Inspection.NileRoute or Inspection.PumpTransit=>TaskId.Pump,
                Inspection.SleepRoute=>TaskId.Sleep,
                Inspection.FigPractice=>TaskId.Dig,
                Inspection.DisposalCards or Inspection.PendingReview or Inspection.AirFilm or
                    Inspection.BottleFilm or Inspection.DrainFilm or Inspection.ClinicFilm=>TaskId.Choose,
                Inspection.PlantingDemo or Inspection.ReviewTouch or Inspection.ReviewResume=>TaskId.PlantKit,
                Inspection.Fill=>TaskId.Fill,
                Inspection.Water or Inspection.CanView=>TaskId.Irrigate,
                Inspection.FigView=>TaskId.Place,
                _=>TaskId.Door
            };
            var seed=new Restoration {task=task,sorted=task>=TaskId.Pool?63:0,carried=task==TaskId.Sort?1:-1};
            if(inspect is Inspection.Onboarding or Inspection.FirstWalk) seed.guide=1;
            if(inspect is Inspection.MeetOmar or Inspection.MeetGrandma or Inspection.MeetGrandpa)
                seed.guide=8+(int)inspect-(int)Inspection.MeetOmar;
            if(inspect==Inspection.DoorMarker) seed.guide=4;
            if(inspect==Inspection.AdultRoute) seed.waterPlan=1;
            if(inspect is Inspection.PumpRun or Inspection.PumpTransit) seed.waterPlan=3;
            if(inspect is Inspection.WaterRetry or Inspection.RetryToPlant or Inspection.NileRoute or Inspection.NileWalk or Inspection.NearCurb or Inspection.FarCurb) seed.waterPlan=2;
            if(inspect is Inspection.ReviewTouch or Inspection.ReviewResume) seed.pendingReview=5;
            if(task==TaskId.Travel) seed.choice=inspect is Inspection.FirstDelivery or Inspection.GateRoute?0:1;
            if(inspect==Inspection.PendingReview) seed.pendingReview=seed.delivered=1;
            if(task==TaskId.Done)
            {
                seed.delivered=4;
                if(inspect==Inspection.FinalReview) { seed.seen=15; seed.pendingReview=4; }
                if(inspect==Inspection.LunchDemo) PlayerPrefs.SetInt(CompletedKey,2);
                if(inspect==Inspection.HarvestDemo) PlayerPrefs.SetInt("bed1",6);
            }
            int branch=(int)inspect-(int)Inspection.ReviewPaper;
            if(branch>=0 && branch<4)
                seed=new Restoration {task=branch==3?TaskId.Done:TaskId.Choose,sorted=63,
                    delivered=branch+1,pendingReview=branch+1,seen=(1<<branch)-1};
            if(!seed.Valid()) throw new System.InvalidOperationException("Invalid inspection state");
            PlayerPrefs.SetString(StoryKey,JsonUtility.ToJson(seed));
            capturePending=true;
            previousDelta=Time.captureDeltaTime;
            Time.captureDeltaTime=1f/60;
        }

        void EndCapture()
        {
            if(!capturePending) return;
            capturePending=false;
            Time.captureDeltaTime=previousDelta;
        }


        bool driveTest;
        Vector2 testStick;
        struct Sample
        {
            public float dt, floor, clock;
            public Vector3 foot, knee, hips, player;
            public bool planted, grounded;
        }

        // Exercise Update, CharacterController.Move and LateUpdate, with real
        // frame times. Keep file IO and formatting out of the sampling loop.
        IEnumerator WalkProbe(bool flight)
        {
            if(flight) SetInspectionPose(Bedroom.Upstairs+new Vector3(2.56f,.04f,Bedroom.FlightZ),-90,23);
            else SetInspectionPose(new Vector3(-2.7f,.06f,-2.4f),0,22);
            var samples=new Sample[12000];
            int n=0;
            bool reachedBoth=true;
            Time.captureDeltaTime=previousDelta;
            driveTest=true;
            try
            {
                float clock=0;
                var frame=new WaitForEndOfFrame();
                for(int pass=0;pass<2;pass++)
                {
                    float sign=pass==0?1:-1;
                    for(float t=0;t<10 && n<samples.Length;t+=Time.deltaTime)
                    {
                        float axis=flight?-(hero.position.x-Bedroom.Origin.x):hero.position.z+1.15f;
                        if(!flight && (hero.position.z>-.91f || hero.position.y>.125f))
                            throw new System.InvalidOperationException("Capsule climbed a raised bed");
                        if(sign*axis>(flight?2.11f:pass==0?.17f:1.6f) || (!flight && pass==0 && t>2.2f)) break;
                        testStick=Vector2.up*sign*(t<.7f?.68f:1);
                        yield return frame;
                        Record();
                    }
                    testStick=Vector2.zero;
                    for(float t=0;t<.55f && n<samples.Length;t+=Time.deltaTime)
                    { yield return frame; Record(); }
                    // A trace of a blocked character cannot count as a flight.
                    float axisEnd=-(hero.position.x-Bedroom.Origin.x);
                    if(flight) reachedBoth&=sign*axisEnd>2 &&
                        Mathf.Abs(hero.position.y-(pass==0?Bedroom.Origin.y:Bedroom.Upstairs.y))<.13f;
                    else reachedBoth&=pass==0?hero.position.z>=-1.04f:hero.position.z< -2.62f;
                }
                void Record()
                {
                    clock+=Time.unscaledDeltaTime;
                    for(int i=0;i<2;i++) samples[n++]=new Sample {
                        clock=clock,dt=Time.unscaledDeltaTime,player=hero.position,hips=hamza.Joint(0),
                        knee=hamza.Joint(10+i*3),foot=hamza.Joint(11+i*3),grounded=body.isGrounded,
                        planted=hamza.Planted(i),floor=hamza.Support(i)};
                }
            }
            finally { driveTest=false; testStick=move=Vector2.zero; }
            var folder=Path.Combine(Application.persistentDataPath,"StreetChecks");
            Directory.CreateDirectory(folder);
            using var csv=new StreamWriter(Path.Combine(folder,inspect+".csv"));
            csv.WriteLine("sec,ms,leg,rootX,rootY,rootZ,hipY,kneeX,kneeY,kneeZ,ankleX,ankleY,ankleZ,supportY,stance,grounded");
            for(int i=0;i<n;i++)
            {
                var v=samples[i];
                csv.WriteLine(System.FormattableString.Invariant($"{v.clock},{1000*v.dt},{i%2},{v.player.x},{v.player.y},{v.player.z},{v.hips.y},{v.knee.x},{v.knee.y},{v.knee.z},{v.foot.x},{v.foot.y},{v.foot.z},{v.floor},{v.planted},{v.grounded}"));
            }
            Debug.Log($"[Street] {n/2} live frames in {folder}/{inspect}.csv, inspect stalls and contact deltas separately");
            if(!reachedBoth) throw new System.InvalidOperationException("Incomplete out-and-back trace. Inspect the CSV");
        }

        // Leave the observer point through the real reverse field. Never
        // reposition the controller or force the gate, traffic or goal state.
        IEnumerator WalkToQuay()
        {
            if(Flat(hero.position,Observer)>.2f || !story.RiverToken || !LoadStory().RiverToken)
                throw new System.InvalidOperationException("Missing garden departure or saved choice");
            driveTest=true;
            int stages=0;
            try
            {
                for(int frame=0;frame<2280 && !AtGoal;frame++)
                {
                    if(busy || mode!=ScreenMode.Play || !story.RiverToken || hero.position.y<-.1f ||
                        startCell<0 || buttons.Exists(b=>b.Target==884))
                        throw new System.InvalidOperationException($"Control, route or action at {hero.position}");
                    int next=route.FirstTurn(startCell,hero.position.x,hero.position.z);
                    var point=route.Next(startCell)==startCell?Goal:RoutePoint(next);
                    var delta=Quaternion.Euler(0,-yaw,0)*(point-hero.position);
                    testStick=Vector2.ClampMagnitude(new Vector2(delta.x,delta.z)*1.9f,.67f);
                    yield return null;
                    var here=hero.position;
                    if(here.x< -StreetDetails.EdgeX && here.x>=PatioRoute.NearCurb && westOpen>.98f) stages|=1;
                    if(here.x<PatioRoute.NearCurb && here.x>PatioRoute.FarCurb)
                    {
                        if(!CrossingClear() || Mathf.Abs(here.z-PatioRoute.CrossZ)>.91f)
                            throw new System.InvalidOperationException("Unsafe street crossing");
                        stages|=2;
                    }
                    if(here.x<=PatioRoute.FarCurb) stages|=4;
                    if(!AtGoal && destination && (Flat(destination.position,RiverView)>.002f ||
                        !destination.gameObject.activeSelf))
                        throw new System.InvalidOperationException("River marker moved or disappeared");
                }
                testStick=Vector2.zero;
                for(int i=0;i<30;i++) yield return null;
                if(!buttons.Exists(b=>b.Target==884) || !riverToken.gameObject.activeSelf)
                    throw new System.InvalidOperationException($"Missing manual action or token at {hero.position}");
                if(!AtGoal || busy || westOpen<.99f || stages!=7)
                    throw new System.InvalidOperationException("River arrival or skipped section");
            }
            finally { driveTest=false; testStick=move=Vector2.zero; }
        }

        void SetInspectionPose(Vector3 at,float angle,float tilt=17)
        {
            body.enabled=false;
            hero.SetPositionAndRotation(at,Quaternion.Euler(0,angle,0));
            body.enabled=true;
            ResetBoom();
            hamza.ResetSteps();
            Physics.SyncTransforms();
            RouteToGoal(false);
            desiredYaw=yaw=angle;
            desiredPitch=pitch=tilt;
        }

        IEnumerator RunInspection()
        {
            if(inspect==Inspection.Off) yield break;
            try
            {
                if(inspect==Inspection.FirstProfile)
                {
                    if(!profileRequired || mode!=ScreenMode.Language || pendingGrade!=0 || arabic)
                        throw new System.InvalidOperationException("Fresh profile bypassed");
                    if(inspectStep==2) arabic=true;
                    for(int i=0;i<20;i++) yield return null;
                    ReportInspection();
                    yield return SaveFrame();
                    yield break;
                }
                bool demo=inspect is Inspection.CleaningDemo or Inspection.PlantingDemo
                    or Inspection.PumpDemo or Inspection.WasteDemo or Inspection.BeanDemo or Inspection.HarvestDemo or Inspection.LunchDemo;
                if(inspect<=Inspection.LobbyChallenge)
                {
                    SelectPage((LobbyPage)((int)inspect-(int)Inspection.LobbyPlay));
                }
                else if(inspect==Inspection.MapReturn)
                {
                    SelectPage(LobbyPage.Play);
                    var card=LobbyCard(CardStrip(Layout),1).center;
                    void TapPoint(Vector2 point)
                    {
                        Pointer(703,point,TouchPhase.Began);
                        Pointer(703,point,TouchPhase.Ended);
                    }
                    string initial=JsonUtility.ToJson(story);
                    TapPoint(card);
                    if(mode!=ScreenMode.Home || page!=LobbyPage.Map)
                        throw new System.InvalidOperationException("First Map tap skipped the preview");
                    yield return new WaitForEndOfFrame();
                    if(hero.position!=StorySpawn || course.Count<2 || course[0]!=StorySpawn ||
                        onMission || body.enabled || JsonUtility.ToJson(story)!=initial)
                        throw new System.InvalidOperationException("Preview did not use the saved start");
                    yield return null;
                    TapPoint(card);
                    yield return new WaitForEndOfFrame();
                    if(mode!=ScreenMode.Map || !LiveMap || !view.orthographic || !buttons.Exists(b=>b.Target==1))
                        throw new System.InvalidOperationException("Full map or Back missing");
                    void CheckPins()
                    {
                        if(LevelNames.Length!=12)
                            throw new System.InvalidOperationException("Expected twelve stations");
                        for(int i=0;i<12;i++)
                        {
                            int id=100+i;
                            if(buttons.FindAll(b=>b.Target==id).Count!=1)
                                throw new System.InvalidOperationException("Missing or duplicate station "+(i+1));
                            TapPoint(buttons.Find(b=>b.Target==id).Rect.center);
                            if(selectedStage!=i || mode!=ScreenMode.Map || JsonUtility.ToJson(story)!=initial)
                                throw new System.InvalidOperationException("Station selection changed story or missed "+(i+1));
                        }
                        TapPoint(buttons.Find(b=>b.Target==100).Rect.center);
                    }
                    CheckPins();
                    TapPoint(buttons.Find(b=>b.Target==8).Rect.center);
                    yield return new WaitForEndOfFrame();
                    if(!district) throw new System.InvalidOperationException("District map missing");
                    CheckPins();
                    ToggleDistrict();
                    yield return new WaitForEndOfFrame();
                    var aim=ProjectMap(Plot);
                    var destinationPixel=aim+new Vector2(.043f,-.026f)*Layout.height;
                    ZoomAt(1.25f,aim,destinationPixel);
                    yield return new WaitForEndOfFrame();
                    if(Vector2.Distance(ProjectMap(Plot),destinationPixel)>2)
                        throw new System.InvalidOperationException("Pinch slipped off plot");
                    ResetMap();
                    Zoom(2);
                    StartPan(78,Layout.center);
                    DragMap(78,Layout.center+Vector2.right*Layout.height*.2f);
                    if(!dragging || mapZoom<1.9f || pan.x<=0) throw new System.InvalidOperationException("Map pan or zoom");
                    Recenter();
                    yield return new WaitForEndOfFrame();
                    if((ProjectMap(hero.position)-Layout.center).magnitude>2) throw new System.InvalidOperationException("Map recenter");
                    TapPoint(buttons.Find(b=>b.Target==1).Rect.center);
                    if(onMission || !inLobby || mode!=ScreenMode.Home || page!=LobbyPage.Map ||
                        initial!=JsonUtility.ToJson(story))
                        throw new System.InvalidOperationException("Back lost the Map preview or changed the save");
                    SelectPage(LobbyPage.Play);
                    if(hero.position!=LobbyStand || tank.gameObject.activeSelf || overhead)
                        throw new System.InvalidOperationException("Preview leaked into the lobby");
                    SelectPage(LobbyPage.Map);
                }
                else if(inspect is Inspection.LobbyProfile or Inspection.LobbyBack)
                {
                    SelectPage(LobbyPage.Play);
                    stageAngle=inspect==Inspection.LobbyBack?212:122;
                }
                else if(inspect is Inspection.FullMap or Inspection.FullInventory or Inspection.LocalReady)
                {
                    SelectPage(inspect==Inspection.FullMap?LobbyPage.Map:
                        inspect==Inspection.FullInventory?LobbyPage.Inventory:LobbyPage.Challenge);
                    OpenCategory();
                }
                else if(inspect==Inspection.GardenGPS)
                {
                    StartGarden();
                    Equip(Tool.Hand);
                    for(int id=0;id<4;id++)
                    {
                        OpenPlan();
                        yield return new WaitForEndOfFrame();
                        var site=buttons.Find(b=>b.Target==50+id);
                        if(site.Action==null) throw new System.InvalidOperationException("Missing garden pin");
                        site.Action();
                        yield return new WaitForEndOfFrame();
                        if(mode!=ScreenMode.Play || gardenRouteId!=id || course.Count==0 ||
                            Flat(course[course.Count-1],Site(id))>1.32f)
                            throw new System.InvalidOperationException("Garden route missed site "+id);
                    }
                }
                else if(inspect==Inspection.LunchDemo)
                {
                    StartMarket();
                    body.enabled=false;
                    hero.position=StreetDetails.Stand+new Vector3(0,.035f,1.41f);
                    body.enabled=true;
                    Physics.SyncTransforms();
                    WatchLunch();
                }
                else if(inspect is Inspection.BeanDemo or Inspection.HarvestDemo)
                {
                    StartGarden();
                    WatchBed();
                }
                else
                {
                    StartStory();
                    switch(inspect)
                    {
                        case Inspection.GateRoute:
                            SetInspectionPose(new Vector3(0,.06f,-4.92f),180,26);
                            gateOpen=0;
                            break;
                        case Inspection.NileWalk:
                            yield return WalkToQuay();
                            break;
                        case Inspection.NearCurb:
                            SetInspectionPose(new(-11.64f,.112f,1.02f),-68,15);
                            break;
                        case Inspection.FarCurb:
                            SetInspectionPose(new(-18.89f,.138f,2.53f),-163,15);
                            break;
                        case Inspection.NileRoute:
                            SetInspectionPose(new Vector3(-8.88f,.062f,.96f),-146,16);
                            break;
                        case Inspection.SleepRoute:
                            SetInspectionPose(Bedroom.Origin+new Vector3(0,.042f,3.42f),180,21);
                            break;
                        case Inspection.GrandparentsBalcony:
                            SetInspectionPose(Bedroom.Upstairs+new Vector3(1.98f,.035f,5.09f),180);
                            break;
                        case Inspection.PumpTransit:
                            SetInspectionPose(Observer+Vector3.up*.042f,-130,21);
                            for(int i=0;i<1300 && (!cartMoving || Flat(tank.position,TankStore)<1.22f);i++)
                            { MoveAdult(); yield return null; }
                            if(!cartMoving || cartParked || deliveryHose.gameObject.activeSelf || story.TankFull ||
                               !pipe.IsChildOf(tank) || !strainer.IsChildOf(tank) || hoseOut!=0)
                                throw new System.InvalidOperationException("Equipment not collected or prematurely filled");
                            Shot(tank.position+new Vector3(1.57f,1.65f,2.57f),tank.position+new Vector3(-.41f,.89f,0),52);
                            break;
                        case Inspection.FigPractice:
                            yield return FigProbe();
                            break;
                        case Inspection.RiverRecovery:
                        case Inspection.RetryToPlant:
                            if(inspect==Inspection.RiverRecovery)
                            {
                                UseStory();
                                for(int i=0;i<60 && (busy || mode!=ScreenMode.Decision);i++) yield return null;
                                PreviewRoute(1);
                                ChooseRoute(1);
                            }
                            yield return DecisionProbe();
                            PreviewRoute(0);
                            ChooseRoute(0);
                            var adult=neighbours[2];
                            SetInspectionPose(adult.position+adult.forward*.94f+Vector3.up*.04f,180);
                            UseStory();
                            for(int i=0;i<210 && busy;i++) yield return null;
                            if(story.waterPlan!=3) throw new System.InvalidOperationException("Request failed");
                            SetInspectionPose(Observer+Vector3.up*.042f,-90);
                            for(int i=0;i<1500 && !AdultReady;i++) { MoveAdult(); yield return null; }
                            if(!AdultReady) throw new System.InvalidOperationException("Escort stalled");
                            UseStory();
                            yield return TouchProbe(false);
                            break;
                        case Inspection.ReviewResume:
                            for(int i=0;i<1200 && !review.Waiting;i++) yield return null;
                            if(!review.Waiting || !LoadStory().Watched(4)) throw new System.InvalidOperationException("Review never opened");
                            CancelDecision();
                            RecoverDecision();
                            if(busy || !inLobby || story.pendingReview!=5) throw new System.InvalidOperationException("Failed recovery");
                            StartStory();
                            for(int i=0;i<240 && !review.Waiting;i++) yield return null;
                            if(!review.Waiting) throw new System.InvalidOperationException("Review not restored");
                            for(int loss=0;loss<2;loss++)
                            {
                                OnApplicationPause(true);
                                cards[0].Release();
                                cards[1].Release();
                                yield return null;
                                OnApplicationPause(false);
                                for(int i=0;i<12;i++) yield return null;
                                if(!review.Waiting || !cards[0].IsCreated() || !cards[1].IsCreated() || negative)
                                    throw new System.InvalidOperationException("Resume lost one or both outcomes");
                            }
                            yield return TouchProbe(false);
                            break;
                        case Inspection.ReviewPaper:
                        case Inspection.ReviewPlastic:
                        case Inspection.ReviewDrain:
                        case Inspection.ReviewTank:
                            yield return TouchProbe(true,(int)inspect-(int)Inspection.ReviewPaper);
                            break;
                        case Inspection.ReviewTouch:
                            yield return TouchProbe(true);
                            break;
                        case Inspection.FirstWalk:
                            yield return OnboardingProbe();
                            break;
                        case Inspection.FinalReview:
                            for(int i=0;i<240 && comparing<0;i++)
                            {
                                if(negative) throw new System.InvalidOperationException("Repeated water film");
                                yield return null;
                            }
                            if(comparing!=3 || story.ReadyForNextLevel || StreetProgress!=0 || LoadStory().Points!=110)
                                throw new System.InvalidOperationException("Final comparison lost on resume");
                            break;
                        case Inspection.MeetOmar:
                        case Inspection.MeetGrandma:
                        case Inspection.MeetGrandpa:
                            for(int i=0;i<5;i++) { GuideUpdate(); yield return null; }
                            break;
                        case Inspection.Onboarding:
                        case Inspection.AdultRoute: break;
                        case Inspection.PumpChoice:
                        case Inspection.DisposalCards:
                            SetInspectionPose(Goal+Vector3.up*.04f,0);
                            UseStory();
                            // StoryAction delegates to nested garden and pump coroutines.
                            for(int i=0;i<30 && (mode!=ScreenMode.Decision || busy);i++) yield return null;
                            if(mode!=ScreenMode.Decision || busy || selectedOption!=-1)
                                throw new System.InvalidOperationException("Neutral decision missing");
                            break;
                        case Inspection.AirFilm:
                        case Inspection.BottleFilm:
                        case Inspection.DrainFilm:
                        case Inspection.ClinicFilm:
                            busy=true;
                            string beforeFilm=JsonUtility.ToJson(story);
                            StartCoroutine(ProbeFilm((int)inspect-(int)Inspection.AirFilm,beforeFilm));
                            // Step one preserves the establishing frame. Steps two
                            // and three sample contact/response at the same 60 Hz.
                            int filmSample=Mathf.Clamp(inspectStep-1,0,2);
                            int wait=inspect switch {
                                Inspection.ClinicFilm=>filmSample==0?630:filmSample==1?696:757,
                                Inspection.AirFilm=>filmSample==0?481:filmSample==1?340:514,
                                Inspection.BottleFilm=>filmSample==0?261:filmSample==1?166:370,
                                _=>filmSample==0?145:filmSample==1?81:259
                            };
                            for(int i=0;i<wait;i++) yield return null;
                            break;
                        case Inspection.PumpRun:
                        case Inspection.FirstDelivery:
                        case Inspection.RetryDelivery:
                        case Inspection.WaterRetry:
                        case Inspection.PendingReview:
                            yield return DecisionProbe();
                            break;
                        case Inspection.BrothersBalcony: SetInspectionPose(Bedroom.Upstairs+new Vector3(-1.98f,.035f,5.09f),180); break;
                        case Inspection.GrandparentsRoom: SetInspectionPose(Bedroom.Upstairs+new Vector3(1.48f,.035f,1.34f),51); break;
                        case Inspection.DoorMarker:
                            GuideUpdate();
                            yield return new WaitForEndOfFrame();
                            var projected=view.WorldToViewportPoint(destination.position);
                            if(!destination.gameObject.activeInHierarchy || projected.z<=0 || projected.y>.82f || projected.y<.2f ||
                                destination.position.z>=Bedroom.Origin.z+1.70f) throw new System.InvalidOperationException("Door marker lost");
                            break;
                        case Inspection.MapResume:
                            var beforeMap=hero.position;
                            string original=JsonUtility.ToJson(story);
                            OpenPlan();
                            Zoom(2);
                            Recenter();
                            yield return new WaitForEndOfFrame();
                            if(!LiveMap || !view.orthographic || (ProjectMap(hero.position)-Layout.center).magnitude>2)
                                throw new System.InvalidOperationException("Cannot locate player");
                            NavigateBack();
                            if(mode!=ScreenMode.Play || view.orthographic || hero.position!=beforeMap || original!=JsonUtility.ToJson(story))
                                throw new System.InvalidOperationException("Map changed gameplay");
                            break;
                        case Inspection.OpenLawn:
                            if(cropGarden.gameObject.activeInHierarchy || hamza.RaisedBeds)
                                throw new System.InvalidOperationException("Opening planters active");
                            SetInspectionPose(new Vector3(0,.04f,-1.25f),0);
                            for(int frame=0;frame<180 && hero.position.z<1;frame++)
                            {
                                MovePlayer(new Vector3(0,-.04f,.033f));
                                if(hero.position.y>.14f) throw new System.InvalidOperationException("Invisible bed surface");
                                yield return null;
                            }
                            if(hero.position.z<1) throw new System.InvalidOperationException("Blocked opening lawn");
                            break;
                        case Inspection.StairRun:
                        case Inspection.PatioSide:
                        case Inspection.PatioFront:
                        case Inspection.PatioRun:
                            if(inspect!=Inspection.StairRun) StartGarden();
                            yield return WalkProbe(inspect==Inspection.StairRun);
                            break;
                        case Inspection.GrabberView:
                        case Inspection.CanView:
                        case Inspection.FigView:
                        case Inspection.GripView:
                            SetInspectionPose(Goal+Vector3.up*.035f,0,21);
                            if(!first) ToggleCamera();
                            Equip(Needed);
                            break;
                        case Inspection.Bedroom: SetInspectionPose(Bedroom.Wake,90); break;
                        case Inspection.Staircase:
                            SetInspectionPose(Bedroom.Origin+new Vector3(0,Bedroom.Rise*.5f+.036f,Bedroom.FlightZ),-90,27);
                            break;
                        case Inspection.Kitchen:
                            SetInspectionPose(Bedroom.Origin+new Vector3(.12f,.035f,-.12f),-51,14);
                            break;
                        case Inspection.Hall: SetInspectionPose(hallExit+Vector3.up*.035f,59); break;
                        case Inspection.CourtyardLight:
                            SetInspectionPose(new Vector3(0,.04f,-2.1f),180,8);
                            SetDaylight(inspectStep switch { 1=>.81f, 2=>0f, 3=>.22f, _=>.5f });
                            break;
                        case Inspection.Arrival: SetInspectionPose(Arrival+Vector3.back*2.15f,0); break;
                        case Inspection.Cleaning:
                            piece=1;
                            SetInspectionPose(Pieces[1]+new Vector3(0,.035f,-.80f),0,29);
                            break;
                        case Inspection.Resume:
                            Checkpoint(TaskId.Pickup,1);
                            string good=PlayerPrefs.GetString(StoryKey);
                            // Explicit invalid version, independent of serializer defaults.
                            PlayerPrefs.SetString(StoryKey,JsonUtility.ToJson(new Restoration{version=-1}));
                            if(LoadStory().task!=TaskId.Pickup) throw new System.InvalidOperationException("Fallback failed");
                            PlayerPrefs.SetString(StoryKey,good);
                            Home();
                            story=LoadStory();
                            if(Step!=TaskId.Sort || story.carried!=1) throw new System.InvalidOperationException("Resume failed");
                            StartStory();
                            break;
                        default:
                            SetInspectionPose(Goal+Vector3.up*.034f,Step==TaskId.Pool?-90:Step==TaskId.Fill?180:0,23);
                            if(Needed!=Tool.Hand) Equip(Needed);
                            if(demo || inspect==Inspection.Sorting) UseStory();
                            break;
                    }
                }

                if(demo)
                {
                    for(int i=0;i<480 && demonstration==null;i++) yield return null;
                    if(demonstration==null) throw new System.InvalidOperationException("Lesson entry failed");
                }
                for(int i=0;i<45;i++)
                {
                    if(inspect is Inspection.GateRoute or Inspection.NileRoute or Inspection.NearCurb or Inspection.FarCurb) SlideGate();
                    yield return null;
                }
                if(inspect==Inspection.Sorting && mode!=ScreenMode.Sorting)
                    throw new System.InvalidOperationException("Sorting entry failed");
                if(onMission && destination && destination.gameObject.activeSelf)
                {
                    // Probe one objective without running another route-selection tick.
                    Vector3 anchor=destination.position, start=hero.position;
                    var saved=view.transform.rotation;
                    body.enabled=false;
                    try
                    {
                        for(int i=1;i<=4;i++)
                        {
                            view.transform.rotation=Quaternion.Euler(15,i*90,0);
                            hero.position=start+Vector3.right*(.075f*(i-2));
                            UpdateDestination();
                            if(destination.gameObject.activeSelf && (destination.position-anchor).sqrMagnitude>1e-7f)
                                throw new System.InvalidOperationException("Camera or player moved the destination");
                        }
                    }
                    finally
                    {
                        view.transform.rotation=saved;
                        hero.position=start;
                        body.enabled=true;
                        Physics.SyncTransforms();
                        UpdateDestination();
                    }
                }
                if(inspect is Inspection.FullMap or Inspection.LobbyMap)
                {
                    if(!mapArt || page!=LobbyPage.Map || (inspect==Inspection.FullMap?
                       mode!=ScreenMode.Map || !LiveMap || !view.orthographic:mode!=ScreenMode.Home))
                        throw new System.InvalidOperationException("Map viewport or preview changed");
                }
                if(inspect is Inspection.GateRoute or Inspection.SleepRoute or Inspection.NileRoute)
                {
                    if(!trail || !trail.gameObject.activeSelf || course.Count<2 ||
                        Flat(course[course.Count-1],Goal)>.28f ||
                        !destination || Flat(destination.position,MarkerAnchor)>.002f)
                        throw new System.InvalidOperationException("Missing route, endpoint or fixed target");
                    if(inspect==Inspection.NileRoute && (westOpen<.99f ||
                        !course.Exists(point=>point.x< -11 && point.x> -13.4f && point.z>.5f) ||
                        !course.Exists(point=>point.x< -17.5f)))
                        throw new System.InvalidOperationException("West gate or riverbank missing");
                    if(inspect==Inspection.GateRoute && (gateOpen<.99f || !course.Exists(point=>point.z< -12.54f)))
                        throw new System.InvalidOperationException("Route never crosses the gate");
                }
                if(inspect==Inspection.LobbyPlay && (tank.gameObject.activeSelf || pipe.gameObject.activeSelf ||
                    backstage.Count==0 || backstage.Exists(part=>part && !part.forceRenderingOff)))
                    throw new System.InvalidOperationException("Equipment visible on the lobby stage");
                ReportInspection();
                EndCapture();
                yield return SaveFrame();
            }
            finally { EndCapture(); }
        }

        // Drive the real interaction coroutine at each legal work position.
        // Teleport only in this isolated fixture, never set task or score here.
        IEnumerator FigProbe()
        {
            for(var task=TaskId.Dig;task<=TaskId.Irrigate;task++)
            {
                if(Flat(tree.position,RootPoint)>.002f || Flat(rootBall.position,RootPoint)>.002f ||
                    Flat(plotMarker.position,RootPoint)>.002f || cropGarden.gameObject.activeSelf ||
                    rootBall.gameObject.activeSelf!=(task==TaskId.Cover) ||
                    plotMarker.gameObject.activeSelf!=(task is TaskId.Place or TaskId.Cover))
                    throw new System.InvalidOperationException("Inconsistent fig site at "+task);
                if(Step!=task || tree.gameObject.activeSelf!=(task>=TaskId.Cover) ||
                    moisture.gameObject.activeSelf || puddle.gameObject.activeSelf || !story.TankFull)
                    throw new System.InvalidOperationException("Early plant or water result at "+task);
                SetInspectionPose(Goal+Vector3.up*.036f,Step==TaskId.Fill?180:0,24);
                Equip(Needed);
                UseStory();
                for(int i=0;i<680 && busy;i++)
                {
                    if(demonstration?.objective==TaskId.Fill)
                    {
                        demonstration.Tick(20);
                        LessonInput(1);
                    }
                    yield return null;
                }
                if(busy || (int)Step!=(int)task+1 || LoadStory().task!=Step)
                    throw new System.InvalidOperationException("Task did not persist at "+task);
            }
            if(!moisture.gameObject.activeSelf || !figGuard.enabled || tree.localScale.x>.35f ||
                story.Deposits!=6 || story.Points!=0 || story.pendingReview!=0)
                throw new System.InvalidOperationException("Fig, reward or restoration state changed early");
            SetInspectionPose(Plot+new Vector3(0,.062f,-1.54f),0,28);
            Debug.Log("[Street] Ground fig and clean irrigation persisted through dusk");
        }

        IEnumerator ProbeFilm(int kind,string snapshot)
        {
            yield return Simulation(kind);
            storyCamera=busy=false;
            if(snapshot!=JsonUtility.ToJson(story) || snapshot!=PlayerPrefs.GetString(StoryKey))
                throw new System.InvalidOperationException("What If affected a real checkpoint");
            Debug.Log("[Street] Film left the checkpoint intact");
        }

        IEnumerator OnboardingProbe()
        {
            driveTest=true;
            try
            {
                for(int i=0;i<5;i++) yield return null;
                if(Guide!=1) throw new System.InvalidOperationException("Idle advanced guide");
                testStick=Vector2.up*.72f;
                for(int i=0;i<180 && Guide==1;i++) yield return null;
                testStick=Vector2.zero;
                if(Guide!=2 || LoadStory().guide!=2 || Flat(hero.position,Bedroom.Wake)<.18f)
                    throw new System.InvalidOperationException("First walk did not open backpack prompt");
                OpenInventory();
                if(Guide!=3 || mode!=ScreenMode.Inventory) throw new System.InvalidOperationException("Bag not opened");
                Home();
                story=LoadStory();
                StartStory();
                if(Guide!=3 || mode!=ScreenMode.Inventory || Step!=TaskId.Door)
                    throw new System.InvalidOperationException("Backpack prompt skipped on resume");
                CloseInventory();
                for(int i=0;i<5 && Guide==3;i++) yield return null;
                if(Guide!=4 || LoadStory().guide!=4 || !storyCamera)
                    throw new System.InvalidOperationException("Destination introduction missing");
            }
            finally { driveTest=false; testStick=move=Vector2.zero; }
        }

        // Tap the real IMGUI hit areas through the same dispatch as Android.
        // Two simultaneous releases must produce a single transition.
        IEnumerator TouchProbe(bool replay,int branch=4)
        {
            int prior=story.Points;
            bool paused=false;
            for(int pass=replay?0:1;pass<2;pass++)
            {
                bool played=false;
                for(int i=0;i<1350 && !review.Waiting;i++)
                {
                    played|=negative;
                    if(!paused && CanPauseFilm)
                    {
                        ToggleFilm();
                        OnApplicationPause(true);
                        yield return null;
                        OnApplicationPause(false);
                        yield return null;
                        if(!negative || !filmHeld || story.Points!=prior) throw new System.InvalidOperationException("Film advanced during pause");
                        ToggleFilm();
                        paused=true;
                    }
                    yield return null;
                }
                yield return new WaitForEndOfFrame();
                if(!review.Waiting || comparing!=branch || !busy || replay!=played)
                    throw new System.InvalidOperationException("Review playback or wait mismatch");
                int target=pass==0?890:891;
                var hit=buttons.Find(b=>b.Target==target);
                var pt=hit.Rect.center;
                Pointer(701,pt,TouchPhase.Began);
                Pointer(702,pt,TouchPhase.Began);
                Pointer(701,pt,TouchPhase.Ended);
                Pointer(702,pt,TouchPhase.Ended);
                if(review.Waiting || review.Replay!=(pass==0) || touchButtons.Count!=0)
                    throw new System.InvalidOperationException("Comparison input blocked");
                yield return null;
            }
            for(int i=0;i<60 && busy;i++) yield return null;
            var saved=LoadStory();
            if(branch!=4)
            {
                if(busy || storyCamera || !paused || !saved.Watched(branch) || saved.Points!=prior ||
                    saved.delivered!=branch+1 || saved.pendingReview!=0 || saved.sorted!=63 ||
                    (branch==3 ? !inLobby || !saved.ReadyForNextLevel : mode!=ScreenMode.Play || Step!=TaskId.Choose))
                    throw new System.InvalidOperationException($"Comparison {branch} did not return to its saved task");
                yield break;
            }
            if(busy || storyCamera || mode!=ScreenMode.Play || saved.pendingReview!=0 ||
                !saved.Watched(4) || saved.sorted!=63 || !saved.TankFull || Step!=TaskId.PlantKit)
                throw new System.InvalidOperationException("Player not released for planting");
            SetInspectionPose(Goal+Vector3.up*.035f,0);
            UseStory();
            for(int i=0;i<240 && demonstration==null;i++) yield return null;
            if(demonstration?.objective!=TaskId.PlantKit || LoadStory().task!=TaskId.PlantKit)
                throw new System.InvalidOperationException("Planting preview blocked after comparison");
        }

        IEnumerator DecisionProbe()
        {
            bool water=inspect is Inspection.PumpRun or Inspection.WaterRetry or Inspection.RetryToPlant or Inspection.RiverRecovery;
            bool retry=inspect is Inspection.RetryDelivery or Inspection.WaterRetry or Inspection.RetryToPlant or Inspection.RiverRecovery;
            if(inspect==Inspection.PumpRun)
            {
                SetInspectionPose(Observer+Vector3.up*.042f,-90);
                adultSurvey=0;
                bool rolling=false,rotated=false;
                var hub=casters[0].localRotation;
                for(int i=0;i<1350 && !AdultReady;i++)
                {
                    MoveAdult();
                    rotated|=cartMoving && Quaternion.Angle(hub,casters[0].localRotation)>20;
                    rolling|=cartMoving && Flat(tank.position,TankStore)>.75f;
                    yield return null;
                }
                if(!AdultReady || !rolling || !rotated || Flat(tank.position,TankBase)>.01f || !deliveryHose.gameObject.activeInHierarchy)
                    throw new System.InvalidOperationException("Trolley or Grandpa did not reach pump");
            }
            if(inspect!=Inspection.PendingReview)
            {
                if(story.AtRiverBranch)
                {
                    yield return null;
                    UseStory();
                    if(busy || buttons.Exists(b=>b.Target==884) || !riverToken.gameObject.activeSelf)
                        throw new System.InvalidOperationException("Premature river action");
                    if(inspect==Inspection.RiverRecovery) yield return WalkToQuay();
                    else SetInspectionPose(Goal+Vector3.up*.039f,-90);
                    for(int i=0;i<5;i++) yield return null;
                    if(busy || !buttons.Exists(b=>b.Target==884))
                        throw new System.InvalidOperationException("Missing contextual Dump");
                    var tap=buttons.Find(b=>b.Target==884).Rect.center;
                    Pointer(702,tap,TouchPhase.Began);
                    Pointer(702,tap,TouchPhase.Ended);
                }
                else
                {
                    SetInspectionPose(Goal+Vector3.up*.039f,180);
                    UseStory();
                }
            }
            for(int i=0;i<1800 && (retry?mode!=ScreenMode.Decision:comparing<0);i++)
                yield return null;
            var saved=LoadStory();
            if(retry)
            {
                if(riverToken.gameObject.activeSelf || mode!=ScreenMode.Decision || !saved.Watched(water?4:0) || !AtGoal || saved.delivered!=0 ||
                    saved.sorted!=63 || saved.Points!=(water?0:50) || saved.waterPlan!=0 || saved.choice!=-1)
                    throw new System.InvalidOperationException("Unsafe retry");
                if(inspect is Inspection.WaterRetry or Inspection.RetryDelivery)
                {
                    yield return new WaitForEndOfFrame();
                    string checkpoint=JsonUtility.ToJson(saved);
                    var replayPoint=buttons.Find(b=>b.Target==893).Rect.center;
                    PreviewRoute(1);
                    Pointer(703,replayPoint,TouchPhase.Began);
                    Pointer(703,replayPoint,TouchPhase.Ended);
                    if(!busy || playback==null) throw new System.InvalidOperationException("Retry replay unavailable");
                    for(int i=0;i<1800 && busy;i++) yield return null;
                    if(busy || mode!=ScreenMode.Decision || selectedOption!=1 || storyCamera ||
                        checkpoint!=JsonUtility.ToJson(story) || checkpoint!=JsonUtility.ToJson(LoadStory()))
                        throw new System.InvalidOperationException("Replay changed retry checkpoint");
                }
            }
            else if(comparing!=(water?4:0) || saved.pendingReview!=comparing+1 ||
                saved.Points!=(water?0:65) || !saved.TankFull)
                throw new System.InvalidOperationException("Review checkpoint missing");
        }

        void SetInspectionStep(LessonSequence sequence)
        {
            inspectStep=Mathf.Clamp(inspectStep,1,sequence.Count);
            for(int i=1;i<inspectStep;i++) { sequence.Tick(30); sequence.Next(); }
            sequence.Tick(sequence.Duration*(sequence.Result?.93f:.58f));
        }

        void ReportInspection()
        {
            var all=new HashSet<string>();
            var visible=new HashSet<string>();
            foreach(var skin in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if(!skin.sharedMesh) continue;
                string id=skin.sharedMesh.name;
                if(id is "Grandma" or "Grandpa" or "Omar" or "Hamza")
                    if(!all.Add(id)) throw new System.InvalidOperationException("Duplicate family rig "+id);
                if(skin.enabled && skin.gameObject.activeInHierarchy && !skin.forceRenderingOff && !visible.Add(id))
                    throw new System.InvalidOperationException("Duplicate active rig "+id);
            }
            if(all.Count!=4 || neighbours.Count!=3 || walks.Count!=5)
                throw new System.InvalidOperationException("Unexpected cast");
            if(guestWalk==null || !walks.Contains(guestWalk) || neighbours.Contains(guestWalk.actor) ||
                guestWalk.rig.Skin.sharedMesh.name!="Walker" || residents[1].Skin.sharedMesh.name!="Grandma")
                throw new System.InvalidOperationException("Exchange visitor and Grandma must be distinct");
            string action=demonstration!=null?demonstration.Current.motion.ToString():
                busy?"Action":inLobby?"Present":hamza.Pace<.05f?"Idle":walkSpeed>.75f?"Run":"Walk";
            var target=onMission?MarkerAnchor:Vector3.zero;
            string marker=destination && destination.gameObject.activeSelf?destination.position.ToString("F3"):"hidden";
            string render="";
#if UNITY_EDITOR
            render=$" draws={UnityEditor.UnityStats.drawCalls} triangles={UnityEditor.UnityStats.triangles}";
#endif
            Debug.Log($"[Street] guide={Guide} groundGPS={routeVisible} plan={story.waterPlan} " +
                $"seen={story.seen} pending={story.pendingReview} comparison={comparing} points={story.Points}");
            Debug.Log($"[Street] {inspect} scene={gameObject.scene.name} screen={mode} page={page} "+
                $"mission={(story.Restored?2:1)} objective={Step} player={hero.position:F3} target={target:F3} "+
                $"marker={marker} camera={view.transform.position:F3} animation={action} tool={tool} "+
                $"checkpoint={LoadStory().task} carried={story.carried} deposits={story.Deposits} "+
                $"frameMs={Time.unscaledDeltaTime*1000:F2} fixedCapture={capturePending} "+
                $"allocated={UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()}"+render);
        }

        // A raw 24-bit TGA avoids optional capture packages. Read only after the
        // game view has drawn the HUD. No camera rerender, files outside Assets.
        IEnumerator SaveFrame()
        {
            yield return new WaitForEndOfFrame();
            int w=Screen.width,h=Screen.height;
            var frame=new Texture2D(w,h,TextureFormat.RGB24,false);
            try
            {
                frame.ReadPixels(new Rect(0,0,w,h),0,0,false);
                var pixels=frame.GetRawTextureData();
                for(int i=0;i<pixels.Length;i+=3)
                    (pixels[i],pixels[i+2])=(pixels[i+2],pixels[i]);
                var folder=Path.Combine(Application.persistentDataPath,"StreetChecks");
                Directory.CreateDirectory(folder);
                var path=Path.Combine(folder,$"{inspect}-{inspectStep}-{w}x{h}-{Time.frameCount}.tga");
                using var writer=new BinaryWriter(File.Create(path));
                writer.Write(new byte[]{0,0,2,0,0,0,0,0,0,0,0,0});
                writer.Write((ushort)w);
                writer.Write((ushort)h);
                writer.Write((byte)24);
                writer.Write((byte)0);
                writer.Write(pixels);
                Debug.Log("[Street] Frame "+path);
            }
            finally { Destroy(frame); }
        }
    }
}
#endif

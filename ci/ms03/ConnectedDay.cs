using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        bool contactCamera;
        // One profile, one StartStory. All state changes after spawn are driven
        // through the locomotion input and the player's live touch targets.
        IEnumerator ConnectedDay(Action<string> snap,Action<int> tap)
        {
            var frame=new WaitForEndOfFrame();
            for(int i=0;i<6;i++) yield return frame;
            if(!story.drainLesson || Step!=TaskId.Door || Guide!=1 || !onMission ||
               confirmedGrade!=inspectStep || arabic!=(inspectStep==1))
                throw new InvalidOperationException("Expected new Day 1 profile");
            string prefix="G"+confirmedGrade+"-";
            var seen=new HashSet<string>();
            void Capture(string name)
            {
                if(seen.Add(name)) snap(prefix+name);
            }
            bool Has(int id)=>buttons.Exists(b=>b.Target==id);
            void Press(int id)
            {
                if(Has(id)) tap(id);
            }
            Vector3 hall=Bedroom.Origin;
            Vector3[] stairs={
                hall+new Vector3(-1.98f,0,-.38f),HouseLinks[0],HouseLinks[1],HouseLinks[2],hallExit,
                hall+new Vector3(0,0,-.06f),Bedroom.Door
            };
            int stair=0,uphill=stairs.Length-1;
            string last="";
            int unchanged=0;
            Vector3 target=hero.position;
            var mark=hero.position;
            int stopped=0;
            int attempted=0;
            var monitor=new PlayWatch();
            void Flag(string label,Vector3 position)=>ShotEvent("candidate "+label+" at "+position.ToString("F3"));
            bool wrong=false;
            driveTest=true;
            Time.captureDeltaTime=.08f;
            // A second camera observes the same simulation, with no changes to
            // controls, culling of the play camera, time scale or actor poses.
            var observer=new GameObject("Contact review").AddComponent<Camera>();
            observer.enabled=false;
            observer.CopyFrom(view);
            observer.enabled=false;
            observer.depth=-5;
            observer.fieldOfView=51;
            observer.nearClipPlane=.042f;
            var rt=new RenderTexture(640,360,24);
            observer.targetTexture=rt;
            observer.aspect=16f/9;
            var shot=new Texture2D(640,360,TextureFormat.RGB24,false);
            string folder=Environment.GetEnvironmentVariable("CAPTURE_DIR");
            string recording=null;
            // Inspect the painted UI after render, before input. The icon in
            // the top corner must never be accepted as the whole illustration.
            void ChoiceEvidence(string phase)
            {
                if(seen.Contains(phase)) return;
                var rows=new List<string>();
                var corners=new Vector3[4];
                foreach(var image in profileLayer.GetComponentsInChildren<UnityEngine.UI.RawImage>())
                {
                    if(image.name!="Destination photo" || !image.isActiveAndEnabled) continue;
                    if(!image.texture || image.canvasRenderer.cull)
                        throw new InvalidOperationException("Missing or culled image "+phase);
                    image.rectTransform.GetWorldCorners(corners);
                    int x0=Mathf.RoundToInt(corners[0].x),x1=Mathf.RoundToInt(corners[2].x);
                    int y0=Screen.height-Mathf.RoundToInt(corners[2].y),y1=Screen.height-Mathf.RoundToInt(corners[0].y);
                    rows.Add($"{x0},{y0},{x1},{y1}");
                }
                Capture(phase);
                if(rows.Count!=2) throw new InvalidOperationException(phase+" expected two visible illustrations, got "+rows.Count);
                System.IO.File.WriteAllLines(System.IO.Path.Combine(folder,prefix+phase+".csv"),rows);
            }
            void RecordMotion()
            {
                if(recording!=null)
                {
                    var old=RenderTexture.active;
                    RenderTexture.active=rt;
                    shot.ReadPixels(new Rect(0,0,640,360),0,0,false);
                    shot.Apply(false,false);
                    RenderTexture.active=old;
                    string file=prefix+recording+"-"+Time.frameCount.ToString("D5")+".jpg";
                    System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,file),shot.EncodeToJPG(91));
                    System.IO.File.AppendAllText(System.IO.Path.Combine(folder,prefix+"motion.csv"),
                        FormattableString.Invariant($"{file},{Time.time:F4},{Time.deltaTime:F4}\n"));
                }
                bool demo=Step==TaskId.Pool && busy && demonstration!=null;
                bool bed=Step==TaskId.Sleep && busy;
                recording=cartMoving?"Trolley":bed?"Bed":demo?"Lesson":null;
                contactCamera=observer.enabled=recording!=null;
                if(!observer.enabled) return;
                var at=bed?Bedroom.Bed+new Vector3(.21f,.81f,0):
                    tank.position+Vector3.up*.89f+tank.forward*.37f;
                var offset=bed?new Vector3(1.48f,1.24f,1.24f):new Vector3(.17f,.49f,2.27f);
                observer.transform.SetPositionAndRotation(at+offset, Quaternion.LookRotation(-offset));
            }
            for(int tick=0;tick<5400;tick++)
            {
                yield return frame;
                RecordMotion();
                monitor.Poll(this,Flag,true);
                testStick=Vector2.zero;
                string status=$"{Step} guide={Guide} sorted={story.sorted} plan={story.waterPlan} {mode} busy={busy} {dayPanel}:{dayIndex} {demonstration?.Index} {tool} lesson={lesson} outcome={isWhatIfPreview} review={review.Waiting} pending={story.pendingReview} gate={gateScene}";
                if(status!=last || tick%65==0)
                {
                    ShotEvent($"day {prefix}{status} hero={hero.position:F2} aim={target:F2} stair={stair}/{uphill}");
                    if(last!=status) { unchanged=0; stopped=0; }
                    last=status;
                }
                if(++unchanged>440) throw new InvalidOperationException("Stuck "+status+" at "+hero.position+" toward "+target);
                if(!story.Valid() || !onMission) throw new InvalidOperationException("Invalid save "+status);
                if(Step==TaskId.Collection && !busy)
                {
                    var saved=LoadStory();
                    if(!saved.Valid() || saved.task!=Step || !saved.GreenKey || saved.Deposits!=5 ||
                       !saved.Restored || saved.pendingReview!=0 || !favaPods.gameObject.activeInHierarchy ||
                       !seen.Contains("Rocket") || !seen.Contains("Fava") || !seen.Contains("Bloom") || !seen.Contains("Pods") || !seen.Contains("Omar") || !seen.Contains("Saeed") || !wrong)
                        throw new InvalidOperationException("End of C02 incomplete");
                    if(!DayOneDone || MissionGoal()!="AfterGarden" || Flat(hero.position,Plot)<1 ||
                       !seen.Contains("Stamp") || !seen.Contains("DayEnd"))
                        throw new InvalidOperationException("Wrong end of day");
                    for(int j=0;j<8;j++) yield return frame;
                    Capture("Complete");
                    ShotEvent("watch "+monitor.Summary);
                    monitor.Release();
                    observer.enabled=false;
                    observer.targetTexture=null;
                    rt.Release();
                    Destroy(observer.gameObject);Destroy(rt);Destroy(shot);
                    ShotEvent("PASS connected "+prefix+"C01-C02 saved five items, Green Key, planted and watered through weeks");
                    driveTest=false;
                    yield break;
                }
                if(Step>=TaskId.Fill && Step<TaskId.Visit && (rowLeaves[0].gameObject.activeInHierarchy ||
                    rowLeaves[1].gameObject.activeInHierarchy || rowShoots[0].gameObject.activeInHierarchy ||
                    rowShoots[1].gameObject.activeInHierarchy)) throw new InvalidOperationException("Premature foliage");
                if(dayPanel!=DayPanel.None)
                {
                    if(paintedDay!=dayRevision || unchanged<3) continue;
                    if(dayPanel is DayPanel.Saeed or DayPanel.Omar)
                    {
                        if(!gateScene || !storyCamera) throw new InvalidOperationException("Missing gate scene");
                        if(unchanged==25) Capture(dayPanel.ToString());
                        if(unchanged<69) continue;
                    }
                    if(dayPanel==DayPanel.Seeds)
                    {
                        int expected=dayIndex==0?0:confirmedGrade==1?1:2;
                        if(sownMask!=expected || dayIndex==0 && DayLine!="SeedChoice")
                            throw new InvalidOperationException("Seed order");
                        if(dayIndex==1) Capture("FirstRow");
                    }
                    Capture(dayPanel.ToString());
                    if(dayPanel==DayPanel.Order)
                    {
                        if(!wrong)
                        {
                            if(orderHint || dayRetry || DayLine!="NextPlantStep") throw new InvalidOperationException("Answer exposed");
                            tap(1102);
                            wrong=true;
                            continue;
                        }
                        if(dayIndex==0)
                        {
                            if(!dayRetry) throw new InvalidOperationException("No retry");
                            Capture("OrderHint");
                        }
                        if(dayIndex==1 && confirmedGrade==1)
                        {
                            if(!orderHint) continue;
                            if(orderIdle<6) throw new InvalidOperationException("Early hint");
                            Capture("TimedHint");
                        }
                    }
                    int input=dayPanel switch
                    {
                        DayPanel.Order=>dayIndex,
                        DayPanel.Seeds=>confirmedGrade==1?dayIndex:1-dayIndex,
                        DayPanel.Drain=>1,
                        DayPanel.Water when dayIndex==2=>1,
                        _=>0
                    };
                    tap(1100+input);
                    continue;
                }
                if(demonstration!=null) { Press(822); continue; }
                if(review.Waiting)
                {
                    if(Has(891)) ChoiceEvidence("Compare");
                    Press(891);
                    continue;
                }
                if(busy)
                {
                    if(Step==TaskId.Irrigate && streams[0] && streams[0].enabled && streams[0].widthMultiplier>.010f) Capture("Pour");
                    if(lesson==9 && filmTime>.24f)
                    {
                        if(Step!=TaskId.PlantKit || !LoadStory().GreenKey) throw new InvalidOperationException("Green key timing");
                        Capture("Stamp");
                    }
                    if(lesson==5 && filmTime>.24f) Capture("DayEnd");
                    if(gateScene && unchanged==26) Capture("Approach");
                    if(Step==TaskId.Pump && story.waterPlan==3 && unchanged==31) Capture("Grandpa");
                    if(Step==TaskId.Visit && storyCamera && filmTime<1)
                    {
                        float d=CropDay(filmTime);
                        if(d>6 && d<8) Capture("Rocket");
                        if(d>12 && d<15) Capture("Fava");
                        if(d>57 && d<65)
                        {
                            if(!weeksCue || dayKey!="WeeksTogether" || !Has(986))
                                throw new InvalidOperationException("Calendar narration");
                            Capture("Bloom");
                        }
                        if(d>74) Capture("Pods");
                    }
                    continue;
                }
                if(mode==ScreenMode.Sorting) { Capture("Sort"); Press(20+story.carried%3); continue; }
                if(mode==ScreenMode.Decision)
                {
                    if(selectedOption<0 && Has(40)) ChoiceEvidence("Choice");
                    Press(selectedOption<0?40:42);
                    continue;
                }
                if(mode==ScreenMode.Inventory) { Press(10+Array.IndexOf(StoryTools,Needed)); continue; }
                if(mode!=ScreenMode.Play) continue;
                if(Guide==1)
                {
                    Capture("Envelope");
                    // Give the opening its reading time before simulating a tap.
                    if(unchanged<22) continue;
                }
                if(Guide==2) { Capture("Reply"); Press(3); continue; }
                if(Guide is 4 or 5 or 6 || Introducing) { Press(883); continue; }
                if(Guide==3) continue;
                if(Needed!=Tool.Hand && Needed!=tool) { Press(7); continue; }
                if(AtGoal || NearbyScrap()>=0)
                {
                    if(Step==TaskId.Pump && story.waterPlan==3 && !AdultReady) continue;
                    if(Has(8)) { Capture("At"+Step); tap(8); }
                    continue;
                }
                if(dayTrail && trail && trail.gameObject.activeSelf && pathMesh.vertexCount>32)
                {
                    if(Step==TaskId.Door) Capture("BedroomPath");
                    if(Step==TaskId.PlantKit) Capture("YardPath");
                }
                target=LeadPoint();
                if(Step==TaskId.Door || Step==TaskId.Visit)
                {
                    if(Step==TaskId.Visit && attempted==0) { stair=0; attempted++; }
                    if(stair<stairs.Length && Flat(hero.position,stairs[stair])<.19f) stair++;
                    if(stair<stairs.Length) target=stairs[stair];
                    else if(Step==TaskId.Door) target=Bedroom.Door;
                }
                if(Step==TaskId.Sleep)
                {
                    if(uphill>=0 && Flat(hero.position,stairs[uphill])<.19f) uphill--;
                    target=uphill<0?Bedroom.Bedside:stairs[uphill];
                }
                var delta=target-hero.position;
                delta.y=0;
                // Real stick recovery for a crowded turn, without moving the capsule
                // through a wall or bypassing a checkpoint.
                if(Flat(hero.position,mark)>.25f) { mark=hero.position; stopped=0; }
                if(++stopped>18)
                {
                    if(stopped%16==3) RouteToGoal(false);
                    int beat=stopped%32;
                    if(beat<8) delta=Quaternion.Euler(0,beat<4?124:85,0)*delta;
                    else if(beat>=16 && beat<24) delta=Quaternion.Euler(0,beat<20?-124:-85,0)*delta;
                }
                // Counter camera yaw smoothing. Slow down for tight turns and door frames.
                float heading=Mathf.LerpAngle(yaw,desiredYaw,1-Mathf.Exp(-20f*Time.deltaTime));
                var local=Quaternion.Euler(0,-heading,0)*delta.normalized;
                testStick=new Vector2(local.x,local.z)*(delta.magnitude<.52f?.51f:.98f);
            }
            throw new InvalidOperationException("Full day exceeded frame limit");
        }
    }
}

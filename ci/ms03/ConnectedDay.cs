using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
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
            for(int tick=0;tick<5400;tick++)
            {
                yield return frame;
                monitor.Poll(this,Flag,true);
                testStick=Vector2.zero;
                string status=$"{Step} guide={Guide} sorted={story.sorted} plan={story.waterPlan} {mode} busy={busy} {dayPanel}:{dayIndex} {demonstration?.Index} {tool}";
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
                if(review.Waiting) { Press(891); continue; }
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
                if(mode==ScreenMode.Decision) { Press(selectedOption<0?40:42); continue; }
                if(mode==ScreenMode.Inventory) { Press(10+Array.IndexOf(StoryTools,Needed)); continue; }
                if(mode!=ScreenMode.Play) continue;
                if(Guide==1) Capture("Envelope");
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

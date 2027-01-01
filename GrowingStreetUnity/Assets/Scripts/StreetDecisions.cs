using System.Collections;
using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        static Vector3 Observer=>Pool+new Vector3(1.21f,.024f,-.56f);
        bool WaterChoice=>Step==TaskId.Pump;
        int DecisionId=>WaterChoice?Restoration.WaterDecision:story.delivered;
        static readonly string[] WaterGoals={"Choose a route","Go to Grandpa","Go to the river","Follow Grandpa"};
        static readonly string[] WaterActions={"Choose","Ask","Dump","Watch"};
        static readonly string[] Healthy={"Paper collected","Bottles collected","Clear drain","Tank collected","Clean ground"};
        static readonly string[] Risks={"Smoke","Plastic in water","Blocked drain","Dirty water"};
        readonly RenderTexture[] cards=new RenderTexture[2];
        int selectedOption=-1, filmKind;
        readonly ReviewInput review=new();
        int comparing=>review.Decision;
        bool filmHeld;
        bool CanPauseFilm=>negative && playback!=null && comparing<0;
        bool ButtonsActive=>weeksCue || dayPanel!=DayPanel.None || CanPauseFilm || review.AllowsButtons(busy,demonstration!=null);

        void ToggleFilm()
        {
            if(!CanPauseFilm) return;
            filmHeld=!filmHeld;
            buttons.Clear();
            touchButtons.Clear();
        }

        void TraceReview(string phase,int decision)
        {
#if DEVELOPMENT_BUILD && (UNITY_ANDROID || ZAR3A_CAPTURE) && !UNITY_EDITOR
            PhoneTrace(phase,decision);
#endif
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
            Debug.Log($"WhatIf {phase} frame={Time.frameCount} t={Time.realtimeSinceStartup:F3} id={decision} task={Step} water={story.waterPlan} delivered={story.delivered} seen={story.seen} pending={story.pendingReview} points={story.Points} waiting={review.Waiting} buttons={buttons.Count} presses={touchButtons.Count} held={filmHeld}");
#endif
        }

        bool StillReady(int i)=>cards[i] && cards[i].IsCreated();
        bool PrepareStill(int slot)
        {
            try
            {
                if(!cards[slot])
                {
                    // Destination photos are opaque, including sky and fully shaded surfaces.
                    var format=SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGB565)?
                        RenderTextureFormat.RGB565:RenderTextureFormat.Default;
                    cards[slot]=new RenderTexture(384,240,16,format){name="Destination "+slot};
                }
                return StillReady(slot) || cards[slot].Create();
            }
            catch(System.Exception error) { Debug.LogException(error); return false; }
        }

        void AnswerReview(bool replay)
        {
            if(!review.Release(replay)) return;
            buttons.Clear();
            touchButtons.Clear();
        }

        // Render a pair of views through URP for one frame only. No synchronous
        // readback, continuous minimap cameras or duplicated destination assets.
        IEnumerator Photograph(int slot,Vector3 from,Vector3 aim,float fov=47)
        {
            TraceReview(slot==0?"photo0-start":"photo1-start",comparing);
            if(!PrepareStill(slot))
            {
                TraceReview(slot==0?"photo0-unavailable":"photo1-unavailable",comparing);
                yield break;
            }
            GameObject cameraObject=null;
            Camera cam=null;
            try
            {
                try
                {
                    cameraObject=new GameObject("Choice still");
                    cameraObject.transform.SetParent(transform,false);
                    cam=cameraObject.AddComponent<Camera>();
                    cam.CopyFrom(view);
                    cam.cullingMask=~0;
                    cam.allowMSAA=false;
                    cam.allowHDR=false;
                    cam.targetTexture=cards[slot];
                    cam.rect=new Rect(0,0,1,1);
                    cam.aspect=1.6f;
                    cam.fieldOfView=fov;
                    cam.depth=view.depth-5;
                    cam.transform.SetPositionAndRotation(from,Quaternion.LookRotation(aim-from));
                    cam.ResetProjectionMatrix();
                    cam.enabled=true;
                }
                catch(System.Exception error)
                {
                    Debug.LogException(error);
                    if(cards[slot]) cards[slot].Release();
                    yield break;
                }
                // A choice can open in Awake before the first camera pass. Do not
                // tear down the still camera on the first Update of the same frame.
                yield return new WaitForEndOfFrame();
            }
            finally
            {
                if(cam) { cam.enabled=false; cam.targetTexture=null; }
                if(cameraObject) Destroy(cameraObject);
                TraceReview(slot==0?"photo0-end":"photo1-end",comparing);
            }
        }

        void DestinationPhoto(int slot,int decision,bool service)
        {
            if(!service)
            {
                if(Restoration.Film(decision) is 1 or 3)
                    StartCoroutine(Photograph(slot,RiverView+new Vector3(.79f,1.74f,-1.89f),RiverScene,53));
                else
                {
                    var at=decision==0?Lookouts[0]:Lookouts[2]+Vector3.right*1.63f;
                    StartCoroutine(Photograph(slot,at+new Vector3(.89f,1.33f,1.42f),at,56));
                }
                return;
            }
            if(decision==4)
            {
                var grandpa=neighbours[2];
                var p=grandpa.position+Vector3.up*1.31f;
                StartCoroutine(Photograph(slot,p+grandpa.forward*1.24f+Vector3.up*.16f,p));
            }
            else
            {
                var p=Desk(decision)+Vector3.up*.56f;
                var side=decision<2?Vector3.forward:decision==2?Vector3.left:Vector3.right;
                StartCoroutine(Photograph(slot,p+side*1.92f+Vector3.up*.46f,p,44));
            }
        }

        void OfferDecision()
        {
            selectedOption=-1;
            mode=ScreenMode.Decision;
            for(int i=0;i<2;i++) DestinationPhoto(i,DecisionId,i==(DecisionId&1));
        }

        void PreviewRoute(int slot)
        {
            if(selectedOption==slot) return;
            selectedOption=slot;
            // A second finger may still be holding Go for the previous card.
            touchButtons.Clear();
        }

        static string OutcomeCaption(int decision,bool service)
        {
            return service?Healthy[decision]:Risks[Restoration.Film(decision)];
        }

        // Draw only in the card. No world changes, film playback or checkpoint.
        void DrawPrediction(Rect picture,int decision,bool service,System.Action<Rect,Color,float> paint=null)
        {
            float h=picture.height;
            if(paint==null)
            {
                Fill(picture,Ink,.05f*h);
                DrawText(Area(picture,.03f,0,.94f,.23f),null,"What if?",.17f*h,Sand,true);
                DrawText(Area(picture,.02f,.73f,.96f,.26f),null,OutcomeCaption(decision,service),.19f*h,Ivory,true);
            }

            Rect scene=Around(picture.center,.51f*h);
            float wave=.5f+.5f*Mathf.Sin(Time.unscaledTime*3f);
            Color water=new(.25f,.74f,.96f);
            Color mud=new(.72f,.49f,.29f);
            void Box(float x,float y,float w,float height,Color color,float radius=.04f)
            {
                var rect=Area(scene,x,y,w,height);
                if(paint==null) Fill(rect,color,radius*scene.height);
                else paint(rect,color,radius*scene.height);
            }
            void Bottle(float x,float y)
            {
                Box(x+.08f,y,.14f,.13f,Sand);
                Box(x,y+.11f,.30f,.44f,Ivory,.09f);
                Box(x,y+.25f,.30f,.16f,water);
            }

            int film=Restoration.Film(decision);
            if(film==2)
            {
                // Rain passes through the open grate or pools behind the wrapper.
                Box(-.24f,.49f,1.48f,.22f,Ivory);
                for(int i=0;i<6;i++) Box(-.17f+i*.24f,.53f,.14f,.14f,Ink);
                for(int i=0;i<3;i++)
                    Box(.02f+i*.43f,.05f+wave*.14f,.08f,service?.23f:.12f,water);
                if(service)
                    for(int i=0;i<3;i++) Box(.12f+i*.34f,.74f+wave*.06f,.09f,.15f,water);
                else
                {
                    Box(-.25f,.32f,1.5f,.17f,water);
                    Box(.14f,.34f,.72f,.29f,Sand);
                }
            }
            else if(service && film<2)
            {
                float y=.03f+.19f*wave;
                if(film==1) Bottle(.35f,y);
                else
                {
                    Box(.26f,y,.48f,.52f,Ivory);
                    for(int i=0;i<2;i++) Box(.33f,y+.09f+i*.11f,.34f,.04f,Ink);
                }
                Box(.02f,.48f,.96f,.45f,Mint);
                Box(-.05f,.44f,1.1f,.10f,water);
            }
            else if(service)
            {
                // The garden pump fills a sealed tank. Later it leaves on wheels.
                float x=decision==Restoration.WaterDecision?0:.32f*wave-.16f;
                Box(x+.13f,.68f,.25f,.25f,Ivory,.13f);
                Box(x+.62f,.68f,.25f,.25f,Ivory,.13f);
                Box(x+.35f,.04f,.30f,.14f,Mint);
                Box(x-.08f,.16f,1.16f,.61f,Mint,.19f);
                Box(x+.15f,.34f,.70f,.20f,Ink);
                Box(x+.18f,.38f,decision==Restoration.WaterDecision?.32f+.3f*wave:.64f,.12f,mud);
            }
            else if(film==0)
            {
                Box(.14f,.69f,.72f,.20f,Ivory);
                for(int i=0;i<3;i++)
                    Box(.18f+i*.14f,.47f-i*.19f-wave*.08f,.32f+i*.09f,.25f,Color.gray,.13f);
            }
            else
            {
                Box(-.32f,.48f,1.64f,.4f,water,.12f);
                if(film==1) Bottle(.35f,.12f+.1f*wave);
                else
                {
                    Box(.38f,.06f,.24f,.58f,mud);
                    Box(.23f-.22f*wave,.48f,.54f+.44f*wave,.24f,mud,.12f);
                }
            }
        }

        void ChoicePictures(Rect r,int decision,bool comparison)
        {
            float h=r.height;
            Fill(Full,new Color(0,.045f,.056f,.67f));
            var top=Area(r,.28f,.044f,.44f,.115f);
            Plate(top,Panel,Edge,.024f*h);
            DrawText(top,null,comparison?"What if?":decision==4?"Dirty water":Materials[decision],.058f*h,Ivory,true);
            for(int i=0;i<2;i++)
            {
                int slot=i;
                Rect card=comparison?Area(r,.058f+.455f*i,.196f,.429f,.552f)
                    :Area(r,.055f,.183f+.307f*i,.89f,.278f);
                bool selected=!comparison && i==selectedOption;
                Plate(card,selected?Sand:Panel,selected?Sand:Edge,h*.026f);
                Rect picture=comparison?Area(card,.028f,.04f,.944f,.705f):Area(card,.014f,.06f,.258f,.88f);
                bool service=comparison?i==0:i==(decision&1);
                Glyph symbol=service?(decision==4?Glyph.Duo:decision==3?Glyph.Phone:Glyph.Dump):
                    Restoration.Film(decision) is 1 or 3?Glyph.River:Glyph.Road;
                if(StillReady(i))
                {
                    Hud.Fit(picture,cards[i]);
                    if(!comparison)
                    {
                        var disc=new Rect(picture.x,picture.y,h*.103f,h*.103f);
                        Fill(disc,Panel,disc.width*.5f);
                        Icon(Inset(disc,h*.017f),symbol,Ivory);
                    }
                }
                else Icon(Around(picture.center,picture.height*.53f),symbol,selected?Ink:Ivory);
                string label=comparison?OutcomeCaption(decision,service):Options[decision*2+i];
                Rect caption=comparison?Area(card,.02f,.766f,.96f,.193f)
                    :Area(card,.285f,.1f,selected?.375f:.69f,.8f);
                DrawText(caption,null,label,.05f*h,selected?Ink:Ivory,true);
                if(selected) DrawPrediction(Area(card,.67f,.045f,.32f,.91f),decision,service);
                if(comparison)
                {
                    var badge=new Rect(card.x+.021f*h,card.y+.021f*h,.095f*h,.095f*h);
                    Fill(badge,i==0?Mint:Sand,h*.048f);
                    if(i==0) Icon(Inset(badge,h*.015f),Glyph.Check,Ink);
                    else DrawText(badge,null,"X",.058f*h,Ink,true);
                }
                else Hit(card,40+i,()=>PreviewRoute(slot));
            }
            if(comparison)
            {
                Button(Area(r,.177f,.797f,.29f,.146f),890,null,"Replay",()=>AnswerReview(true),false,Glyph.Replay);
                Button(Area(r,.537f,.797f,.29f,.146f),891,null,"Continue",()=>AnswerReview(false),true,Glyph.Play);
            }
            else
            {
                if(story.CanReplayChoice(decision))
                    Button(Area(r,.054f,.797f,.265f,.146f),893,null,"Replay",ReplayChoice,false,Glyph.Replay);
                int option=selectedOption;
                if(option>=0)
                    Button(Area(r,.35f,.797f,.30f,.146f),42,null,"Go",()=>ChooseRoute(option),true,Glyph.Play);
                RoundButton(new Rect(r.x,r.y,.12f*h,.12f*h),44,Glyph.Back,Resume);
            }
        }

        void DrawDecision(Rect r)=>ChoicePictures(r,DecisionId,false);

        void ReplayChoice()
        {
            if(busy || playback!=null || mode!=ScreenMode.Decision || !story.CanReplayChoice(DecisionId)) return;
            StartCoroutine(DecisionRun(RevisitOutcome(DecisionId,selectedOption)));
        }

        // Play the existing animation without invoking the travel, payment or retry transitions.
        IEnumerator RevisitOutcome(int decision,int selection)
        {
            busy=true;
            buttons.Clear();
            touchButtons.Clear();
            Resume();
            yield return DecisionPlayback.OptionalReplay(Simulation(Restoration.Film(decision)),PictureFailed,()=>FilmDelta);
            storyCamera=false;
            ResetBoom();
            OfferDecision();
            selectedOption=selection;
            busy=false;
        }

        void ChooseRoute(int option)
        {
            if(busy || mode!=ScreenMode.Decision || !AtGoal || option!=selectedOption || option<0 || option>1) return;
            Resume();
            Checkpoint(WaterChoice?TaskId.Pump:TaskId.Choose,option);
        }

        bool ClearRequest()
        {
            var up=Vector3.up*.92f;
            return !Physics.Linecast(hero.position+up,Goal+up,out var hit,1,QueryTriggerInteraction.Ignore)
                || hit.transform==neighbours[2] || hit.transform.IsChildOf(neighbours[2]);
        }

        readonly PatioRoute escort=new();
        float adultSurvey;
        bool AdultReady=>cartParked && !cartMoving && Flat(neighbours[2].position,PumpSide)<.015f;
        bool returningAdult;

        // Handle, palms, wheels and operator share the same transform during the turn.
        void Transport(Transform actor,FamilyRig rig,Vector3 at,Quaternion facing)
        {
            Vector3 previous=actor.position;
            float before=actor.eulerAngles.y;
            float roll=Vector3.Dot(at+TrolleyFloor-tank.position,tank.forward)/.079f;
            float turn=Mathf.DeltaAngle(tank.eulerAngles.y,facing.eulerAngles.y)*Mathf.Deg2Rad;
            foreach(var wheel in casters)
                wheel.Rotate((roll-turn*wheel.localPosition.x/.079f)*Mathf.Rad2Deg,0,0);
            tank.SetPositionAndRotation(at+TrolleyFloor,facing);
            actor.SetPositionAndRotation(tank.position+tank.forward*PusherGap,
                facing*Quaternion.Euler(0,180,0));
            rig.Travel(actor.position-previous,Mathf.DeltaAngle(before,actor.eulerAngles.y)/
                Mathf.Max(.001f,Time.deltaTime),levelPatio:true,trolley:true);
            rig.PushBar(tank);
        }

        void PushToPump(Transform actor,FamilyRig rig)
        {
            var previous=tank.position-TrolleyFloor;
            var next=Vector3.MoveTowards(previous,TankBase,.82f*Time.deltaTime);
            var angle=tank.rotation;
            if(Flat(next,TankBase)<.001f)
                angle=Quaternion.RotateTowards(angle,Quaternion.identity,76*Time.deltaTime);
            var behind=next+angle*Vector3.forward*PusherGap;
            if(Flat(hero.position,next)<.85f || Flat(hero.position,behind)<.64f)
            {
                rig.Idle(Time.time,1);
                rig.PushBar(tank);
                return;
            }
            Transport(actor,rig,next,angle);
            if(Flat(next,TankBase)>.001f || Quaternion.Angle(angle,Quaternion.identity)>.01f) return;
            cartMoving=false;
            cartParked=true;
            deliveryHose.gameObject.SetActive(true);
            DeployHose(0);
            adultSurvey=surveyAt=0;
        }

        void MoveAdult()
        {
            var adult=neighbours[2];
            var rig=residents[2];
            if(cartMoving) { PushToPump(adult,rig); return; }
            var end=returningAdult?walks[2].path[walks[2].next]:cartParked?PumpSide:PickupStand;
            if(Flat(adult.position,end)<.105f)
            {
                if(returningAdult) { returningAdult=false; return; }
                if(!cartParked)
                {
                    var face=Quaternion.Euler(0,90,0);
                    var offset=Vector3.MoveTowards(adult.position,end,.51f*Time.deltaTime)-adult.position;
                    adult.position+=offset;
                    adult.rotation=Quaternion.RotateTowards(adult.rotation,face,Time.deltaTime*186);
                    rig.Travel(offset,0,levelPatio:true);
                    if(Flat(adult.position,end)<.002f && Quaternion.Angle(adult.rotation,face)<1)
                        cartMoving=true;
                    return;
                }
                var step=Vector3.MoveTowards(adult.position,end,.51f*Time.deltaTime)-adult.position;
                adult.position+=step;
                adult.rotation=Quaternion.RotateTowards(adult.rotation,Quaternion.Euler(0,PumpYaw,0),Time.deltaTime*166);
                rig.Travel(step,0,levelPatio:true);
                return;
            }
            if(Time.time>=adultSurvey)
            {
                Survey(escort,adult);
                if(returningAdult)
                {
                    // Extra elbow and cane clearance on the bend past the ficus.
                    var trunk=Canopy.PatioTrees[0]+new Vector3(.1f,0,.05f);
                    escort.Block(trunk.x,trunk.z,.26f,.26f,.52f);
                }
                escort.Block(hero.position.x,hero.position.z,.24f,.24f);
                escort.Plan(end.x,end.z);
                adultSurvey=Time.time+.4f;
            }
            int cell=escort.Start(adult.position.x,adult.position.z);
            if(cell<0) { rig.Idle(Time.time,1); return; }
            int next=escort.Next(cell);
            Vector3 corner=next==cell?end:RoutePoint(next);
            if(Flat(adult.position,RoutePoint(cell))>.27f) corner=RoutePoint(cell);
            Vector3 delta=corner-adult.position;
            delta.y=0;
            float previous=adult.eulerAngles.y;
            if(delta.sqrMagnitude>.0001f)
                adult.rotation=Quaternion.RotateTowards(adult.rotation,Quaternion.LookRotation(delta),Time.deltaTime*192);
            Vector3 shift=Vector3.ClampMagnitude(delta,Time.deltaTime*1.24f);
            if(Vector3.Dot(adult.forward,delta.normalized)<.66f ||
                Flat(hero.position,adult.position+shift)<.59f) shift=Vector3.zero;
            adult.position+=shift;
            rig.Travel(shift,Mathf.DeltaAngle(previous,adult.eulerAngles.y)/Mathf.Max(.001f,Time.deltaTime),levelPatio:true);
        }

        IEnumerator WaterDecision()
        {
            const int water=Restoration.WaterDecision;
            switch(story.waterPlan)
            {
                case 0: OfferDecision(); yield break;
                case 1:
                    bool restoreFirst=first;
                    if(restoreFirst) ToggleCamera();
                    var adult=neighbours[2];
                    for(float t=0;t<1;t+=Time.deltaTime/1.56f)
                    {
                        Vector3 facing=adult.position-hero.position;
                        facing.y=0;
                        if(facing.sqrMagnitude>.001f)
                        {
                            hero.rotation=Quaternion.RotateTowards(hero.rotation,Quaternion.LookRotation(facing),Time.deltaTime*184);
                            adult.rotation=Quaternion.RotateTowards(adult.rotation,Quaternion.LookRotation(-facing),Time.deltaTime*184);
                        }
                        hamza.RightArm.localRotation=Quaternion.Euler(-61*Mathf.Sin(t*Mathf.PI),0,15);
                        residents[2].Head.localRotation=Quaternion.Euler(15*Mathf.Sin(t*2*Mathf.PI),0,0);
                        var centre=(hero.position+adult.position)*.5f+Vector3.up;
                        Shot(centre+adult.right*2.46f+Vector3.up*.52f,centre,55);
                        yield return null;
                    }
                    hamza.ResetPose();
                    if(restoreFirst) ToggleCamera();
                    adultSurvey=0;
                    Checkpoint(TaskId.Pump,2);
                    break;
                case 2:
                    yield return WrongTurn(water);
                    break;
                case 3:
                    if(!AdultReady || !AtGoal) yield break;
                    for(float t=0;t<.5f;t+=Time.deltaTime)
                    {
                        neighbours[2].rotation=Quaternion.RotateTowards(neighbours[2].rotation,Quaternion.Euler(0,PumpYaw,0),Time.deltaTime*372);
                        yield return null;
                    }
                    yield return PumpView(true);
                    residents[2].ResetPose();
                    Checkpoint(TaskId.Pump,3);
                    returningAdult=true;
                    if(story.GreenKey) yield return Lesson(9,2.8f);
                    adultSurvey=0;
                    yield return Review(water);
                    break;
            }
        }

        static float FilmDelta=>Mathf.Min(.1f,Time.unscaledDeltaTime);
        Transform imaginarySet;

        // Unity normally schedules nested yields independently. Keep decision
        // children together so an exception cannot strand the parent in busy.
        // The timer excludes a child reading the comparison or a suspended app.
        DecisionPlayback playback;
        bool interruptedDecision,applicationPaused,showDecisionRecovery;

        void OnApplicationPause(bool paused)
        {
            applicationPaused=paused;
            if(paused) SyncDayVoice(null);
#if DEVELOPMENT_BUILD && (UNITY_ANDROID || ZAR3A_CAPTURE) && !UNITY_EDITOR
            skipPhoneFrame=true;
            if(paused) sheet?.Flush();
#endif
            if(playback!=null) TraceReview(paused?"pause":"resume",comparing);
            if(!paused) return;
            OnApplicationFocus(false);
            RetryCheckpoint(true);
        }

        void OnDisable()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
            EndCapture();
#endif
            if(playback==null) return;
            // Unity may stop the coroutine without ever resuming its wait loop.
            interruptedDecision=true;
            CancelDecision();
        }

        void OnEnable()
        {
            if(!interruptedDecision) return;
            interruptedDecision=false;
            RecoverDecision();
        }

        void CancelDecision()
        {
            var previous=playback;
            playback=null;
            try { previous?.Dispose(); }
            catch(System.Exception error) { Debug.LogException(error); }
            if(imaginarySet)
            {
                imaginarySet.gameObject.SetActive(false);
                Destroy(imaginarySet.gameObject);
            }
            review.Reset();
            buttons.Clear();
            touchButtons.Clear();
            filmHeld=negative=storyCamera=busy=false;
            outcomeLabel=null;
            cutFade=lesson=0;
        }

        void RecoverDecision()
        {
            story=LoadStory();
            StopMoving();
            ResetBoom();
            Home();
            SelectPage(LobbyPage.Play);
            showDecisionRecovery=true;
        }

        IEnumerator DecisionRun(IEnumerator action)
        {
            if(playback!=null) yield break;
            var run=playback=new DecisionPlayback(action);
            while(playback==run)
            {
                if(applicationPaused || filmHeld) { yield return null; continue; }
                object frame;
                try
                {
                    if(!run.Next(FilmDelta,review.Waiting,out frame))
                    {
                        playback=null;
                        yield break;
                    }
                }
                catch(System.Exception error)
                {
                    TraceReview("recover",comparing);
                    Debug.LogException(error);
                    CancelDecision();
                    RecoverDecision();
                    yield break;
                }
                yield return frame;
            }
        }

        IEnumerator WatchOnce(int decision)
        {
            yield return Simulation(Restoration.Film(decision));
            // Losing focus at the comparison must not force a second playback.
            string before=JsonUtility.ToJson(story);
            if(story.RecordFilm(decision)) PersistStory(before);
        }

        IEnumerator WrongTurn(int decision)
        {
            TraceReview("retry",decision);
            // Repeated choices show the brief symbolic response only. The
            // first visit and the alternate preview share the complete film.
            if(story.AtRiverBranch && story.Watched(decision))
                yield return RiverTransition(Restoration.Film(decision));
            if(!story.Watched(decision)) yield return WatchOnce(decision);
            negative=false;
            for(float t=0;t<1;t+=FilmDelta*3) { cutFade=t; yield return null; }
            cutFade=1;
            storyCamera=false;
            bool water=decision==4;
            StopMoving();
            body.enabled=false;
            hero.position=(water?Observer:Station)+Vector3.up*.042f;
            body.enabled=true;
            Equip(Tool.Hand);
            ResetBoom();
            Physics.SyncTransforms();
            Checkpoint(water?TaskId.Pump:TaskId.Travel,water?4:-1);
            for(float t=0;t<1;t+=FilmDelta*3) { cutFade=1-t; yield return null; }
            cutFade=0;
            yield return Lesson(8,1.36f);
            OfferDecision();
        }

        IEnumerator ResumeReview()
        {
            busy=true;
            StopMoving();
            yield return Review(story.pendingReview-1);
            busy=false;
            if(story.Complete) Home();
        }

        void PictureFailed(System.Exception error)
        {
            Debug.LogWarning("Optional What If presentation interrupted. "+error.Message);
            if(imaginarySet)
            {
                imaginarySet.gameObject.SetActive(false);
                Destroy(imaginarySet.gameObject);
                imaginarySet=null;
            }
            if(cards[1]) cards[1].Release();
            negative=false;
            outcomeLabel=null;
            cutFade=0;
        }

        // The still is optional even when the film itself is required.
        // Drop only the failed slot. In particular, keep a live clinic set
        // intact if the preceding river photograph fails.
        IEnumerator ReviewPhoto(int slot,Vector3 from,Vector3 aim,float fov)
        {
            yield return DecisionPlayback.OptionalStill(Photograph(slot,from,aim,fov),
                error=>DiscardPhoto(slot,error));
        }

        void DiscardPhoto(int slot,System.Exception error)
        {
            Debug.LogWarning("What If card "+slot+" using its icon. "+error.Message);
            if(cards[slot]) cards[slot].Release();
        }

        IEnumerator Review(int decision)
        {
            if(story.pendingReview!=decision+1) yield break;
            int film=Restoration.Film(decision);
            bool useIcon=false;
            void Fallback(System.Exception error)
            {
                useIcon=true;
                PictureFailed(error);
            }
            // The attendant has already removed the tank at decision 3.
            // Frame the cleared garden rather than photographing an empty trolley socket.
            Vector3 aim=decision==4?Pool:decision==3?Vector3.Lerp(Plot,Pool,.45f)+Vector3.up*.42f:Desk(decision)+Vector3.up*.56f;
            if(decision==4) aim=Vector3.Lerp(Pool,TankBase,.40f)+Vector3.up*.23f;
            Vector3 offset=decision==3?new Vector3(2.4f,3.1f,-4.2f):decision==4?new Vector3(3.28f,2.82f,-.57f):
                (decision==2?new Vector3(-1.31f,1.43f,1.18f):new Vector3(1.08f,1.29f,1.32f));
            Shot(aim+offset,aim,48);
            yield return ReviewPhoto(0,eye,subject,lens);
            for(float t=0;t<1.18f;t+=FilmDelta) yield return null;
            if(!story.Watched(decision)) yield return WatchOnce(decision);
            else yield return DecisionPlayback.OptionalStill(RiskStill(film),Fallback);
            while(true)
            {
                Shot(aim+offset,aim,48);
                buttons.Clear();
                touchButtons.Clear();
                review.Open(decision);
                TraceReview("open",decision);
                while(review.Waiting)
                {
                    // After context loss try twice, then keep the labelled
                    // controls usable even if the GPU cannot allocate a still.
                    if(review.RefreshPictures(StillReady(0) && (useIcon || StillReady(1))))
                    {
                        if(!StillReady(0)) yield return ReviewPhoto(0,aim+offset,aim,48);
                        if(review.Waiting && !useIcon && !StillReady(1))
                            yield return DecisionPlayback.OptionalStill(RiskStill(film),Fallback);
                        Shot(aim+offset,aim,48);
                    }
                    yield return null;
                }
                bool replay=review.Replay;
                TraceReview(replay?"replay":"continue",decision);
                review.Reset();
                if(!replay) break;
                yield return DecisionPlayback.OptionalReplay(Simulation(film),Fallback,()=>FilmDelta);
            }
            string before=JsonUtility.ToJson(story);
            if(!story.CloseReview(decision))
                throw new System.InvalidOperationException("Comparison has no matching viewed checkpoint");
            PersistStory(before);
            storyCamera=false;
            ResetBoom();
            if(!story.Complete) RouteToGoal(true);
        }
    }
}

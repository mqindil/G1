using UnityEngine;
using System.Collections;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        float CanLevel=>onMission?(Step==TaskId.Irrigate?1:0):water/3f;
        void SyncProps()
        {
            SyncYard();
            ShowTree();
            ShowResults();
            Pack();
            if(onMission && tool==Tool.Can) ShowCan(CanLevel);
        }

        Tool Needed => Step switch
        {
            TaskId.Pickup or TaskId.Sort=>Tool.Grabber,
            TaskId.Dig or TaskId.Cover=>Tool.Trowel,
            TaskId.Place=>Tool.Sapling,
            TaskId.Fill or TaskId.Irrigate=>Tool.Can,
            _=>Tool.Hand
        };

        bool storyShotActive;
        bool storyCamera
        {
            get=>storyShotActive;
            set
            {
                if(storyShotActive==value) return;
                storyShotActive=value;
                SyncHeroVisibility();
            }
        }
        Vector3 eye,subject;
        float lens;
        void FrameStory()
        {
            view.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(subject-eye));
            view.fieldOfView=lens;
        }
        void Shot(Vector3 camera,Vector3 target,float fov=47)
        {
            if(!storyCamera && !first)
                hamza.Skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
            storyCamera=true;
            SyncHeroVisibility();
            if(nearHand) nearHand.gameObject.SetActive(false);
            eye=camera;
            subject=target;
            lens=fov;
        }

        bool gateScene;
        IEnumerator GateConversation()
        {
            // Keep the checkpoint actors on their routes. The three shot doubles
            // share their skins and have independent pose bones.
            var stage=Group(transform,"CS02 at the gate",new Vector3(0,.024f,StreetDetails.GateZ));
            var vendor=Group(stage,"Saeed",new(-1.64f,0,-1.32f));
            var brother=Group(stage,"Omar",new(-.39f,0,.94f));
            var pupil=Group(stage,"Hamza",new(.4f,0,1.04f));
            // The travelling vendor normally shares a mesh with the distant stall.
            // Lock its full facial grid before borrowing it for the close camera.
            vendorRig.ChooseDetail(seller.position,true);
            var adult=new FamilyRig(vendor,StandIn(vendorRig,stage));
            residents[0].ChooseDetail(neighbours[0].position,true);
            var omar=new FamilyRig(brother,StandIn(residents[0],stage));
            var boy=new FamilyRig(pupil,StandIn(hamza,stage));
            if(boy.Skin.sharedMesh.blendShapeCount>4) boy.Skin.SetBlendShapeWeight(0,100);
            gateScene=true;
            void Look(Vector3 from,Vector3 to,float fov)=>Shot(stage.position+from,stage.position+to,fov);
            void Listen(float t)
            {
                brother.rotation=Quaternion.LookRotation(vendor.position-brother.position);
                pupil.rotation=Quaternion.LookRotation(vendor.position-pupil.position);
                omar.Idle(t,0);
                boy.Idle(t,1);
                omar.Head.localRotation=Quaternion.Euler(-13,0,0);
                boy.Head.localRotation=Quaternion.Euler(-7,0,2);
            }
            try
            {
                for(float t=0;t<3;t+=Time.deltaTime)
                {
                    float u=Ease(t,0,2.61f);
                    Vector3 last=vendor.position;
                    vendor.localPosition=new(Mathf.Lerp(-1.64f,.06f,u),0,-1.32f);
                    vendor.localRotation=Quaternion.Euler(0,90-93*Ease(t,1.89f,2.78f),0);
                    adult.Travel(vendor.position-last,0,levelPatio:true);
                    Listen(t);
                    Look(new(-.8f,1.57f,3.51f),new(-.15f,.8f,0),42);
                    yield return null;
                }
                foreach(var panel in new[]{DayPanel.Saeed,DayPanel.Omar})
                {
                    bool reply=panel==DayPanel.Omar;
                    // The reverse angle starts in front of Saeed. His full-detail
                    // double still intersects the shadow cascades behind the lens.
                    // Keep the shared face intact and cull just this shot's renderer.
                    adult.Skin.forceRenderingOff=reply;
                    var line=DayPrompt(panel);
                    for(float t=0;line.MoveNext();t+=Time.deltaTime)
                    {
                        // Hold the final pose until Next so each child can read or replay.
                        float u=reduceMotion?1:Ease(t,0,5.5f);
                        float wave=Ease(t,.3f,1.2f)*(1-Ease(t,3.6f,5));
                        adult.Idle(t,.8f);
                        Listen(t+3);
                        float syllable=reduceMotion?0:Mathf.Clamp01(.45f+.4f*Mathf.Sin(t*16)+.31f*Mathf.Sin(t*27))*
                            (1-Ease(t,2.8f,3.5f));
                        adult.Emote(reply?.42f:.19f+.69f*Ease(t,2.5f,4.2f),reply?0:wave*.56f,reply?0:.22f,reply?0:syllable);
                        omar.Emote(reply?.94f:.36f,reply?.18f:wave*.7f,0,reply?syllable:0);
                        boy.Emote(reply?.9f:.15f,reply?.12f:.26f,reply?0:.44f,0);
                        adult.Head.localRotation=Quaternion.Euler(11,reply?-6:4,reply?1:-4*wave);
                        if(reply)
                        {
                            omar.LeftArm.localRotation=Quaternion.Euler(-55*wave,0,-19*wave);
                            omar.Head.localRotation*=Quaternion.Euler(4*Mathf.Sin(5*t)*wave,0,3);
                            boy.Head.localRotation=Quaternion.Euler(-2,27*wave,0);
                            Look(new(.02f,1.28f,-1.01f+.12f*u),new(0,.74f,1),42);
                        }
                        else
                        {
                            adult.RightArm.localRotation=Quaternion.Euler(-39*wave,0,17*wave);
                            Look(new(.19f,1.29f,.76f-.10f*u),new(.04f,1.10f,-1.32f),42);
                        }
                        yield return line.Current;
                    }
                }
            }
            finally
            {
                stage.gameObject.SetActive(false);
                RestoreActors();
                Destroy(stage.gameObject);
                gateScene=storyCamera=false;
            }
        }

        IEnumerator GardenStory(TaskId step)
        {
            if(Needed!=Tool.Hand && Needed!=tool)
            {
                busy=false;
                OpenInventory();
                yield break;
            }
            if(Needed==Tool.Hand && tool!=Tool.Hand) Equip(Tool.Hand);
            switch(step)
            {
                case TaskId.Garden:
                    yield return SurveyGarden();
                    Checkpoint(step);
                    break;
                case TaskId.CleanKit:
                    yield return TakeAtDesk();
                    Equip(Tool.Grabber);
                    Checkpoint(step);
                    break;
                case TaskId.Pickup:
                    yield return LiftScrap(piece);
                    break;
                case TaskId.Sort:
                    feedback=false;
                    mode=ScreenMode.Sorting;
                    break;
                case TaskId.Pool:
                    if(story.drainLesson)
                    {
                        Shot(Pool+new Vector3(1.36f,1.54f,-1.14f),Pool+Vector3.up*.05f,49);
                        yield return DayPrompt(DayPanel.Drain);
                    }
                    yield return PumpView(false);
                    Checkpoint(step);
                    OfferDecision();
                    break;
                case TaskId.Collection:
                    yield return Demonstrate(TaskId.Collection);
                    Checkpoint(step);
                    OfferDecision();
                    break;
                case TaskId.Choose:
                    OfferDecision();
                    break;
                case TaskId.Travel:
                    yield return VisitDestination();
                    break;
                case TaskId.PlantKit:
                    if(story.GreenKey)
                    {
                        yield return GateConversation();
                    }
                    yield return TakeAtDesk();
                    yield return Demonstrate(TaskId.PlantKit);
                    if(story.drainLesson)
                    {
                        yield return DayPrompt(DayPanel.Order);
                    }
                    Checkpoint(step);
                    break;
                case TaskId.Dig:
                case TaskId.Place:
                case TaskId.Cover:
                case TaskId.Fill:
                case TaskId.Irrigate:
                    yield return TreeWork(step);
                    // Only teach clean water once the child has covered the roots.
                    if(step==TaskId.Cover && Step==TaskId.Fill)
                        yield return Demonstrate(TaskId.Fill);
                    break;
                case TaskId.Sleep:
                    yield return SleepInRoom();
                    break;
                case TaskId.Visit:
                    yield return Weeks();
                    break;
                case TaskId.Pump:
                    yield return WaterDecision();
                    break;
            }
            storyCamera=false;
        }

        IEnumerator SurveyGarden()
        {
            Vector3 from=view.transform.position;
            Quaternion rot=view.transform.rotation;
            float fov=view.fieldOfView;
            for(float t=0;t<1;t+=Time.deltaTime/3.8f)
            {
                // Show what blocks the planting spot before the collection demo.
                var target=Vector3.Lerp(Pieces[0],Pool,Ease(t,.17f,.44f));
                target=Vector3.Lerp(target,Plot,Ease(t,.49f,.81f));
                float blend=Ease(t,0,.27f);
                var end=target+new Vector3(.25f,3.58f,-2.28f);
                Shot(Vector3.Lerp(from,end,blend),Vector3.Lerp(from+rot*Vector3.forward*3,target,blend),Mathf.Lerp(fov,50,blend));
                filmTime=t;
                yield return null;
            }
            yield return Demonstrate(TaskId.Garden);
            filmTime=1;
            // Finish at the real rack, so the next objective has a visible address.
            for(float t=0;t<1;t+=Time.deltaTime/1.35f)
            {
                Shot(Kiosk+new Vector3(.84f,1.49f,-1.55f+.26f*Ease(t,0,1)),
                     Kiosk+new Vector3(0,1.14f,.68f),49);
                yield return null;
            }
        }

        IEnumerator TakeAtDesk()
        {
            var before=hero.rotation;
            for(float t=0;t<1;t+=Time.deltaTime/1.04f)
            {
                Vector3 dir=Kiosk+Vector3.forward*.68f-hero.position;
                dir.y=0;
                if(dir.sqrMagnitude>.0001f) hero.rotation=Quaternion.Slerp(before,Quaternion.LookRotation(dir),Ease(t,0,.42f));
                float f=Mathf.Sin(Ease(t,.25f,1)*Mathf.PI);
                hamza.Chest.localRotation=Quaternion.Euler(18*f,0,0);
                hamza.RightArm.localRotation=Quaternion.Euler(-69*f,0,4);
                if(t>.67f && Step==TaskId.PlantKit) trowelRack.gameObject.SetActive(false);
                if(t>.67f && Step==TaskId.CleanKit) kitRack.gameObject.SetActive(false);
                yield return null;
            }
            hamza.ResetPose();
            Celebrate();
        }

        IEnumerator LiftScrap(int id)
        {
            Vector3 target=Pieces[id];
            Vector3 delta=target-hero.position;
            delta.y=0;
            // Reach from outside the litter. Move only through the controller.
            if(delta.magnitude<.56f)
            {
                var back=delta.sqrMagnitude>.001f?-delta.normalized:-hero.forward;
                for(float t=0;t<.45f && Flat(hero.position,target)<.69f;t+=Time.deltaTime)
                {
                    Vector3 before=hero.position;
                    MovePlayer((back*1.72f-Vector3.up*4)*Time.deltaTime);
                    hamza.Travel(hero.position-before,0,false);
                    yield return null;
                }
            }
            yield return SettleAt(target,false);
            if(Flat(hero.position,target)>1.08f || Flat(hero.position,target)<.41f) yield break;
            var item=litter[id];
            var initial=item.rotation;
            for(float t=0;t<1;t+=Time.deltaTime/1.18f)
            {
                float reach=Ease(t,0,.46f)*(1-Ease(t,.57f,1));
                OpenClaw(Ease(t,0,.28f)*(1-Ease(t,.39f,.49f)));
                hamza.Crouch(reach*.54f);
                hamza.Chest.localRotation=Quaternion.Euler(27*reach,-10*reach,0);
                workCamera=reach;
                Vector3 idle=first?FirstGrip():hero.TransformPoint(GripOffset);
                var point=Vector3.Lerp(idle,hero.TransformPoint(new Vector3(.152f,.58f,.365f)),reach);
                var aim=Quaternion.LookRotation(target+Vector3.up*.054f-point);
                var angle=Quaternion.Slerp(first?FirstAngle():hero.rotation*Quaternion.Euler(24,8,0),aim,reach);
                hand.SetPositionAndRotation(Vector3.Lerp(idle,target+Vector3.up*.054f-aim*GrabContact,reach),angle);
                if(!first) FitTool();
                if(t>=.42f)
                {
                    float close=Ease(t,.42f,.53f);
                    item.position=Vector3.Lerp(target,grabber.TransformPoint(GrabLoad),close);
                    item.rotation=Quaternion.Slerp(initial,grabber.rotation,close);
                }
                yield return null;
            }
            OpenClaw(0);
            workCamera=0;
            hamza.Crouch(0);
            hamza.Chest.localRotation=Quaternion.identity;
            Checkpoint(TaskId.Pickup,id);
        }

        float sortHintUntil;
        bool feedback;
        void SortInto(int bin)
        {
            if(mode!=ScreenMode.Sorting || busy) return;
            if(bin!=story.carried%3) { feedback=true; sortHintUntil=Time.unscaledTime+1.6f; return; }
            Resume();
            StartCoroutine(Deposit(bin));
        }

        IEnumerator Deposit(int bin)
        {
            busy=true;
            StopMoving();
            touchButtons.Clear();
            int id=story.carried;
            var item=litter[id];
            item.SetParent(transform,true);
            Vector3 p=item.position;
            Quaternion q=item.rotation;
            Vector3 to=SortedSlot(id);
            for(float t=0;t<1;t+=Time.deltaTime/.92f)
            {
                float f=Ease(t,0,1);
                item.SetPositionAndRotation(Vector3.Lerp(p,to,f)+Vector3.up*(.48f*Mathf.Sin(Mathf.PI*f)),Quaternion.Slerp(q,Quaternion.identity,f));
                yield return null;
            }
            if(story.Deposits==story.LitterCount-1) Equip(Tool.Hand);
            Checkpoint(TaskId.Sort,bin);
            Celebrate();
            busy=false;
        }

        IEnumerator PumpView(bool run)
        {
            if(!run) SyncYard();
            if(run && pour) gardenAudio.PlayOneShot(pour,.36f);
            for(float t=0;t<1;t+=FilmDelta/(run?4.44f:1.37f))
            {
                if(!run) Shot(Pool+new Vector3(2.13f,2.48f,-2.47f+t*.69f),Pool+new Vector3(0,.41f,-.32f),58);
                if(!run) caretaker.Idle(Time.time,1);
                if(!run) caretaker.Emote(.19f,0,.35f,0);
                if(run)
                {
                    DeployHose(Ease(t,.01f,.19f)*(1-Ease(t,.93f,1)));
                    Fluid(Ease(t,.20f,.20f+2.5f/4.44f));
                    var adult=residents[2];
                    float reach=Ease(t,.02f,.19f)*(1-Ease(t,.76f,.98f));
                    adult.Crouch(reach);
                    adult.Emote(.87f*Ease(t,.65f,.91f),0,reach*.35f,0);
                    adult.Chest.localRotation=Quaternion.Euler(40*reach,0,0);
                    adult.Grip(Vector3.Lerp(neighbours[2].TransformPoint(new(.24f,.74f,.16f)),
                        SwitchPoint,reach),neighbours[2].rotation);
                    float look=Ease(t,.35f,.80f);
                    Shot(Vector3.Lerp(Pool+new Vector3(2.83f,2.62f,-1.17f),
                        TankBase+new Vector3(1.92f,1.31f,.92f),look),
                        Vector3.Lerp(Pool+new Vector3(0,.46f,-.93f),TankBase+Vector3.up*.627f,look),57-10*look);
                }
                yield return null;
            }
            if(run) { Fluid(1); DeployHose(0); }
            else
            {
                SyncYard(true);
                yield return Demonstrate(TaskId.Pool);
            }
        }
    }
}

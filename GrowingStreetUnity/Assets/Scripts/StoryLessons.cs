using System.Collections;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        LessonSequence demonstration;
        Transform samples, pot, cuttingDemo, tin, lid, crumb, binDemo;

        void DrawLesson(Rect r)
        {
            if(OverlayVisible) return;
            var d=demonstration;
            float h=r.height;
            var title=Area(r,.224f,.012f,.552f,.15f);
            Plate(title,Panel,Edge,h*.027f);
            int index=d.Recapping?d.ShotIndex:d.Index;
            bool result=d.Result && !d.Recapping;
            var number=new Rect(title.x+.015f*h,title.y+.011f*h,h*.091f,h*.091f);
            Fill(number,result?Mint:Sand,.046f*h);
            if(result) Icon(Inset(number,h*.016f),Glyph.Check,Ink);
            else DrawText(number,null,Numbers[index],.062f*h,Ink,true);
            var action=Rect.MinMaxRect(number.xMax+.008f*h,number.y,title.xMax-.018f*h,number.yMax);
            DrawText(action,null,d.Current.label,.057f*h,Ivory,true);
            if(d.Current.motion==Clip.Mornings)
            {
                var day=Area(r,.385f,.177f,.23f,.087f);
                Plate(day,Glass,Rim,h*.02f);
                Icon(Area(day,.035f,.1f,.25f,.8f),Glyph.Sun,Sand);
                DrawText(Area(day,.29f,0,.66f,1),null,d.MotionTime<.5f?"Day 1":"Day 2",h*.049f,Ivory,true);
            }
            if(!d.Recapping)
            {
                var focus=LessonFocus(d.Current,d.MotionTime);
                if(focus.label!=null) Identify(r,focus.point,focus.label);
            }
            else
            {
                var recap=Area(r,.035f,.036f,.144f,.083f);
                Plate(recap,Panel,Edge,.021f*h);
                DrawText(recap,null,"Review",.045f*h,Mint,true);
            }
            float slot=.88f/d.Count;
            for(int i=0;i<d.Count;i++)
            {
                var bar=Area(title,.06f+i*slot,.76f,slot*.91f,.085f);
                Fill(bar,i<index?Mint:Edge,.005f*h);
                if(i==index) Fill(Area(bar,0,0,d.MotionTime,1),Sand,.005f*h);
            }
            if(d.Index>0) Button(Area(r,.027f,.834f,.218f,.15f),820,null,"Previous",()=>LessonInput(-1),false,Glyph.Back);
            Button(Area(r,.26f,.834f,.205f,.15f),821,null,"Replay",()=>LessonInput(0),false,Glyph.Replay);
            if(d.Phase<1) Button(Area(r,.48f,.834f,.20f,.15f),823,null,d.Paused?"Resume":"Pause",d.TogglePause,false,d.Paused?Glyph.Play:Glyph.Pause);
            if(d.CanReview) Button(Area(r,.48f,.834f,.20f,.15f),824,null,"Review",ReviewLesson,false,Glyph.Replay);
            var next=Area(r,.695f,.834f,.278f,.15f);
            string label=result?"Start Task":"Next";
            if(d.Phase>=1) Button(next,822,null,label,()=>LessonInput(1),true,result?Glyph.Play:Glyph.Next);
            else
            {
                Plate(next,Panel,Edge,.04f*h);
                Icon(Area(next,.065f,.25f,.15f,.5f),result?Glyph.Play:Glyph.Next,Edge);
                DrawText(Area(next,.205f,0,.76f,1),null,label,h*.059f,new Color(.8f,.86f,.83f,.65f),true);
            }
        }

        static readonly string[] ScrapNames={"Paper","Plastic bottle","Wrapper"};
        static readonly string[] TrayNames={"Paper bin","Plastic bin","Residual bin"};
        (Vector3 point,string label) LessonFocus(LessonStep step,float t)
        {
            (Vector3 point,string label) focus=default;
            void Point(Vector3 at,string label)=>focus=(at,label);
            switch(step.motion)
            {
                case Clip.Gloves:
                    if(t<.51f) Point(kitRack.position+new Vector3(.215f,.058f,-.121f),"Gloves");
                    else Point(kitRack.position+new Vector3(-.257f,.110f,.012f),"Grabber");
                    break;
                case Clip.Lift:
                    if(t<.58f) Point(litter[step.item].position+Vector3.up*.066f,ScrapNames[step.item]);
                    else Point(hand.TransformPoint(GrabContact-Vector3.forward*.08f),"Grabber");
                    break;
                case Clip.Sort: Point(SortedSlot(step.item)+Vector3.up*.087f,TrayNames[step.item]); break;
                case Clip.StandBack: Point(Pool,"Dirty water"); break;
                case Clip.BringTank: Point(tank.position+Vector3.up*.78f,"Tank"); break;
                case Clip.Supervise: Point(t<.52f?SwitchPoint:Pool,t<.52f?"Pump":"Dirty water"); break;
                case Clip.Sealed: Point(TankBase+Vector3.up*1.14f,"Sealed tank"); break;
                case Clip.Site:
                case Clip.Dig:
                case Clip.Cover:
                    if(t<.46f) Point(held.TransformPoint(ScoopTip*.67f),"Trowel");
                    else Point(demonstration.activity==Practice.Beans?samples.position+Vector3.up*.32f:RootPoint,"Soil");
                    break;
                case Clip.Set:
                    if(t<.43f) Point(tree.position+Vector3.up*.28f,"Fig sapling");
                    else Point(rootBall.position+Vector3.up*.051f,"Roots");
                    break;
                case Clip.Sow: Point(demoSeed.position,"Bean"); break;
                case Clip.Fill: Point(TapOutlet,"Clean water"); break;
                case Clip.Pour: Point(held.TransformPoint(new Vector3(0,-.18f,.045f)),"Watering can"); break;
                case Clip.Pick: Point(demoPod.position,"Ripe bean"); break;
                case Clip.Basket: Point(collectionBasket.position,"Basket"); break;
                case Clip.Reuse: Point(pot.position+Vector3.up*.14f,"Cup"); break;
                case Clip.Recycle: Point(tin.TransformPoint(Vector3.up*.12f),"Tin"); break;
                case Clip.Dispose: Point(binDemo.position+Vector3.up*CounterRim,"Bin"); break;
            }
            return focus;
        }

        void ReviewLesson()
        {
            buttons.Clear();
            touchButtons.Clear();
            demonstration?.ReviewAll();
        }

        void LessonInput(int direction)
        {
            buttons.Clear();
            touchButtons.Clear();
            if(demonstration.Finished) return;
            if(direction<0) demonstration.Previous();
            else if(direction>0) demonstration.Next();
            else demonstration.Replay();
        }

        // While the controller is stopped, borrow the real garden, tool socket and
        // props. Always reconstruct props from the unchanged checkpoint on exit.
        IEnumerator Demonstrate(TaskId task,Practice activity=Practice.Story)
        {
            if(Step!=task) yield break;
            Tool before=tool;
            var supervisor=task==TaskId.Pool?neighbours[2]:null;
            Vector3 home=supervisor?supervisor.position:Vector3.zero;
            Quaternion facing=supervisor?supervisor.rotation:Quaternion.identity;
            var shadows=hamza.Skin.shadowCastingMode;
            bool brief=activity==Practice.Story;
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
            if(capturePending) brief=false;
#endif
            var sequence=new LessonSequence(task,activity,brief);
            bool bed=activity is Practice.Beans or Practice.Harvest;
            bool fig=task is TaskId.PlantKit or TaskId.Fill;
            bool waterEffects=fig || activity==Practice.Beans;
            buttons.Clear();
            touchButtons.Clear();
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
            if(capturePending && inspect!=Inspection.FigPractice) SetInspectionStep(sequence);
#endif
            demonstration=sequence;
            int last=-1;
            try
            {
                if(waterEffects) CreateEffects();
                if(bed) SetUpBedDemo(activity==Practice.Harvest);
                if(activity==Practice.Lunch) SetUpLunchDemo();
                if(task==TaskId.Collection) BuildSamples();
                while(!sequence.Ready(Step,activity) && Step==task)
                {
                    var clip=sequence.Current.motion;
                    if(last!=sequence.ShotIndex)
                    {
                        last=sequence.ShotIndex;
                        if(waterEffects) ResetWaterShot();
                        Equip(clip switch {
                            Clip.Lift or Clip.Sort=>Tool.Grabber,
                            Clip.Sow=>Tool.Seed,
                            Clip.Site or Clip.Dig or Clip.Cover=>Tool.Trowel,
                            Clip.Fill or Clip.Pour=>Tool.Can,
                            _=>Tool.Hand
                        });
                    }
                    float t=sequence.MotionTime;
                    if(task==TaskId.Garden) CollectShot(clip,t);
                    else if(task==TaskId.Pool) PumpShot(clip,t);
                    else if(fig) FigShot(clip,t);
                    else if(bed) BedShot(clip,t);
                    else if(activity==Practice.Lunch) LunchShot(clip,t);
                    else SampleShot(clip,t);
                    // Ease the approach, then hold the final focal distance.
                    lens=sequence.Current.fieldOfView+2.6f*(1-Ease(t,0,.27f));
                    hamza.Skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                    yield return null;
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
                    if(capturePending) continue;
#endif
                    sequence.Tick(FilmDelta);
                }
            }
            finally
            {
                demonstration=null;
                buttons.Clear();
                touchButtons.Clear();
                if(nearHand) nearHand.gameObject.SetActive(false);
                if(waterEffects) ResetWaterShot();
                if(bed) bedRoots[demoIndex].gameObject.SetActive(true);
                if(samples) { samples.gameObject.SetActive(false); Destroy(samples.gameObject); }
                if(fig)
                {
                    tree.localPosition=Vector3.up*FigHeight;
                    rootBall.localPosition=Vector3.up*BulbHeight;
                    earthCap.localPosition=Vector3.up*SoilHeight;
                    Dampen(0);
                }
                if(task==TaskId.Garden && grabber)
                {
                    OpenClaw(0);
                }
                if(supervisor)
                {
                    supervisor.SetPositionAndRotation(home,facing);
                    residents[2].ResetPose();
                    residents[2].ResetSteps();
                }
                Equip(before);
                CarryTool();
                if(task!=TaskId.Done) SyncProps();
                hamza.Skin.shadowCastingMode=shadows;
                storyCamera=false;
            }
        }

        // Work with the tool socket alone. No wrist, arm or avatar is rendered.
        void DemoGrip(Vector3 grip,Quaternion rotation)=>hand.SetPositionAndRotation(grip,rotation);

        void CollectShot(Clip clip,float t)
        {
            int id=Mathf.Max(0,demonstration.Current.item);
            bool clear=clip==Clip.Clear;
            for(int i=0;i<litter.Length;i++)
            {
                bool placed=i<id;
                var at=placed?SortedSlot(i):Pieces[i];
                litter[i].SetPositionAndRotation(at,Quaternion.Euler(0,placed?0:i*71+19,0));
                litter[i].gameObject.SetActive(!clear);
                debris[i].gameObject.SetActive(!clear && !placed);
            }
            kitRack.gameObject.SetActive(clip==Clip.Gloves);
            OpenClaw(0);
            var item=litter[id];
            var a=Pieces[id];
            item.SetPositionAndRotation(a,Quaternion.Euler(0,id*71+19,0));
            if(clear)
            {
                var spot=(Pieces[0]+Pieces[2])*.5f;
                Shot(spot+new Vector3(.42f,4.23f,-3.03f+.42f*t),spot);
                return;
            }
            if(clip==Clip.Gloves)
            {
                var p=kitRack.position;
                float move=Ease(t,.11f,.83f);
                Shot(p+new Vector3(.32f-.59f*move,.46f+.20f*move,-.48f-.21f*move),
                    p+new Vector3(.206f-.39f*move,.025f,0));
                return;
            }
            bool sort=clip==Clip.Sort;
            OpenClaw(sort?Ease(t,.42f,.56f):1-Ease(t,.39f,.5f));
            var target=sort?SortedSlot(id):a;
            var rot=Quaternion.Euler(sort?19:35,sort?-18:21,0);
            float liftOut=Ease(t,.52f,.88f);
            float approach=Ease(t,.08f,.43f);
            float height=sort?.24f*(1-approach)+.25f*liftOut:.33f*(1-approach)+.35f*liftOut;
            var offset=Vector3.up*height+Vector3.back*(sort?.56f*(1-approach):.19f*liftOut);
            // Side angle exposes both pads and follows the lift without obscuring the bin.
            Shot(target+new Vector3(.86f-.15f*approach,.71f,-.87f)+offset*.32f,
                target+new Vector3(0,.13f,-.12f)+offset*.62f);
            DemoGrip(target+offset-rot*GrabLoad,rot);
            item.position=target+(sort && t<.5f || !sort && t>.5f?offset:Vector3.zero);
            item.rotation=Quaternion.Euler(0,sort?0:90*(1-Ease(t,.44f,.78f)),0);
        }

        void PumpShot(Clip clip,float t)
        {
            var attendant=neighbours[2];
            var caretaker=residents[2];
            bool wait=clip==Clip.StandBack, done=clip==Clip.Sealed;
            bool moving=clip==Clip.BringTank;
            Fluid(wait || moving?0:done?1:Ease(t,.29f,.91f));
            deliveryHose.gameObject.SetActive(!wait && !moving);
            DeployHose(wait || moving || done?0:Ease(t,.16f,.29f)*(1-Ease(t,.92f,1)));
            if(wait)
            {
                tank.SetPositionAndRotation(TankStore+TrolleyFloor,CartHeading);
                attendant.SetPositionAndRotation(PickupStand,Quaternion.Euler(0,90,0));
                caretaker.Idle(t*3,1);
                Shot(Pool+new Vector3(1.88f,1.76f,-1.08f+.26f*t),Pool);
                return;
            }
            else if(moving)
            {
                float advance=Mathf.Clamp01(t/.68f),turn=Ease(t,.68f,.94f);
                var cart=Vector3.Lerp(TankStore,TankBase,advance);
                // Reset on rewind so the dock-to-store cut isn't a giant stride.
                var facing=Quaternion.Slerp(CartHeading,Quaternion.identity,turn);
                if(Flat(tank.position,cart)>.3f)
                {
                    attendant.position=cart+TrolleyFloor+facing*Vector3.forward*PusherGap;
                    caretaker.ResetSteps();
                }
                if(!demonstration.Paused) Transport(attendant,caretaker,cart,facing);
                else
                {
                    // Previous can enter this shot while paused at the dock.
                    tank.SetPositionAndRotation(cart+TrolleyFloor,facing);
                    attendant.SetPositionAndRotation(tank.position+tank.forward*PusherGap,
                        facing*Quaternion.Euler(0,180,0));
                    caretaker.PushBar(tank);
                }
                var centre=tank.position+Vector3.up*.73f;
                Shot(centre+new Vector3(.31f+1.38f*advance,1.14f,-2.74f),
                    centre+facing*Vector3.forward*.31f+Vector3.up*.42f,52);
                return;
            }
            else
            {
                var previous=attendant.position;
                float yawBefore=attendant.eulerAngles.y;
                tank.SetPositionAndRotation(TankBase+TrolleyFloor,Quaternion.identity);
                var stand=TankBase+TrolleyFloor+Vector3.forward*PusherGap;
                float arrive=done?1:Ease(t,0,.18f);
                attendant.SetPositionAndRotation(Vector3.Lerp(stand,PumpSide,arrive),
                    Quaternion.Euler(0,Mathf.Lerp(180,PumpYaw,arrive),0));
                if(arrive<1)
                {
                    var delta=attendant.position-previous;
                    if(delta.sqrMagnitude>.25f) { caretaker.ResetSteps();delta=Vector3.zero; }
                    caretaker.Travel(delta,Mathf.DeltaAngle(yawBefore,attendant.eulerAngles.y)/
                        Mathf.Max(.001f,Time.deltaTime),levelPatio:true);
                }
                else caretaker.Idle(t*3,1);
            }
            float operate=wait || done?0:Ease(t,.19f,.32f)*(1-Ease(t,.76f,1));
            if(done || t>=.18f) caretaker.Crouch(operate);
            caretaker.Chest.localRotation=Quaternion.Euler(40*operate,0,0);
            caretaker.Grip(Vector3.Lerp(attendant.TransformPoint(new(.25f,.76f,.1f)),
                SwitchPoint,operate),attendant.rotation);
            if(done)
            {
                float reveal=Ease(t,.20f,.87f);
                Shot(Vector3.Lerp(TankBase+new Vector3(1.97f,1.25f,-.53f),
                    Pool+new Vector3(2.59f,2.51f,-1.59f),reveal),
                    Vector3.Lerp(TankBase+Vector3.up*.65f,Vector3.Lerp(Pool,TankBase,.4f)+Vector3.up*.25f,reveal));
            }
            else
                Shot(TankBase+new Vector3(3.13f,1.99f,1.6f+.46f*t),
                     Vector3.Lerp(TankBase+new Vector3(-.17f,.67f,.43f),Pool+new Vector3(0,.59f,-.94f),Ease(t,.28f,.58f)));
        }

        void ResetWaterShot()
        {
            WaterJets(false,Vector3.zero,Vector3.zero,0,0);
            valve.localRotation=Quaternion.identity;
        }

        void FigShot(Clip clip,float t)
        {
            var p=RootPoint;
            bool site=clip==Clip.Site, dig=clip==Clip.Dig, set=clip==Clip.Set, cover=clip==Clip.Cover;
            bool fill=clip==Clip.Fill, result=clip==Clip.Moist;
            bool work=site || dig || cover;
            float stroke=site?0:Ease(t,.14f,.35f)*(1-Ease(t,.68f,.91f));
            float travel=Ease(t,.32f,.73f);
            float progress=Ease(t,.16f,.83f);
            float above=set?.326f*(1-progress):0;
            ClearRoots(site?0:dig?travel:1);
            FigSoil(dig?travel:cover?1-travel:set?1:0,set || cover,above);
            Dampen(result?1:clip==Clip.Pour?progress:0);
            tree.gameObject.SetActive(!dig && !site);
            tree.localScale=Vector3.one*.334f;
            tree.localPosition=Vector3.up*(FigHeight+above);
            if(fill)
                Shot(TapOutlet+new Vector3(-.89f,.43f,.78f),TapOutlet-Vector3.up*.24f);
            else
            {
                // Approach across the trowel instead of looking down the
                // handle. Follow the roots down, keeping the crown below the HUD.
                bool close=site || dig;
                float detail=cover?Ease(t,.02f,.36f)*(1-Ease(t,.73f,1)):0;
                float focus=set?.485f-.17f*progress:close?.135f:.315f-.137f*detail;
                float range=set?2.07f-.53f*progress:close?.83f:1.50f-.50f*detail;
                var aim=p+new Vector3(close?.151f:cover?.056f+.078f*detail:0,focus,0);
                if(close && view.aspect<1.68f) range*=1.68f/view.aspect;
                var offset=new Vector3(-.45f+.042f*t,close?.55f:.385f,-.86f);
                if(clip==Clip.Pour) offset=new Vector3(.54f-.084f*t,.4f,-.86f);
                Shot(aim+offset*range,aim);
            }
            if(work)
            {
                var rot=Quaternion.Euler(Mathf.Lerp(19,GardenReach.GroundTilt,stroke),-55,0);
                var edge=GardenReach.CoverEdge(travel,true);
                float x=site?.16f:cover?edge.right:.025f+.236f*travel;
                var tip=p+new Vector3(x,.148f-.171f*stroke+.048f*travel,cover?-edge.back:-.065f);
                DemoGrip(tip-rot*(ScoopTip*held.localScale.z),rot);
            }
            else if(!set && !result) WaterShot(p,t,travel,progress,fill);
        }

        void WaterShot(Vector3 p,float t,float travel,float progress,bool fill)
        {
            float flow=Ease(t,.12f,.25f)*(1-Ease(t,.71f,.84f));
            var grip=fill?TapOutlet+new Vector3(0,-.235f,.055f*held.localScale.z):
                p+new Vector3(.23f-.40f*travel,.60f,-.459f);
            DemoGrip(grip,fill?Quaternion.Euler(0,180,0):Quaternion.Euler(37*flow,0,0));
            ShowCan(fill?progress:1-progress);
            if(fill) valve.localRotation=Quaternion.Euler(0,80*flow,0);
            WaterJets(fill,fill?TapOutlet:held.TransformPoint(CanRose),
                fill?held.TransformPoint(new(0,-.08f,.055f)):p+new Vector3(.21f-.4f*travel,0,-.16f),t*3,flow);
        }

        // Neutral objects on the nursery counter, separate from the graded choices.
        Mesh counterBinMesh;
        const float CupSoilTop=.191f;
        const float CounterRim=.222f, CounterOpening=.096f;

        // A hollow shell lets the sponge pass through the mouth, not a solid cap.
        Mesh CounterBin()
        {
            if(counterBinMesh) return counterBinMesh;
            var shell=new StreetMesh();
            Vector3 up=Vector3.up*CounterRim;
            for(int i=0;i<32;i++)
            {
                Vector3 a=Quaternion.Euler(0,i*11.25f,0)*Vector3.forward;
                Vector3 b=Quaternion.Euler(0,(i+1)*11.25f,0)*Vector3.forward;
                Vector3 outer=a*.105f, next=b*.105f;
                Vector3 inner=a*CounterOpening, inside=b*CounterOpening;
                shell.Panel(outer,next,next+up,outer+up,ColorOf("384D5F"));
                shell.Panel(inner,inner+up,inside+up,inside,ColorOf("16262B"));
                shell.Panel(outer+up,next+up,inside+up,inner+up,ColorOf("85A3AA"));
                shell.Triangle(Vector3.zero,inner,inside,ColorOf("142329"));
            }
            return counterBinMesh=OwnStationMesh(shell.Finish("Open counter bin"));
        }

        void BuildSamples()
        {
            samples=Group(transform,"Sorting examples",kitRack.position+Vector3.left*.18f);
            pot=Group(samples,"Used cup",Vector3.left*.31f);
            Shape(pot,"Cup",PrimitiveType.Cylinder,new(0,.09f,0),new(.17f,.09f,.17f),"2A8D87");
            Shape(pot,"Lip",PrimitiveType.Cylinder,new(0,.179f,0),new(.18f,.009f,.18f),"E7B04C");
            Shape(pot,"Soil",PrimitiveType.Cylinder,new(0,CupSoilTop-.003f,0),new(.16f,.003f,.16f),"694123");
            cuttingDemo=StreetMesh.Place(pot,youngTree,Vector3.up*CupSoilTop);
            cuttingDemo.localScale=Vector3.one*.154f;
            tin=Group(samples,"Tin",Vector3.zero);
            Shape(tin,"Tin body",PrimitiveType.Cylinder,new(0,.105f,0),new(.147f,.105f,.147f),"ADB6BD");
            lid=Shape(tin,"New label",PrimitiveType.Cylinder,new(0,.108f,0),new(.15f,.068f,.15f),"D78036");
            foreach(float y in new[]{.012f,.207f})
                Shape(tin,"Rolled edge",PrimitiveType.Cylinder,new(0,y,0),new(.156f,.008f,.156f),"E5EEF0");
            binDemo=Group(samples,"Counter bin",Vector3.right*.306f);
            StreetMesh.Place(binDemo,CounterBin(),Vector3.zero);
            crumb=Ball(binDemo,"Used sponge",Vector3.zero,new(.117f,.065f,.086f),"EDB235");
        }

        void SampleShot(Clip clip,float t)
        {
            bool all=clip==Clip.Separate;
            pot.gameObject.SetActive(all || clip==Clip.Reuse);
            binDemo.gameObject.SetActive(all || clip==Clip.Dispose);
            tin.gameObject.SetActive(all || clip==Clip.Recycle);
            float f=all?1:Ease(t,.1f,.9f);
            // The cutting is already planted. Straighten it around the soil line
            // and settle the stem without lifting the root out of the cup.
            cuttingDemo.localPosition=Vector3.up*(CupSoilTop-.009f*f);
            cuttingDemo.localRotation=Quaternion.Euler(0,0,-12f*(1-f)+1.5f*Mathf.Sin(2*Mathf.PI*f));
            float press=Mathf.Sin(f*Mathf.PI);
            tin.localScale=new(1+.31f*press,1-.92f*press,1+.31f*press);
            lid.gameObject.SetActive(f>.52f);
            float drop=Ease(f,.42f,1);
            crumb.localPosition=new(.17f*(1-Ease(f,0,.42f)),.32f+.042f*press-.2875f*drop,0);
            var p=(all?samples:clip==Clip.Reuse?pot:clip==Clip.Recycle?tin:binDemo).position;
            // Keep the full sample between the lesson title and the bottom controls.
            float height=all || clip==Clip.Reuse?.236f:clip==Clip.Recycle?.106f:.171f;
            float distance=all?1.31f:clip==Clip.Reuse?1.18f:.86f;
            Shot(p+new Vector3(.13f,.51f,-distance),p+Vector3.up*height);
        }
    }
}

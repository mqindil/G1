using UnityEngine;
using System.Collections;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        Transform valve,waterSurface;
        readonly Transform[] flecks=new Transform[18];
        readonly Vector3[] soilLaunch=new Vector3[12];
        readonly LineRenderer[] streams=new LineRenderer[3];
        float workCamera;
        static readonly Vector3 ScoopTip=new(0,0,GardenReach.ScoopLength), CanRose=new(0,-.081f,.40f);
        static Vector3 TapOutlet=>Tap+new Vector3(0,1.175f,.292f);

        // Only deliberate player changes pass through the pack. Cutscenes,
        // previews and restored checkpoints own their own socket poses.
        void ChangeEquipment(Tool item)
        {
            if(busy || mode!=ScreenMode.Play || tool==item || (onMission && !CanEquip(item))) return;
            StartCoroutine(ReachForKit(item));
        }

        IEnumerator ReachForKit(Tool item)
        {
            busy=true;
            StopMoving();
            touchButtons.Clear();
            buttons.Clear();
            bool exchanged=false;
            var start=tool==Tool.Hand?hamza.RightHand.position:hand.position;
            var facing=tool==Tool.Hand?hero.rotation:hand.rotation;
            var pouch=hero.TransformPoint(new Vector3(.245f,.954f,-.114f));
            var angle=hero.rotation*Quaternion.Euler(38,35,-14);
            try
            {
                for(float elapsed=0;elapsed<.49f;elapsed+=Time.deltaTime)
                {
                    float t=elapsed/.49f;
                    if(t>=.5f && !exchanged)
                    {
                        Equip(item);
                        if(onMission) SyncProps();
                        exchanged=true;
                    }
                    float fold=Ease(t,0,.5f)*(1-Ease(t,.5f,1));
                    if(first)
                    {
                        hand.SetPositionAndRotation(FirstGrip()-view.transform.up*(.39f*fold),
                            FirstAngle()*Quaternion.Euler(0,0,18*fold));
                    }
                    else
                    {
                        hamza.Chest.localRotation=Quaternion.Euler(3*fold,12*fold,3*fold);
                        if(exchanged)
                        {
                            CarryTool();
                            start=hand.position;
                            facing=hand.rotation;
                        }
                        hand.SetPositionAndRotation(Vector3.Lerp(start,pouch,fold)+hero.right*(.074f*Mathf.Sin(fold*Mathf.PI)),
                            Quaternion.Slerp(facing,angle,fold));
                        if(tool==Tool.Can || tool==Tool.Trowel || tool==Tool.Grabber) GuardTool();
                        FitTool();
                    }
                    yield return null;
                }
                if(!exchanged)
                {
                    Equip(item);
                    if(onMission) SyncProps();
                }
            }
            finally
            {
                hamza.RelaxArms();
                CarryTool();
                busy=false;
            }
        }

        // One chipped, flat-sided lump shared by the ten pooled particles.
        // Split normals at the broken edges so the upper facets catch the sun.
        Mesh earthFragment;
        Mesh EarthFragment()
        {
            if(earthFragment) return earthFragment;
            Vector3[] edge={new(-.50f,0,-.15f),new(-.20f,.04f,.43f),new(.24f,-.06f,.47f),
                new(.51f,.02f,.14f),new(.36f,0,-.34f),new(-.1f,.07f,-.5f)};
            var v=new Vector3[edge.Length*6];
            var indices=new int[v.Length];
            for(int i=0;i<edge.Length;i++)
            {
                int k=i*6;
                var a=edge[i];
                var b=edge[(i+1)%edge.Length];
                v[k]=v[k+4]=a;
                v[k+1]=v[k+3]=b;
                v[k+2]=new Vector3(-.08f,.39f,.13f);
                v[k+5]=new Vector3(.10f,-.31f,-.12f);
            }
            for(int i=0;i<v.Length;i++) indices[i]=i;
            earthFragment=OwnStationMesh(new Mesh {name="Broken loam",vertices=v,triangles=indices});
            earthFragment.RecalculateNormals();
            return earthFragment;
        }

        Transform soilPuff;
        Material dustPigment;
        void SoilDust(float stroke,Vector3 origin)
        {
            float u=Mathf.InverseLerp(.355f,.755f,stroke);
            if(u<=0 || u>=1)
            {
                if(soilPuff) soilPuff.gameObject.SetActive(false);
                return;
            }
            if(!soilPuff)
            {
                var obj=GameObject.CreatePrimitive(PrimitiveType.Quad);
                obj.GetComponent<Collider>().enabled=false;
                obj.name="Scoop dust";
                obj.layer=2;
                soilPuff=obj.transform;
                soilPuff.SetParent(transform,false);
                var dust=obj.GetComponent<Renderer>();
                dust.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                dust.receiveShadows=false;
                dustPigment=new Material(Resources.Load<Shader>("Maadi/ScoopDust"));
                dust.sharedMaterial=dustPigment;
            }
            soilPuff.gameObject.SetActive(true);
            // Keep the cloud behind the chips. Its origin stays on the bed.
            soilPuff.SetPositionAndRotation(origin+hero.forward*.108f+Vector3.up*(.068f+.24f*u),
                view.transform.rotation);
            soilPuff.localScale=new Vector3(.34f+.58f*u,.21f+.32f*u,1);
            dustPigment.SetFloat("_Opacity",.63f*Ease(u,0,.28f)*(1-Ease(u,.39f,1)));
        }

        void CreateEffects()
        {
            if(flecks[0]) return;
            for(int i=0;i<flecks.Length;i++)
            {
                flecks[i]=Ball(transform,"Garden particle",Vector3.zero,Vector3.one,"9CD6E6");
                flecks[i].gameObject.SetActive(false);
                flecks[i].GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            for(int i=0;i<streams.Length;i++)
            {
                var line=Group(transform,"Water jet",Vector3.zero).gameObject.AddComponent<LineRenderer>();
                line.sharedMaterial=Paint(i==0?"8EDCEB":"B4E9EE");
                line.positionCount=10;
                line.widthCurve=AnimationCurve.EaseInOut(0,1,1,.64f);
                line.useWorldSpace=true;
                line.enabled=false;
                line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                line.receiveShadows=false;
                streams[i]=line;
            }
        }

        void ShowCan(float amount)
        {
            if(!waterSurface) return;
            waterSurface.gameObject.SetActive(amount>.015f);
            waterSurface.localPosition=new Vector3(0,-.098f+.017f*amount,.055f);
            waterSurface.localScale=new Vector3(.18f,.003f,.18f)*Mathf.Lerp(.59f,1,amount);
        }

        static float Ease(float t,float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));

        bool ClearToWork(Vector3 target,bool fill)
        {
            Vector3 destination=fill?TapOutlet:target+Vector3.up*.4f;
            Vector3 d=hero.position-destination;
            if(!GardenReach.InReach(d.x,d.z,fill)) return false;
            // Aim just below the tap spout so it does not occlude itself.
            if(fill) destination.y-=.17f;
            return !Physics.Linecast(hero.position+Vector3.up*.94f,destination,
                1,QueryTriggerInteraction.Ignore);
        }

        // A short, collision-resolved approach. Never move the character through a bed.
        IEnumerator SettleAt(Vector3 target,bool fill,float workDistance=.91f)
        {
            Vector3 start=hero.position;
            Vector3 aim=fill?TapOutlet:target;
            aim.y=start.y;
            var toward=aim-start;
            var facing=toward.sqrMagnitude>.001f?Quaternion.LookRotation(toward):hero.rotation;
            float length=fill?.49f:workDistance;
            bool bareGround=onMission && !fill && target==Plot;
            Quaternion from=hero.rotation;
            float initialYaw=yaw;
            hand.localPosition=GripOffset;
            float pivot=Quaternion.Angle(from,facing)/650;
            float duration=Mathf.Clamp((toward.magnitude-length)/1.94f+.17f+(.54f*pivot),.26f,.98f);
            if(bareGround) duration=Mathf.Max(.59f,duration+.26f);
            for(float elapsed=0;elapsed<duration;elapsed+=Time.deltaTime)
            {
                float t=elapsed/duration;
                float lastAngle=hero.eulerAngles.y;
                hero.rotation=Quaternion.Slerp(from,facing,Ease(elapsed,0,Mathf.Max(.15f,pivot)));
                Vector3 before=hero.position;
                var next=aim-before;
                next.y=0;
                float speed=GardenReach.ApproachSpeed(next.magnitude,fill,workDistance);
                float step=Mathf.Min(Mathf.Max(0,next.magnitude-length),Time.deltaTime*speed*Ease(elapsed,0,.11f));
                if(bareGround && next.magnitude<length)
                    step=-Mathf.Min(length-next.magnitude,1.22f*Time.deltaTime);
                step*=Ease(Vector3.Dot(hero.forward,next.normalized),0,.85f);
                MovePlayer(next.normalized*step-Vector3.up*(4*Time.deltaTime));
                Vector3 shift=hero.position-before;
                shift.y=0;
                hamza.Travel(shift,Mathf.DeltaAngle(lastAngle,hero.eulerAngles.y)/Mathf.Max(.001f,Time.deltaTime),carrying);
                CarryTool();
                if(!first && tool!=Tool.Hand) FitTool();
                yaw=desiredYaw=Mathf.LerpAngle(initialYaw,facing.eulerAngles.y,Ease(t,0,1));
                yield return null;
            }
            Vector3 finalDirection=aim-hero.position;
            finalDirection.y=0;
            hero.rotation=finalDirection.sqrMagnitude>.0001f?Quaternion.LookRotation(finalDirection):facing;
            desiredYaw=yaw=hero.eulerAngles.y;
            hamza.ResetSteps();
        }

        void ReachGround(float bend)
        {
            hamza.Crouch(bend,true);
            hamza.Chest.localRotation=Quaternion.Euler(GardenReach.GroundLean*bend,-15*bend,-4*bend);
            hamza.Head.localRotation=Quaternion.Euler(-24*bend,0,0);
        }

        IEnumerator ActOut(Act action,Vector3 target)
        {
            bool fill=action==Act.Fill,waterBed=action==Act.Water;
            bool liquid=fill||waterBed;
            bool soil=action is Act.Dig or Act.Cover;
            CreateEffects();
            var bean=action==Act.Sow?held.GetComponentInChildren<Renderer>():null;
            Vector3 center=onMission && !fill?RootPoint:target+Vector3.up*.32f;
            var pod=action==Act.Harvest?shoots[chosen].NearestPod(hero.TransformPoint(GripOffset)):null;
            Vector3 pick=pod?pod.position:Vector3.zero;
            Quaternion hanging=pod?pod.rotation:Quaternion.identity;
            Vector3 podSize=pod?pod.localScale:Vector3.one;
            Quaternion carryAngle=Quaternion.Inverse(hero.rotation)*hand.rotation;
            var scaledTip=Vector3.Scale(ScoopTip,held.localScale);
            int count=liquid?flecks.Length:soil?(onMission?soilLaunch.Length:10):pod?0:1;
            Material tint=Paint(liquid?"A2DFEC":soil?"A37851":"B97755");
            for(int i=0;i<count;i++) flecks[i].GetComponent<Renderer>().sharedMaterial=tint;
            bool clods=soil && onMission;
            Mesh roundDrop=null;
            if(clods)
            {
                roundDrop=flecks[0].GetComponent<MeshFilter>().sharedMesh;
                var fragment=EarthFragment();
                var clay=Paint("79432C");
                var ochre=Paint("995F3C");
                for(int i=0;i<count;i++)
                {
                    var part=flecks[i];
                    part.GetComponent<MeshFilter>().sharedMesh=fragment;
                    part.GetComponent<Renderer>().sharedMaterial=i%3==0?clay:ochre;
                }
            }
            float duration=liquid?1.73f:soil?1.33f:1.22f;
            bool sounded=false;
            Vector3 release=Vector3.zero;
            bool released=false;
            Transform wet=null;
            if(waterBed && !onMission)
                wet=Shape(bedRoots[chosen],"Wet earth",PrimitiveType.Cylinder,
                    Vector3.up*.32f,Vector3.zero,"604731");
            for(float elapsed=0;elapsed<duration;elapsed+=Time.deltaTime)
            {
                float f=elapsed/duration;
                float reach=Ease(f,0,.29f)*(1-Ease(f,.75f,1));
                float stroke=Ease(f,.23f,.42f)*(1-Ease(f,.53f,.72f));
                float sweep=Ease(f,.31f,.73f);
                float streamTime=Ease(f,.27f,.38f)*(1-Ease(f,.69f,.79f));
                float bend=liquid?.28f:action==Act.Harvest?.72f:1;
                workCamera=reach;
                if(soil && onMission) ReachGround(reach);
                else
                {
                    hamza.Crouch(reach*bend);
                    hamza.Chest.localRotation=Quaternion.Euler((liquid?17:45)*reach,-15*reach,-4*reach);
                }
                if(!carrying)
                    hamza.LeftArm.localRotation=Quaternion.Euler(-18*reach,0,-5-17*reach);
                Vector3 aim;
                float tilt=0;
                if(soil)
                {
                    if(onMission && action==Act.Dig) ClearRoots(sweep);
                    if(onMission) FigSoil(action==Act.Dig?sweep:1-sweep,action==Act.Cover);
                    tilt=Mathf.Lerp(8,onMission?GardenReach.GroundTilt:40,stroke);
                    float lateral=action==Act.Dig?.034f:.21f*(1-sweep);
                    var tip=center+hero.right*lateral+Vector3.up*(.17f-.204f*stroke)
                        -hero.forward*(.017f+.105f*(action==Act.Dig?sweep:1-sweep));
                    if(onMission && action==Act.Cover)
                    {
                        var edge=GardenReach.CoverEdge(sweep,false);
                        tip=center+hero.right*edge.right-hero.forward*edge.back+Vector3.up*(.17f-.191f*stroke);
                    }
                    aim=tip-hero.rotation*Quaternion.Euler(tilt,0,0)*scaledTip;
                }
                else if(fill)
                {
                    aim=TapOutlet-Vector3.up*.235f-hero.forward*(.055f*held.localScale.z);
                    valve.localRotation=Quaternion.Euler(0,streamTime*80,0);
                }
                else if(waterBed)
                {
                    tilt=reach*(32+5*streamTime+2*Mathf.Sin(sweep*2*Mathf.PI));
                    aim=center-hero.forward*.34f+Vector3.up*.62f+hero.right*(.19f-.33f*sweep);
                }
                else if(action==Act.Harvest)
                    aim=pick+Vector3.down*.047f+(Vector3.up*.22f-hero.forward*.24f)*sweep;
                else
                    aim=center-hero.forward*.11f+Vector3.up*.24f;
                var idle=first?FirstGrip():hero.TransformPoint(GripOffset);
                var rot=hero.rotation*Quaternion.Euler(tilt,0,waterBed?4*reach:0);
                hand.SetPositionAndRotation(Vector3.Lerp(idle,aim,reach),
                    Quaternion.Slerp(first?FirstAngle():hero.rotation*carryAngle,rot,reach));
                if(!first) FitTool();
                if(liquid)
                {
                    if(!first && !carrying)
                        hamza.SupportCan(held.TransformPoint(new(-.187f,-.088f,.068f)),hand.rotation,reach);
                    if(!sounded && f>=.28f)
                    {
                        if(pour) gardenAudio.PlayOneShot(pour,.50f);
                        sounded=true;
                    }
                    if(onMission) ShowCan(fill?sweep:1-sweep);
                    else ShowCan(fill?Mathf.Lerp(water/3f,1,sweep):(water-sweep)/3f);
                    Vector3 land=fill?held.TransformPoint(new Vector3(0,-.079f,.055f)):
                        center+hero.right*(.21f-.42f*sweep);
                    Vector3 source=fill?TapOutlet:held.TransformPoint(CanRose);
                    WaterJets(fill,source,land,elapsed,streamTime);
                    if(waterBed && onMission) Dampen(Ease(f,.30f,.84f));
                    if(wet) wet.localScale=new Vector3(1.23f,.002f,.86f)*Ease(f,.30f,.84f);
                }
                else if(soil)
                {
                    Vector3 tip=held.TransformPoint(ScoopTip);
                    for(int i=0;i<count;i++)
                    {
                        float t=Mathf.InverseLerp(.365f+i*.014f,.63f+i*.014f,f);
                        var dirt=flecks[i];
                        // Once airborne a clod must not follow the moving scoop.
                        // Cache each launch in the existing pool, including on reuse.
                        if(t<=0 || !dirt.gameObject.activeSelf) soilLaunch[i]=tip;
                        dirt.gameObject.SetActive(t>0 && t<1);
                        dirt.localScale=Vector3.one*((.034f+.013f*(i%3))*(1-t*t));
                        if(clods)
                        {
                            float width=(.074f+.012f*(i%3))*(1-Ease(t,.78f,1));
                            dirt.localScale=new Vector3(width,width*(.74f+.14f*(i%2)),width*(.73f+.08f*(i%4)));
                            dirt.localRotation=Quaternion.Euler(19+i*31+147*t,i*137,34*i-83*t);
                        }
                        var end=center+hero.right*((i%2==0?-1:1)*(.17f+i*.021f))+hero.forward*(.11f-.031f*i);
                        var arc=Vector3.up*(clods?.135f+.042f*(i%4):.1f+.032f*(i%4));
                        if(onMission && action==Act.Cover)
                        {
                            // Fan across the front of the root ball instead of
                            // stacking every chip vertically on the trowel.
                            float lane=(i%5-2)*.5f;
                            end=center+hero.right*(.046f+.104f*lane)-hero.forward*(i<5?.105f:.047f);
                            arc=Vector3.up*(.105f+.041f*(i%4))+hero.right*(.103f*lane);
                        }
                        dirt.position=Vector3.Lerp(onMission?soilLaunch[i]:tip,end,t)+arc*(4*t*(1-t));
                    }
                    if(clods) SoilDust(f,soilLaunch[0]);
                }
                else if(pod)
                {
                    // The selected pod itself bends at the stalk, then moves with the grip.
                    float pluck=Ease(f,.29f,.47f);
                    Vector3 arc=Vector3.up*(.043f*Mathf.Sin(Mathf.PI*pluck));
                    pod.position=Vector3.Lerp(pick,hand.position+Vector3.up*.047f,pluck)+arc;
                    pod.rotation=Quaternion.Slerp(hanging,rot*Quaternion.Euler(0,0,-32),pluck);
                    pod.localScale=podSize*(1-Ease(f,.86f,.99f));
                }
                else
                {
                    float t=Mathf.InverseLerp(.35f,.69f,f);
                    if(bean) bean.enabled=f<.35f;
                    Transform particle=flecks[0];
                    if(!released && t>0)
                    {
                        release=held.TransformPoint(Vector3.forward*.031f);
                        released=true;
                    }
                    particle.gameObject.SetActive(f>=.35f);
                    particle.localScale=Vector3.Lerp(new Vector3(.091f,.044f,.067f)*held.localScale.x,new Vector3(.12f,.06f,.081f),t);
                    particle.position=Vector3.Lerp(release,center-Vector3.up*.05f,t*t);
                    particle.rotation=hero.rotation*Quaternion.Euler(t*180,0,t*100);
                }
                yield return null;
            }
            if(clods)
                for(int i=0;i<count;i++)
                {
                    flecks[i].GetComponent<MeshFilter>().sharedMesh=roundDrop;
                    flecks[i].localRotation=Quaternion.identity;
                }
            if(bean) bean.enabled=true;
            valve.localRotation=Quaternion.identity;
            foreach(var line in streams) line.enabled=false;
            foreach(var piece in flecks) piece.gameObject.SetActive(false);
            workCamera=0;
            hand.localPosition=GripOffset;
            hand.localRotation=Quaternion.identity;
            hamza.Crouch(0);
            if(soil && onMission) hamza.Head.localRotation=Quaternion.identity;
            hamza.Chest.localRotation=Quaternion.identity;
        }

        static Vector3 Drop(Vector3 from,Vector3 to,float t)
        {
            var point=Vector3.Lerp(from,to,t);
            point.y=Mathf.Lerp(from.y,to.y,.2f*t+.8f*t*t);
            return point;
        }

        void WaterJets(bool fill,Vector3 source,Vector3 land,float seconds,float flow)
        {
            for(int i=0;i<streams.Length;i++)
            {
                var line=streams[i];
                line.enabled=flow>.025f && (!fill || i==0);
                if(!line.enabled) continue;
                float side=i==0?0:i==1?1:-1;
                Vector3 offset=hero.right*side;
                line.widthMultiplier=flow*(fill?.024f:i==0?.012f:.007f)*(1+.066f*Mathf.Sin(seconds*24+i));
                for(int j=0;j<10;j++)
                {
                    float u=j/9f;
                    float curl=4*u*(1-u)*(.003f+.006f*Mathf.Sin(21*seconds-8*u+i));
                    line.SetPosition(j,Drop(source+offset*.032f,land+offset*.094f,u)
                        +hero.right*curl+hero.forward*(fill?0:.044f*u*(1-u)));
                }
            }
            for(int i=0;i<flecks.Length;i++)
            {
                Transform bead=flecks[i];
                bead.gameObject.SetActive(flow>.06f);
                if(flow<=.06f) continue;
                var radial=new Vector3(Mathf.Cos(i*2.4f),0,Mathf.Sin(i*2.4f));
                float t=Mathf.Repeat(seconds*2.68f+i*.382f,1);
                if(i<12)
                {
                    Vector3 to=land+radial*(fill?.041f:.105f);
                    bead.position=Drop(source,to,t);
                    bead.rotation=Quaternion.FromToRotation(Vector3.up,Drop(source,to,Mathf.Min(1,t+.03f))-bead.position);
                    bead.localScale=new Vector3(.016f,.038f,.016f)*flow;
                }
                else
                {
                    bead.position=land+radial*t*(fill?.082f:.15f)+Vector3.up*(.22f*t*(1-t));
                    bead.localScale=Vector3.one*(.028f*flow*(1-t*t));
                }
            }
        }
    }
}

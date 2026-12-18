using UnityEngine;
using System.Collections.Generic;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // Each route stays on the paved side of the raised flower borders.
        sealed class Walk
        {
            public readonly Transform actor;
            public readonly FamilyRig rig;
            public readonly Vector3[] path;
            public readonly float pace;
            public float rest, speed;
            public int next, direction=1;
            public Walk(Transform actor,FamilyRig rig,float pace,float delay,params Vector3[] path)
            {
                this.actor=actor;
                this.rig=rig;
                this.path=path;
                this.pace=pace;
                rest=delay;
            }
        }
        readonly List<Walk> walks=new();
        Walk guestWalk;
        Transform seller;

        // Only track newly allocated station geometry. Never own a shared
        // renderer mesh, a character skin or a Unity primitive here.
        readonly List<Mesh> stationMeshes=new();
        Mesh OwnStationMesh(Mesh mesh)
        {
            stationMeshes.Add(mesh);
            return mesh;
        }
        FamilyRig vendorRig;
        static Vector3 Patio(float x,float z) => new(x,.024f,z);

        // The shot owns only pose bones. Keep the real actor's route,
        // collider and activation intact, and restore its prior visibility.
        readonly List<(Renderer original,Transform shot)> doubles=new();
        FamilyRig StandIn(FamilyRig source,Transform shot)
        {
            RestoreActors();
            if(!source.Skin.forceRenderingOff)
            {
                source.Skin.forceRenderingOff=true;
                doubles.Add((source.Skin,shot));
            }
            return source;
        }

        void RestoreActors()
        {
            for(int i=doubles.Count-1;i>=0;i--)
            {
                var pair=doubles[i];
                if(pair.shot && pair.shot.gameObject.activeInHierarchy) continue;
                if(pair.original) pair.original.forceRenderingOff=false;
                doubles.RemoveAt(i);
            }
        }

        void BuildWalks()
        {
            walks.Add(new Walk(neighbours[0],residents[0],1.22f,.4f,
                Patio(1.45f,-1.62f),Patio(1.06f,-4.84f),Patio(3.87f,-3.10f),Patio(4.21f,-1.35f)));
            walks.Add(new Walk(neighbours[1],residents[1],.74f,1.6f,
                Patio(4.52f,3.76f),Patio(3.51f,2.90f),Patio(3.9f,1.68f),Patio(4.02f,3.06f),Patio(5.88f,3.57f)));
            walks.Add(new Walk(neighbours[2],residents[2],.81f,.9f,
                Patio(-3.28f,-1.64f),Patio(-1.62f,-2.43f),Patio(-2.22f,-3.98f),Patio(-4.79f,-2.62f),Patio(-4.5f,-1.7f)));
            // Keep the seller behind the stall and the entire exit lane clear.
            var stall=StreetDetails.Stand;
            seller=Resident("Vendor",stall+new Vector3(-.54f,.032f,-1.09f),1.10f,0);
            vendorRig=new FamilyRig(seller,"Vendor");
            walks.Add(new Walk(seller,vendorRig,.55f,.4f,
                seller.position+Vector3.right*1.08f,seller.position));
            guestWalk=StreetWalker("Walker",1.11f,1.09f,new Vector3(9.14f,.024f,5.85f),
                new Vector3(8.84f,.024f,-5.12f),new Vector3(9.14f,.024f,5.85f));
        }

        Walk StreetWalker(string name,float scale,float speed,Vector3 from,Vector3 to,Vector3 back)
        {
            Transform actor=Resident(name,from,scale,to.z>from.z?0:180);
            var walk=new Walk(actor,new FamilyRig(actor,name),speed,.1f,to,back);
            walks.Add(walk);
            return walk;
        }

        // Only the existing Grandpa rig changes destination. The garden and
        // pump retain ownership until the later family outing.
        bool outing,headingWest,returned;
        Transform crossingSign;
        void SyncCrossingSign()
        {
            if(!project.SignPlaced || crossingSign) return;
            // Clamp to the existing upright north of the zebra. The pointer
            // faces the pavement and aims south toward the actual crossing.
            var mesh=new StreetMesh();
            mesh.Board(0,.886f,0,.052f,.34f,.052f,"274644");
            mesh.Board(.03f,1.16f,0,.045f,.395f,.61f,"274644");
            string mark=project.Assisted?"F1B453":"9DE3BC";
            mesh.Board(.056f,1.16f,.08f,.011f,.066f,.29f,mark);
            mesh.Triangle(new(.062f,1.16f,-.245f),new(.062f,1.29f,-.059f),
                new(.062f,1.03f,-.059f),CourtyardArt.ColorOf(mark));
            crossingSign=StreetMesh.Place(transform,OwnStationMesh(mesh.Finish("Accessible crossing")),
                new(PatioRoute.NearCurb,0,PatioRoute.CrossZ+PatioRoute.HalfCross));
        }
        Transform restMarker;
        void SyncRestMarker()
        {
            if(!project.Rested || restMarker) return;
            var plate=new StreetMesh();
            const string gold="E7A743",cream="FAEDCA";
            plate.Board(0,0,0,.038f,.36f,.352f,"234C47");
            if(project.Later)
            {
                for(int i=0;i<12;i++)
                {
                    float a=i*Mathf.PI/6;
                    plate.Board(-.021f,.135f*Mathf.Cos(a),.135f*Mathf.Sin(a),.01f,.018f,.018f,cream);
                }
                plate.Board(-.025f,.05f,0,.014f,.114f,.021f,gold);
                plate.Board(-.025f,0,-.034f,.014f,.021f,.08f,gold);
            }
            else
            {
                plate.Board(-.022f,.09f,0,.016f,.039f,.271f,cream);
                plate.Board(-.022f,-.044f,0,.016f,.036f,.206f,gold);
                foreach(int s in new[]{-1,1})
                    plate.Board(-.022f,-.086f,s*.076f,.016f,.062f,.025f,gold);
            }
            restMarker=StreetMesh.Place(transform,OwnStationMesh(plate.Finish("Family meeting point")),
                StreetDetails.RestBay+new Vector3(.176f,1.29f,.665f));
        }

        Transform riverBird,reedBed;
        readonly Transform[] flightWings=new Transform[2];

        void MakeBankLife()
        {
            const string pale="FCF0D3",green="598547";
            reedBed=CourtyardArt.Group(transform,"Reed bed",new(-21.15f,-.26f,.42f));
            for(int i=-4;i<=4;i++)
            {
                float z=i*.112f, x=.16f*Mathf.Sin(i*2.34f), height=1.03f+.093f*(i%3);
                CourtyardArt.Box(reedBed,"Stem",x,height*.5f,z,.016f,height,.016f,green);
                CourtyardArt.Ball(reedBed,"Seed head",new(x,height,z),new(.048f,.23f,.048f),"92603D");
                foreach(int side in new[]{-1,1})
                    CourtyardArt.Ball(reedBed,"Blade",new(x+.067f*side,.563f,z),new(.046f,.584f,.026f),
                        side<0?"97AE4B":green).localRotation=Quaternion.Euler(0,0,-14*side);
            }
            CourtyardArt.BakeBlocks(reedBed,stationMeshes);
            riverBird=CourtyardArt.Group(transform,"River egret",Vector3.zero);
            var bodyRoot=CourtyardArt.Group(riverBird,"Plumage",Vector3.zero);
            CourtyardArt.Ball(bodyRoot,"Breast",Vector3.zero,new(.179f,.184f,.456f),pale);
            CourtyardArt.Ball(bodyRoot,"Folded neck",new(0,.047f,.184f),new(.109f,.144f,.182f),pale);
            CourtyardArt.Ball(bodyRoot,"Head",new(0,.105f,.245f),new(.11f,.112f,.148f),pale);
            CourtyardArt.Ball(bodyRoot,"Bill",new(0,.096f,.373f),new(.035f,.027f,.192f),"DC9536");
            for(int i=0;i<2;i++)
            {
                int side=2*i-1;
                CourtyardArt.Ball(bodyRoot,"Eye",new(.051f*side,.115f,.266f),Vector3.one*.021f,"172C33");
                CourtyardArt.Box(bodyRoot,"Leg",.033f*side,-.023f,-.263f,.014f,.014f,.32f,"31413A");
                var wing=new StreetMesh();
                // Thin double-sided flight feathers share the shoulder pivot.
                for(int j=0;j<8;j++)
                {
                    float t=j/8f, d=(j+1)/8f;
                    Vector3 Edge(float f,float back)=>new(side*(.012f+.536f*f),
                        .061f*Mathf.Sin(f*Mathf.PI)-.022f*f,.105f-.132f*f*f-back);
                    Vector3 a=Edge(t,0),b=Edge(d,0),c=Edge(d,.23f-.135f*d*d),e=Edge(t,.24f-.135f*t*t);
                    Color32 colour=CourtyardArt.ColorOf(j<6?pale:"E3D9C2");
                    wing.Panel(a,b,c,e,colour);
                    wing.Panel(e,c,b,a,colour);
                }
                flightWings[i]=StreetMesh.Place(riverBird,OwnStationMesh(wing.Finish("Wing")),new(side*.042f,.03f,0));
            }
            CourtyardArt.BakeBlocks(bodyRoot,stationMeshes);
        }

        void ObserveBank()
        {
            if(project.Number<11) return;
            bool nearby=!inLobby && mode==ScreenMode.Play && hero && hero.position.x<=-12 &&
                Mathf.Abs(hero.position.z)<=9;
            if(!nearby)
            {
                if(riverBird && riverBird.gameObject.activeSelf) riverBird.gameObject.SetActive(false);
                return;
            }
            if(!riverBird) MakeBankLife();
            if(!riverBird.gameObject.activeSelf) riverBird.gameObject.SetActive(true);
            float time=Time.time;
            var p=CornerProject.RiverFlight(time);
            riverBird.localPosition=new(p.x,p.y,p.z);
            riverBird.localRotation=Quaternion.LookRotation(new(p.vx,.428f*Mathf.Cos(1.74f*time),p.vz))
                *Quaternion.Euler(0,0,11);
            float stroke=12+37*Mathf.Sin(time*10.7f);
            for(int i=0;i<2;i++) flightWings[i].localRotation=Quaternion.Euler(0,0,(2*i-1)*stroke);
        }

        Mesh collectionMesh;
        int paperState=-1;
        void SyncCollection()
        {
            if(project.Number<9) return;
            int state=project.Collected?2:project.Booked?1:0;
            if(state==paperState) return;
            paperState=state;
            if(!collectionMesh)
            {
                collectionMesh=OwnStationMesh(new Mesh { name="Paper collection" });
                StreetMesh.Place(transform,collectionMesh,new(PatioRoute.FarCurb,0,3.97f));
            }
            var mesh=new StreetMesh();
            CollectionRack(mesh,project);
            mesh.WriteTo(collectionMesh);
        }

        // A travelling collector's file clips to the pavement side of the
        // existing railing. Both clips and pocket stay over the kerb.
        static void CollectionRack(StreetMesh m,CornerProject task)
        {
            const string ink="245850",mint="89DDC1",gold="EFA83F",paper="FFF0CE";
            foreach(int side in new[]{-1,1})
                m.Board(-.022f,.924f,side*.18f,.035f,.414f,.04f,ink);
            m.Board(-.032f,1.08f,0,.03f,.582f,.56f,ink);
            m.Board(-.057f,.873f,0,.024f,.159f,.491f,"A07543");
            m.Board(-.067f,.94f,0,.008f,.022f,.493f,gold);
            if(task.PaperWaiting)
            {
                for(int i=0;i<3;i++)
                    m.Board(-.05f-i*.006f,1.013f-i*.023f,.018f*(i-1),.006f,.218f,.35f,i==1?"E6C084":paper);
            }
            if(task.Booked)
            {
                // A calendar remains attached to the uncollected packet.
                m.Board(-.054f,1.236f,0,.018f,.18f,.217f,paper);
                m.Board(-.063f,1.298f,0,.009f,.051f,.219f,gold);
                for(int i=-1;i<=1;i++) m.Board(-.065f,1.209f,i*.06f,.006f,.044f,.04f,ink);
            }
            else if(task.Collected)
            {
                m.Board(-.054f,1.155f,0,.018f,.281f,.20f,mint);
                for(int i=0;i<3;i++) m.Board(-.064f,1.235f-.065f*i,0,.008f,.019f,.133f,ink);
            }
        }

        float nextSurvey;
        int escortLeg=-1;
        bool EscortAtGate=>outing && Mathf.Abs(neighbours[2].position.x+StreetDetails.EdgeX)<2.05f &&
            Mathf.Abs(neighbours[2].position.z-PatioRoute.GateZ)<2.1f;
        bool EscortInTraffic=>outing && neighbours[2].position.x<PatioRoute.NearCurb+.55f &&
            neighbours[2].position.x>PatioRoute.FarCurb-.55f;

        void Outing(Walk w,float now)
        {
            var actor=w.actor;
            if(inLobby || mode!=ScreenMode.Play || busy || timeLapse) return;
            outing=true;
            if(project.SignPlaced && (hero.position.x<=PatioRoute.NearCurb+.38f || project.Arrived))
                headingWest=true;
            int leg=project.Number>=12?2:headingWest?1:0;
            Vector3 goal=leg==2?w.path[w.next]:leg==1?
                new Vector3(PatioRoute.QuayX,.098f,PatioRoute.QuayZ):new Vector3(PatioRoute.WaitX,.072f,PatioRoute.WaitZ);
            if(Flat(actor.position,goal)<.085f)
            {
                if(leg==2) { returned=true; outing=false; w.speed=0; }
                w.rig.Idle(now,1);
                return;
            }
            if(leg!=escortLeg || now>=nextSurvey)
            {
                escortLeg=leg;
                Survey(escort,actor);
                escort.Plan(goal.x,goal.z);
                nextSurvey=now+.6f;
            }
            var at=actor.position;
            float dt=Time.deltaTime;
            if(!escort.CompanionStep(at.x,at.z,goal.x,goal.z,dt,CrossingClear(),out float dx,out float dz))
            {
                w.rig.Idle(now,1);
                return;
            }
            Vector3 shift=new(dx,0,dz);
            float yawBefore=actor.eulerAngles.y;
            actor.rotation=Quaternion.RotateTowards(actor.rotation,Quaternion.LookRotation(shift),192*dt);
            if(Vector3.Dot(actor.forward,shift.normalized)<.66f ||
                (EscortAtGate && Mathf.Abs(at.x+StreetDetails.EdgeX)<1.61f && westOpen<.99f) ||
                (Flat(at+shift,hero.position)<.63f && Flat(at+shift,hero.position)<Flat(at,hero.position)))
                shift=Vector3.zero;
            if(shift.sqrMagnitude>0)
            {
                var point=at+shift;
                point.y=PatioRoute.CompanionFloor(point.x,point.z);
                actor.position=point;
            }
            w.rig.Travel(shift,Mathf.DeltaAngle(yawBefore,actor.eulerAngles.y)/Mathf.Max(.001f,dt),levelPatio:true);
        }

        PatioRoute guestRoute;
        float guestSurvey;
        Vector3 GuestSeat=>ExchangePoint+new Vector3(-.74f,0,project.ReceptionLeft?-.24f:.24f);
        bool GuestAtTable=>guestWalk!=null && guestWalk.actor && guestWalk.actor.gameObject.activeInHierarchy &&
            Flat(guestWalk.actor.position,GuestSeat)<.084f &&
            Vector3.Dot(guestWalk.actor.forward,Vector3.right)>.92f;
        void WalkToExchange(Walk w,float now)
        {
            if(inLobby || busy || mode!=ScreenMode.Play) return;
            Vector3 seat=GuestSeat;
            Vector3 at=w.actor.position;
            float dt=Time.deltaTime;
            if(Flat(at,seat)<.084f)
            {
                w.actor.rotation=Quaternion.RotateTowards(w.actor.rotation,Quaternion.LookRotation(Vector3.right),180*dt);
                if(project.Given) w.rig.Present(now);
                else w.rig.Idle(now,1);
                return;
            }
            if(guestRoute==null || now>=guestSurvey)
            {
                guestRoute??=new PatioRoute();
                Survey(guestRoute,w.actor);
                guestRoute.Plan(seat.x,seat.z);
                guestSurvey=now+.65f;
            }
            if(!guestRoute.CompanionStep(at.x,at.z,seat.x,seat.z,dt,false,out float dx,out float dz))
            {
                w.rig.Idle(now,1);
                return;
            }
            var step=new Vector3(dx,0,dz);
            float before=w.actor.eulerAngles.y;
            w.actor.rotation=Quaternion.RotateTowards(w.actor.rotation,Quaternion.LookRotation(step),190*dt);
            if(Vector3.Dot(w.actor.forward,step.normalized)<.7f ||
                (Flat(at+step,hero.position)<.65f && Flat(at+step,hero.position)<Flat(at,hero.position)))
                step=Vector3.zero;
            w.actor.position+=step;
            w.rig.Travel(step,Mathf.DeltaAngle(before,w.actor.eulerAngles.y)/Mathf.Max(.001f,dt),levelPatio:true);
        }

        void WalkResidents(float now)
        {
            for(int i=0;i<walks.Count;i++)
            {
                Walk w=walks[i];
                var actor=w.actor;
                if(i==2 && demonstration?.objective==TaskId.Pool) continue;
                if(w==guestWalk && exchangeTable && project.Number==12 && !onMission)
                {
                    WalkToExchange(w,now);
                    continue;
                }
                if(Introducing && i==Guide-8)
                {
                    w.rig.Idle(now,1);
                    continue;
                }
                if(i==2 && returningAdult)
                {
                    if(!busy && mode==ScreenMode.Play) MoveAdult();
                    continue;
                }
                if(i==2 && onMission && Step==TaskId.Pump && story.waterPlan is 1 or 3)
                {
                    if(!busy && story.waterPlan==1) w.rig.Idle(now,1);
                    continue;
                }
                if(i==2 && !returned && project.Number>=8 && !onMission)
                {
                    Outing(w,now);
                    continue;
                }
                float dt=Time.deltaTime;
                Vector3 toPlayer=hero.position-actor.position;
                toPlayer.y=0;
                bool family=i<neighbours.Count;
                // The counter keeps the visitor outside a normal conversation
                // radius. Pause stock work and face them before they reach it.
                bool serving=actor==seller && !inLobby && toPlayer.z>1.03f &&
                    toPlayer.z<4.94f && Mathf.Abs(hero.position.x-StreetDetails.Stand.x)<2.64f;
                Vector3 toward=w.path[w.next]-actor.position;
                toward.y=0;
                float d=toward.magnitude;
                bool awake=mode==ScreenMode.Play || mode==ScreenMode.Home || (inLobby && mode==ScreenMode.Map);
                if(!awake) continue;
                if(w.rest>0) w.rest-=dt;
                if(d<.045f)
                {
                    w.next=(w.next+w.direction+w.path.Length)%w.path.Length;
                    w.rest=family?1.6f+Mathf.Repeat(i*1.24f+w.next*.7f,2.8f):.7f;
                }
                bool close=toPlayer.sqrMagnitude<(family?1.7161f:1.0816f);
                bool halt=w.rest>0 || serving || close || timeLapse;
                Vector3 heading=close || serving?toPlayer:toward;
                float oldYaw=actor.eulerAngles.y;
                bool atCounter=actor==seller && w.rest>0;
                if(atCounter && !close && !serving) heading=Vector3.forward;
                if((close || serving || !halt || atCounter) && heading.sqrMagnitude>.001f)
                    actor.rotation=Quaternion.RotateTowards(actor.rotation,Quaternion.LookRotation(heading),dt*(family?137:165));
                if(Vector3.Dot(actor.forward,toward.normalized)<.86f) halt=true;
                Vector3 ahead=actor.position+toward.normalized*.44f;
                if(!carrying && (basket.position-ahead).sqrMagnitude<.68f) halt=true;
                for(int j=0;j<walks.Count;j++)
                    if(i!=j && (walks[j].actor.position-ahead).sqrMagnitude<.63f) halt=true;
                if(halt && !timeLapse && !close && !serving && w.rest<=0 && d>.3f &&
                    Vector3.Dot(actor.forward,toward.normalized)>.87f)
                {
                    w.direction=-w.direction;
                    w.next=(w.next+w.path.Length+w.direction)%w.path.Length;
                    w.rest=1;
                }
                // Brake continuously on the approach to a visitor or a bend.
                // The hard stop remains available when a collision is imminent.
                float remaining=Mathf.Max(0,Mathf.Min(d-.04f,toPlayer.magnitude-(family?1.30f:1.03f)));
                float desired=halt?0:Mathf.Min(w.pace,Mathf.Sqrt(3.2f*remaining));
                w.speed=Mathf.MoveTowards(w.speed,desired,dt*(desired>w.speed?2.16f:3.1f));
                Vector3 delta=toward.normalized*(halt?0:Mathf.Min(d,w.speed*dt));
                if(delta.sqrMagnitude>.0000001f) actor.position+=delta;

                // Each circuit stays on a single level surface. They need no
                // per-foot raycasts and cannot sample a neighbour as the floor.
                w.rig.Travel(delta,Mathf.DeltaAngle(oldYaw,actor.eulerAngles.y)/Mathf.Max(.001f,dt),
                    levelPatio:true);
                // Travel already blends the arms into the idle pose. Preserve the
                // wrist phase through the final step instead of snapping to Idle.
                Transform head=w.rig.Head;
                Vector3 local=actor.InverseTransformDirection(toPlayer);
                float look=local.sqrMagnitude<12 && local.z>0?
                    Mathf.Clamp(Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg,-32,32):Mathf.Sin(now*.72f+i)*8;
                float nod=serving?2+Mathf.Sin(now*3.1f)*1.8f:Mathf.Sin(now*1.8f+i)*1.3f;
                if(family && close) nod+=Mathf.Clamp((actor.localScale.y-1.045f)*56,-3,7)
                    +2.6f*Mathf.Sin(now*3.4f+i);
                float tilt=family && close?3.6f*Mathf.Sin(.84f*now+i):0;
                head.localRotation=Quaternion.Slerp(head.localRotation,Quaternion.Euler(2+nod,look,tilt),1-Mathf.Exp(-dt*5));
            }
        }
    }
}

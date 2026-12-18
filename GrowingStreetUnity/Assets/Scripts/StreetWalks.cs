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
        Transform seller;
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
            StreetWalker("Walker",1.11f,1.09f,new Vector3(9.14f,.024f,5.85f),
                new Vector3(8.84f,.024f,-5.12f),new Vector3(9.14f,.024f,5.85f));
        }

        void StreetWalker(string name,float scale,float speed,Vector3 from,Vector3 to,Vector3 back)
        {
            Transform actor=Resident(name,from,scale,to.z>from.z?0:180);
            walks.Add(new Walk(actor,new FamilyRig(actor,name),speed,.1f,to,back));
        }

        void WalkResidents(float now)
        {
            for(int i=0;i<walks.Count;i++)
            {
                Walk w=walks[i];
                var actor=w.actor;
                if(i==2 && demonstration?.objective==TaskId.Pool) continue;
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

using System.Collections;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        string outcomeLabel;

        // The paper and the actor are temporary. The child's paper stays in
        // the tote or at the collection point throughout the imagined scene.
        IEnumerator StreetCollection(Vector3 site)
        {
            outcomeLabel="Left outside";
            var root=imaginarySet=Group(transform,"Outside the gate",site);
            var actor=Group(root,"Collector",new(1.72f,0,.24f));
            var helper=new FamilyRig(actor,caretaker);
            var paper=Scrap(root,0);
            paper.localPosition=new(.036f,.018f,.05f);
            actor.localRotation=Quaternion.Euler(0,-92,0);
            for(float t=0;t<1;t+=FilmDelta/4.15f)
            {
                var prior=actor.position;
                float lift=Ease(t,.44f,.61f)*(1-Ease(t,.67f,.82f));
                actor.localPosition=new(1.72f-1.28f*Ease(t,.07f,.46f),0,.24f+.79f*Ease(t,.81f,1));
                actor.localRotation=Quaternion.Euler(0,-92+92*Ease(t,.73f,.88f),0);
                if(t<.445f || t>.82f) helper.Travel(actor.position-prior,0,levelPatio:true);
                else
                {
                    helper.Crouch(lift);
                    helper.Chest.localRotation=Quaternion.Euler(46*lift,0,0);
                }
                var goal=Vector3.Lerp(actor.TransformPoint(new Vector3(.26f,.72f,.19f)),
                    site+new Vector3(.036f,.052f,.05f),lift);
                var grip=helper.Grip(goal,actor.rotation*Quaternion.Euler(0,0,-29));
                if(t>.63f)
                {
                    paper.position=Vector3.Lerp(paper.position,grip,Ease(t,.63f,.72f));
                    paper.rotation=actor.rotation*Quaternion.Euler(62,0,0);
                }
                var aim=site+new Vector3(.35f,.11f+.68f*Ease(t,.04f,.45f),.24f);
                Shot(aim+Vector3.Lerp(new(-.28f,.49f,.76f),new(-.78f,.45f,2.12f),Ease(t,0,.44f)),aim,54);
                cutFade=Ease(t,.88f,1);
                yield return null;
            }
            root.gameObject.SetActive(false);
            Destroy(root.gameObject);
            outcomeLabel="Later • smoke";
            cutFade=0;
        }

        // Replay shares the same small mesh. The plume stays connected to the
        // bank and spreads downstream, away from the real drinking-water tap.
        Mesh suspendedSilt,drainWater;
        Transform[] RiverLife(Transform root)
        {
            var shoal=new Transform[3];
            for(int i=0;i<shoal.Length;i++)
            {
                var fish=shoal[i]=Group(root,"Tilapia",Vector3.zero);
                fish.localScale=Vector3.one*(1-.17f*i);
                Ball(fish,"Body",Vector3.zero,new(.24f,.18f,.55f),i==0?"DB9245":"C2AC77");
                Ball(fish,"Dorsal",new(0,.071f,-.045f),new(.041f,.082f,.253f),"A2673F");
                foreach(int side in new[]{-1,1})
                {
                    Ball(fish,"Tail",new(.066f*side,.008f,-.31f),new(.11f,.115f,.19f),"B66B3C")
                        .localRotation=Quaternion.Euler(0,-side*33,0);
                    Ball(fish,"Eye",new(.081f*side,.056f,.147f),Vector3.one*.038f,"203C44");
                }
            }
            return shoal;
        }

        static void SwimAway(Transform[] fish,float t)
        {
            for(int i=0;i<fish.Length;i++)
            {
                float u=t-.039f*i, turn=Ease(u,.35f,.62f), swim=Ease(u,.39f,.98f);
                float wave=Mathf.Sin(u*46);
                fish[i].localPosition=new(.26f-.54f*i+.054f*wave-.52f*swim,
                    .036f+.012f*Mathf.Sin(26*u),-.97f+.39f*i+1.31f*u-2.13f*swim);
                fish[i].localRotation=Quaternion.Euler(0,8*wave-158*turn,7*wave);
            }
        }

        sealed class AirScene
        {
            readonly Transform bird,leaves;
            readonly Transform[] embers=new Transform[5];
            readonly Transform[] wings=new Transform[2];
            readonly FamilyRig passer;
            public AirScene(Transform root,FamilyRig resident)
            {
                var witness=Group(root,"Passing neighbour",new(2.24f,0,.04f));
                witness.localRotation=Quaternion.Euler(0,-43,0);
                passer=new FamilyRig(witness,resident);
                // A charred patch and dispersing smoke, with no source of ignition.
                Ball(root,"Ash",new(0,.019f,0),new(.89f,.055f,.58f),"55534D");
                for(int i=0;i<5;i++)
                {
                    float x=.11f*i-.22f, z=.12f*Mathf.Cos(i);
                    Box(root,"Scorched paper",x,.051f,z,.17f,.009f,.13f,"756F63")
                        .localRotation=Quaternion.Euler(0,i*78,0);
                    embers[i]=Ball(root,"Cooling ember",new(x,.068f,z),Vector3.one,
                        i%2==0?"D76331":"E99B42");
                }
                var pot=Group(root,"Planter",new(1.44f,0,-.47f));
                Shape(pot,"Terracotta",PrimitiveType.Cylinder,new(0,.23f,0),new(.5f,.23f,.5f),"B56747");
                leaves=Group(pot,"Shrub",Vector3.up*.42f);
                for(int i=-3;i<=3;i++)
                    Ball(leaves,"Leaves",new(i*.065f,.32f,.076f*Mathf.Sin(i)),new(.19f,.71f,.18f),i%2==0?"699850":"89AA52")
                        .localRotation=Quaternion.Euler(0,0,-14*i);
                bird=Group(root,"Dove",Vector3.zero);
                Ball(bird,"Breast",Vector3.zero,new(.29f,.128f,.133f),"839396");
                Ball(bird,"Head",new(.114f,.076f,0),Vector3.one*.107f,"526B78");
                Ball(bird,"Eye",new(.13f,.084f,.046f),Vector3.one*.022f,"172D34");
                Ball(bird,"Bill",new(.165f,.065f,0),new(.065f,.023f,.026f),"D59240");
                for(int i=0;i<2;i++)
                {
                    wings[i]=Group(bird,"Wing",Vector3.zero);
                    Ball(wings[i],"Flight feathers",new(-.04f,0,.138f*(2*i-1)),new(.175f,.044f,.323f),"A4B1B5");
                }
            }

            public void Pose(float t)
            {
                for(int i=0;i<embers.Length;i++)
                {
                    var heat=(1-Ease(t,.13f,.71f))*(.87f+.12f*Mathf.Cos(t*56+3*i));
                    embers[i].localScale=new Vector3(.14f,.117f+.058f*Mathf.Sin(32*t+i),.125f)*heat;
                }
                float gust=Ease(t,.31f,.78f);
                float cough=gust*(.5f+.5f*Mathf.Sin(50*t));
                passer.Idle(6*t,0);
                passer.Chest.localRotation=Quaternion.Euler(4+7*cough,0,0);
                passer.Head.localRotation=Quaternion.Euler(cough*12,24*gust,0);
                var face=passer.Head.TransformPoint(new Vector3(.026f,.039f,.113f));
                passer.Grip(Vector3.Lerp(passer.RightHand.position,face,gust),passer.Chest.rotation);
                float flight=Ease(t,.19f,.69f);
                bird.localPosition=new(.71f+3.62f*flight,.087f+2.06f*flight,.46f+.53f*flight);
                for(int i=0;i<2;i++) wings[i].localRotation=Quaternion.Euler((2*i-1)*(69-66*gust)*Mathf.Cos(t*99),0,0);
                leaves.localRotation=Quaternion.Euler(0,0,-gust*(8+3*Mathf.Sin(t*23)));
            }
        }

        // A temporary reverse angle isolates a possible untreated-water
        // exposure from the safe garden tap. No resident changes position.
        IEnumerator CareCutaway(Transform parent)
        {
            var room=Group(parent,"Community clinic",new(0,36,0));
            const string white="F1EEE1",green="367D76";
            Box(room,"Floor",0,-.075f,0,6,.15f,6,"B5C8C0");
            Box(room,"Wall",0,1.6f,-1.14f,6,3.2f,.1f,white);
            Box(room,"Dado",0,.486f,-1.079f,6,.97f,.039f,"97C7BB");
            Box(room,"Clinic sign",0,1.98f,-1.043f,.83f,.73f,.105f,green);
            Box(room,"Health",0,1.98f,-.98f,.47f,.141f,.026f,white);
            Box(room,"Health",0,1.98f,-.98f,.141f,.47f,.026f,white);
            Box(room,"Seat",1.39f,.418f,-.56f,1.42f,.084f,.462f,green);
            foreach(int s in new[]{-1,1})
                Box(room,"Leg",1.39f+s*.58f,.201f,-.56f,.064f,.402f,.374f,green);
            // A warning inset, never a depiction of a child drinking.
            var counter=Group(room,"Untreated sample",new(0,0,1.10f));
            Box(counter,"Surface",0,.813f,0,1.63f,.12f,.61f,"B59167");
            Shape(counter,"Cup",PrimitiveType.Cylinder,new(0,.969f,0),new(.151f,.095f,.151f),white);
            var sample=Shape(counter,"Untreated water",PrimitiveType.Cylinder,new(0,1.067f,0),new(.137f,.004f,.137f),"777343");
            var warning=Group(counter,"Unsafe source",new(0,1.05f,.108f));
            foreach(int sign in new[]{-1,1})
                Box(warning,"Cross",0,0,0,.022f,.236f,.018f,"AC462B").localRotation=Quaternion.Euler(0,0,sign*45);
            outcomeLabel="Untreated water • possible illness";
            for(float t=0;t<1;t+=FilmDelta/2.27f)
            {
                var aim=sample.position-Vector3.up*.041f;
                warning.localScale=Vector3.one*Ease(t,.32f,.54f);
                Shot(aim+new Vector3(.04f,.281f-.112f*t,.43f),aim,42);
                cutFade=Ease(t,.83f,1);
                yield return null;
            }
            counter.gameObject.SetActive(false);
            var patient=Group(room,"Visitor",new(-.37f,0,0));
            var nurse=Group(room,"Care worker",new(.37f,0,0));
            patient.localRotation=Quaternion.Euler(0,48,0);
            nurse.localRotation=Quaternion.Euler(0,-62,0);
            var guest=new FamilyRig(patient,walks[3].rig);
            var carer=new FamilyRig(nurse,caretaker);
            Box(nurse,"Care badge",-.074f,1.058f,.111f,.106f,.134f,.016f,white);
            Box(nurse,"Badge detail",-.074f,1.094f,.122f,.089f,.026f,.01f,green);
            outcomeLabel="Care at the clinic";
            for(float t=0;t<1;t+=FilmDelta/3.19f)
            {
                cutFade=1-Ease(t,0,.13f);
                guest.Idle(t*3,0);
                carer.Idle(t*3,.5f);
                guest.Chest.localRotation=Quaternion.Euler(11-7*t,0,0);
                guest.Grip(patient.TransformPoint(new(.03f,.84f,.151f)),patient.rotation);
                float examine=Ease(t,.09f,.37f)*(1-Ease(t,.71f,.96f));
                carer.Grip(Vector3.Lerp(nurse.TransformPoint(new(.20f,.82f,.11f)),
                    guest.Head.TransformPoint(new(.015f,.128f,.089f)),examine),nurse.rotation);
                carer.Head.localRotation=Quaternion.Euler(6*Mathf.Sin(12*t),0,0);
                var aim=room.position+Vector3.up*1.261f;
                Shot(aim+new Vector3(.24f-.42f*t,.14f,2.97f-.41f*t),aim,49);
                yield return null;
            }
        }
    }
}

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
            var helper=new FamilyRig(actor,StandIn(caretaker,root));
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
        (Transform body,Transform tail)[] RiverLife(Transform root)
        {
            var shoal=new (Transform,Transform)[3];
            for(int i=0;i<shoal.Length;i++)
            {
                var fish=Group(root,"Tilapia",Vector3.zero);
                fish.localScale=Vector3.one*(1-.17f*i);
                Ball(fish,"Body",Vector3.zero,new(.24f,.18f,.55f),i==0?"DB9245":"C2AC77");
                Ball(fish,"Dorsal",new(0,.071f,-.045f),new(.041f,.082f,.253f),"A2673F");
                var fin=Group(fish,"Fin",new(0,0,-.218f));
                shoal[i]=(fish,fin);
                foreach(int side in new[]{-1,1})
                {
                    Ball(fin,"Tail",new(.066f*side,.008f,-.092f),new(.11f,.115f,.19f),"B66B3C")
                        .localRotation=Quaternion.Euler(0,-side*33,0);
                    Ball(fish,"Eye",new(.081f*side,.056f,.147f),Vector3.one*.038f,"203C44");
                }
            }
            return shoal;
        }

        static void SwimAway((Transform body,Transform tail)[] fish,float t)
        {
            for(int i=0;i<fish.Length;i++)
            {
                float u=t-.039f*i, wave=Mathf.Sin(u*46);
                var pose=RiverMotion.Sample(i,t);
                fish[i].body.localPosition=new(pose.x,.036f+.012f*Mathf.Sin(26*u),pose.z);
                fish[i].body.localRotation=Quaternion.Euler(0,pose.yaw+5*wave,5*wave);
                fish[i].tail.localRotation=Quaternion.Euler(0,(17+11*Ease(u,.35f,.62f))*wave,0);
            }
        }

        static Transform Dove(Transform root,Transform[] wings)
        {
            var bird=Group(root,"Bondok",Vector3.zero);
            Ball(bird,"Breast",Vector3.zero,new(.29f,.128f,.133f),"839396");
            Ball(bird,"Head",new(.114f,.076f,0),Vector3.one*.107f,"526B78");
            Ball(bird,"Eye",new(.13f,.084f,.046f),Vector3.one*.022f,"172D34");
            Ball(bird,"Bill",new(.165f,.065f,0),new(.065f,.023f,.026f),"D59240");
            for(int i=0;i<2;i++)
            {
                wings[i]=Group(bird,"Wing",Vector3.zero);
                Ball(wings[i],"Flight feathers",new(-.04f,0,.138f*(2*i-1)),new(.175f,.044f,.323f),"A4B1B5");
            }
            return bird;
        }

        // Imagined exposure only. Keep the same bird through the cut to care.
        void BirdAtWater(Transform bird,Transform[] wings,float t,Vector3 anchor)
        {
            float land=Ease(t,.03f,.38f), sip=Ease(t,.37f,.51f)*(1-Ease(t,.54f,.63f));
            float weak=Ease(t,.61f,.89f);
            float beat=Mathf.Sin(t*81);
            bird.localPosition=new Vector3(2.07f-.87f*(1-land),.166f+.72f*(1-land)-.032f*weak,
                -.18f+.27f*(1-land));
            bird.localRotation=Quaternion.Euler(0,180,-55*sip-18*weak);
            for(int i=0;i<2;i++)
                wings[i].localRotation=Quaternion.Euler((2*i-1)*Mathf.Lerp(38*beat-29,-63+4*beat,weak),0,0);
            float close=Ease(t,.02f,.41f);
            Vector3 focus=Vector3.Lerp(anchor+Vector3.right*2.01f,bird.position,close);
            Shot(focus+Vector3.Lerp(new(.85f,2.32f,-2.61f),new(-.16f,.36f,-.95f),close),focus,54-12*close);
            if(t>.69f) outcomeLabel="Bondok needs help";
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
                bird=Dove(root,wings);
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

        IEnumerator CareCutaway(Transform parent,Transform bird,Transform[] wings)
        {
            var room=Group(parent,"Community clinic",new(0,36,0));
            const string white="F1EEE1",green="367D76";
            const string wood="AA724C",trim="246464",linen="D9EAE5";
            Box(room,"Floor",0,-.075f,0,9,.15f,8,"B5C8C0");
            Box(room,"Ceiling",0,3.24f,0,9,.08f,8,white);
            Box(room,"Wall",0,1.6f,-1.46f,9,3.2f,.1f,white);
            Box(room,"Dado",0,.428f,-1.39f,9,.856f,.039f,"9ACCC4");
            Box(room,"Chair rail",0,.872f,-1.37f,9,.039f,.061f,trim);
            for(int s=-1;s<=1;s+=2)
                Box(room,"Return",s*4.46f,1.6f,0,.08f,3.2f,8,white);
            Box(room,"Clinic sign",-.65f,1.95f,-1.36f,.59f,.57f,.063f,green);
            Box(room,"Health",-.65f,1.95f,-1.318f,.33f,.105f,.026f,white);
            Box(room,"Health",-.65f,1.95f,-1.315f,.105f,.33f,.026f,white);

            // Daylight, waiting chairs and an open linen cabinet frame the actors.
            Box(room,"Window",1.91f,1.79f,-1.34f,1.85f,1.71f,.05f,"AEDADE");
            for(int i=-1;i<=1;i++)
                Box(room,"Mullion",1.91f+i*.92f,1.79f,-1.297f,.053f,1.76f,.053f,trim);
            foreach(float y in new[]{.94f,2.26f,2.64f})
                Box(room,"Frame",1.91f,y,-1.30f,1.89f,.054f,.06f,trim);
            Box(room,"Sill",1.91f,.897f,-1.23f,2.04f,.053f,.32f,wood);
            for(int i=0;i<2;i++)
            {
                float x=1.45f+i*.72f;
                Box(room,"Seat",x,.418f,-.71f,.67f,.088f,.526f,green);
                Box(room,"Back",x,.704f,-.951f,.67f,.411f,.084f,green);
                foreach(int s in new[]{-1,1})
                    Box(room,"Leg",x+s*.261f,.193f,-.71f,.044f,.386f,.412f,trim);
            }
            Box(room,"Cupboard",.537f,.991f,-1.324f,.736f,1.97f,.091f,"57756D");
            for(int s=-1;s<=1;s+=2)
                Box(room,"Side",.537f+s*.354f,.99f,-1.129f,.049f,1.98f,.438f,white);
            for(int i=0;i<4;i++)
            {
                float y=.791f+.392f*i;
                Box(room,"Shelf",.537f,y,-1.129f,.749f,.049f,.444f,white);
                if(i<3) for(int j=0;j<=i;j++)
                    Box(room,"Towel",.52f,y+.072f+.081f*j,-1.127f,.49f,.079f,.322f,j==1?"79B4AD":linen);
            }
            Box(room,"Door",.537f,.391f,-.95f,.691f,.772f,.066f,linen);
            Box(room,"Counter",-2.21f,.436f,-1.025f,1.59f,.872f,.69f,linen);
            Box(room,"Worktop",-2.21f,.888f,-1.025f,1.66f,.061f,.741f,wood);
            for(int i=0;i<3;i++)
            {
                Box(room,"Drawer",-2.21f,.177f+i*.265f,-.66f,1.54f,.25f,.036f,white);
                Box(room,"Pull",-2.21f,.227f+i*.265f,-.629f,.284f,.025f,.038f,trim);
                Shape(room,"Jar",PrimitiveType.Cylinder,new(-1.72f-i*.19f,1.009f,-1.03f),new(.129f,.09f,.129f),white);
                Shape(room,"Lid",PrimitiveType.Cylinder,new(-1.72f-i*.19f,1.11f,-1.03f),new(.134f,.014f,.134f),green);
            }
            foreach(var pos in new[]{new Vector3(.539f,1.993f,-1.09f),new Vector3(2.61f,.925f,-1.19f)})
            {
                Shape(room,"Pot",PrimitiveType.Cylinder,pos+Vector3.up*.107f,new(.242f,.107f,.242f),"BC805A");
                for(int i=0;i<9;i++)
                {
                    float a=i*2.4f;
                    Ball(room,"Leaf",pos+new Vector3(.123f*Mathf.Sin(a),.26f+.025f*(i%3),.123f*Mathf.Cos(a)),
                        new(.111f,.046f,.281f),i%2==0?"468456":"75A350").localRotation=Quaternion.Euler(-23,i*137.51f,0);
                }
            }
            Box(room,"Exam couch",-.68f,.357f,-.286f,1.82f,.093f,.605f,green);
            Box(room,"Linen",-.68f,.407f,-.286f,1.26f,.018f,.61f,white);
            for(int s=-1;s<=1;s+=2)
                Box(room,"Support",-.68f+.75f*s,.16f,-.309f,.062f,.32f,.49f,trim);
            Ball(room,"Pillow",new(-1.31f,.471f,-.309f),new(.544f,.17f,.495f),linen);
            // The same dove rests on the linen in the temporary clinic.
            var counter=Group(room,"Exam table",new(-.39f,0,.55f));
            foreach(int side in new[]{-1,1})
                Box(counter,"Support",side*.33f,.37f,0,.06f,.74f,.44f,wood);
            Box(counter,"Surface",0,.77f,0,.88f,.06f,.49f,green);
            Box(counter,"Linen",0,.813f,0,.74f,.026f,.44f,white);
            bird.localPosition=room.localPosition+new Vector3(-.32f,.892f,.55f);
            var nurse=Group(room,"Care worker",new(.21f,0,.056f));
            nurse.localRotation=Quaternion.Euler(0,-45,0);
            nurse.localScale=Vector3.one*1.10f;
            var carer=new FamilyRig(nurse,StandIn(caretaker,room));
            Box(carer.Chest,"Care badge",-.086f,.257f,.148f,.094f,.106f,.016f,white);
            Box(carer.Chest,"Badge detail",-.086f,.28f,.159f,.072f,.021f,.01f,green);
            outcomeLabel="Care at the clinic";
            for(float t=0;t<1;t+=FilmDelta/5.46f)
            {
                float examine=Ease(t,.12f,.43f)*(1-Ease(t,.60f,.85f));
                float recover=Ease(t,.61f,.94f);
                bird.localRotation=Quaternion.Euler(0,0,Mathf.Lerp(-15,6,recover));
                for(int i=0;i<2;i++)
                    wings[i].localRotation=Quaternion.Euler((1-2*i)*(44+18*recover+3*Mathf.Sin(t*29)),0,0);
                carer.Idle(t*3,.5f);
                carer.Chest.localRotation=Quaternion.Euler(19*examine,0,0);
                carer.Head.localRotation=Quaternion.Euler(21+5*examine,-6,0);
                var rest=nurse.TransformPoint(new(.20f,.82f,.11f));
                var touch=bird.position+new Vector3(.05f,.17f,-.04f);
                carer.Grip(Vector3.Lerp(rest,touch,examine),nurse.rotation*Quaternion.Euler(-49*examine,0,0));
                float reveal=Ease(t,.03f,.49f);
                var aim=Vector3.Lerp(bird.position,room.position+new Vector3(-.14f,1.27f,.33f),reveal);
                Shot(aim+Vector3.Lerp(new(-.06f,.22f,.91f),new(-.23f,.18f,2.13f),reveal),aim,44);
                yield return null;
            }
        }
    }
}

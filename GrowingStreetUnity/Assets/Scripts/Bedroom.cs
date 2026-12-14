using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    static class Bedroom
    {
        public static readonly Vector3 Origin=new(-StreetDetails.VillaX,.024f,StreetDetails.VillaZ);
        public static readonly Vector3 Door=Origin+Vector3.forward*1.32f;
        public static readonly Vector3 Bed=Origin+new Vector3(-1.88f,0,-.50f);
        public static readonly Vector3 Bedside=Bed+Vector3.right*1.06f;
        public static readonly Vector3 Wake=Origin+new Vector3(-.29f,.028f,-.46f);

        // Local villa units. The opening matches the lintel and raised jambs.
        public static void Shell(Transform h,string plaster,float height)
        {
            Box(h,"Upper storey",0,(height+2.35f)/2,0,5.30f,height-2.35f,4,plaster,true,true);
            Box(h,"Rear wall",0,1.175f,-1.91f,5.3f,2.35f,.18f,plaster,true,true);
            Box(h,"Header",0,2.18f,1.91f,1.08f,.34f,.18f,plaster,true,true);
            foreach(int side in new[]{-1,1})
            {
                Box(h,"Room wall",side*2.56f,1.175f,0,.18f,2.35f,3.64f,plaster,true,true);
                Box(h,"Entry wall",side*1.595f,1.175f,1.91f,2.11f,2.35f,.18f,plaster,true,true);
            }
            // World floor and patio meet at y=.024.
            Box(h,"Room floor",0,.01017f,0,5.12f,.02034f,3.86f,"DBB487",true);
        }

        public static Transform Furnish(Transform world)
        {
            var room=Group(world,"Hamza's room",Origin);
            const string wood="875538", teal="287872", cream="FFEBC4";
            for(int i=0;i<18;i++)
                Box(room,"Oak plank",(i-8.5f)*.305f,.001f,0,.303f,.002f,3.93f,i%3==1?"DFB17B":"E1BB92");
            Box(room,"Kilim",.12f,.004f,.1f,2.43f,.005f,2.21f,"B85138");
            for(int i=-3;i<=3;i++)
            {
                Box(room,"Woven stripe",.12f,.007f,.10f+i*.31f,2.4f,.002f,.038f,cream);
                for(int j=-2;j<=2;j++)
                    Box(room,"Diamond",.12f+j*.43f,.008f,.1f+i*.31f,.135f,.003f,.135f,teal)
                        .localRotation=Quaternion.Euler(0,45,0);
            }
            var bed=Group(room,"Bed",Bed-Origin);
            Box(bed,"Frame",0,.20f,0,1.16f,.4f,2.14f,wood,true);
            Box(bed,"Headboard",0,.55f,-1.064f,1.2f,1.1f,.074f,wood,true);
            Box(bed,"Mattress",0,.475f,0,1.14f,.15f,2.07f,cream,true);
            Box(bed,"Quilt",0,.54f,.28f,1.15f,.103f,1.506f,teal);
            Ball(bed,"Cotton pillow",new(0,.573f,-.736f),new(.84f,.185f,.42f),"FFEDDB");
            for(int i=0;i<3;i++) Box(bed,"Linen band",0,.594f,.57f+.13f*i,1.152f,.008f,.054f,cream);
            Box(room,"Desk",1.62f,.75f,-1.51f,1.79f,.084f,.72f,wood,true);
            foreach(int s in new[]{-1,1})
            {
                Box(room,"Desk trestle",1.62f+s*.76f,.353f,-1.51f,.08f,.706f,.64f,wood,true);
                Box(room,"Curtain",s*2.718f,1.45f,0,.078f,1.99f,2.86f,teal);
                for(int j=-1;j<=1;j+=2)
                {
                    Box(room,"Interior window",s*2.658f,1.47f,j*.92f,.042f,1.39f,.95f,"A4CCCD");
                    Box(room,"Sash",s*2.621f,1.47f,j*.92f,.042f,1.39f,.047f,cream);
                    Box(room,"Sash",s*2.621f,1.47f,j*.92f,.042f,.047f,.95f,cream);
                }
            }
            for(int i=0;i<6;i++)
                Box(room,"School book",1.01f+i*.076f,.93f,-1.68f,.07f,.276f,.206f,i%2==0?teal:"E49A4D");
            Box(room,"Open sketchbook",1.79f,.81f,-1.36f,.49f,.034f,.32f,cream);
            Box(room,"Picture frame",0,1.65f,-1.94f,1.53f,1.04f,.07f,wood);
            Box(room,"Nile sky",0,1.65f,-1.895f,1.39f,.90f,.026f,"89CBD9");
            Box(room,"Nile",0,1.328f,-1.87f,1.39f,.25f,.026f,teal);
            Ball(room,"Setting sun",new(.31f,1.78f,-1.85f),new(.38f,.38f,.04f),"FFB348");
            Box(room,"Sail",-.22f,1.66f,-1.84f,.21f,.35f,.03f,cream).localRotation=Quaternion.Euler(0,0,-21);
            Box(room,"Felucca",-.21f,1.46f,-1.82f,.49f,.071f,.03f,wood);
            // A pocket door avoids a swing through a waiting player. It slides
            // on the inside face of the front wall, clear of the arch.
            var door=Group(world,"Sliding cedar door",Origin+Vector3.forward*1.918f);
            Box(door,"Cedar",0,1.178f,0,1.259f,2.356f,.086f,"235755",true);
            for(int i=-1;i<=1;i++)
                foreach(int s in new[]{-1,1})
                    Box(door,"Raised panel",i*.395f,1.12f,s*.047f,.335f,1.95f,.022f,teal);
            foreach(int s in new[]{-1,1})
                Box(door,"Brass pull",-.444f,1,s*.082f,.042f,.35f,.051f,"E4BA74");
            return door;
        }
    }
}

using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    static class StreetDetails
    {
        const string Trim="EFDFC3", Iron="274644";
        public static void Facade(Transform house,float height,int variant)
        {
            foreach(int side in new[]{-1,1})
            {
                Box(house,"Pilaster",side*2.48f,height*.5f,2.048f,.245f,height,.125f,Trim);
                Box(house,"Raised door panel",side*.225f,1.05f,2.106f,.35f,1.42f,.045f,"275952");
                Box(house,"Door surround",side*.58f,1.05f,2.085f,.112f,2.1f,.14f,Trim);
                Box(house,"Stone base",side*1.615f,.18f,2.04f,1.97f,.36f,.13f,"C0A384");
                Box(house,"Roof parapet",side*2.56f,height+.22f,0,.15f,.40f,4,Trim);
            }
            Box(house,"Lintel",0,2.08f,2.1f,1.35f,.14f,.22f,Trim);
            Box(house,"Roof parapet",0,height+.21f,1.92f,5.15f,.34f,.14f,Trim);
            Box(house,"Roof lip",0,height+.41f,1.92f,5.25f,.07f,.21f,"D7C29E");
            Ball(house,"Door knob",new Vector3(.32f,1.06f,2.156f),Vector3.one*.086f,"D7A65B");
            Box(house,"Street number",-.796f,1.54f,2.045f,.255f,.225f,.095f,"30777A");
            Box(house,"Lantern bracket",.77f,1.93f,2.16f,.035f,.05f,.32f,Iron);
            Box(house,"Frosted lantern",.77f,1.78f,2.27f,.15f,.235f,.15f,"FFE6AD");
            for(int j=0;j<2;j++)
                Box(house,"Lantern frame",.77f,1.66f+j*.24f,2.27f,.19f,.035f,.19f,Iron);
            if(variant%3==0)
            {
                Shape(house,"Roof cistern",PrimitiveType.Cylinder,new Vector3(1.21f,height+.61f,-.36f),
                    new Vector3(1.05f,.56f,1.05f),"54777B");
                for(int j=0;j<3;j++) Shape(house,"Cistern band",PrimitiveType.Cylinder,
                    new Vector3(1.21f,height+.34f+j*.36f,-.36f),new Vector3(1.095f,.023f,1.095f),Iron);
            }
        }

        public static void SideWindows(Transform house,int floors,string shutter)
        {
            for (int side=-1;side<=1;side+=2)
            {
                var facade=Group(house,"Side elevation",new Vector3(2.65f*side,0,0));
                facade.localRotation=Quaternion.Euler(0,90*side,0);
                for (int f=0;f<floors;f++)
                {
                    float y=f*2.45f+1.38f;
                    for (int j=-1;j<=1;j+=2)
                    {
                        float x=j*.96f;
                        Box(facade,"Side frame",x,y,.035f,.97f,1.17f,.09f,Trim);
                        Box(facade,"Glazing",x,y,.092f,.84f,1.04f,.045f,"274856");
                        Box(facade,"Side sash",x,y,.116f,.042f,1.05f,.03f,Trim);
                        Box(facade,"Shutter",x+j*.58f,y,.081f,.26f,1.09f,.095f,shutter);
                        Box(facade,"Sill",x,y-.62f,.087f,1.11f,.085f,.24f,Trim);
                    }
                }
            }
        }

        // The playable island, map, and road loop all use the same survey, in metres.
        public const float EdgeX=10.82f, EdgeZ=12.54f, VillaX=6.68f, VillaZ=-9.16f;
        public const float StreetX=13.61f, StreetZ=21.65f, RoadWidth=5.2f;
        public static readonly Vector3 Stand=new(-5.17f,0,8.92f);

        static void Railing(Transform root,float x,float z,float yaw,float half)
        {
            var fence=Group(root,"Garden promenade",new Vector3(x,0,z));
            fence.localRotation=Quaternion.Euler(0,yaw,0);
            int n=Mathf.RoundToInt(half);
            float span=half*2/n;
            Box(fence,"Limestone base",0,.142f,0,half*2,.284f,.31f,"CBAA85");
            Box(fence,"Coping",0,.299f,0,half*2,.06f,.342f,"EAD5AF");
            Box(fence,"Handrail",0,.92f,0,half*2,.065f,.072f,Iron);
            Box(fence,"Lower rail",0,.48f,0,half*2,.041f,.043f,Iron);
            for(int i=0;i<n;i++)
            {
                float start=-half+i*span;
                Box(fence,"Finial",start,.993f,0,.126f,.09f,.126f,"B3A071");
                for(int j=0;j<7;j++)
                {
                    float width=j==0?.087f:.028f;
                    Box(fence,"Picket",start+j*span/7,.628f,0,width,.636f,width,Iron);
                }
            }
            var limit=fence.gameObject.AddComponent<BoxCollider>();
            limit.center=Vector3.up*.48f;
            limit.size=new Vector3(half*2,.96f,.32f);
        }

        public static void Build(Transform root)
        {
            House(root,-VillaX,VillaZ,2,0);
            House(root, VillaX,VillaZ,2,1);
            foreach(int side in new[]{-1,1})
            {
                for(int i=-1;i<=1;i++)
                    House(root,i*7.52f,side*16.35f,i==0?3:2,4+i+side,side>0?180:0);
                for(int i=0;i<5;i++)
                    House(root,side*(20.42f+.3f*(i%2)),(i-2)*7.64f,2+(i+1)%2,i+1,-side*90);
                Railing(root,side*EdgeX,0,side*90,EdgeZ);
                Railing(root,0,side*EdgeZ,side>0?0:180,EdgeX);
                // Tiled ground and road have different heights and surfaces. No flush faces.
                Box(root,"Asphalt",side*StreetX,.004f,0,RoadWidth,.018f,StreetZ*2+RoadWidth,"626665");
                Box(root,"Cross street",0,.004f,side*StreetZ,StreetX*2-RoadWidth,.018f,RoadWidth,"626665");
                Box(root,"Opposite pavement",side*17.2f,.043f,0,1.94f,.087f,38,"BBAA95");
                for(int i=-12;i<=12;i++)
                {
                    Box(root,"Curb",side*16.30f,.076f,i*1.5f,.17f,.15f,1.48f,
                        i%2==0?"E6D8B6":"59605A");
                    if(i%2==0) Box(root,"Road marking",side*StreetX,.016f,i*1.50f,.087f,.008f,1.15f,"DECEAC");
                }
                for(int i=-3;i<=3;i++)
                    Box(root,"Road marking",3*i,.016f,side*StreetZ,1.15f,.008f,.087f,"DECEAC");
                for(int i=0;i<3;i++)
                {
                    Vector3 pos=new(side*10.27f,0,-9.8f+i*8.48f);
                    var lamp=Group(root,"Promenade lantern",pos);
                    Shape(lamp,"Post",PrimitiveType.Cylinder,Vector3.up*1.7f,new Vector3(.106f,1.7f,.106f),Iron,true);
                    Shape(lamp,"Foot",PrimitiveType.Cylinder,Vector3.up*.24f,new Vector3(.24f,.24f,.24f),Iron);
                    Box(lamp,"Lantern",0,3.45f,0,.33f,.52f,.33f,"FFF3CA");
                    Box(lamp,"Lantern cap",0,3.74f,0,.43f,.09f,.43f,Iron);
                    Box(lamp,"Lantern base",0,3.19f,0,.38f,.085f,.38f,Iron);
                    for(int j=0;j<4;j++)
                        Box(lamp,"Frame",j%2==0?-.16f:.16f,3.45f,j<2?-.16f:.16f,.031f,.54f,.031f,Iron);
                }
            }
            // Recessed market bay, outside the through route and facing the pergola.
            Box(root,"Market terrace",Stand.x,.01f,8.5f,4.16f,.02f,3.82f,"BD9D79",false,true);
            Market(root,Stand,180);
            var arch=Group(root,"Garden walk",new Vector3(0,.02f,-8.15f));
            for(int row=0;row<5;row++)
                for(int j=-1;j<=1;j++)
                    Box(arch,"Terracotta paver",j*.73f,0,-row*.81f,.715f,.034f,.789f,"E8B58B");
            for(int side=-1;side<=1;side+=2)
                for(int i=0;i<5;i++)
                    Box(arch,"Border trim",side*1.17f,.013f,-i*.81f,.135f,.058f,.79f,"C2B29A",false,true);
        }

        static void Market(Transform root,Vector3 at,float yaw)
        {
            var stall=Group(root,"Produce stand",at);
            stall.localRotation=Quaternion.Euler(0,yaw,0);
            Box(stall,"Counter",0,.51f,0,2.76f,1.02f,.92f,"A36943",true);
            Box(stall,"Cedar beam",0,2.432f,-.31f,2.76f,.083f,.115f,"855236");
            for(int row=0;row<5;row++)
                Box(stall,"Slat",0,.135f+.19f*row,.465f,2.69f,.166f,.034f,row%2==0?"BC8150":"AE7245");
            foreach(int side in new[]{-1,1})
                Box(stall,"Cedar post",side*1.29f,1.23f,-.31f,.092f,2.46f,.092f,"855236");
            for(int j=0;j<11;j++)
            {
                string stripe=j%2==0?"DF863F":"FFE9BC";
                Box(stall,"Canvas",.266f*(j-5),2.34f,.27f,.266f,.044f,1.78f,stripe).localRotation=Quaternion.Euler(12,0,0);
                Box(stall,"Valance",.266f*(j-5),2.061f,1.13f,.264f,.198f,.043f,stripe);
            }
            for(int j=-1;j<=1;j++)
            {
                Box(stall,"Crate",j*.88f,1.075f,0,.83f,.155f,.80f,"AF804B");
                for(int i=0;i<8;i++)
                    Ball(stall,"Produce",new Vector3(j*.88f+(i%4-1.5f)*.165f,1.19f,(i/4-.5f)*.235f),
                        new Vector3(.158f,.155f,.16f),j<0?"F6AD45":j==0?"9FBE56":"C04A31");
            }
        }
    }
}

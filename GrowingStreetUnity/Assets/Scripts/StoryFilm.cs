using System.Collections;
using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        int lesson;
        float filmTime;
        IEnumerator Lesson(int id,float duration)
        {
            lesson=id;
            for(float t=0;t<1;t+=Time.deltaTime/duration)
            {
                filmTime=t;
                yield return null;
            }
            lesson=0;
        }

        void DrawFilm(Rect r)
        {
            float h=r.height;
            if(cutFade>0) Fill(Full,new Color(.04f,.093f,.14f,cutFade));
            if(Step==TaskId.Visit && storyCamera && lesson==0)
            {
                var weekBox=Area(r,.306f,.797f,.388f,.126f);
                Plate(weekBox,Panel,Edge,h*.04f);
                DrawText(weekBox,null,filmTime<.13f?"NEXT DAYS":"WEEK   "+(1+Mathf.FloorToInt(filmTime*4)),.055f*h,Ivory,true);
            }
            if(lesson==8)
            {
                var returnHint=Area(r,.20f,.81f,.60f,.12f);
                Plate(returnHint,Panel,Edge,h*.028f);
                DrawText(returnHint,null,"Try again at the station",h*.045f,Ivory,true);
                return;
            }
            if(negative || lesson==7)
            {
                var note=Area(r,.19f,.804f,.62f,.134f);
                Plate(note,Panel,Edge,h*.031f);
                DrawText(Area(note,.035f,.01f,.93f,.375f),null,negative?"WHAT IF?":"DELIVERED",h*.036f,Mint,true);
                DrawText(Area(note,.035f,.38f,.93f,.57f),null,negative?Consequences[story.delivered]:"+15",h*.043f,Ivory);
                return;
            }
            if(Step==TaskId.Travel && story.ServiceRoute && story.delivered==3 && storyCamera)
            {
                var stamp=Area(r,.255f,.81f,.49f,.104f);
                Plate(stamp,Panel,Edge,h*.028f);
                DrawText(stamp,null,"A specialist takes the tank",h*.041f,Ivory);
            }
            if(lesson==0)
            {
                if(Step==TaskId.Garden && storyCamera)
                    for(int i=0;i<litter.Length;i++)
                    {
                        var pos=view.WorldToScreenPoint(Pieces[i]);
                        float radius=h*(.073f+.011f*Mathf.Sin(Time.time*6+i));
                        if(pos.z<=0) continue;
                        _=Disc;
                        GUI.color=Sand;
                        GUI.DrawTexture(Around(new(pos.x,Screen.height-pos.y),radius),stickRing);
                        GUI.color=Color.white;
                    }
                return;
            }
            var card=Area(r,.19f,.19f,.62f,.62f);
            Plate(card,Panel,Edge,h*.047f);
            Fill(Area(card,.08f,.91f,.84f*filmTime,.013f),Mint,h*.004f);
            if(lesson==1)
            {
                float t=filmTime*3;
                int i=Mathf.Min(2,(int)t);
                t-=i;
                float lift=Ease(t,.17f,.39f)*(1-Ease(t,.63f,.84f));
                float reach=Ease(t,.28f,.73f);
                float open=1-Ease(t,.07f,.19f)+Ease(t,.78f,.88f);
                var p=Area(card,.19f+.626f*reach,.59f-.218f*lift-.15f*reach,0,0).center;
                ItemIcon(p+Vector2.up*(h*.13f*Ease(t,.82f,.97f)),i,h*.102f);
                DrawGrabber(p-Vector2.up*(h*.068f*open),h*.237f,open);
                Fill(Area(card,.722f,.54f,.188f,.165f),BinPaintColor(i),.015f*h);
                Fill(Area(card,.709f,.515f,.214f,.04f),Ivory,.008f*h);
                ItemIcon(Area(card,.816f,.63f,0,0).center,i,h*.064f);
                DrawText(Area(card,.08f,.725f,.84f,.17f),null,"Gloves on  /  Pick up  /  Sort",h*.046f,Ivory);
            }
            else if(lesson==2)
            {
                float level=Ease(filmTime,.12f,.87f);
                Fill(Area(card,.13f,.59f+.09f*level,.28f*(1-level),.093f*(1-level)),Mint,.04f*h);
                Fill(Area(card,.62f,.2f,.18f,.48f),Edge,h*.018f);
                Fill(Area(card,.63f,.65f-.41f*level,.16f,.41f*level),Mint,.01f*h);
                Fill(Area(card,.615f,.18f,.19f,.053f),Sand,.008f*h);
                for(int i=0;i<7;i++)
                {
                    float t=Mathf.Repeat(i/7f+filmTime*2,1);
                    Fill(Around(Area(card,.3f+t*.32f,.599f-.18f*Mathf.Sin(t*3.14f),0,0).center,h*.022f),Mint,h*.012f);
                }
                DrawText(Area(card,.08f,.725f,.84f,.17f),null,"With an adult  /  Closed tank",h*.046f,Ivory);
            }
            else if(lesson==4)
            {
                float f=filmTime*3;
                int i=(int)f;
                f=Ease(f-i,.04f,.95f);
                var point=Area(card,.20f+.58f*f,.38f-.132f*Mathf.Sin(f*3.14159f),0,0).center;
                if(!fruitArt) fruitArt=Resources.Load<Texture2D>("Maadi/Lunch");
                if(i==0) Sprite(Around(point,.179f*h),fruitArt,0,2,Ivory);
                else if(i==1)
                {
                    // A disused metal tin becomes a new sheet and then a fresh can.
                    float press=Mathf.Sin(f*Mathf.PI);
                    var tin=Around(point,h*.118f);
                    Fill(Area(tin,.14f,.42f*press,.72f,1-.84f*press),Ivory,h*.012f);
                    Fill(Area(tin,.14f,.4f,.72f,.2f),f<.5f?Mint:Sand,.006f*h);
                    for(int j=0;j<6;j++)
                    {
                        var xy=new Vector2(Mathf.Sin(j*1.047f+f*5),Mathf.Cos(j*1.047f+f*5));
                        Fill(Around(point+xy*h*.082f,.039f*h),Mint,.014f*h);
                    }
                }
                else
                {
                    Fill(Area(card,.71f,.47f,.152f,.20f),Mint,.016f*h);
                    Fill(Around(point+Vector2.up*(h*.095f*Ease(f,.78f,1)),.066f*h),Ivory,h*.033f);
                }
                DrawText(Area(card,.06f,.7f,.88f,.17f),null,i==0?"Reuse":i==1?"Recycle":"Dispose safely",.053f*h,Ivory);
            }
            else if(lesson==3) PlantFilm(card,h);
            else if(lesson==5 || lesson==6)
            {
                Icon(Area(card,.38f,.084f,.24f,.29f),Glyph.Leaf,Mint);
                if(lesson==6) DrawText(Area(card,.63f,.127f,.31f,.16f),null,"+15   /   "+story.Points,.046f*h,Mint,true);
                DrawText(Area(card,.05f,.394f,.9f,.22f),null,lesson==5?"Mission 01 Completed":"Mission 02 Completed",.075f*h,Ivory,true);
                DrawText(Area(card,.06f,.616f,.88f,.167f),null,lesson==5?"+50   /   Care for your tree":"Level 2 unlocked",.05f*h,Sand);
            }
        }

        static readonly string[] PlantSteps={"Find the spot","Dig","Place the sapling","Cover the roots","Water once","Keep caring"};
        void PlantFilm(Rect card,float h)
        {
            float phase=filmTime*6;
            int k=(int)phase;
            float t=phase-k;
            float f=Ease(t,0,1);
            float gap=Ease(phase,1.15f,1.85f)*(1-Ease(phase,3.16f,3.8f));
            float scale=h*.196f;
            Fill(Area(card,.12f,.576f,.76f,.118f),CourtyardArt.ColorOf("865639"),.012f*h);
            Fill(Area(card,.5f-gap*.084f,.54f,.168f*gap,.123f),Ink,.014f*h);
            if(k==0)
            {
                float pulse=.071f+Mathf.Sin(t*7)*.019f;
                Fill(Area(card,.5f-pulse,.552f,2*pulse,.035f),Sand,.01f*h);
            }
            if(k>=2)
            {
                float y=.421f-.18f*(1-Ease(phase,2,2.88f));
                Fill(Area(card,.495f,y,.01f,.156f),Mint);
                Icon(Area(card,.431f,y-.136f,.138f,.189f),Glyph.Leaf,Mint);
                if(k==2) Fill(Area(card,.462f,y+.124f,.076f,.08f),CourtyardArt.ColorOf("AF774D"),.024f*h);
            }
            if(k==1 || k==3)
            {
                float swing=Mathf.Sin(f*Mathf.PI);
                var p=Area(card,.58f+(k==3?.15f*(1-f):.03f*f),.292f+.139f*swing,0,0).center;
                var old=GUI.matrix;
                GUIUtility.RotateAroundPivot(-23+34*swing,p);
                DrawTool(Around(p,scale),Tool.Trowel);
                GUI.matrix=old;
                for(int i=0;i<7;i++)
                    Fill(Around(Area(card,.52f+.14f*(k==3?1-f:f),.564f-swing*(.13f+.061f*Mathf.Sin(i*4)),0,0).center,h*.019f),Sand,h*.011f);
            }
            if(k>=4)
            {
                var p=Area(card,.717f,.22f,0,0).center;
                var old=GUI.matrix;
                GUIUtility.RotateAroundPivot(-27-20*Mathf.Sin(f*3.14f),p);
                DrawTool(Around(p,scale),Tool.Can);
                GUI.matrix=old;
                for(int i=0;i<6;i++)
                {
                    float u=Mathf.Repeat(f*2+i/6f,1);
                    Fill(Around(Area(card,.631f-.09f*u,.302f+.268f*u*u,0,0).center,h*.016f),Mint,h*.009f);
                }
                if(k==5) Icon(Area(card,.16f,.16f,.18f,.26f),Glyph.Sun,Sand);
            }
            DrawText(Area(card,.08f,.718f,.84f,.17f),null,PlantSteps[k],h*.048f,Ivory);
        }
        static void DrawGrabber(Vector2 end,float length,float open)
        {
            // The finger pads close before the lift and spread over the tray.
            var origin=end-Vector2.up*length;
            Rect At(float x,float y,float w,float h)=>new(origin.x+length*x,origin.y+length*y,length*w,length*h);
            Fill(At(-.033f,.19f,.066f,.58f),Ivory,.02f*length);
            Fill(At(-.061f,.71f,.122f,.078f),Sand,.024f*length);
            for(int side=-1;side<=1;side+=2)
            {
                var old=GUI.matrix;
                GUIUtility.RotateAroundPivot(-side*(24+open*25),origin+Vector2.up*(.736f*length));
                Fill(At(-.026f,.736f,.052f,.285f),Mint,.015f*length);
                Fill(At(-.047f,.971f,.094f,.083f),Sand,.02f*length);
                GUI.matrix=old;
            }
            Fill(At(-.091f,0,.176f,.273f),Sand,length*.036f);
            Fill(At(-.251f,.032f,.281f,.274f),Mint,length*.074f);
            Fill(At(-.338f,.061f,.121f,.212f),Ivory,length*.025f);
            for(int j=0;j<4;j++)
                Fill(At(-.102f,.038f+.069f*j,.212f-.013f*j,.061f),Mint,length*.029f);
            Fill(At(-.195f,-.021f,.223f,.092f),Mint,length*.043f);
        }

        Color BinPaintColor(int i)=>CourtyardArt.ColorOf(BinPaint[i]);
        void ItemIcon(Vector2 p,int i,float size)
        {
            var box=Around(p,size);
            Fill(Area(box,.24f,.12f,.52f,.8f),i==0?Ivory:BinPaintColor(i),i==0?0:.12f*size);
            if(i==1) Fill(Area(box,.38f,-.02f,.24f,.24f),Mint);
            for(int j=0;j<(i==0?3:1);j++) Fill(Area(box,.31f,.4f+.1f*j,.38f,.045f),i==0?Ink:Ivory);
        }
    }
}

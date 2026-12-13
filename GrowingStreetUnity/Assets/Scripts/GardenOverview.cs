using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        bool district;
        float oldFogStart,oldFogEnd;
        bool overhead;
        static readonly string[] Stories={
            "The little seed","The lunchbox","The toy hospital","Home inspectors","Seeds we share"
        };

        void ToggleDistrict()
        {
            district=!district;
            if(district)
            {
                if(!mapArt) mapArt=Resources.Load<Texture2D>("Maadi/District");
                LeaveOverview();
                view.cullingMask=0;
                ResetMap();
            }
            else
            {
                if(selectedStage>=2) selectedStage=CurrentStage;
                PositionOverview();
            }
        }

        void LeaveOverview()
        {
            if(!overhead) return;
            overhead=false;
            if(first && carrying) basket.gameObject.SetActive(true);
            view.orthographic=false;
            RenderSettings.fogStartDistance=oldFogStart;
            RenderSettings.fogEndDistance=oldFogEnd;
        }

        // The very same camera and courtyard. WorldToScreenPoint keeps the pins on
        // their real beds on wide phones, tablets and screens with a camera cutout.
        void PositionOverview()
        {
            if(!overhead)
            {
                overhead=true;
                if(first && carrying) basket.gameObject.SetActive(false);
                oldFogStart=RenderSettings.fogStartDistance;
                oldFogEnd=RenderSettings.fogEndDistance;
                RenderSettings.fogStartDistance=42;
                RenderSettings.fogEndDistance=96;
            }
            view.cullingMask=~0;
            view.orthographic=true;
            Rect safe=Layout;
            bool inGame=mode==ScreenMode.GardenMap;
            Vector2 center=Area(safe,0,0,.69f,inGame?1:.85f).center;
            // Keep the complete walkable perimeter on the in-game map, including
            // the two promenades. The campaign preview stays closer to the beds.
            float span=inGame?StreetDetails.EdgeZ+1.05f:10.6f;
            float radius=Mathf.Max(span,16.8f*safe.height/safe.width)*Screen.height/safe.height;
            view.orthographicSize=radius;
            Quaternion q=Quaternion.Euler(inGame?74:67,0,0);
            Vector3 focus=new Vector3(0,0,inGame?.27f:-.4f);
            float dx=(.5f-center.x/Screen.width)*2*radius*view.aspect;
            float dy=(center.y/Screen.height-.5f)*2*radius;
            view.transform.SetPositionAndRotation(focus+q*new Vector3(dx,dy,-28),q);
        }

        Vector2 ProjectMap(Vector3 world)
        {
            Vector3 p=view.WorldToScreenPoint(world);
            return new Vector2(p.x,Screen.height-p.y);
        }

        void DrawOverview(Rect r,bool inGame)
        {
            float h=r.height;
            Rect side=Area(r,.688f,0,.312f,inGame?1:.835f);
            Plate(side,Panel,Edge,.035f*h);
            var title=Area(side,.05f,.035f,.90f,.107f);
            DrawText(title,null,inGame?"GARDEN MAP":"FAMILY GARDEN",.062f*h,Ivory,true);
            float d=h*.118f;
            RoundButton(new Rect(r.x,r.y,d,d),1,Glyph.Back,inGame?Resume:Home);
            if(!inGame)
            {
                Button(Area(r,.105f,.006f,.215f,.107f),2,"level_map","All 10 stops",ToggleDistrict,false,Glyph.Map);
                DrawText(Area(side,.07f,.151f,.86f,.078f),null,"01    /    "+Stories[0],.039f*h,Mint);
                for(int i=0;i<2;i++)
                {
                    int index=i;
                    Rect card=Area(side,.06f,.262f+.214f*i,.88f,.18f);
                    bool active=selectedStage==i;
                    Plate(card,active?Sand:Ink,active?Ivory:Edge,h*.021f);
                    DrawText(Area(card,.055f,.08f,.12f,.84f),null,Numbers[i],.077f*h,active?Ink:Sand,true);
                    DrawText(Area(card,.20f,.08f,.62f,.84f),StageKeys[i],LevelNames[i],h*.038f,active?Ink:Ivory);
                    Icon(Area(card,.84f,.24f,.13f,.52f),finishedStages>i?Glyph.Check:finishedStages<i?Glyph.Lock:Glyph.Leaf,active?Ink:Mint);
                    Hit(card,12+i,()=>selectedStage=index);
                }
                DrawText(Area(side,.035f,.706f,.93f,.075f),null,"Day "+savedDay+"    /    "+savedHarvest+" picked",.035f*h,Ivory);
                Rect play=Area(side,.055f,.803f,.89f,.157f);
                if(selectedStage<=finishedStages)
                    Button(play,5,GardenComplete?"free_garden":"play_stage",GardenComplete?"GARDEN":"PLAY",MapAction,true,Glyph.Play);
                else DrawText(play,"stage_locked","Plant first",.044f*h,Sand);
                Rect route=Area(r,0,.853f,1,.147f);
                Plate(route,Panel,Edge,.026f*h);
                for(int i=0;i<10;i++)
                {
                    int index=i;
                    Vector2 point=Area(route,.1f*i,0,.1f,1).center;
                    float size=Mathf.Min(.101f*h,r.width*.082f);
                    Rect pin=Around(point,size);
                    bool current=selectedStage==i;
                    Fill(pin,current?Sand:i<finishedStages?Mint:Ink,size/2);
                    DrawText(pin,null,Numbers[i],.061f*h,current||i<finishedStages?Ink:Ivory,true);
                    if(i>finishedStages || i>=2)
                    {
                        Rect lockPin=Around(point+new Vector2(.36f,.28f)*size,size*.42f);
                        Fill(lockPin,Ink,size*.23f);
                        Icon(Inset(lockPin,size*.042f),Glyph.Lock,Sand);
                    }
                    Hit(Around(point,size*1.18f),30+i,()=>{selectedStage=index;if(index>=2) ToggleDistrict();});
                }
            }
            else
            {
                for(int i=0;i<4;i++)
                {
                    int index=i;
                    string name=i==3?"Tap   /   "+water+" of 3":Numbers[i]+"   "+SoilState[beds[i]];
                    Button(Area(side,.055f,.19f+i*.2f,.89f,.151f),50+i,
                        i==3?"tap":SoilKeys[beds[i]],name,()=>Locate(index),chosen==i);
                }
            }

            for(int i=0;i<4;i++)
            {
                int index=i;
                Vector2 point=ProjectMap(Site(i)+Vector3.up*(i==3?1.55f:.72f));
                float size=Mathf.Min(.091f*h,r.width*.059f);
                Rect spot=Around(point,size);
                bool hot=inGame?chosen==i:(selectedStage==1)==(i==3);
                Plate(spot,hot?Sand:Panel,Ivory,size*.48f);
                if(i==3) DrawTool(Inset(spot,size*.078f),Tool.Can);
                else if(inGame) DrawText(spot,null,Numbers[i],.052f*h,hot?Ink:Ivory,true);
                else DrawTool(Inset(spot,size*.103f),beds[i]>=3?Tool.Hand:Tool.Seed);
                Hit(Around(point,size*1.16f),70+i,()=>{
                    if(inGame) Locate(index);
                    else selectedStage=index==3 || beds[index]>=3?1:0;
                });
            }
            var me=ProjectMap(hero.position+Vector3.up*1.58f);
            if(inGame && Area(r,.035f,.1f,.62f,.81f).Contains(me))
            {
                Fill(Around(me,h*.04f),Ink,h*.02f);
                Fill(Around(me,h*.027f),Mint,h*.014f);
            }
            else if(inGame)
            {
                Rect home=Area(r,.14f,.015f,.40f,.087f);
                Plate(home,Panel,Edge,h*.03f);
                DrawText(home,null,"Outside the beds  /  Pick a destination",.032f*h,Ivory);
            }
        }
    }
}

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
                if(selectedStage>=3) selectedStage=CurrentStage;
                PositionOverview();
            }
        }

        void LeaveOverview()
        {
            if(!overhead) return;
            overhead=false;
            if(first) hand.gameObject.SetActive(true);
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
                if(first) hand.gameObject.SetActive(false);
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
            // Include the whole route through the arch and down to the market.
            float span=inGame?17.6f:17.95f;
            float radius=Mathf.Max(span,24.8f*safe.height/safe.width)*Screen.height/safe.height;
            view.orthographicSize=radius;
            Quaternion q=Quaternion.Euler(inGame?74:67,0,0);
            Vector3 focus=new Vector3(-4.95f,0,inGame?-3.16f:-3.8f);
            float dx=(.5f-center.x/Screen.width)*2*radius*view.aspect;
            float dy=(center.y/Screen.height-.5f)*2*radius;
            view.transform.SetPositionAndRotation(focus+q*new Vector3(dx,dy,-28),q);
        }

        Vector2 ProjectMap(Vector3 world)
        {
            Vector3 p=view.WorldToScreenPoint(world);
            return new Vector2(p.x,Screen.height-p.y);
        }

        // Match the selected stop on the illustration to its live 3D counterpart.
        // Crop a neighbourhood detail without stretching it on narrower phones.
        void NeighbourhoodDetail(Rect panel)
        {
            if(!mapArt) return;
            float width=.575f;
            float height=width*mapArt.width*panel.height/(mapArt.height*panel.width);
            float top=Mathf.Clamp(.77f-height*.55f,0,1-height);
            GUI.DrawTextureWithTexCoords(panel,mapArt,new Rect(0,1-top-height,width,height));
            float d=Mathf.Min(.141f*panel.width,.385f*panel.height);
            Vector2 previous=Vector2.zero;
            for(int i=0;i<3;i++)
            {
                int stop=i;
                var pos=panel.position+Vector2.Scale(panel.size,new Vector2(Sites[i].x/width,(Sites[i].y-top)/height));
                if(i>0)
                {
                    float step=d*.28f/Vector2.Distance(previous,pos);
                    for(float u=step*2;u<1-step*2;u+=step)
                        Fill(Around(Vector2.Lerp(previous,pos,u),d*.116f),Ivory,d*.06f);
                }
                previous=pos;
                Rect pin=Around(pos,d);
                bool active=selectedStage==i;
                Plate(pin,active?Sand:i<StreetProgress?Mint:Ink,Ivory,d*.5f);
                DrawText(pin,null,Numbers[i],d*.62f,active || i<StreetProgress?Ink:Ivory,true);
                Hit(Around(pos,d*1.12f),80+i,()=>selectedStage=stop);
            }
        }

        void DrawOverview(Rect r,bool inGame)
        {
            float h=r.height;
            Rect side=Area(r,.688f,0,.312f,inGame?1:.835f);
            Plate(side,Panel,Edge,.035f*h);
            var title=Area(side,.05f,.035f,.90f,.107f);
            if(inGame) DrawText(title,null,"GARDEN MAP",.062f*h,Ivory,true);
            float d=h*.118f;
            RoundButton(new Rect(r.x,r.y,d,d),1,Glyph.Back,inGame?Resume:Home);
            if(!inGame)
            {
                Button(Area(r,.105f,.006f,.215f,.107f),2,"level_map","All 10 stops",ToggleDistrict,false,Glyph.Map);
                var detail=Area(side,.035f,.025f,.93f,.285f);
                NeighbourhoodDetail(detail);
                var marker=Area(r,.362f,.009f,.28f,.092f);
                Plate(marker,Panel,Edge,.031f*h);
                DrawText(marker,null,"MAADI    /    "+StreetProgress+" of 10",.04f*h,Ivory,true);
                for(int i=0;i<3;i++)
                {
                    int index=i;
                    Rect card=Area(side,.04f,.333f+.149f*i,.92f,.138f);
                    bool active=selectedStage==i;
                    Plate(card,active?Sand:Ink,active?Ivory:Edge,h*.021f);
                    DrawText(Area(card,.055f,.08f,.12f,.84f),null,Numbers[i],.077f*h,active?Ink:Sand,true);
                    DrawText(Area(card,.20f,.08f,.62f,.84f),StageKeys[i],LevelNames[i],h*.038f,active?Ink:Ivory);
                    Icon(Area(card,.84f,.24f,.13f,.52f),StreetProgress>i?Glyph.Check:StreetProgress<i?Glyph.Lock:Glyph.Leaf,active?Ink:Mint);
                    Hit(card,12+i,()=>selectedStage=index);
                }

                Rect play=Area(side,.055f,.803f,.89f,.157f);
                if(selectedStage<=StreetProgress)
                    Button(play,5,"play_stage",selectedStage==2?"TO MARKET":"PLAY",MapAction,true,Glyph.Play);
                else if(selectedStage==2) MarketText(play,21,"Harvest first",.043f*h,Sand);
                else DrawText(play,"story","Complete both missions",.044f*h,Sand);
                Rect route=Area(r,0,.853f,1,.147f);
                Plate(route,Panel,Edge,.026f*h);
                for(int i=0;i<10;i++)
                {
                    int index=i;
                    Vector2 point=Area(route,.1f*i,0,.1f,1).center;
                    float size=Mathf.Min(.101f*h,r.width*.082f);
                    Rect pin=Around(point,size);
                    bool current=selectedStage==i;
                    Fill(pin,current?Sand:i<StreetProgress?Mint:Ink,size/2);
                    DrawText(pin,null,Numbers[i],.061f*h,current||i<StreetProgress?Ink:Ivory,true);
                    if(i>StreetProgress || i>=3)
                    {
                        Rect lockPin=Around(point+new Vector2(.36f,.28f)*size,size*.42f);
                        Fill(lockPin,Ink,size*.23f);
                        Icon(Inset(lockPin,size*.042f),Glyph.Lock,Sand);
                    }
                    Hit(Around(point,size*1.18f),30+i,()=>{selectedStage=index;if(index>=3) ToggleDistrict();});
                }
            }
            else
            {
                for(int i=0;i<4;i++)
                {
                    int index=i;
                    string name=i==3?"Tap   /   "+water+" of 3":Numbers[i]+"   "+SoilState[beds[i]];
                    Button(Area(side,.055f,.163f+i*.164f,.89f,.143f),50+i,
                        i==3?"tap":SoilKeys[beds[i]],name,()=>Locate(index),!marketTrip && GardenTarget==i);
                }
                var trip=Area(side,.055f,.824f,.89f,.142f);
                if(MarketReady) MarketButton(trip,54,3,"03  /  Fruit market",GuideMarket,marketTrip);
                else if(!duel) MarketText(trip,carrying?28:21,carrying?"Put down the basket":"Harvest first",.037f*h,Mint);
            }

            var stand=ProjectMap(StreetDetails.Stand+Vector3.up*2.44f);
            bool toMarket=inGame?marketTrip:selectedStage==2;
            if(toMarket)
            {
                Vector2 a=ProjectMap(new Vector3(0,.30f,-1.78f));
                for(int n=1;n<=2;n++)
                {
                    Vector2 b=n==1?ProjectMap(new Vector3(0,.3f,-StreetDetails.EdgeZ)):stand;
                    int steps=Mathf.CeilToInt(Vector2.Distance(a,b)/(.029f*h));
                    for(int j=0;j<steps;j++)
                    {
                        Vector2 pt=Vector2.Lerp(a,b,j/(float)steps);
                        Fill(Around(pt,.019f*h),Ink,.010f*h);
                        Fill(Around(pt,.013f*h),Sand,.007f*h);
                    }
                    a=b;
                }
            }
            Rect stall=Around(stand,.095f*h);
            Plate(stall,toMarket?Sand:Panel,Ivory,.048f*h);
            DrawText(stall,null,"3",.061f*h,toMarket?Ink:Ivory,true);
            if(!inGame || MarketReady) Hit(stall,74,()=>{ if(inGame) GuideMarket(); else selectedStage=2; });

            for(int i=0;i<4;i++)
            {
                int index=i;
                Vector2 point=ProjectMap(Site(i)+Vector3.up*(i==3?1.55f:.72f));
                float size=Mathf.Min(.070f*h,r.width*.053f);
                Rect spot=Around(point,size);
                bool hot=!toMarket && (inGame?GardenTarget==i:(selectedStage==1)==(i==3));
                Plate(spot,hot?Sand:Panel,Ivory,size*.48f);
                if(i==3) DrawTool(Inset(spot,size*.078f),Tool.Can);
                else if(inGame) DrawText(spot,null,Numbers[i],.052f*h,hot?Ink:Ivory,true);
                else DrawTool(Inset(spot,size*.103f),beds[i]>=3?Tool.Hand:Tool.Seed);
                Hit(Around(point,size*1.16f),70+i,()=>{
                    if(inGame) Locate(index);
                    else selectedStage=(index==3 || beds[index]>=3)?1:0;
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

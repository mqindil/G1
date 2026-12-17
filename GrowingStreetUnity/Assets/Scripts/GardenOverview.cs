using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        bool district, stationDetail;
        bool MapPreview=>inLobby && mode==ScreenMode.Home && page==LobbyPage.Map;
        bool LiveMap=>MapPreview || mode==ScreenMode.GardenMap || (mode==ScreenMode.Map && !district && !stationDetail);
        const float VillageX=-6, VillageZ=-3;
        float MapRadius=>Mathf.Max(19.8f,24f/view.aspect)/mapZoom;
        Vector2 WorldPan(Vector3 at)=>new Vector2(VillageX-at.x,(at.z-VillageZ)*Mathf.Sin(72*Mathf.Deg2Rad)+at.y*Mathf.Cos(72*Mathf.Deg2Rad))
            *(Screen.height/(2*MapRadius));
        void Recenter()
        {
            mapFinger=-1;
            pan=WorldPan(hero.position);
        }
        Vector2 MapCentre=>MapPreview?Area(Layout,0,0,1,.83f).center:Layout.center;
        void AimVillage()
        {
            // GUI pan is in actual pixels. Keep north up and use the same
            // orthographic matrices to project the live actors and route.
            float radius=MapRadius, units=2*radius/Screen.height;
            view.orthographicSize=radius;
            pan.x=Mathf.Clamp(pan.x,-24/units,24/units);
            pan.y=Mathf.Clamp(pan.y,-23/units,23/units);
            Vector2 centre=MapCentre;
            var q=Quaternion.Euler(72,0,0);
            var shift=new Vector3(Screen.width*.5f-centre.x-pan.x,centre.y-Screen.height*.5f+pan.y,0)*units;
            view.transform.SetPositionAndRotation(new Vector3(VillageX,0,VillageZ)+q*(shift+Vector3.back*34),q);
        }
        void DrawHeading(Vector2 at,float radius)
        {
            var forward=new Vector2(hero.forward.x,-hero.forward.z).normalized;
            var right=new Vector2(-forward.y,forward.x);
            var tip=at+forward*radius*.76f;
            var basePoint=at-forward*radius*.48f;
            for(int layer=0;layer<3;layer++)
            {
                float w=radius*(layer==0?.62f:layer==1?.43f:.26f);
                Color ink=layer==0?Ink:layer==1?Ivory:Sand;
                for(int side=-1;side<=1;side+=2)
                {
                    var tail=basePoint+right*(side*radius*.64f);
                    Stroke(tail,tip,w,ink);
                    Stroke(tail,at-forward*radius*.21f,w,ink);
                }
                Stroke(at-forward*radius*.17f,tip,w,ink);
            }
        }

        void DrawVillage(Rect r)
        {
            bool game=mode==ScreenMode.GardenMap;
            float h=r.height,d=h*.109f;
            Rect field=Inset(MapPreview?Area(r,0,.12f,1,.69f):r,h*.045f);
            Vector2 EdgePin(Vector3 world)
            {
                var a=ProjectMap(world);
                var delta=a-field.center;
                return field.center+delta*StreetNavigation.EdgeFraction(0,0,delta.x,delta.y,
                    field.width*.5f,field.height*.5f);
            }
            Vector2 playerAt=EdgePin(hero.position);
            Vector3 target=game?(marketTrip?StreetDetails.Stand:GardenPin):Plot;
            bool mission=onMission || (inLobby && !story.Complete && story.pendingReview==0);
            if(mission) target=Step==TaskId.Pickup && piece<0?Plot:MarkerAnchor;
            if((mission || (game && GardenRouting)) && routeVisible)
            {
                var from=ProjectMap(hero.position);
                for(int i=0;i<course.Count;i++)
                {
                    var to=ProjectMap(course[i]);
                    if((to-from).sqrMagnitude>1)
                    {
                        Stroke(from,to,.010f*h,Ink);
                        Stroke(from,to,.0058f*h,Sand);
                    }
                    from=to;
                }
            }
            if(!game)
            {
                // Each selectable pin is an existing station. The rest stay
                // in the progression directory until their locations exist.
                for(int i=0;i<3;i++)
                {
                    int index=i;
                    Vector3 site=i==0?Bedroom.Door:i==1?Plot:StreetDetails.Stand;
                    var point=ProjectMap(site);
                    if(!field.Contains(point) || (point-playerAt).sqrMagnitude<d*d*.49f ||
                        (mission && (point-EdgePin(target)).sqrMagnitude<d*d*.49f)) continue;
                    bool unlocked=i<=StreetProgress;
                    var pin=Around(point,d*.67f);
                    Plate(pin,!MapPreview && selectedStage==i?ColorOf("197554"):Panel,Ivory,d*.34f);
                    if(unlocked) DrawText(pin,null,(i+1).ToString(),d*.43f,Ivory,true);
                    else Icon(Inset(pin,d*.12f),Glyph.Lock,Ivory);
                    if(!MapPreview) Hit(Around(point,d),110+i,()=>selectedStage=index);
                }
            }
            if(mission || game)
            {
                Rect mark=Around(EdgePin(target),h*.067f);
                Plate(mark,Sand,Ink,mark.width*.5f);
                DrawText(mark,null,"X",h*.053f,Ink,true);
            }
            DrawHeading(playerAt,d*.31f);
            if(MapPreview) return;
            RoundButton(new Rect(r.x,r.y,d,d),1,Glyph.Back,game?Resume:Home);
            RoundButton(new Rect(r.xMax-d,r.y,d,d),2,Glyph.Plus,ZoomIn);
            RoundButton(new Rect(r.xMax-d,r.y+d*1.12f,d,d),3,Glyph.Minus,ZoomOut);
            RoundButton(new Rect(r.xMax-d,r.yMax-d,d,d),4,Glyph.Center,Recenter);
            if(game) GuidanceSwitch(new Rect(r.x,r.y+d*1.12f,d,d));
            if(!game)
            {
                Button(Area(r,.01f,.866f,.234f,.122f),8,"level_map","All 10 stops",ToggleDistrict,false,Glyph.Map);
                var play=Area(r,.31f,.866f,.38f,.122f);
                if(story.pendingReview!=0 && selectedStage==0)
                    Button(play,5,null,"What if?",MapAction,true,Glyph.Play);
                else if(selectedStage<=StreetProgress && selectedStage<3)
                    Button(play,5,StageKeys[selectedStage],LevelNames[selectedStage],MapAction,true,Glyph.Play);
                else Button(play,5,StageKeys[selectedStage],LevelNames[selectedStage],ToggleDistrict,false,Glyph.Lock);
            }
            else if(!onMission)
            {
                for(int i=0;i<4;i++)
                {
                    int index=i;
                    var point=ProjectMap(Site(i));
                    if(!field.Contains(point)) continue;
                    var pin=Around(point,d*.71f);
                    Plate(pin,i==GardenTarget?Sand:Panel,Ivory,d*.36f);
                    DrawText(pin,null,i==3?"Tap":Numbers[i],d*.35f,i==GardenTarget?Ink:Ivory,true);
                    Hit(pin,50+i,()=>Locate(index));
                }
                if(MarketReady) MarketButton(Area(r,.01f,.856f,.27f,.12f),54,3,"03  /  Fruit market",GuideMarket,marketTrip);
            }
        }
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

        // The lobby avatar is posed for the carousel. The map instead shows
        // the same checkpoint used on Play, without entering the mission.
        int previewStage=-1;
        void PreviewCheckpoint()
        {
            int stage=story.ReadyForNextLevel && selectedStage==2 && StreetProgress>=2?2:0;
            if(previewStage==stage) return;
            previewStage=stage;
            hero.position=story.ReadyForNextLevel?(stage==2?MarketSpawn:GardenSpawn):StorySpawn;
            hero.rotation=Quaternion.Euler(0,story.ReadyForNextLevel?180:StoryYaw,0);
            course.Clear();
            if(story.ReadyForNextLevel || story.pendingReview!=0) return;
            tank.gameObject.SetActive(true);
            pipe.gameObject.SetActive(true);
            RouteToGoal(false);
            TraceCourse(true);
        }

        void LeaveOverview()
        {
            if(!overhead) return;
            overhead=false;
            if(previewStage>=0)
            {
                previewStage=-1;
                hero.position=LobbyStand;
                hero.rotation=Quaternion.Euler(0,stageAngle,0);
                tank.gameObject.SetActive(false);
                pipe.gameObject.SetActive(false);
                course.Clear();
                courseDirty=true;
            }
            if(first) hand.gameObject.SetActive(true);
            if(first && carrying) basket.gameObject.SetActive(true);
            view.orthographic=false;
            mapFinger=-1;
            pinchDistance=0;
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
            if(LiveMap)
            {
                if(inLobby) PreviewCheckpoint();
                AimVillage();
                return;
            }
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
                DrawText(marker,null,arabic?"@MAADI="+StreetProgress+"/10":"MAADI    /    "+StreetProgress+" of 10",.04f*h,Ivory,true);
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

            if(!inGame && !cropGarden.gameObject.activeSelf) return;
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

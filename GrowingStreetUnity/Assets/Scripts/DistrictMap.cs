using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // Callouts use screen-height units. Leaders terminate at the actual
        // entrances even where C01 and C06 share a doorway.
        static readonly Vector2[] Callouts={
            new(.22f,.05f),new(.34f,-.25f),new(.06f,.24f),new(.36f,.23f),
            new(-.09f,.14f),new(.07f,-.08f),new(-.10f,-.01f),new(-.09f,-.31f),
            new(-.46f,-.22f),new(-.31f,-.35f),new(-.33f,-.045f),new(.105f,-.32f)
        };
        static readonly int[] Approaches={-1,-1,0,1,2,4,5,6,8,9,10,12};
        Vector3 StationSite(int i)
        {
            if(i==0) return Bedroom.Door;
            if(i==1) return Beds[1]+Vector3.forward*1.15f;
            // C03 starts at the fruit stand. Once lunch is packed, continue
            // at the table. Multi-stop activities follow their current GPS.
            if(i==2 && StreetProgress<3) return StreetDetails.Stand+Vector3.forward*1.25f;
            int stop=i+1==project.Number && project.Stop>=0?project.Stop:Approaches[i];
            var site=CornerProject.Stops[stop];
            return new Vector3(site.x,0,site.z);
        }
        bool CanEnterStation=>selectedStage<3?selectedStage<=StreetProgress:
            selectedStage==CurrentStation && StreetProgress>=3 && !project.Finished;
        readonly System.Collections.Generic.List<(Vector3 a,Vector3 b,int stop)> legs=new();
        void CacheDistrict()
        {
            legs.Clear();
            var grid=new PatioRoute();
            Survey(grid,null);
            for(int i=1;i<LevelNames.Length;i++)
            {
                Vector3 from=StationSite(i-1),to=StationSite(i);
                grid.Plan(to.x,to.z);
                int cell=grid.Start(from.x,from.z);
                while(cell>=0 && grid.Next(cell)>=0 && grid.Next(cell)!=cell)
                {
                    int next=grid.Straight(cell);
                    legs.Add((RoutePoint(cell),RoutePoint(next),i));
                    cell=next;
                }
            }
        }
        float mapZoom=1;
        Vector2 pan, mapDown, panStart;
        int mapFinger=-1;
        bool dragging;
        float pinchDistance;
        Rect Board
        {
            get
            {
                // Normalized sites and artwork use one full-bleed transform.
                // Safe-area padding belongs only to the controls.
                float w=Screen.width*mapZoom, h=Screen.height*mapZoom;
                float dx=(w-Screen.width)*.5f, dy=(h-Screen.height)*.5f;
                pan.x=Mathf.Clamp(pan.x,-dx,dx);
                pan.y=Mathf.Clamp(pan.y,-dy,dy);
                return new Rect(pan.x-dx,pan.y-dy,w,h);
            }
        }
        void ResetMap() { pinchDistance=0; mapZoom=1; pan=Vector2.zero; mapFinger=-1; dragging=false; }
        void ZoomIn() => Zoom(1.44f);
        void ZoomOut() => Zoom(1/1.44f);
        void Zoom(float amount)
        {
            if(LiveMap)
            {
                float oldZoom=mapZoom;
                mapZoom=Mathf.Clamp(mapZoom*amount,.82f,4.2f);
                pan*=mapZoom/oldZoom;
                return;
            }
            Rect old=Board;
            Vector2 focus=Callouts[selectedStage]*old.height;
            float prev=mapZoom;
            mapZoom=Mathf.Clamp(mapZoom*amount,1,2.9f);
            pan=mapZoom==1?Vector2.zero: -focus*(mapZoom/prev);
        }

        Vector2 pinchCentre;
        void ZoomAt(float amount,Vector2 from,Vector2 to)
        {
            float previous=mapZoom;
            Zoom(amount);
            if(!LiveMap) return;
            // Keep the same world point under the moving pair, including at zoom limits.
            var centre=MapCentre;
            pan+=to-centre-(from-centre)*(mapZoom/previous);
        }

        void ReadMapGesture()
        {
            if(Input.touchCount>=2)
            {
                var a=Input.GetTouch(0);
                var b=Input.GetTouch(1);
                if(MapPreview && (a.fingerId==cardFinger || b.fingerId==cardFinger)) return;
                touchButtons.Clear();
                mapFinger=-1;
                if(a.phase is TouchPhase.Ended or TouchPhase.Canceled ||
                    b.phase is TouchPhase.Ended or TouchPhase.Canceled)
                {
                    pinchDistance=0;
                    return;
                }
                float distance=Vector2.Distance(a.position,b.position);
                var middle=(a.position+b.position)*.5f;
                middle.y=Screen.height-middle.y;
                if(pinchDistance>8 && distance>8 && a.phase!=TouchPhase.Began && b.phase!=TouchPhase.Began)
                    ZoomAt(distance/pinchDistance,pinchCentre,middle);
                pinchCentre=middle;
                pinchDistance=distance;
                return;
            }
            pinchDistance=0;
            if (Input.touchCount==0)
            {
                Vector2 p=new(Input.mousePosition.x,Screen.height-Input.mousePosition.y);
                if (Input.GetMouseButtonDown(0)) StartPan(MousePointer,p);
                if (Input.GetMouseButton(0)) DragMap(MousePointer,p);
                if (Input.GetMouseButtonUp(0)) mapFinger=-1;
                if(Mathf.Abs(Input.mouseScrollDelta.y)>.05f) ZoomAt(Input.mouseScrollDelta.y>0?1.2f:1/1.2f,p,p);
                return;
            }
            for(int i=0;i<Input.touchCount;i++)
            {
                Touch t=Input.GetTouch(i);
                Vector2 p=new(t.position.x,Screen.height-t.position.y);
                if(t.phase==TouchPhase.Began) StartPan(t.fingerId,p);
                if(t.phase==TouchPhase.Moved) DragMap(t.fingerId,p);
                if(t.fingerId==mapFinger && (t.phase==TouchPhase.Canceled || t.phase==TouchPhase.Ended)) mapFinger=-1;
            }
        }
        void StartPan(int id,Vector2 p)
        {
            if(mapFinger!=-1 || (MapPreview && p.y>=CardStrip(Layout).y) ||
                (!LiveMap && (!Board.Contains(p) || p.y>Layout.y+.845f*Layout.height))) return;
            if(touchButtons.TryGetValue(id,out var hit) && hit.Target<100 &&
                !(mode==ScreenMode.GardenMap && hit.Target is >=50 and <=53)) return;
            mapFinger=id; mapDown=p; panStart=pan; dragging=false;
        }
        void DragMap(int id,Vector2 p)
        {
            if(mapFinger!=id || (!LiveMap && mapZoom<=1)) return;
            if(!dragging && Vector2.Distance(p,mapDown)<Screen.height*.022f) return;
            dragging=true;
            touchButtons.Remove(id);
            pan=panStart+p-mapDown;
        }

        void MapAction()
        {
            if(!CanEnterStation) return;
            if(StreetProgress>=3 && selectedStage==CurrentStation)
            {
                ContinueProject();
                return;
            }
            if(district) { district=false; stationDetail=true; PositionOverview(); return; }
            if(!story.ReadyForNextLevel) { StartStory(); return; }
            if(selectedStage==2) { StartMarket(); return; }
            bool hasKit=lobbyChoice.HasValue;
            StartGarden();
            // Focus the selected task without clearing an already planted bed.
            for(int i=0;i<beds.Length;i++)
                if(selectedStage==0?beds[i]<3:beds[i]>=3)
                {
                    if(!hasKit) Equip(beds[i] switch
                    {
                        1=>Tool.Seed,3=>Tool.Can,6=>Tool.Hand,4 or 5=>Tool.Hand,_=>Tool.Trowel
                    });
                    FocusSite(beds[i]==3 && water==0?3:i);
                    break;
                }
        }

        readonly RectTransform[] stationLabels=new RectTransform[12];
        readonly Vector2[] stationCenters=new Vector2[12];
        StreetRadar stationLinks;
        float stationUnit;
        bool CanvasPins=>MapControls && OverlayVisible && stationLinks;

        // Align after the camera has applied the current pan and zoom. Both the
        // label and its touch region use this same pixel position.
        void AlignStationPins()
        {
            if(!CanvasPins) return;
            var r=profileBounds;
            float h=r.height,size=h*.099f;
            var centre=district?Board.center:ProjectMap(new Vector3(-9,0,-4.25f));
            float spacing=district?Board.height:h*Mathf.Max(1,mapZoom);
            for(int i=0;i<stationLabels.Length;i++)
            {
                var point=centre+Callouts[i]*spacing;
                stationCenters[i]=point;
                var hit=Around(point,size*1.20f);
                bool visible=hit.xMin>=r.x && hit.xMax<=r.xMax && hit.yMin>=r.y && point.y<=r.y+h*.785f;
                for(int j=0;visible && j<overlayTargets.Count;j++)
                    if(hit.Overlaps(overlayTargets[j].Rect)) visible=false;
                var label=stationLabels[i];
                if(label.gameObject.activeSelf!=visible) label.gameObject.SetActive(visible);
                if(visible) label.anchoredPosition=new Vector2(point.x,-point.y)/stationUnit;
            }
            stationLinks.SetVerticesDirty();
        }

        internal void PaintStationLinks(StreetRadar surface)
        {
            float h=surface.chart.height;
            if(district)
            {
                foreach(var leg in legs)
                {
                    var a=ProjectMap(leg.a);
                    var b=ProjectMap(leg.b);
                    surface.Line(a,b,h*.015f,Ink);
                    surface.Line(a,b,h*.008f,leg.stop<=StationProgress?Sand:Ivory);
                }
            }
            else if(routeVisible && (onMission || (inLobby && !story.Complete && story.pendingReview==0)))
            {
                var a=ProjectMap(hero.position);
                foreach(var waypoint in course)
                {
                    var b=ProjectMap(waypoint);
                    if((b-a).sqrMagnitude>1)
                    {
                        surface.Line(a,b,.010f*h,Ink);
                        surface.Line(a,b,.0058f*h,Sand);
                    }
                    a=b;
                }
            }
            for(int i=0;i<stationLabels.Length;i++)
            {
                if(!stationLabels[i].gameObject.activeSelf) continue;
                var at=ProjectMap(StationSite(i));
                surface.Line(at,stationCenters[i],h*.004f,Ink);
                surface.Disk(at,h*.012f,Ink);
                surface.Disk(at,h*.008f,Sand);
            }
            float size=.099f*h;
            for(int i=0;i<stationLabels.Length;i++)
            {
                if(!stationLabels[i].gameObject.activeSelf) continue;
                bool selected=i==selectedStage,done=i<StationProgress,available=i<=StationProgress;
                var point=stationCenters[i];
                if(selected) surface.Disk(point,size*(.648f+.032f*Mathf.Sin(Time.unscaledTime*4)),new Color(1,.78f,.38f,.58f));
                surface.Disk(point,size*.51f,selected?Ivory:Ink);
                surface.Disk(point,size*.472f,selected?Sand:done?Mint:available?Ivory:Panel);
                if(!available || done) surface.Disk(point+Vector2.one*(.34f*size),size*.21f,Ink);
            }
        }

        void DrawDistrict(Rect board,Rect r)
        {
            float h=r.height;
            if(CanvasPins) { DrawStationPins(r,board.center,board.height); return; }
            if(!OverlayVisible) Fill(Full,new Color(.97f,.89f,.72f,.37f));
            foreach(var leg in legs)
            {
                var a=ProjectMap(leg.a);
                var b=ProjectMap(leg.b);
                Stroke(a,b,h*.015f,Ink);
                Stroke(a,b,h*.008f,leg.stop<=StationProgress?Sand:Ivory);
            }
            DrawStationPins(r,board.center,board.height);
        }

        // Share one set of numbered controls between the angled view and
        // the district. A separate leader locates each actual stop, including
        // neighbouring doors which would otherwise share a touch target.
        void DrawStationPins(Rect r,Vector2 centre,float spacing)
        {
            float h=r.height,size=.099f*h;
            if(CanvasPins)
            {
                for(int i=0;i<stationLabels.Length;i++)
                {
                    if(!stationLabels[i].gameObject.activeSelf) continue;
                    int stop=i;
                    Hit(Around(stationCenters[i],size*1.20f),100+i,()=>selectedStage=stop);
                }
                return;
            }
            Vector2 Point(int i)=>centre+Callouts[i]*spacing;
            bool Visible(Vector2 p)=>p.x>=r.x+size*.60f && p.x<=r.xMax-size*.60f &&
                p.y>=r.y+size*.60f && p.y<=r.y+h*.785f;
            for(int i=0;i<LevelNames.Length;i++)
            {
                if(!Visible(Point(i))) continue;
                var at=ProjectMap(StationSite(i));
                Stroke(at,Point(i),h*.004f,Ink);
                Plate(Around(at,h*.023f),Sand,Ink,h*.012f);
            }
            for(int i=0;i<LevelNames.Length;i++)
            {
                int index=i;
                Vector2 point=Point(i);
                if(!Visible(point)) continue;
                bool selected=i==selectedStage,done=i<StationProgress,available=i<=StationProgress;
                Rect pin=Around(point,size);
                if(selected)
                {
                    float halo=size*(1.30f+.07f*Mathf.Sin(Time.unscaledTime*4));
                    Fill(Around(point,halo),new Color(1,.78f,.38f,.55f),halo*.5f);
                }
                Plate(pin,selected?Sand:done?Mint:available?Ivory:Panel,available||selected?Ivory:Edge,size*.5f);
                DrawText(pin,null,Numbers[i],size*.58f,available||selected?Ink:Ivory,true);
                if(!available || done)
                {
                    Rect badge=Around(point+new Vector2(.34f,.34f)*size,size*.405f);
                    Fill(badge,Ink,size*.23f);
                    Icon(Inset(badge,size*.049f),done?Glyph.Check:Glyph.Lock,done?Mint:Ivory);
                }
                Hit(Around(point,size*1.20f),100+i,()=>selectedStage=index);
            }
        }

        void DrawLevelMap(Rect r)
        {
            if(LiveMap) { DrawVillage(r); return; }
            if(!district) { DrawOverview(r,false); return; }
            float h=r.height;
            Rect board=Board;
            DrawDistrict(board,r);
            if(OverlayVisible) return;
            float d=h*.122f;
            RoundButton(new Rect(r.x,r.y,d,d),1,Glyph.Back,Home);
            RoundButton(new Rect(r.xMax-d,r.y,d,d),2,Glyph.Plus,ZoomIn);
            RoundButton(new Rect(r.xMax-d,r.y+d*1.11f,d,d),3,Glyph.Minus,ZoomOut);
            if(mapZoom>1) RoundButton(new Rect(r.xMax-d,r.y+d*2.22f,d,d),4,Glyph.Map,ResetMap);

            Rect bar=new(r.x,r.yMax-h*.151f,r.width,h*.151f);
            Plate(bar,Panel,Edge,.024f*h);
            DrawText(Area(bar,.018f,.02f,.208f,.5f),"level_map","MAADI",h*.059f,Ivory,true);
            DrawText(Area(bar,.018f,.50f,.208f,.397f),null,StationProgress+" / "+LevelNames.Length,h*.044f,Mint);
            Fill(Area(bar,.239f,.2f,.0015f,.6f),Edge);
            DrawText(Area(bar,.26f,.045f,.45f,.91f),null,LevelNames[selectedStage],h*.05f,Ivory,true);
            Rect enter=Area(bar,.735f,.095f,.25f,.81f);
            if(CanEnterStation)
                Button(enter,5,null,selectedStage>=3 || selectedStage==2 && StreetProgress>=3?"Continue":"View",MapAction,true,Glyph.Map);
            else
            {
                bool done=selectedStage<StationProgress;
                Icon(Area(enter,.04f,.21f,.24f,.58f),done?Glyph.Check:Glyph.Lock,Sand);
                DrawText(Area(enter,.26f,0,.74f,1),null,done?"Complete":"Locked",h*.04f,Ivory);
            }
        }
    }
}

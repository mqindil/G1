using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // Normalized coordinates in the uncropped district illustration, from its top left.
        static readonly Vector2[] Sites =
        {
            new(.134f,.795f),new(.231f,.764f),new(.465f,.773f),new(.707f,.708f),new(.899f,.789f),
            new(.833f,.368f),new(.611f,.536f),new(.49f,.338f),new(.639f,.146f),new(.182f,.173f)
        };
        static readonly string[] Places = { "Family garden / beds","Family garden / blue tap","Fruit market","Pocket park",
            "Repair shop","School yard","Corner house","The villa","Greenhouse","Riverside square" };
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
            Vector2 focus=Vector2.Scale(Sites[selectedStage]-Vector2.one*.5f,old.size);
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
            if(selectedStage>=3 || selectedStage>StreetProgress) return;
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

        // Both views share the original illustration, route and lock state.
        void DrawDistrict(Rect board,Rect r,bool interactive)
        {
            float h=r.height;
            GUI.DrawTexture(board,mapArt,ScaleMode.StretchToFill,false);
            float size=Mathf.Min(h*.104f,board.width*.091f);
            Vector2 Point(int i) => board.position+Vector2.Scale(Sites[i],board.size);
            for(int i=1;i<Sites.Length;i++)
            {
                Vector2 a=Point(i-1), b=Point(i);
                int count=Mathf.CeilToInt((a-b).magnitude/(h*.033f));
                for(int j=1;j<count;j++)
                {
                    Vector2 p=Vector2.Lerp(a,b,j/(float)count);
                    if(!Full.Contains(p)) continue;
                    Fill(Around(p,h*.016f),Ink,h*.009f);
                    Fill(Around(p,h*.010f),i<=StreetProgress?Sand:Ivory,h*.006f);
                }
            }
            for(int i=0;i<Sites.Length;i++)
            {
                int index=i;
                Vector2 point=Point(i);
                if(!Full.Contains(point) || interactive && point.y>r.y+h*.848f) continue;
                bool selected=i==(interactive?selectedStage:CurrentStage),done=i<StreetProgress,available=i<3 && i<=StreetProgress;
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
                if(interactive) Hit(Around(point,size*1.20f),100+i,()=>selectedStage=index);
            }
        }

        void DrawLevelMap(Rect r)
        {
            if(LiveMap) { DrawVillage(r); return; }
            if(!district) { DrawOverview(r,false); return; }
            float h=r.height;
            Rect board=Board;
            DrawDistrict(board,r,true);
            float d=h*.122f;
            RoundButton(new Rect(r.x,r.y,d,d),1,Glyph.Back,Home);
            RoundButton(new Rect(r.xMax-d,r.y,d,d),2,Glyph.Plus,ZoomIn);
            RoundButton(new Rect(r.xMax-d,r.y+d*1.11f,d,d),3,Glyph.Minus,ZoomOut);
            if(mapZoom>1) RoundButton(new Rect(r.xMax-d,r.y+d*2.22f,d,d),4,Glyph.Map,ResetMap);

            Rect bar=new(r.x,r.yMax-h*.151f,r.width,h*.151f);
            Plate(bar,Panel,Edge,.024f*h);
            DrawText(Area(bar,.018f,.02f,.208f,.5f),"level_map","MAADI",h*.059f,Ivory,true);
            DrawText(Area(bar,.018f,.50f,.208f,.397f),null,StreetProgress+" / 10",h*.044f,Mint);
            Fill(Area(bar,.239f,.2f,.0015f,.6f),Edge);
            DrawText(Area(bar,.262f,.045f,.44f,.535f),StageKeys[selectedStage],Numbers[selectedStage]+"   "+LevelNames[selectedStage],h*.055f,Ivory);
            DrawText(Area(bar,.26f,.54f,.44f,.37f),null,Stories[selectedStage/2]+"   /   "+Places[selectedStage],h*.039f,Sand);
            Rect enter=Area(bar,.735f,.095f,.25f,.81f);
            if (selectedStage < 3 && selectedStage <= StreetProgress)
                Button(enter,5,null,selectedStage==2?"VIEW MARKET":"VIEW GARDEN",MapAction,true,Glyph.Map);
            else
            {
                Icon(Area(enter,.04f,.21f,.24f,.58f),Glyph.Lock,Sand);
                DrawText(Area(enter,.26f,0,.74f,1),selectedStage==1?"story":"stage_locked",selectedStage==1?"Complete both missions":selectedStage==2?"Harvest first":"Coming soon",h*.04f,Ivory);
            }
        }
    }
}

using UnityEngine;

namespace GrowingStreet
{
    // Runtime-only uGUI geometry. One mesh for the floor, route and moving
    // markers. Coordinates are the same top-left pixels as the touch handler.
    internal sealed class StreetRadar : UnityEngine.UI.Graphic
    {
        internal GardenGame owner;
        internal Rect chart;
        internal int floorIndex;
        internal int vertexCount;
        internal Vector2 player,goal;
        internal bool combined,stationMap;
        UnityEngine.UI.VertexHelper mesh;
        float factor;

        protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper vh)
        {
            vh.Clear();
            vertexCount=0;
            if(!owner || !canvas) return;
            factor=1f/canvas.scaleFactor;
            mesh=vh;
            if(stationMap) owner.PaintStationLinks(this);
            else owner.PaintMinimap(this);
            vertexCount=vh.currentVertCount;
            mesh=null;
        }

        void Vertex(Vector2 p,Color tint)
        {
            var q=(p-chart.position)*factor;
            mesh.AddVert(new Vector3(q.x,-q.y,0),tint,Vector2.zero);
        }
        void Quad(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color tint)
        {
            int n=mesh.currentVertCount;
            Vertex(a,tint); Vertex(b,tint); Vertex(c,tint); Vertex(d,tint);
            mesh.AddTriangle(n,n+1,n+2);
            mesh.AddTriangle(n,n+2,n+3);
        }
        internal void RectFill(Rect r,Color tint)
        {
            Quad(r.min,new Vector2(r.xMax,r.yMin),r.max,new Vector2(r.xMin,r.yMax),tint);
        }
        internal void Line(Vector2 a,Vector2 b,float width,Color tint)
        {
            var v=b-a;
            if(v.sqrMagnitude<.01f) return;
            v=v.normalized*(width*.5f);
            Vector2 side=new(-v.y,v.x);
            Quad(a-v-side,b+v-side,b+v+side,a-v+side,tint);
        }
        internal void Disk(Vector2 center,float radius,Color tint)
        {
            int first=mesh.currentVertCount;
            Vertex(center,tint);
            const int count=20;
            for(int i=0;i<count;i++)
            {
                float t=i*(Mathf.PI*2/count);
                Vertex(center+new Vector2(Mathf.Cos(t),Mathf.Sin(t))*radius,tint);
                if(i>0) mesh.AddTriangle(first,first+i,first+i+1);
            }
            mesh.AddTriangle(first,first+count,first+1);
        }
        internal void Arrow(Vector2 at,Vector3 facing,float size,Color tint)
        {
            Vector2 f=new Vector2(facing.x,-facing.z).normalized;
            Vector2 right=new(-f.y,f.x);
            var basePoint=at-f*(size*.71f);
            Quad(at+f*size,basePoint+right*(size*.72f),at-f*(size*.36f),
                basePoint-right*(size*.72f),tint);
        }
    }

    public sealed partial class GardenGame
    {
        readonly MissionLedger recap=new();
        bool completionOpen, followingStory;
        int listFinger=-1, topRow;
        float dragOrigin;
        Rect listArea;
        const int VisibleRows=4;
        int LastRow=>System.Math.Max(0,recap.Lines.Count-VisibleRows);

        bool ReadCompletion()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
            if(inspect!=Inspection.Off) return false;
#endif
            if(!completionOpen)
            {
                if(onMission || followingStory) recap.Observe(story);
                followingStory=onMission;
                if(recap.Showing==0 || busy || playback!=null ||
                   (mode!=ScreenMode.Play && mode!=ScreenMode.Home)) return false;
                completionOpen=true;
                buttons.Clear(); touchButtons.Clear();
                topRow=0;
                listFinger=-1;
            }
            if(Input.GetKeyDown(KeyCode.Escape)) CloseCompletion();
            else ReadButtons();
            return true;
        }

        void CloseCompletion()
        {
            if(!completionOpen) return;
            bool extension=recap.Showing>2;
            if(!recap.Close()) return;
            completionOpen=false;
            if(extension)
            {
                project.Advance();
                if(project.Visiting && AtProject) OpenProject();
            }
            buttons.Clear(); touchButtons.Clear();
            listFinger=-1;
        }

        bool ScrollCompletion(int id,Vector2 point,TouchPhase phase)
        {
            if(phase==TouchPhase.Began && listArea.Contains(point))
            {
                listFinger=id; dragOrigin=point.y;
                return true;
            }
            if(listFinger!=id) return false;
            float row=listArea.height/VisibleRows;
            if(row>0 && phase==TouchPhase.Moved)
            {
                int delta=(int)((dragOrigin-point.y)/row);
                topRow=Mathf.Clamp(topRow+delta,0,LastRow);
                dragOrigin-=delta*row;
            }
            if(phase is TouchPhase.Canceled or TouchPhase.Ended) listFinger=-1;
            return true;
        }

        static string CaptionFor(MissionLedger.Row line)=>line.Kind switch
        {
            MissionLedger.Source.Guide=>GuideNames[line.Id],
            MissionLedger.Source.Goal=>Goals[line.Id],
            MissionLedger.Source.Button=>Actions[line.Id],
            MissionLedger.Source.Water=>WaterGoals[line.Id],
            MissionLedger.Source.Destination=>Destinations[line.Id],
            _=>line.Caption
        };

        void Envelope(Rect r,bool marked)
        {
            Fill(r,Ivory,r.height*.09f);
            var fold=r.center+Vector2.up*r.height*.08f;
            Stroke(r.min,fold,r.height*.055f,Ink);
            Stroke(new Vector2(r.xMax,r.y),fold,r.height*.055f,Ink);
            if(marked) Icon(Around(fold,r.height*.67f),Glyph.Leaf,Pine);
        }

        void DrawCompletion(Rect r)
        {
            float h=r.height;
            Fill(Full,new Color(0,0,0,.55f));
            var panel=Area(r,.074f,.018f,.852f,.964f);
            Plate(panel,Panel,Edge,.04f*h);
            DrawText(Area(panel,.02f,.018f,.29f,.111f),null,"What you did",h*.046f,Mint,true);
            DrawText(Area(panel,.32f,.018f,.66f,.111f),null,LevelNames[Mathf.Max(0,recap.Showing-2)],h*.046f,Ivory,true);
            // The first two recaps are both part of C01.
            StopStrip(Area(panel,.036f,.123f,.928f,.017f),recap.Showing-1);
            listArea=Area(panel,arabic?.162f:.02f,.148f,.818f,.582f);
            for(int j=0;j<VisibleRows && j+topRow<recap.Lines.Count;j++)
            {
                var line=recap.Lines[j+topRow];
                var row=Area(listArea,0,(float)j/VisibleRows,1,.98f/VisibleRows);
                Rect Col(float x,float w)=>Area(row,arabic?1-x-w:x,0,w,1);
                Fill(row,j%2==0?Pine:Ink,h*.017f);
                DrawText(Col(.01f,.089f),null,line.Number,h*.045f,Sand,true);
                if(line.Piece>=0) ItemIcon(Col(.108f,.106f).center,line.Piece%3,h*.072f);
                else Icon(Around(Col(.108f,.106f).center,h*.075f),
                    line.Kind==MissionLedger.Source.Destination?Glyph.Map:Glyph.Leaf,Mint);
                DrawText(Col(.225f,line.Count==null?.659f:.54f),line.Key,CaptionFor(line),h*.049f,Ivory,true);
                if(line.Count!=null) DrawText(Col(.77f,.12f),null,line.Count,h*.044f,Sand,true);
                Icon(Around(Col(.89f,.104f).center,h*.075f),Glyph.Check,Mint);
            }
            float side=arabic?.015f:.859f;
            if(topRow>0) RoundButton(Around(Area(panel,side,.185f,.125f,.16f).center,.137f*h),901,
                Glyph.Back,()=>topRow=Mathf.Max(0,topRow-VisibleRows));
            if(topRow<LastRow) RoundButton(Around(Area(panel,side,.512f,.125f,.16f).center,.137f*h),902,
                Glyph.Next,()=>topRow=Mathf.Min(LastRow,topRow+VisibleRows));
            Button(Area(panel,.555f,.785f,.407f,.17f),903,null,"Continue",CloseCompletion,true,Glyph.Next);
            var stamp=Area(panel,.037f,.827f,.083f,.087f);
            if(recap.Showing==5)
            {
                DrawCrate(stamp,true,project.Fit);
                Icon(Around(stamp.center-Vector2.up*stamp.height*.33f,stamp.height*.7f),Glyph.Leaf,Mint);
            }
            else Envelope(stamp,true);
            DrawText(Area(panel,.139f,.785f,.401f,.17f),null,
                recap.Showing==1?"Room to plant":recap.Showing==2?"Our next crop is beans":project.Result,h*.043f,Mint,true);
        }

        static readonly string[] Goals={
            "Go to the Garden","Go to the Garden","Get cleaning tools","Collect litter","Sort at the station",
            "Check the pool","Watch Grandpa","Get the planting kit","Dig here",
            "Set the sapling","Cover the roots","Fill at the clean tap","Water the sapling","Return Home","Go to bed",
            "Visit your tree","Go to the bins","Choose a place","Follow your route","Level 1 complete"
        };
        static readonly string[] Actions={
            "Open door","Explore","Take kit","Pick up","Sort","Inspect","Start pump","Take kit","Dig","Plant","Cover",
            "Fill","Water","Return","Sleep","Look","Inspect","Choose","Interact","Continue"
        };
        static readonly Color WalkTint=new(.63f,.75f,.65f,1),RoofTint=new(.89f,.76f,.56f,1),
            WaterTint=new(.17f,.54f,.68f,1), LawnTint=new(.135f,.32f,.26f,1),
            WoodTint=new(.60f,.49f,.36f,1), Tarmac=new(.18f,.23f,.26f,1);

        // Approximate remaining walking length, including both landings and
        // any detours. The range and both map scales consume the same course.
        int WalkMetres()
        {
            Vector3 previous=hero.position;
            float distance=0;
            for(int i=1;i<course.Count;i++)
            {
                distance+=Vector3.Distance(previous,course[i]);
                previous=course[i];
            }
            return Mathf.CeilToInt(distance+Vector3.Distance(previous,Goal));
        }

        void GuidanceSwitch(Rect r)
        {
            bool down=Hit(r,885,TogglePath);
            var c=r.center;
            float d=r.width;
            Color ink=down?Ink:routeVisible?Mint:Ivory;
            Plate(r,down?Mint:Panel,routeVisible?Mint:Edge,d*.5f);
            // Bent route with a hollow start and a northbound tip.
            Vector2 P(float x,float y)=>c+new Vector2(x,y)*d;
            Stroke(P(-.18f,.16f),P(-.18f,-.05f),d*.047f,ink);
            Stroke(P(-.18f,-.05f),P(.14f,-.05f),d*.047f,ink);
            Stroke(P(.14f,-.05f),P(.14f,-.23f),d*.047f,ink);
            Stroke(P(.14f,-.23f),P(.05f,-.14f),d*.047f,ink);
            Stroke(P(.14f,-.23f),P(.23f,-.14f),d*.047f,ink);
            Fill(Around(P(-.18f,.16f),d*.136f),ink,d*.07f);
            if(!routeVisible) Stroke(P(-.24f,-.24f),P(.24f,.24f),d*.056f,Sand);
        }

        void WalkRange(Rect r)
        {
            float d=r.height;
            bool down=Hit(r,886,PointRoute);
            Plate(r,down?Pine:Panel,Edge,.24f*d);
            Vector2 centre=r.center+new Vector2(-r.width*.306f,-.064f*d);
            Fill(Around(centre,.39f*d),Sand,.2f*d);
            foreach(int side in new[]{-1,1})
                Stroke(centre+new Vector2(side*.139f,.078f)*d,centre+Vector2.up*(.281f*d),.086f*d,Sand);
            Fill(Around(centre,.145f*d),Ink,.08f*d);
            DrawText(Area(r,.336f,0,.579f,1),null,rangeLabel,d*.51f,Ivory,true);
        }

        int lastTask=-1,lastCount=-1,lastPoints=-1,lastMetres=-1;
        string storyHeading,rangeLabel;
        string MissionGoal()=>DayOneDone?"AfterGarden":Guide==7 && hero.position.y>.31f?"Go downstairs":WaterChoice?WaterGoals[story.waterPlan]:Step==TaskId.Travel?Destinations[story.delivered*2+story.choice]:Goals[(int)(Step==TaskId.Choose && !AtGoal?TaskId.Collection:Step)];
        void DrawStory(Rect r)
        {
            float h=r.height,d=h*.112f;
            if(mode==ScreenMode.Inventory) { StoryBag(r); return; }
            if(mode==ScreenMode.Sorting) { DrawSort(r); return; }
            if(mode==ScreenMode.Decision) { DrawDecision(r); return; }
            bool full=mode==ScreenMode.GardenMap;
            if(dayPanel!=DayPanel.None) return;
            if(busy) { DrawFilm(r); return; }
            if(!full && (Guide==1 || Guide==2 || Guide==4 || Introducing)) { DrawGuide(r); return; }
            bool teaching=!full && Guide is 5 or 6;
            if(!teaching) RoundButton(new Rect(r.x,r.y,d,d),1,full?Glyph.Back:Glyph.Menu,full?Resume:Pause);
            var title=Area(r,full?.67f:.339f,0,full?.33f:.421f,.142f);
            if(!teaching && !OverlayVisible)
            {
            Plate(title,Panel,Edge,.019f*h);
            if(lastTask!=(int)Step || lastCount!=story.Deposits || lastPoints!=story.Points)
            {
                lastTask=(int)Step; lastCount=story.Deposits; lastPoints=story.Points;
                storyHeading=story.Restored?"Mission 02":"Mission 01";
                if(Step is TaskId.Pickup or TaskId.Sort) storyHeading=story.Deposits+" / "+story.LitterCount;
                if(DayOneDone) storyHeading="DayOneDone";
                else if(story.Restored) storyHeading=story.delivered+" / 4";
            }
            var cue=Area(title,arabic?.82f:.014f,.2f,.163f,.6f);
            if(Needed==Tool.Sapling) Icon(cue,Glyph.Leaf,Mint);
            else if(Needed==Tool.Grabber) DrawGrabber(cue.center+Vector2.up*cue.height*.45f,cue.height*.9f,.35f);
            else if(Needed!=Tool.Hand) DrawTool(Around(cue.center,Mathf.Min(cue.height,cue.width)),Needed);
            else Icon(Around(cue.center,Mathf.Min(cue.height,cue.width)*.8f),WaterChoice?Glyph.Duo:Glyph.Map,Sand);
            var words=Area(title,arabic?.02f:.18f,.01f,.80f,.98f);
            bool compact=h<340;
            if(!compact) DrawText(Area(words,0,0,1,.395f),null,storyHeading,h*.033f,Mint,true);
            DrawText(compact?words:Area(words,0,.37f,1,.61f),null,MissionGoal(),h*.046f,Ivory,true);
            if(!full)
            {
                var score=new Rect(r.xMax-.161f*h,r.y+.125f*h,.161f*h,.063f*h);
                Plate(score,Panel,Edge,h*.018f);
                Icon(Area(score,.06f,.145f,.286f,.71f),Glyph.Leaf,Sand);
                DrawText(Area(score,.354f,0,.56f,1),null,story.Points.ToString(),h*.039f,Ivory,true);
            }
            }
            Rect map=RadarBounds(r,title,full,out int level);
            if(!teaching && !full) Hit(map,4,OpenPlan);
            if(!OverlayVisible || !radarGraphic || full)
                PaintRadar(map,level,h,full,null);
            if(full)
            {
                var hint=Area(r,.70f,.77f,.28f,.124f);
                Button(hint,6,"resume_adventure","Resume",Resume,true,Glyph.Play);
                return;
            }
            if(teaching)
            {
                DrawGuide(r);
                if(OverlayVisible) return;
                if(Guide==5) Pointer(new(map.center.x,map.yMax),h,1);
                else if(course.Count>1)
                {
                    var q=view.WorldToScreenPoint(PavedPoint(Vector3.MoveTowards(hero.position,course[1],1.12f)));
                    if(q.z>0 && r.Contains(new Vector2(q.x,Screen.height-q.y))) Pointer(new(q.x,Screen.height-q.y),h);
                }
                return;
            }
            GuidanceSwitch(new Rect(r.x,r.y+d*1.105f,d,d));
            RoundButton(new Rect(r.xMax-d,r.y,d,d),2,Glyph.Camera,ToggleCamera);
            RoundButton(new Rect(r.xMax-d*2.1f,r.y,d,d),3,Glyph.Bag,OpenInventory);
            Hit(title,5,PointRoute);
            if(Step==TaskId.Pool || (Step==TaskId.Collection && !DayOneDone))
            {
                var strip=Area(r,.345f,.153f,.386f,.091f);
                Plate(strip,Panel,Edge,h*.023f);
                Envelope(Area(strip,.033f,.21f,.122f,.58f),true);
                DrawText(Area(strip,.17f,0,.812f,1),null,
                    Step==TaskId.Pool?"Room to plant":"Omar's envelope",h*.041f,Mint,true);
            }
            if(Needed!=Tool.Hand && Needed!=tool)
            {
                if(!OverlayVisible) Button(Area(r,.346f,.835f,.308f,.145f),7,null,"Open the bag",OpenInventory,true,Glyph.Bag);
                if(AtGoal || NearbyScrap()>=0) { DrawStick(); return; }
            }
            int metres=WalkMetres();
            if(metres!=lastMetres) { lastMetres=metres; rangeLabel=metres<=5?"Near":"Far"; }
            if(WaterChoice && story.waterPlan==3 && AtGoal && !AdultReady)
                DrawText(Area(r,.756f,.819f,.232f,.144f),null,"Wait for Grandpa",.046f*h,Sand,true);
            else if(story.AtRiverBranch && AtGoal)
                Button(Area(r,.756f,.819f,.232f,.144f),884,null,"Dump",UseStory,true,Glyph.Dump);
            else if(AtGoal || NearbyScrap()>=0) Button(Area(r,.756f,.819f,.232f,.144f),8,null,WaterChoice?WaterActions[story.waterPlan]:Step==TaskId.Travel && !story.ServiceRoute?"Look":Step==TaskId.Travel && story.ServiceRoute?(story.delivered==3?"Call":"Deliver"):Actions[(int)Step],UseStory,true);
            else WalkRange(new Rect(r.xMax-.27f*h,r.yMax-.115f*h,.27f*h,.115f*h));
            if(!OverlayVisible && Guide==7 && AtGoal) Pointer(Area(r,.872f,.81f,0,0).center,h);
            DrawStick();
        }

        Rect RadarBounds(Rect r,Rect title,bool full,out int level)
        {
            float h=r.height,d=h*.112f;
            Vector3 local=hero.position-Bedroom.Origin;
            bool upper=local.y>Bedroom.Rise*.5f;
            bool indoors=Mathf.Abs(local.x)<4.12f && local.z>=-2.96f &&
                local.z<(upper?5.86f:2.18f);
            level=indoors?(upper?1:0):-1;
            float size=Mathf.Min(h*.316f,r.width*.329f-d*1.11f);
            Rect map=new(r.x+d*1.10f,r.y,size,size);
            if(indoors)
            {
                if(full) map=Around(Area(r,.35f,.502f,0,0).center,Mathf.Min(.925f*h,r.width*.55f));
                map.width=Mathf.Min(map.width*(upper?.986f:1.16f),title.x-map.x-.012f*h);
                if(!upper) map.height*=.78f;
            }
            return map;
        }

        internal void PaintMinimap(StreetRadar surface)
            =>PaintRadar(surface.chart,surface.floorIndex,profileBounds.height,false,surface);

        void PaintRadar(Rect map,int level,float h,bool full,StreetRadar surface)
        {
            bool indoors=level>=0,upper=level==1,floorPlan=indoors || !full;
            // Keep the teaching overlay and the fallback on the same projection.
            void Fill(Rect box,Color tint,float radius)
            {
                if(!surface) GardenGame.Fill(box,tint,radius);
                else if(Mathf.Abs(box.width-box.height)<.01f && radius>=box.width*.45f) surface.Disk(box.center,box.width*.5f,tint);
                else surface.RectFill(box,tint);
            }
            void Stroke(Vector2 a,Vector2 b,float width,Color tint)
            {
                if(surface) surface.Line(a,b,width,tint);
                else GardenGame.Stroke(a,b,width,tint);
            }
            var o=Bedroom.Origin;
            var centre=indoors?new Vector2(o.x,o.z+(upper?1.37f:-.28f)):new Vector2(Mathf.Clamp(hero.position.x,-13,3),Mathf.Clamp(hero.position.z,-10,6));
            float scale=indoors?Mathf.Min(map.width/8.94f,map.height/(upper?9.42f:6.18f)):
                Mathf.Min(map.width/24f,map.height/24f);
            float dot=h*(full?.008f:.0048f);
            Vector2 Project(float x,float z)=>map.center+new Vector2(x-centre.x,centre.y-z)*scale;
            Vector2 Radar(Vector3 v)
            {
                if(!floorPlan) return ProjectMap(v);
                var q=Project(v.x,v.z);
                float gutter=dot*(surface?5.6f:4.7f);
                var ray=q-map.center;
                return map.center+ray*StreetNavigation.EdgeFraction(0,0,ray.x,ray.y,
                    map.width*.5f-gutter,map.height*.5f-gutter);
            }
            if(floorPlan)
            {
                if(!surface) Plate(map,Panel,Edge,.022f*h);
                // Clip the two ends independently so a large footprint at
                // the chart edge cannot extend beyond the rounded plate.
                void Block(float x,float z,float w,float depth,Color tone)
                {
                    var a=Project(x-w/2,z+depth/2);
                    var b=Project(x+w/2,z-depth/2);
                    float left=Mathf.Max(map.x+dot,a.x),right=Mathf.Min(map.xMax-dot,b.x);
                    float top=Mathf.Max(map.y+dot,a.y),bottom=Mathf.Min(map.yMax-dot,b.y);
                    if(left<right && top<bottom)
                        Fill(Rect.MinMaxRect(left,top,right,bottom),tone,Mathf.Min(dot*.72f,(bottom-top)*.26f));
                }
                if(indoors)
                {
                    void Room(float x,float z,float w,float depth,Color tone)=>Block(o.x+x,o.z+z,w,depth,tone);
                    Room(0,upper?1.38f:-.49f,8.34f,upper?8.78f:4.98f,LawnTint);
                    Room(0,Bedroom.FlightZ,3.6f,1.54f,WoodTint);
                    for(int i=0;i<Bedroom.Treads;i++)
                        Room(-Bedroom.HalfRun+(i+.5f)*2*Bedroom.HalfRun/Bedroom.Treads,
                            Bedroom.FlightZ,.05f,1.51f,RoofTint);
                    Room(upper?-1.08f:1.08f,-1.23f,5.78f,.106f,Ivory);
                    if(upper)
                    {
                        Room(0,2.47f,.135f,4.16f,Ivory);
                        for(int side=-1;side<=1;side+=2)
                        {
                            float axis=1.98f*side;
                            Room(axis,5.12f,3.93f,1.06f,WalkTint);
                            if(side<0) Room(-3.70f,2.92f,.446f,.714f,WoodTint);
                            else Room(.756f,.728f,.714f,.446f,WoodTint);
                            for(int j=-1;j<=1;j+=2)
                            {
                                Room(axis+1.261f*j,.426f,1.392f,.125f,Ivory);
                                Room(axis+1.261f*j,4.545f,1.392f,.128f,Ivory);
                                if(side<0)
                                {
                                    Room(axis+j*Bedroom.BedOffset,1.505f,.91f,1.96f,WalkTint);
                                    Room(axis+j*Bedroom.BedOffset,.851f,.73f,.36f,Ivory);
                                    Room(axis+j*Bedroom.DeskOffset,4.115f,.838f,.55f,WoodTint);
                                }
                            }
                        }
                        Room(2.925f,2.48f,1.96f,1.49f,RoofTint);
                        Room(3.6f,2.12f,.33f,.59f,Ivory);
                        Room(3.6f,2.84f,.33f,.59f,Ivory);
                        Room(2.25f,2.48f,.39f,1.49f,Pine);
                    }
                    else
                    {
                        Room(3.458f,.53f,.79f,1.86f,WalkTint);
                        Room(-1.91f,1.47f,1.64f,.59f,WoodTint);
                        Room(1.473f,.525f,.739f,1.079f,RoofTint);
                        Room(.838f,.542f,.39f,.409f,WalkTint);
                        Room(0,1.85f,1.18f,.27f,Mint);
                    }
                }
                else
                {
                    Block(-5.2f,-3.2f,33.02f,32.96f,Tarmac);
                    Block(-23.9f,0,7,48,WaterTint);
                    Block(-18.88f,0,2.60f,38,WalkTint);
                    Block(-11.68f,0,1.41f,37.8f,WalkTint);
                    for(int i=-2;i<=2;i++) Block(-14.98f+i,PatioRoute.CrossZ,.53f,2.48f,Ivory);
                    Block(0,0,21.64f,25.08f,LawnTint);
                    Block(0,-15.66f,6.61f,6.26f,WalkTint);
                    float arch=StreetDetails.GateZ;
                    Block(0,(arch-StreetDetails.EdgeZ)*.5f,2.45f,StreetDetails.EdgeZ+arch,WalkTint);
                    Block(-2.02f,arch,1.74f,.52f,WoodTint);
                    Block(2.16f,arch,2.02f,.52f,WoodTint);
                    Block(0,arch,1.93f,.29f,Mint);
                    Block(-9.71f,PatioRoute.GateZ,2.35f,2.13f,WoodTint);
                    Block(0,-1.19f,10.71f,.84f,WalkTint);
                    Block(-5.15f,2.35f,1.04f,7.7f,WalkTint);
                    Block(5.14f,1.32f,1.12f,6.23f,WalkTint);
                    Block(o.x,o.z-.4142f,8.48f,5.1884f,RoofTint);
                    Block(o.x,o.z+3.25f,7.6f,2.14f,WalkTint);
                    Block(o.x,o.z+1.83f,1.21f,.65f,Mint);
                    Block(6.68f,-9.16f,6,4.36f,RoofTint);
                    Block(-5.15f,8.83f,3.4f,3.65f,RoofTint);
                    Block(StreetDetails.Stand.x,StreetDetails.Stand.z,2.76f,.92f,WoodTint);
                    Block(StreetDetails.RepairBase.x,StreetDetails.RepairBase.z,.54f,1.84f,WoodTint);
                    Block(2.49f,-10.23f,.65f,.85f,WoodTint);
                    Block(Plot.x-1.72f,Plot.z,6.68f,2.51f,WoodTint);
                    if(Step>=TaskId.Cover) Block(Plot.x,Plot.z,.67f,.67f,Mint);
                    if(Step<=TaskId.Pump) Block(Pool.x,Pool.z,1.46f,1.48f,WaterTint);
                    if(!story.Complete) Block(tank.position.x,tank.position.z,.76f,.75f,WaterTint);
                    if(hamza.RaisedBeds) foreach(var bed in Beds) Block(bed.x,0,1.74f,1.29f,WoodTint);
                    Block(-10.82f,-7,.24f,10.95f,RoofTint);
                    Block(-10.82f,6.64f,.24f,11.77f,RoofTint);
                    Block(10.82f,0,.24f,25,RoofTint);
                    Block(0,12.4f,22,.24f,RoofTint);
                    for(int side=-1;side<=1;side+=2) Block(side*6.15f,-12.54f,9.32f,.3f,RoofTint);
                }
            }
            if(!indoors && !full)
                for(int i=0;i<neighbours.Count && i<3 && (Guide==0 || Guide>8+i);i++)
                {
                    var loc=neighbours[i].position;
                    var pin=Radar(loc);
                    if((Project(loc.x,loc.z)-pin).sqrMagnitude>.01f) continue;
                    if((pin-Radar(MarkerAnchor)).sqrMagnitude<h*h*.0015f ||
                        (pin-Radar(hero.position)).sqrMagnitude<h*h*.0011f) continue;
                    float diameter=dot*6.28f;
                    Fill(Around(pin,diameter),Ink,diameter/2);
                    Color person=i==0?Mint:i==1?new Color(1,.72f,.84f):RoofTint;
                    Fill(Around(pin-Vector2.up*diameter*.15f,diameter*.34f),person,diameter*.17f);
                    Fill(Around(pin+Vector2.up*diameter*.19f,diameter*.52f),person,diameter*.23f);
                }

            // End at the landing on this floor. Do not project a route on the
            // floor above through the kitchen or through a bedroom below it.
            int visibleCount=course.Count;
            bool exitsHome=false;
            for(int i=1;i<course.Count;i++)
            {
                var next=course[i]-o;
                exitsHome=indoors && !upper && next.z>2.37f;
                if(exitsHome || ((course[i].y>Bedroom.Rise*.5f)!=upper &&
                    Mathf.Abs(next.z-Bedroom.FlightZ)>.78f))
                {
                    visibleCount=i;
                    break;
                }
            }
            // A long clear run can span the doorway. Clip it at the
            // threshold instead of labelling its indoor start as stairs.
            Vector2 exit=Radar(o+Vector3.forward*1.92f);
            if(Guide==6 || (Guide!=5 && routeVisible))
            {
                Vector2 previous=Radar(hero.position);
                for(int i=0;i<visibleCount;i++)
                {
                    var end=Radar(course[i]);
                    var raw=Project(course[i].x,course[i].z);
                    bool clipped=!indoors && floorPlan && (raw-end).sqrMagnitude>.01f;
                    if(clipped)
                    {
                        var delta=raw-previous;
                        var origin=previous-map.center;
                        end=previous+delta*StreetNavigation.EdgeFraction(origin.x,origin.y,delta.x,delta.y,
                            map.width*.5f-dot*(surface?5.6f:4.7f),map.height*.5f-dot*(surface?5.6f:4.7f));
                    }
                    Stroke(previous,end,dot*2.08f,Ink);
                    Stroke(previous,end,dot*1.27f,Sand);
                    previous=end;
                    if(clipped) break;
                }
                if(exitsHome)
                {
                    Stroke(previous,exit,dot*1.7f,Ink);
                    Stroke(previous,exit,dot*1.01f,Sand);
                }
                if(Guide==6 && visibleCount>1)
                {
                    float step=Mathf.Repeat(Time.unscaledTime*.21f,1)*(visibleCount-1);
                    int i=Mathf.Min(visibleCount-2,(int)step);
                    Fill(Around(Vector2.Lerp(Radar(course[i]),Radar(course[i+1]),step-i),dot*2.36f),Ivory,dot*1.2f);
                }
            }
            var p=Radar(hero.position);
            bool transfer=visibleCount>0 && visibleCount<course.Count;
            var target=Around(exitsHome?exit:Radar(transfer?course[visibleCount-1]:MarkerAnchor),dot*7.16f);
            if(surface)
            {
                surface.player=p;
                surface.goal=target.center;
                surface.combined=(p-target.center).sqrMagnitude<dot*dot*100;
                if(surface.combined)
                {
                    surface.Disk(p,dot*5.4f,Ink);
                    surface.Disk(p,dot*4.87f,Sand);
                }
                else
                {
                    surface.Disk(target.center,dot*4.36f,Ink);
                    surface.Disk(target.center,dot*3.75f,Sand);
                }
            }
            else Plate(target,Sand,Ink,target.width/2);
            if((!surface || !surface.combined) && transfer && !exitsHome)
            {
                Vector2 start=target.center-new Vector2(dot*1.67f,-dot);
                for(int i=0;i<3;i++)
                {
                    var corner=start+Vector2.right*(dot*1.1f);
                    Stroke(start,corner,dot*.62f,Ink);
                    start=corner-Vector2.up*(dot*.92f);
                    Stroke(corner,start,dot*.62f,Ink);
                }
            }
            else if(surface && !surface.combined)
            {
                var cross=new Vector2(dot*1.45f,dot*1.45f);
                Stroke(target.center-cross,target.center+cross,dot*.94f,Ink);
                cross.x=-cross.x;
                Stroke(target.center-cross,target.center+cross,dot*.94f,Ink);
            }
            else if(!surface) DrawText(target,null,"X",target.height*.88f,Ink,true);
            if(!surface && floorPlan)
            {
                float unit=(full?.051f:.035f)*h;
                var north=new Rect(map.xMax-unit*1.22f,map.y+unit*.18f,unit,unit);
                Fill(north,Ink,unit*.5f);
                DrawText(north,null,"N",unit*.76f,Ivory,true);
                if(indoors)
                {
                    var floor=new Rect(map.x+unit*.22f,north.y,unit*1.59f,unit);
                    Fill(floor,Ink,unit*.32f);
                    DrawText(floor,null,upper?"UP":"G",unit*.75f,Mint,true);
                }
            }
            if(surface)
            {
                surface.Arrow(p,hero.forward,dot*4.35f,Ink);
                surface.Arrow(p,hero.forward,dot*3.42f,Ivory);
                surface.Arrow(p,hero.forward,dot*2.45f,new Color(.02f,.76f,.72f));
            }
            else DrawHeading(p,dot*4.16f);
        }

        void PointRoute()=>RouteToGoal(true);

        void DrawSort(Rect r)
        {
            float h=r.height;
            Plate(Area(r,.14f,.18f,.72f,.64f),Panel,Edge,.044f*h);
            ItemIcon(Area(r,.314f,.282f,0,0).center,story.carried%3,h*.108f);
            DrawText(Area(r,.36f,.23f,.32f,.12f),null,ScrapNames[story.carried%3],.066f*h,Ivory,true);
            for(int i=0;i<3;i++)
            {
                int bin=i;
                var slot=Area(r,.19f+i*.214f,.37f,.193f,.292f);
                bool hint=(project.Grade==1 || (feedback && Time.unscaledTime<sortHintUntil)) &&
                    i==story.carried%3;
                Plate(slot,Ink,hint?Sand:Edge,h*.032f);
                if(hint) Pointer(new(slot.center.x,slot.y),h);
                ItemIcon(Area(slot,.5f,.36f,0,0).center,i,.145f*h);
                DrawText(Area(slot,.045f,.655f,.91f,.29f),null,TrayNames[i],.041f*h,Ivory);
                Hit(slot,20+i,()=>SortInto(bin));
            }
            DrawText(Area(r,.21f,.68f,.58f,.092f),null,feedback?"Try another tray":"Pick a tray",.044f*h,Sand);
        }
        static readonly Tool[] StoryTools={Tool.Hand,Tool.Grabber,Tool.Trowel,Tool.Sapling,Tool.Can};
        static readonly string[] StoryNames={"Hand","Grabber","Trowel","Sapling","Can"};
        void StoryBag(Rect r)
        {
            float h=r.height;
            Plate(Area(r,.09f,.16f,.82f,.68f),Panel,Edge,h*.045f);
            RoundButton(new Rect(r.x,r.y,h*.13f,h*.13f),1,Glyph.Back,CloseInventory);
            DrawText(Area(r,.22f,.198f,.56f,.13f),"inventory","BACKPACK",h*.066f,Ivory,true);
            int count=0,index=0;
            foreach(var entry in StoryTools) if(CanEquip(entry)) count++;
            for(int i=0;i<StoryTools.Length;i++)
            {
                Tool entry=StoryTools[i];
                bool ready=CanEquip(entry);
                if(!ready) continue;
                var slot=Area(r,.5f-.076f*count+(index++)*.152f,.366f,.143f,.296f);
                if(Guide==3) Pointer(new(slot.center.x,slot.yMax),h,1);
                Plate(slot,Ink,entry==tool?Sand:entry==Needed?Mint:Edge,h*.02f);
                var icon=Area(slot,.13f,.05f,.74f,.58f);
                if(!ready) Icon(icon,Glyph.Lock,Edge);
                else if(entry==Tool.Sapling) Icon(icon,Glyph.Leaf,Mint);
                else if(entry==Tool.Grabber) DrawGrabber(icon.center+Vector2.up*(h*.073f),h*.143f,.42f);
                else DrawTool(icon,entry);
                DrawText(Area(slot,.04f,.63f,.92f,.315f),null,StoryNames[i],h*.039f,ready?Ivory:Edge);
                if(ready) Hit(slot,10+i,()=>{bagChoice=entry;EquipFromBag();});
            }
            if(Guide!=3) DrawText(Area(r,.15f,.693f,.7f,.098f),null,!story.HasGrabber?"Collect tools at the nursery":
                Step<=TaskId.Sort?"Gloves on":Step==TaskId.Irrigate?"Clean water   1 / 1":"Clean water   0 / 1",h*.043f,Mint);
        }
    }
}

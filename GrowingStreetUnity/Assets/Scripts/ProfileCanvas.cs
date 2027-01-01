using static GrowingStreet.CourtyardArt;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RTLTMPro;

namespace GrowingStreet
{
    // A shared 100-unit drawing box keeps the silhouettes legible on short
    // landscape screens. Coordinates grow down like the surrounding HUD.
    internal sealed class PlantStepIcon : MaskableGraphic
    {
        internal int step;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r=rectTransform.rect;
            float scale=Mathf.Min(r.width,r.height)/100;
            void Add(Vector2 p,string hex)
            {
                var v=r.center+new Vector2(p.x-50,50-p.y)*scale;
                vh.AddVert(v,ColorOf(hex),Vector2.zero);
            }
            void Poly(string colorKey,params Vector2[] p)
            {
                int k=vh.currentVertCount;
                for(int j=0;j<p.Length;j++)
                {
                    Add(p[j],colorKey);
                    if(j>=2) vh.AddTriangle(k,k+j-1,k+j);
                }
            }
            void Stroke(Vector2 a,Vector2 b,float w,string hex)
            {
                var d=Vector2.Perpendicular(b-a).normalized*(w*.5f);
                Poly(hex,a-d,b-d,b+d,a+d);
            }
            void Oval(float x,float y,float w,float h,string hex)
            {
                int k=vh.currentVertCount;
                for(int i=0;i<20;i++)
                {
                    float a=i*.1f*Mathf.PI;
                    Add(new(x+w*Mathf.Cos(a),y+h*Mathf.Sin(a)),hex);
                    if(i>=2) vh.AddTriangle(k,k+i-1,k+i);
                }
            }
            const string sand="E7A163",light="FFE2A3",dark="522F27",white="FFFFE4";
            Oval(49,78,48,18,sand);
            if(step!=3) Oval(49,76,36,13,dark);
            if(step==1)
            {
                Stroke(new(43,58),new(69,20),9,"F8BE65");
                Stroke(new(55,11),new(78,26),8,white);
                Stroke(new(56,9),new(55,27),7,white);
                Stroke(new(55,26),new(65,33),7,white);
                Stroke(new(65,33),new(80,22),7,white);
                Poly("89C2CA",new(31,41),new(61,62),new(45,79),new(18,80),new(19,59));
                Poly("E7F5E8",new(31,41),new(46,51),new(18,80),new(19,59));
                return;
            }
            Stroke(new(45,64),new(45,21),7,light);
            Poly("B6EA68",new(46,32),new(28,30),new(19,22),new(14,8),new(31,10),new(42,18));
            Poly("70D884",new(44,23),new(48,11),new(59,5),new(72,4),new(69,16),new(58,26),new(44,29));
            if(step==2)
            {
                for(int i=-1;i<=1;i++)
                {
                    var joint=new Vector2(45+i*15,65);
                    Stroke(new(45,48),joint,6,white);
                    Stroke(joint,new(42+i*19,81),5,white);
                }
                Stroke(new(80,25),new(80,50),8,white);
                Poly(white,new(65,45),new(95,45),new(80,62));
            }
            else
            {
                Oval(46,66,36,16,"BC6D3A");
                Oval(46,62,29,11,sand);
                foreach(int x in new[]{24,49,68}) Oval(x,x==49?75:65,5,4,"85452A");
                Oval(33,83,5,3,light);
            }
        }
    }

    public sealed partial class GardenGame
    {
        // Use the same screen-space targets and touch cancellation as gameplay.
        // Geometry and text are only rebuilt when a selection or the safe area changes.
        Transform profileLayer;
        Sprite profileTile;
        Texture2D actions;
        TMP_FontAsset profileKufi;
        Rect profileBounds;
        bool profileRTL,profileNew;
        int profileGrade;
        ScreenMode canvasMode;
        LobbyPage canvasPage;
        TMP_FontAsset balooLatin,balooArabic,readex;
        float canvasSelection;
        float restoredUntil;
        bool showingRestore;
        StreetRadar radarGraphic;
        int radarLevel;
        Tool canvasTool;
        int canvasChecks;
        (int item,bool wrong,bool hint) sortState;
        (bool active,bool comparing,int id,int selection,bool replay,bool left,bool right) choiceState;
        System.Action animateChoice;
        bool ChoiceScreen=>mode==ScreenMode.Decision || review.Waiting;
        bool CanvasScreen=>ChoiceScreen || mode==ScreenMode.Sorting || mode is ScreenMode.Language or ScreenMode.Inventory or ScreenMode.Journal || Dashboard;
        bool Dashboard=>mode==ScreenMode.Home && (page==LobbyPage.Play ||
            page==LobbyPage.Inventory || page==LobbyPage.Progress || page==LobbyPage.Challenge);
        string Local(string key)=>LobbyText.Resolve(arabic,key);

        (LessonSequence lesson,int index,int shot,bool paused,bool ready,bool secondDay,string focus,int count) lessonState;
        Vector3 focusPoint;
        Image lessonProgress;
        int canvasGuide;
        bool GuideCanvas=>mode==ScreenMode.Play && onMission && !busy &&
            (Guide is 1 or 2 or 4 or 5 or 6 || Introducing);
        bool MissionBanner=>mode==ScreenMode.Play && onMission && !busy && !Introducing &&
            Guide is not (1 or 2 or 4 or 5 or 6);
        bool MapControls=>mode==ScreenMode.Map && (LiveMap || district);
        bool OverlayVisible=>profileLayer && profileLayer.gameObject.activeSelf && canvasMode==mode &&
            !completionOpen && !projectOpen && (MapPreview || MapControls || MissionBanner || GuideCanvas || weeksCue || demonstration!=null || dayPanel!=DayPanel.None);
        readonly System.Collections.Generic.List<HitArea> overlayTargets=new();
        (int stage,bool district,bool zoomed,int progress,bool allowed,int review) mapState;
        (string goal,int points,int deposits,int delivered,bool restored,Tool needed,Tool equipped) missionState;
        RectTransform guideRoot,guideBadge;
        readonly RectTransform[] guideLines=new RectTransform[6];
        Rect guideRadar;
        float guideUnit;

        // Refresh after the camera pose. Reuse the arrow strokes across frames.
        void AlignGuide()
        {
            if(!guideRoot || !OverlayVisible || canvasGuide!=Guide) return;
            if(PlacePointer()!=guideRoot.gameObject.activeSelf)
                guideRoot.gameObject.SetActive(!guideRoot.gameObject.activeSelf);
        }

        bool PlacePointer()
        {
            Rect r=profileBounds;
            float h=r.height;
            Vector2 from,to;
            if(demonstration!=null || Introducing || Guide==4)
            {
                if(demonstration==null && !Introducing && (!destination || !destination.gameObject.activeSelf)) return false;
                Vector3 point=demonstration!=null?focusPoint:Introducing?residents[Guide-8].Head.position+Vector3.up*.045f:
                    destination.position+Vector3.up*.12f;
                if(!ProjectBadge(r,point,out var badge,out from,out to)) return false;
                // The door already carries a large world arrow. End the leader short of its outline.
                if(Guide==4) to=Vector2.MoveTowards(to,from,Mathf.Min(.082f*h,Vector2.Distance(from,to)*.48f));
                guideBadge.anchoredPosition=new Vector2(badge.x,-badge.y)/guideUnit;
            }
            else
            {
                Vector2 at;
                if(Guide==2 || Guide==5)
                {
                    Rect target=Guide==2?GuideBag(r):guideRadar;
                    at=new(target.center.x,target.yMax);
                }
                else if(Guide==6 && course.Count>1)
                {
                    var q=view.WorldToScreenPoint(PavedPoint(Vector3.MoveTowards(hero.position,course[1],1.12f)));
                    at=new(q.x,Screen.height-q.y);
                    if(q.z<=0 || !r.Contains(at)) return false;
                }
                else if(Guide==7 && AtGoal) at=Area(r,.872f,.81f,0,0).center;
                else return false;
                Vector2 shift=Vector2.up*(Guide is 2 or 5?h:-h);
                from=at+shift*(.104f+.007f*Mathf.Sin(Time.unscaledTime*4));
                to=at+shift*.012f;
            }
            Vector2 v=(to-from).normalized;
            Vector2 wing=new(-v.y,v.x);
            float head=Mathf.Min(.028f*h,Vector2.Distance(to,from)*.35f);
            for(int i=0;i<6;i++)
            {
                float weight=Mathf.Max(1.75f,(i<3?.0115f:.006f)*h);
                Vector2 a=i%3==0?from:to;
                Vector2 delta=i%3==0?to-from:(-v+wing*(i%3==1?.76f:-.76f))*head;
                Vector2 mid=a+delta*.5f;
                var line=guideLines[i];
                line.anchoredPosition=new Vector2(mid.x,-mid.y)/guideUnit;
                line.sizeDelta=new Vector2(delta.magnitude+weight,weight)/guideUnit;
                line.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(-delta.y,delta.x)*Mathf.Rad2Deg);
            }
            return true;
        }

        void EnsureFonts()
        {
            if(balooLatin) return;
            TMP_FontAsset Load(string name)=>TMP_FontAsset.CreateFontAsset(Resources.Load<Font>(name));
            balooLatin=Load("Baloo2");
            // OFL static instances include contextual glyphs for RTLTMPro.
            balooArabic=Load("Zar3aDisplay");
            readex=Load("Zar3aReading");
            profileKufi=Load("Zar3aKufi");
        }

        TMP_FontAsset Face(string value,bool rtl,bool heading)
        {
            if(!rtl) return heading?balooLatin:readex;
            var face=heading?balooArabic:readex;
            // Keep a full connected run in the same typeface.
            if(string.IsNullOrEmpty(value)) return face;
            foreach(char c in value)
                if(!char.IsWhiteSpace(c) && !face.HasCharacter(c,false,true)) return profileKufi;
            return face;
        }

        readonly System.Collections.Generic.Dictionary<string,string> visualArabic=new();
        static readonly System.Text.RegularExpressions.Regex CountToken=
            new(@"[+\-]?[0-9]+(?: *[/:.,] *[0-9]+)*%?");

        string VisualCopy(string value,bool rtl)
        {
            if(string.IsNullOrEmpty(value) || !rtl) return value;
            if(visualArabic.TryGetValue(value,out string cached)) return cached;
            bool letters=false;
            var input=value.ToCharArray();
            for(int i=0;i<input.Length;i++)
            {
                char c=input[i];
                if(c>='٠' && c<='٩') input[i]=(char)('0'+c-'٠');
                else if(c>='۰' && c<='۹') input[i]=(char)('0'+c-'۰');
                else if(c>='ء' && c<='ۿ' && char.IsLetter(c)) letters=true;
            }
            string output=new string(input);
            if(letters)
            {
                // Move a whole ratio as one unit in RTL. Keep the digits inside
                // each token in reading order, even for multi-digit denominators.
                var numbers=new System.Collections.Generic.List<string>();
                output=CountToken.Replace(output,m=>{
                    numbers.Add(m.Value);
                    return ((char)('A'+numbers.Count-1)).ToString();
                });
                var buffer=new FastStringBuilder(RTLSupport.DefaultBufferSize);
                RTLSupport.FixRTL(output,buffer,false,false,true);
                output=buffer.ToString();
                for(int i=0;i<numbers.Count;i++)
                    output=output.Replace(((char)('A'+i)).ToString(),numbers[i]);
            }
            char[] display=output.ToCharArray();
            for(int i=0;i<display.Length;i++)
                if(display[i]>='0' && display[i]<='9') display[i]=(char)('٠'+display[i]-'0');
            if(visualArabic.Count>=1024) visualArabic.Clear();
            return visualArabic[value]=new string(display);
        }

        // Keep route IDs, checkpoint ordering and the water decision unchanged.
        string DayGoal(string original)=>Step switch
        {
            TaskId.Pickup=>tool==Tool.Grabber?"ClearDrain":"ChooseGrabber",
            TaskId.Sort=>tool==Tool.Grabber?"SortFind":"ChooseGrabber",
            TaskId.Pool=>"CheckLeak",
            TaskId.Dig=>tool==Tool.Trowel?"MakeHole":"ChooseSpade",
            TaskId.Place=>tool==Tool.Sapling?"PlantFig":"ChooseFig",
            TaskId.Cover=>tool==Tool.Trowel?"HideRoots":"ChooseSpade",
            TaskId.Fill when tool!=Tool.Can=>"ChooseCan",
            TaskId.Irrigate=>tool==Tool.Can?"WaterFig":"ChooseCan",
            _=>original
        };

        void SyncProfile()
        {
            bool comparingNow=review.Waiting;
            int decision=comparingNow?comparing:mode==ScreenMode.Decision?DecisionId:-1;
            var choiceNow=ChoiceScreen?(true,comparingNow,decision,selectedOption,
                !comparingNow && story.CanReplayChoice(decision),StillReady(0),StillReady(1)):default;
            var sortNow=mode==ScreenMode.Sorting?(story.carried%3,feedback,
                project.Grade==1 || (feedback && Time.unscaledTime<sortHintUntil)):default;
            var demo=demonstration;
            var focus=demo!=null && !demo.Recapping?LessonFocus(demo.Current,demo.MotionTime):default;
            focusPoint=focus.point;
            var lessonNow=demo==null?default:(demo,demo.Index,demo.ShotIndex,demo.Paused,demo.Phase>=1,
                demo.Current.motion==Clip.Mornings && demo.MotionTime>=.5f,focus.label,demo.Count);
            bool map=MapPreview || MapControls;
            bool banner=MissionBanner;
            bool guide=GuideCanvas;
            string lineKey=null;
            if(onMission && !completionOpen && !projectOpen && !applicationPaused && mode==ScreenMode.Play)
            {
                if(weeksCue) lineKey="WeeksTogether";
                else if(dayPanel!=DayPanel.None) lineKey=DayLine;
                else if(demo!=null)
                {
                    if(!demo.Paused && demo.activity==Practice.Story && demo.objective<=TaskId.Irrigate)
                        lineKey=demo.Current.label;
                }
                else if(guide && !Introducing) lineKey=Guide==1?"FenceLetter":Guide==2 && story.drainLesson?"HamzaReply":GuideNames[Guide];
                else if(banner && Step<=TaskId.Irrigate) lineKey=DayGoal(MissionGoal());
            }
            bool hadVoice=dayCue!=null;
            SyncDayVoice(lineKey);
            bool drawRadar=banner || (guide && Guide is 5 or 6);
            if((!weeksCue && dayPanel==DayPanel.None && demo==null && !CanvasScreen && !map && !banner && !guide) || completionOpen || projectOpen)
            {
                if(profileLayer && profileLayer.gameObject.activeSelf)
                {
                    profileLayer.gameObject.SetActive(false);
                    buttons.Clear();
                }
                return;
            }
            var bounds=Layout;
            var bannerRect=Area(bounds,.339f,0,.421f,.142f);
            int level=-1;
            Rect radar=drawRadar?RadarBounds(bounds,bannerRect,false,out level):default;
            Tool selection=inLobby?inspected:bagChoice;
            var mapNow=map?(selectedStage,district,mapZoom>1,StationProgress,CanEnterStation,story.pendingReview):default;
            var missionNow=banner?(MissionGoal(),story.Points,story.Deposits,story.delivered,story.Restored,Needed,tool):default;
            if(paintedDay==dayRevision && hadVoice==(dayCue!=null) && profileLayer && profileLayer.gameObject.activeSelf && paintedMenu==menu && selection==canvasTool &&
                choiceState==choiceNow && sortState==sortNow && lessonState==lessonNow && mapState==mapNow && missionState==missionNow &&
                canvasChecks==careChecks && bounds==profileBounds &&
                showingRestore==(Time.unscaledTime<restoredUntil) && (buttons.Count>0 || (guide && Guide==1)) && canvasMode==mode && canvasGuide==Guide && canvasPage==page && canvasSelection==selectionTime &&
                profileRTL==arabic && profileGrade==pendingGrade && profileNew==profileRequired &&
                (!drawRadar || (radarGraphic && level==radarLevel)))
            {
                animateChoice?.Invoke();
                if(lessonProgress && demo!=null) lessonProgress.fillAmount=demo.MotionTime;
                if(drawRadar) radarGraphic.SetVerticesDirty();
                return;
            }
            if(!profileLayer)
            {
                EnsureFonts();
                var host=new GameObject("Profile Canvas",typeof(RectTransform),typeof(Canvas));
                profileLayer=host.transform;
                profileLayer.SetParent(transform,false);
                host.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
                var scaler=host.AddComponent<CanvasScaler>();
                scaler.referenceResolution=new Vector2(1280,720);
                scaler.matchWidthOrHeight=.5f;
                scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
                var tex=new Texture2D(48,48,TextureFormat.RGBA32,false);
                tex.wrapMode=TextureWrapMode.Clamp;
                for(int y=0;y<48;y++)
                for(int x=0;x<48;x++)
                {
                    var d=new Vector2(Mathf.Max(0,Mathf.Abs(x-23.5f)-2),Mathf.Max(0,Mathf.Abs(y-23.5f)-2));
                    tex.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(22-d.magnitude)));
                }
                tex.Apply(false,true);
                profileTile=UnityEngine.Sprite.Create(tex,new Rect(0,0,48,48),Vector2.one*.5f,100,0,
                    SpriteMeshType.FullRect,new Vector4(23,23,23,23));
            }
            profileLayer.gameObject.SetActive(true);
            bool changingMenu=paintedMenu!=menu || !menuGroup || canvasMode!=mode;
            ClearMenu();
            if(changingMenu) menuOpened=Time.unscaledTime;
            paintedMenu=menu;
            paintedDay=dayRevision;
            foreach(Transform child in profileLayer)
            {
                if(leavingGroup && child==leavingGroup.transform) continue;
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            showingRestore=Time.unscaledTime<restoredUntil;
            lessonProgress=null;
            animateChoice=null;
            choiceState=choiceNow;
            sortState=sortNow;
            lessonState=lessonNow;
            guideRoot=guideBadge=null;
            radarGraphic=null;
            stationLinks=null;
            canvasGuide=Guide;
            overlayTargets.Clear();
            mapState=mapNow;
            missionState=missionNow;
            canvasMode=mode;
            canvasTool=selection;
            canvasChecks=careChecks;
            canvasPage=page;
            canvasSelection=selectionTime;
            // Match the scaler's logarithmic mean, including its first frame.
            float unit=Mathf.Sqrt((Screen.width/1280f)*(Screen.height/720f));
            profileBounds=bounds;
            profileRTL=arabic;
            profileNew=profileRequired;
            profileGrade=pendingGrade;
            buttons.Clear();
            float h=Mathf.Min(bounds.height*.86f,bounds.width/1.35f);
            Vector2 origin=Vector2.zero;
            Transform parent=profileLayer;
            RectTransform Node(string name,Rect r)
            {
                var node=new GameObject(name,typeof(RectTransform));
                node.SetActive(false);
                var t=(RectTransform)node.transform;
                t.SetParent(parent,false);
                t.anchorMin=t.anchorMax=t.pivot=Vector2.up;
                t.anchoredPosition=new Vector2(r.x-origin.x,origin.y-r.y)/unit;
                t.sizeDelta=r.size/unit;
                return t;
            }
            void Tile(Rect r,Color c,float radius)
            {
                var t=Node("Panel",r);
                var surface=t.gameObject.AddComponent<Image>();
                surface.color=c;
                surface.raycastTarget=false;
                if(radius>0)
                {
                    surface.sprite=profileTile;
                    surface.type=Image.Type.Sliced;
                    surface.pixelsPerUnitMultiplier=23*unit/(radius*h);
                }
                t.gameObject.SetActive(true);
            }
            void Caption(Rect r,string value,float scale,Color color,bool rtl,bool bodyText=false)
            {
                // Kufi's ascenders and descenders need more vertical space than
                // Latin capitals. Expand the line symmetrically, never the hit rect.
                if(rtl)
                {
                    float room=Mathf.Max(r.height,h*scale*2.55f);
                    r.y-=(room-r.height)*.5f;
                    r.height=room;
                }
                var t=Node("Profile label",r);
                var line=t.gameObject.AddComponent<TextMeshProUGUI>();
                var visible=VisualCopy(value,rtl || arabic);
                bool eastern=false;
                if(arabic && visible!=null)
                    foreach(char c in visible)
                        if(c>='٠' && c<='٩') { eastern=true; break; }
                bool approved=NewMenu && (menu==MenuStep.Grade || menu==MenuStep.Language);
                line.font=approved && rtl && !eastern?profileKufi:Face(visible,rtl || eastern,!bodyText);
                line.color=color;
                line.raycastTarget=false;
                line.alignment=TextAlignmentOptions.Center;
                line.fontSize=h*scale/unit;
                line.fontSizeMax=line.fontSize;
                line.fontSizeMin=Mathf.Min(line.fontSize,Mathf.Max(line.fontSize*.60f,12*Screen.height/(720f*unit)));
                line.enableAutoSizing=true;
                if(!bodyText) line.fontStyle=FontStyles.Bold;
                line.textWrappingMode=TextWrappingModes.NoWrap;
                line.richText=false;
                line.text=visible;
                t.gameObject.SetActive(true);
            }
            void Option(Rect r,int id,string title,bool selected,System.Action choose,bool rtl)
            {
                Hit(r,id,choose);
                Tile(r,selected?Sand:ColorOf("28514C"),.030f);
                Caption(r,title,rtl?.055f:.058f,selected?Ink:Ivory,rtl);
            }

            void Mark(Rect box,Glyph glyph,Color tint,bool flip=false,float angle=0)
            {
                var t=Node("Symbol",Around(box.center,Mathf.Min(box.width,box.height)));
                if(angle!=0)
                {
                    t.pivot=Vector2.one*.5f;
                    t.anchoredPosition=new Vector2(box.center.x,-box.center.y)/unit;
                    t.localRotation=Quaternion.Euler(0,0,angle);
                }
                var icon=t.gameObject.AddComponent<RawImage>();
                int n=(int)glyph;
                bool extra=n>=(int)Glyph.Dump;
                if(extra)
                {
                    if(!actions) actions=Resources.Load<Texture2D>("MenuActions");
                    n-=(int)Glyph.Dump;
                }
                icon.texture=extra?actions:symbols;
                // Mirror the sampled glyph without moving the top-left anchored button artwork.
                float left=(n%4)*.25f+.002f;
                float rowHeight=extra?.5f:.25f;
                icon.uvRect=new Rect(flip?left+.246f:left,1-(n/4+1)*rowHeight+.002f,flip?-.246f:.246f,rowHeight-.004f);
                icon.color=tint;
                icon.raycastTarget=false;
                t.gameObject.SetActive(true);
            }
            Rect Place(float x,float y,float width,float height)=>Area(bounds,arabic?1-x-width:x,y,width,height);
            void BackButton(System.Action action)
            {
                float d=.119f*bounds.height;
                var back=Around(new Vector2(arabic?bounds.xMax-d*.61f:bounds.x+d*.61f,bounds.y+d*.61f),d);
                Tile(back,Glass,.08f);
                Mark(Inset(back,d*.19f),Glyph.Back,Ivory,arabic);
                Hit(back,1,action);
            }
            void ToolImage(Rect area,Tool item)
            {
                var box=Around(area.center,Mathf.Min(area.width,area.height));
                if(item==Tool.Sapling) { Mark(box,Glyph.Leaf,Mint); return; }
                if(item==Tool.Grabber)
                {
                    Tile(Area(box,.46f,.15f,.08f,.59f),Ivory,.005f);
                    Tile(Area(box,.24f,.06f,.33f,.21f),Sand,.018f);
                    Tile(Area(box,.32f,.65f,.36f,.085f),Mint,.008f);
                    for(int j=0;j<2;j++) Tile(Area(box,.32f+.28f*j,.69f,.08f,.24f),Mint,.007f);
                    return;
                }
                var t=Node("Equipment",box);
                var picture=t.gameObject.AddComponent<RawImage>();
                picture.texture=tools;
                int n=(int)item;
                picture.uvRect=new Rect(n%2*.5f+.002f,1-(n/2+1)*.5f+.002f,.496f,.496f);
                picture.raycastTarget=false;
                t.gameObject.SetActive(true);
            }
            void Kit(bool full)
            {
                if(full) BackButton(Home);
                var heading=Place(full?.112f:.014f,.018f,full?.18f:.278f,.111f);
                Tile(heading,Glass,.025f);
                Caption(heading,Local("Backpack"),.055f,Ivory,arabic);
                var slots=story.ReadyForNextLevel?GardenTools:StoryTools;
                var list=Place(.014f,.153f,.278f,full?.817f:.63f);
                for(int i=0;i<slots.Length;i++)
                {
                    Tool item=slots[i];
                    bool available=CanEquip(item),selected=inspected==item;
                    var cell=Area(list,0,i/(float)slots.Length,1,.92f/slots.Length);
                    Tile(cell,selected?Pine:Glass,.024f);
                    if(available) Hit(cell,20+i,()=>InspectTool(item));
                    ToolImage(Area(cell,arabic?.76f:.02f,.09f,.22f,.82f),item);
                    Caption(Area(cell,arabic?.18f:.24f,.05f,.58f,.9f),Local(EquipmentName(item)),.043f,
                        selected?Sand:Ivory,arabic);
                    if(selected || !available)
                        Mark(Area(cell,arabic?.035f:.835f,.24f,.13f,.52f),available?Glyph.Check:Glyph.Lock,available?Sand:Mint);
                }
                var detailBox=Place(.705f,full?.27f:.20f,.28f,full?.505f:.44f);
                Tile(detailBox,Glass,.036f);
                Caption(Area(detailBox,.03f,.038f,.94f,.24f),Local(EquipmentName(inspected)),.062f,Ivory,arabic);
                Caption(Area(detailBox,.03f,.30f,.94f,.21f),Local(KitHint()),.043f,Mint,arabic,true);
                var action=Area(detailBox,.062f,.594f,.876f,.32f);
                if(!full) Option(action,5,Local("Open backpack"),true,OpenCategory,arabic);
                else if(CanEquip(inspected)) Option(action,5,Local("Equip"),true,ConfirmTool,arabic);
                else Caption(action,Local("Locked for this task"),.041f,Sand,arabic);
                if(inspected==Tool.Hand) return;
                var hint=Area(bounds,.365f,full?.868f:.686f,.27f,.094f);
                Tile(hint,Glass,.024f);
                Caption(hint,Local("Drag to rotate"),.042f,Mint,arabic,true);
            }
            void Backpack()
            {
                Tile(Full,new Color(0,.05f,.06f,.52f),0);
                var box=Area(bounds,.112f,onMission?.133f:.035f,.776f,onMission?.734f:.93f);
                Tile(box,ColorOf("FCF7EC"),.058f);
                Tile(Area(box,.026f,onMission?.203f:.17f,.948f,onMission?.56f:.398f),ColorOf("F2E8D4"),.042f);
                BackButton(CloseInventory);
                Caption(Area(box,.13f,.012f,.74f,.164f),Local("Backpack"),.075f,Ink,arabic);
                var items=onMission?StoryTools:GardenTools;
                int count=0,index=0;
                foreach(var item in items) if(!onMission || CanEquip(item)) count++;
                float step=Mathf.Min(.232f,.94f/Mathf.Max(1,count));
                for(int i=0;i<items.Length;i++)
                {
                    Tool entry=items[i];
                    if(onMission && !CanEquip(entry)) continue;
                    int column=arabic?count-1-index:index;
                    index++;
                    var slot=Area(box,.5f+(column-count*.5f+.04f)*step,onMission?.245f:.183f,.92f*step,onMission?.474f:.371f);
                    bool active=entry==(onMission?tool:bagChoice);
                    Tile(slot,active?Sand:onMission && entry==Needed?Mint:ColorOf("28514C"),.036f);
                    Tile(Inset(slot,h*.006f),active?Pine:Ink,.032f);
                    ToolImage(Area(slot,.09f,.035f,.82f,.63f),entry);
                    Caption(Area(slot,.04f,.666f,.92f,.295f),Local(EquipmentName(entry)),.046f,active?Sand:Ivory,arabic);
                    if(active) Mark(Area(slot,.78f,.05f,.17f,.19f),Glyph.Check,Sand);
                    Hit(slot,10+i,()=>{bagChoice=entry;if(onMission) EquipFromBag();});
                }
                if(onMission)
                {
                    string help=Guide==3?"Tap the hand":Needed!=tool && CanEquip(Needed) && Needed!=Tool.Hand?
                        Needed switch
                        {
                            Tool.Grabber=>"Tap the grabber",
                            Tool.Trowel=>"Tap the trowel",
                            Tool.Sapling=>"Tap the fig sapling",
                            _=>"Tap the watering can"
                        }:!story.HasGrabber?"Collect tools at the nursery":
                        Step<=TaskId.Sort?"Gloves on":Step==TaskId.Irrigate?"Clean water 1/1":"Clean water 0/1";
                    Caption(Area(box,.04f,.768f,.92f,.16f),Local(help),.051f,Pine,arabic);
                    return;
                }
                Caption(Area(box,.04f,.567f,.92f,.09f),Local(Uses[(int)bagChoice]),.047f,Ink,arabic);
                Caption(Area(box,.04f,.669f,.92f,.086f),Local("@Seeds="+seeds+"|@Water left="+water+"/3|@Picked="+harvest),.04f,Pine,arabic,true);
                Option(Area(box,.29f,.787f,.42f,.156f),2,Local("Equip"),true,EquipFromBag,arabic);
            }
            if(ChoiceScreen)
            {
                Tile(Full,new Color(.05f,.14f,.15f,.42f),0);
                Tile(Area(bounds,.023f,.17f,.954f,.803f),ColorOf("FCF7EC"),.054f);
                var top=Area(bounds,.245f,.036f,.51f,.117f);
                Tile(top,Panel,.035f);
                Caption(Area(top,.03f,0,.94f,1),comparingNow?Local("What if?"):
                    decision==4?Local("Dirty water"):Local(Materials[decision]),.061f,Ivory,arabic);

                // Only the geometric prediction moves. Keep its TMP labels, photos
                // and hit targets alive while the original animation clock runs.
                void Prediction(Rect area,bool service)
                {
                    Tile(area,Ink,.025f);
                    Caption(Area(area,.04f,.005f,.92f,.23f),Local("What if?"),.040f,Sand,arabic);
                    Caption(Area(area,.02f,.735f,.96f,.26f),Local(OutcomeCaption(decision,service)),.046f,Ivory,arabic);
                    var parts=new System.Collections.Generic.List<RectTransform>(12);
                    int cursor=0;
                    void ShapeAt(Rect rect,Color tint,float radius)
                    {
                        if(cursor==parts.Count)
                        {
                            var part=Node("Prediction",rect);
                            var image=part.gameObject.AddComponent<Image>();
                            image.raycastTarget=false;
                            image.color=tint;
                            image.sprite=profileTile;
                            image.type=Image.Type.Sliced;
                            image.pixelsPerUnitMultiplier=23*unit/Mathf.Max(1,radius);
                            parts.Add(part);
                            part.gameObject.SetActive(true);
                        }
                        var target=parts[cursor++];
                        target.anchoredPosition=new Vector2(rect.x,-rect.y)/unit;
                        target.sizeDelta=rect.size/unit;
                    }
                    System.Action<Rect,Color,float> draw=ShapeAt;
                    animateChoice=()=>{cursor=0; DrawPrediction(area,decision,service,draw);};
                    animateChoice();
                }
                for(int i=0;i<2;i++)
                {
                    int slot=i;
                    bool selected=!comparingNow && selectedOption==slot;
                    bool service=comparingNow?i==0:i==(decision&1);
                    var row=Place(.052f+.458f*i,.204f,.438f,.532f);
                    Rect InRow(float x,float y,float w0,float h0)=>Area(row,arabic?1-x-w0:x,y,w0,h0);
                    Tile(row,selected?Sand:ColorOf("DFCEB0"),.032f);
                    Tile(Inset(row,selected?h*.009f:h*.004f),ColorOf(service?"EBF7EE":"FFF5E6"),.03f);
                    Rect picture=selected?InRow(.028f,.215f,.416f,.49f):InRow(.026f,.044f,.948f,.696f);
                    var symbol=service?(decision==4?Glyph.Duo:decision==3?Glyph.Phone:Glyph.Dump):
                        Restoration.Film(decision) is 1 or 3?Glyph.River:Glyph.Road;
                    if(StillReady(i))
                    {
                        // Keep render textures unmirrored, with their original aspect.
                        float fit=Mathf.Min(picture.width/384f,picture.height/240f);
                        var size=new Vector2(384,240)*fit;
                        var photo=Node("Destination photo",new Rect(picture.center-size*.5f,size));
                        var raw=photo.gameObject.AddComponent<RawImage>();
                        raw.texture=cards[i];
                        raw.raycastTarget=false;
                        photo.gameObject.SetActive(true);
                    }
                    else Mark(Around(picture.center,picture.height*.54f),symbol,Ink);
                    var disc=Around(InRow(.116f,.15f,0,0).center,bounds.height*.089f);
                    if(comparingNow)
                    {
                        Tile(disc,service?Mint:Sand,.06f);
                        if(service) Mark(Inset(disc,.16f*disc.width),Glyph.Check,Ink);
                        else Caption(disc,"?",.067f,Ink,false);
                        Caption(InRow(.026f,.758f,.948f,.195f),Local(OutcomeCaption(decision,service)),.054f,Ink,arabic);
                    }
                    else
                    {
                        if(StillReady(i))
                        {
                            Tile(disc,Panel,.06f);
                            Mark(Inset(disc,.17f*disc.width),symbol,Ivory);
                        }
                        Caption(InRow(.034f,.755f,.932f,.193f),Local(Options[decision*2+i]),.048f,Ink,arabic);
                        if(selected) Prediction(InRow(.461f,.165f,.515f,.55f),service);
                        Hit(row,40+i,()=>PreviewRoute(slot));
                    }
                }
                if(comparingNow)
                {
                    Option(Place(.173f,.794f,.301f,.146f),890,Local("Replay"),false,()=>AnswerReview(true),arabic);
                    Option(Place(.526f,.794f,.301f,.146f),891,Local("Continue"),true,()=>AnswerReview(false),arabic);
                }
                else
                {
                    var back=Around(Place(.056f,.094f,0,0).center,.113f*bounds.height);
                    Tile(back,Glass,.073f);
                    Mark(Inset(back,.19f*back.width),Glyph.Back,Ivory,arabic);
                    Hit(back,44,Resume);
                    if(choiceState.replay) Option(Place(.057f,.794f,.245f,.146f),893,Local("Replay"),false,ReplayChoice,arabic);
                    var confirmRoute=Area(bounds,.34f,.794f,.32f,.146f);
                    int selectionIndex=selectedOption;
                    if(selectionIndex>=0) Option(confirmRoute,42,Local("Go"),true,()=>ChooseRoute(selectionIndex),arabic);
                    else
                    {
                        Tile(confirmRoute,Panel,.032f);
                        Caption(confirmRoute,Local("Choose first"),.047f,Mint,arabic);
                    }
                }
                return;
            }
            if(mode==ScreenMode.Sorting)
            {
                Tile(Full,new Color(0,.05f,.06f,.48f),0);
                var board=Area(bounds,.105f,.13f,.79f,.74f);
                Tile(board,ColorOf("FCF7EC"),.055f);
                void Scrap(Rect box,int kind)
                {
                    if(kind==0)
                    {
                        Tile(Area(box,.18f,.08f,.64f,.84f),Ivory,.009f);
                        for(int line=0;line<4;line++)
                            Tile(Area(box,.28f,.27f+line*.135f,line==3?.26f:.44f,.044f),Ink,0);
                    }
                    else if(kind==1)
                    {
                        Tile(Area(box,.405f,.05f,.19f,.24f),Mint,.004f);
                        Tile(Area(box,.365f,.025f,.27f,.105f),Ivory,.005f);
                        Tile(Area(box,.265f,.215f,.47f,.735f),BinPaintColor(1),.029f);
                        Tile(Area(box,.265f,.455f,.47f,.21f),Ivory,0);
                        Tile(Area(box,.348f,.495f,.304f,.13f),Mint,.005f);
                    }
                    else
                    {
                        Tile(Area(box,.19f,.08f,.62f,.84f),BinPaintColor(2),.013f);
                        foreach(float y in new[]{.12f,.82f}) Tile(Area(box,.20f,y,.60f,.06f),Sand,0);
                        Mark(Area(box,.31f,.31f,.38f,.38f),Glyph.Leaf,Ivory);
                    }
                }
                var sample=Area(board,arabic?.705f:.295f,.164f,0,0).center;
                Tile(Around(sample,h*.196f),Glass,.06f);
                Scrap(Around(sample,h*.156f),sortState.item);
                Caption(Area(board,arabic?.165f:.355f,.04f,.48f,.24f),Local(ScrapNames[sortState.item]),.067f,Ink,arabic);
                for(int i=0;i<3;i++)
                {
                    int bin=i;
                    var tray=Area(board,.048f+(arabic?2-i:i)*.307f,.316f,.29f,.46f);
                    bool hint=sortState.hint && i==sortState.item;
                    Tile(tray,hint?Sand:BinPaintColor(i),.037f);
                    Tile(Inset(tray,h*(hint?.011f:.005f)),Ink,.032f);
                    Scrap(Around(Area(tray,.5f,.35f,0,0).center,h*.197f),i);
                    Caption(Area(tray,.035f,.655f,.93f,.29f),Local(TrayNames[i]),.047f,hint?Sand:Ivory,arabic);
                    if(hint) Mark(Around(Area(tray,.5f,-.054f,0,0).center,h*.059f),Glyph.Next,Sand,false,-90);
                    Hit(tray,20+i,()=>SortInto(bin));
                }
                Caption(Area(board,.055f,.799f,.89f,.163f),sortState.wrong?Local("Try another tray"):Local("Pick a tray"),
                    .050f,sortState.wrong?Ink:Pine,arabic);
                return;
            }
            if(mode==ScreenMode.Inventory)
            {
                if(inLobby) Kit(true);
                else Backpack();
                return;
            }
            if(mode==ScreenMode.Journal)
            {
                Tile(Full,new Color(0,.05f,.06f,.48f),0);
                var book=Area(bounds,.145f,.035f,.71f,.93f);
                Tile(book,ColorOf("FCF7EC"),.052f);
                Tile(Area(book,.03f,.505f,.94f,.28f),ColorOf("F2E8D4"),.026f);
                BackButton(Home);
                Caption(Area(book,.04f,.014f,.92f,.101f),Local(LevelNames[CurrentStation]),.056f,Ink,arabic);
                Caption(Area(book,.05f,.117f,.90f,.074f),Local("@Day="+savedDay+"|@Stops="+StationProgress+"/12"),.04f,Pine,arabic,true);
                for(int i=0;i<3;i++)
                {
                    var cell=Area(book,.047f+(arabic?2-i:i)*.308f,.207f,.29f,.21f);
                    Tile(cell,ColorOf("F2E8D4"),.025f);
                    var icon=Area(cell,.07f,.04f,.86f,.52f);
                    if(i==0) ToolImage(icon,Tool.Seed);
                    else Mark(icon,i==1?Glyph.Basket:Glyph.Leaf,i==1?Sand:Pine);
                    var value=i==0?"@Seeds="+savedSeeds:i==1?"@Picked="+savedHarvest:"@Herbs="+Mathf.Min(3,savedHarvest)+"/3";
                    Caption(Area(cell,.04f,.57f,.92f,.38f),Local(value),.045f,Ink,arabic);
                }
                var result=Area(book,.04f,.425f,.92f,.088f);
                bool both=story.NurseryResults && story.StreetResults;
                if(story.NurseryResults)
                    Caption(both?Area(result,arabic?.51f:0,0,.49f,1):result,Local("Recycled notebooks and pots at the nursery"),.037f,Ink,arabic,true);
                if(story.StreetResults)
                    Caption(both?Area(result,arabic?0:.51f,0,.49f,1):result,Local("Clear drain. Tank collected safely."),.037f,Ink,arabic,true);
                if(story.GreenKey && !story.NurseryResults && !story.StreetResults)
                {
                    var seal=Area(result,.26f,.01f,.48f,.98f);
                    Tile(seal,Pine,.029f);
                    Mark(Area(seal,.062f,.09f,.17f,.82f),Glyph.Leaf,Mint);
                    Caption(Area(seal,.232f,.03f,.71f,.94f),Local("GreenKeyStamp"),.041f,Ivory,arabic);
                }
                else if(!story.NurseryResults && !story.StreetResults)
                    Caption(result,Local(savedHarvest<3?"Every harvest adds a pot to the herb shelf.":"Your herb shelf is full!"),.043f,Ink,arabic,true);
                Caption(Area(book,.04f,.515f,.92f,.09f),Local("Check a plant each day"),.046f,Pine,arabic);
                for(int i=0;i<7;i++)
                {
                    int day=i;
                    bool logged=(careChecks & (1<<i))!=0;
                    var cell=Area(book,.07f+(arabic?6-i:i)*.125f,.62f,.11f,.136f);
                    Tile(cell,logged?Mint:Pine,.026f);
                    Caption(Area(cell,0,0,logged?.57f:1,1),Numbers[i],.047f,logged?Ink:Ivory,false);
                    if(logged) Mark(Area(cell,.49f,.28f,.43f,.44f),Glyph.Check,Ink);
                    Hit(cell,81+i,()=>ToggleObservation(day));
                }
                Option(Area(book,.23f,.793f,.54f,.15f),2,Local("To the garden"),true,StreetProgress>=3?FreeGarden:ContinueStory,arabic);
                return;
            }
            void OverlayHit(Rect rect,int target,System.Action action)
                =>overlayTargets.Add(new HitArea{Rect=rect,Target=target,Action=action});
            void Speaker(Rect panel,bool lesson=false)
            {
                if(dayCue==null) return;
                float d=.102f*bounds.height;
                var center=lesson?new Vector2(panel.center.x,panel.yMax+.66f*d):
                    new Vector2(panel.xMax+.66f*d,panel.center.y);
                var box=Around(center,d);
                Tile(box,Ivory,.056f);
                if(!menuArt) menuArt=Resources.Load<Texture2D>("Menu");
                var icon=Node("Listen",Inset(box,d*.15f));
                var raw=icon.gameObject.AddComponent<RawImage>();
                raw.texture=menuArt;
                raw.uvRect=new Rect(0,0,.25f,1f/3);
                raw.raycastTarget=false;
                icon.gameObject.SetActive(true);
                OverlayHit(box,986,ReplayDayVoice);
            }
            if(weeksCue)
            {
                var note=Area(bounds,.096f,.023f,.808f,.118f);
                Tile(note,Panel,.034f);
                Speaker(note);
                Caption(Inset(note,.013f*h),Local("WeeksTogether"),.042f,Ivory,arabic);
                return;
            }
            if(dayPanel!=DayPanel.None)
            {
                bool chat=dayPanel is DayPanel.Saeed or DayPanel.Omar;
                bool order=dayPanel==DayPanel.Order;
                bool wet=dayPanel==DayPanel.Water;
                bool seeds=dayPanel==DayPanel.Seeds;
                var card=Area(bounds,.118f,chat?.712f:order?.505f:wet?.603f:.536f,.764f,chat?.263f:order?.452f:wet?.373f:.42f);
                Tile(card,Panel,.046f);
                string chapter=chat?(dayPanel==DayPanel.Saeed?"SaeedName":"Omar"):
                    dayPanel==DayPanel.Drain?"FenceTitle":"FirstSprout";
                Caption(Area(card,.03f,.028f,.94f,.171f),Local(chapter),.042f,Mint,arabic);
                Caption(Area(card,.03f,.199f,.94f,.237f),Local(DayLine),.055f,Ivory,arabic);
                Speaker(card);
                if(wet)
                {
                    for(int k=0;k<3;k++)
                    {
                        int slot=arabic?2-k:k;
                        var bar=Area(card,.178f+.22f*slot,.470f,.204f,.073f);
                        Tile(bar,k<dayIndex?(dayIndex==3?ColorOf("E39363"):dayIndex==2?Mint:Sand):Edge,.014f);
                    }
                }
                int cells=chat || wet && dayIndex==3?1:order?4:2;
                for(int j=0;j<cells;j++)
                {
                    int id=order?OrderSlots[j]:j;
                    int slot=arabic?cells-1-j:j;
                    string key=chat?"Next":order?OrderKeys[id]:seeds?SeedKeys[id]:
                        wet?(dayIndex==3?"LetDrain":id==0?"PourLittle":"StopPouring"):id==0?"LeaveWater":"CallGedo";
                    bool done=seeds?(sownMask & (1<<id))!=0:order && id<dayIndex;
                    bool hint=order?id==dayIndex:!seeds && (wet?dayIndex==2?id==1:id==0:id==1);
                    bool selected=order?hint && (orderHint || dayRetry):
                        chat || (hint && (confirmedGrade<=2 || dayRetry || dayIndex==3));
                    float width=cells==1?.38f:cells==2?.378f:.228f;
                    var box=Area(card,.5f+(slot-cells*.5f)*(width+.016f)+.008f,
                        order?.48f:wet?.609f:.51f,width,order?.451f:wet?.318f:.397f);
                    Tile(box,done?Mint:selected?Sand:ColorOf("2A615B"),.023f);
                    var ink=selected || done?Ink:Ivory;
                    if(order)
                    {
                        var icon=Area(box,.25f,.053f,.50f,.48f);
                        if(done) Mark(icon,Glyph.Check,Ink);
                        else if(id==0) ToolImage(icon,Tool.Trowel);
                        else
                        {
                            var t=Node("Planting step",icon);
                            var pict=t.gameObject.AddComponent<PlantStepIcon>();
                            pict.raycastTarget=false;
                            pict.step=id;
                            t.gameObject.SetActive(true);
                        }
                    }
                    if(seeds && done) Mark(Area(box,.04f,.21f,.15f,.58f),Glyph.Check,Ink);
                    Caption(order?Area(box,.018f,.53f,.964f,.43f):Area(box,.04f,.04f,.92f,.92f),
                        Local(key),order?.041f:.048f,ink,arabic);
                    if(!done) OverlayHit(box,1100+id,()=>AnswerDay(id));
                }
                return;
            }
            void MapButton(Rect rect,int target,string title,Glyph glyph,bool hot,System.Action action)
            {
                var color=hot?Ink:Ivory;
                Tile(rect,hot?Sand:Glass,.034f);
                Mark(Area(rect,arabic?.807f:.035f,.20f,.158f,.60f),glyph,hot?Ink:Mint);
                Caption(Area(rect,arabic?.04f:.223f,.04f,.737f,.92f),title,.046f,color,arabic);
                if(action!=null) OverlayHit(rect,target,action);
            }
            if(drawRadar)
            {
                radarLevel=level;
                float margin=.006f*bounds.height;
                Tile(radar,Ink,.021f);
                float bar=.047f*bounds.height;
                var chart=Inset(radar,margin);
                chart.yMin=radar.y+bar;
                Tile(chart,ColorOf("174341"),.012f);
                var layer=Node("Live minimap",chart);
                radarGraphic=layer.gameObject.AddComponent<StreetRadar>();
                radarGraphic.owner=this;
                radarGraphic.floorIndex=level;
                radarGraphic.chart=chart;
                radarGraphic.raycastTarget=false;
                layer.gameObject.SetActive(true);
                var ribbon=new Rect(radar.x,radar.y,radar.width,bar);
                Caption(Area(ribbon,.03f,0,.70f,1),Local(level==1?"Upstairs":level==0?"Ground floor":"Outside"),.034f,Mint,arabic);
                Caption(Area(ribbon,.76f,0,.21f,1),Local("North"),.033f,Ivory,arabic);
            }
            if(focus.label!=null || (guide && Guide!=1) || (banner && Guide==7))
            {
                guideUnit=unit;
                guideRadar=radar;
                guideRoot=Node("Guide pointer",default);
                parent=guideRoot;
                for(int i=0;i<6;i++)
                {
                    var line=guideLines[i]=Node("Stroke",default);
                    line.pivot=Vector2.one*.5f;
                    var image=line.gameObject.AddComponent<Image>();
                    image.raycastTarget=false;
                    image.color=i<3?Ink:Sand;
                    line.gameObject.SetActive(true);
                }
                if(focus.label!=null || Introducing || Guide==4)
                {
                    Rect box=new(0,0,bounds.height*(Introducing?.292f:.33f),bounds.height*.084f);
                    guideBadge=Node("Guide name",box);
                    parent=guideBadge;
                    Tile(box,Sand,.021f);
                    Tile(Inset(box,.004f*bounds.height),Panel,.018f);
                    Caption(Inset(box,.007f*bounds.height),focus.label!=null?Local(focus.label):Introducing?Local(FamilyNames[Guide-8]):Local("Door"),.052f,Ivory,arabic);
                    guideBadge.gameObject.SetActive(true);
                }
                parent=profileLayer;
            }
            if(demo!=null)
            {
                bool result=demo.Result && !demo.Recapping;
                int index=demo.ShotIndex;
                var title=Area(bounds,.218f,.016f,.564f,.146f);
                Tile(title,Panel,.033f);
                Speaker(title,true);
                float size=.085f*bounds.height;
                var number=Around(Area(title,arabic?.91f:.09f,.39f,0,0).center,size);
                Tile(number,result?Mint:Sand,.06f);
                if(result) Mark(Inset(number,.19f*size),Glyph.Check,Ink);
                else Caption(number,Numbers[index],.060f,Ink,false);
                Caption(Area(title,arabic?.026f:.176f,.02f,.798f,.72f),Local(demo.Current.label),.055f,Ivory,arabic);
                float slot=.9f/demo.Count;
                for(int i=0;i<demo.Count;i++)
                {
                    int column=arabic?demo.Count-1-i:i;
                    var bar=Area(title,.05f+slot*(column+.04f),.784f,slot*.92f,.091f);
                    Tile(bar,i<index?Mint:Edge,0);
                    if(i!=index) continue;
                    var fill=Node("Lesson progress",bar);
                    lessonProgress=fill.gameObject.AddComponent<Image>();
                    lessonProgress.sprite=profileTile;
                    lessonProgress.color=Sand;
                    lessonProgress.raycastTarget=false;
                    lessonProgress.type=Image.Type.Filled;
                    lessonProgress.fillMethod=Image.FillMethod.Horizontal;
                    lessonProgress.fillOrigin=arabic?1:0;
                    lessonProgress.fillAmount=demo.MotionTime;
                    fill.gameObject.SetActive(true);
                }
                if(demo.Recapping || demo.Current.motion==Clip.Mornings)
                {
                    var tag=Area(bounds,arabic?.81f:.02f,.035f,.17f,.097f);
                    Tile(tag,Panel,.024f);
                    Caption(tag,Local(demo.Recapping?"Review":lessonState.secondDay?"Day 2":"Day 1"),.045f,Mint,arabic);
                }
                void Control(float x,float width,int id,string key,Glyph glyph,System.Action click)
                {
                    var box=Area(bounds,arabic?1-x-width:x,.834f,width,.144f);
                    bool hot=id==822 && click!=null;
                    Tile(box,hot?Sand:Panel,.04f);
                    var color=hot?Ink:click==null?new Color(.68f,.76f,.72f):Ivory;
                    Mark(Area(box,arabic?.744f:.054f,.265f,.202f,.47f),glyph,color,
                        arabic && (glyph==Glyph.Next || glyph==Glyph.Back));
                    Caption(Area(box,arabic?.03f:.268f,.07f,.702f,.86f),Local(key),.046f,color,arabic);
                    if(click!=null) OverlayHit(box,id,click);
                }
                if(demo.Index>0) Control(.027f,.218f,820,"Previous",Glyph.Back,()=>LessonInput(-1));
                Control(.26f,.205f,821,"Replay",Glyph.Replay,()=>LessonInput(0));
                if(demo.Phase<1) Control(.48f,.20f,823,demo.Paused?"Resume":"Pause",demo.Paused?Glyph.Play:Glyph.Pause,demo.TogglePause);
                if(demo.CanReview) Control(.48f,.20f,824,"Review",Glyph.Replay,ReviewLesson);
                Control(.695f,.278f,822,result?"Start Task":"Next",result?Glyph.Play:Glyph.Next,
                    demo.Phase>=1?()=>LessonInput(1):null);
                return;
            }
            if(guide)
            {
                if(!Introducing)
                {
                    var badge=Area(bounds,.32f,.022f,.36f,.107f);
                    Tile(badge,Panel,.028f);
                    if(Guide!=1 && dayKey!="HamzaReply") Speaker(badge);
                    Caption(Area(badge,.035f,0,.93f,1),Local(GuideNames[Guide]),.057f,Ivory,arabic);
                }
                if(Guide==1)
                {
                    var letter=Area(bounds,.27f,.815f,.51f,.141f);
                    Tile(letter,Panel,.034f);
                    Speaker(letter);
                    Caption(Area(letter,arabic?.02f:.18f,.02f,.80f,.96f),dayCue??Local("Who will get this envelope?"),.049f,Ivory,arabic);
                }
                if(Guide==2)
                {
                    if(dayKey=="HamzaReply")
                    {
                        var reply=Area(bounds,.157f,.795f,.686f,.151f);
                        Tile(reply,Panel,.031f);
                        Caption(Area(reply,.03f,.02f,.94f,.96f),dayCue,.047f,Ivory,arabic);
                        Speaker(reply);
                    }
                    var bag=GuideBag(bounds);
                    Tile(bag,Sand,.08f);
                    Mark(Inset(bag,bag.width*.22f),Glyph.Bag,Ink);
                    OverlayHit(bag,3,OpenInventory);
                }
                if(Guide>=4)
                {
                    var next=Area(bounds,.73f,.805f,.24f,.148f);
                    Tile(next,Sand,.041f);
                    Caption(Area(next,arabic?.21f:.04f,.05f,.75f,.90f),Local("Next"),.057f,Ink,arabic);
                    Mark(Area(next,arabic?.055f:.775f,.25f,.17f,.50f),Glyph.Back,Ink,!arabic);
                    OverlayHit(next,883,ForwardGuide);
                }
                return;
            }
            if(banner)
            {
                if(Needed!=Tool.Hand && Needed!=tool)
                    MapButton(Area(bounds,.346f,.835f,.308f,.145f),7,Local("Open the bag"),Glyph.Bag,true,OpenInventory);
                var title=bannerRect;
                Speaker(title);
                Tile(title,Panel,.024f);
                var cue=Area(title,arabic?.82f:.014f,.20f,.163f,.60f);
                if(Needed==Tool.Hand) Mark(cue,WaterChoice?Glyph.Duo:Glyph.Map,Sand);
                else ToolImage(cue,Needed);
                var words=Area(title,arabic?.02f:.18f,.01f,.80f,.98f);
                string heading=DayOneDone?Local("DayOneDone"):story.Restored?story.delivered+" / 4":
                    Step is TaskId.Pickup or TaskId.Sort?story.Deposits+" / "+story.LitterCount:dayCue!=null && Step>=TaskId.PlantKit?Local("FirstSprout"):Local("Mission 01");
                if(bounds.height>=340)
                    Caption(Area(words,0,.012f,1,.39f),heading,.037f,Mint,arabic);
                Caption(bounds.height<340?words:Area(words,0,.38f,1,.60f),dayCue??Local(missionState.goal),.052f,Ivory,arabic);
                float hh=bounds.height;
                var score=new Rect(bounds.xMax-.161f*hh,bounds.y+.125f*hh,.161f*hh,.063f*hh);
                Tile(score,Panel,.018f);
                Mark(Area(score,.06f,.145f,.286f,.71f),Glyph.Leaf,Sand);
                Caption(Area(score,.354f,0,.56f,1),story.Points.ToString(),.040f,Ivory,false);
                return;
            }
            if(MapControls)
            {
                // Tint the map before its controls.
                if(district) Tile(Full,new Color(.97f,.89f,.72f,.22f),0);
                stationUnit=unit;
                var links=Node("Station routes",bounds);
                stationLinks=links.gameObject.AddComponent<StreetRadar>();
                stationLinks.owner=this;
                stationLinks.chart=bounds;
                stationLinks.stationMap=true;
                stationLinks.raycastTarget=false;
                links.gameObject.SetActive(true);
                float pinSize=bounds.height*.099f;
                for(int i=0;i<stationLabels.Length;i++)
                {
                    var group=Node("Station "+Numbers[i],new Rect(0,0,0,0));
                    stationLabels[i]=group;
                    parent=group;
                    bool done=i<StationProgress,available=i<=StationProgress;
                    Caption(Around(Vector2.zero,pinSize),Numbers[i],.060f,
                        available || i==selectedStage?Ink:Ivory,false);
                    if(done || !available)
                        Mark(Around(Vector2.one*(pinSize*.34f),pinSize*.302f),done?Glyph.Check:Glyph.Lock,done?Mint:Ivory);
                    parent=profileLayer;
                }
                float d=bounds.height*(district?.122f:.109f);
                void Control(Rect box,int id,Glyph glyph,System.Action action)
                {
                    Tile(box,Panel,.08f);
                    Mark(Inset(box,d*.225f),glyph,Ivory,glyph==Glyph.Back && arabic);
                    OverlayHit(box,id,action);
                }
                Control(new Rect(bounds.x,bounds.y,d,d),1,Glyph.Back,Home);
                Control(new Rect(bounds.xMax-d,bounds.y,d,d),2,Glyph.Plus,ZoomIn);
                Control(new Rect(bounds.xMax-d,bounds.y+d*1.12f,d,d),3,Glyph.Minus,ZoomOut);
                if(!district)
                {
                    // Keep the map oriented north-up in both languages.
                    var center=new Rect(bounds.xMax-d,bounds.yMax-d,d,d);
                    Tile(center,Panel,.08f);
                    Tile(Inset(center,d*.24f),Mint,.06f);
                    Tile(Inset(center,d*.295f),Ink,.06f);
                    Tile(Inset(center,d*.413f),Sand,.06f);
                    OverlayHit(center,4,Recenter);
                    MapButton(Area(bounds,.01f,.866f,.25f,.122f),8,Local("All 12 stops"),Glyph.Map,false,ToggleDistrict);
                    bool review=story.pendingReview!=0 && selectedStage==0;
                    bool allowed=review || CanEnterStation;
                    MapButton(Area(bounds,.277f,.866f,.446f,.122f),5,Local(review?"What if?":LevelNames[selectedStage]),
                        allowed?Glyph.Play:Glyph.Lock,allowed,allowed?MapAction:ToggleDistrict);
                }
                else
                {
                    if(mapZoom>1) Control(new Rect(bounds.xMax-d,bounds.y+d*2.24f,d,d),4,Glyph.Map,ResetMap);
                    Tile(Area(bounds,0,.849f,1,.151f),Panel,.024f);
                    Caption(Place(.012f,.861f,.211f,.066f),Local("MAADI"),.051f,Ivory,arabic);
                    Caption(Place(.012f,.924f,.211f,.06f),StationProgress+" / 12",.041f,Mint,false);
                    Caption(Place(.231f,.865f,.483f,.12f),Local(LevelNames[selectedStage]),.051f,Ivory,arabic);
                    var action=Place(.736f,.863f,.249f,.122f);
                    if(CanEnterStation)
                        MapButton(action,5,Local(selectedStage>=3 || selectedStage==2 && StreetProgress>=3?"Continue":"View"),Glyph.Map,true,MapAction);
                    else
                    {
                        bool done=selectedStage<StationProgress;
                        MapButton(action,5,Local(done?"Complete":"Locked"),done?Glyph.Check:Glyph.Lock,false,null);
                    }
                }
                return;
            }
            if(NewMenu)
            {
                menuUnit=unit;
                if(!menuArt) menuArt=Resources.Load<Texture2D>("Menu");
                var frame=Node("Menu "+menu,Full);
                frame.anchorMin=Vector2.zero;
                frame.anchorMax=Vector2.one;
                frame.pivot=Vector2.one*.5f;
                frame.sizeDelta=frame.anchoredPosition=Vector2.zero;
                menuGroup=frame.gameObject.AddComponent<CanvasGroup>();
                frame.gameObject.SetActive(true);
                parent=frame;
                float u=bounds.height/680;
                var ceramic=ColorOf("FCF7EC");
                var border=ColorOf("DFCEB0");
                var teal=ColorOf("2E7D7B");
                var shadow=new Color(.043f,.133f,.145f,.18f);
                Rect Center(float x,float y,float width,float height)=>new(
                    bounds.x+x*bounds.width-width*u/2,bounds.y+y*bounds.height-height*u/2,width*u,height*u);
                void Art(Rect box,int slot)
                {
                    var art=Node("Illustration",Around(box.center,Mathf.Min(box.width,box.height)));
                    var raw=art.gameObject.AddComponent<RawImage>();
                    raw.texture=menuArt;
                    raw.uvRect=new Rect(slot%4*.25f,(2-slot/4)/3f,.25f,1f/3);
                    raw.raycastTarget=false;
                    if(slot==9 && menu==MenuStep.Title)
                    {
                        var edgeLine=art.gameObject.AddComponent<UnityEngine.UI.Outline>();
                        edgeLine.effectColor=Ivory;
                        edgeLine.effectDistance=new Vector2(2.5f,-2.5f);
                    }
                    art.gameObject.SetActive(true);
                }
                void Raised(Rect r,Color fill,Color line,float radius,bool gold=false)
                {
                    float rounding=radius*u/h;
                    Tile(Shift(r,6*u),shadow,rounding);
                    Tile(Shift(r,gold?4*u:2*u),gold?ColorOf("B67D15"):border,rounding);
                    Tile(r,line,rounding);
                    Tile(Inset(r,2*u),Color.white,rounding);
                    var inner=Inset(r,2*u);
                    inner.yMin+=1.5f*u;
                    Tile(inner,fill,rounding);
                    if(gold) Tile(Area(inner,.09f,.065f,.82f,.32f),new Color(1,.89f,.61f,.21f),.018f);
                }
                RectTransform ControlRoot(Rect r,int id,System.Action action,float delay=-1)
                {
                    if(action!=null) Hit(r,id,action);
                    var target=Node("Tap "+id,r);
                    target.pivot=Vector2.one*.5f;
                    target.anchoredPosition=new Vector2(r.center.x,-r.center.y)/unit;
                    var opacity=target.gameObject.AddComponent<CanvasGroup>();
                    controls.Add(new MenuControl{root=target,opacity=opacity,position=target.anchoredPosition,
                        id=id,delay=delay,from=1,pressStart=-1});
                    target.gameObject.SetActive(true);
                    parent=target;
                    origin=r.position;
                    return target;
                }
                void EndControl() { parent=frame; origin=Vector2.zero; }
                void Primary(Rect r,int id,string text,System.Action action,bool play=false)
                {
                    ControlRoot(r,id,action);
                    bool ready=action!=null;
                    Raised(r,ready?Sand:ColorOf("D8D3C8"),ready?ColorOf("FFE4A1"):border,34,ready);
                    if(play) Art(Area(r,.75f,.31f,.15f,.38f),10);
                    else if(id==970) Mark(Area(r,arabic?.79f:.1f,.32f,.12f,.36f),Glyph.Back,Ink,arabic);
                    else Mark(Area(r,arabic?.1f:.79f,.32f,.12f,.36f),Glyph.Back,Ink,!arabic);
                    Caption(Area(r,play || (id==970?arabic:!arabic)?.065f:.21f,0,.725f,1),text,.046f,ready?Ink:ColorOf("466164"),arabic);
                    EndControl();
                }
                bool rightCorner=menu==MenuStep.Hub?!arabic:arabic;
                var corner=Area(bounds,rightCorner?.992f:.008f,.01f,0,0).center;
                float edge=rightCorner?-1:1;
                var gear=Around(corner+new Vector2(edge*31*u,31*u),60*u);
                if(menu is MenuStep.Title or MenuStep.Hub)
                {
                    ControlRoot(gear,2,()=>{ settingsReturn=menu; SetMenu(MenuStep.Settings); });
                    Raised(gear,ceramic,border,31);
                    Art(Inset(gear,11*u),7);
                    EndControl();
                    if(menu==MenuStep.Title)
                    {
                        var brand=Center(.237f,.418f,325,158);
                        // Shared TMP material keeps the outline in the normal UI
                        // batch even when the build strips SDF outline variants.
                        void Emblem(Rect area,string key,float scale,bool small)
                        {
                            string text=Local(key);
                            float radius=(small?2.6f:5f)*u;
                            Color dark=ColorOf("103F37");
                            void Ring(float spread,float drop,Color tone)
                            {
                                for(int i=0;i<8;i++)
                                {
                                    float a=i*Mathf.PI*.25f;
                                    Rect layer=area;
                                    layer.position+=new Vector2(spread*Mathf.Cos(a),drop+spread*Mathf.Sin(a));
                                    Caption(layer,text,scale,tone,arabic);
                                }
                            }
                            if(small)
                            {
                                // Feather the edges without dimming the whole courtyard.
                                for(int band=0;band<6;band++)
                                {
                                    float f=.06f*band;
                                    Tile(Area(area,.13f-f*.27f,.08f-f*.55f,.74f+f*.54f,.84f+f*1.1f),
                                        new Color(.028f,.132f,.104f,.135f),.034f);
                                }
                            }
                            Ring(radius*1.44f,radius*1.25f,new Color(.04f,.105f,.08f,.125f));
                            Ring(radius,0,small?dark:Ivory);
                            Caption(area,text,scale,small?ColorOf("FFECB1"):dark,arabic);
                        }
                        Emblem(Area(brand,-.015f,.065f,1.03f,.69f),"Wordmark",arabic?.171f:.146f,false);
                        Emblem(Area(brand,.01f,.775f,.98f,.23f),"StreetTag",.044f,true);
                        Art(Center(.237f,.273f,104,104),9);
                        Primary(Center(.237f,.632f,236,64),990,Local("Play"),()=>
                        {
                            settingsReturn=MenuStep.Title;
                            SetMenu(profileRequired?MenuStep.Language:MenuStep.Hub);
                        },true);
                        return;
                    }
                    var badge=Around(new Vector2(bounds.center.x*2-gear.center.x-edge*48*u,gear.center.y),54*u);
                    badge.xMin-=48*u; badge.xMax+=48*u;
                    Raised(badge,ceramic,border,28);
                    Art(Area(badge,.03f,.06f,.31f,.88f),9);
                    Caption(Area(badge,.32f,.02f,.62f,.96f),Local("Wordmark"),.046f,Ink,arabic);
                    Primary(Center(.5f,.93f,252,62),3,Local("ContinuePlay"),OpenCategory,true);
                    if(showingRestore || showDecisionRecovery)
                    {
                        var note=Center(.5f,.075f,390,54);
                        Tile(note,Glass,.055f);
                        Caption(note,Local(showDecisionRecovery?"Interrupted. Tap Continue":"restored"),.034f,Ivory,arabic,true);
                    }
                    for(int i=0;i<3;i++)
                    {
                        int index=i;
                        var r=Center(.5f,.5f,i==2?185:134,54);
                        pins[i]=ControlRoot(r,991+i,()=>SelectPage(PinPages[index]));
                        pins[i].gameObject.AddComponent<Canvas>();
                        var dot=Around(new Vector2(r.center.x,r.yMax+18*u),19*u);
                        var ring=Node("Pin halo",Around(dot.center,35*u));
                        ring.pivot=Vector2.one*.5f;
                        ring.anchoredPosition=new Vector2(r.width*.5f,-r.height-18*u)/unit;
                        var image=ring.gameObject.AddComponent<Image>();
                        image.sprite=profileTile;
                        image.color=Sand;
                        image.raycastTarget=false;
                        ring.gameObject.AddComponent<CanvasGroup>();
                        ring.gameObject.SetActive(true);
                        halos[i]=ring;
                        Tile(dot,ceramic,.024f);
                        Tile(Inset(dot,4*u),Sand,.022f);
                        Raised(r,ceramic,border,29);
                        Mark(Area(r,arabic?.72f:.064f,.25f,.215f,.50f),PageIcons[(int)PinPages[i]],teal);
                        string tag=i==0?Local("Map"):i==1?Local("BagPin"):Local("Stamps")+"  "+StationProgress+"/12";
                        Caption(Area(r,arabic?.043f:.30f,.02f,.655f,.96f),tag,.034f,Ink,arabic);
                        EndControl();
                    }
                    return;
                }
                if(menu==MenuStep.Settings)
                {
                    Tile(Full,new Color(.051f,.141f,.149f,.48f),0);
                    var sheet=Center(.5f,.5f,744,396);
                    Raised(sheet,ceramic,border,30);
                    Caption(Area(sheet,.1f,.046f,.8f,.162f),Local("Settings"),.052f,Ink,arabic);
                    void Row(int slot,int id,string title,System.Action click,bool enabled=false)
                    {
                        var row=Area(sheet,.052f+((slot%2==1)!=arabic?.46f:0),.263f+slot/2*.225f,.435f,.18f);
                        ControlRoot(row,id,click);
                        Raised(row,enabled?teal:ColorOf("F2E8D4"),enabled?teal:border,18);
                        Caption(Area(row,.06f,0,.88f,1),Local(title),.038f,enabled?Ivory:Ink,arabic);
                        if(enabled) Art(Area(row,.01f,.28f,.11f,.44f),11);
                        EndControl();
                    }
                    Row(0,971,"LanguageGrade",()=>{ ChooseLanguage(); SetMenu(MenuStep.Language); });
                    Row(1,972,"ReduceMotion",()=>SaveOption(true),reduceMotion);
                    Row(2,973,"Battery",()=>SaveOption(false),batterySaver);
                    if(!profileRequired) Row(3,974,"Challenge",()=>{SetMenu(MenuStep.Hub); SelectPage(LobbyPage.Challenge);});
                    if(StreetProgress>=3 && !project.Visiting && !profileRequired)
                        Row(4,979,"Free garden",()=>{ SetMenu(MenuStep.Hub); FreeGarden(); });
                    var close=Area(sheet,arabic?.054f:.548f,.737f,.397f,.16f);
                    Primary(close,970,Local("Back"),LeaveMenu);
                    return;
                }
                var paper=Node("Linen",Full);
                var surface=paper.gameObject.AddComponent<RawImage>();
                surface.texture=PaperTexture();
                surface.raycastTarget=false;
                paper.gameObject.SetActive(true);
                ControlRoot(gear,970,LeaveMenu);
                Raised(gear,ceramic,border,31);
                Mark(Inset(gear,16*u),Glyph.Back,Ink,arabic);
                EndControl();
                if(menu==MenuStep.Language)
                {
                    SetupNarration();
                    var globe=Center(.5f,.224f,60,60);
                    Raised(globe,ColorOf("E0F2EE"),ceramic,22);
                    Mark(Inset(globe,14*u),Glyph.Language,teal);
                    for(int i=0;i<2;i++)
                    {
                        bool ar=i==1,active=ar==arabic;
                        var r=Center(.5f,.48f,282,206);
                        r.x+=(ar?1:-1)*156*u;
                        ControlRoot(r,961+i,()=>arabic=ar);
                        Raised(r,active?ColorOf("FFF5E6"):ceramic,active?Sand:border,24);
                        var seal=Around(Area(r,.5f,.337f,0,0).center,86*u);
                        if(ar) Art(seal,6);
                        else
                        {
                            Tile(Inset(seal,6*u),teal,.068f);
                            Caption(seal,"EN",.04f,Ivory,false);
                        }
                        Caption(Area(r,.06f,.535f,.88f,.365f),ar?"عربي":"English",.061f,Ink,ar);
                        if(active) Art(Area(r,.04f,.052f,.148f,.20f),11);
                        EndControl();
                    }
                    Primary(Center(.5f,.75f,200,60),975,Local("NextStep"),()=>SetMenu(MenuStep.Grade));
                    return;
                }
                var question=Center(.5f,.205f,436,68);
                Caption(Area(question,arabic?.17f:0,0,.83f,1),Local("Your grade"),.055f,Ink,arabic);
                var speaker=Around(Area(question,arabic?.08f:.92f,.5f,0,0).center,56*u);
                ControlRoot(speaker,976,()=>SpeakGrade(Local("Your grade")));
                Raised(speaker,ceramic,border,28);
                Art(Inset(speaker,12*u),8);
                EndControl();
                float span=Mathf.Min(bounds.width-28*u,1140*u);
                float width=(span-5*14*u)/6;
                for(int i=0;i<6;i++)
                {
                    int grade=i+1;
                    bool active=grade==pendingGrade;
                    var r=new Rect(bounds.center.x-span/2+(arabic?5-i:i)*(width+14*u),
                        bounds.y+.325f*bounds.height,width,246*u);
                    string name=Local("Year"+grade);
                    ControlRoot(r,962+grade,()=>{pendingGrade=grade;if(grade<=2) SpeakGrade(name);},i*.04f);
                    Raised(r,active?ColorOf("E2F3EF"):ceramic,active?teal:border,21);
                    Art(Area(r,.09f,.066f,.82f,.43f),i);
                    if(grade<=2) Art(Around(Area(r,.165f,.104f,0,0).center,25*u),8);
                    if(active) Art(Around(Area(r,.841f,.106f,0,0).center,31*u),11);
                    Caption(Area(r,.04f,.51f,.92f,.294f),Numbers[i],.088f,active?teal:Ink,false);
                    Caption(Area(r,.055f,.786f,.89f,.16f),name,.033f,Ink,arabic,true);
                    EndControl();
                }
                Primary(Center(.5f,.823f,224,62),969,Local("StartGame"),pendingGrade>0?()=>
                {
                    menu=MenuStep.Hub;
                    ConfirmProfile();
                    SelectPage(LobbyPage.Play);
                }:null);
                return;
            }
            if(Dashboard || MapPreview)
            {
                if(MapPreview)
                {
                    var tag=Place(.017f,.022f,.304f,.105f);
                    Tile(tag,Glass,.027f);
                    Caption(tag,Local("@MAADI="+StationProgress+"/12"),.046f,Ivory,arabic);
                    MapButton(Place(.713f,.02f,.272f,.118f),4,Local("Open map"),Glyph.Map,true,OpenCategory);
                }
                else if(page==LobbyPage.Inventory) Kit(false);
                else
                {
                    var header=Place(.012f,.02f,.295f,.176f);
                    Tile(header,Glass,.032f);
                    Mark(Area(header,arabic?.77f:.045f,.12f,.18f,.46f),Glyph.Leaf,Mint);
                    Caption(Area(header,arabic?.04f:.23f,.028f,.73f,.55f),Local("brand"),.070f,Ivory,arabic);
                    Caption(Area(header,.046f,.59f,.908f,.325f),Local("@Day="+savedDay+"|@Points="+story.Points),.039f,Mint,arabic,true);
                    float side=.114f*bounds.height;
                    var globe=Around(new Vector2(arabic?bounds.x+.075f*bounds.height:bounds.xMax-.075f*bounds.height,
                        bounds.y+.095f*bounds.height),side);
                    Tile(globe,Glass,.065f);
                    Mark(Inset(globe,side*.19f),Glyph.Language,Ivory);
                    Hit(globe,2,()=>{SelectPage(LobbyPage.Play);settingsReturn=MenuStep.Hub;SetMenu(MenuStep.Settings);});
                    var panel=Place(.643f,.20f,.345f,.482f);
                    Tile(panel,Glass,.034f);
                    bool journey=StreetProgress>=3 && !project.Visiting;
                    LobbyContent(journey,out var title,out var detail,out var stat,out var action);
                    if(page!=LobbyPage.Challenge)
                    {
                        var steps=Place(.643f,.02f,.345f,.147f);
                        if(arabic) steps.xMin=globe.xMax+.02f*bounds.height;
                        else steps.xMax=globe.x-.02f*bounds.height;
                        Tile(steps,Glass,.032f);
                        Caption(Area(steps,.04f,.03f,.92f,.55f),Local("@Stops="+StationProgress+"/12"),.046f,Ivory,arabic);
                        for(int i=0;i<12;i++)
                        {
                            int slot=arabic?11-i:i;
                            Tile(Area(steps,.05f+.075f*slot,.67f,.061f,.121f),
                                i<StationProgress?Mint:i==StationProgress?Sand:ColorOf("53716B"),.011f);
                        }
                    }
                    string heading=Local(title);
                    if(!arabic && heading.Length>24)
                    {
                        int split=heading.IndexOf(' ',heading.Length/2-3);
                        if(split>0) heading=heading.Substring(0,split)+"\n"+heading.Substring(split+1);
                    }
                    Caption(Area(panel,.035f,.02f,.93f,.236f),heading,.055f,Ivory,arabic);
                    Caption(Area(panel,.045f,.265f,.91f,.181f),Local(detail),.044f,
                        showDecisionRecovery?Sand:Ivory,arabic,true);
                    Caption(Area(panel,.04f,.465f,.92f,.145f),Local(stat),.037f,Mint,arabic,true);
                    var play=Area(panel,.056f,.66f,.888f,.277f);
                    Tile(play,Sand,.036f);
                    Hit(play,3,OpenCategory);
                    Mark(Area(play,arabic?.804f:.046f,.22f,.15f,.56f),PageIcons[(int)page],Ink);
                    Caption(Area(play,arabic?.04f:.21f,.04f,.75f,.92f),Local(action),.064f,Ink,arabic);

                    if(showingRestore)
                    {
                        var note=Place(.014f,.26f,.355f,.118f);
                        Tile(note,Glass,.025f);
                        Caption(Inset(note,h*.012f),Local("restored"),.036f,Mint,arabic,true);
                    }
                }
                var back=Area(bounds,.377f,.862f,.246f,.103f);
                Tile(back,Glass,.065f);
                Mark(Area(back,arabic?.78f:.06f,.25f,.16f,.5f),Glyph.Back,Ivory,arabic);
                Caption(Area(back,.2f,0,.6f,1),Local("Back"),.042f,Ivory,arabic);
                void GoHome()=>SelectPage(LobbyPage.Play);
                if(MapPreview) OverlayHit(back,990,GoHome);
                else Hit(back,990,GoHome);
                return;
            }
        }
    }
}

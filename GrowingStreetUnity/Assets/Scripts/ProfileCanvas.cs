using static GrowingStreet.CourtyardArt;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RTLTMPro;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // Use the same screen-space targets and touch cancellation as gameplay.
        // Geometry and text are only rebuilt when a selection or the safe area changes.
        Transform profileLayer;
        Sprite profileTile;
        TMP_FontAsset profileKufi;
        Rect profileBounds;
        bool profileRTL,profileNew,profileUnavailable;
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
            !completionOpen && !projectOpen && (MapPreview || MapControls || MissionBanner || GuideCanvas || demonstration!=null);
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
            bool drawRadar=banner || (guide && Guide is 5 or 6);
            if((demo==null && !CanvasScreen && !map && !banner && !guide) || completionOpen || projectOpen)
            {
                if(profileLayer && profileLayer.gameObject.activeSelf)
                {
                    profileLayer.gameObject.SetActive(false);
                    buttons.Clear();
                }
                return;
            }
            if(profileUnavailable) return;
            var bounds=Layout;
            var bannerRect=Area(bounds,.339f,0,.421f,.142f);
            int level=-1;
            Rect radar=drawRadar?RadarBounds(bounds,bannerRect,false,out level):default;
            Tool selection=inLobby?inspected:bagChoice;
            var mapNow=map?(selectedStage,district,mapZoom>1,StationProgress,CanEnterStation,story.pendingReview):default;
            var missionNow=banner?(MissionGoal(),story.Points,story.Deposits,story.delivered,story.Restored,Needed,tool):default;
            if(profileLayer && profileLayer.gameObject.activeSelf && selection==canvasTool &&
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
                var latin=Resources.Load<Font>("Baloo2");
                var kufi=Resources.Load<Font>("Zar3aKufi");
                if(!latin || !kufi || !Shader.Find("TextMeshPro/Mobile/Distance Field"))
                {
                    profileUnavailable=true;
                    Debug.LogWarning("Profile fonts unavailable. Using legacy profile.");
                    return;
                }
                balooLatin=TMP_FontAsset.CreateFontAsset(latin);
                balooArabic=TMP_FontAsset.CreateFontAsset(Resources.Load<Font>("BalooBhaijaan2"));
                readex=TMP_FontAsset.CreateFontAsset(Resources.Load<Font>("ReadexPro"));
                profileKufi=TMP_FontAsset.CreateFontAsset(kufi);
                balooArabic.fallbackFontAssetTable=new System.Collections.Generic.List<TMP_FontAsset>{profileKufi};
                readex.fallbackFontAssetTable=new System.Collections.Generic.List<TMP_FontAsset>{profileKufi};
                var host=new GameObject("Profile Canvas",typeof(RectTransform),typeof(Canvas));
                profileLayer=host.transform;
                profileLayer.SetParent(transform,false);
                host.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
                var scaler=host.AddComponent<CanvasScaler>();
                scaler.referenceResolution=new Vector2(1920,1080);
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
            foreach(Transform child in profileLayer)
            {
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
            float unit=Mathf.Sqrt((Screen.width/1920f)*(Screen.height/1080f));
            profileBounds=bounds;
            profileRTL=arabic;
            profileNew=profileRequired;
            profileGrade=pendingGrade;
            buttons.Clear();
            float h=Mathf.Min(bounds.height*.86f,bounds.width/1.35f);
            float w=h*1.30f;
            Rect card=new(bounds.center.x-w/2,bounds.center.y-h/2,w,h);
            Rect BoxAt(float x,float y,float width,float height)=>Area(card,arabic?1-x-width:x,y,width,height);
            Transform parent=profileLayer;
            RectTransform Node(string name,Rect r)
            {
                var node=new GameObject(name,typeof(RectTransform));
                node.SetActive(false);
                var t=(RectTransform)node.transform;
                t.SetParent(parent,false);
                t.anchorMin=t.anchorMax=t.pivot=Vector2.up;
                t.anchoredPosition=new Vector2(r.x,-r.y)/unit;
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
                TextMeshProUGUI line=rtl?t.gameObject.AddComponent<RTLTextMeshPro>():t.gameObject.AddComponent<TextMeshProUGUI>();
                line.font=bodyText?readex:rtl?balooArabic:balooLatin;
                line.color=color;
                line.raycastTarget=false;
                line.alignment=TextAlignmentOptions.Center;
                line.fontSize=h*scale/unit;
                line.fontSizeMax=line.fontSize;
                line.fontSizeMin=line.fontSize*.60f;
                line.enableAutoSizing=true;
                if(!bodyText) line.fontStyle=FontStyles.Bold;
                line.textWrappingMode=TextWrappingModes.NoWrap;
                line.richText=false;
                if(line is RTLTextMeshPro right)
                {
                    right.Farsi=false;
                    right.PreserveNumbers=true;
                    right.text=value;
                    right.UpdateText();
                }
                else line.text=value;
                // Keep connected Arabic runs in one face if the display font
                // lacks presentation forms. Mixed glyph metrics break joins.
                if(rtl && !line.font.HasCharacters(line.text)) line.font=profileKufi;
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
                icon.texture=symbols;
                int n=(int)glyph;
                // Mirror the sampled glyph without moving the top-left anchored button artwork.
                float left=(n%4)*.25f+.002f;
                icon.uvRect=new Rect(flip?left+.246f:left,1-(n/4+1)*.25f+.002f,flip?-.246f:.246f,.246f);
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
                Tile(box,Panel,.058f);
                BackButton(CloseInventory);
                Caption(Area(box,.13f,.012f,.74f,.164f),Local("Backpack"),.075f,Ivory,arabic);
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
                    Caption(Area(box,.04f,.768f,.92f,.16f),Local(help),.051f,Mint,arabic);
                    return;
                }
                Caption(Area(box,.04f,.567f,.92f,.09f),Local(Uses[(int)bagChoice]),.047f,Ivory,arabic);
                Caption(Area(box,.04f,.669f,.92f,.086f),Local("@Seeds="+seeds+"|@Water left="+water+"/3|@Picked="+harvest),.04f,Mint,arabic,true);
                Option(Area(box,.29f,.787f,.42f,.156f),2,Local("Equip"),true,EquipFromBag,arabic);
            }
            if(ChoiceScreen)
            {
                Tile(Full,new Color(0,.045f,.056f,.72f),0);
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
                    var row=comparingNow?Place(.052f+.458f*i,.189f,.438f,.55f):
                        Area(bounds,.057f,.182f+i*.304f,.886f,.275f);
                    Rect InRow(float x,float y,float w0,float h0)=>Area(row,arabic?1-x-w0:x,y,w0,h0);
                    Tile(row,selected?Sand:Panel,.032f);
                    Rect picture=comparingNow?InRow(.026f,.044f,.948f,.696f):InRow(.016f,.065f,.273f,.87f);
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
                    else Mark(Around(picture.center,picture.height*.54f),symbol,selected?Ink:Ivory);
                    var disc=Around(InRow(.057f,comparingNow?.121f:.228f,0,0).center,bounds.height*.091f);
                    if(comparingNow)
                    {
                        Tile(disc,service?Mint:Sand,.06f);
                        if(service) Mark(Inset(disc,.16f*disc.width),Glyph.Check,Ink);
                        else Caption(disc,"X",.067f,Ink,false);
                        Caption(InRow(.026f,.758f,.948f,.195f),Local(OutcomeCaption(decision,service)),.054f,Ivory,arabic);
                    }
                    else
                    {
                        if(StillReady(i))
                        {
                            Tile(disc,Panel,.06f);
                            Mark(Inset(disc,.17f*disc.width),symbol,Ivory);
                        }
                        Caption(InRow(.303f,.11f,selected?.328f:.66f,.78f),Local(Options[decision*2+i]),.052f,
                            selected?Ink:Ivory,arabic);
                        if(selected) Prediction(InRow(.648f,.055f,.337f,.89f),service);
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
                Tile(board,Panel,.055f);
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
                Scrap(Around(Area(board,arabic?.705f:.295f,.164f,0,0).center,h*.156f),sortState.item);
                Caption(Area(board,arabic?.165f:.355f,.04f,.48f,.24f),Local(ScrapNames[sortState.item]),.067f,Ivory,arabic);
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
                    .050f,sortState.wrong?Sand:Mint,arabic);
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
                Tile(book,Panel,.052f);
                BackButton(Home);
                Caption(Area(book,.04f,.014f,.92f,.101f),Local(LevelNames[CurrentStation]),.056f,Ivory,arabic);
                Caption(Area(book,.05f,.117f,.90f,.074f),Local("@Day="+savedDay+"|@Stops="+StationProgress+"/12"),.04f,Mint,arabic,true);
                for(int i=0;i<3;i++)
                {
                    var cell=Area(book,.047f+(arabic?2-i:i)*.308f,.207f,.29f,.21f);
                    Tile(cell,ColorOf("28514C"),.025f);
                    var icon=Area(cell,.07f,.04f,.86f,.52f);
                    if(i==0) ToolImage(icon,Tool.Seed);
                    else Mark(icon,i==1?Glyph.Basket:Glyph.Leaf,i==1?Sand:Mint);
                    var value=i==0?"@Seeds="+savedSeeds:i==1?"@Picked="+savedHarvest:"@Herbs="+Mathf.Min(3,savedHarvest)+"/3";
                    Caption(Area(cell,.04f,.57f,.92f,.38f),Local(value),.045f,Ivory,arabic);
                }
                var result=Area(book,.04f,.425f,.92f,.088f);
                bool both=story.NurseryResults && story.StreetResults;
                if(story.NurseryResults)
                    Caption(both?Area(result,arabic?.51f:0,0,.49f,1):result,Local("Recycled notebooks and pots at the nursery"),.037f,Ivory,arabic,true);
                if(story.StreetResults)
                    Caption(both?Area(result,arabic?0:.51f,0,.49f,1):result,Local("Clear drain. Tank collected safely."),.037f,Ivory,arabic,true);
                if(!story.NurseryResults && !story.StreetResults)
                    Caption(result,Local(savedHarvest<3?"Every harvest adds a pot to the herb shelf.":"Your herb shelf is full!"),.043f,Ivory,arabic,true);
                Caption(Area(book,.04f,.515f,.92f,.09f),Local("Check a plant each day"),.046f,Mint,arabic);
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
                    Caption(Area(badge,.035f,0,.93f,1),Local(GuideNames[Guide]),.057f,Ivory,arabic);
                }
                if(Guide==1)
                {
                    var letter=Area(bounds,.27f,.815f,.51f,.141f);
                    Tile(letter,Panel,.034f);
                    Caption(Area(letter,arabic?.02f:.18f,.02f,.80f,.96f),Local("Who will get this envelope?"),.049f,Ivory,arabic);
                }
                if(Guide==2)
                {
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
                Tile(title,Panel,.024f);
                var cue=Area(title,arabic?.82f:.014f,.20f,.163f,.60f);
                if(Needed==Tool.Hand) Mark(cue,WaterChoice?Glyph.Duo:Glyph.Map,Sand);
                else ToolImage(cue,Needed);
                var words=Area(title,arabic?.02f:.18f,.01f,.80f,.98f);
                string heading=story.Restored?story.delivered+" / 4":
                    Step is TaskId.Pickup or TaskId.Sort?story.Deposits+" / 6":Local("Mission 01");
                if(bounds.height>=340)
                    Caption(Area(words,0,.012f,1,.39f),heading,.037f,Mint,arabic);
                Caption(bounds.height<340?words:Area(words,0,.38f,1,.60f),Local(missionState.goal),.052f,Ivory,arabic);
                float hh=bounds.height;
                var score=new Rect(bounds.xMax-.161f*hh,bounds.y+.125f*hh,.161f*hh,.063f*hh);
                Tile(score,Panel,.018f);
                Mark(Area(score,.06f,.145f,.286f,.71f),Glyph.Leaf,Sand);
                Caption(Area(score,.354f,0,.56f,1),story.Points.ToString(),.040f,Ivory,false);
                return;
            }
            if(MapControls)
            {
                // IMGUI draws over ScreenSpaceOverlay. Tint the map before its controls.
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
                    Hit(globe,2,ChooseLanguage);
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
                    if(page==LobbyPage.Play && journey)
                        Option(Place(.66f,.696f,.31f,.115f),979,Local("Free garden"),false,FreeGarden,arabic);
                    if(showingRestore)
                    {
                        var note=Place(.014f,.26f,.355f,.118f);
                        Tile(note,Glass,.025f);
                        Caption(Inset(note,h*.012f),Local("restored"),.036f,Mint,arabic,true);
                    }
                }
                var strip=CardStrip(bounds);
                for(int i=0;i<PageNames.Length;i++)
                {
                    var slot=LobbyCard(strip,i);
                    bool active=i==(int)page;
                    Tile(slot,active?Pine:Glass,.026f);
                    bool wide=slot.width>bounds.height*.29f;
                    Mark(wide?Area(slot,arabic?.69f:.05f,.27f,.26f,.46f):Area(slot,.31f,.06f,.38f,.36f),
                        PageIcons[i],active?Sand:Ivory);
                    Caption(wide?Area(slot,arabic?.03f:.318f,.12f,.65f,.72f):Area(slot,.05f,.43f,.90f,.47f),
                        Local(PageNames[i]),.044f,Ivory,arabic);
                    if(active) Tile(Area(slot,.24f,.925f,.52f,.036f),Mint,.004f);
                }
                for(int i=0;i<2;i++)
                {
                    int delta=(i==0)!=arabic?StreetNavigation.Cards-1:1;
                    var arrow=Around(new Vector2(bounds.x+bounds.width*(i==0?.038f:.962f),strip.center.y),
                        Mathf.Min(bounds.height*.126f,bounds.width*.074f));
                    Tile(arrow,Glass,.065f);
                    Mark(Inset(arrow,arrow.width*.21f),Glyph.Back,Ivory,i==1);
                    void MovePage()=>SelectPage((LobbyPage)(((int)page+delta)%StreetNavigation.Cards));
                    if(MapPreview) OverlayHit(arrow,10+i,MovePage);
                    else Hit(arrow,10+i,MovePage);
                }
#if DEVELOPMENT_BUILD && UNITY_ANDROID && !UNITY_EDITOR
                if(inspect==Inspection.Off && page==LobbyPage.Play)
                    Option(Place(.365f,.014f,.27f,.098f),985,reportCaption,false,CopyPhoneReport,false);
#endif
                return;
            }
            Tile(Full,new Color(.01f,.07f,.075f,.53f),0);
            var shade=card;
            shade.y+=h*.013f;
            Tile(shade,new Color(0,0,0,.28f),.062f);
            Tile(card,ColorOf("103734"),.062f);
            Caption(BoxAt(.18f,.034f,.64f,.105f),Local("LANGUAGE"),.056f,Ivory,arabic);
            Option(BoxAt(.066f,.163f,.423f,.16f),961,Local("English"),!arabic,()=>arabic=false,arabic);
            Option(BoxAt(.511f,.163f,.423f,.16f),962,Local("Arabic"),arabic,()=>arabic=true,arabic);
            Caption(BoxAt(.05f,.355f,.90f,.106f),Local("Your grade"),.054f,Mint,arabic);
            for(int i=0;i<6;i++)
            {
                int grade=i+1;
                Option(BoxAt(.066f+i*.147f,.49f,.133f,.165f),962+grade,Numbers[i],
                    grade==pendingGrade,()=>pendingGrade=grade,false);
            }
            var go=BoxAt(.18f,.726f,.64f,.155f);
            bool ready=pendingGrade>=1 && pendingGrade<=6;
            if(ready) Hit(go,969,ConfirmProfile);
            Tile(go,ready?Sand:ColorOf("214642"),.065f);
            Caption(go,Local("Continue"),.057f,ready?Ink:ColorOf("AAC2B9"),arabic);
            Caption(BoxAt(.08f,.9f,.84f,.066f),BuildLabel(),.029f,Mint,false);
            if(!profileRequired)
            {
                var back=BoxAt(.035f,.026f,.16f,.12f);
                Hit(back,970,CancelProfile);
                Caption(back,Local("Back"),.040f,Sand,arabic);
            }
        }
    }
}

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
        Tool canvasTool;
        int canvasChecks;
        bool CanvasScreen=>mode is ScreenMode.Language or ScreenMode.Inventory or ScreenMode.Journal || Dashboard;
        bool Dashboard=>mode==ScreenMode.Home && (page==LobbyPage.Play ||
            page==LobbyPage.Inventory || page==LobbyPage.Progress || page==LobbyPage.Challenge);
        string Local(string key)=>LobbyText.Resolve(arabic,key);

        void SyncProfile()
        {
            if(!CanvasScreen || completionOpen || projectOpen)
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
            Tool selection=inLobby?inspected:bagChoice;
            if(profileLayer && profileLayer.gameObject.activeSelf && selection==canvasTool &&
                canvasChecks==careChecks && bounds==profileBounds &&
                showingRestore==(Time.unscaledTime<restoredUntil) && buttons.Count>0 && canvasMode==mode && canvasPage==page && canvasSelection==selectionTime &&
                profileRTL==arabic && profileGrade==pendingGrade && profileNew==profileRequired) return;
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
            RectTransform Node(string name,Rect r)
            {
                var node=new GameObject(name,typeof(RectTransform));
                node.SetActive(false);
                var t=(RectTransform)node.transform;
                t.SetParent(profileLayer,false);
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

            void Mark(Rect box,Glyph glyph,Color tint,bool flip=false)
            {
                var t=Node("Symbol",Around(box.center,Mathf.Min(box.width,box.height)));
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
                    string help=Guide==3?"Tap a tool":!story.HasGrabber?"Collect tools at the nursery":
                        Step<=TaskId.Sort?"Gloves on":Step==TaskId.Irrigate?"Clean water 1/1":"Clean water 0/1";
                    Caption(Area(box,.04f,.768f,.92f,.16f),Local(help),.051f,Mint,arabic);
                    return;
                }
                Caption(Area(box,.04f,.567f,.92f,.09f),Local(Uses[(int)bagChoice]),.047f,Ivory,arabic);
                Caption(Area(box,.04f,.669f,.92f,.086f),Local("@Seeds="+seeds+"|@Water left="+water+"/3|@Picked="+harvest),.04f,Mint,arabic,true);
                Option(Area(box,.29f,.787f,.42f,.156f),2,Local("Equip"),true,EquipFromBag,arabic);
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
            if(Dashboard)
            {
                if(page==LobbyPage.Inventory) Kit(false);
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
                    Hit(arrow,10+i,()=>SelectPage((LobbyPage)(((int)page+delta)%StreetNavigation.Cards)));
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

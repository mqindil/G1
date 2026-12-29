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
        bool Dashboard=>mode==ScreenMode.Home && (page==LobbyPage.Play ||
            page==LobbyPage.Progress || page==LobbyPage.Challenge);
        string Local(string key)=>LobbyText.Resolve(arabic,key);

        void SyncProfile()
        {
            if((mode!=ScreenMode.Language && !Dashboard) || completionOpen || projectOpen)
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
            if(profileLayer && profileLayer.gameObject.activeSelf && bounds==profileBounds &&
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

            if(Dashboard)
            {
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

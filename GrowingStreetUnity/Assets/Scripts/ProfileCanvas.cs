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
        TMP_FontAsset profileLatin,profileKufi;
        Rect profileBounds;
        bool profileRTL,profileNew,profileUnavailable;
        int profileGrade;

        void SyncProfile()
        {
            if(mode!=ScreenMode.Language || completionOpen || projectOpen)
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
                profileRTL==arabic && profileGrade==pendingGrade && profileNew==profileRequired) return;
            if(!profileLayer)
            {
                var latin=Resources.Load<Font>("Maadi/Manrope_700Bold");
                var kufi=Resources.Load<Font>("Zar3aKufi");
                if(!latin || !kufi || !Shader.Find("TextMeshPro/Mobile/Distance Field"))
                {
                    profileUnavailable=true;
                    Debug.LogWarning("Profile fonts unavailable. Using legacy profile.");
                    return;
                }
                profileLatin=TMP_FontAsset.CreateFontAsset(latin);
                profileKufi=TMP_FontAsset.CreateFontAsset(kufi);
                var host=new GameObject("Profile Canvas",typeof(RectTransform),typeof(Canvas));
                profileLayer=host.transform;
                profileLayer.SetParent(transform,false);
                host.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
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
                t.anchoredPosition=new Vector2(r.x,-r.y);
                t.sizeDelta=r.size;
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
                    surface.pixelsPerUnitMultiplier=23/(radius*h);
                }
                t.gameObject.SetActive(true);
            }
            void Caption(Rect r,string value,float scale,Color color,bool rtl)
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
                line.font=rtl?profileKufi:profileLatin;
                line.color=color;
                line.raycastTarget=false;
                line.alignment=TextAlignmentOptions.Center;
                line.fontSize=h*scale;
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
                t.gameObject.SetActive(true);
            }
            void Option(Rect r,int id,string title,bool selected,System.Action choose,bool rtl)
            {
                Hit(r,id,choose);
                Tile(r,selected?Sand:ColorOf("28514C"),.030f);
                Caption(r,title,rtl?.055f:.058f,selected?Ink:Ivory,rtl);
            }

            Tile(Full,new Color(.01f,.07f,.075f,.53f),0);
            var shade=card;
            shade.y+=h*.013f;
            Tile(shade,new Color(0,0,0,.28f),.062f);
            Tile(card,ColorOf("103734"),.062f);
            Caption(BoxAt(.18f,.034f,.64f,.105f),arabic?"اللغة":"Language",.056f,Ivory,arabic);
            Option(BoxAt(.066f,.163f,.423f,.16f),961,arabic?"إنجليزي":"English",!arabic,()=>arabic=false,arabic);
            Option(BoxAt(.511f,.163f,.423f,.16f),962,arabic?"عربي":"Arabic",arabic,()=>arabic=true,arabic);
            Caption(BoxAt(.05f,.355f,.90f,.106f),arabic?"إنت في سنة كام؟":"Your grade",.054f,Mint,arabic);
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
            Caption(go,arabic?"كمّل":"Continue",.057f,ready?Ink:ColorOf("AAC2B9"),arabic);
            Caption(BoxAt(.08f,.9f,.84f,.066f),BuildLabel(),.029f,Mint,false);
            if(!profileRequired)
            {
                var back=BoxAt(.035f,.026f,.16f,.12f);
                Hit(back,970,CancelProfile);
                Caption(back,arabic?"رجوع":"Back",.040f,Sand,arabic);
            }
        }
    }
}

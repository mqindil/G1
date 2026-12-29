using UnityEngine;
using UnityEngine.UI;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        enum MenuStep { Title, Language, Grade, Settings, Hub }
        MenuStep menu=MenuStep.Hub, paintedMenu, settingsReturn;
        bool reduceMotion,batterySaver;
        const string MotionKey="street.reduceMotion", BatteryKey="street.batterySaver";
        Texture2D menuArt,linen;
        Transform props,menuDove;
        readonly Transform[] anchors=new Transform[3];
        readonly RectTransform[] pins=new RectTransform[3], halos=new RectTransform[3];
        static readonly LobbyPage[] PinPages={LobbyPage.Map,LobbyPage.Inventory,LobbyPage.Progress};
        bool InCourtyard=>inLobby && (mode==ScreenMode.Language || (mode==ScreenMode.Home && page==LobbyPage.Play));
        bool NewMenu=>mode==ScreenMode.Language || (mode==ScreenMode.Home && page==LobbyPage.Play);

        void StartMenu()
        {
            reduceMotion=PlayerPrefs.GetInt(MotionKey)==1;
            batterySaver=PlayerPrefs.GetInt(BatteryKey)==1;
            ApplyBatteryMode();
#if DEVELOPMENT_BUILD || UNITY_EDITOR || ZAR3A_CAPTURE
            if(inspect!=Inspection.Off && inspect!=Inspection.FirstProfile) return;
#endif
            ChooseLanguage();
            menu=MenuStep.Title;
        }

        void ApplyBatteryMode()
        {
            if(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is
                UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset urp)
            {
                urp.msaaSampleCount=batterySaver?1:2;
                urp.renderScale=batterySaver?.85f:1f;
            }
        }

        void SetMenu(MenuStep next)
        {
            menu=next;
            if(next==MenuStep.Hub)
            {
                mode=ScreenMode.Home;
                SelectPage(LobbyPage.Play);
            }
            else mode=ScreenMode.Language;
            buttons.Clear();
            touchButtons.Clear();
        }

        void LeaveMenu()
        {
            if(menu==MenuStep.Settings) SetMenu(settingsReturn);
            else if(menu==MenuStep.Grade) SetMenu(MenuStep.Language);
            else if(menu==MenuStep.Language)
            {
                arabic=previousArabic;
                pendingGrade=profileRequired?0:confirmedGrade;
                SetMenu(settingsReturn);
            }
        }

        void SaveOption(bool motion)
        {
            if(motion) reduceMotion=!reduceMotion;
            else { batterySaver=!batterySaver; ApplyBatteryMode(); }
            PlayerPrefs.SetInt(motion?MotionKey:BatteryKey,(motion?reduceMotion:batterySaver)?1:0);
            PlayerPrefs.Save();
            buttons.Clear();
        }

        // World props use the same material library and the game's existing dove.
        // Hide the entire display outside the home camera, including in map previews.
        void BuildCourtyardMenu()
        {
            props=Group(transform,"Courtyard display",LobbyStand);
            props.rotation=Quaternion.Euler(0,205,0);
            Transform Stand(int i,string name,float x,float y,float z)
            {
                var root=Group(props,name,new Vector3(x,0,z));
                anchors[i]=Group(root,"Pin",Vector3.up*y);
                return root;
            }
            var sign=Stand(0,"Maadi map",-2.24f,1.21f,.16f);
            var board=new StreetMesh();
            board.Board(0,.6f,0,.084f,1.2f,.08f,"845337");
            board.Board(0,.93f,-.05f,.73f,.5f,.075f,"643E29");
            board.Board(0,.93f,-.095f,.68f,.45f,.025f,"DDA968");
            board.Board(0,.93f,-.116f,.62f,.39f,.02f,"FFF2D9");
            board.Board(-.22f,.93f,-.13f,.105f,.38f,.01f,"5FA8B2");
            for(int i=0;i<8;i++) board.Board(-.135f+i*.047f,.81f+i*.029f,-.14f,.028f,.028f,.014f,"2E7D7B");
            board.Board(.21f,1.03f,-.14f,.075f,.075f,.02f,"C93B6B");
            StreetMesh.Place(sign,board.Finish("Route"),Vector3.zero);

            var bag=Stand(1,"Canvas backpack",-1.52f,.64f,.1f);
            Ball(bag,"Canvas",new(0,.29f,0),new(.44f,.56f,.29f),"C38948");
            Box(bag,"Pocket",0,.22f,-.115f,.32f,.18f,.12f,"986037");
            Ball(bag,"Flap",new(0,.409f,-.102f),new(.39f,.215f,.14f),"F4B942");
            Box(bag,"Tab",0,.31f,-.181f,.059f,.154f,.02f,"68412A");
            Box(bag,"Buckle",0,.285f,-.2f,.077f,.054f,.015f,"FFDEA3");
            for(int i=-1;i<=1;i+=2) Box(bag,"Loop",.06f*i,.553f,0,.035f,.103f,.035f,"68412A");
            Box(bag,"Handle",0,.607f,0,.153f,.033f,.035f,"68412A");

            var desk=Stand(2,"Explorer book",-.79f,.83f,-.13f);
            var oak=new StreetMesh();
            for(int i=-1;i<=1;i+=2)
                for(int j=-1;j<=1;j+=2) oak.Board(.303f*i,.303f,.186f*j,.058f,.606f,.058f,"875333");
            oak.Board(0,.594f,0,.709f,.091f,.431f,"70402A");
            for(int i=-1;i<=1;i++) oak.Board(0,.658f,.173f*i,.826f,.051f,.165f,"BB7844");
            StreetMesh.Place(desk,oak.Finish("Oak"),Vector3.zero);
            var book=Group(desk,"Journal",new(0,.739f,-.058f));
            book.localRotation=Quaternion.Euler(-18,0,0);
            for(int i=-1;i<=1;i+=2)
            {
                Box(book,"Cover",.124f*i,0,0,.246f,.028f,.28f,"2E7D7B");
                Box(book,"Pages",.119f*i,.027f,0,.226f,.038f,.257f,"FCF7EC");
                for(int j=0;j<3;j++) Box(book,"Line",.119f*i,.048f,.082f-.04f*j,.143f,.005f,.011f,"B69069");
                Ball(book,"Stamp",new(.13f*i,.05f,-.065f),new(.084f,.007f,.085f),i<0?"3F7A4D":"C93B6B");
            }
            var wings=new Transform[2];
            menuDove=Dove(desk,wings);
            menuDove.localPosition=new(.319f,.794f,.015f);
            menuDove.localScale=Vector3.one*1.24f;
            Ball(menuDove,"Eye",new(.13f,.084f,-.046f),Vector3.one*.022f,"172D34");
            for(int i=-1;i<=1;i+=2)
                Box(menuDove,"Foot",.03f,-.074f,.027f*i,.052f,.024f,.017f,"BF7845");
            menuDove.localRotation=Quaternion.Euler(0,16,0);
            for(int i=0;i<2;i++)
            {
                wings[i].localScale=new Vector3(1,.64f,.34f);
                wings[i].localRotation=Quaternion.Euler(i==0?-29:29,0,0);
            }
        }

        void TrackCourtyard()
        {
            if(props && !InCourtyard) props.gameObject.SetActive(false);
            if(!InCourtyard) return;
            if(!props) BuildCourtyardMenu();
            if(!props.gameObject.activeSelf) props.gameObject.SetActive(true);
            // Leave clear space behind the title and CTA even on a 4:3 tablet.
            for(int j=0;j<2;j++)
            {
                var prop=anchors[j].parent.gameObject;
                bool visible=menu!=MenuStep.Title;
                if(prop.activeSelf!=visible) prop.SetActive(visible);
            }
            float clock=reduceMotion?0:Time.unscaledTime;
            menuDove.localRotation=Quaternion.Euler(0,16,6*Mathf.Sin(clock*1.52f));
            if(menu!=MenuStep.Hub || mode!=ScreenMode.Home) return;
            float wave=.5f-.5f*Mathf.Cos(clock*Mathf.PI*2/3);
            var bounds=Layout;
            for(int i=0;i<3;i++)
            {
                if(!pins[i]) continue;
                var projected=view.WorldToScreenPoint(anchors[i].position);
                var size=pins[i].sizeDelta*menuUnit;
                var center=new Vector2(projected.x, Screen.height-projected.y-size.y*.97f);
                center.x=Mathf.Clamp(center.x,bounds.xMin+size.x*.5f,bounds.xMax-size.x*.5f);
                pins[i].anchoredPosition=new Vector2(center.x,-center.y)/menuUnit;
                halos[i].localScale=Vector3.one*(1+.12f*wave);
                halos[i].GetComponent<CanvasGroup>().alpha=.35f-.20f*wave;
                for(int j=0;j<buttons.Count;j++)
                {
                    var hit=buttons[j];
                    if(hit.Target!=991+i) continue;
                    hit.Rect=new Rect(center-size*.5f,size);
                    buttons[j]=hit;
                    break;
                }
            }
        }
    }
}

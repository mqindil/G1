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
        Transform props,doveHead;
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

        // Two indexed LODs share one painted sheet. The table, book and
        // perch stay independent of the playable courtyard and its colliders.
        readonly Mesh[,] menuMeshes=new Mesh[2,8];
        readonly MeshFilter[] menuParts=new MeshFilter[8];

        void ReadMenuMeshes()
        {
            var model=Resources.Load<TextAsset>("Maadi/CourtyardProps");
            using var data=new System.IO.BinaryReader(new System.IO.MemoryStream(model.bytes));
            if(data.ReadUInt32()!=0x3150435A) throw new System.IO.InvalidDataException("Courtyard props");
            for(int lod=0;lod<2;lod++)
            for(int i=0;i<8;i++)
            {
                var points=new Vector3[data.ReadUInt16()];
                var uv=new Vector2[points.Length];
                var faces=new int[data.ReadUInt16()];
                for(int k=0;k<points.Length;k++)
                {
                    points[k]=new Vector3(data.ReadInt16(),data.ReadInt16(),data.ReadInt16())*.0001f;
                    uv[k]=new Vector2(data.ReadUInt16(),data.ReadUInt16())/65535f;
                }
                for(int k=0;k<faces.Length;k++) faces[k]=data.ReadUInt16();
                var mesh=menuMeshes[lod,i]=new Mesh {name="Courtyard "+i+" LOD"+lod};
                mesh.vertices=points;
                mesh.uv=uv;
                mesh.triangles=faces;
                mesh.RecalculateNormals();
                mesh.UploadMeshData(true);
            }
        }

        void BuildCourtyardMenu()
        {
            ReadMenuMeshes();
            var paint=Finish("FFFFFF","CourtyardPaint");
            props=Group(transform,"Courtyard display",LobbyStand);
            props.rotation=Quaternion.Euler(0,205,0);
            Transform Stand(int i,string name,float x,float y,float z)
            {
                var root=Group(props,name,new Vector3(x,0,z));
                anchors[i]=Group(root,"Pin",Vector3.up*y);
                return root;
            }
            void Part(int i,Transform parent,Vector3 pivot=default)
            {
                var node=Group(parent,"Painted mesh "+i,-pivot).gameObject;
                var filter=menuParts[i]=node.AddComponent<MeshFilter>();
                filter.sharedMesh=menuMeshes[0,i];
                node.AddComponent<MeshRenderer>().sharedMaterial=paint;
            }
            var sign=Stand(0,"Maadi map",-2.24f,1.21f,.16f);
            Part(0,sign);
            var bag=Stand(1,"Canvas backpack",-1.52f,.64f,.1f);
            var pack=Group(bag,"Satchel",new(0,-.026f,0));
            pack.localRotation=Quaternion.Euler(0,-9,0);
            Part(1,pack);
            var desk=Stand(2,"Explorer book",-.79f,.83f,-.13f);
            Part(2,desk);
            var book=Group(desk,"Journal",new(-.121f,.755f,-.046f));
            book.localRotation=Quaternion.Euler(-23,-5,0);
            Part(3,book);

            var bird=Group(desk,"Bunduq",new(.318f,.680f,-.172f));
            bird.localRotation=Quaternion.Euler(0,-18,0);
            Part(4,bird);
            doveHead=Group(bird,"Head",new(.054f,.19f,0));
            Part(5,doveHead,doveHead.localPosition);
            for(int i=0;i<2;i++)
            {
                var wing=Group(bird,"Folded wing",new(.012f,.136f,i==0?-.048f:.048f));
                Part(i+6,wing,wing.localPosition);
            }
        }

        void SelectDetail()
        {
            for(int i=0;i<menuParts.Length;i++)
            {
                var filter=menuParts[i];
                float squared=(filter.transform.position-view.transform.position).sqrMagnitude;
                float limit=i>=4?40:35;
                if(filter.gameObject.activeSelf!=(squared<=limit*limit))
                    filter.gameObject.SetActive(squared<=limit*limit);
                var mesh=menuMeshes[squared>81?1:0,i];
                if(filter.sharedMesh!=mesh) filter.sharedMesh=mesh;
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
            SelectDetail();
            doveHead.localRotation=Quaternion.Euler(0,8*Mathf.Sin(clock*1.3f),5*Mathf.Sin(clock*1.52f));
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

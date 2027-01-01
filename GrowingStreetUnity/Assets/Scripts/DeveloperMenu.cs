#if DEVELOPMENT_BUILD && (UNITY_ANDROID || ZAR3A_CAPTURE) && !UNITY_EDITOR
using UnityEngine;
namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        GUIStyle devLabel,devButton;
        void OnGUI()
        {
            if(journal==null || inspect!=Inspection.Off || capturing || Event.current.type!=EventType.Repaint) return;
            int oldDepth=GUI.depth;
            var oldColor=GUI.color;
            GUI.depth=-100;
            float k=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            float w=Screen.width/k,h=Screen.height/k;
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(new Vector3(k,k,1));
            var label=devLabel??=new GUIStyle(GUI.skin.box){fontSize=21,alignment=TextAnchor.MiddleCenter,wordWrap=true};
            var action=devButton??=new GUIStyle(GUI.skin.button){fontSize=22};
            bool Tap(float x,float y,float width,string text,float height=56)
            {
                Rect box=new Rect(x,y,width,height);
                GUI.Box(box,text,action);
                if(touchHandled==Time.frameCount) return false;
                for(int i=0;i<Input.touchCount;i++)
                {
                    var finger=Input.GetTouch(i);
                    if(finger.phase!=TouchPhase.Began ||
                       !box.Contains(new Vector2(finger.position.x,Screen.height-finger.position.y)/k)) continue;
                    touchHandled=Time.frameCount;
                    return true;
                }
                return false;
            }
            if(!toolsVisible)
            {
                if(live)
                {
                    GUI.Box(new Rect(130,95,940,91),statLine,label);
                    GUI.color=new Color(.02f,.08f,.09f,.9f);
                    GUI.DrawTexture(new Rect(130,188,540,70),Texture2D.whiteTexture);
                    for(int i=0;i<frames;i++)
                    {
                        float y=graph[(cursor-frames+i)%graph.Length]*1000;
                        GUI.color=y<35?Color.green:y<50?Color.yellow:Color.red;
                        float b=Mathf.Min(69,y);
                        GUI.DrawTexture(new Rect(130+i*3,258-b,2,b),Texture2D.whiteTexture);
                    }
                    GUI.color=Color.white;
                }
                if(testStation!=0 || sheet!=null || free)
                    GUI.Box(new Rect(w-340,h*.27f,330,42),(testStation==0?"":"TEST ")+(free?"Free camera ": "")+(sheet==null?"":((int)playSeconds+" / 600s")),label);
                if(Tap(w-140,h*.33f,132,"Export",48)) ExportSession();
                if(Tap(w-140,h*.33f+53,132,"Bug",48)) StartCoroutine(CaptureBug());
            }
            else
            {
                GUI.color=new Color(.025f,.087f,.095f,.97f);
                GUI.DrawTexture(new Rect(0,0,w,h),Texture2D.whiteTexture);
                GUI.color=Color.white;
                float x=(w-1200)*.5f,y=(h-708)*.5f;
                GUI.Box(new Rect(x,y,1200,60),"ZAR3A    /    DEVELOPER TOOLS      "+Place,label);
                y+=70;
                if(Tap(x,y,279,"Resume")) CloseTools();
                if(Tap(x+293,y,300,showJumps?"Back to tools":"Jumps / Replay")) showJumps=!showJumps;
                if(Tap(x+607,y,280,"Copy report"))
                {
                    GUIUtility.systemCopyBuffer=FullSummary()+recentLog.ToString();Notify("Summary and recent log copied");
                }
                if(Tap(x+902,y,295,"Export ZIP")) ExportSession();
                y+=80;
                if(showJumps)
                {
                    string[] groups={"Day 1","Day 2","Day 3"};
                    for(int j=0;j<3;j++) if(Tap(x+j*201,y,190,groups[j])) pickStation=j==0?1:j==1?3:8;
                    if(Tap(x+619,y,255,pickArabic?"Arabic":"English")) pickArabic=!pickArabic;
                    if(Tap(x+901,y,296,"Return to normal save")) Jump(0);
                    y+=71;
                    for(int j=1;j<=6;j++) if(Tap(x+(j-1)*200,y,188,(pickGrade==j?"* ":"")+"Grade "+j)) pickGrade=j;
                    y+=72;
                    for(int j=1;j<=12;j++) if(Tap(x+(j-1)*100,y,94,(pickStation==j?"* ":"")+"C"+j)) pickStation=j;
                    y+=72;
                    if(Tap(x,y,1198,"Start C"+pickStation+" in a temporary test profile")) Jump(pickStation);
                    y+=76;
                    for(int j=1;j<=14;j++) if(Tap(x+(j-1)*86,y,79,(pickFilm==j?"* ":"")+j)) pickFilm=j;
                    y+=69;
                    if(Tap(x,y,582,"Play CS-"+pickFilm)) Jump(pickFilm==1?1:2,pickFilm);
                    int current=gateScene?2:weeksCue?5:Guide is 1 or 2?1:testFilm;
                    if(Tap(x+599,y,599,current==0?"No active film":"Replay CS-"+current) && current!=0)
                        Jump(current==1?1:2,current);
                    GUI.Box(new Rect(x,y+66,1198,48),"CS 1, 2 and 5 available. Later stations use existing activities. Future V4 films are unavailable.",label);
                }
                else
                {
                    if(Tap(x,y,370,live?"Hide live overlay":"Show live overlay")) live=!live;
                    if(Tap(x+390,y,417,sheet==null?"Start 10 min test":"Stop test"))
                    {
                        if(sheet!=null) EndProbe();
                        else if(mode==ScreenMode.Play || mode==ScreenMode.Pause)
                        {
                            BeginProbe(SliceLighting.Active);soaking=true;CloseTools();
                        }
                        else Notify("Start playing first.");
                    }
                    if(Tap(x+826,y,369,free?"Restore camera":"Free camera") && gardenReady)
                    {
                        free=!free;freeEye=view.transform.position;
                        var a=view.transform.eulerAngles;freeYaw=a.y;freePitch=Mathf.DeltaAngle(0,a.x);
                        CloseTools();
                    }
                    y+=82;
                    if(Tap(x,y,376,"Add note")) keyboard=TouchScreenKeyboard.Open(note,TouchScreenKeyboardType.Default,false,true,false,false,"Bug note",360);
                    if(Tap(x+393,y,398,"Save screenshot + note")) { CloseTools();StartCoroutine(CaptureBug()); }
                    if(Tap(x+810,y,185,"Up") && free) freeEye+=Vector3.up*.5f;
                    if(Tap(x+1010,y,185,"Down") && free) freeEye-=Vector3.up*.5f;
                    GUI.Box(new Rect(x,y+80,1195,106),statLine,label);
                    GUI.Box(new Rect(x,y+201,1195,74),watcher.Summary+"\nCandidates only. Audio sync with TTS cannot be measured.",label);
                    GUI.Box(new Rect(x,y+292,1195,80),"Left drag to move, right drag to look. Three fingers to reopen.\nNotes and reports stay in local cache until you share.",label);
                    GUI.Box(new Rect(x,y+383,1195,60),note,label);
                }
            }
            if(Time.realtimeSinceStartup<toastEnd)
            {
                GUI.Box(new Rect((w-890)/2,h-71,890,62),toast,label);
                if(!toolsVisible && view && flashPoint!=Vector3.zero)
                {
                    var p=view.WorldToScreenPoint(flashPoint);
                    if(p.z>0) {GUI.color=Color.red;GUI.DrawTexture(new Rect(p.x/k-9,(Screen.height-p.y)/k-9,18,18),Texture2D.whiteTexture);GUI.color=Color.white;}
                }
            }
            GUI.matrix=old;GUI.color=oldColor;GUI.depth=oldDepth;
        }
    }
}
#endif

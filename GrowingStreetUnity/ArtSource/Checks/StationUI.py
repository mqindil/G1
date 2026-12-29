"""Offline button and caption probe. Run from GrowingStreetUnity with .NET 8.
Uses the production station cards, callbacks and hit lookup. No Unity renderer,
physics, device input or saved checkpoint is involved.
"""
from pathlib import Path
import subprocess
import tempfile

scripts = Path("Assets/Scripts")

def section(name, start, end):
    source = (scripts / (name + ".cs")).read_text()
    a = source.index(start)
    return source[a:source.index(end, a)]

cards = (section("MarketTrip", "        void ContinueStory()", "        void StartMarket()")
         + section("GardenGuide","        void StartProjectRoute()", "        void DrawProjectRoute")
         + section("StoryHud", "        void CloseCompletion", "        bool ScrollCompletion")
         + section("GardenGuide", "        void OpenProject()", "        bool ReadProject")
         + section("GardenGuide", "        void ChooseSupport", "        float focusUntil"))
controls = (section("AdventureScreens", "        const string GradeKey", "        void OpenMap")
            + section("MaadiLobby","        static Rect CardStrip","        void SelectPage")
            + section("MaadiLobby","        void DrawProfile", "        void LobbyContent")
            + section("StreetInterface", "        enum Glyph", "        static readonly Color")
            + section("GardenGame", "        struct HitArea", "        void DrawStick()")
            + section("StreetInterface", "        int ButtonAt(", "        bool OverUI")
            + section("StreetInterface", "        bool Hit(", "        void Button(")
            + section("AdventureScreens", "        static Rect Area(", "        (string key, string title) GardenGoal"))
with tempfile.TemporaryDirectory() as work:
    root = Path(work)
    for name in ("LessonSequence","Restoration","StreetNavigation","PatioRoute","GardenReach","StoryArabic"):
        (root/(name+".cs")).write_bytes((scripts/(name+".cs")).read_bytes())
    (root/"Probe.csproj").write_text("""<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>
    <OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework>
    <LangVersion>9</LangVersion><NoWarn>CS0649</NoWarn></PropertyGroup></Project>""")
    (root/"Probe.cs").write_text("""
using System;
using System.Collections.Generic;
using System.Linq;
using Vector2=System.Numerics.Vector2;
namespace GrowingStreet {
public sealed partial class GardenGame {
    struct Rect {
        public float x,y,width,height;
        public Rect(float a,float b,float c,float d){x=a;y=b;width=c;height=d;}
        public Vector2 center=>new(x+width/2,y+height/2);
        public Vector2 min=>new(x,y);
        public float xMax=>x+width;
        public float yMax=>y+height;
        public bool Contains(Vector2 p)=>x<=p.X && p.X<xMax && y<=p.Y && p.Y<yMax;
    }
    static class Screen { public static float height,dpi=280; }
    static class Time { public const float unscaledTime=1; }
    static class Mathf {
        public static float Clamp(float v,float a,float b)=>Math.Clamp(v,a,b);
        public static float Clamp01(float v)=>Clamp(v,0,1);
        public static float Abs(float v)=>Math.Abs(v);
        public static float Min(float a,float b)=>Math.Min(a,b);
        public static float Max(float a,float b)=>Math.Max(a,b);
        public static float Repeat(float v,float length)=>v%length;
        public static float Sin(float v)=>MathF.Sin(v);
    }
    const string LanguageKey="street.language";
    void Home()=>mode=ScreenMode.Home;
    static class PlayerPrefs {
        public static int? Saved,Language;
        public static int GetInt(string key,int fallback)=>(key==GradeKey?Saved:Language)??fallback;
        public static void SetInt(string key,int grade){if(key==LanguageKey)Language=grade;else if(key==GradeKey)Saved=grade;else throw new Exception();}
        public static void Save(){}
    }
    enum ScreenMode { Play, Language, Home }
    enum Tool { Can }
    ScreenMode mode;
    bool arabic,choosingHelp,projectOpen,busy,AtProject=true;
    readonly CornerProject project=new();
    readonly MissionLedger recap=new();
    readonly Restoration story=new(){task=TaskId.Done,delivered=4,sorted=63,seen=15};
    bool duel,carrying,completionOpen;
    int listFinger;
    float night;
    void StopMoving(){}
    Rect Layout;
    int Panel,Ink,Edge,Ivory,Pine,Mint,Sand;
    string[] Numbers={"1","2","3","4","5","6"};
    int ColorOf(string key)=>0;
    void DrawGrabber(Vector2 p,float d,float t){}
    void DrawTool(Rect r,Tool t){}
    void Envelope(Rect r,bool marked){}
    void ItemIcon(Vector2 p,int id,float size){}
    void Icon(Rect r,Glyph g,int tint){}
    void Plate(Rect r,int c,int edge,float radius){}
    void Stroke(Vector2 a,Vector2 b,float w,int tint){}
    void Fill(Rect r,int c,float radius=0){}
    bool projectTrip;
    int finishedStages=3;
    int StreetProgress=>story.UnlockedStages(finishedStages);
    void StartGarden(){}
    void StartStory()=>throw new Exception("Unexpected restart");
    void StartMarket()=>throw new Exception("Unexpected market trip");
    Rect Around(Vector2 p,float d)=>new(p.X-d/2,p.Y-d/2,d,d);
    void Label(string s){
        if(string.IsNullOrEmpty(s) || (arabic && !int.TryParse(s,out _) && !ArabicIndex.ContainsKey(s)))
            throw new Exception("Missing caption: "+s);
    }
    void DrawText(Rect r,string k,string s,float size,int color,bool bold=false){ Label(s); }
    void RoundButton(Rect r,int id,Glyph g,Action action)=>Hit(r,id,action);
    void Button(Rect r,int id,string k,string s,Action action,bool hot=false,Glyph? glyph=null){
        Label(s); Hit(r,id,action);
    }
""" + controls.replace("delta.x","delta.X").replace("delta.y","delta.Y") + cards.replace("center.x","center.X").replace("Vector2.up", "Vector2.UnitY").replace("Vector2.right", "Vector2.UnitX") + """
    void Tap(int target){
        if(!projectOpen) OpenProject(); // assume an arrival after a route change
        if(!projectOpen) throw new Exception("Card failed to open");
        buttons.Clear();
        DrawProject(Layout);
        var ids=new HashSet<int>();
        for(int i=0;i<buttons.Count;i++){
            var b=buttons[i]; var r=b.Rect;
            if(!ids.Add(b.Target) || r.x<0 || r.y<0 || r.xMax>Layout.width || r.yMax>Layout.height ||
               ButtonAt(r.center)!=i) throw new Exception($"C{project.Number} bad button {b.Target}");
        }
        var button=buttons.Single(b=>b.Target==target);
        buttons[ButtonAt(button.Rect.center)].Action();
    }
    void Receipt(){
        project.CopyTo(recap);
        if(recap.Showing!=project.Number+1) throw new Exception("Receipt missing");
        completionOpen=true;
        CloseCompletion();
        CloseCompletion();
        if(completionOpen || listFinger!=-1 || recap.Showing!=0 || story.Points!=110) throw new Exception("Duplicate close");
    }
    void Walk(int grade,bool ar,int width,int height){
        arabic=ar; Screen.height=height; Layout=new Rect(0,0,width,height);
        PlayerPrefs.Saved=null;
        PlayerPrefs.Language=null;
        LoadProfile();
        if(arabic || !profileRequired) throw new Exception("fresh profile");
        ChooseLanguage();
        CancelProfile();
        ConfirmProfile();
        if(mode!=ScreenMode.Language || PlayerPrefs.Saved!=null || PlayerPrefs.Language!=null)throw new Exception("skipped profile");
        void Pick(int id){
            buttons.Clear();
            DrawProfile(new Rect(width*.265f,height*.116f,width*.47f,height*.768f));
            var b=buttons.Single(x=>x.Target==id);
            if(buttons[ButtonAt(b.Rect.center)].Target!=id)throw new Exception("wrong profile button");
            b.Action();
        }
        Pick(ar?962:961); Pick(962+grade); Pick(969);
        if(profileRequired || mode!=ScreenMode.Home || confirmedGrade!=grade || project.Grade!=grade || arabic!=ar)
            throw new Exception("profile application");
        var cold=new GardenGame();
        cold.LoadProfile();
        if(cold.profileRequired || cold.confirmedGrade!=grade || cold.project.Grade!=grade || cold.arabic!=ar)throw new Exception("cold profile");
        foreach(int? bad in new int?[]{null,-1,7}) {
            PlayerPrefs.Language=bad;
            var repair=new GardenGame();
            repair.LoadProfile(); repair.ChooseLanguage(); repair.CancelProfile();
            if(!repair.profileRequired || repair.mode!=ScreenMode.Language || repair.pendingGrade!=grade ||
               repair.arabic || PlayerPrefs.Language!=bad) throw new Exception("missing or invalid language");
            repair.arabic=ar; repair.ConfirmProfile();
            if(repair.profileRequired || repair.project.Grade!=grade || PlayerPrefs.Language!=(ar?1:0))
                throw new Exception("language repair lost grade");
            PlayerPrefs.Saved=bad;
            repair=new GardenGame();
            repair.LoadProfile(); repair.ChooseLanguage(); repair.ConfirmProfile();
            if(!repair.profileRequired || repair.arabic!=ar || repair.pendingGrade!=0 ||
               PlayerPrefs.Saved!=bad) throw new Exception("missing or invalid grade");
            PlayerPrefs.Saved=grade;
        }
        ChooseLanguage(); Pick(ar?961:962); Pick(grade==1?964:963); Pick(970);
        if(arabic!=ar || confirmedGrade!=grade || project.Grade!=grade || PlayerPrefs.Saved!=grade)throw new Exception("cancel");
        var strip=CardStrip(new Rect(0,0,width,height));
        for(int i=0;i<StreetNavigation.Cards;i++) {
            var card=LobbyCard(strip,i);
            if(!strip.Contains(card.center) || !card.Contains(new Vector2(strip.x+strip.width*(ar?4.5f-i:i+.5f)/5,strip.center.Y)))
                throw new Exception("Lobby card order");
            for(int j=0;j<i;j++)
                if(LobbyCard(strip,j).Contains(card.center)) throw new Exception("Duplicate card hit");
        }
        mode=ScreenMode.Play;
        project.StartSoil(0,1);
        Tap(913); Tap(939+grade); if(PlayerPrefs.Saved!=grade)throw new Exception("support preference");
        Tap(920+project.Dry);
        while(!project.SoilDone) Tap(920+project.Dry);
        Tap(914);
        project.BedAction(("action_harvest","Harvest"),true);
        Receipt();
        for(int n=3;n<=12;n++){
            FreeGarden();
            if(projectTrip) throw new Exception("Free garden retained destination");
            ContinueStory();
            int lobbyRevision=project.Revision;
            ContinueStory();
            if(!projectTrip || project.Number!=n || lobbyRevision!=project.Revision || project.Finished)
                throw new Exception("Lobby replayed or skipped station "+n);
            Label(project.Prompt);
            int[] path=n switch {
                3=>grade==6?new[]{0,1,2,3,4,5}:new[]{0,1,3,4,5},
                4=>(ar==(width==640))?new[]{0,1-project.Fit,2}:new[]{0,1-project.Fit,project.Fit,3},
                5=>new[]{0,1,2},6=>new[]{1,0,1,2,7},
                7=>grade>=5?new[]{1,3,0,2,3}:grade==4?new[]{0,3,1,3}:new[]{1,3},
                8=>new[]{0,1,3},9=>new[]{0,1,2,4},
                10=>grade>=5?new[]{2,4}:new[]{1,3},
                11=>grade==1?new[]{1,2}:new[]{1,2,3},
                _=>new[]{0,1,3,2}.Concat(grade>2?new[]{0,1,1}:Array.Empty<int>())
                    .Concat(new[]{1,0,1,2,6,7,7}).ToArray()
            };
            foreach(int slot in path) {
                if(n==12 && slot==6) {
                    OpenProject(); buttons.Clear(); DrawProject(Layout);
                    if(buttons.Any(b=>b.Target==926 || b.Target==925)) throw new Exception("early gift");
                    for(int frame=0;frame<33;frame++) project.ObserveGuest(width==640,.25f);
                    Tap(project.GuestReady?926:925);
                } else Tap(920+slot);
            }
            if(n==4) {
                if(projectOpen || !project.PegChecked || project.BoxReady) throw new Exception("return to bench");
                AtProject=false; OpenProject();
                if(project.BoxReady) throw new Exception("distant load");
                AtProject=true; OpenProject();
                int revision=project.Revision;
                OpenProject();
                if(projectOpen || !project.BoxReady || project.Spare!=(ar==(width==640)) || project.Revision!=revision ||
                    showLoadUntil<=Time.unscaledTime) throw new Exception("bench test repeated");
            }
            if(n==5 && (projectOpen || showOutcomeUntil<=Time.unscaledTime || !project.Reported || !project.LightOff))
                throw new Exception("missing outcome before recap");
            if(n==6 && (projectOpen || !project.Packed || showOutcomeUntil<Time.unscaledTime+1.9f))
                throw new Exception("missing shelf review");
            if(n==12 && (projectOpen || !project.SeedlingVisible || showOutcomeUntil<=Time.unscaledTime))
                throw new Exception("missing time transition");
            if(n>=5 && !project.Dripping) throw new Exception("report stopped leak");
            if(!project.Finished || project.Number!=n) throw new Exception("Blocked at C"+n);
            project.CopyTo(recap);
            foreach(var line in recap.Lines) Label(line.Caption);
            Label(project.Result);
            Receipt();
        }
        if(!projectOpen || !project.Visiting) throw new Exception("Visit choice missing");
        Tap(930); Tap(931);
        if(!project.WalkingHome) throw new Exception("No return route");
        OpenProject();
        if(projectOpen || project.WalkingHome || project.Stop!=12) throw new Exception("Arrival at home");
        AtProject=false;
        OpenProject();
        if(projectOpen) throw new Exception("Remote revisit");
        ContinueStory();
        if(projectTrip || !project.Visiting) throw new Exception("Free garden after C12");
    }
    static void Main(){
        for(int g=1;g<=6;g++) foreach(bool ar in new[]{false,true})
            foreach(var size in new[]{(640,360),(1600,720)})
                new GardenGame().Walk(g,ar,size.Item1,size.Item2);
        Console.WriteLine("24 simulated profile and C02-C12 card paths passed. No Unity rendering or movement.");
    }
}}
""")
    subprocess.run(["dotnet","run","--project",str(root)],check=True)

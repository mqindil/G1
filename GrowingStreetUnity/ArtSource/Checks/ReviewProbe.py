"""Run from GrowingStreetUnity with .NET 8. Drive production review iterators
using a deterministic clock and fake camera, save store and Unity callbacks."""
from pathlib import Path
import tempfile,subprocess
scripts=Path('Assets/Scripts')
source=(scripts/'StreetDecisions.cs').read_text()
def method(name):
    start=source.index('        '+name+'(')
    end=source.index('\n        }',start)+10
    return source[start:end]+'\n'
with tempfile.TemporaryDirectory() as work:
    root=Path(work)
    for file in ('Restoration.cs','StreetNavigation.cs'):
        (root/file).write_bytes((scripts/file).read_bytes())
    (root/'Test.csproj').write_text("""<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework>
<LangVersion>9</LangVersion><NoWarn>CS0649</NoWarn></PropertyGroup></Project>""")
    labels=source[source.index('        static readonly string[] Healthy'):source.index('        readonly RenderTexture')]
    methods=['void PreviewRoute','static string OutcomeCaption','void ChooseRoute','void DrawPrediction',
             'IEnumerator DecisionRun','IEnumerator WatchOnce','IEnumerator ResumeReview',
             'IEnumerator Review','void AnswerReview','void RecoverDecision',
             'IEnumerator RevisitOutcome','IEnumerator ReviewPhoto','void OnApplicationPause']
    (root/'Test.cs').write_text("""
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.Json;
using GrowingStreet;

class Probe
{
    struct Vector3 {
        public Vector3(float x,float y,float z){}
        public static Vector3 up=>default;
        public static Vector3 Lerp(Vector3 a,Vector3 b,float t)=>default;
        public static Vector3 operator +(Vector3 a,Vector3 b)=>default;
        public static Vector3 operator *(Vector3 a,float b)=>default;
    }
    static class JsonUtility {
        public static JsonSerializerOptions settings=new(){IncludeFields=true};
        public static string ToJson(Restoration s)=>JsonSerializer.Serialize(s,settings);
    }
    static class PlayerPrefs { public static void Save(){} }
    static class Debug { public static void LogException(Exception e){} }
    readonly List<int> buttons=new(),touchButtons=new();
    readonly ReviewInput review=new();
    readonly bool[] pictures=new bool[2];
    Vector3 Pool,TankBase,Plot,eye,subject;
    Vector3 Desk(int id)=>default;
    float lens;
    const float FilmDelta=.05f;
    bool filmHeld,applicationPaused,busy,storyCamera,home;
    int comparing=>review.Decision;
    int animations,recoveries,routeCalls;
    int fault,selectedOption=-1,offered,attempts;
    int failedSlots,failedSequences;
    void OnApplicationFocus(bool focus){if(!focus)touchButtons.Clear();}
    enum ScreenMode { Decision, Play }
    ScreenMode mode=ScreenMode.Decision;
    bool AtGoal=true;
    bool WaterChoice=>story.task==TaskId.Pump;
    int commits;
    void Resume(){mode=ScreenMode.Play;}
    void Checkpoint(TaskId task,int slot){
        Check(story.Advance(task,slot),"route refused");
        commits++;
    }
    struct Rect { public float height; public int center; }
    struct Color {
        public Color(float r,float g,float b){}
        public static Color gray=>default;
    }
    static class Time { public static float unscaledTime; }
    static class Mathf { public static float Sin(float t)=>MathF.Sin(t); }
    Color Ink,Ivory,Mint,Sand;
    string caption;
    Rect Around(int p,float size)=>new Rect{height=size};
    Rect Area(Rect r,float x,float y,float w,float h)=>new Rect{height=r.height*h};
    void Fill(Rect r,Color c,float radius){}
    void DrawText(Rect r,string key,string text,float size,Color color,bool bold){caption=text;}
    void OfferDecision(){offered++;selectedOption=-1;}
    bool showDecisionRecovery;
    enum LobbyPage { Play }
    void SelectPage(LobbyPage page){}
    string saved;
    Restoration story;
    DecisionPlayback playback;
    void TraceReview(string phase,int index){}
    void RetryCheckpoint(bool leaving){}
    void PersistStory(string before){saved=JsonUtility.ToJson(story);}
    Restoration LoadStory()=>JsonSerializer.Deserialize<Restoration>(saved,JsonUtility.settings);
    void Home(){home=true;}
    void StopMoving(){}
    void ResetBoom(){}
    void RouteToGoal(bool focus){routeCalls++;}
    void CancelDecision(){playback.Dispose();playback=null;review.Reset();busy=storyCamera=false;recoveries++;}
    void Shot(Vector3 a,Vector3 b,float f){storyCamera=true;}
    bool StillReady(int i)=>pictures[i];
    IEnumerator Photograph(int i,Vector3 a,Vector3 b,float f){
        yield return null;
        if(i==0 && fault==5) throw new Exception("First camera failed");
        if(i==0 && fault==6 && ++attempts>1) while(true) yield return null;
        if(i==1 && fault==10) throw new Exception("River photograph failed");
        pictures[i]=fault!=1;
    }
    IEnumerator Simulation(int film){
        animations++;
        yield return null;
        if(fault==3) throw new Exception("Required film failed");
        if(fault==9) while(true) yield return null;
        if(story.Watched(film)){
            if(fault==7) throw new Exception("Voluntary replay failed");
            if(fault==8) while(true) yield return null;
        }
        yield return ReviewPhoto(1,eye,subject,lens);
    }
    IEnumerator RiskStill(int film){
        yield return null;
        if(fault==2) throw new Exception("Optional still failed");
        if(fault==4) while(true) yield return null;
        yield return ReviewPhoto(1,eye,subject,lens);
    }
    void PictureFailed(Exception error){failedSequences++;pictures[1]=false;}
    void DiscardPhoto(int slot,Exception error){failedSlots|=1<<slot;pictures[slot]=false;}
""" + labels + ''.join(map(method,methods)) + """
    static void Check(bool value,string reason){if(!value)throw new Exception(reason);}
    void Run(int id,int condition){
        int n=id==4?0:id+1;
        fault=condition;
        story=new Restoration{task=id==4?TaskId.PlantKit:id==3?TaskId.Done:TaskId.Choose,
            sorted=63,delivered=n,pendingReview=id+1};
        if(fault==2 || fault==4)story.RecordFilm(id);
        Check(story.Valid(),"invalid fixture");
        PersistStory(null);
        int points=story.Points;
        var driver=DecisionRun(ResumeReview());
        Check(driver.MoveNext() && busy,"resume");
        Check(!DecisionRun(ResumeReview()).MoveNext(),"duplicate driver");
        OnApplicationPause(true);
        for(int i=0;i<1000;i++) Check(driver.MoveNext(),"background");
        OnApplicationPause(false);
        int releases=0,wait=0,frames=0;
        while(driver.MoveNext()){
            Check(++frames<4000,"stalled");
            if(!review.Waiting)continue;
            if(wait==0){
                touchButtons.Add(1);
                OnApplicationPause(true);
                Check(touchButtons.Count==0 && driver.MoveNext() && review.Waiting,"pause during review");
                OnApplicationPause(false);
            }
            if(releases==0 && wait++<1000)continue;
            pictures[0]=pictures[1]=false;
            Check(driver.MoveNext(),"during repair");
            bool replay=releases++==0;
            AnswerReview(replay);
            AnswerReview(!replay);
            Check(review.Replay==replay,"second release");
        }
        Check(playback==null && !busy && !storyCamera && LoadStory().Points==points,"cleanup");
        if(fault==3 || fault==9){
            Check(recoveries==1 && home && showDecisionRecovery && LoadStory().pendingReview==id+1 && !story.Watched(id),"required failure");
            fault=0;
            home=false;
            var retry=DecisionRun(ResumeReview());
            while(retry.MoveNext()){
                Check(++frames<4000,"retry stalled");
                if(review.Waiting) AnswerReview(false);
            }
            Check(playback==null && !busy && !storyCamera && story.Watched(id) &&
                LoadStory().pendingReview==0 && LoadStory().Points==points,"required retry");
            return;
        }
        Check(recoveries==0 && releases==2 && LoadStory().pendingReview==0,"comparison lost for branch "+id+" condition "+fault);
        Check(failedSlots==(fault==10?2:fault==5 || fault==6?1:0),"wrong icon fallback "+fault);
        Check(failedSequences==(fault is 2 or 4 or 7 or 8?1:0),"wrong sequence fallback "+fault);
        Check(animations==((fault==2 || fault==4)?1:2) && story.Watched(id),"viewed flag");
        Check(home==(id==3) && routeCalls==(id==3?0:1),"next task");
    }
    void Revisit(int id,int condition){
        fault=condition;
        story=new Restoration{task=id==4?TaskId.Pump:TaskId.Choose,
            sorted=63,delivered=id==4?0:id,seen=1<<Restoration.Film(id)};
        Check(story.Valid() && story.CanReplayChoice(id),"invalid retry fixture");
        PersistStory(null);
        string original=saved;
        var driver=DecisionRun(RevisitOutcome(id,1));
        Check(driver.MoveNext(),"start voluntary replay");
        filmHeld=true;
        for(int i=0;i<1000;i++) Check(driver.MoveNext(),"manual pause");
        filmHeld=false;
        int frames=0;
        while(driver.MoveNext()) Check(++frames<1200,"replay stalled");
        Check(failedSequences==(fault==0?0:1),"voluntary replay fallback");
        Check(recoveries==0 && !home && !busy && !storyCamera && playback==null &&
            offered==1 && selectedOption==1 && original==saved && JsonUtility.ToJson(story)==original,
            "voluntary replay lost choice");
    }
    void Predict(int id,int option){
        story=new Restoration{task=id==4?TaskId.Pump:TaskId.Choose,sorted=63,delivered=id==4?0:id};
        string before=JsonUtility.ToJson(story);
        int points=story.Points;
        ChooseRoute(option);
        PreviewRoute(1-option);
        touchButtons.Add(42);
        PreviewRoute(option);
        Check(touchButtons.Count==0,"held Go survived switch");
        PreviewRoute(option);
        bool service=option==(id&1);
        DrawPrediction(new Rect{height=80},id,service);
        string[] expected={"Paper collected","Smoke","Plastic in water","Bottles collected",
            "Clear drain","Blocked drain","Dirty water","Tank collected","Clean ground","Dirty water"};
        Check(caption==expected[id*2+option],"wrong prediction");
        ChooseRoute(1-option);
        Check(selectedOption==option && commits==0 && animations==0 && saved==null &&
              before==JsonUtility.ToJson(story),"preview changed progress");
        ChooseRoute(option);
        ChooseRoute(option);
        Check(commits==1 && story.Points==points && story.seen==0 && story.pendingReview==0 &&
              (id==4?story.waterPlan==option+1:story.task==TaskId.Travel && story.ServiceRoute==service),
              "Go skipped travel or awarded progress");
    }
    static void Main(){
        for(int id=0;id<5;id++){
            for(int slot=0;slot<2;slot++)new Probe().Predict(id,slot);
            for(int fault=0;fault<11;fault++)new Probe().Run(id,fault);
            foreach(int fault in new[]{0,7,8})new Probe().Revisit(id,fault);
        }
        Console.WriteLine("10 predictions, 55 comparison and 15 voluntary replay runs passed with simulated frames, images and persistence");
    }
}
""")
    subprocess.run(['dotnet','run','--project',str(root)],check=True)

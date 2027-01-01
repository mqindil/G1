#if DEVELOPMENT_BUILD && (UNITY_ANDROID || ZAR3A_CAPTURE) && !UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // This profile is primed before LoadAdventure. Scene reload discards
        // every in-memory jump. Neither checkpoint slot is touched on disk.
        static int testStation, testFilm, testGrade=1;
        static bool testArabic=true;
        static string sessionRoot;
        static int bugCount;
        static readonly List<string> soaks=new();
        static readonly Dictionary<string,int> totals=new();
        static readonly StringBuilder recentLog=new();
        static float sessionSeconds;
        static long sessionFrames;
        int pickStation=1,pickGrade=1,pickFilm=1;
        bool pickArabic=true,toolsVisible,live,free,showJumps,capturing,soaking;
        float holdStart=-1,toastEnd,nextStats,freeYaw,freePitch,clockBefore=1;
        Vector3 freeEye,flashPoint;
        string toast="",statLine="",thermal="n/a",note="";
        int touchHandled=-1;
        TouchScreenKeyboard keyboard;
        readonly PlayWatch watcher=new();
        static readonly Queue<(float time,string line)> recent=new();
        readonly float[] graph=new float[180],sortedFrames=new float[180];
        int cursor,frames;
        ProfilerRecorder draws,passes,tris,graphics;
        bool tracking;
        StreamWriter journal;
        static string TimeText()=>DateTime.UtcNow.ToString("O",CultureInfo.InvariantCulture);
        string Place=>SceneManager.GetActiveScene().name+" "+(testStation==0?"save":"sandbox")+" D"+(StationId<=2?1:StationId<=7?2:3)+
            " C"+StationId.ToString("00")+" G"+confirmedGrade+(arabic?" AR ":" EN ")+mode+" "+(story==null?"":Step.ToString());
        int StationId=>story==null?1:onMission?(Step<TaskId.PlantKit?1:2):Mathf.Clamp(CurrentStation+1,1,12);
        void InitTools()
        {
            if(sessionRoot==null)
            {
                sessionRoot=Path.Combine(Application.temporaryCachePath,"zar3a-"+Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(sessionRoot);
            }
            journal=new StreamWriter(Path.Combine(sessionRoot,"session.log"),true,Encoding.UTF8);
            Application.logMessageReceived+=ConsoleEntry;
            pickGrade=confirmedGrade;pickArabic=arabic;
            pickStation=testStation==0?StationId:testStation;
            LogSample("Open "+Place);
            if(testStation>0) StartCoroutine(TestStart());
        }
        void TestSeed()
        {
            PlayerPrefs.Begin(true);
            PlayerPrefs.SetInt(GradeKey,testGrade);
            PlayerPrefs.SetInt(LanguageKey,testArabic?1:0);
            var seed=new Restoration {drainLesson=true};
            if(testStation==1) seed.guide=1;
            else
            {
                seed.guide=11;seed.sorted=31;
                seed.task=testFilm==5?TaskId.Visit:testStation==2?TaskId.PlantKit:TaskId.Done;
                if(testStation>2) {seed.delivered=4;PlayerPrefs.SetInt(CompletedKey,3);}
            }
            if(!seed.Valid()) throw new InvalidOperationException("Invalid test profile");
            PlayerPrefs.SetString(StoryKey,JsonUtility.ToJson(seed));
        }
        IEnumerator TestStart()
        {
            yield return null;
            if(testStation<=2)
            {
                StartStory();
                if(testFilm==2 || testFilm==5)
                {
                    yield return null;
                    if(testFilm==5) SetInspectionPose(GardenExit,22);
                    if(testFilm==2)
                    {
                        busy=true;
                        yield return GateConversation();
                        busy=false;
                    }
                    else yield return StoryAction(TaskId.Visit);
                }
            }
            else
            {
                project.DebugStation(testStation);
                ContinueProject();
                if(project.Stop>=0) SetInspectionPose(ProjectPoint+Vector3.up*.025f,0);
                Notify("Existing station preview. V4 scenes after Day 1 are pending.");
            }
        }
        void Jump(int station,int film=0)
        {
            if(film!=0 && film!=1 && film!=2 && film!=5)
            {
                Notify("CS-"+film+" has not been built yet.");
                return;
            }
            if(testStation==0)
            {
                RetryCheckpoint(true);
                if(flushFailed) {Notify("Save pending. Jump cancelled.");return;}
            }
            testArabic=pickArabic;testGrade=pickGrade;
            testStation=station;testFilm=film;
            LogSample("Jump C"+station+" CS"+film);
            EndProbe();
            free=false; CloseTools();
            SceneManager.LoadScene("Courtyard",LoadSceneMode.Single);
        }
        void ConsoleEntry(string message,string trace,LogType level)
        {
            if(level==LogType.Log || journal==null) return;
            LogSample(level+" "+message+" "+trace);
        }
        void LogSample(string text)
        {
            if(journal==null) return;
            string line=TimeText()+" "+text;
            journal.WriteLine(line);
            float now=Time.realtimeSinceStartup;
            recent.Enqueue((now,line));
            while(recent.Count>0 && recent.Peek().time<now-30) recent.Dequeue();
            recentLog.AppendLine(line);
            if(recentLog.Length>24000) recentLog.Remove(0,recentLog.Length-20000);
        }
        void Notify(string s) { flashPoint=Vector3.zero; toast=s; toastEnd=Time.realtimeSinceStartup+3; }
        void Alert(string label,Vector3 where)
        {
            Notify(label);flashPoint=where;
            totals.TryGetValue(label,out int value);totals[label]=value+1;
            LogSample("Candidate "+label+" "+where.ToString("F3")+" "+Place);
        }
        static string CountValue(ProfilerRecorder p)=>p.Valid && p.Count>0 && p.LastValue>=0?p.LastValue.ToString():"n/a";
        void Tracking(bool value)
        {
            if(tracking==value) return;
            tracking=value;
            if(value)
            {
                draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
                passes=ProfilerRecorder.StartNew(ProfilerCategory.Render,"SetPass Calls Count");
                tris=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Triangles Count");
                graphics=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"Gfx Used Memory");
            }
            else { draws.Dispose();passes.Dispose();tris.Dispose();graphics.Dispose(); }
        }
        void Stats()
        {
            float dt=Time.unscaledDeltaTime;
            if(dt<=0) return;
            sessionFrames++;sessionSeconds+=dt;
            graph[cursor++%graph.Length]=dt;
            frames=Mathf.Min(frames+1,graph.Length);
            if(nextStats>Time.realtimeSinceStartup) return;
            nextStats=Time.realtimeSinceStartup+1;
            Array.Copy(graph,sortedFrames,frames);
            Array.Sort(sortedFrames,0,frames);
            float all=0,tail=0;
            int q=Mathf.Max(1,Mathf.CeilToInt(frames*.01f));
            for(int i=0;i<frames;i++)
            {
                all+=sortedFrames[i];
                if(i>=frames-q) tail+=sortedFrames[i];
            }
#if UNITY_ANDROID
            thermal="n/a";
            if(tracking)
            {
                try
                {
                    using var api=new AndroidJavaClass("com.mqindil.reports.ReportProvider");
                    using var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                    using var act=unity.GetStatic<AndroidJavaObject>("currentActivity");
                    thermal=api.CallStatic<string>("battery",act);
                }
                catch(Exception) { thermal="n/a"; }
            }
#endif
            long ram=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
            string gfx=graphics.Valid && graphics.LastValue>0?(graphics.LastValue/1048576)+" MiB":"n/a";
            statLine=$"{Place}\n{frames/all:F1} FPS   1% low {q/tail:F1}   {all*1000/frames:F1} ms   Draw {CountValue(draws)}   Tris {CountValue(tris)}   SetPass {CountValue(passes)}\nUnity RAM {ram/1048576} MiB   Gfx {gfx}   Dedicated VRAM n/a   Battery {thermal}";
            LogSample(statLine.Replace('\n',' '));journal.Flush();
        }
        void ShutdownTools()
        {
            Application.logMessageReceived-=ConsoleEntry;
            Tracking(false);watcher.Release();journal?.Dispose();journal=null;
            if(toolsVisible) Time.timeScale=clockBefore;
        }
        void CloseTools()
        {
            toolsVisible=false;showJumps=false;Time.timeScale=clockBefore;
            holdStart=-2;StopMoving();lookFinger=moveFinger=-1;
        }
        void OpenTools()
        {
            toolsVisible=true;clockBefore=Time.timeScale;Time.timeScale=0;
            StopMoving();lookFinger=moveFinger=-1;
            pickGrade=confirmedGrade;pickArabic=arabic;
            pickFilm=gateScene?2:weeksCue?5:Guide==1?1:testFilm>0?testFilm:1;
        }
        bool ToolInput()
        {
            if(inspect!=Inspection.Off || journal==null) return false;
            if(keyboard!=null)
            {
                note=keyboard.text;
                if(!keyboard.active) keyboard=null;
            }
            if(Input.touchCount<3) holdStart=-1;
            else if(holdStart!=-2)
            {
                if(holdStart<0) holdStart=Time.realtimeSinceStartup;
                if(Time.realtimeSinceStartup-holdStart>1.1f)
                {
                    holdStart=-2;
                    if(toolsVisible) CloseTools(); else OpenTools();
                }
                return true;
            }
            if(soaking && sheet==null)
            {
                soaking=false;
                Notify("Test saved locally");
            }
            Tracking(live || sheet!=null);
            if(!toolsVisible && !applicationPaused)
            {
                Stats();
                if(tracking && !free) watcher.Poll(this,Alert);
            }
            if(toolsVisible) return true;
            if(Input.touchCount>0)
            {
                var p=Input.GetTouch(0).position;
                float k=Mathf.Min(Screen.width/1280f,Screen.height/720f);
                if(p.x>=Screen.width-140*k && p.y<=Screen.height*.67f && p.y>=Screen.height*.67f-101*k) return true;
            }
            if(!free) return false;
            for(int i=0;i<Input.touchCount;i++)
            {
                var touch=Input.GetTouch(i);
                Vector2 delta=touch.deltaPosition/Screen.height;
                if(touch.position.x<Screen.width*.5f)
                    freeEye+=Quaternion.Euler(0,freeYaw,0)*new Vector3(delta.x,0,delta.y)*7;
                else { freeYaw+=delta.x*110;freePitch=Mathf.Clamp(freePitch-delta.y*95,-87,87); }
            }
            return true;
        }
        string FullSummary()
        {
            var result=new StringBuilder();
            result.AppendLine("Zar3a "+Application.version+" / "+Application.unityVersion+" / "+Place);
            result.AppendLine(SystemInfo.deviceModel+" / "+SystemInfo.operatingSystem+" / "+SystemInfo.graphicsDeviceName+" "+Screen.width+"x"+Screen.height);
            result.AppendLine($"Active sample {sessionSeconds:F1}s mean {sessionFrames/Mathf.Max(sessionSeconds,.001f):F1} FPS");
            result.AppendLine("Mesh samples, body bounds, locomotion, visibility and cue overlap are heuristics. Collider-free occluders, exact lip sync and Android TTS timing are unverified. Gfx memory is not dedicated VRAM.");
            foreach(var item in totals) result.AppendLine(item.Key+" "+item.Value);
            foreach(string entry in soaks) result.AppendLine(entry);
            if(sheet!=null) result.AppendLine(PhoneSummary());
            result.AppendLine("Bugs "+bugCount+" / "+note);
            result.AppendLine("Only live overlay or soak periods include mesh and camera monitoring. Other periods keep basic timing and console events.");
            return result.ToString();
        }
        IEnumerator CaptureBug()
        {
            capturing=true;
            string file=Path.Combine(sessionRoot,"bug-"+(++bugCount).ToString("000"));
            var text=new StringBuilder(FullSummary());
            foreach(var item in recent) if(Time.realtimeSinceStartup-item.time<=30) text.AppendLine(item.line);
            File.WriteAllText(file+".txt",text.ToString());
            yield return new WaitForEndOfFrame();
            Texture2D shot=null;
            try
            {
                shot=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
                shot.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);shot.Apply();
                File.WriteAllBytes(file+".jpg",shot.EncodeToJPG(88));
                LogSample("Bug "+bugCount+" "+note);note="";
                Notify("Bug "+bugCount+" saved locally");
            }
            catch(Exception e) { Notify(e.GetType().Name); }
            finally { if(shot) Destroy(shot);capturing=false; }
        }
        void ExportSession()
        {
            if(capturing) return;
            try
            {
                journal.Flush();sheet?.Flush();
                File.WriteAllText(Path.Combine(sessionRoot,"summary.txt"),FullSummary());
                string dest=Path.Combine(Application.temporaryCachePath,"zar3a-"+Guid.NewGuid().ToString("N")+".zip");
                using(var archive=ZipFile.Open(dest,ZipArchiveMode.Create))
                    foreach(string f in Directory.GetFiles(sessionRoot))
                        archive.CreateEntryFromFile(f,Path.GetFileName(f),System.IO.Compression.CompressionLevel.Fastest);
#if UNITY_ANDROID
                using var api=new AndroidJavaClass("com.mqindil.reports.ReportProvider");
                using var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var act=unity.GetStatic<AndroidJavaObject>("currentActivity");
                api.CallStatic("share",act,dest);
#endif
                Notify("Saved locally. Share only with a trusted recipient.");
            }
            catch(Exception e) { Notify("Use Copy report. "+e.GetType().Name); }
        }
    }
}
#endif

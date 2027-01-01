#if DEVELOPMENT_BUILD && (UNITY_ANDROID || ZAR3A_CAPTURE) && !UNITY_EDITOR
using UnityEngine;
using Unity.Profiling;
using System.IO;
using System.Globalization;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // Adult-only test control. Five taps at the top centre while paused.
        int unlockTaps;
        float lastUnlock;
        bool diagnosticOpen;
        StreamWriter sheet;
        ProfilerRecorder apxDraw,apxSet,apxTris,apxGraphics;
        int measured,peakDraw,peakSet,peakTris;
        long peakGraphics;
        float playSeconds;
        string lastReport;
        readonly int[] timings=new int[10002];

        void PhoneProbe()
        {
            if(mode==ScreenMode.Pause && !completionOpen && Input.touchCount==1)
            {
                var touch=Input.GetTouch(0);
                if(touch.phase==TouchPhase.Began && touch.position.y>Screen.height*.86f &&
                   Mathf.Abs(touch.position.x-Screen.width*.5f)<Screen.width*.17f)
                {
                    if(Time.unscaledTime-lastUnlock>1) unlockTaps=0;
                    lastUnlock=Time.unscaledTime;
                    if(++unlockTaps>=5)
                    {
                        diagnosticOpen=!diagnosticOpen;
                        unlockTaps=0;
                    }
                }
            }
            if(sheet==null || mode!=ScreenMode.Play || skipPhoneFrame ||
               Time.unscaledDeltaTime<=0) return;
            float dt=Time.unscaledDeltaTime;
            int tenth=Mathf.Min(10001,Mathf.RoundToInt(dt*10000));
            timings[tenth]++;
            measured++;
            playSeconds+=dt;
            int calls=apxDraw.Valid?(int)apxDraw.LastValue:-1;
            int passes=apxSet.Valid?(int)apxSet.LastValue:-1;
            int tris=apxTris.Valid?(int)apxTris.LastValue:-1;
            long gfx=apxGraphics.Valid?apxGraphics.LastValue:-1;
            peakDraw=Mathf.Max(peakDraw,calls);
            peakSet=Mathf.Max(peakSet,passes);
            peakTris=Mathf.Max(peakTris,tris);
            peakGraphics=System.Math.Max(peakGraphics,gfx);
            sheet.WriteLine(System.FormattableString.Invariant($"{measured},{dt*1000:F3},{calls},{passes},{tris},{gfx}"));
            if(measured%150==0) sheet.Flush();
            if(playSeconds>=600) EndProbe();
        }

        void BeginProbe(SliceLighting.Path path)
        {
            EndProbe();
            SliceLighting.Set(path);
            System.Array.Clear(timings,0,timings.Length);
            measured=peakDraw=peakSet=peakTris=0;
            playSeconds=0;
            peakGraphics=0;
            string name="APX-"+path+"-"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss",CultureInfo.InvariantCulture)+".csv";
            sheet=new StreamWriter(Path.Combine(sessionRoot,name));
            sheet.WriteLine("sample,frame_ms,draw_calls,setpass,triangles,gfx_used_bytes");
            apxDraw=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
            apxSet=ProfilerRecorder.StartNew(ProfilerCategory.Render,"SetPass Calls Count");
            apxTris=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Triangles Count");
            apxGraphics=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"Gfx Used Memory");
            diagnosticOpen=false;
            skipPhoneFrame=true;
            if(mode==ScreenMode.Pause) Resume();
        }

        string PhoneSummary()
        {
            string Quantile(int pct)
            {
                int left=(measured*pct+99)/100;
                for(int j=0;j<timings.Length;j++)
                    if((left-=timings[j])<=0) return j==10001?">1000":(j*.1f).ToString("F1",CultureInfo.InvariantCulture);
                return "n/a";
            }
            string gpu=peakGraphics>0?(peakGraphics/1048576f).ToString("F1",CultureInfo.InvariantCulture):"n/a";
            return System.FormattableString.Invariant($"APX-02 {Application.version} {SliceLighting.Active} {playSeconds:F1}s {measured/Mathf.Max(.001f,playSeconds):F2} FPS p50={Quantile(50)}ms p95={Quantile(95)}ms maxDraw={peakDraw} maxSetPass={peakSet} maxTris={peakTris} peakGfxMiB={gpu}");
        }

        void EndProbe()
        {
            if(sheet==null) return;
            lastReport=PhoneSummary();
            soaks.Add(lastReport);
            sheet.Dispose();
            sheet=null;
            apxDraw.Dispose();
            apxSet.Dispose();
            apxTris.Dispose();
            apxGraphics.Dispose();
        }
        void Diagnostics(Rect r)
        {
            Fill(Full,Ink);
            Button(Area(r,.08f,.2f,.25f,.18f),981,null,"L-DYN",()=>BeginProbe(SliceLighting.Path.Dynamic));
            Button(Area(r,.375f,.2f,.25f,.18f),982,null,"L-BAKE",()=>BeginProbe(SliceLighting.Path.Baked));
            Button(Area(r,.67f,.2f,.25f,.18f),983,null,"L-MIX",()=>BeginProbe(SliceLighting.Path.Mixed));
            string caption=sheet!=null?$"{(int)playSeconds}s / 600s":"APX-02";
            DrawText(Area(r,.24f,.43f,.52f,.12f),null,caption,.06f*r.height,Sand,true);
            Button(Area(r,.12f,.63f,.35f,.16f),985,null,reportCaption,CopyPhoneReport);
            Button(Area(r,.53f,.63f,.35f,.16f),984,null,"Back",()=>diagnosticOpen=false);
        }
    }
}
#endif

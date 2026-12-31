using System;
using System.Collections;
using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // A separate file keeps the watchdog independent of Unity's log buffering.
        static bool PairsOnly => Environment.GetEnvironmentVariable("MS03_PAIRS")=="1";
        static void ShotEvent(string message)
        {
            string path=System.IO.Path.Combine(Environment.GetEnvironmentVariable("CAPTURE_DIR"),"shots.txt");
            System.IO.File.AppendAllText(path,$"{message} frame={Time.frameCount} t={Time.realtimeSinceStartup:F2}\n");
        }

        // Compare the same shot, never a camera derived from a moving NPC.
        static bool HomePair => Environment.GetEnvironmentVariable("HOME_PAIR")=="1";
        static readonly Vector3 TetaMark=new(5.9f,.024f,3.5f);
        static readonly Quaternion TetaTurn=Quaternion.Euler(0,-123,0);
        bool portraitLock;
        void CheckLens(string label)
        {
            var sun=RenderSettings.sun;
            var cam=view.transform;
            string pose=cam.position.ToString("F5")+cam.rotation.ToString("F5")+view.fieldOfView.ToString("F4");
            string light=sun.transform.rotation.ToString("F5")+sun.color.ToString("F5")+sun.intensity.ToString("F4")+RenderSettings.ambientSkyColor.ToString("F5")+SliceLighting.Active;
            ShotEvent("match "+label+" "+pose+" "+light);
        }

        bool exhibition;
        Vector3 photo_eye,photo_focus;
        float photo_lens;
        void SliceLens()
        {
            if(!exhibition) return;
            if(portraitLock)
            {
                neighbours[1].SetPositionAndRotation(TetaMark,TetaTurn);
                residents[1].ResetPose();
                residents[1].Idle(0,0);
            }
            view.transform.SetPositionAndRotation(photo_eye,Quaternion.LookRotation(photo_focus-photo_eye));
            view.fieldOfView=photo_lens;
            Shader.SetGlobalVector(SightLine,Vector4.zero);
            foreach(var c in GetComponentsInChildren<Canvas>()) c.enabled=false;
        }

        IEnumerator RoomProof(Action<string> snap)
        {
            exhibition=true;
            bool upper=inspect==Inspection.Bedroom;
            if(HomePair && upper)
            {
                SliceLighting.Set(SliceLighting.Path.Dynamic);
                SetLightingPreset(MaadiTimeOfDay.Morning,0);
            }
            Vector3 anchor=upper?Bedroom.Upstairs:Bedroom.Origin;
            photo_eye=anchor+(upper?new Vector3(-1.99f,1.83f,1.79f):new Vector3(-.59f,1.45f,-.53f));
            photo_focus=anchor+(upper?new Vector3(-1.98f,1.18f,3.82f):new Vector3(-2.17f,1.06f,1.53f));
            photo_lens=upper?68:55;
            for(int settle=0;settle<6;settle++) yield return new WaitForEndOfFrame();
            if(HomePair && upper) CheckLens("Upper");
            snap(upper?"Upper":"Counter");
        }
        IEnumerator SliceProof(Action<string> snap)
        {
            exhibition=true;
            var frame=new WaitForEndOfFrame();
            foreach(int grade in new[]{1,3,5})
            {
                ShotEvent("begin Pupil"+grade);
                confirmedGrade=grade;
                FitPupil();
                photo_focus=hero.position+Vector3.up*PupilHeight*.51f;
                photo_eye=photo_focus+(hero.forward+.18f*hero.right)*2.85f+Vector3.up*.12f;
                photo_lens=33;
                for(int j=0;j<5;j++) yield return frame;
                snap("Pupil"+grade);
                if(PairsOnly) continue;
                ShotEvent("begin Portrait"+grade);
                photo_focus=hero.position+Vector3.up*(PupilHeight-.197f);
                photo_eye=photo_focus+hero.forward*.84f+hero.right*.19f;
                photo_lens=34;
                yield return frame;
                yield return frame;
                snap("Portrait"+grade);
            }
        }
        IEnumerator GardenProof(Action<string> snap)
        {
            exhibition=true;
            var frame=new WaitForEndOfFrame();
#if DEVELOPMENT_BUILD
            using var calls=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render,"Draw Calls Count");
            using var tris=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render,"Triangles Count");
            var dir=System.Environment.GetEnvironmentVariable("CAPTURE_DIR");
            using var data=new System.IO.StreamWriter(System.IO.Path.Combine(dir,"APX.csv"));
            data.WriteLine("variant,preset,view,drawCalls,triangles");
#endif
            // Freeze the ambient walk cycle at the same pose for all modes.
            // The three controller waypoints still run through the real game.
            float oldRate=Time.timeScale;
            Time.timeScale=0;
            var stops=new Vector3[]{new(-2.87f,.03f,.12f),new(-2.87f,.03f,1.22f),new(-2.87f,.03f,2.27f)};
            foreach(SliceLighting.Path scenario in Enum.GetValues(typeof(SliceLighting.Path)))
            {
#if !DEVELOPMENT_BUILD
                if(PairsOnly && scenario!=SliceLighting.Path.Dynamic) continue;
#endif
                SliceLighting.Set(scenario);
                string variant=scenario==SliceLighting.Path.Dynamic?"L-DYN":scenario==SliceLighting.Path.Baked?"L-BAKE":"L-MIX";
                foreach(MaadiTimeOfDay light in Enum.GetValues(typeof(MaadiTimeOfDay)))
                {
                    SetLightingPreset(light,0);
                    for(int camera=0;camera<3;camera++)
                    {
                        string shot=variant+(camera==0?"Yard":camera==1?"House":"Pool")+light;
#if !DEVELOPMENT_BUILD
                        if(PairsOnly && shot!="L-DYNYardMorning" && shot!="L-DYNHouseSunset") continue;
#endif
                        ShotEvent("begin "+shot);
                        SetInspectionPose(stops[camera],0);
                        photo_eye=camera switch {0=>new(-.71f,2.09f,-.42f),1=>new(.71f,2.72f,.23f),_=>Pool+new Vector3(.66f,1.38f,-1.44f)};
                        photo_focus=camera switch {0=>SoilCentre,1=>Bedroom.Origin+new Vector3(0,3.18f,3.63f),_=>Pool};
                        photo_lens=camera==2?49:camera==1?54:55;
                        for(int settle=0;settle<6;settle++) yield return frame;
#if DEVELOPMENT_BUILD
                        // A recorder can briefly return zero. Keep the same pose
                        // until both counters arrive together, or fail explicitly.
                        for(int retry=0;retry<12 && (calls.LastValue<=0 || tris.LastValue<=0);retry++)
                            yield return frame;
                        long draws=calls.LastValue, triangles=tris.LastValue;
                        if(draws<=0 || triangles<=0) throw new InvalidOperationException("No counters "+shot);
                        data.WriteLine($"{variant},{light},{camera},{draws},{triangles}");
                        data.Flush();
                        ShotEvent($"done {shot} draws={draws} tris={triangles}");
#else
                        snap(shot);
#endif
#if DEVELOPMENT_BUILD
                        if(scenario==SliceLighting.Path.Dynamic && light==MaadiTimeOfDay.Afternoon)
                        {
                            using var file=new System.IO.StreamWriter(System.IO.Path.Combine(dir,"APX-scene"+camera+".csv"));
                            file.WriteLine("mesh,host,triangles,material");
                            foreach(var r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                            {
                                if(!r.enabled || !r.isVisible || !r.sharedMaterial) continue;
                                var m=r is SkinnedMeshRenderer skin?skin.sharedMesh:r.TryGetComponent<MeshFilter>(out var mf)?mf.sharedMesh:null;
                                if(m) file.WriteLine($"{m.name},{r.name},{m.GetIndexCount(0)/3},{r.sharedMaterial.name}");
                            }
                        }
#endif
                    }
                }
            }
            Time.timeScale=oldRate;
            SliceLighting.Set(SliceLighting.Path.Dynamic);
            if(Debug.isDebugBuild) yield break;
            if(!PairsOnly)
            {
                ShotEvent("begin Veranda");
                photo_eye=new Vector3(-6.27f,5.79f,1.72f);
                photo_focus=Bedroom.Origin+new Vector3(0,3.21f,3.52f);
                photo_lens=59;
                SetLightingPreset(MaadiTimeOfDay.Sunset,0);
                for(int j=0;j<6;j++) yield return frame;
                if(HomePair) CheckLens("Veranda");
                snap("Veranda");
                if(HomePair)
                {
                    SetLightingPreset(MaadiTimeOfDay.Morning,0);
                    for(int j=0;j<6;j++) yield return frame;
                    CheckLens("VerandaMorning");
                    snap("VerandaMorning");
                }
                SetLightingPreset(MaadiTimeOfDay.Afternoon,0);
                ShotEvent("begin Bench");
                photo_focus=new Vector3(5.55f,.59f,5.66f);
                photo_eye=photo_focus+new Vector3(-1.12f,.67f,-2.1f);
                photo_lens=38;
                for(int j=0;j<5;j++) yield return frame;
                snap("Bench");
                ShotEvent("begin Bracts");
                photo_focus=new Vector3(-1.38f,2.52f,StreetDetails.GateZ+.4f);
                photo_eye=photo_focus+new Vector3(.52f,.22f,2.32f);
                photo_lens=43;
                for(int j=0;j<5;j++) yield return frame;
                snap("Bracts");
            }
            ShotEvent("begin Crown");
            SetLightingPreset(MaadiTimeOfDay.Afternoon,0);
            photo_focus=Canopy.PatioTrees[0]+Vector3.up*3.41f;
            photo_eye=photo_focus+new Vector3(3.74f,-.65f,.54f);
            photo_lens=46;
            for(int j=0;j<6;j++) yield return frame;
            snap("Crown");
            for(int i=0;i<residents.Count;i++)
            {
                Transform actor=neighbours[i];
                if(HomePair && actor.name=="Grandma")
                {
                    portraitLock=true;
                    SetLightingPreset(MaadiTimeOfDay.Afternoon,0);
                    // Advance beyond the eyelid transition on the fixed capture clock.
                    for(int j=0;j<9;j++) yield return frame;
                    foreach(bool far in new[]{false,true})
                    {
                        string label=far?"GrandmaFar":"Grandma";
                        ShotEvent("begin "+label);
                        photo_focus=TetaMark+Vector3.up*1.38f;
                        photo_eye=photo_focus+TetaTurn*new Vector3(.21f,0,1.14f)*(far?3:1);
                        photo_lens=far?15:36;
                        for(int j=0;j<6;j++) yield return frame;
                        long faces=(long)residents[i].Skin.sharedMesh.GetIndexCount(0)/3;
                        if(far?faces>3000:faces<4000) throw new InvalidOperationException("Wrong LOD "+label);
                        ShotEvent(label+" triangles="+faces);
                        CheckLens(label);
                        snap(label);
                    }
                    portraitLock=false;
                    continue;
                }
                ShotEvent("begin "+actor.name);
                photo_focus=actor.position+Vector3.up*(i==0?.89f:i==1?1.38f:1.48f);
                photo_eye=photo_focus+actor.forward*1.14f+actor.right*.21f;
                photo_lens=36;
                for(int j=0;j<6;j++) yield return frame;
                snap(actor.name);
            }
        }
    }
}

#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        public enum Inspection
        {
            Off, LobbyPlay, LobbyMap, LobbyInventory, LobbyProgress, LobbyChallenge,
            Bedroom, Staircase, Hall, Arrival, CleaningDemo, Cleaning, Sorting, PumpDemo,
            PlantingDemo, Dig, Fill, Water, WasteDemo, Resume, BeanDemo, HarvestDemo, FullMap, FullInventory, LocalReady, Kitchen, LobbyProfile, LobbyBack, LunchDemo
        }

        Inspection inspect;
        int inspectStep;
        bool capturePending;
        float previousDelta;

        // Only shadows PlayerPrefs inside GardenGame in development. Choose the store
        // before language migration, legacy reads, story deserialization or autosave.
        static class PlayerPrefs
        {
            static Dictionary<string,int> numbers;
            static Dictionary<string,string> records;
            public static void Begin(bool isolated)
            {
                numbers=isolated?new():null;
                records=isolated?new():null;
            }
            public static int GetInt(string key,int fallback=0)=>numbers==null?
                UnityEngine.PlayerPrefs.GetInt(key,fallback):numbers.TryGetValue(key,out var n)?n:fallback;
            public static string GetString(string key)=>records==null?
                UnityEngine.PlayerPrefs.GetString(key):records.TryGetValue(key,out var s)?s:string.Empty;
            public static bool HasKey(string key)=>records==null?
                UnityEngine.PlayerPrefs.HasKey(key):records.ContainsKey(key)||numbers.ContainsKey(key);
            public static void SetInt(string key,int value)
            {
                if(numbers==null) UnityEngine.PlayerPrefs.SetInt(key,value);
                else numbers[key]=value;
            }
            public static void SetString(string key,string value)
            {
                if(records==null) UnityEngine.PlayerPrefs.SetString(key,value);
                else records[key]=value;
            }
            public static void Save() { if(records==null) UnityEngine.PlayerPrefs.Save(); }
        }

        void PrepareInspection()
        {
            string name=null;
            var args=System.Environment.GetCommandLineArgs();
            for(int i=1;i<args.Length-1;i++)
            {
                if(args[i]=="-streetInspect") name=args[i+1];
                if(args[i]=="-streetStep") int.TryParse(args[i+1],out inspectStep);
            }
#if UNITY_EDITOR
            const string key="GrowingStreet.Inspect";
            if(UnityEditor.SessionState.GetString(key,"")!="")
            {
                name=UnityEditor.SessionState.GetString(key,"");
                inspectStep=UnityEditor.SessionState.GetInt(key+".step",1);
                UnityEditor.SessionState.EraseString(key);
            }
#endif
            PlayerPrefs.Begin(!string.IsNullOrEmpty(name));
            if(string.IsNullOrEmpty(name)) return;
            if(!System.Enum.TryParse(name,true,out inspect) || !System.Enum.IsDefined(typeof(Inspection),inspect)
                || inspect==Inspection.Off)
            {
                Debug.LogError("Unknown street inspection. This session has temporary saves only.");
                inspect=Inspection.Off;
                return;
            }
            var task=inspect switch {
                Inspection.BeanDemo or Inspection.HarvestDemo or Inspection.LunchDemo=>TaskId.Done,
                Inspection.LobbyInventory or Inspection.FullInventory or Inspection.Dig=>TaskId.Dig,
                Inspection.LobbyProgress or Inspection.WasteDemo=>TaskId.Collection,
                Inspection.Arrival or Inspection.CleaningDemo=>TaskId.Garden,
                Inspection.Cleaning or Inspection.Resume=>TaskId.Pickup,
                Inspection.Sorting=>TaskId.Sort,
                Inspection.PumpDemo=>TaskId.Pool,
                Inspection.PlantingDemo=>TaskId.PlantKit,
                Inspection.Fill=>TaskId.Fill,
                Inspection.Water=>TaskId.Irrigate,
                _=>TaskId.Door
            };
            var seed=new Restoration {task=task,sorted=task>=TaskId.Pool?63:0,carried=task==TaskId.Sort?1:-1};
            if(task==TaskId.Done)
            {
                seed.delivered=4;
                if(inspect==Inspection.LunchDemo) PlayerPrefs.SetInt(CompletedKey,2);
                if(inspect==Inspection.HarvestDemo) PlayerPrefs.SetInt("bed1",6);
            }
            if(!seed.Valid()) throw new System.InvalidOperationException("Invalid inspection state");
            PlayerPrefs.SetString(StoryKey,JsonUtility.ToJson(seed));
            capturePending=true;
            previousDelta=Time.captureDeltaTime;
            Time.captureDeltaTime=1f/60;
        }

        void EndCapture()
        {
            if(!capturePending) return;
            capturePending=false;
            Time.captureDeltaTime=previousDelta;
        }

        void OnDisable()=>EndCapture();

        void SetInspectionPose(Vector3 at,float angle,float tilt=17)
        {
            body.enabled=false;
            hero.SetPositionAndRotation(at,Quaternion.Euler(0,angle,0));
            body.enabled=true;
            ResetBoom();
            hamza.ResetSteps();
            Physics.SyncTransforms();
            RouteToGoal(false);
            desiredYaw=yaw=angle;
            desiredPitch=pitch=tilt;
        }

        IEnumerator RunInspection()
        {
            if(inspect==Inspection.Off) yield break;
            try
            {
                bool demo=inspect is Inspection.CleaningDemo or Inspection.PlantingDemo
                    or Inspection.PumpDemo or Inspection.WasteDemo or Inspection.BeanDemo or Inspection.HarvestDemo or Inspection.LunchDemo;
                if(inspect<=Inspection.LobbyChallenge)
                {
                    SelectPage((LobbyPage)((int)inspect-(int)Inspection.LobbyPlay));
                }
                else if(inspect is Inspection.LobbyProfile or Inspection.LobbyBack)
                {
                    SelectPage(LobbyPage.Play);
                    stageAngle=inspect==Inspection.LobbyBack?212:122;
                }
                else if(inspect is Inspection.FullMap or Inspection.FullInventory or Inspection.LocalReady)
                {
                    SelectPage(inspect==Inspection.FullMap?LobbyPage.Map:
                        inspect==Inspection.FullInventory?LobbyPage.Inventory:LobbyPage.Challenge);
                    OpenCategory();
                }
                else if(inspect==Inspection.LunchDemo)
                {
                    StartMarket();
                    body.enabled=false;
                    hero.position=StreetDetails.Stand+new Vector3(0,.035f,1.41f);
                    body.enabled=true;
                    Physics.SyncTransforms();
                    WatchLunch();
                }
                else if(inspect is Inspection.BeanDemo or Inspection.HarvestDemo)
                {
                    StartGarden();
                    WatchBed();
                }
                else
                {
                    StartStory();
                    switch(inspect)
                    {
                        case Inspection.Bedroom: SetInspectionPose(Bedroom.Wake,90); break;
                        case Inspection.Staircase:
                            SetInspectionPose(Bedroom.Origin+new Vector3(0,Bedroom.Rise*.5f+.036f,Bedroom.FlightZ),-90,27);
                            break;
                        case Inspection.Kitchen:
                            SetInspectionPose(Bedroom.Origin+new Vector3(.12f,.035f,-.12f),-51,14);
                            break;
                        case Inspection.Hall: SetInspectionPose(hallExit+Vector3.up*.035f,59); break;
                        case Inspection.Arrival: SetInspectionPose(Arrival+Vector3.back*2.15f,0); break;
                        case Inspection.Cleaning:
                            piece=1;
                            SetInspectionPose(Pieces[1]+new Vector3(0,.035f,-.80f),0,29);
                            break;
                        case Inspection.Resume:
                            Checkpoint(TaskId.Pickup,1);
                            string good=PlayerPrefs.GetString(StoryKey);
                            // Explicit invalid version, independent of serializer defaults.
                            PlayerPrefs.SetString(StoryKey,JsonUtility.ToJson(new Restoration{version=-1}));
                            if(LoadStory().task!=TaskId.Pickup) throw new System.InvalidOperationException("Fallback failed");
                            PlayerPrefs.SetString(StoryKey,good);
                            Home();
                            story=LoadStory();
                            if(Step!=TaskId.Sort || story.carried!=1) throw new System.InvalidOperationException("Resume failed");
                            StartStory();
                            break;
                        default:
                            SetInspectionPose(Goal+Vector3.up*.034f,Step==TaskId.Pool?-90:Step==TaskId.Fill?180:0,23);
                            if(Needed!=Tool.Hand) Equip(Needed);
                            if(demo || inspect==Inspection.Sorting) UseStory();
                            break;
                    }
                }

                if(demo)
                {
                    for(int i=0;i<480 && demonstration==null;i++) yield return null;
                    if(demonstration==null) throw new System.InvalidOperationException("Lesson entry failed");
                }
                for(int i=0;i<45;i++) yield return null;
                if(inspect==Inspection.Sorting && mode!=ScreenMode.Sorting)
                    throw new System.InvalidOperationException("Sorting entry failed");
                if(onMission && destination && destination.gameObject.activeSelf)
                {
                    // Probe one objective without running another route-selection tick.
                    Vector3 anchor=destination.position, start=hero.position;
                    var saved=view.transform.rotation;
                    body.enabled=false;
                    try
                    {
                        for(int i=1;i<=4;i++)
                        {
                            view.transform.rotation=Quaternion.Euler(15,i*90,0);
                            hero.position=start+Vector3.right*(.075f*(i-2));
                            UpdateDestination();
                            if(destination.gameObject.activeSelf && (destination.position-anchor).sqrMagnitude>1e-7f)
                                throw new System.InvalidOperationException("Camera or player moved the destination");
                        }
                    }
                    finally
                    {
                        view.transform.rotation=saved;
                        hero.position=start;
                        body.enabled=true;
                        Physics.SyncTransforms();
                        UpdateDestination();
                    }
                }
                ReportInspection();
                EndCapture();
                yield return SaveFrame();
            }
            finally { EndCapture(); }
        }

        void SetInspectionStep(LessonSequence sequence)
        {
            inspectStep=Mathf.Clamp(inspectStep,1,sequence.Count);
            for(int i=1;i<inspectStep;i++) { sequence.Tick(30); sequence.Next(); }
            sequence.Tick(sequence.Duration*(sequence.Result?.93f:.58f));
        }

        void ReportInspection()
        {
            string action=demonstration!=null?demonstration.Current.motion.ToString():
                busy?"Action":inLobby?"Present":hamza.Pace<.05f?"Idle":walkSpeed>.75f?"Run":"Walk";
            var target=onMission?MarkerAnchor:Vector3.zero;
            string marker=destination && destination.gameObject.activeSelf?destination.position.ToString("F3"):"hidden";
            string render="";
#if UNITY_EDITOR
            render=$" draws={UnityEditor.UnityStats.drawCalls} triangles={UnityEditor.UnityStats.triangles}";
#endif
            Debug.Log($"[Street] {inspect} scene={gameObject.scene.name} screen={mode} page={page} "+
                $"mission={(story.Restored?2:1)} objective={Step} player={hero.position:F3} target={target:F3} "+
                $"marker={marker} camera={view.transform.position:F3} animation={action} tool={tool} "+
                $"checkpoint={LoadStory().task} carried={story.carried} deposits={story.Deposits} "+
                $"frameMs={Time.unscaledDeltaTime*1000:F2} fixedCapture={capturePending} "+
                $"allocated={UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()}"+render);
        }

        // A raw 24-bit TGA avoids optional capture packages. Read only after the
        // game view has drawn the HUD. No camera rerender, files outside Assets.
        IEnumerator SaveFrame()
        {
            yield return new WaitForEndOfFrame();
            int w=Screen.width,h=Screen.height;
            var frame=new Texture2D(w,h,TextureFormat.RGB24,false);
            try
            {
                frame.ReadPixels(new Rect(0,0,w,h),0,0,false);
                var pixels=frame.GetRawTextureData();
                for(int i=0;i<pixels.Length;i+=3)
                    (pixels[i],pixels[i+2])=(pixels[i+2],pixels[i]);
                var folder=Path.Combine(Application.persistentDataPath,"StreetChecks");
                Directory.CreateDirectory(folder);
                var path=Path.Combine(folder,$"{inspect}-{inspectStep}-{w}x{h}-{Time.frameCount}.tga");
                using var writer=new BinaryWriter(File.Create(path));
                writer.Write(new byte[]{0,0,2,0,0,0,0,0,0,0,0,0});
                writer.Write((ushort)w);
                writer.Write((ushort)h);
                writer.Write((byte)24);
                writer.Write((byte)0);
                writer.Write(pixels);
                Debug.Log("[Street] Frame "+path);
            }
            finally { Destroy(frame); }
        }
    }
}
#endif

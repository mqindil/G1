using System;
using System.IO;
using GrowingStreet;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Input;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Only the review session can enter or record this film. No game flow is changed.
sealed class PlasticPreviewWindow : EditorWindow
{
    GardenGame game;
    RecorderController recorder;
    RecorderControllerSettings settings;
    ImageRecorderSettings images;
    string output;
    int frame;
    double deadline;
    bool recording,manual;
    int captureFrame,lastUnityFrame;
    float captureDelta;
    RenderTexture target;
    Texture2D pixels;

    [MenuItem("Growing Street/Plastic film preview")]
    static void Open()=>GetWindow<PlasticPreviewWindow>("Plastic film");

    void OnEnable()=>EditorApplication.update+=Refresh;

    void OnDisable()
    {
        EditorApplication.update-=Refresh;
        Finish(false);
    }

    void OnGUI()
    {
        EditorGUILayout.HelpBox("Review only. Three cuts, 10 seconds, 1280 x 720, 30 fps. No progress writes.",MessageType.Info);
        using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            if(GUILayout.Button("Open isolated preview"))
            {
                if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                EditorSceneManager.OpenScene("Assets/Scenes/Courtyard.unity");
                SessionState.SetString("GrowingStreet.Inspect","PlasticPreview");
                SessionState.SetInt("GrowingStreet.Inspect.step",1);
                EditorApplication.EnterPlaymode();
            }
        using(new EditorGUI.DisabledScope(!game || !game.PlasticPreviewReady || game.PlasticPreviewFailed || recording))
        {
            int selected=EditorGUILayout.IntSlider("Frame",frame,0,PlasticFilmTiming.Frames-1);
            if(selected!=frame)
            {
                frame=selected;
                game.HoldPlasticPreview();
                game.SamplePlasticPreview(frame);
            }
            if(GUILayout.Button("Play full preview")) game.ArmPlasticPreview();
            if(GUILayout.Button("Hold and return to start"))
            {
                game.HoldPlasticPreview();
                game.SamplePlasticPreview(frame=0);
            }
            if(GUILayout.Button("Record camera PNG sequence")) Record();
            if(GUILayout.Button("Export exact camera PNGs (fallback)")) BeginManual();
        }
        if(recording && GUILayout.Button("Cancel recording")) Finish(false);
        if(!string.IsNullOrEmpty(output)) EditorGUILayout.SelectableLabel(output);
    }

    void Refresh()
    {
        if(!EditorApplication.isPlaying)
        {
            if(recording) Finish(false);
            game=null;
        }
        else
        {
            if(!game) game=FindFirstObjectByType<GardenGame>();
            if(recording)
            {
                if(!game || game.PlasticPreviewFailed || EditorApplication.timeSinceStartup>deadline) Finish(false);
                else if(manual) ManualFrame();
                else if(!recorder.IsRecording()) Finish(true);
            }
        }
        Repaint();
    }

    void Record()
    {
        if(!game || !game.PlasticPreviewReady || game.PlasticPreviewFailed || recording) return;
        try
        {
            // Use a fresh output directory so an aborted take cannot borrow old frames.
            output=Path.GetFullPath(Path.Combine("Recordings","PlasticPreview",DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff")));
            Directory.CreateDirectory(output);
            game.HoldPlasticPreview();
            game.SamplePlasticPreview(frame=0);
            settings=CreateInstance<RecorderControllerSettings>();
            settings.FrameRate=PlasticFilmTiming.Fps;
            settings.FrameRatePlayback=FrameRatePlayback.Constant;
            settings.CapFrameRate=true;
            settings.SetRecordModeToFrameInterval(0,PlasticFilmTiming.Frames-1);
            recorder=new RecorderController(settings);
            images=CreateInstance<ImageRecorderSettings>();
            images.name="Nile plastic review";
            images.Enabled=true;
            images.OutputFormat=ImageRecorderSettings.ImageRecorderOutputFormat.PNG;
            images.imageInputSettings=new CameraInputSettings
            {
                Source=ImageSource.TaggedCamera,
                CameraTag="MainCamera",
                OutputWidth=1280,
                OutputHeight=720
            };
            images.OutputFile=Path.Combine(output,"frame_<Frame>");
            settings.AddRecorderSettings(images);
            recorder.PrepareRecording();
            if(!recorder.StartRecording()) throw new InvalidOperationException("Recorder refused the take.");
            game.ArmPlasticPreview(true);
            recording=true;
            deadline=EditorApplication.timeSinceStartup+1800;
        }
        catch(Exception ex)
        {
            Debug.LogException(ex);
            Finish(false);
        }
    }

    void BeginManual()
    {
        if(!game || !game.PlasticPreviewReady || game.PlasticPreviewFailed || recording) return;
        captureDelta=Time.captureDeltaTime;
        manual=true;
        recording=true;
        try
        {
            output=Path.GetFullPath(Path.Combine("Recordings","PlasticPreview",
                DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff")+"_camera"));
            Directory.CreateDirectory(output);
            game.HoldPlasticPreview();
            Time.captureDeltaTime=1f/PlasticFilmTiming.Fps;
            target=new RenderTexture(1280,720,24,RenderTextureFormat.ARGB32);
            target.Create();
            pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);
            captureFrame=0;
            lastUnityFrame=-1;
            deadline=EditorApplication.timeSinceStartup+1800;
        }
        catch(Exception ex) { Debug.LogException(ex); Finish(false); }
    }

    void ManualFrame()
    {
        if(lastUnityFrame==Time.frameCount) return;
        lastUnityFrame=Time.frameCount;
        var old=RenderTexture.active;
        try
        {
            game.SamplePlasticPreview(captureFrame);
            var request=new UniversalRenderPipeline.SingleCameraRequest { destination=target };
            if(!RenderPipeline.SupportsRenderRequest(game.PlasticPreviewCamera,request))
                throw new InvalidOperationException("URP camera request unsupported.");
            RenderPipeline.SubmitRenderRequest(game.PlasticPreviewCamera,request);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,1280,720),0,0);
            pixels.Apply();
            File.WriteAllBytes(Path.Combine(output,$"frame_{captureFrame:D04}.png"),pixels.EncodeToPNG());
            captureFrame++;
            if(captureFrame>=PlasticFilmTiming.Frames)
            {
                RenderTexture.active=old;
                Finish(true);
            }
        }
        catch(Exception ex)
        {
            RenderTexture.active=old;
            Debug.LogException(ex);
            Finish(false);
        }
        finally { RenderTexture.active=old; }
    }

    void Finish(bool allowComplete)
    {
        if(game) game.HoldPlasticPreview();
        if(manual)
        {
            Time.captureDeltaTime=captureDelta;
            if(target) { target.Release(); DestroyImmediate(target); }
            if(pixels) DestroyImmediate(pixels);
            target=null;
            pixels=null;
        }
        if(recorder!=null) recorder.StopRecording();
        if(images) DestroyImmediate(images);
        if(settings) DestroyImmediate(settings);
        recorder=null;
        images=null;
        settings=null;
        if(recording)
        {
            int count=Directory.Exists(output)?Directory.GetFiles(output,"frame_*.png").Length:0;
            if(allowComplete && count==PlasticFilmTiming.Frames)
            {
                File.WriteAllText(Path.Combine(output,"unity_take.txt"),
                    "PlasticPreview\n"+(manual?"Unity URP camera request":"Unity Recorder")+"\n"+Application.unityVersion+"\n300 frames, 1280x720, 30fps\n");
                Debug.Log("Plastic preview PNG take complete. Encode and inspect before approval: "+output);
            }
            else Debug.LogWarning($"Incomplete or cancelled preview ({count} frames). Do not deliver this take.");
        }
        recording=false;
        manual=false;
    }
}

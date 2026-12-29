#if UNITY_EDITOR
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class StreetProof {
    static string Folder => Path.GetFullPath(Path.Combine(Application.dataPath,"../../proof"));
    [UnityTest, Timeout(420000)]
    public IEnumerator Courtyard() {
        Directory.CreateDirectory(Folder);
        string device = $"{Application.unityVersion} / {SystemInfo.graphicsDeviceType} / {SystemInfo.graphicsDeviceName} / {SystemInfo.graphicsDeviceVersion}";
        Debug.Log("STREET_DEVICE "+device);
        File.WriteAllText(Path.Combine(Folder,"device.txt"),device);
        Assert.AreNotEqual(UnityEngine.Rendering.GraphicsDeviceType.Null,SystemInfo.graphicsDeviceType);
        foreach(var scenario in new[]{"Arrival","Bedroom","LobbyPlay","FullMap","FirstProfile"}) {
            SessionState.SetString("GrowingStreet.Inspect",scenario);
            SessionState.SetInt("GrowingStreet.Inspect.step",1);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Courtyard.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            for (int i=0;i<50;i++) yield return null;
            Assert.AreEqual("Courtyard",SceneManager.GetActiveScene().name);
            Assert.IsNotNull(GameObject.Find("Growing Street Game"));
            var view=GameObject.Find("Follow camera").GetComponent<Camera>();
            Debug.Log($"STREET_VIEW {scenario} {view.transform.position}, mask {view.cullingMask}, {Screen.width}x{Screen.height}");
            if(scenario!="FirstProfile") {
                Capture(view,scenario);
                if(scenario=="Arrival") {
                    float initial=view.fieldOfView;
                    try {view.fieldOfView=34f; Capture(view,"Close");}
                    finally {view.fieldOfView=initial;}
                }
            }
            // Game View is optional in editor batch mode. The Linux player also
            // captures after IMGUI has drawn using the project's own inspection.
            var type=typeof(Editor).Assembly.GetType("UnityEditor.PlayModeView");
            var flags=System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;
            var get=type?.GetMethod("GetMainPlayModeView",flags|System.Reflection.BindingFlags.Static,null,System.Type.EmptyTypes,null);
            var gameView=get?.Invoke(null,null);
            if(gameView!=null && type.GetProperty("targetTexture",flags|System.Reflection.BindingFlags.Instance)?.GetValue(gameView) is RenderTexture screen && screen.IsCreated())
                Read(screen,scenario+"-editor-ui");
            // The Unity runner already fails on errors, assertions and exceptions.
            // Informational device and inspection logs are expected.
        }
    }
    static void Capture(Camera cam,string name) {
        var rt=RenderTexture.GetTemporary(1280,720,24,RenderTextureFormat.ARGB32);
        var old=cam.targetTexture;
        try { cam.targetTexture=rt; cam.Render(); Read(rt,name); }
        finally { cam.targetTexture=old; RenderTexture.ReleaseTemporary(rt); }
    }
    static void Read(RenderTexture rt,string name) {
        var prev=RenderTexture.active;
        var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        try {
            RenderTexture.active=rt;
            tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(Folder,name+".png"),tex.EncodeToPNG());
        } finally {RenderTexture.active=prev; Object.Destroy(tex);}
    }
}
#endif

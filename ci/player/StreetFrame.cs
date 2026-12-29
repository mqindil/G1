using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Installed only in the disposable Linux diagnostic player.
public sealed class StreetFrame : MonoBehaviour {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Install() {
        Application.runInBackground=true;
        var host=new GameObject("MS01 capture");
        DontDestroyOnLoad(host);
        host.AddComponent<StreetFrame>();
        Debug.Log("[MS01] installed");
    }
    IEnumerator Start() {
        Debug.Log("[MS01] started "+SceneManager.GetActiveScene().name);
        for (int i=0;i<24;i++) yield return null;
        yield return new WaitForEndOfFrame();
        var game=GameObject.Find("Growing Street Game");
        if (!game || SceneManager.GetActiveScene().name!="Courtyard") {
            Debug.LogError("[MS01] missing game");
            Application.Quit(2);
            yield break;
        }
        var active=game.GetComponent("GardenGame");
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        var current=active.GetType().GetField("inspect",flags)?.GetValue(active)?.ToString();
        var screen=active.GetType().GetField("mode",flags)?.GetValue(active)?.ToString();
        Debug.Log("[MS01] scenario="+current+" mode="+screen);
        string target=System.Environment.GetEnvironmentVariable("CAPTURE_DIR");
        if(string.IsNullOrEmpty(current)||current=="Off"||string.IsNullOrEmpty(target)) {
            Application.Quit(3);
            yield break;
        }
        var image=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
        image.Apply();
        File.WriteAllBytes(Path.Combine(target,current+".png"),image.EncodeToPNG());
        Destroy(image);
        Application.Quit(0);
    }
}

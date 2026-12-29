using System.Collections;
using System.IO;
using NUnit.Framework;
using RTLTMPro;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

public class ArabicSmoke {
    const string Arabic="زرعة: شارعنا بيكبر — 12 محطة";
    const string English="Zar3a: Our Growing Street — 12 stations";
    [UnityTest] public IEnumerator BilingualCanvas() {
        var output=Path.GetFullPath(Path.Combine(Application.dataPath,"../../rtl-proof"));
        Directory.CreateDirectory(output);
        var cam=new GameObject("Smoke camera").AddComponent<Camera>();
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color(.035f,.13f,.14f);
        cam.orthographic=true;
        var rt=new RenderTexture(1440,640,24);
        cam.targetTexture=rt;
        var canvas=new GameObject("Smoke screen",typeof(RectTransform),typeof(Canvas)).GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceCamera;
        canvas.worldCamera=cam;
        canvas.planeDistance=3f;
        var source=Resources.Load<Font>("Kufi");
        Assert.IsNotNull(source);
        var font=TMP_FontAsset.CreateFontAsset(source);
        Assert.IsNotNull(font);
        var ar=Line<RTLTextMeshPro>(canvas,font,90,64);
        ar.Farsi=false;
        ar.PreserveNumbers=true;
        ar.text=Arabic;
        ar.UpdateText();
        var en=Line<TextMeshProUGUI>(canvas,font,-85,46);
        en.color=new Color(1f,.8f,.39f);
        en.text=English;
        for(int i=0;i<8;i++) yield return null;
        Canvas.ForceUpdateCanvases();
        ar.ForceMeshUpdate(); en.ForceMeshUpdate();
        cam.Render();
        var prev=RenderTexture.active;
        RenderTexture.active=rt;
        var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
        tex.Apply();
        File.WriteAllBytes(Path.Combine(output,"RTL.png"),tex.EncodeToPNG());
        File.WriteAllText(Path.Combine(output,"device.txt"),$"{SystemInfo.graphicsDeviceType} / {SystemInfo.graphicsDeviceName} / {SystemInfo.graphicsDeviceVersion}");
        RenderTexture.active=prev;
        Object.Destroy(tex);
        cam.targetTexture=null;
        rt.Release();
        Assert.IsTrue(ar.isRightToLeftText);
        Assert.AreEqual(Arabic,ar.OriginalText);
        Assert.IsFalse(ar.isTextOverflowing || en.isTextOverflowing);
        Assert.Greater(ar.textInfo.characterCount,18);
        Assert.Greater(en.textInfo.characterCount,25);
        Assert.IsTrue(font.HasCharacters(ar.text+English));
    }
    static T Line<T>(Canvas parent,TMP_FontAsset font,float y,float size) where T:TextMeshProUGUI {
        var obj=new GameObject("Text",typeof(RectTransform));
        obj.SetActive(false);
        obj.transform.SetParent(parent.transform,false);
        var line=obj.AddComponent<T>();
        line.font=font;
        line.fontSize=size;
        line.alignment=TextAlignmentOptions.Center;
        line.rectTransform.sizeDelta=new Vector2(1390,154);
        line.rectTransform.anchoredPosition=new Vector2(0,y);
        obj.SetActive(true);
        return line;
    }
}

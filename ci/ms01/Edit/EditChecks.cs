using NUnit.Framework;
using UnityEditor;
using UnityEngine;
public class EditChecks {
    [Test] public void ProductionSceneAndAssets() {
        Assert.AreEqual("6000.0.58f2", Application.unityVersion);
        var scenes = EditorBuildSettings.scenes;
        Assert.AreEqual(1, scenes.Length);
        Assert.IsTrue(scenes[0].enabled);
        Assert.AreEqual("Assets/Scenes/Courtyard.unity", scenes[0].path);
        Assert.AreEqual("88178506a6754b978c149681c3af7df4", AssetDatabase.AssetPathToGUID(scenes[0].path));
        foreach(var path in new[]{"Hamza.bytes","Omar.bytes","CourtyardProps.bytes","CourtyardPaint.png","Navigation.png"})
            Assert.IsNotNull(AssetDatabase.LoadMainAssetAtPath("Assets/Resources/Maadi/"+path),path);
        foreach(var name in new[]{"Zar3aDisplay","Zar3aReading"}) {
            var font=AssetDatabase.LoadAssetAtPath<Font>("Assets/Resources/"+name+".ttf");
            Assert.IsNotNull(font,name);
            foreach(char c in "٠١٢٣٤٥٦٧٨٩ﺯﺭﻋﺔ")
                Assert.IsTrue(font.HasCharacter(c),name+" lacks "+c);
        }
    }
}

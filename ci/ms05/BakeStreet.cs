using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TextCore.LowLevel;
using TMPro;
using System.Collections.Generic;

// Run in a disposable Unity 6000.0.58f2 checkout. These are serialized assets,
// never font generation code in the player.
public static class BakeStreet
{
    public static void Build()
    {
        if(!Application.isBatchMode || Application.unityVersion!="6000.0.58f2")
            throw new System.InvalidOperationException("Expected the pinned batch editor");
        StreetRenderSetup.SetUp();
        PlayerSettings.colorSpace=ColorSpace.Linear;
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.Vulkan,GraphicsDeviceType.OpenGLES3});
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        PlayerSettings.Android.useCustomKeystore=false;
        var arabic=Bake("Zar3aKufi","StreetArabic",true);
        Bake("Zar3aReading","StreetReading",false);
        Bake("Baloo2","StreetTitle",false);
        var settings=new SerializedObject(AssetDatabase.LoadAssetAtPath<TMP_Settings>("Assets/Resources/TMP Settings.asset"));
        settings.FindProperty("m_defaultFontAsset").objectReferenceValue=arabic;
        settings.FindProperty("m_GetFontFeaturesAtRuntime").boolValue=false;
        settings.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        Debug.Log("PASS static Street SDF bake");
    }

    static TMP_FontAsset Bake(string source,string name,bool arabic)
    {
        string path="Assets/Resources/"+name+".asset";
        var font=AssetDatabase.LoadAssetAtPath<Font>("Assets/Resources/"+source+".ttf");
        var codes=new List<uint>();
        void Range(uint a,uint b) { for(uint i=a;i<=b;i++) codes.Add(i); }
        Range(32,126); Range(160,255); Range(0x2000,0x206f);
        if(arabic)
        {
            Range(0x600,0x6ff); Range(0x750,0x77f);
            Range(0xfb50,0xfdff); Range(0xfe70,0xfeff);
        }
        int size=arabic?2048:1024;
        var face=TMP_FontAsset.CreateFontAsset(font,arabic?54:64,5,GlyphRenderMode.SDFAA,
            size,size,AtlasPopulationMode.Dynamic,false);
        face.name=name;
        face.TryAddCharacters(codes.ToArray(),out uint[] missing,false);
        face.atlasPopulationMode=AtlasPopulationMode.Static;
        face.material.name=name+" Material";
        face.atlasTexture.name=name+" Atlas";
        if(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path)) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(face,path);
        AssetDatabase.AddObjectToAsset(face.atlasTexture,face);
        AssetDatabase.AddObjectToAsset(face.material,face);
        EditorUtility.SetDirty(face.material);
        EditorUtility.SetDirty(face.atlasTexture);
        EditorUtility.SetDirty(face);
        Debug.Log($"Baked {name} count={face.characterTable.Count} atlas={face.atlasTexture.width} missing={missing?.Length}");
        foreach(char c in (arabic?"زرعة٠١٢٣٤٥٦٧٨٩،؟ﷲﻻﻌﺔ":"Abc019")+"/+")
            if(!face.HasCharacter(c)) throw new System.Exception(name+" missing "+(int)c);
        return face;
    }
}

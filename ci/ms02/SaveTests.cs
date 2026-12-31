using System;
using System.IO;
using NUnit.Framework;
using GrowingStreet;

public sealed class SaveTests
{
    string root;
    bool preview;
    string FileAt(string name)=>Path.Combine(root,name);
    string Main=>FileAt("zar3a_save.json");
    string Legacy=>FileAt("legacy_playerprefs_backup.json");

    [SetUp] public void Before()
    {
        root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"))).FullName;
        preview=false;
    }
    [TearDown] public void After()=>Directory.Delete(root,true);
    SaveSystem Open(bool populated=true)
    {
        var store=new SaveSystem(root,()=>preview);
        store.Open(k=>populated,k=>k=="day"?7:1,k=>"{\"test\":\"زرعة "+k+"\"}");
        return store;
    }
    [Test] public void NewPlayer()
    {
        var s=Open(false);
        Assert.AreEqual(3,s.GetInt("seeds",3));
        Assert.IsFalse(s.HasKey("street.schoolGrade"));
        Assert.IsFalse(s.HasKey("street.language"));
    }
    [Test] public void CompleteLegacy()
    {
        Open();
        var s=Open(false);
        foreach(string k in SaveSystem.Numbers) Assert.AreEqual(k=="day"?7:1,s.GetInt(k),k);
        foreach(string k in SaveSystem.Stories) StringAssert.Contains("زرعة "+k,s.GetString(k));
    }
    [Test] public void MissingStages()
    {
        new SaveSystem(root,()=>false).Open(k=>k=="harvest",k=>2,k=>"");
        var s=Open(false);
        Assert.IsFalse(s.HasKey("street.completedStages"));
        Assert.AreEqual(2,s.GetInt("harvest"));
    }
    [Test] public void OnlyMigrateOnce()
    {
        var s=Open();
        var initial=File.ReadAllText(Legacy);
        s.SetInt("day",9);
        s.Save();
        var bytes=File.ReadAllBytes(Main);
        Assert.AreEqual(9,Open(false).GetInt("day"));
        CollectionAssert.AreEqual(bytes,File.ReadAllBytes(Main));
        Assert.AreEqual(initial,File.ReadAllText(Legacy));
    }
    [Test] public void CorruptPrimary()
    {
        var s=Open();
        s.SetInt("day",8); s.Save();
        s.SetInt("day",9); s.Save();
        File.WriteAllText(Main,"{");
        var restored=Open(false);
        Assert.IsTrue(restored.Recovered);
        Assert.AreEqual(8,restored.GetInt("day"));
        Assert.AreEqual(8,Open(false).GetInt("day"));
    }
    [Test] public void BothCorrupt()
    {
        Open().Save();
        File.WriteAllText(Main,"{}");
        File.WriteAllText(FileAt("zar3a_save.bak"),"{}");
        Assert.AreEqual(7,Open(false).GetInt("day"));
    }
    [Test] public void InterruptedWrite()
    {
        Open();
        File.WriteAllText(FileAt("zar3a_save.tmp"),"{");
        Assert.AreEqual(7,Open(false).GetInt("day"));
    }
    [Test] public void PreviewIsReadOnly()
    {
        var s=Open();
        var bytes=File.ReadAllBytes(Main);
        preview=true;
        s.SetInt("day",42);
        s.SetString("street.maadi.v1","bad");
        s.Save();
        preview=false;
        Assert.AreEqual(7,s.GetInt("day"));
        CollectionAssert.AreEqual(bytes,File.ReadAllBytes(Main));
        Assert.IsFalse(File.Exists(FileAt("zar3a_save.bak")));
    }
    [Test] public void RejectEditedJson()
    {
        Open();
        var text=File.ReadAllText(Main);
        File.WriteAllText(Main,text.Replace("\"7\"","\"9\""));
        Assert.IsTrue(Open(false).Recovered);
    }
}

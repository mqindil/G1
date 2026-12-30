using System.IO;
using System.Xml.Linq;

// Apply to the generated application, keeping the source manifest and package ID intact.
internal static class Zar3aBackup
{
    static XElement Rules(string element)
    {
        var group=new XElement(element);
        foreach(string domain in new[]{"root","file","database","sharedpref","external"})
            group.Add(new XElement("exclude",new XAttribute("domain",domain),new XAttribute("path",".")));
        return group;
    }

    internal static void Apply(string library)
    {
        var launcher=Path.Combine(Directory.GetParent(library.TrimEnd('/','\\')).FullName,"launcher","src","main");
        var manifest=Path.Combine(launcher,"AndroidManifest.xml");
        var doc=XDocument.Load(manifest);
        var app=doc.Root.Element("application") ?? throw new InvalidDataException("Missing launcher application");
        XNamespace android="http://schemas.android.com/apk/res/android";
        var xml=Directory.CreateDirectory(Path.Combine(launcher,"res","xml")).FullName;
        new XElement("data-extraction-rules",Rules("cloud-backup"),Rules("device-transfer"))
            .Save(Path.Combine(xml,"zar3a_data_extraction_rules.xml"));
        Rules("full-backup-content").Save(Path.Combine(xml,"zar3a_backup_rules.xml"));
        app.SetAttributeValue(android+"allowBackup","false");
        app.SetAttributeValue(android+"fullBackupContent","@xml/zar3a_backup_rules");
        app.SetAttributeValue(android+"dataExtractionRules","@xml/zar3a_data_extraction_rules");
        doc.Save(manifest);
    }
}

#if UNITY_ANDROID && UNITY_EDITOR
public sealed class Zar3aAndroidPostprocessor : UnityEditor.Android.IPostGenerateGradleAndroidProject
{
    public int callbackOrder=>100;
    public void OnPostGenerateGradleAndroidProject(string path)=>Zar3aBackup.Apply(path);
}
#endif

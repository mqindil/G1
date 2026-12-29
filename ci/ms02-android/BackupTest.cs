using System;
using System.IO;
using System.Xml.Linq;
using System.Linq;

class BackupTest
{
    static void Main()
    {
        var root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"))).FullName;
        try
        {
            var library=Directory.CreateDirectory(Path.Combine(root,"unityLibrary")).FullName;
            var launcher=Directory.CreateDirectory(Path.Combine(root,"launcher","src","main")).FullName;
            var manifest=Path.Combine(launcher,"AndroidManifest.xml");
            File.WriteAllText(manifest,"<manifest package='original'><application><activity/></application></manifest>");
            Zar3aBackup.Apply(library);
            Zar3aBackup.Apply(library);
            var doc=XElement.Load(manifest);
            var app=doc.Element("application");
            XNamespace android="http://schemas.android.com/apk/res/android";
            if((string)doc.Attribute("package")!="original" || app.Element("activity")==null ||
                (string)app.Attribute(android+"allowBackup")!="false") throw new Exception("Manifest");
            XElement Load(string attribute)=>XElement.Load(Path.Combine(launcher,"res","xml",
                app.Attribute(android+attribute).Value.Substring(5)+".xml"));
            var current=Load("dataExtractionRules");
            var legacy=Load("fullBackupContent");
            if(legacy.Name!="full-backup-content" || current.Name!="data-extraction-rules") throw new Exception("Root");
            foreach(var section in new[]{legacy,current.Element("cloud-backup"),current.Element("device-transfer")})
                foreach(var domain in new[]{"root","file","database","sharedpref","external"})
                    if(section.Elements("exclude").Count(e=>(string)e.Attribute("domain")==domain &&
                      (string)e.Attribute("path")==".")!=1) throw new Exception(domain);
            Console.WriteLine("Manifest preserved and all 15 exclusions passed on repeated generation.");
        }
        finally { Directory.Delete(root,true); }
    }
}

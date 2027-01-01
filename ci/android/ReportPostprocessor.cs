#if UNITY_ANDROID && UNITY_EDITOR
using System.IO;
using System.Xml;
using UnityEditor.Android;

// Copied into Assets/Editor only by the approved phone job.
public sealed class ReportPostprocessor : IPostGenerateGradleAndroidProject
{
    public int callbackOrder=>100;
    public void OnPostGenerateGradleAndroidProject(string path)
    {
        if(!File.Exists(".street-export")) return;
        var root=Path.Combine(path,"src","main");
        var dir=Path.Combine(root,"java","com","mqindil","reports");
        Directory.CreateDirectory(dir);
        File.Copy("ReportProvider.java",Path.Combine(dir,"ReportProvider.java"),true);
        var file=Path.Combine(root,"AndroidManifest.xml");
        var doc=new XmlDocument();
        doc.Load(file);
        var app=doc.SelectSingleNode("/manifest/application");
        var provider=doc.CreateElement("provider");
        void Put(string key,string val)
        {
            var a=doc.CreateAttribute("android",key,"http://schemas.android.com/apk/res/android");
            a.Value=val;provider.Attributes.Append(a);
        }
        Put("name","com.mqindil.reports.ReportProvider");
        Put("authorities","com.mqindil.ourgrowingstreet.diagnostics.report");
        Put("exported","false");
        Put("grantUriPermissions","true");
        app.AppendChild(provider);
        doc.Save(file);
    }
}
#endif

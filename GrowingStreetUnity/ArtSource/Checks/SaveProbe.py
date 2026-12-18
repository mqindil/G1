"""Exercise real v1 checkpoint methods against a volatile/durable preferences double."""
from pathlib import Path
import tempfile,subprocess
src=Path('Assets/Scripts')
lobby=(src/'MaadiLobby.cs').read_text()
stamp=lobby[lobby.index('        [System.Serializable]\n        sealed class CloudStamp'):lobby.index('        string BuildLabel()')]
journey=(src/'StoryJourney.cs').read_text()
with tempfile.TemporaryDirectory() as tmp:
    d=Path(tmp)
    (d/'Restoration.cs').write_bytes((src/'Restoration.cs').read_bytes())
    (d/'Save.csproj').write_text("""<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework>
<LangVersion>9</LangVersion><NoWarn>CS0649</NoWarn></PropertyGroup></Project>""")
    (d/'Test.cs').write_text(r"""
using System;
using System.Collections.Generic;
using System.Text.Json;
using GrowingStreet;
class Probe {
    const string StoryKey="street.maadi.v1",CompletedKey="street.completedStages";
    Restoration story=new();
    int finishedStages;
    object playback;
    static class Mathf {public static int Max(int a,int b)=>Math.Max(a,b);}
    static class Time {public static float unscaledTime;}
    static class Debug {public static void LogException(Exception error){}}
    static class JsonUtility {
        static JsonSerializerOptions options=new(){IncludeFields=true,IgnoreReadOnlyProperties=true};
        public static T FromJson<T>(string json){
            try{return JsonSerializer.Deserialize<T>(json,options);}
            catch(JsonException){throw new ArgumentException();}
        }
        public static string ToJson(Restoration state)=>JsonSerializer.Serialize(state,options);
    }
    static class PlayerPrefs {
        public static Dictionary<string,string> ram=new(),disk=new();
        public static int fail,flushes;
        public static void Fail(){if(--fail==0)throw new InvalidOperationException("Disk interrupted");}
        public static void Save(){Fail();disk=new(ram);flushes++;}
        public static void SetInt(string k,int v){Fail();ram[k]=v.ToString();}
        public static void SetString(string k,string v){Fail();ram[k]=v;}
        public static string GetString(string k)=>ram.GetValueOrDefault(k,"");
    }
"""+stamp+journey[journey.index('        string pendingStory'):journey.index('        void Checkpoint(')]+
journey[journey.index('        void PersistStory('):journey.index('        void SlideDoor(')]+r"""
    static void Require(bool value){if(!value)throw new Exception("checkpoint mismatch");}
    static void Main(){
        string sha="0123456789abcdef0123456789abcdef01234567";
        string manifest=JsonSerializer.Serialize(new{buildNumber=23,scmCommitId=sha,other="private"});
        Require(FormatBuildLabel(manifest,"local")=="#23  0123456789ab");
        foreach(string invalid in new[]{null,"","{","null","{}",manifest.Replace(sha,"short"),
            manifest.Replace(sha,sha.Substring(0,39)+"!"),manifest.Replace(":23,",":0,")})
            Require(FormatBuildLabel(invalid,"local")=="local");
        Console.WriteLine("Cloud label and eight fallback fixtures passed");
        string legacy=@"{""version"":1,""sorted"":1,""delivered"":0,""task"":3,""carried"":-1,""choice"":-1}";
        foreach(string bad in new[]{"", "{}", "{", "null",legacy.Replace(":"+"1,",":99,")}){
            PlayerPrefs.ram=new(){{StoryKey,bad},{StoryKey+".previous",legacy}};
            Require(new Probe().LoadStory().sorted==1);
        }
        for(int failed=1;failed<=4;failed++){
            var p=new Probe();
            p.story=new Restoration{task=TaskId.Done,sorted=63,delivered=4,seen=15,pendingReview=4};
            string before=JsonUtility.ToJson(p.story);
            PlayerPrefs.disk=new(){{StoryKey,before}};
            PlayerPrefs.ram=new(PlayerPrefs.disk);
            PlayerPrefs.fail=failed;
            PlayerPrefs.flushes=0;
            Require(p.story.CloseReview(3));
            p.PersistStory(before);
            Require(p.flushFailed && p.LoadStory().ReadyForNextLevel && PlayerPrefs.flushes==0);
            PlayerPrefs.ram=new(PlayerPrefs.disk);
            Require(new Probe().LoadStory().pendingReview==4);
            p.playback=new object();
            Time.unscaledTime+=3;
            p.RetryCheckpoint(false);
            Require(PlayerPrefs.flushes==0);
            p.RetryCheckpoint(true);
            p.RetryCheckpoint(true);
            Require(!p.flushFailed && PlayerPrefs.flushes==1 && PlayerPrefs.disk[CompletedKey]=="1");
            PlayerPrefs.ram=new(PlayerPrefs.disk);
            var after=new Probe().LoadStory();
            Require(after.ReadyForNextLevel && after.Points==110 && !after.CloseReview(3));
            PlayerPrefs.ram[StoryKey]="{}";
            Require(new Probe().LoadStory().pendingReview==4);
        }
        var save=new Probe();
        save.story=new Restoration{task=TaskId.Pickup,sorted=1};
        int count=0;
        void Write(Action step){
            string before=JsonUtility.ToJson(save.story);
            step();
            save.PersistStory(before);
            PlayerPrefs.ram=new(PlayerPrefs.disk);
            var loaded=new Probe().LoadStory();
            Require(JsonUtility.ToJson(loaded)==JsonUtility.ToJson(save.story));
            save.story=loaded;count++;
        }
        void Advance(int n=-1)=>Write(()=>Require(save.story.Advance(save.story.task,n)));
        for(int i=1;i<6;i++){Advance(i);Advance(i%3);}
        Advance();Advance(0);Advance(2);Advance(3);
        Write(()=>Require(save.story.RecordFilm(4)));
        Write(()=>Require(save.story.CloseReview(4)));
        while(save.story.task!=TaskId.Choose)Advance();
        for(int n=0;n<4;n++){
            Advance(n%2);Advance();
            if(!save.story.Watched(n))Write(()=>Require(save.story.RecordFilm(n)));
            Write(()=>Require(save.story.CloseReview(n)));
        }
        Require(save.story.Points==110 && save.story.ReadyForNextLevel);
        Console.WriteLine($"{count} cold loads, 5 malformed primaries, 4 injected write failures and recovery passed");
    }
}
""")
    subprocess.run(['dotnet','run','--project',str(d)],check=True)

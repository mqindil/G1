using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace GrowingStreet
{
    // Each file is a complete snapshot, including both validated v1 story slots.
    internal sealed class SaveSystem
    {
        internal static readonly string[] Numbers = {
            "bed0","bed1","bed2","water","seeds","day","harvest","street.completedStages",
            "street.language","street.schoolGrade","street.maadiLanguage","street.gps",
            "street.plantObservations","street.watchLunch","street.watchBeanPlant","street.watchBeanHarvest",
            "street.reduceMotion","street.batterySaver"
        };
        internal static readonly string[] Stories = {"street.maadi.v1","street.maadi.v1.previous"};
        [Serializable] sealed class Snapshot
        {
            public int schemaVersion;
            public string migratedFrom;
            public string[] keys, values;
            public string checksum;
        }

        readonly string main, backup, temporary, original;
        readonly Func<bool> preview;
        readonly SortedDictionary<string,string> data = new(StringComparer.Ordinal);
        string source;
        public bool Recovered { get; private set; }

        internal SaveSystem(string directory, Func<bool> isPreview)
        {
            preview=isPreview;
            main=Path.Combine(directory,"zar3a_save.json");
            backup=Path.Combine(directory,"zar3a_save.bak");
            temporary=Path.Combine(directory,"zar3a_save.tmp");
            original=Path.Combine(directory,"legacy_playerprefs_backup.json");
        }

        static string Digest(Snapshot file)
        {
            string prior=file.checksum;
            file.checksum="";
            byte[] bytes=Encoding.UTF8.GetBytes(JsonUtility.ToJson(file));
            file.checksum=prior;
            using var sha=SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(bytes));
        }

        static Snapshot Read(string path)
        {
            if(!File.Exists(path)) return null;
            string json=File.ReadAllText(path);
            Snapshot f;
            try { f=JsonUtility.FromJson<Snapshot>(json); }
            catch(ArgumentException) { return null; }
            if(f==null || f.schemaVersion!=2 || f.keys==null || f.values==null ||
                f.keys.Length!=f.values.Length || string.IsNullOrEmpty(f.checksum) ||
                f.checksum!=Digest(f)) return null;
            var seen=new HashSet<string>();
            for(int i=0;i<f.keys.Length;i++)
            {
                var k=f.keys[i];
                if(k==null || !seen.Add(k) || f.values[i]==null) return null;
                if(Array.IndexOf(Stories,k)>=0) continue;
                if(Array.IndexOf(Numbers,k)<0 || !int.TryParse(f.values[i],NumberStyles.Integer,
                    CultureInfo.InvariantCulture,out _)) return null;
            }
            return f;
        }

        internal void Open(Func<string,bool> has, Func<string,int> number, Func<string,string> story)
        {
            if(preview()) throw new InvalidOperationException("Cannot migrate during a preview");
            data.Clear();
            var current=Read(main);
            Recovered=current==null && (File.Exists(main)||File.Exists(backup)||File.Exists(original));
            var f=current ?? Read(backup) ?? Read(original);
            if(f!=null)
            {
                source=f.migratedFrom;
                for(int i=0;i<f.keys.Length;i++) data.Add(f.keys[i],f.values[i]);
            }
            else
            {
                foreach(var k in Numbers) if(has(k)) SetInt(k,number(k));
                foreach(var k in Stories) if(has(k)) SetString(k,story(k));
                source=data.Count==0?"new":"PlayerPrefs";
                if(!File.Exists(original)) Write(original);
            }
            if(current==null) Save();
        }

        internal bool HasKey(string k)=>data.ContainsKey(k);
        internal string GetString(string k)=>data.TryGetValue(k,out var s)?s:"";
        internal int GetInt(string k,int fallback=0)=>data.TryGetValue(k,out var s)?
            int.Parse(s,CultureInfo.InvariantCulture):fallback;
        internal void SetString(string k,string s) { if(!preview()) data[k]=s; }
        internal void SetInt(string k,int n)=>SetString(k,n.ToString(CultureInfo.InvariantCulture));

        internal void Save()
        {
            if(!preview()) Write(main);
        }

        void Write(string path)
        {
            var f=new Snapshot { schemaVersion=2, migratedFrom=source,
                keys=new string[data.Count], values=new string[data.Count] };
            data.Keys.CopyTo(f.keys,0);
            data.Values.CopyTo(f.values,0);
            f.checksum=Digest(f);
            byte[] bytes=Encoding.UTF8.GetBytes(JsonUtility.ToJson(f));
            using(var stream=new FileStream(temporary,FileMode.Create,FileAccess.Write,FileShare.None))
            {
                stream.Write(bytes,0,bytes.Length);
                stream.Flush(true);
            }
            if(Read(temporary)?.checksum!=f.checksum) throw new IOException("Snapshot verification failed");
            if(!File.Exists(path)) File.Move(temporary,path);
            else if(path==main)
            {
                // A damaged primary must never replace a healthy recovery slot.
                File.Replace(temporary,path,Read(main)==null?null:backup);
            }
            else throw new IOException("Legacy backup already exists");
        }
    }
}

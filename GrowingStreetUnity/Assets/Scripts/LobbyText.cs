using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrowingStreet
{
    internal static class LobbyText
    {
        [Serializable] sealed class Entry { public string key="",value=""; }
        [Serializable] sealed class Table { public Entry[] entries=Array.Empty<Entry>(); }
        static Dictionary<string,string> english,egyptian;

        static Dictionary<string,string> Load(string code)
        {
            var result=new Dictionary<string,string>();
            var json=Resources.Load<TextAsset>("Localization/"+code);
            var table=JsonUtility.FromJson<Table>(json.text);
            foreach(var entry in table.entries) result.Add(entry.key,entry.value);
            return result;
        }

        internal static string Resolve(bool rtl,string key)
        {
            english??=Load("en");
            egyptian??=Load("ar");
            var table=rtl?egyptian:english;
            if(string.IsNullOrEmpty(key)) return "";
            if(key[0]!='@') return table[key];
            var pieces=key.Split('|');
            for(int i=0;i<pieces.Length;i++)
            {
                int split=pieces[i].IndexOf('=');
                pieces[i]=table[pieces[i].Substring(1,split-1)]+"  "+pieces[i].Substring(split+1);
            }
            return string.Join("     ",pieces);
        }
    }
}

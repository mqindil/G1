using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        float menuUnit,menuOpened;
        CanvasGroup menuGroup,leavingGroup;
        readonly List<MenuControl> controls=new();
        sealed class MenuControl
        {
            public RectTransform root;
            public CanvasGroup opacity;
            public Vector2 position;
            public int id;
            public float delay,pressStart,from;
            public bool held;
        }

        void ClearMenu()
        {
            if(leavingGroup) Destroy(leavingGroup.gameObject);
            leavingGroup=null;
            if(menuGroup && paintedMenu!=menu && NewMenu) leavingGroup=menuGroup;
            menuGroup=null;
            controls.Clear();
        }

        void UpdateMenuMotion()
        {
            if(!menuGroup || !NewMenu) return;
            float elapsed=Time.unscaledTime-menuOpened;
            float t=Mathf.Clamp01(elapsed/(reduceMotion?.12f:menu==MenuStep.Settings?.22f:.24f));
            float ease=1-(1-t)*(1-t)*(1-t);
            menuGroup.alpha=ease;
            if(leavingGroup)
            {
                leavingGroup.alpha=1-ease;
                if(t>=1) { Destroy(leavingGroup.gameObject); leavingGroup=null; }
            }
            if(!reduceMotion)
            {
                var root=(RectTransform)menuGroup.transform;
                if(menu==MenuStep.Settings)
                {
                    root.anchoredPosition=new Vector2(0,-14*(1-ease));
                    root.localScale=Vector3.one*(.94f+.06f*ease);
                }
                else root.anchoredPosition=new Vector2((arabic?-28:28)*(1-ease),0);
            }
            foreach(var item in controls)
            {
                bool held=false;
                foreach(var hit in touchButtons.Values)
                    if(hit.Target==item.id) held=true;
                if(held!=item.held)
                {
                    item.from=item.root.localScale.x;
                    item.held=held;
                    item.pressStart=Time.unscaledTime;
                }
                float phase=Mathf.Clamp01((Time.unscaledTime-item.pressStart)/(held?.08f:.18f))-1;
                float factor=held?1-phase*phase:1+phase*phase*(2.35f*phase+1.35f);
                float scale=reduceMotion?1:Mathf.LerpUnclamped(item.from,held?.94f:1,factor);
                item.root.localScale=Vector3.one*scale;
                float bloom=reduceMotion || item.delay<0?1:Mathf.Clamp01((elapsed-item.delay)/.22f);
                float lift=1-bloom;
                lift=lift*lift*lift;
                item.opacity.alpha=(1-lift)*(held?.89f:1);
                if(item.id<991 || item.id>993)
                    item.root.anchoredPosition=item.position+Vector2.down*(16*lift+33*(1-scale));
            }
        }

        Texture2D PaperTexture()
        {
            if(linen) return linen;
            linen=new Texture2D(256,256,TextureFormat.RGBA32,false);
            linen.wrapMode=TextureWrapMode.Clamp;
            var random=new System.Random(37);
            var top=ColorOf("FCF7EC");
            var corner=ColorOf("F1DFC0");
            for(int y=0;y<256;y++)
            for(int x=0;x<256;x++)
            {
                float u=x/255f,v=y/255f;
                var c=Color.Lerp(top,corner,.66f*u*u+.29f*(1-v));
                float grain=(float)(random.NextDouble()-.5)*.035f;
                linen.SetPixel(x,y,new Color(c.r+grain,c.g+grain,c.b+grain,1));
            }
            linen.Apply(false,true);
            return linen;
        }

        // Use Android's installed speech engine when present, without bundling voice assets.
#if UNITY_ANDROID && !UNITY_EDITOR
        sealed class Narrator : AndroidJavaProxy
        {
            public AndroidJavaObject speech;
            public volatile bool ready;
            public Narrator():base("android.speech.tts.TextToSpeech$OnInitListener") {}
            [UnityEngine.Scripting.Preserve]
            public void onInit(int status) { ready=status==0; }
        }
        Narrator narrator;
#endif
        void SetupNarration()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if(narrator!=null) return;
            try
            {
                narrator=new Narrator();
                using var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity=unity.GetStatic<AndroidJavaObject>("currentActivity");
                narrator.speech=new AndroidJavaObject("android.speech.tts.TextToSpeech",activity,narrator);
            }
            catch(AndroidJavaException) { Debug.LogWarning("Narration unavailable"); }
#endif
        }

        // A single active line owns playback. Drop stale requests when the reader
        // finishes starting up after the player has already moved on.
        string dayCue,pendingCue;
        bool cueArabic;
        static bool AutoDayVoice(int grade)=>grade is 1 or 2;

        void ReplayDayVoice()
        {
            if(dayCue==null || applicationPaused) return;
            SetupNarration();
            pendingCue=dayCue;
        }

        void SyncDayVoice(string value)
        {
            if(value!=dayCue || cueArabic!=arabic)
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                if(dayCue!=null && narrator?.ready==true)
                {
                    try { narrator.speech.Call<int>("stop"); }
                    catch(AndroidJavaException) { Debug.LogWarning("Speech interrupted"); }
                }
#endif
                cueArabic=arabic;
                pendingCue=null;
                dayCue=value;
                if(AutoDayVoice(confirmedGrade)) ReplayDayVoice();
            }
            if(pendingCue==null) return;
#if UNITY_ANDROID && !UNITY_EDITOR
            if(narrator?.ready!=true && narrator?.speech!=null) return;
#endif
            if(!SpeakInstalled(pendingCue) && chime) uiAudio.PlayOneShot(chime,.26f);
            pendingCue=null;
        }

        void SpeakGrade(string text)
        {
            if(!SpeakInstalled(text) && chime) uiAudio.PlayOneShot(chime,.26f);
        }

        bool SpeakInstalled(string text)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if(narrator!=null && narrator.ready)
            {
                try
                {
                    using var locale=new AndroidJavaObject("java.util.Locale",arabic?"ar":"en",arabic?"EG":"US");
                    if(narrator.speech.Call<int>("setLanguage",locale)>=0)
                    {
                        using var options=new AndroidJavaObject("java.util.HashMap");
                        if(narrator.speech.Call<int>("speak",text,0,options)==0) return true;
                    }
                }
                catch(AndroidJavaException) { Debug.LogWarning("No local voice"); }
            }
#endif
            return false;
        }

        void ReleaseMenu()
        {
            foreach(var mesh in menuMeshes) if(mesh) Destroy(mesh);
            if(linen) Destroy(linen);
#if UNITY_ANDROID && !UNITY_EDITOR
            if(narrator?.speech!=null)
            {
                narrator.speech.Call("shutdown");
                narrator.speech.Dispose();
            }
#endif
        }
    }
}

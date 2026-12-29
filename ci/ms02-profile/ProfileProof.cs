using System;
using System.Collections;
using System.IO;
using UnityEngine;
using TMPro;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {

        IEnumerator ProfileProof()
        {
            var folder=Environment.GetEnvironmentVariable("CAPTURE_DIR");
            if(string.IsNullOrEmpty(folder)) yield break;
            var frame=new WaitForEndOfFrame();
            void Snap(string name)
            {
                var image=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
                image.Apply();
                File.WriteAllBytes(Path.Combine(folder,name+".png"),image.EncodeToPNG());
                Destroy(image);
            }
            void Tap(int targetId)
            {
                var hit=buttons.Find(b=>b.Target==targetId);
                if(hit.Action==null) throw new InvalidOperationException("Missing button "+targetId);
                Pointer(80,hit.Rect.center,TouchPhase.Began);
                Pointer(80,hit.Rect.center,TouchPhase.Ended);
            }
            void Check(bool rtl,int grade)
            {
                if(!profileLayer || !profileLayer.gameObject.activeSelf || arabic!=rtl || pendingGrade!=grade)
                    throw new InvalidOperationException("Profile selection mismatch");
                foreach(var text in profileLayer.GetComponentsInChildren<TextMeshProUGUI>())
                    if(text.isTextOverflowing || text.textInfo.characterCount==0)
                        throw new InvalidOperationException("Profile text layout "+text.text);
            }

            if(inspect==Inspection.FirstProfile)
            {
                for(int i=0;i<10;i++) yield return frame;
                Check(false,0);
                if(buttons.Exists(b=>b.Target==969)) throw new InvalidOperationException("Premature continue");
                Snap("English");
                Tap(962);
                for(int i=0;i<4;i++) yield return frame;
                Check(true,0);
                Snap("Arabic");
                Tap(965);
                for(int i=0;i<4;i++) yield return frame;
                Check(true,3);
                Snap("Selected");
                Tap(961);
                for(int i=0;i<4;i++) yield return frame;
                Check(false,3);
                Tap(962);
                for(int i=0;i<4;i++) yield return frame;
                Tap(969);
                for(int i=0;i<10;i++) yield return frame;
                if(mode!=ScreenMode.Home || profileRequired || !arabic || confirmedGrade!=3 ||
                   PlayerPrefs.GetInt(GradeKey)!=3 || PlayerPrefs.GetInt(LanguageKey)!=1)
                    throw new InvalidOperationException("Confirmation failed");
                Snap("Lobby");
                ChooseLanguage();
                for(int i=0;i<4;i++) yield return frame;
                Tap(961);
                for(int i=0;i<4;i++) yield return frame;
                Tap(970);
                yield return frame;
                if(!arabic || mode!=ScreenMode.Home) throw new InvalidOperationException("Cancel failed");
                Debug.Log("[MS02] Profile taps, RTL, grade, confirm and cancel passed");
            }
            else if(inspect==Inspection.StairRun)
            {
                int n=0;
                string csv=Path.Combine(Application.persistentDataPath,"StreetChecks","StairRun.csv");
                while(!File.Exists(csv) && n<650)
                {
                    yield return frame;
                    Snap("step"+(n++).ToString("D4"));
                }
                yield return frame;
                File.Copy(csv,Path.Combine(folder,"StairRun.csv"));
                Debug.Log("[MS02] Stair frames "+n);
            }
            else
            {
                for(int i=0;i<24;i++) yield return frame;
                Snap(inspect.ToString());
            }
            File.WriteAllText(Path.Combine(folder,"done"),"OK");
            Application.Quit(0);
        }
    }
}

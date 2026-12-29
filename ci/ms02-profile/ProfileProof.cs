using System;
using System.Collections;
using System.IO;
using UnityEngine;
using TMPro;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {

        Touch thumb;
        int begins,drags,ends,obstructed,hidden;
        void PrepareThumb()
        {
            const int id=81;
            bool moving=testStick.sqrMagnitude>.001f;
            var phase=!moving?TouchPhase.Ended:moveFinger==id?TouchPhase.Moved:TouchPhase.Began;
            var origin=new Vector2(.206f*Screen.width,.37f*Screen.height);
            if(phase==TouchPhase.Began) begins++;
            if(phase==TouchPhase.Ended && moveFinger==id) ends++;
            if(phase==TouchPhase.Moved)
            {
                drags++;
                origin+=testStick.normalized*StickRadius*(testStick.magnitude<.8f?Stride.WalkRing:1);
            }
            thumb=new Touch {fingerId=id,phase=phase,position=origin};
        }

        IEnumerator ProfileProof()
        {
            var folder=Environment.GetEnvironmentVariable("CAPTURE_DIR");
            if(string.IsNullOrEmpty(folder)) yield break;
            Application.logMessageReceived+=(msg,trace,type)=>{ if(type==LogType.Exception) Application.Quit(8); };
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
                        throw new InvalidOperationException("Profile text layout "+text.text+" count="+text.textInfo.characterCount+" overflow="+text.isTextOverflowing+" box="+text.rectTransform.rect.size+" needed="+text.preferredHeight);
                if(mode!=ScreenMode.Home) return;
                var arrow=buttons.Find(b=>b.Target==11).Rect;
                foreach(var icon in profileLayer.GetComponentsInChildren<UnityEngine.UI.RawImage>())
                {
                    if(icon.uvRect.width>=0) continue;
                    var corners=new Vector3[4];
                    icon.rectTransform.GetWorldCorners(corners);
                    if(Array.TrueForAll(corners,c=>arrow.Contains(new Vector2(c.x,Screen.height-c.y)))) return;
                }
                throw new InvalidOperationException("Right arrow outside navigation button");
            }

            if(inspect==Inspection.FirstProfile)
            {
                for(int i=0;i<10;i++) yield return frame;
                Check(false,0);
                if(buttons.Exists(b=>b.Target==969)) throw new InvalidOperationException("Premature continue");
                Snap("English");
                Tap(962);
                for(int i=0;i<4;i++) yield return frame;
                Snap("Arabic");
                Check(true,0);
                Tap(965);
                for(int i=0;i<4;i++) yield return frame;
                Snap("Selected");
                Check(true,3);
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
                Check(true,3);
                foreach(var destination in new[]{LobbyPage.Progress,LobbyPage.Challenge,LobbyPage.Play})
                {
                    Tab(destination);
                    for(int i=0;i<5;i++) yield return frame;
                    Check(true,3);
                    Snap("Arabic"+destination.ToString());
                }
                Tap(2);
                for(int i=0;i<4;i++) yield return frame;
                Tap(961);
                for(int i=0;i<4;i++) yield return frame;
                Tap(970);
                yield return frame;
                if(!arabic || mode!=ScreenMode.Home) throw new InvalidOperationException("Cancel failed");
                for(int i=0;i<4;i++) yield return frame;
                Tap(2);
                for(int i=0;i<4;i++) yield return frame;
                Tap(961);
                for(int i=0;i<4;i++) yield return frame;
                Tap(969);
                for(int i=0;i<6;i++) yield return frame;
                Snap("EnglishLobby");
                Check(false,3);
                void Tab(LobbyPage target)
                {
                    var at=LobbyCard(CardStrip(Layout),(int)target).center;
                    Pointer(88,at,TouchPhase.Began);
                    Pointer(88,at,TouchPhase.Ended);
                    if(page!=target) throw new InvalidOperationException("Switch failed "+target);
                }
                foreach(var target in new[]{LobbyPage.Progress,LobbyPage.Challenge,LobbyPage.Play})
                {
                    Tab(target);
                    for(int i=0;i<5;i++) yield return frame;
                    Check(false,3);
                    Snap(target.ToString());
                }
                Debug.Log("[MS02] Profile taps, RTL, grade, confirm and cancel passed");
            }
            else if(inspect==Inspection.StairRun)
            {
                int n=0;
                string csv=Path.Combine(Application.persistentDataPath,"StreetChecks","StairRun.csv");
                while(!File.Exists(csv) && n<1010)
                {
                    yield return frame;
                    if(Physics.CheckSphere(view.transform.position,.035f,1,QueryTriggerInteraction.Ignore)) obstructed++;
                    if(hamza.Skin.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly) hidden++;
                    Snap("step"+(n++).ToString("D4"));
                }
                yield return frame;
                File.Copy(csv,Path.Combine(folder,"StairRun.csv"));
                Debug.Log($"[MS02] Stair frames {n} contacts={begins} drags={drags} releases={ends} lensIntersections={obstructed} hidden={hidden}");
                if(begins!=4 || ends!=4 || drags<400 || n<600 || obstructed>0)
                    throw new InvalidOperationException("Check stair contacts, duration and lens clearance");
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

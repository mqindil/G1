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
                foreach(var line in GetComponentsInChildren<TextMeshProUGUI>())
                {
                    foreach(char c in line.text)
                        if((arabic && c>='0' && c<='9') || (!arabic && c>='٠' && c<='٩'))
                            throw new InvalidOperationException("Digit mismatch "+name+" "+line.text);
                }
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
            void CheckRadar(int floor)
            {
                var radar=radarGraphic;
                if(!radar || !radar.isActiveAndEnabled || radar.floorIndex!=floor ||
                    radar.vertexCount<50 || radar.vertexCount>=64000 || radar.raycastTarget ||
                    !radar.chart.Contains(radar.player) || !radar.chart.Contains(radar.goal))
                    throw new InvalidOperationException("Radar bounds, geometry or floor failed "+inspect);
                var hit=buttons.Find(b=>b.Target==4);
                if(hit.Action==null || !hit.Rect.Contains(radar.chart.center) ||
                    buttons.FindAll(b=>b.Target==4).Count!=1)
                    throw new InvalidOperationException("Radar hit mismatch");
            }
            void Check(bool rtl,int grade)
            {
                if(!profileLayer || !profileLayer.gameObject.activeSelf || arabic!=rtl || pendingGrade!=grade)
                    throw new InvalidOperationException("Profile selection mismatch");
                foreach(var text in profileLayer.GetComponentsInChildren<TextMeshProUGUI>())
                    if(text.isTextOverflowing || text.textInfo.characterCount==0)
                        throw new InvalidOperationException("Profile text layout "+text.text+" count="+text.textInfo.characterCount+" overflow="+text.isTextOverflowing+" box="+text.rectTransform.rect.size+" needed="+text.preferredHeight);
                if(!NewMenu) return;
                foreach(var line in menuGroup.GetComponentsInChildren<TextMeshProUGUI>())
                    if(System.Text.RegularExpressions.Regex.IsMatch(line.text,@"\b(RTL|LTR|FPS|S2|12s|v?\d+\.\d+)\b|□"))
                        throw new InvalidOperationException("Technical copy or missing glyph "+line.text);
                float min=52*Layout.height/680f;
                for(int i=0;i<buttons.Count;i++)
                {
                    var b=buttons[i];
                    if(b.Rect.width<min-.5f || b.Rect.height<min-.5f ||
                       !Layout.Contains(b.Rect.min) || !Layout.Contains(b.Rect.max))
                        throw new InvalidOperationException("Unsafe target "+b.Target+" "+b.Rect+" in "+Layout);
                    for(int j=0;j<i;j++)
                        if(b.Rect.Overlaps(buttons[j].Rect))
                            throw new InvalidOperationException("Overlap "+b.Target+" and "+buttons[j].Target);
                }
                if(menu==MenuStep.Hub)
                {
                    for(int i=0;i<3;i++)
                    {
                        var pin=buttons.Find(b=>b.Target==991+i);
                        var pos=view.WorldToScreenPoint(anchors[i].position);
                        if(pin.Action==null || Mathf.Abs(pin.Rect.center.x-pos.x)>2 ||
                           Mathf.Abs(Screen.height-pos.y-pin.Rect.yMax-pin.Rect.height*.47f)>2)
                            throw new InvalidOperationException("Pin drift "+i);
                    }
                }
            }

            if(inspect==Inspection.FirstProfile)
            {
                IEnumerator Settle()
                {
                    yield return frame;
                    while(menuGroup && Time.unscaledTime-menuOpened<.46f) yield return frame;
                    yield return frame;
                }
                yield return Settle();
                Check(false,0);
                if(Face(VisualCopy("زرعة",true),true,true)!=balooArabic)
                    throw new InvalidOperationException("Arabic wordmark lost contextual glyphs");
                if(menu!=MenuStep.Title || buttons.Count!=2) throw new InvalidOperationException("Title actions");
                Snap("Title");
                Tap(990);
                yield return Settle();
                Check(false,0);
                if(buttons.Exists(b=>b.Target==969)) throw new InvalidOperationException("Premature continue");
                Snap("English");
                Tap(962);
                yield return Settle();
                Snap("Arabic");
                Check(true,0);
                Tap(975);
                yield return Settle();
                if(buttons.Exists(b=>b.Target==969)) throw new InvalidOperationException("Missing grade gate");
                Tap(965);
                yield return Settle();
                Snap("Selected");
                Check(true,3);
                Tap(969);
                yield return Settle();
                if(mode!=ScreenMode.Home || profileRequired || !arabic || confirmedGrade!=3 ||
                   PlayerPrefs.GetInt(GradeKey)!=3 || PlayerPrefs.GetInt(LanguageKey)!=1)
                    throw new InvalidOperationException("Confirmation failed");
                if(VisualCopy("0/12",true)!="٠/١٢" || VisualCopy("10 / 12",true)!="١٠ / ١٢" ||
                    !VisualCopy("الطوابع  0/12",true).Contains("٠/١٢") || VisualCopy("10 / 12",false)!="10 / 12")
                    throw new InvalidOperationException("Numeral order");
                Snap("Lobby");
                Check(true,3);
                // Re-enter with saved choices. A single Play tap should now reach the hub.
                StartMenu();
                yield return Settle();
                Check(true,3);
                Snap("ArTitle");
                Tap(990);
                yield return Settle();
                if(menu!=MenuStep.Hub || mode!=ScreenMode.Home)
                    throw new InvalidOperationException("Returning player asked to repeat setup");
                Tap(2);
                yield return Settle();
                Check(true,3);
                Snap("ArSettings");
                Tap(972);
                yield return Settle();
                if(!reduceMotion || PlayerPrefs.GetInt(MotionKey)!=1 || menuGroup.transform.localScale!=Vector3.one)
                    throw new InvalidOperationException("Reduce motion");
                Tap(973);
                yield return Settle();
                if(!batterySaver || PlayerPrefs.GetInt(BatteryKey)!=1) throw new InvalidOperationException("Battery setting");
                Tap(973);
                yield return Settle();
                Tap(971);
                yield return Settle();
                Tap(961);
                yield return Settle();
                Tap(970);
                yield return Settle();
                if(!arabic || mode!=ScreenMode.Home) throw new InvalidOperationException("Cancel failed");
                Tap(2);
                yield return Settle();
                Tap(971);
                yield return Settle();
                Tap(961);
                yield return Settle();
                Tap(975);
                yield return Settle();
                Check(false,3);
                Snap("EnglishGrade");
                Tap(969);
                yield return Settle();
                Snap("EnglishLobby");
                Check(false,3);
                Tap(2);
                yield return Settle();
                Snap("EnSettings");
                Tap(972);
                yield return Settle();
                Tap(970);
                yield return Settle();
                if(Screen.width==1280)
                {
                    foreach(MaadiTimeOfDay light in Enum.GetValues(typeof(MaadiTimeOfDay)))
                    {
                        SetLightingPreset(light,0);
                        yield return frame;
                        yield return frame;
                        Snap("Courtyard"+light);
                    }
                    SetLightingPreset(MaadiTimeOfDay.Morning,0);
                }
                if(Screen.width==1024 || Screen.width==2400)
                {
                    File.WriteAllText(Path.Combine(folder,"done"),"OK");
                    Application.Quit(0);
                    yield break;
                }
                IEnumerator Tab(LobbyPage target)
                {
                    if(page!=LobbyPage.Play)
                    {
                        Tap(990);
                        yield return Settle();
                    }
                    if(target==LobbyPage.Challenge)
                    {
                        Tap(2);
                        yield return Settle();
                        Tap(974);
                    }
                    else if(target!=LobbyPage.Play) Tap(991+Array.IndexOf(PinPages,target));
                    yield return frame;
                    if(page!=target) throw new InvalidOperationException("Switch failed "+target);
                }
                foreach(bool rtl in new[]{true,false})
                {
                    arabic=rtl;
                    yield return Settle();
                    foreach(var target in new[]{LobbyPage.Progress,LobbyPage.Challenge,LobbyPage.Play})
                    {
                        yield return Tab(target);
                        yield return Settle();
                        Check(rtl,3);
                        Snap((rtl?"Arabic":"")+target.ToString());
                    }
                }
                string original=JsonUtility.ToJson(story);
                foreach(bool rtl in new[]{false,true})
                {
                    arabic=rtl;
                    string prefix=rtl?"Ar":"En";
                    if(page!=LobbyPage.Play) yield return Tab(LobbyPage.Play);
                    restoredUntil=Time.unscaledTime+15;
                    for(int i=0;i<5;i++) yield return frame;
                    Check(rtl,3);
                    if(!showingRestore) throw new InvalidOperationException("No restore notice");
                    Snap(prefix+"Restore");
                    restoredUntil=0;
                    yield return Tab(LobbyPage.Map);
                    for(int i=0;i<6;i++) yield return frame;
                    Check(rtl,3);
                    if(!MapPreview || !OverlayVisible || showingRestore) throw new InvalidOperationException("Preview not active");
                    var field=Inset(Area(Layout,0,.12f,1,.69f),Layout.height*.045f);
                    float diameter=Layout.height*.109f;
                    foreach(var site in new[]{field.center,field.min,field.max})
                    {
                        var goal=site+Vector2.right*diameter*.35f;
                        var number=PreviewNumber(field,site,site,goal,diameter);
                        if(!field.Contains(number) || Mathf.Min((number-site).magnitude,(number-goal).magnitude)<diameter*.89f)
                            throw new InvalidOperationException("Preview number covered");
                    }
                    var corner=field.max;
                    var obstacle=corner-Vector2.one*(diameter*.95f);
                    var moved=PreviewNumber(field,corner,corner,obstacle,diameter);
                    if(!field.Contains(moved) || Mathf.Min((moved-obstacle).magnitude,(moved-corner).magnitude)<diameter*.89f)
                        throw new InvalidOperationException("Corner marker covered");
                    Snap(prefix+"Preview");
                    Tap(4);
                    for(int i=0;i<5;i++) yield return frame;
                    Check(rtl,3);
                    if(mode!=ScreenMode.Map || !LiveMap) throw new InvalidOperationException("Open map failed");
                    void CheckPinsOnCanvas()
                    {
                        if(!CanvasPins || stationLinks.vertexCount<20) throw new InvalidOperationException("No pin mesh");
                        for(int k=0;k<stationLabels.Length;k++)
                        {
                            var root=stationLabels[k];
                            var target=buttons.Find(b=>b.Target==100+k);
                            if((target.Action!=null)!=root.gameObject.activeInHierarchy)
                                throw new InvalidOperationException("Hidden pin has a button "+k);
                            if(!root.gameObject.activeInHierarchy) continue;
                            var text=root.GetComponentInChildren<TextMeshProUGUI>();
                            Vector2 point=text.rectTransform.TransformPoint(text.rectTransform.rect.center);
                            point.y=Screen.height-point.y;
                            if(text.text!=VisualCopy(Numbers[k],rtl) || Vector2.Distance(point,target.Rect.center)>1.1f)
                                throw new InvalidOperationException("Label drift "+k+" at "+point+" hit "+target.Rect.center);
                        }
                    }
                    CheckPinsOnCanvas();
                    Snap(prefix+"Map");
                    void SelectStop(int index)
                    {
                        if(buttons.FindAll(b=>b.Target==100+index).Count!=1)
                            throw new InvalidOperationException("Bad pin count "+index+" district="+district);
                        Tap(100+index);
                        if(selectedStage!=index || mode!=ScreenMode.Map)
                            throw new InvalidOperationException("Missed stop "+index);
                    }
                    for(int i=0;i<12;i++) SelectStop(i);
                    for(int i=0;i<4;i++) yield return frame;
                    Check(rtl,3);
                    Snap(prefix+"Locked");
                    Tap(8);
                    for(int i=0;i<5;i++) yield return frame;
                    Check(rtl,3);
                    if(!district || buttons.Exists(b=>b.Target==5)) throw new InvalidOperationException("Locked station can start");
                    CheckPinsOnCanvas();
                    Snap(prefix+"District");
                    for(int i=11;i>=0;i--) SelectStop(i);
                    for(int i=0;i<4;i++) yield return frame;
                    if(!buttons.Exists(b=>b.Target==5)) throw new InvalidOperationException("Station one blocked");
                    Snap(prefix+"Ready");
                    Tap(2);
                    for(int i=0;i<4;i++) yield return frame;
                    if(mapZoom<=1) throw new InvalidOperationException("No zoom");
                    CheckPinsOnCanvas();
                    Snap(prefix+"Zoom");
                    Tap(4);
                    for(int i=0;i<4;i++) yield return frame;
                    if(mapZoom!=1) throw new InvalidOperationException("No zoom reset");
                    Tap(1);
                    for(int i=0;i<5;i++) yield return frame;
                    if(!MapPreview || original!=JsonUtility.ToJson(story)) throw new InvalidOperationException("Return changed story");
                    Debug.Log("[MS02] 12 live and 12 district pins, lock, zoom, reset and return passed RTL="+rtl);
                    yield return Tab(LobbyPage.Inventory);
                    for(int i=0;i<5;i++) yield return frame;
                    Check(rtl,3);
                    Snap(prefix+"Kit");
                    for(int i=0;i<StoryTools.Length;i++)
                        if(buttons.Exists(b=>b.Target==20+i)!=CanEquip(StoryTools[i]))
                            throw new InvalidOperationException("Incorrect lock for "+StoryTools[i]);
                    Tap(5);
                    for(int i=0;i<4;i++) yield return frame;
                    if(mode!=ScreenMode.Inventory) throw new InvalidOperationException("Open kit failed");
                    Check(rtl,3);
                    Snap(prefix+"FullKit");
                    Tap(1);
                    for(int i=0;i<4;i++) yield return frame;
                    yield return Tab(LobbyPage.Progress);
                    for(int i=0;i<4;i++) yield return frame;
                    Tap(3);
                    for(int i=0;i<4;i++) yield return frame;
                    if(mode!=ScreenMode.Journal) throw new InvalidOperationException("Journal did not open");
                    int initial=careChecks;
                    Tap(81);
                    for(int i=0;i<4;i++) yield return frame;
                    if(careChecks!=(initial^1)) throw new InvalidOperationException("Journal day one");
                    Check(rtl,3);
                    Snap(prefix+"Journal");
                    Tap(81);
                    for(int i=0;i<4;i++) yield return frame;
                    Tap(1);
                    for(int i=0;i<4;i++) yield return frame;
                    if(careChecks!=initial || original!=JsonUtility.ToJson(story))
                        throw new InvalidOperationException("Progress changed in preview");
                }
                Debug.Log("[MS02] Journal toggle and equipment lock checks passed");
                Debug.Log("[MS02] Profile taps, RTL, grade, confirm and cancel passed");
            }
            else if(inspect==Inspection.FullInventory || inspect==Inspection.Dig)
            {
                for(int i=0;i<24;i++) yield return frame;
                bool mission=inspect==Inspection.Dig;
                if(!mission)
                {
                    Tap(22);
                    for(int i=0;i<5;i++) yield return frame;
                    if(inspected!=Tool.Trowel) throw new InvalidOperationException("Tool preview failed");
                    Check(false,2);
                    Snap("Trowel");
                    Tap(5);
                    for(int i=0;i<5;i++) yield return frame;
                    if(lobbyChoice!=Tool.Trowel || page!=LobbyPage.Play) throw new InvalidOperationException("Tool not equipped");
                    StartGarden();
                    for(int i=0;i<5;i++) yield return frame;
                }
                if(mission)
                {
                    foreach(bool rtl in new[]{true,false})
                    {
                        arabic=rtl;
                        for(int i=0;i<4;i++) yield return frame;
                        Check(rtl,2);
                        if(!MissionBanner || !OverlayVisible) throw new InvalidOperationException("No task panel");
                        CheckRadar(-1);
                        if(!radarGraphic.combined) throw new InvalidOperationException("Overlapping goal not merged");
                        Snap(rtl?"ArHud":"EnHud");
                        Tap(4);
                        for(int i=0;i<4;i++) yield return frame;
                        if(mode!=ScreenMode.GardenMap) throw new InvalidOperationException("Minimap failed");
                        Snap(rtl?"ArRoute":"EnRoute");
                        Tap(1);
                        for(int i=0;i<4;i++) yield return frame;
                        if(!MissionBanner || mode!=ScreenMode.Play) throw new InvalidOperationException("Resume failed");
                    }
                }
                OpenInventory();
                for(int i=0;i<5;i++) yield return frame;
                if(mode!=ScreenMode.Inventory || onMission!=mission) throw new InvalidOperationException("Bag missing");
                string label=mission?"MissionBag":"GardenBag";
                Check(false,2);
                Snap("En"+label);
                arabic=true;
                for(int i=0;i<5;i++) yield return frame;
                Check(true,2);
                Snap("Ar"+label);
                Tap(mission?10:11);
                for(int i=0;i<4;i++) yield return frame;
                if(!mission)
                {
                    if(mode!=ScreenMode.Inventory || bagChoice!=Tool.Seed) throw new InvalidOperationException("Selection changed game");
                    Snap("ArSeeds");
                    Tap(2);
                }
                for(int i=0;i<100 && busy;i++) yield return frame;
                yield return frame;
                if(mode!=ScreenMode.Play || tool!=(mission?Tool.Hand:Tool.Seed))
                    throw new InvalidOperationException("Wrong equipped tool "+tool);
                if(mission)
                {
                    var before=JsonUtility.ToJson(story);
                    foreach(bool rtl in new[]{true,false})
                    {
                        arabic=rtl;
                        for(int i=0;i<5;i++) yield return frame;
                        Check(rtl,2);
                        if(Needed!=Tool.Trowel || !OverlayVisible || buttons.FindAll(b=>b.Target==7).Count!=1 ||
                            !overlayTargets.Exists(b=>b.Target==7))
                            throw new InvalidOperationException("Expected one backpack prompt");
                        Snap(rtl?"ArPrompt":"EnPrompt");
                        Tap(7);
                        for(int i=0;i<5;i++) yield return frame;
                        Check(rtl,2);
                        if(mode!=ScreenMode.Inventory || buttons.FindAll(b=>b.Target==12).Count!=1)
                            throw new InvalidOperationException("Missing trowel in mission bag");
                        Snap(rtl?"ArToolHint":"EnToolHint");
                        Tap(rtl?1:12);
                        for(int i=0;i<100 && busy;i++) yield return frame;
                        for(int i=0;i<4;i++) yield return frame;
                        if(mode!=ScreenMode.Play || tool!=(rtl?Tool.Hand:Tool.Trowel) ||
                            buttons.Exists(b=>b.Target==7)!=rtl || before!=JsonUtility.ToJson(story))
                            throw new InvalidOperationException("Stale prompt, wrong tool or changed mission");
                    }
                    Snap("EnToolReady");
                    Debug.Log("[MS02] Bilingual tool hint, back, equip and prompt removal passed");
                }
                Debug.Log("[MS02] Equip and resume passed "+label);
            }
            else if(inspect is Inspection.Bedroom or Inspection.Kitchen or Inspection.FarCurb)
            {
                for(int i=0;i<24;i++) yield return frame;
                string original=JsonUtility.ToJson(story);
                int floor=inspect==Inspection.Bedroom?1:inspect==Inspection.Kitchen?0:-1;
                foreach(bool rtl in new[]{false,true})
                {
                    arabic=rtl;
                    for(int i=0;i<5;i++) yield return frame;
                    Check(rtl,2);
                    CheckRadar(floor);
                    var radar=radarGraphic;
                    Snap((rtl?"Ar":"En")+inspect);
                    bool before=routeVisible;
                    Tap(885);
                    for(int i=0;i<3;i++) yield return frame;
                    if(routeVisible==before || radarGraphic!=radar) throw new InvalidOperationException("Radar route toggle");
                    CheckRadar(floor);
                    Tap(885);
                    for(int i=0;i<3;i++) yield return frame;
                    Tap(4);
                    for(int i=0;i<4;i++) yield return frame;
                    if(mode!=ScreenMode.GardenMap || profileLayer.gameObject.activeSelf) throw new InvalidOperationException("Radar did not close");
                    Tap(1);
                    for(int i=0;i<5;i++) yield return frame;
                    CheckRadar(floor);
                    if(mode!=ScreenMode.Play || routeVisible!=before || original!=JsonUtility.ToJson(story))
                        throw new InvalidOperationException("Map changed progress or settings");
                }
                Debug.Log("[MS02] Radar geometry, route, resume and both languages passed "+inspect);
            }
            else if(inspect==Inspection.MeetOmar)
            {
                // Still inspection freezes Update. Let GuideUpdate frame each new resident after Tap.
                driveTest=true;
                for(int stage=8;stage<=10;stage++)
                {
                    for(int i=0;i<15;i++) yield return frame;
                    foreach(bool rtl in new[]{false,true})
                    {
                        arabic=rtl;
                        for(int i=0;i<6;i++) yield return frame;
                        Check(rtl,2);
                        if(Guide!=stage || !guideBadge || !guideBadge.gameObject.activeInHierarchy ||
                            buttons.FindAll(b=>b.Target==883).Count!=1)
                            throw new InvalidOperationException("Missing introduction "+stage+" guide="+Guide+" framed="+framedGuide+" visible="+(guideBadge && guideBadge.gameObject.activeInHierarchy));
                        var corners=new Vector3[4];
                        guideBadge.GetWorldCorners(corners);
                        foreach(var c in corners)
                            if(!Layout.Contains(new Vector2(c.x,Screen.height-c.y)))
                                throw new InvalidOperationException("Clipped family badge "+stage);
                        foreach(var g in guideRoot.GetComponentsInChildren<UnityEngine.UI.Graphic>())
                            if(g.raycastTarget) throw new InvalidOperationException("Pointer intercepts input");
                        Snap((rtl?"Ar":"En")+"Guide"+stage);
                    }
                    Tap(883);
                }
                for(int i=0;i<8;i++) yield return frame;
                if(Guide!=11 || guideRoot || LoadStory().guide!=11)
                    throw new InvalidOperationException("Introduction did not close");
                driveTest=false;
                Debug.Log("[MS02] Family badges, safe bounds and checkpoint passed");
            }
            else if(inspect==Inspection.Onboarding)
            {
                driveTest=true;
                for(int i=0;i<10;i++) yield return frame;
                for(int stage=1;stage<=7;stage++)
                {
                    for(int i=0;i<8;i++) yield return frame;
                    if(Guide!=stage || (stage==3)!=(mode==ScreenMode.Inventory))
                        throw new InvalidOperationException("Guide expected "+stage+" got "+Guide+" mode "+mode);
                    foreach(bool rtl in new[]{false,true})
                    {
                        arabic=rtl;
                        for(int i=0;i<4;i++) yield return frame;
                        Check(rtl,2);
                        if(stage is 5 or 6 && (!radarGraphic || radarGraphic.vertexCount<50 || buttons.Exists(b=>b.Target==4)))
                            throw new InvalidOperationException("Guided map blocked or interactive");
                        if(stage is 2 or 4 or 5 && (!guideRoot || !guideRoot.gameObject.activeInHierarchy))
                            throw new InvalidOperationException("Invisible guide pointer "+stage);
                        Snap((rtl?"Ar":"En")+"Guide"+stage);
                    }
                    if(stage==1)
                    {
                        testStick=Vector2.up*.72f;
                        for(int n=0;n<180 && Guide==1;n++) yield return frame;
                        testStick=Vector2.zero;
                    }
                    else if(stage==2)
                    {
                        Tap(3);
                        if(Guide!=3 || mode!=ScreenMode.Inventory) throw new InvalidOperationException("Guide bag failed");
                        Home();
                        story=LoadStory();
                        StartStory();
                    }
                    else if(stage==3) Tap(10);
                    else if(stage<7) Tap(883);
                }
                driveTest=false;
                if(LoadStory().guide!=7 || Step!=TaskId.Door) throw new InvalidOperationException("Wrong guide checkpoint");
                Debug.Log("[MS02] Guide 1-7, backpack restart and bilingual controls passed");
            }
            else if(inspect is Inspection.DisposalCards or Inspection.PumpChoice)
            {
                for(int i=0;i<100 && mode!=ScreenMode.Decision;i++) yield return frame;
                for(int i=0;i<8;i++) yield return frame;
                int id=DecisionId;
                if(mode!=ScreenMode.Decision || !choiceState.active || selectedOption!=-1 ||
                    buttons.Exists(b=>b.Target==42) || id!=(inspect==Inspection.PumpChoice?4:inspectStep-1))
                    throw new InvalidOperationException("Non-neutral decision "+id);
                string original=JsonUtility.ToJson(story);
                string saved=JsonUtility.ToJson(LoadStory());
                Snap("Neutral"+id);
                foreach(bool rtl in new[]{true,false})
                {
                    arabic=rtl;
                    for(int i=0;i<4;i++) yield return frame;
                    for(int slot=0;slot<2;slot++)
                    {
                        Tap(40+slot);
                        for(int i=0;i<6;i++) yield return frame;
                        Check(rtl,2);
                        if(selectedOption!=slot || animateChoice==null || !choiceState.active ||
                            buttons.FindAll(b=>b.Target==42).Count!=1 || JsonUtility.ToJson(story)!=original ||
                            JsonUtility.ToJson(LoadStory())!=saved)
                            throw new InvalidOperationException("Preview changed progress "+id);
                        if(!StillReady(0) || !StillReady(1)) throw new InvalidOperationException("Missing choice image");
                        Snap((rtl?"Ar":"En")+"Choice"+id+"Slot"+slot);
                    }
                }
                // Keep Go pressed while a different finger switches the card.
                var old=buttons.Find(b=>b.Target==42).Rect.center;
                Pointer(91,old,TouchPhase.Began);
                Tap(40);
                for(int i=0;i<4;i++) yield return frame;
                Pointer(91,old,TouchPhase.Ended);
                if(mode!=ScreenMode.Decision || selectedOption!=0 || JsonUtility.ToJson(LoadStory())!=saved)
                    throw new InvalidOperationException("Stale confirmation accepted");
                if(id==2)
                {
                    Tap(44);
                    for(int i=0;i<4;i++) yield return frame;
                    if(mode!=ScreenMode.Play || JsonUtility.ToJson(LoadStory())!=saved)
                        throw new InvalidOperationException("Returning changed the checkpoint");
                    UseStory();
                    for(int i=0;i<8;i++) yield return frame;
                    if(mode!=ScreenMode.Decision || selectedOption!=-1 || buttons.Exists(b=>b.Target==42))
                        throw new InvalidOperationException("Choice did not reset");
                }
                int route=id&1;
                arabic=true;
                Tap(40+route);
                for(int i=0;i<5;i++) yield return frame;
                Tap(42);
                for(int i=0;i<5;i++) yield return frame;
                var committed=LoadStory();
                if(mode!=ScreenMode.Play || (id==4?committed.waterPlan!=1:
                    committed.task!=TaskId.Travel || committed.choice!=route) || committed.Points!=story.Points)
                    throw new InvalidOperationException("Decision not committed "+id);
                Snap("ArRouteChoice"+id);
                Debug.Log("[MS02] Decision "+id+" photos, previews, stale touch and commit passed");
            }
            else if(inspect==Inspection.FinalReview)
            {
                for(int i=0;i<420 && !review.Waiting;i++) yield return frame;
                if(!review.Waiting || comparing!=3) throw new InvalidOperationException("Outcome not open");
                foreach(bool rtl in new[]{false,true})
                {
                    arabic=rtl;
                    for(int i=0;i<5;i++) yield return frame;
                    Check(rtl,2);
                    if(!choiceState.comparing || buttons.Count!=2 ||
                        (buttons.Find(b=>b.Target==890).Rect.center.x>buttons.Find(b=>b.Target==891).Rect.center.x)!=rtl)
                        throw new InvalidOperationException("Review controls not mirrored");
                    Snap((rtl?"Ar":"En")+"Outcomes");
                }
                var at=buttons.Find(b=>b.Target==891).Rect.center;
                Pointer(92,at,TouchPhase.Began);
                Pointer(93,at,TouchPhase.Began);
                Pointer(92,at,TouchPhase.Ended);
                Pointer(93,at,TouchPhase.Ended);
                for(int i=0;i<60 && busy;i++) yield return frame;
                var after=LoadStory();
                if(busy || !after.ReadyForNextLevel || after.Points!=110 || after.pendingReview!=0 || !inLobby)
                    throw new InvalidOperationException("Review not closed cleanly");
                Debug.Log("[MS02] Bilingual outcome double release and return passed");
            }
            else if(inspect==Inspection.Sorting)
            {
                for(int i=0;i<64;i++) yield return frame;
                int bin=story.carried%3;
                if(mode!=ScreenMode.Sorting || bin!=inspectStep-1)
                    throw new InvalidOperationException("Wrong carried piece");
                string snapshot=JsonUtility.ToJson(story);
                foreach(bool rtl in new[]{false,true})
                {
                    arabic=rtl;
                    for(int i=0;i<4;i++) yield return frame;
                    Check(rtl,2);
                    if(buttons.Count!=3 || !buttons.Exists(b=>b.Target==20+bin) ||
                        (buttons.Find(b=>b.Target==20).Rect.center.x>buttons.Find(b=>b.Target==22).Rect.center.x)!=rtl)
                        throw new InvalidOperationException("Sort targets not mirrored");
                    Snap((rtl?"Ar":"En")+"Sort"+bin);
                }
                Tap(20+(bin+1)%3);
                for(int i=0;i<3;i++) yield return frame;
                Check(true,2);
                if(!sortState.wrong || !sortState.hint || JsonUtility.ToJson(story)!=snapshot || mode!=ScreenMode.Sorting)
                    throw new InvalidOperationException("Wrong bin mutated progress or missed its hint");
                Snap("Retry"+bin);
                if(bin==1)
                {
                    arabic=false;
                    for(int i=0;i<4;i++) yield return frame;
                }
                Tap(20+bin);
                for(int i=0;i<180 && busy;i++) yield return frame;
                for(int i=0;i<3;i++) yield return frame;
                if(busy || mode!=ScreenMode.Play || Step!=TaskId.Pickup || story.carried!=-1 ||
                    story.sorted!=(1<<bin) || LoadStory().sorted!=story.sorted)
                    throw new InvalidOperationException("Deposit went to wrong bin");
                Debug.Log("[MS02] Sorting mirrored, retry and persisted once "+bin);
            }
            else if(inspect is Inspection.Cleaning or Inspection.FigView or Inspection.Fill)
            {
                for(int i=0;i<60;i++) yield return frame;
                if(first) ToggleCamera();
                var expected=inspect==Inspection.Cleaning?Tool.Grabber:inspect==Inspection.FigView?Tool.Sapling:Tool.Can;
                int slot=expected==Tool.Grabber?11:expected==Tool.Sapling?13:14;
                if(Needed!=expected) throw new InvalidOperationException("Incorrect mission "+Step);
                var snapshot=JsonUtility.ToJson(story);
                foreach(bool rtl in new[]{false,true})
                {
                    string prefix=(rtl?"Ar":"En")+expected;
                    arabic=rtl;
                    Equip(Tool.Hand);
                    for(int i=0;i<6;i++) yield return frame;
                    Tap(7);
                    for(int i=0;i<5;i++) yield return frame;
                    Check(rtl,2);
                    if(mode!=ScreenMode.Inventory || buttons.FindAll(b=>b.Target==slot).Count!=1)
                        throw new InvalidOperationException("Missing tool "+expected);
                    Snap(prefix+"Bag");
                    Tap(slot);
                    for(int i=0;i<150 && busy;i++) yield return frame;
                    for(int i=0;i<6;i++) yield return frame;
                    if(busy || mode!=ScreenMode.Play || tool!=expected || buttons.Exists(b=>b.Target==7) ||
                        snapshot!=JsonUtility.ToJson(story))
                        throw new InvalidOperationException("Equip failed "+expected);
                    Snap(prefix+"Ready");
                }
                Debug.Log("[MS02] Bilingual bag and equip passed "+expected);
            }
            else if(inspect is Inspection.CleaningDemo or Inspection.PlantingDemo or Inspection.PumpDemo
                or Inspection.FigPractice or Inspection.WasteDemo or Inspection.BeanDemo or Inspection.HarvestDemo or Inspection.LunchDemo)
            {
                for(int i=0;i<1800 && demonstration==null;i++) yield return frame;
                var d=demonstration??throw new InvalidOperationException("Missing demo "+inspect);
                // A scene that opens immediately may already be paused by initial focus loss.
                for(int i=0;i<15;i++) yield return frame;
                if(d.Paused)
                {
                    Debug.Log("[MS02] Resuming lesson paused on launch "+inspect);
                    Tap(823);
                    for(int i=0;i<4;i++) yield return frame;
                    if(d.Paused) throw new InvalidOperationException("Initial resume failed");
                }
                Tap(823);
                float paused=d.Phase;
                d.Tick(1);
                for(int i=0;i<4;i++) yield return frame;
                if(!d.Paused || d.Phase!=paused) throw new InvalidOperationException("Pause failed");
                Snap("Paused"+inspect);
                Tap(823);
                if(d.Paused) throw new InvalidOperationException("Resume failed");
                Tap(821);
                if(d.Phase!=0) throw new InvalidOperationException("Replay failed");
                int steps=0;
                bool previous=false,reviewed=false;
                while(!d.Finished && steps++<16)
                {
                    if(inspect==Inspection.WasteDemo && previous && !d.Result)
                    {
                        // Sample one continuous pass, including first and last poses.
                        arabic=true;
                        int count=Mathf.RoundToInt(d.Duration*20);
                        for(int i=0;i<=count;i++)
                        {
                            if(i>0) d.Tick(d.Duration/count);
                            yield return frame;
                            if(d.Index==0)
                            {
                                Vector3 root=pot.InverseTransformPoint(cuttingDemo.TransformPoint(new Vector3(0,-.1f,0)));
                                if(root.y>CupSoilTop-.005f || root.y<.15f || new Vector2(root.x,root.z).magnitude>.07f)
                                    throw new InvalidOperationException("Cutting root lost contact "+root);
                            }
                            if(d.Index==2)
                            {
                                Vector3 centre=crumb.localPosition;
                                if(centre.y-.0325f<CounterRim && new Vector2(centre.x,centre.z).magnitude+.0585f>CounterOpening)
                                    throw new InvalidOperationException("Sponge crossed rim");
                            }
                            if(i<count && Environment.GetEnvironmentVariable("STILLS_ONLY")!="true") Snap("motion"+d.Index+i.ToString("D3"));
                        }
                        d.Replay();
                        Debug.Log("[MS02] Animated sample verified "+d.Index+" frames="+count);
                    }
                    d.Tick(d.Duration*.60f);
                    foreach(bool rtl in new[]{true,false})
                    {
                        arabic=rtl;
                        for(int i=0;i<4;i++) yield return frame;
                        Check(rtl,2);
                        if(!OverlayVisible || !lessonProgress || Mathf.Abs(lessonProgress.fillAmount-d.MotionTime)>.002f ||
                            buttons.Exists(b=>b.Target==822) || !buttons.Exists(b=>b.Target==823))
                            throw new InvalidOperationException("Invalid controls "+inspect+" "+d.Index);
                        if(!previous || d.Index!=0 || reviewed)
                            Snap((rtl?"Ar":"En")+inspect+(d.Short?"Brief":"Step")+d.Index);
                    }
                    if(d.Index==1 && !previous)
                    {
                        Tap(820);
                        if(d.Index!=0 || d.Phase!=0) throw new InvalidOperationException("Previous failed");
                        previous=true;
                        continue;
                    }
                    d.Tick(60);
                    for(int i=0;i<5;i++) yield return frame;
                    if(d.CanReview)
                    {
                        Snap("Review"+inspect);
                        Tap(824);
                        if(d.Short || d.Index!=0) throw new InvalidOperationException("Full review failed");
                        reviewed=true;
                        continue;
                    }
                    if(d.Result) Snap("Result"+inspect);
                    Tap(822);
                }
                for(int i=0;i<5;i++) yield return frame;
                if(!previous || !d.Finished || demonstration!=null || buttons.Exists(b=>b.Target>=820 && b.Target<=824)
                    || (inspect==Inspection.CleaningDemo && !reviewed))
                    throw new InvalidOperationException("Lesson did not close "+inspect);
                if(inspect==Inspection.FigPractice)
                {
                    for(int i=0;i<1800 && capturePending;i++) yield return frame;
                    if(capturePending || Step!=TaskId.Home || LoadStory().task!=Step || !moisture.gameObject.activeSelf)
                        throw new InvalidOperationException("Post-cover irrigation did not persist "+Step);
                    Snap("Watered");
                }
                Debug.Log("[MS02] Lesson taps and both languages passed "+inspect+" steps="+steps);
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

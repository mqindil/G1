"""Attach the photo rig only to the disposable Linux checkout."""
from pathlib import Path
import shutil
s=Path('GrowingStreetUnity/Assets/Scripts')
def patch(file,anchor,insert):
    p=s/file
    data=p.read_text()
    assert data.count(anchor)==1
    p.write_text(data.replace(anchor,anchor+'\n'+insert))

shutil.copy('ci/ms03/SliceProof.cs',s)
patch('GardenGame.cs','            RenderControls();','            SliceLens();')
patch('ProfileProof.cs','                Snap("ArTitle");','''                yield return SliceProof(Snap);
                ShotEvent("quit FirstProfile");
                File.WriteAllText(Path.Combine(folder,"done"),"OK");
                Application.Quit(0);
                yield break;''')
patch('ProfileProof.cs','                Snap(inspect.ToString());','                if(inspect==Inspection.Arrival) yield return GardenProof(Snap);')
builder=s.parent/'Editor/StreetLinux.cs'
# Only the isolated metrics pass needs Unity's development player.
patch('ProfileProof.cs','            if(string.IsNullOrEmpty(folder)) yield break;',"""
            ShotEvent("start "+inspect+" renderer="+SystemInfo.graphicsDeviceName);
            if(Debug.isDebugBuild!=(Environment.GetEnvironmentVariable("METRICS_ONLY")=="1"))
                throw new InvalidOperationException("Wrong player type for this pass");""")
patch('ProfileProof.cs','            void Snap(string name)\n            {',
      '''                if(Debug.isDebugBuild) return;
                if(PairsOnly && (name is "Title" or "English" or "Arabic" or "Selected" or "ArTitle" or "Arrival"))
                {
                    ShotEvent("skip "+name);
                    return;
                }
                ShotEvent("read "+name);''')
patch('ProfileProof.cs','                Destroy(image);','                ShotEvent("done "+name);')
patch('ProfileProof.cs','                if(inspect==Inspection.Arrival) yield return GardenProof(Snap);',
      '                ShotEvent("quit "+inspect);')

patch('ProfileProof.cs','                Snap("Selected");','                ShotEvent("begin Lobby");')
source=builder.read_text()
assert source.count('options=BuildOptions.None')==1
source=source.replace('        string path=',"""        Export("player",BuildOptions.None);
        Export("metrics",BuildOptions.Development);
    }
    static void Export(string directory, BuildOptions mode) {
        string path=""").replace('../../player/Street.x86_64','../../"+directory+"/Street.x86_64')
builder.write_text(source.replace('options=BuildOptions.None','options=mode'))
patch('ProfileProof.cs','                Debug.Log("[MS02] Radar geometry, route, resume and both languages passed "+inspect);',
      '                yield return RoomProof(Snap);')

# Import the previous mesh factory, shader and wash under distinct resource
# names in the disposable checkout only. All other assets and cameras match.
baseline=Path('crown-baseline/GrowingStreetUnity/Assets')
if baseline.exists():
    resources=s.parent/'Resources/Maadi'
    old=baseline/'Resources/Maadi'
    before=(baseline/'Scripts/GardenCrown.cs').read_text()
    (s/'PriorCrown.cs').write_text(before.replace('GardenCrown','PriorCrown').replace('Maadi/LeafWash','Maadi/PriorWash'))
    (resources/'PriorCrown.shader').write_text((old/'GardenCrown.shader').read_text().replace('GrowingStreet/GardenCrown','GrowingStreet/PriorCrown'))
    shutil.copy(old/'LeafWash.png',resources/'PriorWash.png')
    plant=s/'Canopy.cs'
    source=plant.read_text()
    key='            GardenCrown.Plant(root,at,s,at==PatioTrees[2] || at==PatioTrees[3]);'
    assert source.count(key)==1
    plant.write_text(source.replace(key,'            if(System.Environment.GetEnvironmentVariable("PRIOR_CROWN")=="1")\n    '+key.replace('GardenCrown','PriorCrown')+'\n            else\n    '+key))

# MS-04 comparisons run in isolated processes of the same player. Only the
# disposable Linux project contains the previous trowel action and scarf meshes.
home=Path('home-baseline/GrowingStreetUnity/Assets')
if home.exists():
    old=home/'Resources/Maadi'
    resources=s.parent/'Resources/Maadi'
    portraits=Path('portrait-baseline/GrowingStreetUnity/Assets/Resources/Maadi')
    rig=s/'FamilyRig.cs'
    rig.write_text(rig.read_text().replace('static bool LegacyPortrait=>false;', 'internal static bool LegacyPortrait;'))
    for item in ('Pupil.png','Kin.png','Faces.jpg','Grandpa.bytes','GrandpaFar.bytes'):
        shutil.copy(portraits/item,resources/('Batch6'+item))
    (resources/'Batch6Family.shader').write_text((portraits/'Family.shader').read_text().replace('GrowingStreet/Family','GrowingStreet/Batch6Family'))
    for stem in ['Grandma','GrandmaFar']:
        shutil.copy(old/(stem+'.bytes'),resources/('Prior'+stem+'.bytes'))
    patch('CourtyardArt.cs','    public static class CourtyardArt\n    {',
          '        internal static readonly bool PriorHome=System.Environment.GetEnvironmentVariable("PRIOR_HOME")=="1";')
    def replace(file,anchor,replacement):
        p=s/file
        data=p.read_text()
        assert data.count(anchor)==1, (file,anchor)
        p.write_text(data.replace(anchor,replacement))
    replace('FamilyRig.cs','Resources.Load<TextAsset>("Maadi/"+asset)',
            'Resources.Load<TextAsset>("Maadi/"+(LegacyPortrait && name=="Grandpa"?"Batch6":CourtyardArt.PriorHome && name=="Grandma"?"Prior":"")+asset)')
    shutil.copy('ci/ms03/DayProof.cs',s)
    replace('SliceVisibility.cs','bool overview=view.orthographic && LiveMap;',
            'bool overview=!CourtyardArt.PriorHome && view.orthographic && LiveMap;')
    patch('StreetInterface.cs','        float entered;', '        float proofAlpha;')
    patch('StreetInterface.cs','            float fade = 1-Mathf.Clamp01((Time.unscaledTime-entered)/.20f);',
          '            proofAlpha=.51f*fade;')
    replace('ProfileProof.cs','                        Snap(rtl?"ArRoute":"EnRoute");','''
                        string mapShot=rtl?"ArRoute":"EnRoute";
                        if(HomePair)
                        {
                            ShotEvent($"overlay {mapShot} opening={proofAlpha:F6}");
                            CheckLens(mapShot+"Opening");
                            Snap(mapShot+"Opening");
                            for(int j=0;j<20 && (proofAlpha>0 || j<2);j++) yield return frame;
                            if(proofAlpha>0) throw new InvalidOperationException("Map fade did not settle");
                            CheckLens(mapShot);
                            ShotEvent($"overlay {mapShot} settled={proofAlpha:F6}");
                        }
                        Snap(mapShot);''')
    replace('ProfileProof.cs','            void Snap(string name)', '''
#if DEVELOPMENT_BUILD
            using var dayCalls=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render,"Draw Calls Count");
            using var dayTris=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render,"Triangles Count");
            var dayPath=Path.Combine(folder,"APX-Day.csv");
            if(inspect==Inspection.Dig) File.WriteAllText(dayPath,"shot,drawCalls,triangles\\n");
#endif
            void Snap(string name)''')
    replace('ProfileProof.cs','                if(Debug.isDebugBuild) return;', '''
#if DEVELOPMENT_BUILD
                if(inspect==Inspection.Dig && name=="ArRoute")
                {
                    using var table=new StreamWriter(Path.Combine(folder,"APX-MapMeshes.csv"));
                    table.WriteLine("name,mesh,triangles");
                    foreach(var renderer in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                    {
                        if(!renderer.enabled || !renderer.isVisible || renderer.forceRenderingOff) continue;
                        var mesh=renderer is SkinnedMeshRenderer smr?smr.sharedMesh:renderer.TryGetComponent<MeshFilter>(out var mf)?mf.sharedMesh:null;
                        if(mesh) table.WriteLine($"{renderer.name},{mesh.name},{mesh.GetIndexCount(0)/3}");
                    }
                }
                if(inspect==Inspection.Dig)
                    File.AppendAllText(dayPath,$"{name},{dayCalls.LastValue},{dayTris.LastValue}\\n");
#endif
                if(Debug.isDebugBuild) return;''')
    old_actions=(home/'Scripts/GardenActions.cs').read_text()
    start=old_actions.index('        IEnumerator ActOut(')
    end=old_actions.index('        static Vector3 Drop(',start)
    replace('GardenActions.cs','        IEnumerator ActOut(',
            old_actions[start:end].replace('soilLaunch.Length','10').replace('IEnumerator ActOut(','IEnumerator ApprovedActOut(')+'        IEnumerator ActOut(')
    patch('GardenGame.cs','            Application.targetFrameRate = 30;', '            if(HomePair) Time.captureDeltaTime=1f/30f;')
    patch('ProfileProof.cs','                        Snap(rtl?"ArHud":"EnHud");', '''
                        if(HomePair)
                        {
                            CheckLens(rtl?"ArHud":"EnHud");
                            if(!CourtyardArt.PriorHome)
                            {
                                if(dayCue!=Local("MakeHole") || pendingCue!=null)
                                    throw new InvalidOperationException("Unexpected digging cue: "+dayCue);
                                Tap(986);
                                if(pendingCue!=dayCue) throw new InvalidOperationException("Replay did not queue");
                            }
                        }''')
    patch('ProfileProof.cs','                        Snap(rtl?"ArPrompt":"EnPrompt");', '''
                        if(HomePair)
                        {
                            CheckLens(rtl?"ArPrompt":"EnPrompt");
                            if(!CourtyardArt.PriorHome && dayCue!=Local("ChooseSpade"))
                                throw new InvalidOperationException("Missing tool prompt");
                        }''')
    replace('ProfileProof.cs','                yield return RoomProof(Snap);','''
                if(HomePair && inspect==Inspection.Bedroom)
                {
                    int savedGuide=story.guide;
                    story.guide=1;
                    foreach(bool rtl in new[]{false,true})
                    {
                        arabic=rtl;
                        for(int i=0;i<6;i++) yield return frame;
                        string letter=rtl?"ArLetter":"EnLetter";
                        CheckLens(letter);
                        Snap(letter);
                        if(!CourtyardArt.PriorHome && dayCue!=Local("FenceLetter"))
                            throw new InvalidOperationException("Missing opening caption");
                    }
                    story.guide=savedGuide;
                }
                yield return RoomProof(Snap);''')
    patch('ProfileProof.cs','                    Snap("EnToolReady");', '''
                    if(HomePair)
                    {
                        for(int grade=1;grade<=6;grade++)
                            if(AutoDayVoice(grade)!=(grade<=2)) throw new InvalidOperationException("Voice grade");
                        SetLightingPreset(MaadiTimeOfDay.Morning,0);
                        busy=true;
                        chosen=1;
                        Time.captureDeltaTime=1f/30f;
                        foreach(var stroke in new[]{Act.Dig,Act.Cover})
                        {
                            story.task=stroke==Act.Dig?TaskId.Dig:TaskId.Cover;
                            ShowTree();
                            SetInspectionPose(Plot+new Vector3(0,.036f,-GardenReach.GroundReach),0,24);
                            yield return SettleAt(Plot,false,GardenReach.GroundReach);
                            var motion=CourtyardArt.PriorHome?ApprovedActOut(stroke,Plot):ActOut(stroke,Plot);
                            int tick=0;
                            while(motion.MoveNext())
                            {
                                yield return frame;
                                if(++tick==23)
                                {
                                    if(exhibition || storyCamera || first || Mathf.Abs(view.fieldOfView-57)>.01f ||
                                        workCamera<.99f || !flecks[4].gameObject.activeSelf)
                                        throw new InvalidOperationException("Missing gameplay stroke "+stroke+" "+view.fieldOfView);
                                    string picture=stroke==Act.Dig?"DigPlay":"CoverPlay";
                                    CheckLens(picture);
                                    Snap(picture);
                                }
                                if(tick>90) throw new InvalidOperationException("Soil timeout");
                            }
                            foreach(var f in flecks)
                                if(f.gameObject.activeSelf || (!CourtyardArt.PriorHome && f.GetComponent<MeshFilter>().sharedMesh!=flecks[17].GetComponent<MeshFilter>().sharedMesh))
                                    throw new InvalidOperationException("Soil particle leaked");
                        }
                        if(!CourtyardArt.PriorHome && soilPuff && soilPuff.gameObject.activeSelf)
                            throw new InvalidOperationException("Dust did not settle");
                        yield return DayProof(Snap,Tap);
                        busy=false;
                    }''')

if home.exists():
    shutil.copy('ci/ms03/ConnectedDay.cs',s)
    # The trolley can be outside the input camera. Keep its actual renderers
    # submitted while the observation camera is active, in this player only.
    patch('SliceVisibility.cs','                bool hide=d>item.distance*item.distance || item.house && d>144 || (!visible && !casts);',
          '                if(contactCamera && tank && r.transform.IsChildOf(tank)) hide=false;')
    patch('StreetInspection.cs','            PlayerPrefs.SetInt(GradeKey,2);','''            if(inspect==Inspection.Onboarding)
            {
                PlayerPrefs.SetInt(GradeKey,inspectStep);
                PlayerPrefs.SetInt(LanguageKey,inspectStep==1?1:0);
                // Let LoadAdventure initialize a fresh Day 1 save.
                capturePending=true;
                previousDelta=Time.captureDeltaTime;
                return;
            }''')
    patch('StreetInspection.cs','            if(inspect==Inspection.Off) yield break;',
          '            if(inspect==Inspection.Onboarding) { StartStory(); EndCapture(); yield break; }')
    replace('StoryLessons.cs','if(!string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("CAPTURE_DIR"))) continue;',
            'if(inspect!=Inspection.Onboarding && !string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("CAPTURE_DIR"))) continue;')
    replace('ProfileProof.cs','            if(inspect==Inspection.FirstProfile)','''            if(inspect==Inspection.Onboarding)
            {
                if(Environment.GetEnvironmentVariable("REOPEN")=="1")
                {
                    for(int j=0;j<24;j++) yield return new WaitForEndOfFrame();
                    if(!DayOneDone || !story.GreenKey || MissionGoal()!="AfterGarden" || !LoadStory().Valid() ||
                        confirmedGrade!=inspectStep || arabic!=(inspectStep==1) || Flat(hero.position,Plot)<1)
                        throw new InvalidOperationException("Lost day completion after restart");
                    Snap("G"+confirmedGrade+"-Reopen");
                    ShotEvent("PASS cold restart grade "+confirmedGrade);
                }
                else yield return ConnectedDay(Snap,Tap);
                File.WriteAllText(Path.Combine(folder,"done"),"OK");
                Application.Quit(0);
                yield break;
            }
            if(inspect==Inspection.FirstProfile)''')

    # The two processes share a dedicated directory, never the user's save.
    patch('GardenGame.cs','                owner=game;', '''                if(game.inspect==Inspection.Onboarding)
                {
                    string folder=System.Environment.GetEnvironmentVariable("TEST_SAVE");
                    System.IO.Directory.CreateDirectory(folder);
                    var disk=new SaveSystem(folder,Preview);
                    disk.Open(k=>false,k=>0,k=>"");
                    if(System.Environment.GetEnvironmentVariable("REOPEN")!="1")
                    {
                        disk.SetInt(GradeKey,game.inspectStep);
                        disk.SetInt(LanguageKey,game.inspectStep==1?1:0);
                        disk.Save();
                    }
                    isolated=false;
                    store=disk;
                    return;
                }''')

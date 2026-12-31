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
# disposable Linux project contains the approved shader and two extra suits.
home=Path('home-baseline/GrowingStreetUnity/Assets')
if home.exists():
    old=home/'Resources/Maadi'
    resources=s.parent/'Resources/Maadi'
    for stem in ['Grandma','GrandmaFar']:
        shutil.copy(old/(stem+'.bytes'),resources/('Prior'+stem+'.bytes'))
    (resources/'PriorTrim.shader').write_text((old/'Trim.shader').read_text().replace('GrowingStreet/Trim','GrowingStreet/PriorTrim'))
    patch('CourtyardArt.cs','    public static class CourtyardArt\n    {',
          '        internal static readonly bool PriorHome=System.Environment.GetEnvironmentVariable("PRIOR_HOME")=="1";')
    def replace(file,anchor,replacement):
        p=s/file
        data=p.read_text()
        assert data.count(anchor)==1, (file,anchor)
        p.write_text(data.replace(anchor,replacement))
    source=(home/'Scripts/CourtyardArt.cs').read_text()
    detail=source[source.index('        static string Detail('):source.index('        static readonly Dictionary<PrimitiveType')]
    replace('CourtyardArt.cs','        static string Detail(',detail.replace('string Detail(','string ApprovedDetail(')+'        static string Detail(')
    replace('CourtyardArt.cs','Finish(color, Detail(label,masonry))',
            'Finish(color, PriorHome ? ApprovedDetail(label=="Villa parapet"?"Roof parapet":label=="Villa cornice"?"Cornice":label,masonry) : Detail(label,masonry))')
    replace('CourtyardArt.cs','Resources.Load<Shader>("Maadi/Trim")','Resources.Load<Shader>(PriorHome?"Maadi/PriorTrim":"Maadi/Trim")')
    replace('FamilyRig.cs','Resources.Load<TextAsset>("Maadi/"+asset)',
            'Resources.Load<TextAsset>("Maadi/"+(CourtyardArt.PriorHome && name=="Grandma"?"Prior":"")+asset)')
    replace('Bedroom.cs','                Box(room,"Upper skirting",side*.067f','                if(!CourtyardArt.PriorHome) Box(room,"Upper skirting",side*.067f')
    replace('Bedroom.cs','                Box(room,"Upper skirting",side*.078f','                if(!CourtyardArt.PriorHome) Box(room,"Upper skirting",side*.078f')
    old_actions=(home/'Scripts/GardenActions.cs').read_text()
    start=old_actions.index('        IEnumerator ActOut(')
    end=old_actions.index('        static Vector3 Drop(',start)
    replace('GardenActions.cs','        IEnumerator ActOut(',
            old_actions[start:end].replace('IEnumerator ActOut(','IEnumerator ApprovedActOut(')+'        IEnumerator ActOut(')
    patch('GardenGame.cs','            Application.targetFrameRate = 30;', '            if(HomePair) Time.captureDeltaTime=1f/30f;')
    patch('ProfileProof.cs','                    Snap("EnToolReady");', '''
                    if(HomePair)
                    {
                        SetLightingPreset(MaadiTimeOfDay.Morning,0);
                        busy=true;
                        Time.captureDeltaTime=1f/30f;
                        exhibition=true;
                        photo_focus=RootPoint+Vector3.up*.17f;
                        photo_eye=photo_focus+new Vector3(1.17f,.79f,-.62f);
                        photo_lens=42;
                        yield return frame;
                        var digMotion=CourtyardArt.PriorHome?ApprovedActOut(Act.Dig,RootPoint):ActOut(Act.Dig,RootPoint);
                        int tick=0;
                        while(digMotion.MoveNext())
                        {
                            yield return frame;
                            if(++tick==23)
                            {
                                CheckLens("DigSoil");
                                Snap("DigSoil");
                            }
                            if(tick>90) throw new InvalidOperationException("Dig timeout");
                        }
                        busy=false;
                        foreach(var f in flecks)
                            if(f.gameObject.activeSelf) throw new InvalidOperationException("Soil particle leaked");
                    }''')

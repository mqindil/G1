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
                File.WriteAllText(Path.Combine(folder,"done"),"OK");
                Application.Quit(0);
                yield break;''')
patch('ProfileProof.cs','                Snap(inspect.ToString());','                if(inspect==Inspection.Arrival) yield return GardenProof(Snap);')
builder=s.parent/'Editor/StreetLinux.cs'
# Only the isolated metrics pass needs Unity's development player.
patch('ProfileProof.cs','            if(string.IsNullOrEmpty(folder)) yield break;',"""
            if(Debug.isDebugBuild!=(Environment.GetEnvironmentVariable("METRICS_ONLY")=="1"))
                throw new InvalidOperationException("Wrong player type for this pass");""")
patch('ProfileProof.cs','            void Snap(string name)\n            {',
      '                if(Debug.isDebugBuild) return;')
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

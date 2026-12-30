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

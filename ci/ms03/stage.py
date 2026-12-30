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
builder.write_text(builder.read_text().replace('options=BuildOptions.None','options=BuildOptions.Development'))
patch('ProfileProof.cs','                Debug.Log("[MS02] Radar geometry, route, resume and both languages passed "+inspect);',
      '                yield return RoomProof(Snap);')

"""Run from GrowingStreetUnity. Inspect exported geometries, not posed Unity actors."""
from pathlib import Path
from math import dist
import gzip, struct, re

rig=Path("Assets/Scripts/FamilyRig.cs").read_text()
reach=Path("Assets/Scripts/GardenReach.cs").read_text()
entries={"Hamza":1.25,"Omar":1.45,"Grandma":1.60,"Grandpa":1.70,"Vendor":1.68,
         "Walker":None,"Neighbour":1.66,"Schoolgirl":None,"Schoolboy":None,"OlderGirl":1.45}
for name,target in entries.items():
    resource="Walker" if name=="Neighbour" else name
    path=Path("Assets/Resources/Maadi")/(resource+".bytes")
    live=path.exists()
    if not live:
        path=Path("ArtSource/SheetModels")/path.name
    packet=gzip.decompress(path.read_bytes())
    if resource=="Walker":
        _,j,n,size=struct.unpack_from("<4sHHI",packet)
        end=12+12*j+20*n+size*2
        packet=packet[:end] if name=="Walker" else packet[end:]
    tag,count,n,size=struct.unpack_from("<4sHHI",packet)
    assert tag==b'OGS1' and count==15 and size%3==0
    joints=list(struct.iter_unpack("<3f",packet[12:192]))
    verts=list(struct.iter_unpack("<3h3bHH7B",packet[192:192+20*n]))
    faces=list(struct.iter_unpack("<3H",packet[192+20*n:]))
    assert len(faces)*3==size and max(max(f) for f in faces)<n
    assert all(0<=v[12]<15 and 0<=v[13]<15 for v in verts)
    y=[v[1]/16000 for v in verts]
    child=name in ("Hamza","Omar","Schoolgirl","Schoolboy","OlderGirl")
    bind=1.5625 if child else 1.50
    assert min(y)==0 and max(y)==bind
    for ankle in (11,14):
        assert min(v[1] for v in verts if v[12]==ankle)==0
    if name=="Hamza":
        assert "HamzaScale=1.25f/1.5625f" in reach and "GardenReach.HamzaScale*1.5625f" in rig
    elif name=="Walker":
        assert '"Walker"=>1.460625f*model.lossyScale.y' in rig
    elif live:
        assert float(re.search('"'+name+r'"=>([0-9.]+)f',rig)[1])==target
    if name=="Grandpa":
        cane=[i for i,v in enumerate(verts) if v[6:8]==(65535,65535) and v[11]==0]
        assert cane==list(range(cane[0],n)) and all(verts[i][12]==5 for i in cane)
        assert min(y[i] for i in cane)==0
        mask=[sum(i>=cane[0] for i in f) for f in faces]
        assert set(mask)=={0,3} and mask==sorted(mask)
        length=dist(joints[3],joints[4])+dist(joints[4],joints[5])
        for sway in (-1,0,1):
            assert dist(joints[3],(-.247,.815+.034*max(0,sway),.129+.046*sway))<length
    print(name,"height unconfirmed" if target is None else f"{target} m",len(faces),"triangles", "runtime" if live else "source only")

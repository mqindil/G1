"""Validate packed OGS1 data without importing Unity or third-party models."""
import gzip,struct
from pathlib import Path
root=Path("GrowingStreetUnity/Assets/Resources/Maadi")
rest=None
for stem in ["Junior","Hamza","Senior"]:
    for suffix in ("","Far"):
        asset=stem+suffix
        raw=gzip.decompress((root/(asset+".bytes")).read_bytes())
        tag,joints,vertices,indices=struct.unpack_from("<4sHHI",raw)
        assert tag==b'OGS1' and joints==15 and indices%3==0
        assert len(raw)==12+12*joints+vertices*20+indices*2
        pose=raw[12:192]
        rest=rest or pose
        assert pose==rest, asset+" changes the tool skeleton"
        rows=list(struct.iter_unpack("<3h3bHH7B",raw[192:-2*indices]))
        assert all(0<=row[-3]<joints and 0<=row[-2]<joints for row in rows)
        assert max(r[1] for r in rows)==25000 and min(r[1] for r in rows)==0
        assert max(x[0] for x in struct.iter_unpack("<H",raw[-2*indices:]))<vertices
        low,high=(3000,4200) if suffix else (6000,8500)
        print(asset,vertices,indices//3,flush=True)
        assert low<=indices//3<=high
assert len(gzip.decompress((root/'SliceLight.bytes').read_bytes()))==160*160*5*4
for name,fmt in [('Pupil',48),('Meadow',50),('Sienna',50)]:
    assert struct.unpack_from(">II",(root/(name+".png")).read_bytes(),16)==(512,512)
    assert "textureFormat: "+str(fmt) in (root/(name+".png.meta")).read_text()

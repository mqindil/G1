"""Validate packed OGS1 data without importing Unity or third-party models."""
import gzip,struct
from pathlib import Path
root=Path("GrowingStreetUnity/Assets/Resources/Maadi")
rest=None
ratios={"Junior":5,"Hamza":5.7,"Senior":6.5}
for stem in [*ratios,"Omar","Grandma","Grandpa"]:
    if stem not in ratios: rest=None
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
        assert max(r[1] for r in rows)==(24000 if stem in ("Grandma","Grandpa") else 25000) and min(r[1] for r in rows)==0
        assert max(x[0] for x in struct.iter_unpack("<H",raw[-2*indices:]))<vertices
        low,high=(3000,4200) if suffix else (6000,8500)
        if stem in ratios:
            if not suffix:
                assert sum(r[-3]==8 and r[6]>0 and r[7]>0 for r in rows)==269
            chin=min(r[1] for r in rows if r[-3]==2)
            assert abs(25000/(25000-chin)-ratios[stem])<.002
        else:
            low,high=(2000,3000) if suffix else (4000,6000)
            assert sum(r[-4]>128 for r in rows)>16
        print(asset,vertices,indices//3,flush=True)
        assert low<=indices//3<=high
assert len(gzip.decompress((root/'SliceLight.bytes').read_bytes()))==160*160*5*4
for name,fmt in [('Kin',48),('Pupil',48),('Meadow',50),('Sienna',50)]:
    assert struct.unpack_from(">II",(root/(name+".png")).read_bytes(),16)==(512,512)
    assert "textureFormat: "+str(fmt) in (root/(name+".png.meta")).read_text()

assert struct.unpack_from(">II",(root/"LeafWash.png").read_bytes(),16)==(256,256)
# The CI renderer already depends on Pillow. Check every half-atlas
# separately so an opaque face in the wrong quadrant cannot pass.
if __import__('sys').argv[1:]==['--portraits']:
    from PIL import Image
    with Image.open(root/'Kin.png') as atlas:
        for x,y in [(256,0),(0,256),(256,256)]:
            tile=atlas.crop((x,y,x+256,y+256)).convert('RGBA')
            assert tile.getchannel('A').getextrema()==(255,255)
            assert tile.convert('L').getextrema()[0]<75

    with Image.open(root/'LeafWash.png') as wash:
        assert wash.convert("RGBA").getchannel("A").getextrema()==(255,255)
        assert wash.convert("L").getextrema()[0]>48, "Missing or black leaf pigment"

# Test the packed mesh as loaded by the player, after position quantization.
from collections import Counter
with gzip.open(root/'CrownSprays.bytes','rb') as stream:
    assert stream.read(4)==b'ZLF1'
    for level,(wood,lo,hi) in enumerate([(420,1800,2800),(308,700,1000),(48,1,250)]):
        count,tris=struct.unpack('<HH',stream.read(4))
        points=list(struct.iter_unpack('<3h3b6B',stream.read(count*15)))
        assert len(points)==count and lo<=tris+wood<=hi
        assert all(124**2<=sum(x*x for x in p[3:6])<=130**2 and min(p[6:])>0 for p in points)
        edges=Counter()
        for _ in range(tris):
            a,b,c=struct.unpack('<3H',stream.read(6))
            assert max(a,b,c)<count and len({a,b,c})==3
            u=[points[b][k]-points[a][k] for k in range(3)]
            v=[points[c][k]-points[a][k] for k in range(3)]
            assert any(u[k]*v[k-1]!=u[k-1]*v[k] for k in range(3))
            edges.update([(a,b),(b,c),(c,a)])
        assert all(n==1 and edges[b,a]==1 for (a,b),n in edges.items())
        print("S1 crown",level,tris+wood,"triangles")
    assert not stream.read(1)

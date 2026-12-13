"""Blender 4.3. Run from the Unity folder with blender -b --factory-startup -P ArtSource/pottery.py."""
import bpy, bmesh
from math import tau, sin, cos
from pathlib import Path
from struct import pack

# Thrown red clay with a rolled rim, cobalt and ivory slip bands, and a fluted belly.
profile = [(0,.00),(.125,.00),(.136,.012),(.136,.03),(.13,.038),(.154,.062),
           (.186,.095),(.197,.124),(.202,.14),(.211,.19),(.208,.238),(.198,.265),
           (.193,.279),(.191,.284),(.192,.293),(.197,.302),(.21,.307),(.222,.31),
           (.228,.32),(.226,.34),(.216,.35),(.196,.351),(.186,.343),(.184,.323),
           (.175,.314),(.132,.32),(.052,.326),(0,.323)]
tones = ['703925','8c442b','ae5b39','90452e','bd643d','c97449','ba623f','e2a262',
         'd28b53','cb7946','c97644','ecbb79','1c6972','1e8381','236475','f2c685',
         'b85432','9b4027','bd613a','e49560','f1ab70','be6037','843824','623629',
         '482d21','5a3826','4c3025','43291c']
bm=bmesh.new()
colors={}
rings=[]
for k,(r,h) in enumerate(profile):
    row=[]
    for j in range(32 if r else 1):
        a=j*tau/32
        flute=cos(8*a) if 5<=k<=11 else 0
        dist=r+.006*flute
        vert=bm.verts.new((dist*cos(a),dist*sin(a),h))
        colors[vert]=bytes(min(255,round(c*(1+.088*flute))) for c in bytes.fromhex(tones[k]))
        row.append(vert)
    rings.append(row)
for lo,hi in zip(rings,rings[1:]):
    for j in range(32):
        face=[lo[j%len(lo)],lo[(j+1)%len(lo)],hi[(j+1)%len(hi)],hi[j%len(hi)]]
        bm.faces.new(list(dict.fromkeys(face)))
bmesh.ops.triangulate(bm,faces=list(bm.faces))
bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
bm.normal_update()
bm.verts.index_update()
assert all(v.is_manifold for v in bm.verts)
assert all(f.calc_area()>1e-7 for f in bm.faces)
dest=Path(__file__).resolve().parents[1]/'Assets/Resources/Maadi/Clay.bytes'
with dest.open('wb') as out:
    out.write(pack('<HH',len(bm.verts),len(bm.faces)))
    for v in bm.verts:
        x,y,z=v.co
        out.write(pack('<3h',round(x*10000),round(z*10000),round(y*10000))+colors[v])
    for f in bm.faces:
        out.write(pack('<3H',*(v.index for v in reversed(f.verts))))
print('Clay',len(bm.verts),len(bm.faces),dest.stat().st_size)
bm.free()

"""Build closed, opaque S1 foliage. blender -b --python-exit-code 1 -P ArtSource/crown_mesh.py
Y-up metres. Runtime keeps the existing trunks, roots, LOD bands and shared paint.
"""
import gzip, math, random, struct
from collections import Counter
from math import sin, cos, pi
from mathutils import Vector as V
from pathlib import Path

out=Path(__file__).resolve().parents[1]/"Assets/Resources/Maadi/CrownSprays.bytes"
up=V((0,1,0))
joint=V((.14,1.73,.085))

def axis(a):
    return V((sin(a),0,cos(a)))

def tone(a,b,t):
    t=min(1,max(0,t))
    return tuple(round(x+(y-x)*t) for x,y in zip(bytes.fromhex(a),bytes.fromhex(b)))

def build(level):
    pts,ns,paint,faces=[],[],[],[]
    def solid(local,indices,head,seed,highlight):
        start=len(pts)
        centre=sum(local,V((0,0,0)))/len(local)
        # Transfer shading from an ellipsoid around the branch, avoiding
        # lighting seams between blades. Every leaf has a closed underside.
        delta=centre-head
        shared=V((delta.x,1.45*delta.y+.18,delta.z))
        if shared.length<.01: shared=up
        shared.normalize()
        for p in local:
            radial=p-centre
            normal=(.64*shared+.23*radial.normalized()+.13*up).normalized()
            light=.49+highlight+.34*delta.y+.21*normal.y+.11*sin(seed*1.89)+.58*radial.y
            green=tone("306D50","A5BD4D",light)
            purple=tone("584D82","E5B3E6",light) if seed%5 in (1,2,4) else green
            pts.append(p)
            ns.append(normal)
            paint.append(green+purple)
        for a,b,c in indices:
            x,y,z=local[a],local[b],local[c]
            n=(y-x).cross(z-x)
            assert n.length>1e-6
            if n.dot(x-centre)<0: b,c=c,b
            faces.append((a+start,b+start,c+start))

    def tuft(c,r,head,seed,sides,tilt,base=False):
        rng=random.Random(5303+seed)
        phi=rng.random()*2*pi
        long=axis(phi)
        cross=up.cross(long)
        slope=up*cos(tilt)+long*sin(tilt)
        tangent=cross.cross(slope)
        if not base and level==0 and sides==6:
            # Staggered leaf whorls give a rounded rim without broad flat fans.
            local=[]
            indices=[]
            squash=rng.uniform(.55,.81)
            for belt in range(2):
                for j in range(5):
                    a=(j+.5*belt)*2*pi/5
                    local.append(c+r*(tangent*(cos(a)*rng.uniform(.79,1.1))+
                        cross*(sin(a)*rng.uniform(.72,1.07))+
                        slope*((belt-.5)*squash*.85+rng.uniform(-.14,.14))))
            local.extend([c+r*(slope*squash+.16*tangent),c-r*(slope*squash+.13*tangent)])
            for j in range(5):
                k=(j+1)%5
                indices.extend([(j,k,5+j),(5+j,k,5+k),(5+j,5+k,10),(j,k,11)])
            solid(local,indices,head,seed,0)
            return
        ring=[]
        for k in range(sides):
            a=2*pi*k/sides
            ring.append(c+r*(tangent*(cos(a)*rng.uniform(.92,1.18))+
                cross*(sin(a)*rng.uniform(.74,1.04))+slope*rng.uniform(-.11,.11)))
        local=ring+[c+r*(.58*slope+.07*tangent),c-r*(.46*slope+.10*tangent)]
        indices=[(j,(j+1)%sides,k) for j in range(sides) for k in (sides,sides+1)]
        solid(local,indices,head,seed,-.16 if base else 0)
    for i in range(7):
        radius=.96+.12*cos(i*5) if i<6 else 1.12
        head=joint+axis(i*pi/3)*1.11+up*(.98+.12*(i%3)+.20*sin(i*7)) if i<6 else joint+up*1.55
        tuft(head,radius*(.69,.77,.93)[level],head,i*100,(8,6,6)[level],.07*sin(i),True)
        for j in range((11,7,2)[level]):
            seed=100*i+j+1
            # Golden-angle sprays wrap from the underside up over the crown.
            v=(j+.45)/(11,7,2)[level]
            angle=j*2.399963+i*1.7
            spread=.614*math.sqrt(max(0,1-(2*v-1)**2))+.073*sin(seed*6.7)
            y=(v-.43)*.776+.058*cos(seed*3)
            c=head+radius*(axis(angle)*spread+up*y)
            size=radius*((.358,.467,.595)[level]+.047*cos(seed*4.3))
            tuft(c,size,head,seed,(6,5,4)[level],.45*sin(seed*1.54))
            if level==0 and j<10:
                rim=c+radius*(.263*axis(angle+.34)+up*(.083*sin(seed*7)-.03))
                tuft(rim,radius*(.173+.039*cos(seed)),head,seed+47,5,.61*sin(seed*.87))
    edges=Counter((a,b) for face in faces for a,b in zip(face,face[1:]+face[:1]))
    assert all(n==1 and edges[b,a]==1 for (a,b),n in edges.items())
    assert all(abs(n.length-1)<.0001 for n in ns)
    return pts,ns,paint,faces

def bake():
    data=bytearray(b'ZLF1')
    for level in range(3):
        pts,ns,paint,faces=build(level)
        print("leaf mesh",level,len(pts),len(faces))
        data+=struct.pack('<HH',len(pts),len(faces))
        for p,n,c in zip(pts,ns,paint):
            data+=struct.pack('<3h3b6B',*[round(v*4000) for v in p],*[round(v*127) for v in n],*c)
        for tri in faces: data+=struct.pack('<3H',*tri)
    out.write_bytes(gzip.compress(data,compresslevel=9,mtime=0))

if __name__=="__main__": bake()

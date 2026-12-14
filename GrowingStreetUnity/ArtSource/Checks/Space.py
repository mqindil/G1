"""Run from GrowingStreetUnity. Broad-phase planar checks for the current Maadi
layout. Dimensions are conservative fixture footprints in metres, excluding
intended shared supports, overhangs and planting. No Unity physics required."""
from math import hypot,cos,sin,pi
from itertools import combinations
from pathlib import Path
import re
s=Path('Assets/Scripts/StreetDetails.cs').read_text()
def var(n):return float(re.search(n+r'=(-?[.\d]+)f',s)[1])
def pt(n): return tuple(map(float,re.search(n+r'=new\(([-.\d]+)f,0,([-.\d]+)f',s).groups()))
x,z=map(var,['VillaX','VillaZ'])
edge,end=map(var,['EdgeX','EdgeZ'])
street,streetz=map(var,['StreetX','StreetZ'])
step=var('BlockStep')
b=[]
def rect(label,x,z,w,d): b.append((label,x,z,w/2,d/2))
def villa(x,z,side):
 a,c=3.00,2.18;k=3.16
 dx,dz=side
 rect('house '+str((x,z)),x+dx*(k-c)/2,z+dz*(k-c)/2,k+c if dx else a*2,k+c if dz else a*2)
for side in (-1,1):
 villa(side*x,z,(0,1))
 for i in ([-1,1] if side<0 else [-1,0,1]):villa(i*7.52,side*16.35,(0,-side))
 rect('rail x',side*edge,0,.342,2*end-.36)
 if side>0:rect('rail z',0,end,2*edge-.36,.342)
 rect('south fence',side*(edge+1.48)*.5,-end,edge-1.48-.36,.342)
 rect('rail return',side*3.32,-(end+18.73)/2,.342,18.73-end-.36)
 rect('road tree',side*3.76,-14.33,.35,.35)
rect('market curb',0,-18.73,6.64-.36,.342)
rect('seat',-2.46,-16.16,.61,2.06)
for side in [-1,1]:
 rect('garden strip',side*6.55,-1,1.33,7.4)
 for i in range(3):rect('light',side*10.27,-9.8+i*8.48,.24,.24)
for i in range(5):villa(20.42+.3*(i%2),(i-2)*step,(-1,0))
rect('nursery',*pt('Nursery'),3.4,3.76)
sx,sz=pt('Stand')
def row(text,pat):
    return [float(v) for v in re.search(pat,text).groups()]
# Counter and service crates must be separate pieces, never one bounding box.
rect('counter',sx,sz,2.76,.92)
for dx,dz,w,d in re.findall(r'"Crate",Stand.x([-+.\d]+)f,.38f,Stand.z([-+.\d]+)f,([.\d]+)f,.76f,([.\d]+)f',s):
    rect('crate',sx+float(dx),sz+float(dz),float(w),float(d))
assert sum(r[0]=='crate' for r in b)==2
px,ds,pz=row(s,r'MarketPlanter.*?new\(([-.\d]+)f\+([.\d]+)f\*i,.*?,([-.\d]+)f')
for i in range(4):rect('market herbs',px+i*ds,pz,.556,.543)
gate=Path('Assets/Scripts/MarketTrip.cs').read_text()
span=float(re.search(r'GateSpan=([.\d]+)f',gate)[1])
for sign in [-1,1]:
    rect('side bed',sign*3.27,z,.59,3.31)
    rect('open gate',sign*span,var('GateZ')-span/2,.095,span)
tx,tz=pt('WaterPoint')
rect('tap',tx,tz-.017,1.39,.75)
rect('herbs',tx-.29,tz-1.8,1.34,.43)
rect('hose',tx+.1,tz-.92,.71,.71)
rect('rear border',0,11.88,20.85,.84)
rect('bench',5.55,5.66,2,.68)
for sign in (-1,1):
 rect('arch',sign*2.111,var('GateZ'),2.148,.789)
 rect('pergola',5.5+sign*1.35,5,.16,.16)
for bx in (-2.7,0,2.7):rect('bed',bx,0,1.744,1.292)
for i in range(3):rect('pot',-6.38+i*.64,4.13,.42,.42)
def circleclear(a,b):return hypot(max(abs(a[1]-b[1])-a[3]-b[3],0),max(abs(a[2]-b[2])-a[4]-b[4],0))
for i in range(4):rect('east tree',16.98,(i-1.5)*step,.3,.3)
for i in range(4):rect('west tree',-17.10,-14.95+9.82*i,.3,.3)
for cx,cz in [(-4.1,-4.31),(5.5,-4.2),(-7.62,3.18),(7.81,-.8),(2.36,9.42),(-8.29,-2.73),(-2.36,-11.10),(-7.9,7.3),(10.1,-5.25),(8.45,8.2)]:
 rect('trunk',cx,cz,.55,.55)
pairs=[(a[:3],v[:3]) for a,v in combinations(b,2) if circleclear(a,v)<.0001]
print(len(b),'footprints. Overlaps',pairs)
assert not pairs
def gap(px,pz):
 return min((hypot(max(abs(px-u)-w,0),max(abs(pz-v)-h,0)),n) for n,u,v,w,h in b)
walk=Path('Assets/Scripts/StreetWalks.cs').read_text()
for line in [s for s in walk.splitlines() if 'Patio(' in s and 'static' not in s]:
 pts=[tuple(map(float,p)) for p in re.findall(r'Patio\(([-.\d]+)f,([-.\d]+)f\)',line)]
 nearest=min(gap(ax+(bx-ax)*t/200,az+(bz-az)*t/200) for (ax,az),(bx,bz) in zip(pts,pts[1:]+pts[:1]) for t in range(201))
 assert nearest[0]>.34, nearest
 print('patio route',nearest)
walker=min(gap(8.84+.3*(z/100+5.12)/10.97,z/100) for z in range(-512,586))
assert walker[0]>.34,walker
routes=Path('Assets/Scripts/StreetWalks.cs').read_text()
dx,dz,span=row(routes,r'seller=Resident.*?Vector3\(([-.0-9]+)f,.032f,([-.0-9]+)f\).*?Vector3.right\*([.0-9]+)f'.replace('.*?',r'[\s\S]*?'))
seller=min(gap(sx+dx+span*i/100,sz+dz) for i in range(101))
assert 'Shop return' in s and abs(sz-1.99+var('kerb'))<.001
assert abs(dx+span*.5)<.001 and abs(dx)+.42<1.29
print('seller minimum clearance',seller)
assert seller[0]>.42
route=[(0,-3.32),(0,-7.4),(0,-12.54),(sx,sz+1.25)]
print('Gate-to-counter clearances')
for (x,z),(xx,zz) in zip(route,route[1:]):
 g=min(gap(x+(xx-x)*t/200,z+(zz-z)*t/200) for t in range(201))
 assert g[0]>.278
 print(g)
assert gap(tx,tz+.8)[0]>.278
# Body envelope, including mirrors, at all four curves and straight roads.
x=street-3.3;z=streetz-3.3
for rad in (4.42,2.18):
 q=[]
 for i in range(101):
  a=(i/100)*pi/2
  q.extend([(x+rad,z*i/100,0),(x*i/100,z+rad,pi/2),(x+rad*cos(a),z+rad*sin(a),a)])
 clearance=min(gap(s*(u+cos(a)*l-sin(a)*h),k*(v+sin(a)*l+cos(a)*h)) for u,v,a in q for s in [-1,1] for k in [-1,1] for l in [-.924,.924] for h in [-1.84,1.84])
 assert clearance[0]>.10,clearance
 print('traffic',rad,clearance)

# Simulate a straight sprint from the automatic opening threshold. Check the
# moving leaves against the player's capsule, including one frame of latency.
for hz in (24,30,60,90,120):
    for frame in range(hz*2):
        t=frame/hz
        p=3.05-3.22*t
        unit=min(1,max(0,t-1/hz)*1.85)
        angle=pi*.5*unit*unit*(3-2*unit)
        along=max(0,min(span,span*cos(angle)-p*sin(angle)))
        dist=hypot(span-along*cos(angle),-along*sin(angle)-p)
        assert dist>.278+.0475,(hz,frame,dist)
print("Gate sprint passed at 5 update rates")

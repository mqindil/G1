"""Run from GrowingStreetUnity. Broad-phase planar checks for the current Maadi
layout. Dimensions are conservative fixture footprints in metres, excluding
intended shared supports, overhangs and planting. No Unity physics required."""
from math import hypot,cos,sin,pi
from itertools import combinations
from pathlib import Path
import sys,json
import re
s=Path('Assets/Scripts/StreetDetails.cs').read_text()
def var(n,s=s):return float(re.search(n+r'=(-?[.\d]+)f',s)[1])
def pt(n,s=s): return tuple(map(float,re.search(n+r'=new\(([-.\d]+)f,0,([-.\d]+)f',s).groups()))
x,z=map(var,['VillaX','VillaZ'])
edge,end=map(var,['EdgeX','EdgeZ'])
street,streetz=map(var,['StreetX','StreetZ'])
step=var('BlockStep')
b=[]
def rect(label,x,z,w,d): b.append((label,x,z,w/2,d/2))
def villa(x,z,side):
 a,c=3.00,2.18;k=3.16
 if x<0 and abs(x+var("HomeX"))<.01 and z==var("VillaZ"):a,c=4.24,3.0084
 dx,dz=side
 rect('house '+str((x,z)),x+dx*(k-c)/2,z+dz*(k-c)/2,k+c if dx else a*2,k+c if dz else a*2)
for side in (-1,1):
 villa(-var("HomeX") if side<0 else x,z,(0,1))
 for i in ([-1,1] if side<0 else [-1,0,1]):villa(i*7.52,side*16.35,(0,-side))
 if side>0:rect('rail x',side*edge,0,.342,2*end-.36)
 if side>0:rect('rail z',0,end,2*edge-.36,.342)
 rect('south fence',side*(edge+1.48)*.5,-end,edge-1.48-.36,.342)
 rect('rail return',side*3.32,-(end+18.73)/2,.342,18.73-end-.36)
 rect('road tree',side*3.76,-14.33,.35,.35)
rect('market curb',0,-18.73,6.64-.36,.342)
seat=re.search(r'"Market bench",new Vector3\(([-.0-9]+)f,0,([-.0-9]+)f',s)
seat_size=re.search(r'Box\(seat,"Seat",0,[.0-9]+f,0,([.0-9]+)f,[.0-9]+f,([.0-9]+)f',s)
rect('seat',*map(float,seat.groups()+seat_size.groups()))
for side in [-1,1]:
 rect('garden strip',side*6.55,-1,1.33,7.4)
 for i in range(3):rect('light',side*10.27,-4.74+i*2.39 if side<0 and i<2 else -9.8+i*8.48,.24,.24)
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
for i in range(3):rect('market herbs',px+i*ds,pz,.556,.543)
market_gate=var('MarketGateZ',Path('Assets/Scripts/PatioRoute.cs').read_text())
gate=Path('Assets/Scripts/MarketTrip.cs').read_text()
span=float(re.search(r'GateSpan=([.\d]+)f',gate)[1])
for sign in [-1,1]:
    rect('side bed',(-1.55 if sign<0 else 3.27),z,.59,3.31)
    rect('open gate',sign*span,market_gate-span/2,.095,span)
tx,tz=pt('WaterPoint')
rect('tap',tx,tz-.017,1.39,.75)
rect('herbs',tx-.29,tz-1.8,1.34,.43)
rect('hose',tx+.1,tz-.92,.71,.71)
rect('rear border',0,11.88,20.85,.84)
rect('bench',5.55,5.66,2,.68)
for sign in (-1,1):
 rect('arch',-1.972 if sign<0 else 2.111,market_gate,1.87 if sign<0 else 2.148,.789)
 rect('pergola',5.5+sign*1.35,5,.16,.16)
for bx in (-2.7,0,2.7):rect('bed',bx,0,1.744,1.292)
for i in range(3):rect('pot',-6.38+i*.64,4.13,.42,.42)
def circleclear(a,b):return hypot(max(abs(a[1]-b[1])-a[3]-b[3],0),max(abs(a[2]-b[2])-a[4]-b[4],0))
for i in range(4):rect('east tree',16.98,(i-1.5)*step,.3,.3)
for i in range(4):rect('west tree',-18.20,-14.95+9.82*i,.36,.36)
for along in [-7,-2.52,7]:rect('quay palm',-18.21,along,.44,.44)
bench_x,bench_y,bench_z=row(s,r'RestBay=new\(([-.\d]+)f,([.\d]+)f,([.\d]+)f')
bench_w,bench_h,bench_d=row(s,r'baseBox.size=new\(([.\d]+)f,([.\d]+)f,([.\d]+)f')
assert abs(bench_y-(.038+.12/2))<1e-6 and bench_x+bench_w/2 < -17.65
assert bench_x-bench_w/2-(-20.29+.11)>1.7 and bench_z-.927>7+.44
rect('rest stop',bench_x,bench_z,bench_w,bench_d)
crossing=Path("Assets/Scripts/PatioRoute.cs").read_text()
near,far,cross,reach,west=[var(k,crossing) for k in ("NearCurb","FarCurb","CrossZ","HalfCross","GateZ")]
shift=var("WestShift")
assert abs((near+far)/2+street+shift)<.001 and abs(near-far-var('RoadWidth'))<.001
for sign in [-1,1]:
 tip=cross+sign*reach
 out=sign*end
 post=west+sign*1.19
 rect('west rail',-edge,(post+out)/2,.38,abs(out-post)-.36)
 rect('west post',-edge,post,.38,.32)
 rect('gate leaf',-edge+span/2,west+sign*span,.964,.095)
 rect('walk end',(near-edge)*.5,out,-edge-near-.36,.32)
 rect('bank end',(far-20.29)*.5,out,far+20.29-.36,.32)
 for kerb in [near,far]:
    rect('crossing guard',kerb,(out+tip)/2,.14,abs(out-tip))
rect('river rail',-20.29,0,.22,2*end+.2)
for cx,cz in [(-4.52,-.36),(5.5,-4.2),(-7.62,3.18),(7.81,-.8),(2.36,9.42),(-8.44,1.12),(-1.55,-11.57),(-7.9,7.3),(10.1,-5.25),(8.45,8.2)]:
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
dx,dz,seller_span=row(routes,r'seller=Resident.*?Vector3\(([-.0-9]+)f,.032f,([-.0-9]+)f\).*?Vector3.right\*([.0-9]+)f'.replace('.*?',r'[\s\S]*?'))
seller=min(gap(sx+dx+seller_span*i/100,sz+dz) for i in range(101))
assert 'Shop return' in s and abs(sz-1.99+var('kerb'))<.001
assert abs(dx+seller_span*.5)<.001 and abs(dx)+.42<1.29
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
 clearance=min(gap(s*(u+cos(a)*l-sin(a)*h)-(shift*min(1,u/9) if s<0 else 0),k*(v+sin(a)*l+cos(a)*h)) for u,v,a in q for s in [-1,1] for k in [-1,1] for l in [-.924,.924] for h in [-1.84,1.84])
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

# Expand the home to its actual ground floor, then add the new story fixtures.
home=(-var('HomeX'),var('VillaZ'))
hx,hz=home
b[:]=[a for a in b if a[0]!='house '+str(home)]
assert not any(a[0].startswith('house') and abs(a[1]-hx)<.01 and abs(a[2]-hz)<1 for a in b)
room=Path('Assets/Scripts/Bedroom.cs').read_text()
rear=[row(room,r'Box\(h,"'+n+r'",0,[\d.]+f,(-[\d.]+)f,5[.]30?f,[\d.]+f,([\d.]+)f') for n in ['Rear wall','Upper rear wall']]
assert rear[0]==rear[1],('misaligned rear walls',rear)
rect('rear wall',hx,hz+rear[0][0]*1.09,5.3*1.60,rear[0][1]*1.09)
for side in (-1,1):
    rect('side',hx+side*2.56*1.60,hz-.38*1.09,.18*1.60,4.40*1.09)
    rect('front',hx+side*1.595*1.60,hz+1.91*1.09,2.11*1.60,.18*1.09)
room=Path('Assets/Scripts/Bedroom.cs').read_text()
rise,half,flight=row(room,r'Rise=([.0-9]+)f, HalfRun=([.0-9]+)f, FlightZ=([-0-9.]+)f')
count=int(re.search(r'Treads=(\d+)',room)[1])
assert rise/count<.18 and half*2/count>.20 and rise/(2*half)<1
assert abs(rise-2.45*1.18)<.001
inside=(rear[0][0]+rear[0][1]/2)*1.09
assert inside <= flight-.745 and flight+.77<=-1.26+1e-5
assert (4.9-.084)*1.18-.024-rise>2.5
assert 'floor.size=new Vector3(Mathf.Sqrt(run*run+Rise*Rise),.1f,1.54f)' in room
print("Aligned stair walls, measured width",round(-1.277-inside,3),"and upper headroom",round((4.9-.084)*1.18-.024-rise,3))
# Measure the pendant from the same shell datum as the walkable deck.
def vertical_box(label):
    y,height=row(room,r'Box\(bay,"'+label+r'",0,([.\d]+)f,[.\d]+f,[.\d]+f,([.\d]+)f')
    return y-height/2,y+height/2
plate=vertical_box('Ceiling plate')
stem=vertical_box('Pendant stem')
shade,half_shade=row(room,r'Shape\(bay,"Lamp",PrimitiveType.Cylinder,new\(0,([.\d]+)f,[.\d]+f\),new\([.\d]+f,([.\d]+)f')
assert abs(plate[1]-((4.9-.084)*1.18-.024-rise))<.005
assert stem[1]>=plate[0] and shade+half_shade>=stem[0] and shade-half_shade>2.35
first,spacing,y,width,height=row(room,r'"Linen fold",j\*\(([.\d]+)f\+([.\d]+)f\*fold\),([.\d]+)f,.*?\n\s*([.\d]+)f,([.\d]+)f')
assert first-width/2>.8 and first+5*spacing+width/2<1.9
assert y-height/2>.895+.055/2 and y+height/2>=vertical_box('Curtain pole')[0]
assert 'Flat woven rug' not in room and room.count('"Woven bedside mat"')==1
print('Upper pendants connected, curtain panels clear of sills and balcony opening, single bedside rug')
# Clearance checks per floor, reserving the other storey for its own furniture.
outer=b.copy()
b[:]=[a for a in b if a[0] not in ['front','garden strip']]
bed_offset=var('BedOffset',room)
desk_offset=var('DeskOffset',room)
for x in [-1.98-bed_offset,-1.98+bed_offset]:rect('child bed',hx+x,hz+1.505,.91,2.04)
for x in [-1.98-desk_offset,-1.98+desk_offset]:rect('study and chair',hx+x,hz+3.847,.838,1.09)
rect('double bed',hx+2.925,hz+2.48,2.04,1.49)
for dz in [-1.025,1.025]:rect('nightstand',hx+3.653,hz+2.48+dz,.464,.278)
rect('partition',hx,hz+2.47,.116,4.16)
for side in [-1,1]:
    if side<0:rect('wardrobe',hx-3.70,hz+2.92,.446,.714)
    else:rect('wardrobe',hx+.756,hz+.728,.714,.446)
    for dx in [-1.261,1.261]:
        for z in [.426,4.545]:
            rect('door jamb',hx+1.98*side+dx,hz+z,1.392,.15)
rect('balcony guard',hx,hz+5.664,7.92,.09)
rect('upper railing',hx-1.08,hz-1.23,5.78,.093)
def check_path(points):
    for start,end in zip(points,points[1:]):
        for i in range(81):
            u=i/80
            x,z=[a+(c-a)*u for a,c in zip(start,end)]
            assert gap(hx+x,hz+z)[0]>.315,(start,end,x,z,gap(hx+x,hz+z))
check_path([(-1.98,5.12),(-1.98,-.38),(2.56,-.38),(2.56,flight),(-2.56,flight)])
check_path([(1.98,-.38),(1.98,.94),(1.48,1.22),(1.48,4.04),(1.98,4.04),(1.98,5.12)])
check_path([(1.48,1.45),(.756,1.45)])
check_path([(-1.98,2.9),(-2.98,2.9)])
for a,v in combinations([f for f in b if f[0] in ('child bed','study and chair','double bed','nightstand','wardrobe')],2):
    assert circleclear(a,v)>.005,(a,v)
print('Two bedroom doors, study aisle, double bed and both balcony approaches clear')
b[:]=outer
# The side pantry is rotated a quarter turn. Its depth runs along X.
px,pz=row(room,r'"West pantry",new\(([-.\d]+)f,0,([-.\d]+)f')
assert 'pantry.localRotation=Quaternion.Euler(0,-90,0)' in room
pw,ph,pd=row(room,r'"Tall pantry",0,[.\d]+f,0,([.\d]+)f,([.\d]+)f,([.\d]+)f')
assert 0 < px-pd/2+(2.56-.09)*1.60 < .01 and pz+pw/2 < 1.046-1.07/2
rect('pantry',hx+px,hz+pz,pd,pw)
cx,cz=row(room,r'"Crockery",new\(([-.\d]+)f,0,([-.\d]+)f')
cw,ch,cd=row(room,r'rack.gameObject.AddComponent<BoxCollider>\(\);\s*bounds.size=new Vector3\(([.\d]+)f,([.\d]+)f,([.\d]+)f')
rect('crockery',hx+cx,hz+cz,cw,cd)
assert cx+cw/2 < -1.91-1.64/2 and ch < 1.61-1.45/2 and cz+cd/2 < 1.761-.026/2
# Test the entire sweep analytically, including raised panels and the outer pull.
track,travel=var('DoorTrack',room),var('DoorTravel',room)
leaf,depth=row(room,r'"Cedar",0,[.\d]+f,0,([.\d]+)f,[.\d]+f,([.\d]+)f')
pull,thickness=row(room,r'"Brass pull",.*?s\*([.\d]+)f,[.\d]+f,[.\d]+f,([.\d]+)f')
wall=(1.91-.18/2)*1.09
assert track+pull+thickness/2 < wall-.005
def window_box(name):
    return row(room,r'"'+name+r'",x[^,]*,[.\d]+f,([.\d]+)f,([.\d]+)f,[.\d]+f,([.\d]+)f')
back,bw,bd=window_box('Window backing')
lining,lw,ld=window_box('Window lining')
assert back-bd/2 <= lining+ld/2 < track-.047-.022/2 and back+bd/2>=wall
assert 2.56-bw/2 > travel+leaf/2+.03
bracket,_,bracket_depth=window_box('Pelmet return')
assert bracket+bracket_depth/2>=wall
for name in ('Rolled blind','Curtain rail'):
    zfix,_,dfix=window_box(name)
    assert bracket-bracket_depth/2<=zfix+dfix/2
book,by,bz,bookw,bookh,bookd=row(room,r'"Sketchbook",-sign\*'+','.join([r'([-.\d]+)f']*6))
assert abs(by-bookh/2-(.75+.084/2)) < .0001
assert hypot(.303-book-bookw/2,.081-bz-bookd/2)>.061
print('Both windows supported, west pantry and study clear, door pull to wall (mm)',round(1000*(wall-track-pull-thickness/2),1))
rect('sofa',hx+3.458,hz+.53,.79,1.86)
rect('stair wall',hx+1.08,hz-1.23,5.78,.094)
# Use the actual generated fixture footprints, including the counter overhang.
for label in ['Stone counter','Packing shelf','Packing cabinet','Dining top','Stool seat','End chair']:
    x,y,z,w,h,d=row(room,r'Box\(hall,"'+label+'",'+','.join(['([-.0-9]+)f']*6))
    assert -.65<z-d/2 and z+d/2<1.98 and abs(x)+w/2<2.79
    rect(label,hx+x,hz+z,w,d)
check_path([(-2.56,-.06),(-1.74,.61),(-.18,.43),(.26,.48),(.02,1.32)])
print('Kitchen and dining approaches clear')
check_path([(-2.56,flight),(-2.56,-.06),(0,1.32),(0,2.98)])
rect('stairs',hx+1.08,hz+flight,5.78,1.54)
print('Upstairs, landing,',count,'treads, lower return and open doorway pass')
for side in [-1,1]:
    rect('veranda pier',hx+side*2.24*1.60,hz+3.97*1.09,.27*1.60,.27*1.09)
check_path([(0,2.98),(1.44,3.46),(1.44,5.31),(2.32,5.31)])
for x,length in [(-2.31,market_gate+6.75),(3.06,market_gate+7.28)]:
    rect('garden return',x,market_gate-.225-length/2,.224,length)
rect('pocket door',hx+travel,hz+track,leaf,depth)
s=Path('Assets/Scripts/StoryJourney.cs').read_text()
def loc(n):
    if n in ('Plot','Pool'):
        cx,cz=loc('SoilCentre')
        dx,dz=row(s,n+r'=>SoilCentre\+new Vector3\(([-.0-9]+)f,0,([-.0-9]+)f')
        return cx+dx,cz+dz
    return tuple(float(v.rstrip('f')) for v in re.search(r'\b'+n+r'=new\(([-.0-9f]+),[^,]+,([-.0-9f]+)\)',s).groups())
def locations(n):
    section=s.split(n+'={')[1].split('};')[0]
    return [tuple(float(v.rstrip('f')) for v in pair) for pair in re.findall(r'new\(([-.0-9f]+),[^,]+,([-.0-9f]+)\)',section)]
kx,kz=loc('Kiosk')
rect('tool desk',kx,kz+.68,1.82,.6)
sx,sz=loc('Station')
for i in range(3):rect('tray',sx+(i-1)*.71,sz+.86,.642,.55)
px,pz=loc('Pool')
rect('pool',px,pz,1.46,1.48)
yard=Path('Assets/Scripts/RecoveryYard.cs').read_text()
tank=row(yard,r'TankBase=new\(([-.0-9]+)f,0,([.0-9]+)f')
adult=row(yard,r'PumpSide=new\(([-.0-9]+)f,.024f,([.0-9]+)f')
store=row(yard,r'TankStore=new\(([-.0-9]+)f,0,([.0-9]+)f')
gap_to_bar=float(re.search(r'PusherGap=([.0-9]+)f',yard)[1])
for i in range(101):
    x=store[0]+(tank[0]-store[0])*i/100
    assert gap(x,store[1])[0]>.56 and gap(x-gap_to_bar,store[1])[0]>.34
    angle=pi*i/200
    assert gap(tank[0]-gap_to_bar*cos(angle),tank[1]+gap_to_bar*sin(angle))[0]>.34
print("101 paired trolley, operator and docking arc positions clear")
rect('tank',*tank,.76,.75)
assert 'pipe=Group(tank,' in yard and 'Shape(pipe,"Intake head"' in yard
switch_x,switch_y,switch_z=row(yard,r'SwitchPoint=>TankBase\+TrolleyFloor\+new Vector3\(([-.0-9]+)f,([.0-9]+)f,([.0-9]+)f')
assert .35 < ((adult[0]-tank[0]-switch_x)**2+(adult[1]-tank[1]-switch_z)**2)**.5 < .56
assert gap(*adult)[0]>.30 and .5<switch_y<.85
assert abs(tank[0]-px)<.1 and 2.2<pz-tank[1]<2.6
print("Docked switch in adult work zone and inlet aligned to pool")
ox,oz=loc('Plot')
rect('planted trunk',ox,oz,.26,.26)
assert 'Stone ring' not in Path('Assets/Scripts/Orchard.cs').read_text()
services=locations('Services')
for i,(a,c) in enumerate(services):
    rect('service '+str(i),a+[0,0,.72,-.83][i],c-(.86 if i<2 else 0),[.854,.854,.654,.48][i],[.654,.654,.854,.65][i])
rect('basket',2.25,2.05,.64,.49)
for sign in [-1,1]:
    rect('market pier',sign*1.48,-end,.32,.38)
for path in [[(0,market_gate-.46),(0,-10.23),services[2]],
             [(0,market_gate-.46),(0,-12.54),(0,-13.65),services[0]],
             [(0,market_gate-.46),(0,-12.54),(0,-13.65),services[1]],
             [(0,market_gate-.46),(0,-12.54),(0,-13.65),route[-1]]]:
    for (x,z),(u,v) in zip(path,path[1:]):
        nearest=min(gap(x+(u-x)*t/100,z+(v-z)*t/100) for t in range(101))
        assert nearest[0]>.34,nearest
print("Gate, crossing, three disposal approaches and produce stall clear")
# Check the uneven planting margin against the route to the tap, trays and basket.
yard=Path('Assets/Scripts/RecoveryYard.cs').read_text()
cx,cz=loc('SoilCentre')
assert 'middle=SoilCentre+Vector3.up' in yard
orchard=Path('Assets/Scripts/Orchard.cs').read_text()
assert 'Vector3 RootPoint=>Plot+Vector3.up*FigHeight' in orchard
assert 'Group(transform,"Restored ground",Plot)' in orchard
rx,rz=row(yard,r'radius=new Vector3\(([.0-9]+)f\*Mathf.Sin\(a\),0,([.0-9]+)f')
soil=[]
for i in range(64):
    angle=i*pi/32
    extent=1+.054*sin(5*angle)+.035*sin(11*angle)
    point=(cx+rx*sin(angle)*extent,cz+rz*cos(angle)*extent)
    assert gap(*point)[0]>.15,(point,gap(*point))
    soil.append(point)
for i in range(6):
    x,z=locations('Pieces')[i]
    inside=False
    for (a,c),(u,v) in zip(soil,soil[1:]+soil[:1]):
        if (c>z)!=(v>z) and x<a+(z-c)*(u-a)/(v-c): inside=not inside
    assert inside,('off planting strip',i)
print('64 soil boundary points clear of fixtures, all six litter centres in the soil strip')
spots=[(hx-2.56,hz-.06),(hx,hz+1.32),(hx,hz+2.98),(hx-2.56,hz+flight),loc('Arrival'),(kx,kz),(sx,sz),
       (px+1.21,pz-.56),(ox,oz-.79),(tx,tz+.89),loc('RiverView')]+locations('Pieces')+services+locations('Lookouts')
assert len(spots)==23
for target in spots:assert gap(*target)[0]>.30,(target,gap(*target))
# Walking radius test on the same 25 cm pitch as the runtime survey.
from collections import deque
def cell(x,z):return round(x*4),round(z*4)
open_cells={(u,v) for u in range(-79,43) for v in range(-73,50)
            if (v>=-50 or abs(u)<13) and (not far<u/4<near or abs(v/4-cross)<reach-.34) and gap(u/4,v/4)[0]>.34}
todo=deque([cell(*spots[0])])
walked=set(todo)
while todo:
    a,c=todo.popleft()
    for point in [(a+1,c),(a-1,c),(a,c+1),(a,c-1)]:
        if point in open_cells and point not in walked:
            walked.add(point)
            todo.append(point)
for position in [loc('Pool'),loc('Plot')]:
    x,z=position
    assert ((x-cx)/rx)**2+((z-cz)/rz)**2<1
for x,z in spots+[adult,(-4.5,-1.7)]:
    assert min(hypot(a/4-x,c/4-z) for a,c in walked)<.31,(x,z)
assert gap(*adult)[0]>.34 and hypot(adult[0]-px,adult[1]-pz)>.96
print('Grandpa and pump-side support reachable, fig and pool share restoration area')
print('Story destinations',len(spots),'reachable cells',len(walked),'including door, tank, both recycling desks and river lookout')

# Optional integration fixture for the production C# PatioRoute.
# This shares the measured footprints and goals, not the Python flood result.
if len(sys.argv)>1:
    assert len(sys.argv)==3 and sys.argv[1]=='--routes'
    fixtures=[[x,z,w,d] for label,x,z,w,d in b if label!='tank']
    for sign in [-1,1]:
        fixtures.append([-edge+.48,west+sign*span,.49,.056])
        fixtures.append([sign*span,market_gate-.48,.056,.49])
    section=Path('Assets/Scripts/LessonSequence.cs').read_text().split('[] Stops=',1)[1].split('};',1)[0]
    stops=[tuple(map(float,item)) for item in re.findall(r'\(([-\d.]+)f,([-\d.]+)f\)',section)]
    assert len(stops)==13
    assert abs(stops[9][1]-bench_z)<.01 and .82<bench_x-stops[9][0]<1.1
    # Two clip positions on either side of the west pantry, clear of the return.
    sign_x,sign_y,lit_z,dark_z=row(room,r'invitation.localPosition=Origin\+new Vector3\(([-.\d]+)f,([.\d]+)f,window\?([.\d]+)f:([-.\d]+)f')
    assert dark_z+.514/2 < -.27-.426/2 and dark_z-.514/2 > -1.23+.094/2
    assert lit_z-.514/2 > -.27+.426/2 and sign_y-.366/2>1
    assert abs(sign_x-.101+3.952)<.002 and abs(sign_x-.052+3.899)<.004
    assert .7<hypot(hx-.94-stops[4][0],hz+1.63-stops[4][1])<.88
    assert -.94+.15 < -.692-.113/2 and -.94+.142 < -.692-.113/2
    sx,sy,sz=row(room,r'"Lounge switch",Origin\+new Vector3\(([-.0-9]+)f,([.0-9]+)f,([-.0-9]+)f')
    assert abs(sz-.015-(-1.23+.094/2))<.002 and sy<1.18
    assert .55<hypot(hx+sx-stops[3][0],hz+sz-stops[3][1])<.74
    assert hypot(stops[2][0]-stops[3][0],stops[2][1]-stops[3][1])>4
    ax,ay,az,ah=row(room,r'"Aerator",([-.\d]+)f,([.\d]+)f,([.\d]+)f,[.\d]+f,([.\d]+)f')
    basin_y,basin_z,basin_h,basin_d=row(room,r'"Basin",[-.\d]+f,([.\d]+)f,([.\d]+)f,[.\d]+f,([.\d]+)f,([.\d]+)f')
    rx,ry,rz=row(room,r'ripple=StreetMesh\.Place\(leakRoot,rippleMesh,new\(([-.\d]+)f,([.\d]+)f,([.\d]+)f')
    assert (rx,rz)==(ax,az) and basin_y+basin_h/2 < ry < ay-ah/2
    assert abs(rz-basin_z)+.108 < basin_d/2
    # C04 shares the market terrace, but its GPS belongs in the west aisle.
    bx,by,bz=row(Path('Assets/Scripts/StreetDetails.cs').read_text(),
                 r'RepairBase=Stand\+new Vector3\(([-.0-9]+)f,([.0-9]+)f,([-.0-9]+)f')
    stand=pt("Stand")
    bench=(stand[0]+bx,stand[1]+bz)
    assert abs(by-.032-.76)<1e-6
    assert .84 < bench[0]-stops[1][0] < 1.1 and abs(bench[1]+.42-stops[1][1])<.16
    assert hypot(stand[0]-stops[1][0],stand[1]+1.25-stops[1][1])>2
    for target in stops: assert gap(*target)[0]>.34,(target,gap(*target))
    print(len(stops),'station approaches clear')
    cases=[]
    for parked in [False,True]:
        trolley=tank if parked else store
        base=fixtures+[[*trolley,.38,.38]]
        targets=spots+stops+[adult,(store[0]-gap_to_bar,store[1]),(pt("Stand")[0],pt("Stand")[1]+1.25)]
        cases.append([base,targets+[(x,1.15) for x in (-2.7,0,2.7)]])
        beds=[[x,z,w,d] for label,x,z,w,d in b if label=='bed']
        assert len(beds)==3
        cases.append([[f for f in base if f not in beds], targets])
    ex,ey,ez=row(yard,r'ExchangePoint=new\(([-.\d]+)f,([.\d]+)f,([.\d]+)f')
    ew,eh,ed=row(yard,r'top.size=new\(([.\d]+)f,([.\d]+)f,([.\d]+)f')
    assert ey==.024 and abs(ey+eh-.8)<.0001
    assert .92 < stops[12][0]-ex < 1.12 and abs(ez-stops[12][1])<.04
    table=('exchange',ex,ez,ew/2,ed/2)
    assert all(circleclear(table,f)>.05 for f in b)
    for side in (-1,1): assert gap(ex-.74,ez+.24*side)[0]>.38
    # Check the visit separately from the original yard.
    for layout in cases[:]:
        cases.append([layout[0]+[list(table[1:])], layout[1]])
    Path(sys.argv[2]).write_text(json.dumps(cases))

# Check the local-to-west transform against both shader displacement limits.
sky=Path('Assets/Scripts/MaadiSkyline.cs').read_text()
shader=Path('Assets/Resources/Maadi/Distance.shader').read_text()
centres=[float(v.strip('f')) for v in re.search(r'SailingCentres=new\(([^)]+)',sky)[1].split(',')]
boats=[(centres[2*i],centres[2*i+1],float(scale),float(direction)) for i,(scale,direction) in
       enumerate(re.findall(r'Felucca\(SailingCentres.\w,SailingCentres.\w,([.\d]+)f,(-?1)\);',sky))]
radius=float(re.search(r'float radius=([.\d]+)',shader)[1])
bob=float(re.search(r'bob=([.\d]+)\*sin',shader)[1])
wave=float(re.search(r'world.y\+=([.\d]+)\*glint',shader)[1])
keel=float(re.search(r'Hull\(stations\[j\]\*\.88f,-([.\d]+)f',sky)[1])
assert len(boats)==2
bounds=[]
for x,z,scale,direction in boats:
    beam=.624*scale
    bound=hypot(radius+beam,2.68*scale)
    bounds.append(bound)
    assert abs(x)+bound<var('RiverEnd')
    assert var('Bank')+4.95<z-bound and z+bound<var('across',sky)
    # Full span and bill fit inside a .68 m disc around the flight path.
    assert 24.2+.68 < z-bound and 21.7-.68 > var('Bank')
    assert 1.5-.68 > -.09+wave and -.26 < -.09-wave
    assert keel*scale>bob+wave and .33*scale-bob-wave>.18
    assert -x*direction>2.68*scale  # all vertices share their alpha tag
    def pivot(angle):
        return (x+direction*radius*sin(angle), z-direction*radius*cos(angle))
    for step in range(360):
        angle=step*pi/180
        x0,z0=pivot(angle)
        x1,z1=pivot(angle+pi/180)
        assert direction*((x1-x0)*cos(angle)+(z1-z0)*sin(angle))>0
assert hypot(centres[0]-centres[2],centres[1]-centres[3])>sum(bounds)
print("Both circular boat envelopes clear pier, banks and one another, with submerged keels")

# Project the packed Hamza silhouette into the same padded landscape safe area.
# Static bind pose only. Animation and occlusion require an actual Game view.
import gzip,struct
from math import tan,radians
lobby=Path('Assets/Scripts/MaadiLobby.cs').read_text()
fov=float(re.search(r'view.fieldOfView = ([0-9]+);',lobby)[1])
tilt,yaw=row(lobby,r'var orbit=Quaternion.Euler\(([.0-9]+)f,([0-9]+),0\)')
height=float(re.search(r'stageHeight=([.0-9]+)f',lobby)[1])
aim=float(re.search(r'var aim=hero.position\+Vector3.up\*([.0-9]+)f',lobby)[1])
centre=float(re.search(r'safe.y\+([.0-9]+)f\*safe.height',lobby)[1])
top=float(re.search(r'CardStrip\(Rect r\) => Area\(r,[.0-9]+f,([.0-9]+)f',lobby)[1])
data=gzip.decompress(Path('Assets/Resources/Maadi/Hamza.bytes').read_bytes())
_,joints,vertices,_=struct.unpack_from('<4sHHI',data)
coords=list(struct.iter_unpack('<3h14x',data[12+12*joints:12+12*joints+20*vertices]))
def check_lobby(crown):
    rig_fit=crown/1.5625
    pitch=radians(tilt)
    for width,screen_h,cutout in [(1024,768,0),(1280,720,0),(2400,1080,102),(2160,1080,-94)]:
        pad=max(8,min(24,screen_h*.027))
        scale=(screen_h-2*pad)/height
        safe_w=width-2*pad-abs(cutout)
        distance=.5*screen_h/scale/tan(radians(fov*.5))
        low,high=1,0
        for angle in range(0,360,45):
            rot=radians(angle-yaw)
            for vx,vy,vz in coords:
                x=rig_fit*(vx*cos(rot)+vz*sin(rot))/16000
                z=rig_fit*(vz*cos(rot)-vx*sin(rot))/16000
                y=rig_fit*vy/16000-aim
                size=distance/(distance+z*cos(pitch)-y*sin(pitch))
                u=.5+(x*scale*size+.5*cutout*(size-1))/safe_w
                v=.5-((y*cos(pitch)+z*sin(pitch))/height+.5-centre)*size
                low=min(low,v)
                high=max(high,v)
                assert .33<u<.68 and .008<v<top-.005,(width,angle,u,v)
        print('Lobby bind projection',width,screen_h,round(low,3),round(high,3),'strip',top)

# Endpoints bound the same rig at every intermediate size.
for crown in (1.21,1.25,1.41):
    check_lobby(crown)

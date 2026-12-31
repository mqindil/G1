"""Blender 4.3: blender -b --python-exit-code 1 -P ArtSource/boulevard.py
Bake the garden's reusable architectural pieces. Coordinates match the Unity
anchors, in metres, Y up. Triangle corners carry their own normals and colours.
"""
from pathlib import Path
from math import sin,cos,pi
from mathutils import Vector as V
import bpy, bmesh, random, struct, gzip

out=Path(__file__).resolve().parents[1]/'Assets/Resources/Maadi/Boulevard.bytes'
rng=random.Random(6483)
bpy.ops.wm.read_factory_settings(use_empty=True)
pieces={}
ink='245450'; gold='E7AF56'; lime='F7E5C1'; teal='347C75'; cedar='965335'
def colour(h,f=1):
    return tuple(min(255,round(int(h[i:i+2],16)*f)) for i in (0,2,4))
def start(name):
    global verts,polys,shades
    verts=[];polys=[];shades=[]
    pieces[name]=(verts,polys,shades)
def face(points,c,flip=False):
    i=len(verts)
    verts.extend(points)
    polys.append(tuple(range(i,len(verts)))[::-1] if flip else tuple(range(i,len(verts))))
    shades.append(colour(c) if isinstance(c,str) else c)
def box(x,y,z,w,h,d,c):
    p=V((x,y,z))
    axes=[V((w*.5,0,0)),V((0,h*.5,0)),V((0,0,d*.5))]
    for j in range(3):
        a,b=axes[(j+1)%3],axes[(j+2)%3]
        for s in [-1,1]:
            v=p+s*axes[j]
            face([v-a-b,v+a-b,v+a+b,v-a+b],c,s==-1)
def pole(A,B,r,c,top=None,n=8):
    a,b=V(A),V(B)
    axis=(b-a).normalized(); u=axis.orthogonal().normalized(); v=axis.cross(u)
    if top==None:top=r
    points=[u*cos(2*pi*i/n)+v*sin(2*pi*i/n) for i in range(n)]
    for j,k in enumerate(points):
        prev=points[j-1]
        face([a+r*prev,a+r*k,b+top*k,b+top*prev],c)
    face([a+r*p for p in points],c,True)
    face([b+top*p for p in points],c)
def ring(cx,cy,z,rx,ry,th,depth,n,colors):
    for j in range(n):
        a=j*pi/n+.0016; b=(j+1)*pi/n-.0016
        big=.047 if j==n//2 and n%2 else 0
        def pt(t,k,s):return (cx+cos(t)*(rx+k*(th+big)),cy+sin(t)*(ry+k*(th+big)),z+s*(depth/2+big*.4))
        c=colors[j%len(colors)]
        for s in (-1,1):
            face([pt(a,0,s),pt(a,1,s),pt(b,1,s),pt(b,0,s)],c,s<0)
        face([pt(a,0,-1),pt(a,0,1),pt(b,0,1),pt(b,0,-1)],colour(c,.88))
        face([pt(b,1,-1),pt(b,1,1),pt(a,1,1),pt(a,1,-1)],c)
        for t in [a,b]:
            face([pt(t,0,-1),pt(t,1,-1),pt(t,1,1),pt(t,0,1)],colour(c,.78),t==b)
def rosette(x,y,z,size):
    for j in range(8):
        a=pi*j/4
        def p(r,theta):return (x+size*r*cos(theta),y+size*r*sin(theta),z)
        face([p(.11,a),p(.65,a-.32),p(1,a),p(.65,a+.32)],lime if j%2 else gold)
    pole((x,y,z-.002),(x,y,z+.004),size*.19,ink)

start('Gate')
ring(0,2.09,0,1.16,1.15,.419,.67,19,['D7B38B','F1D9B5','E7C9A5','DFC097'])
ring(0,2.09,0,1.126,1.116,.056,.716,27,[lime,'EBD1AB'])
ring(0,2.09,0,1.542,1.529,.085,.718,27,[lime])
for s in (-1,1):
    for y,w,h,c in [(.175,.55,.212,'BC8962'),(.325,.586,.085,lime),(1.927,.51,.097,'C09972'),(2.035,.631,.127,lime)]:
        box(1.37*s,y,0,w,h,.789,c)
    for k in (-1,1):
        x=1.37*s
        box(x,1.11,k*.329,.287,1.265,.036,ink)
        for i in range(5):
            y=.62+i*.244
            box(x,y,k*.353,.214,.216,.028,'487E77' if i%2 else '356764')
            if k>0:rosette(x,y,.371,.10)
        # Wall-mount sconce on the outer return.
        x=1.89*s
        if k>0: pole((x,1.321,.0),(x,1.551,0),.072,ink,.047)
        if k>0: pole((x,1.534,0),(x,1.644,0),.056,ink,.17)
        if k>0: pole((x,1.949,0),(x,2.102,0),.197,ink,.035)
        if k>0: pole((x,2.095,0),(x,2.182,0),.031,gold,.006)
        for sign in [-1,1]:
            pole((x+.094*sign,1.64,.094*k),(x+.112*sign,1.951,.112*k),.012,ink,n=5)
rosette(0,3.472,.36,.131)
# The flowering west jamb is the home landmark from either direction.
for side in (-1,1):
    for branch in range(3):
        prev=(-1.54-.024*branch,1.25,side*.36)
        for i in range(23):
            t=i/22
            a=max(0,t-.29)*(1.68+.18*branch)
            x=-(1.47+.06*branch)*cos(a)+.042*sin(19*t+branch)
            y=1.25+min(1,t/.29)*.84+(1.43+.071*branch)*sin(a)
            z=side*(.40+.05*sin(17*t+branch))
            pole(prev,(x,y,z),.021,'695238',.015,5)
            prev=(x,y,z)
            # Each spray has paired pointed leaves and three folded, papery
            # bracts. Their central ridges catch light on both faces of the arch.
            def blade(origin,angle,length,width,rise,shade):
                mid=V(origin)
                axis=V((cos(angle),sin(angle),0))
                normal=V((0,0,side))
                wing=V((-axis.y,axis.x,0))*width
                tip=mid+axis*length+normal*rise
                base=mid+axis*length*.42+normal*rise*.61
                ridge=base+normal*width*.48
                face([mid,ridge,tip,base+wing],colour(shade,1.1),side<0)
                face([mid,base-wing,tip,ridge],colour(shade,.89),side<0)
            for j in range(3):
                blade(prev,2.4*j+17*t+branch,.14+.048*cos(j+i),.053,.078,
                      ('53783B','90AC4C','356C48','749D56')[(i+j)%4])
            if (i+branch)%3 and i>4:
                for k in range(3):
                    direction=i*1.37+k*2.1
                    u,v=x+.075*cos(direction),y+.08*sin(direction)
                    origin=(u,v,z+side*(.103+.017*sin(i+k)))
                    for j in range(3):
                        blade(origin,direction+2.094*j,.073+.02*cos(j+k),.035,.036+.018*sin(j+i),
                              ('C92F64','ED5882','AA2457','DE326E','FE8093')[(j+i+k)%5])
                    if k!=1:
                        a=V(origin)+V((0,0,.021*side))
                        face([a+V((-.011,-.007,0)),a+V((.012,-.006,0)),a+V((0,.014,0))],'FFF4B0',side<0)
start('Fanlight')
for j in range(12):
    def arc(a):return (.534*cos(a*pi/12),2.105+.235*sin(a*pi/12),2.154)
    face([(0,2.105,2.154),arc(j),arc(j+1)],'264B51' if j%2 else '246064')
for j in range(1,8):
    x,y,_=arc(j*1.5)
    pole((0,2.104,2.17),(x,y,2.17),.011,gold,n=5)
ring(0,2.105,2.157,.526,.231,.109,.137,17,[lime,'E4C69C'])
pole((0,2.11,2.164),(0,2.11,2.195),.062,gold)
start('Fountain')
# Flush accents sit above the face of the existing tiled splashback.
for i in (-1,1):
    box(i*.589,.811,-.231,.104,1.619,.243,'EBC99E')
    box(i*.589,1.613,-.23,.144,.112,.286,lime)
    box(i*.589,.175,-.23,.159,.278,.293,'CA9A6B')
box(0,1.657,-.229,1.39,.087,.325,lime)
box(0,1.716,-.229,1.28,.056,.293,'CB9968')
for i in range(-2,3):
    for j in range(5):
        if not i and j>1:continue
        rosette(i*.204,.61+j*.202,-.131,.094)
ring(0,1.742,-.231,.371,.297,.105,.204,15,['FFDDA7','E2B282'])
for j in range(12):
    def fan(k):return (.373*cos(pi*k/12),1.737+.302*sin(pi*k/12),-.149)
    face([(0,1.737,-.149),fan(j),fan(j+1)],teal if j%2 else ink)
rosette(0,1.845,-.142,.103)
for y,r in [(.38,.082),(1.116,.078),(1.261,.071)]:
    pole((0,y-.028,0),(0,y+.028,0),r,gold,n=12)
pole((0,1.216,.292),(0,1.154,.292),.069,gold,.046,12)
pole((0,1.154,.292),(0,1.151,.292),.034,'184840',n=12)
start('Market')
# Back-to-back shutters, a limestone surround, a covered work aisle and
# enamel fruit medallion. The street is local -Z, the customer is at +Z.
for s in [-1,1]:
    x=s*1.381
    box(x,1.241,-1.99,.214,2.482,.304,'DDC29B')
    for y in [.113,2.351]:
        box(x,y,-1.99,.238,.208,.332,lime)
    box(s*1.285,2.401,-1.071,.096,.108,1.64,cedar)
    pole((s*1.285,1.847,-1.829),(s*1.285,2.407,-1.345),.047,cedar)
    for k in [-1,1]:
        z=-1.99+k*.124
        box(s*.627,1.194,z,1.247,2.36,.038,ink)
        box(s*.627,.384,z+k*.022,1.057,.49,.032,teal)
        for j in range(13):
            box(s*.627,.777+j*.114,z+k*.026,1.07,.083,.034,'408881' if j%2 else '387873')
        box(s*.054,1.069,z+k*.042,.027,.192,.035,gold)
box(0,2.471,-1.99,2.977,.17,.311,lime)
box(0,2.576,-1.264,3.002,.108,1.79,'EBD1AB')
for x in range(-4,5):
    box(x*.294,2.474,-1.176,.054,.107,1.34,'905E41')
box(0,2.636,-1.946,3.073,.088,.358,'C49366')
# Fruit motif above the awning. Curved shoulders and a rolled dark rim.
box(0,2.682,-.562,2.617,.264,.139,ink)
box(0,2.824,-.562,2.678,.041,.182,gold)
for s in [-1,1]:
    for i in range(3):
        rosette(s*(.64+.245*i),2.687,-.487,.081)
pole((0,2.759,-.666),(0,2.759,-.458),.349,gold,n=24)
pole((0,2.759,-.459),(0,2.759,-.432),.316,ink,n=24)
for x,y,r,c in [(-.093,2.745,.129,'FFB13F'),(.11,2.719,.114,'F57540')]:
    pole((x,y,-.436),(x,y,-.402),r,c,n=15)
    pole((x,y+r-.018,-.407),(x+.018,y+r+.057,-.407),.011,'9C6331',n=5)
    for sign in [-1,1]:
        a=V((x+.016,y+r+.025,-.395))
        b=V((.097*sign,.054,0))
        e=V((-.016*sign,.022,0))
        face([a,a+b*.48-e,a+b,a+b*.48+e],'9CC549',sign<0)
# Ridged crates, turned fruit, small twigs, folded awning edging.
for i in range(-5,6):
    c='E6AE52' if i%2==0 else 'FFF2D4'
    x=.266*i
    for j in range(7):
        def hem(k,z):return (x+.131*cos(pi*k/7),1.97-.089*sin(pi*k/7),z)
        face([(x,1.97,1.152),hem(j+1,1.152),hem(j,1.152)],c)
        face([(x,1.97,1.148),hem(j,1.148),hem(j+1,1.148)],c)
        face([hem(j,1.152),hem(j+1,1.152),hem(j+1,1.148),hem(j,1.148)],c)
for s in (-1,1):
    x=s*1.29
    pole((x,1.728,-.26),(x,2.15,1.119),.035,cedar)
    pole((x,1.407,-.26),(x,1.932,.382),.033,cedar)
    for j in range(3):box(s*1.339,.15+.247*j,.483,.074,.233,.054,'965537')
# Four front boxes and two raised boxes leave a view through to the vendor.
# Build them in the same packet as the fruit, on the existing .816 m counter.
for k,tone in enumerate(['A3C941','F8901C','CB4428','F59827','ED811F','EBC346']):
    rear=k>=4
    center=[-.975,-.325,.325,.975,-.975,.975][k]
    mid=-.20 if rear else .20
    floor=.816+(.157 if rear else 0)
    if rear:
        box(center,.8945,mid,.61,.157,.37,'775039')
    box(center,floor+.038,mid,.622,.076,.38,'875234')
    for side in (-1,1):
        box(center+side*.30,floor+.112,mid,.022,.072,.38,'B17A4C')
        box(center,floor+.106,mid+side*.18,.578,.060,.02,'B57C51')
        pole((center+side*.267,floor+.11,mid+.19),(center+side*.267,floor+.11,mid+.193),.007,'65462D',n=5)
    for i in range(3):
        x=center+(i-1)*.183
        for j in range(2):
            z=mid+(j-.5)*.168
            r=rng.uniform(.075,.083)
            h=r*(1.10 if k==5 else 1)
            y=floor+.076+h*.88
            base=colour(tone,rng.uniform(.90,1.09))
            def fruit(t,u):
                a=pi*2*u/9
                f=[.17,.67,1,.92,.58,.13][t]
                return (x+cos(a)*r*f,y+[-.88,-.68,-.06,.46,.858,.76][t]*h,z+sin(a)*r*f)
            for a in range(9):
                for b in range(5):
                    face([fruit(b,a),fruit(b+1,a),fruit(b+1,a+1),fruit(b,a+1)],colour(bytes(base).hex(),.77+.065*b))
            pole((x,y+.71*h,z),(x+.013,y+h+.023,z),.009,'6D472A',.005,4)
            if (i+j)%2==0:
                v=V((x+.009,y+h+.012,z)); d=V((.062,.026,-.03)); e=V((.01,0,.018))
                for side in [-1,1]:face([v,v+d*.55+e*side,v+d,v+d*.55-e*side],'528235')
# Balance suspended from a short cantilever on the cedar beam.
# At z=0 the diagonal stays run at y=1.808, so use the high cedar beam behind.
brass='B88945'
x=.78
box(x,2.338,-.171,.055,.056,.392,'73472C')
box(x,2.378,-.31,.055,.025,.082,'73472C')
pole((x,2.31,0),(x,1.825,0),.012,brass)
pole((x,1.705,-.039),(x,1.705,.036),.141,'805734',n=24)
pole((x,1.705,.036),(x,1.705,.044),.13,brass,n=24)
pole((x,1.705,.044),(x,1.705,.046),.115,'FFE6B9',n=24)
for tick in range(24):
    a=tick*pi/12
    def dial(radius):return (x+radius*sin(a),1.705+radius*cos(a),.047)
    pole(dial(.081 if tick%3==0 else .092),dial(.104),.003,'583927',n=4)
pole((x,1.705,.05),(x,1.78,.05),.006,'A23121',.002,5)
pole((x,1.705,.046),(x,1.705,.058),.013,brass)
pole((x,1.567,0),(x,1.53,0),.012,brass)
for i in range(3):
    a=2*pi*i/3
    pole((x,1.53,0),(x+.17*cos(a),1.34,.17*sin(a)),.005,'684525',n=5)
pole((x,1.28,0),(x,1.34,0),.103,'AC7639',.179,20)
pole((x,1.34,0),(x,1.35,0),.181,'E2B765',n=20)
pole((x,1.35,0),(x,1.351,0),.165,'8A602D',n=20)
start('Bunting')
# Four metres of sagging cord on either side of the centre. End bolts
# land on the inner corners of the two villas and above the market street.
def peg(t):return V(((t-.5)*7.61,4.70-.99*sin(pi*t),.033*sin(t*pi*5)))
for j in range(21):
    a=peg(j/21); b=peg((j+1)/21)
    pole(a,b,.009,'775542',n=4)
    c=['E49B31','E96245','47998A','FCE6AE','DAAC4F','44787F'][j%6]
    l=peg((j+.11)/21); r=peg((j+.89)/21)
    tip=(l+r)*.5+V((.014,-rng.uniform(.293,.421),rng.uniform(.04,.128)))
    fold=(l+r+tip)/3+V((0,0,.032))
    for i,p in enumerate([l,r,tip]):
        for side in (False,True):face([p,[r,tip,l][i],fold],colour(c,[1,.83,.93][i]),side)
start('Can')
for y,r in [(-.267,.15),(-.143,.146)]:
    pole((0,y-.004,.055),(0,y+.004,.055),r,'8AD3B5',n=20)
for x in [-.016,.016]:
    pole((x,0,-.055),(x,0,.145),.012,'A75D2A',n=8)
for s in [-1,1]:
    pole((0,-.184,s*.134+.055),(0,-.178,s*.136+.055),.026,gold)
pole((0,-.211,.15),(0,-.109,.347),.029,'338681',.021,14)
pole((0,-.109,.337),(0,-.084,.389),.024,gold,.064,16)
pole((0,-.084,.389),(0,-.081,.395),.057,'FFCE75',.055,16)
for j in range(9):
    a=pi*2*j/9
    p=V((.038*cos(a),-.081+.034*sin(a),.396-.017*sin(a)))
    pole(p,p+V((0,.003,.006)),.006,ink,n=5)
start('Scoop')
# Concave steel blade, folded sides and a softly tapered wood grip.
pole((0,0,-.047),(0,0,.157),.031,'BD7741',.024,12)
pole((0,0,-.076),(0,0,-.047),.017,'E6A364',.032,12)
pole((0,0,.147),(0,0,.198),.026,gold,.019,12)
for j in range(10):
    def blade(t,u):
        w=[.021,.055,.074,.077,.079,.078,.072,.062,.046,.026,.003][t]
        return (u*w,.021*u*u*(w/.075)-.019*sin(pi*t/10),.19+.243*t/10)
    for k in range(-4,4):
        pts=[blade(j,k/4),blade(j+1,k/4),blade(j+1,(k+1)/4),blade(j,(k+1)/4)]
        face(pts,'6BC7B9' if k in [-4,3] else '31978D')
        face(pts,'1B635E',True)

# Bake shared neighbourhood sections into the existing Resources packet.
import runpy
runpy.run_path(str(Path(__file__).with_name("maadi_blocks.py")))["build"](start,box,pole,ring,face,rosette)

# Store flat shaded geometry. Blender owns triangulation and the normals.
stream=bytearray(b'MAD1')
stream.extend(struct.pack('<H',len(pieces)))
for name,(v,f,shade) in pieces.items():
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(v,[],f)
    mesh.update();mesh.calc_loop_triangles()
    ix=[];lut={};vs=bytearray()
    for tri in mesh.loop_triangles:
        normal=tri.normal
        assert normal.length>.99
        for k in tri.vertices:
            data=struct.pack('<3h3b3B',*(round(a*4000) for a in v[k]),*(round(a*127) for a in normal),*shade[tri.polygon_index])
            if data not in lut:
                lut[data]=len(lut);vs+=data
            ix.append(lut[data])
    assert len(lut)<65536
    stream.extend(struct.pack('<B',len(name))+name.encode()+struct.pack('<HI',len(lut),len(ix)))
    stream.extend(vs+struct.pack('<%dH'%len(ix),*ix))
    print(name,len(lut),len(ix)//3)
out.write_bytes(gzip.compress(stream,compresslevel=9,mtime=0))
print('Packet bytes',out.stat().st_size)

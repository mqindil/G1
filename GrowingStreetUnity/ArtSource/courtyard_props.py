"""blender -b -t 2 -P ArtSource/courtyard_props.py
Original meshes. Export indexed positions (0.1 mm), trim UVs and triangles.
Blender coordinates are (right, depth, up). Author functions use Unity XYZ.
"""
from pathlib import Path
from math import sin,cos,pi,radians
import bpy,bmesh,struct
from mathutils import Vector

bpy.ops.wm.read_factory_settings(use_empty=True)
dst=Path(__file__).resolve().parents[1]/"Assets/Resources/Maadi"
paint={
 'map':(6,5,425,299),'body':(446,5,722,304),'flap':(740,4,1020,149),
 'pocket':(740,165,1020,306),'wing':(403,324,693,516),'saddle':(713,326,1016,589),
 'pages':(406,532,695,589),'left':(5,324,188,591),'right':(200,324,382,591),
 'strap':(535,604,1016,700),'teal':(537,719,1016,812),'ochre':(536,832,1016,940)}
for i in range(3): paint['plank'+str(i)]=(8,606+i*120,511,705+i*120)
for i,k in enumerate('dark brass cream red navy slate silver jade violet rose coral eye white brown pine steel'.split()):
 paint[k]=(64*i+16,975,64*i+48,1008)

def uv(t,u,v):
 x,y,r,b=paint[t]
 return (round(65535*(x+(r-x)*u)/1024),round(65535*(1-(y+(b-y)*v)/1024)))

def add(pts,faces,tex,axes=(0,1),warp=None):
 # Orient closed solids and triangulate in Blender before flattening seams.
 bm=bmesh.new()
 for x,y,z in pts: bm.verts.new((x,z,y))
 bm.verts.index_update(); bm.verts.ensure_lookup_table()
 for face in faces: bm.faces.new([bm.verts[i] for i in face])
 assert all(e.is_manifold for e in bm.edges)
 bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
 bmesh.ops.triangulate(bm,faces=list(bm.faces))
 bm.normal_update()
 limits=[(min(p[i] for p in pts),max(p[i] for p in pts)) for i in range(3)]
 def norm(idx,i):
  a,b=limits[i]
  return (pts[idx][i]-a)/(b-a)
 cache={}
 for f in bm.faces:
  # The Y/Z swap changes winding.
  for v in reversed(list(f.verts)):
   i=v.index
   u,w=axes
   a,b=norm(i,u),1-norm(i,w)
   if warp: a,b=warp(i,a,b)
   q=uv(tex,a,b)
   key=(i,q)
   if key not in cache:
    cache[key]=len(vertices)
    vertices.append((*[round(10000*d) for d in pts[i]],*q))
   indices.append(cache[key])
 bm.free()

def loft(rings,tex,axes=(0,1),warp=None):
 n=len(rings[0])
 pts=sum(rings,[])
 faces=[tuple(range(n)),tuple(range(len(pts)-n,len(pts)))]
 for start in range(0,len(pts)-n,n):
  for i in range(n):
   a=start+i;b=start+(i+1)%n
   faces.append((a,b,b+n,a+n))
 add(pts,faces,tex,axes,warp)

def panel(x,y,z,w,h,d,t,c=0,ang=0,vertical=False):
 q=min(w*.35,h*.35,c)
 a=radians(ang)
 rings=[]
 for side in (1,-1):
  contour=[(-w/2,-h/2),(w/2,-h/2),(w/2,h/2),(-w/2,h/2)]
  if q>0:
   contour=[]
   for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]:
    p=(i*(w/2-q),j*h/2);r=(i*w/2,j*(h/2-q))
    contour+= [r,p] if i*j>0 else [p,r]
  rings.append([(x+u*cos(a)-v*sin(a),y+u*sin(a)+v*cos(a),z+side*d/2) for u,v in contour])
 loft(rings,t,(1,0) if vertical else (0,1))

def pad(x,y,z,w,h,d,t,shape=0):
 # Soft stuffed edges with a shallow crown and a scooped flap.
 rings=[]
 for dz,f in ([(.5,.87),(-.5,1)] if low else [(.5,.86),(.18,1),(-.29,.96),(-.5,.8)]):
  loop=[]
  for u,v in [(-.73,-1),(.73,-1),(1,-.68),(1,.55),(.72,1),(-.72,1),(-1,.55),(-1,-.68)]:
   loop.append((x+u*w*f*.5*(1-.084*v),y+v*h*f*.5+shape*(abs(u)-.72),z+d*dz))
  rings.append(loop)
 loft(rings,t)

def tube(path,r,t,n=5):
 axis=Vector(path[-1])-Vector(path[0])
 cross=Vector((0,0,1)) if abs(axis.normalized().z)<.87 else Vector((1,0,0))
 rings=[]
 for i,pt in enumerate(path):
  direction=(Vector(path[min(i+1,len(path)-1)])-Vector(path[max(i-1,0)])).normalized()
  v=direction.cross(cross).normalized(); w=v.cross(direction)
  radius=r[i] if isinstance(r,list) else r
  rings.append([tuple(Vector(pt)+radius*(v*cos(j*2*pi/n)+w*sin(j*2*pi/n))) for j in range(n)])
 loft(rings,t)

def ellipse(x,y,z,a,b,c,t,n=10,m=6):
 rings=[]
 for k in range(m):
  phi=pi*((k+.22)/(m-.56)-.5)
  rings.append([(x+a*cos(phi)*cos(i*2*pi/n),y+b*sin(phi),z+c*cos(phi)*sin(i*2*pi/n)) for i in range(n)])
 loft(rings,t)

def sign():
 panel(0,.433,.055,.097,.866,.091,'plank2',vertical=True)
 panel(0,.907,-.027,.775,.546,.09,'dark',.037)
 panel(0,.912,-.084,.69,.461,.028,'map',.009)
 if low:
  for i in (-1,1):
   panel(.355*i,.912,-.095,.073,.514,.054,"plank2",.014,vertical=True)
   panel(0,.912+.234*i,-.103,.811,.066,.063,"plank0",.018)
  return
 for i in [-1,1]:
  panel(.355*i,.912,-.095,.073,.514,.054,'plank2',.014,vertical=True)
  panel(0,.912+.234*i,-.103,.811,.066,.063,'plank1' if i<0 else 'plank0',.018,i*.9)
  panel(.107*i,.595,.025,.048,.296,.048,'plank0',.01,-i*43,True)
  for j in [-1,1]:
   tube([(.347*i,.912+j*.234,-.133),(.347*i,.912+j*.234,-.149)], [.018,.012],'brass',8)
  panel(.248*i,1.104,-.105,.021,.051,.018,'brass',.006,9*i)
 panel(0,.079,.052,.13,.137,.117,'brown',.012)
 panel(0,.156,.052,.114,.039,.105,'brass',.006)
 panel(0,.537,0,.104,.042,.029,'pine')

def bag():
 pad(0,.263,.018,.39,.493,.23,'body')
 pad(0,.084,.006,.405,.143,.242,'saddle')
 pad(0,.188,-.108,.332,.193,.104,'pocket')
 pad(0,.41,-.096,.414,.235,.10,'flap',.05)
 for i in [-1,1]:
  panel(.115*i,.358,-.154,.042,.254,.023,'strap',.009,-i*3,True)
  panel(.11*i,.306,-.173,.062,.057,.018,'brass',.009)
  panel(.11*i,.307,-.186,.038,.031,.012,'dark')
  if not low:
   panel(.11*i,.315,-.195,.009,.03,.008,'cream')
   pad(.201*i,.185,.008,.091,.19,.144,'saddle')
   panel(.207*i,.26,.005,.086,.032,.146,'pine',.011)
   tube([(.14*i,.052,.065),(.18*i,.22,.205),(.151*i,.405,.179),(.116*i,.461,.073)],.028,'brown',6)
   for j in range(3):
    panel(.11*i,.369+.035*j,-.171,.009,.009,.006,'dark')
 tube([(-.075,.482,0),(-.065,.559,0),(-.04,.577,0),(.04,.577,0),(.065,.559,0),(.075,.482,0)],.017,'brown',6)
 if low:return
 panel(-.069,.190,-.169,.02,.055,.008,'brass',.006,-11)
 tube([(.206,.234,.01),(.206,.361,.01)],.034,'jade',9)
 tube([(.206,.357,.01),(.206,.382,.01)],.029,'cream',9)
 panel(0,.037,-.079,.318,.043,.071,'strap',.012)
 tube([(-.13,.055,-.113),(.13,.055,-.113)],.004,'cream',4)

def desk():
 for i in [-1,1]:
  for j in [-1,1]:
   panel(.303*i,.309,.186*j,.058,.618,.059,'plank1',vertical=True)
   if not low:panel(.303*i,.057,.186*j,.066,.083,.066,'brown',.008)
  panel(0,.593,.18*i,.715,.093,.043,'plank2',.01)
  if not low:
   panel(.222*i,.522,-.176,.043,.241,.046,'plank1',.01,45*i,True)
   tube([(.298*i,.599,-.202),(.298*i,.599,-.215)],.015,'brass',7)
 for i in range(3):
  z=.173*(i-1)
  panel(0,.655,z,.828,.05,.166,'plank1',.012)
  loft([[(-.407,y,z-.081),(.407,y,z-.081),(.407,y,z+.081),(-.407,y,z+.081)] for y in [.679,.684]],'plank'+str(i),(0,2))

def book():
 for side in [-1,1]:
  # Rise at the binding, curved paper block and individual fore-edge lines.
  for layer in range(2 if low else 3):
   cover=layer==0
   width=.242 if cover else .228
   thick=.018 if cover else (.032 if layer==1 else .004)
   base=[0,.018,.050][layer]
   depth=.16 if cover else .149
   rings=[]
   for j in range((5 if low else 8)+1):
    f=j/(5 if low else 8)
    x=side*(.002+f*width)
    y=base+(.015*f if cover else .015*f+.021*sin(f*pi))
    rings.append([(x,y+h,z) for h,z in [(0,-depth),(thick,-depth),(thick,depth),(0,depth)]])
   tex='teal' if cover else 'pages' if layer==1 and not low else 'left' if side<0 else 'right'
   loft(rings,tex,(0,1) if tex=='pages' else (0,2))
  if not low:
   panel(.238*side,.025,.002,.015,.029,.321,'brass',.005)
 if not low:
  panel(.041,.038,-.17,.028,.009,.099,'red')
  panel(.041,.038,-.209,.029,.01,.011,'brass')
  tube([(0,.011,-.16),(0,.011,.16)],.019,'brown',8)

def dove():
 # Back-swept tail, round keel, narrow upright throat and ankle/toe grip.
 ellipse(-.009,.102,0,.107,.068,.062,'rose',8 if low else 14,4 if low else 8)
 ellipse(.038,.128,0,.061,.061,.058,'silver',7 if low else 12,4 if low else 7)
 rings=[(-.191,.084,.041,.008),(-.168,.091,.045,.012),(-.055,.121,.035,.016)]
 loft([[(x,y+h,z) for h,z in [(-d,-w),(d,-w),(d,w),(-d,w)]] for x,y,w,d in rings],'navy')
 for s in [-1,1]:
  z=s*.021
  tube([(.003,.066,z),(-.006,.033,z),(.007,.008,z)],.005,'coral',4 if low else 6)
  for k in ([0] if low else [-1,0,1]):
   tube([(.007,.007,z),(.033,.004,z+k*.012),(.039,.002,z+k*.014)], [.004,.003,.001],'coral',4)
  if not low: tube([(.007,.007,z),(-.017,.003,z)],.003,'coral',4)
 for t,x,y,a,b in [('violet',.046,.155,.051,.049),('jade',.052,.178,.045,.044),('steel',.055,.193,.039,.039)]:
  ellipse(x,y,0,a,.033,b,t,7 if low else 10,3 if low else 5)

def head():
 ellipse(.06,.219,0,.043,.04,.04,'slate',9 if low else 14,5 if low else 8)
 tube([(.09,.216,0),(.109,.211,0),(.137,.201,0)],[.014,.010,.0015],'eye',5 if low else 8)
 if not low:ellipse(.1,.221,0,.012,.008,.011,'white',7,4)
 for s in [-1,1]:
  if not low:ellipse(.078,.228,.034*s,.012,.012,.005,'brass',8,4)
  ellipse(.079,.228,.038*s,.008,.008,.005,'eye',6 if low else 8,3 if low else 4)
  if not low:ellipse(.081,.231,.042*s,.003,.003,.002,'white',5,3)

def wing(s):
 path=[(-.152,.089,.033,.005,.002),(-.106,.111,.044,.021,.011),(-.036,.124,.054,.037,.013),(.005,.117,.054,.037,.014),(.033,.117,.048,.015,.005)]
 n=5 if low else 10
 loft([[(x,y+h*cos(2*pi*i/n),s*(z+d*sin(2*pi*i/n))) for i in range(n)] for x,y,z,h,d in path],'wing')

with open(dst/'CourtyardProps.bytes','wb') as stream:
 stream.write(b'ZCP1')
 for low in (False,True):
  counts=[]
  for part,build in enumerate([sign,bag,desk,book,dove,head,lambda:wing(-1),lambda:wing(1)]):
   vertices=[];indices=[]
   build()
   counts.append(len(indices)//3)
   stream.write(struct.pack('<HH',len(vertices),len(indices)))
   for v in vertices:stream.write(struct.pack('<hhhHH',*v))
   stream.write(struct.pack('<%dH'%len(indices),*indices))
  totals=counts[:4]+[sum(counts[4:])]
  print("LOD",int(low),"map, bag, table, book, dove",totals)
  assert max(totals[:4])<=(500 if low else 1500)
  assert totals[4]<=(600 if low else 1800)

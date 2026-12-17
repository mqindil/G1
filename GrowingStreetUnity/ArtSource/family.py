"""Author original Maadi meshes in metres, facing +Z.
Run python ArtSource/family.py from the project root with numpy and scipy.
The joint order and packed vertex layout match FamilyRig.cs.
"""
from pathlib import Path
from math import pi, sin, cos, exp, sqrt, radians
import gzip
import struct
import numpy as np
from scipy.interpolate import PchipInterpolator

OUT = Path("Assets/Resources/Maadi")
ROOT, CHEST, HEAD, LA, LE, LH, RA, RE, RH, LT, LK, LF, RT, RK, RF = range(15)
TAU = 2*pi
WHITE = "ffffff"
GOLD = "e6a942"
SKINS = ["da996d", "bc805a", "cf926d", "c38964", "bc8059", "ca8d68"]


def vec(x=0, y=0, z=0):
    return np.array([x,y,z], dtype=float)


def unit(v):
    return v / max(1e-10,np.linalg.norm(v))


def dye(color, light=1):
    a = np.array(bytes_to_rgb(color)) if isinstance(color,str) else np.asarray(color)
    return np.clip(a*light,0,255)


def bytes_to_rgb(color):
    return tuple(bytes.fromhex(color))


def atlas(tile, u, v):
    # 0..3 textiles, 4..7 portraits, -1 plain colours
    if tile < 0:
        return 0,0,0
    cell = tile % 4
    return ((cell%2+.016+.968*u)/2, (1-cell//2+.016+.968*v)/2, 2 if tile>=4 else 1)


def blend(bone, other, t):
    return bone,other,int(255*min(1,max(0,t))+.5)


class Model:
    def __init__(self, who):
        self.id = who
        self.vertices, self.faces = [], []
        self.skin = SKINS[who]
        self.rng = np.random.default_rng(352+who)
        self.head_scale = [1.015,1.058,1.008,1.002,.96,.966][who]
        self.chin = [1.221,1.221,1.229,1.226,1.225,1.232][who]
        self.joints = [vec(0,.71),vec(0,.796),vec(0,self.chin+.032,-.009)]
        for s in (-1,1):
            self.joints.extend([vec(s*.168,1.155),vec(s*.205,.925,-.025),vec(s*.215,.726,.037)])
        for s in (-1,1):
            self.joints.extend([vec(s*.085,.713),vec(s*.087,.413,.035),vec(s*.091,.091)])
        # Narrow the boys' shoulders and taper the adult silhouettes separately.
        self.width = [.974,.90,.961,.985,.936,.905][who]
        for joint in self.joints[3:9]:
            joint[0]*=self.width
        self.is_head = False

    def vertex(self, p, bone, color, uv=(0,0,0)):
        if self.is_head:
            # Cheek width and chin height also deform the headwear and hair.
            fullness = (1.008,.993,1.018,1.024,1.01,1.037)[self.id]
            short = (.992,.993,.975,.98,.992,.966)[self.id]
            p = vec(0,self.chin,.004) + p*self.head_scale*vec(fullness,short,1)
        else:
            p=p.copy()
            # Taper shoulders toward collar and relax the upper sleeve.
            if p[1]>1.09 and abs(p[0])>.124:
                p[1]-=min(1,(abs(p[0])-.124)/.09)*.024*min(1,(p[1]-1.09)/.064)
            width = self.width
            if self.id<2:
                # Continuous waist/arm taper through the wrist and belt.
                t=min(1,max(0,(p[1]-.656)/.167))
                width=.914+(width-.914)*t*t*(3-2*t)
                p[2]*=.925-.035*t*t*(3-2*t)
            p[0]*=width
        if isinstance(bone,int):
            bone = (bone,bone,0)
        self.vertices.append((p,bone,color,uv))

    def grid(self, rows, sides, point, closed=True, flip=False):
        base = len(self.vertices)
        for j in range(rows):
            for i in range(sides):
                u = i/(sides if closed else sides-1)
                point(j,u,TAU*u)
                if not j or (not closed and i==sides-1):
                    continue
                a = base + (j-1)*sides + i
                b = base + (j-1)*sides + (i+1)%sides
                for face in [(a,b,a+sides),(b,b+sides,a+sides)]:
                    self.faces.append(face[::-1] if flip else face)

    def loft(self, bone, color, rings, n=16, tile=-1, folds=0, deform=None):
        # Rings go from hem to crown: y, radius x, radius z, centre z, centre x.
        def sample(j,u,a):
            a -= pi
            y,w,d,z,x = (list(rings[j])+[0,0])[:5]
            f = 1+folds*(.67*sin(7*a+1.3*j)+.33*cos(11*a-.6*j))
            p = vec(x+w*sin(a)*f,y,z+d*cos(a)*f)
            shade = .96+.04*sin(pi*j/(len(rings)-1))
            if deform:
                p,shade = deform(p,a,j,shade)
            joint = bone(p) if callable(bone) else bone
            self.vertex(p,joint,dye(color,shade),atlas(tile,u,j/(len(rings)-1)))
        self.grid(len(rings),n+(tile>=0),sample,tile<0)

    def oval(self,bone,color,center,radii,n=10,m=7,tilt=0):
        c,s = cos(tilt),sin(tilt)
        def sample(j,u,a):
            t = pi*(j/(m-1)-.5)
            x,y,z = vec(sin(a)*cos(t),sin(t),cos(a)*cos(t))*radii
            self.vertex(center+vec(c*x-s*y,s*x+c*y,z),bone,dye(color,.93+.07*sin(t)))
        self.grid(m,n,sample)

    def cord(self,bone,color,points,radii,n=7):
        points = np.asarray(points)
        def sample(j,u,a):
            tangent = unit(points[min(j+1,len(points)-1)]-points[max(0,j-1)])
            other = vec(0,0,1) if abs(tangent[2])<.95 else vec(1)
            axis = unit(np.cross(tangent,other))
            r = radii if np.isscalar(radii) else radii[j]
            p = points[j]+r*(axis*sin(a)+np.cross(axis,tangent)*cos(a))
            self.vertex(p,bone,dye(color))
        self.grid(len(points),n,sample)

    def panel(self,bone,color,points):
        start = len(self.vertices)
        for p in points:
            self.vertex(np.asarray(p),bone,dye(color))
        for i in range(1,len(points)-1):
            self.faces.append((start,start+i,start+i+1))

    def save(self,path):
        pos = np.array([v[0] for v in self.vertices])
        faces = np.array(self.faces)
        a,b,c = pos[faces].transpose(1,0,2)
        normals = np.zeros_like(pos)
        cross = np.cross(b-a,c-a)
        for column in faces.T:
            np.add.at(normals,column,cross)
        normals /= np.maximum(1e-10,np.linalg.norm(normals,axis=1,keepdims=True))
        assert len(pos)<65536 and np.isfinite(pos).all() and np.abs(pos).max()<2
        assert faces.min()>=0 and faces.max()<len(pos)
        with gzip.GzipFile(str(path),"wb",mtime=0) as out:
            out.write(struct.pack("<4sHHI",b"OGS1",len(self.joints),len(pos),faces.size))
            out.write(np.asarray(self.joints,"<f4").tobytes())
            for i,(p,bone,col,(u,v,kind)) in enumerate(self.vertices):
                out.write(struct.pack("<3h3bHH7B",*np.rint(p*16000).astype(int),
                    *np.rint(normals[i]*127).astype(int),round(u*65535),round(v*65535),
                    *np.rint(col).astype(int),kind,*bone))
            out.write(faces.astype("<u2").tobytes())
        print(path,len(pos),len(faces),path.stat().st_size)


    def expression(self,shape):
        # Follow the cheek and orbital curvature. The iris sits on the same
        # lenticular surface as the sclera, with both lids tapering to the canthi.
        def skin(x,y):
            w,back,front=shape(y)
            a=x/w
            return (front+back)*.5+(front-back)*.5*sqrt(max(0,1-a*a))+.017*a*a
        for side in (-1,1):
            def lid(t,upper):
                return .104+.0016*t+((.0109,.0116,.0098,.0094)[self.id] if upper else -.0080)*max(0,1-t*t)**.77
            def surface(t,y,offset=0):
                x=side*(.032+.019*t)
                return vec(x,y,skin(x,y)+.0042+.0043*(1-t*t)-16*(y-.104)**2+offset)
            def eye(j,u,a):
                t=1.994*u-.997
                y=lid(t,False)+(lid(t,True)-lid(t,False))*j/6
                self.vertex(surface(t,y),HEAD,dye("fff6e8",.84+.16*sin(pi*j/6)))
            self.grid(7,17,eye,False,side<0)
            for upper in (False,True):
                ts=np.linspace(-1,1,15)
                pts=[surface(t,lid(t,upper),.00035) for t in ts]
                radii=[.00028+(.00138 if upper else .00051)*(1-t*t)**.5 for t in ts]
                self.cord(HEAD,"37201b" if upper else "b36d52",pts,radii,6)
            # Concentric iris bands, limbal ring, highlights under the upper lid.
            bands=[(.00004,"28181a"),(.0058,"29191a"),(.0061,"6b3621"),
                   (.0082,"915029"),(.0086,"482622"),(.0092,"402421")]
            def iris(j,u,a):
                radius,c=bands[j]
                t=(-.00045+radius*sin(a))/.019
                y=min(lid(t,True)-.00055,max(lid(t,False)+.00044,.105+radius*cos(a)))
                self.vertex(surface(t,y,.00088),HEAD,dye(c,.92-.24*cos(a)))
            self.grid(len(bands),24,iris,True,side<0)
            for x,y,r in [(-.0032,.108,.0021),(.0038,.101,.00082)]:
                self.oval(HEAD,"fffaf2",surface((x*side-.00045)/.019,y,.00142),(r,r,.00068),8,5)
            pts=[]
            for t in np.linspace(-1,1,13):
                x=side*(.033+.023*t)
                y=.127+.005*(1-t*t)-.0018*t+.0017*side
                pts.append(vec(x,y,skin(x,y)+.005))
            self.cord(HEAD,["48291e","312122","684339","705746"][self.id],pts,[.001,.0028,.0033,.0035,.0036,.0036,.0035,
                      .0034,.0031,.0027,.0021,.0013,.00025],7)
            self.oval(HEAD,"a4654e",vec(.009*side,.064,.0908),(.0024,.00084,.0015),8,5)
        smile=[]
        for t in np.linspace(-1,1,19):
            x=.024*t
            y=.0415+(.0075,.008,.0068,.005)[self.id]*t*t+.001*t
            smile.append(vec(x,y,skin(x,y)+.0036-.0015*t*t))
        self.cord(HEAD,"864236",smile,[.00055+.00114*(1-t*t) for t in np.linspace(-1,1,19)],7)
        self.cord(HEAD,"cf8164",[p+vec(0,-.0022,.00035) for p in smile[3:-3]],.00145,6)

    def waves(self):
        # Tapered, swept locks across the fringe, staggered across the crown.
        def crown(j,u,a):
            a-=pi
            v=j/14
            y=.161+.021*cos(a)
            root=vec(.087*sin(a),y,-.011+.097*cos(a))
            end=vec(.013,.246,-.007)
            curve=sin(v*pi*.5)
            f=cos(v*pi*.5)*(.988+.027*sin(7*a+.8*v)+.025*sin(5*a-2*v))
            p=vec(root[0]*f+end[0]*curve, y+(end[1]-y)*curve,-.01+(root[2]+.01)*f)
            self.vertex(p,HEAD,dye("40261d",.95+.08*cos(9*a+v*3)))
        self.grid(15,48,crown)
        for i in range(24):
            a=(i/24)*TAU
            front=max(0,cos(a))
            start=.099+.047*front+.027*cos(a)-.009*sin(a*4+.2)
            warmth=self.rng.uniform(.84,1.1)
            def curl(j,u,b):
                t=j/12
                v=sin(t*pi*.5)
                radius=sin(t*pi)**.68
                az=a+(.22+.65*front)*sin(2.18*t)+.074*sin(t*pi*2)
                radial=vec(sin(az),0,cos(az))
                tangent=vec(cos(az),0,-sin(az))
                p=vec(.012*v,start+(.235+.011*front-start)*v,-.012)
                p+=radial*(.083+.009*front+.021*sin(pi*t)+.014*max(0,-cos(a)))*cos(t*pi*.5)
                normal=unit(radial*cos(t*pi*.5)+vec(0,v,0))
                p+=radius*((.013+.009*front)*tangent*cos(b)+(.012+.004*front)*normal*sin(b))
                shade=warmth*(.77+.17*sin(b)+.092*cos(3*b+t*3)+.14*v+.075*cos(2*b-t*4))
                self.vertex(p,HEAD,dye("4A2B23",shade))
            self.grid(13,9,curl,True,True)

    def portrait(self):
        self.is_head = True
        # Sample horizontal sections of the skull. Chin, jaw angle, cheekbones,
        # temples and occiput are independent of the projected skin detail.
        child = self.id<2
        profile = np.array([
            (0, .009, .061, .071),(.005,.026,.043,.079),
            (.016,.047,.014,.082),(.031,.062,-.025,.081),
            (.048,.071,-.063,.080),(.070,.078,-.087,.078),
            (.088,.082,-.099,.078),(.109,.083,-.107,.076),
            (.126,.082,-.109,.080),(.148,.084,-.107,.080),
            (.17,.084,-.102,.073),(.192,.074,-.088,.058),
            (.209,.056,-.071,.041),(.221,.032,-.050,.018),
            (.226,.002,-.017,-.014)])
        if child:
            if self.id==0:
                # Stronger jaw and less cheek volume, keeping the portrait UV landmarks.
                profile[1:7,1]*=np.array([1.02,1.035,1.012,1.0,1.01,1.005])
                profile[7:12,1]*=1.025
                profile[2:7,3]+=[.002,.002,.001,.001,.001]
            else:
                profile[1:7,1]*=.998
            profile[:7,2:]-=np.array([.014,.010,.009,.006,.003,.002,.001])[:,None]
            profile[4:10,3]+=.003
        else:
            profile[2:7,1] *= [1.04,1.082,1.075,1.005][self.id-2]
            profile[:,3] *= 1.035
            profile[:5,2:] -= .004
        shape = PchipInterpolator(profile[:,0],profile[:,1:])
        def skull(a,y):
            w,back,front = shape(y)
            x = w*sin(a)
            z = (front+back)/2+(front-back)*cos(a)/2
            return x,z
        def face(j,u,a):
            a -= pi
            y = .226*(j/(65 if self.id<4 else 38))**1.18
            x,z = skull(a,y)
            front = max(0,cos(a))
            k = abs(x)
            def bump(cx,cy,sx,sy):
                return exp(-((k-cx)/sx)**2-((y-cy)/sy)**2)
            nose = [.009,.010,.012,.015,.016,.012][self.id]
            # Cheek pads, orbital rim, upper lid, bridge, nostrils and the lip line.
            smile=.042+.007*min(1,(k/.029)**2)
            relief = (.008*bump(0,.087,.010,.028)+nose*bump(0,.070,.011,.010)
                      +.005*bump(.012,.068,.007,.006)-.002*bump(.009,.064,.004,.003)
                      -.003*bump(.031,.104,.024,.014)+.0045*bump(.031,.103,.015,.009)
                      +.001*bump(.032,.11,.012,.003)+.003*bump(.035,.122,.028,.009)
                      +(.012 if self.id==1 else .009)*bump(.043,.079,.026,.025)
                      +.0023*bump(.006,smile+.004,.019,.004)+.003*bump(0,smile-.005,.018,.005)
                      -.0015*bump(0,smile,.024,.002)-.002*bump(.029,.049,.006,.006)
                      +.002*bump(0,.016,.024,.011))
            if self.id<4:
                relief+=.002*bump(0,.073,.012,.011)-.002*bump(.032,.105,.021,.014)
                relief+=.0016*bump(.035,.118,.028,.008)+.002*bump(.025,.05,.009,.007)
            if self.id==0:
                # Modest malar plane, lid crease and philtrum. Keep the jaw,
                # texture landmarks and hairline registered to the original rig.
                relief+=.0018*bump(.044,.088,.023,.012)-.0011*bump(.031,.114,.018,.004)
                relief+=.0008*bump(.004,.055,.003,.006)-.0006*bump(0,.055,.002,.006)
            z += front*(relief+.017*sin(a)**2)
            # Keep all outer edges inside the texture cell. Match portraits by landmarks.
            fade = min(1,max(0,(front-.40)/.30),max(0,(.145-y)/.021),
                       max(0,(.074-k)/.020),y/.017)
            fade=fade*fade*(3-2*fade)
            tile=[0,1,2,3,1,0][self.id]
            scale=[.130,.128,.132,.127,.129,.127][self.id]
            # Widen the eyes about their own centres, keep the pupils together
            # with the lids and soften texture detail outside the expression.
            eye_y=.104 if tile<2 else .107
            eye=bump(.031,eye_y,.025,.016)
            brow=bump(.031,.127,.026,.010)
            mouth=bump(0,.042,.039,.016)
            child_eye=.345 if self.id==1 else .21
            dx=(k-.031)*eye*(.225 if self.id==1 else .125)
            corner=bump(.027,.047,.014,.015)
            tu=np.clip(.5-(x-np.sign(x)*dx)/scale,.002,.998)
            sy=y-(y-eye_y)*eye*child_eye-.003*brow-.0060*corner
            tv=np.clip((sy-.006)/.14,.002,.998)
            uv=atlas(4+tile,tu,tv)
            detail=(.47 if child else .39)+.69*eye+.49*brow+.69*mouth+.30*bump(0,.07,.021,.012)
            if self.id==3: detail+=.64*bump(0,.052,.047,.011)
            blush=bump(.045,.076,.019,.014)
            tone=dye(self.skin,1+.05*bump(0,.10,.054,.086))
            tone=tone+(np.array([243,132,100])-tone)*blush*.38
            if self.id<4:
                # The raised eyelids, brows and smile replace the flat atlas marks.
                fade*=min(1,max(0,(abs(y-.11)-.033)/.011))*min(1,max(0,(abs(y-.043)-.012)/.009))
            self.vertex(vec(x,y,z),HEAD,tone,(*uv[:2],2+round(253*fade*min(1,detail))))
        self.grid(66 if self.id<4 else 39,96 if self.id<4 else 56,face)
        if self.id<4:
            self.expression(shape)
            if self.id==3:
                # Soft split moustache follows the upper lip.
                for side in (-1,1):
                    self.cord(HEAD,"b5a08b",[vec(side*x,y,z) for x,y,z in [
                        (.001,.055,.091),(.009,.055,.09),(.018,.054,.087),(.026,.052,.082),
                        (.030,.049,.079)]],[.003,.005,.0044,.003,.0007],8)
        scarf = self.id in (2,5)
        for s in (-1,1):
            if scarf: continue
            self.oval(HEAD,self.skin,vec(s*.080,.091,-.001),(.014,.024,.012),12,9,-s*.19)
            self.oval(HEAD,dye(self.skin,.77),vec(s*.086,.092,.007),(.006,.014,.006))
            self.oval(HEAD,self.skin,vec(s*.086,.085,.01),(.004,.007,.004))
        hair = ["32221c","251a18","964364","d7c9b7","275761","28716e"][self.id]
        if scarf:
            # A soft continuous hood. Each cross-section starts at the nape,
            # wraps round the temple, and meets under the chin or above the brow.
            hood=np.array([
                (-.103,.151,.135,-.119,0),(-.077,.161,.131,-.134,0),
                (-.050,.126,.126,-.129,0),(-.020,.103,.109,-.127,0),
                (.001,.094,.090,-.121,0),(.020,.091,.088,-.115,.48),
                (.044,.092,.078,-.113,.78),(.070,.095,.068,-.116,.89),
                (.098,.095,.067,-.124,.91),(.125,.095,.073,-.125,.77),
                (.145,.094,.088,-.124,.50),(.157,.093,.092,-.122,0),
                (.18,.086,.084,-.114,0),(.205,.072,.062,-.099,0),
                (.227,.051,.038,-.073,0),(.24,.028,.012,-.046,0),(.245,.001,-.014,-.015,0)])
            shapeH=PchipInterpolator(hood[:,0],hood[:,1:])
            def drape(y,u):
                rx,front,back,gap=shapeH(y)
                a=(u*2-1)*(pi-gap)
                fall=max(0,(.04-y)*6)
                pleat=(.0026+.004*fall)*cos(a*11+y*18)
                z=(front+back)/2-(front-back)*cos(a)/2
                fall=max(0,-y/.103)**2
                return vec(-sin(a)*(rx+pleat),y+fall*(.028*sin(a)**2-.029*max(0,-cos(a))),z-cos(a)*pleat+.023*max(0,-cos(a))*sin(a)**2)
            def veil(j,u,a):
                y=-.103+.348*j/47
                self.vertex(drape(y,u),HEAD,dye(hair,.89+.06*cos(9*a-y*11)+.05*sin(y*44)))
            self.grid(48,49,veil,False)
            for side in (0,1):
                self.cord(HEAD,"e8b186" if self.id==2 else "9ed4b0",
                    [drape(y,side) for y in np.linspace(-.005,.158,30)],.0027)
            for h in (-.09,-.081):
                self.cord(HEAD,"da8c75" if self.id==2 else "70a89a",
                    [drape(h+.017*sin(u*TAU+.8),u)+vec(0,0,.002) for u in np.linspace(0,.25,18)],.0026)
                self.cord(HEAD,"da8c75" if self.id==2 else "70a89a",
                    [drape(h+.017*sin(u*TAU+.8),u)+vec(0,0,.002) for u in np.linspace(.75,1,18)],.0026)
        else:
            def edge(a):
                if child:
                    return (.098+.060*cos(a)+.009*sin(a*3+.4)+(.009 if self.id else 0)
                            -.026*exp(-((cos(a)-.31)/.145)**2))
                return .141+.018*cos(a)
            def hairline(j,u,a):
                a-=pi
                f=j/15
                y=edge(a)+(.226-edge(a))*sin(f*pi/2)
                x,z=skull(a,max(.04,y))
                wave=.0014*sin(11*a+f*4)+.001*cos(17*a-f*7)
                thick=(.006+wave if child else .009+.001*cos(30*a))
                p=vec(x+sin(a)*thick*cos(f*pi/2), y+thick*(f+.12),
                      z+cos(a)*thick*cos(f*pi/2)+.018*max(0,cos(a))*sin(a)**2)
                if self.id==0:
                    self.vertex(p,HEAD,dye("35221c",.87+.16*f))
                elif child:
                    self.vertex(p,HEAD,dye(WHITE,.89+.15*f),atlas(3,u,f))
                else:
                    self.vertex(p,HEAD,dye(hair,.94+.06*cos(14*a+f*2)))
            self.grid(16,57,hairline,False)
            if child:
                # Dark, close-cropped temple hair beneath the curls.
                for side in (-1,1):
                    self.oval(HEAD,"36251e",vec(.078*side,.124,-.012),(.008,.029,.049),14,10,.09*side)
                if self.id==0:
                    self.waves()
                count=0 if self.id==0 else 41
                for i in range(count):
                    a=i*2.39996
                    h=(i+.1)/count
                    lo=edge(a)
                    y=lo+(.223-lo)*h
                    x,z=skull(a,y)
                    normal=unit(vec(sin(a),max(0,y-.152)*17,cos(a)))
                    tangent=unit(vec(cos(a),self.rng.uniform(.08,.7),-sin(a)))
                    up=unit(np.cross(normal,tangent))
                    center=vec(x,y,z+.016*max(0,cos(a))*sin(a)**2)+normal*.005
                    r=(.007+.010*h+.004*max(0,cos(a)))*self.rng.uniform(.66,1.22)*.8
                    light=self.rng.uniform(.80,1.23)
                    def lock(j,u,b):
                        t=(j/6-.5)*pi
                        p=center+r*(tangent*(2.1*sin(t))
                            +up*(.74*cos(t)*sin(b)+.28*sin(t*2))
                            +normal*(.69*cos(t)*cos(b)+.24*cos(t*2)))
                        self.vertex(p,HEAD,dye(WHITE,light),atlas(3,u,j/6))
                    self.grid(7,7,lock,flip=True)
            else:
                for s in (-1,1):
                    self.oval(HEAD,"cec2af" if self.id==3 else "342920",vec(s*.076,.133,-.024),(.009,.03,.061),16,9)
                def braid(j,u,a):
                    y=edge(a)-.002+.016*j/3
                    x,z=skull(a,max(.04,y))
                    r=.014+.001*sin(40*a)
                    col=("f5ebd5" if j%3 else "b89866") if self.id==3 else "1c4346"
                    self.vertex(vec(x+sin(a)*r,y,z+cos(a)*r+.018*max(0,cos(a))*sin(a)**2),HEAD,dye(col))
                self.grid(4,96,braid)
                if self.id==4:
                    self.oval(HEAD,hair,vec(0,.154,.085),(.086,.006,.061),18,6)
        if self.id==4:
            # Short beard and sideburns for the stall keeper.
            def stubble(j,u,a):
                a-=pi
                y=.002+j/8*(.03+.072*sin(a)**4)
                x,z=skull(a,y)
                z+=max(0,cos(a))*(.019*sin(a)**2+.004)
                self.vertex(vec(x*1.028,y-.003,z+.002*cos(a)),HEAD,dye("432d23",.86+.15*sin(a*34)))
            self.grid(9,52,stubble)
        if self.id==1:
            # Omar's thin sea-green rounded frames have open centres. No
            # transparent material, and they move with the head, not the eyes.
            frame="214448"
            for side in (-1,1):
                def rim(a):
                    x=.032+.0265*cos(a)
                    return vec(side*x,.104+.0215*sin(a),.091-.011*(x/.059)**2)
                self.cord(HEAD,frame,[rim(a) for a in np.linspace(0,TAU,33)],.00185,6)
                self.cord(HEAD,frame,[rim(0),vec(.073*side,.105,.064),
                          vec(.085*side,.106,.019),vec(.087*side,.104,-.01)],.0021,6)
                self.oval(HEAD,"dba754",vec(.058*side,.106,.082),(.002,.002,.0018),7,5)
            self.cord(HEAD,frame,[vec(-.006,.105,.091),vec(0,.108,.092),vec(.006,.105,.091)],.0019)
            # Short taper and a swept crest, distinct even from the rear.
            for j in range(8):
                t=j/7
                self.cord(HEAD,"39261d" if j%3==0 else "30221e",[
                    vec(-.071+.014*t,.158,-.041+.020*t),
                    vec(-.065+.015*t,.189,.016+.02*t),
                    vec(-.036+.025*t,.225,.012+.045*t),
                    vec(.006+.028*t,.227-.022*t,.001+.058*t),
                    vec(.048+.017*t,.195-.029*t,.028+.026*t)],
                    [.002,.009,.012,.013,.002],9)
        self.is_head=False


    def jacket(self,waist):
        rows=[(.695,.166,.114,.30),(.714,.17,.116,.294),(.738,.169,.116,.30),
            (.759,.174,.12,.318),(.794,.165,.109,.333),(.85,.162,.113,.335),
            (.925,.164,.12,.33),(.995,.174,.125,.306),(1.066,.189,.129,.28),
            (1.121,.196,.115,.287),(1.153,.178,.096,.35),(1.177,.127,.084,.51),
            (1.192,.091,.069,.69)]
        def stitch(j,u,a):
            y,w,d,opening=rows[j]
            angle=opening+u*(TAU-2*opening)
            f=1+.023*cos(7*angle+.8*j)+.014*sin(12*angle-.56*j)
            x=w*sin(angle)*f
            z=d*cos(angle)*f+.008*max(0,cos(angle))**6
            y+=.004*cos(3*angle+.42*j)
            tone=.95+.054*sin(angle*7+.8*j)+.024*sin(angle*12-.56*j)-.06*max(0,cos(angle))**8
            p=vec(x,y,z)
            self.vertex(p,waist(p),dye("642136" if j<3 else "903043",tone))
        self.grid(len(rows),39,stitch,False)
        for side in (-1,1):
            # Lower zip follows the same hip blend as the knit.
            def tape(j,u,a):
                y,w,d,op=rows[j]
                f=1+.023*cos(7*side*op+.8*j)+.014*sin(12*side*op-.56*j)
                p=vec(side*(w*sin(op)*f+u*.007),y+.004*cos(3*side*op+.42*j),
                      d*cos(op)*f+.008*max(0,cos(op))**6+.001)
                self.vertex(p,waist(p),dye("cc9d71" if u<.55 else "5e2636"))
            self.grid(len(rows),4,tape,False,side<0)
            self.cord(CHEST,"5c2131",[(side*.140,.81,.064),(side*.122,.847,.086),
                (side*.102,.878,.10),(side*.081,.907,.113)],.006)
            self.cord(CHEST,"f4debe",[(side*.066,1.17,.092),(side*.071,1.118,.126),
                (side*.065,1.062,.134),(side*.064,1.032-.008*side,.132)],.0031,6)
            self.cord(CHEST,"bd9454",[(side*.064,1.032-.008*side,.132),
                (side*.064,1.01-.008*side,.132)],.0043,7)
        # Hood folds lie over the top of the existing pack.
        self.loft(CHEST,"742438",[(1.068,.042,.016,-.13),(1.10,.105,.048,-.119),
            (1.145,.147,.077,-.082),(1.189,.144,.079,-.063),
            (1.218,.124,.062,-.068),(1.221,.09,.049,-.062),(1.182,.072,.043,-.048)],24,folds=.052)
        self.cord(CHEST,"983549",[(.124*sin(a),1.185-.051*cos(a),-.006+.104*cos(a))
            for a in np.linspace(.52,TAU-.52,23)],.024,9)
        self.cord(CHEST,"c9baa1",[(-.056,1.178,.056),(-.036,1.157,.081),
            (0,1.151,.085),(.036,1.157,.081),(.056,1.178,.056)],.0055)

    def cargo(self,side,thigh,knee):
        for color,sections in [
            ("9a7045",[(.492,.014,.042),(.503,.026,.059),(.58,.031,.063),(.603,.025,.057)]),
            ("c49a65",[(.571,.034,.061),(.577,.037,.066),(.605,.036,.062),(.61,.024,.057)])]:
            self.loft(thigh,color,[(y,w,d,.014,side*.141) for y,w,d in sections],14)
        self.oval(thigh,"6e4c33",vec(side*.178,.587,.013),(.003,.0075,.0075),8,5)
        self.loft(knee,"98744d",[(y,.066,.071,.001,side*.09) for y in (.109,.13)],16,folds=.026)

    def clothes(self):
        child=self.id<2
        shirt=["f6edda","8ab5cb","803951","cdb693","618d88","327574"][self.id]
        thread=["aa6224","283f57","d69476","746551","e6bf79","ddd8a2"][self.id]
        textile=[-1,1,-1,-1,-1,-1][self.id]
        def waist(p):
            if p[1]<.70 and self.id in (2,3,5):
                # Front and back pleats follow the shins without splitting the robe.
                t=min(1,max(0,.5+p[0]/.195))
                if p[1]<.39:
                    return blend(LK,RK,t)
                if p[1]<.57:
                    return blend(LT,RT,t)
                return blend(ROOT,LT if t<.5 else RT,(.71-p[1])/.21)
            return blend(ROOT,CHEST,(p[1]-.72)/.15)
        def fold(p,a,j,shade):
            if p[1]<.8:
                shade*=.84
            if child:
                p[1]+=.006*cos(3*a+.55*j)
                if j>=10 and abs(a)<.6: p[2]-=.008
            else:
                p[1]+=.005*cos(5*a+.32*j)
                p[0]*=1+.044*sin(6*a+.3*j)
                p[2]*=1+.058*cos(9*a+.38*j)
            return p,shade
        self.loft(CHEST,self.skin,[(1.107,.061,.053),(1.16,.056,.05),
            (1.194,.043,.045),(1.219,.044,.045,.005),(1.247,.046,.047,.002),(1.273,.044,.049,-.004),(1.293,.035,.034)])
        if child or self.id==4:
            self.loft(ROOT,"b78f5d" if self.id==0 else WHITE if child else "484b50",[(.64,.112,.07),(.667,.141,.097),
                (.711,.152,.106),(.78,.138,.09),(.791,.125,.078)],24,1 if self.id==1 else -1)
            hem=[(.699,.136,.092),(.704,.156,.108),(.725,.162,.111),
                 (.763,.153,.107),(.787,.144,.099),(.817,.151,.101)]
        else:
            hem=[(.151,.214,.164),(.159,.219,.169),(.223,.213,.16),
                 (.384,.187,.137),(.61,.174,.124),(.713,.172,.125),(.81,.158,.116)]
        self.loft(waist,shirt,hem+[(.877,.143,.101),(.92,.143,.106),
            (1.015,.16,.116),(1.073,.173,.116),(1.12,.189,.105),
            (1.145,.191,.09),(1.159,.158,.077),(1.18,.097,.063),
            (1.199,.055,.052),(1.196,.043,.042)],32,textile,.035,fold)
        if self.id==0:
            self.jacket(waist)
        elif child:
            # Contrast crew neck, folded collar and placket.
            self.panel(CHEST,"faf1d8",[(-.058,1.178,.081),(-.046,1.095,.13),
                (0,1.004,.128),(.05,1.095,.13),(.058,1.178,.081)])
            self.panel(CHEST,thread,[(-.127,1.018,.092),(-.113,.96,.098),(-.081,.941,.108),
                (-.050,.957,.115),(-.047,1.018,.116)])
            self.cord(CHEST,"f1c276",[(-.127,1.012,.094),(-.086,1.012,.109),(-.047,1.012,.12)],.002)
            for s in (-1,1):
                pts=[(s*.058,1.192,.039),(s*.106,1.151,.094),
                     (s*.076,1.102,.124),(s*.042,1.148,.111)]
                self.panel(CHEST,"d68b2d" if self.id==0 else "365370",pts[:: -s])
                self.cord(CHEST,thread,[pts[0],pts[3],(s*.041,1.101,.133),(0,1.006,.13)],.003)
            self.cord(CHEST,"bfa98b",[(-.05,1.186,.092),(-.028,1.17,.104),
                (0,1.164,.11),(.028,1.17,.104),(.05,1.186,.092)],.005)
            self.cord(CHEST,thread,[(0,1.006,.123),(0,.93,.113),(0,.857,.11),(0,.81,.108)],.003)
        else:
            self.loft(CHEST,thread,[(1.156,.072,.073),(1.19,.059,.054),(1.206,.048,.049)],20)
            for s in (-1,1):
                self.cord(CHEST,thread,[(s*.017,1.18,.066),(s*.017,1.11,.115),
                    (s*.017,.97,.122),(s*.017,.9,.113),(0,.876,.112)],.004)
            if self.id!=4:
                self.loft(waist,thread,[(.17,.226,.18),(.18,.226,.18)],28)
        for j in range(4 if self.id else 0):
            self.oval(CHEST,"dabc82",vec(.005,.831+.055*j,.113+.004*j),(.007,.007,.004),8,5)

        for side in (-1,1):
            shoulder,elbow,palm = (LA,LE,LH) if side<0 else (RA,RE,RH)
            thigh,knee,foot = (LT,LK,LF) if side<0 else (RT,RK,RF)
            # Interpolated joint weights keep sleeve and denim continuous in motion.
            def leg(p):
                if child and p[1]>.618:
                    return blend(thigh,ROOT,(p[1]-.618)/.127)
                if child:
                    # More room over the patella, softer compression behind it.
                    span=.132 if p[2]>.031 else .097
                    return blend(thigh,knee,.5+(.413-p[1])/span)
                return blend(thigh,knee,(.465-p[1])/.106)
            leg_rings=[(.086,.056,.061,0),(.10,.06,.064,0),(.12,.062,.065,0),
                (.145,.057,.056,0),(.18,.059,.058,.006),(.26,.068,.072,.008),
                (.33,.064,.069,.019),(.376,.061,.064,.028),(.405,.064 if child else .063,.071 if child else .066,.035),
                (.425,.066,.073,.032),(.45,.062,.073,.028),(.49,.068,.081,.018),
                (.58,.075,.086,.006),(.666,.078,.096,0),(.711,.076,.09,0),(.749,.067,.076,0)]
            self.loft(leg,"ba966b" if self.id==0 else WHITE if child else "484b50",
                [(y,w,d,z,side*(.092-y*.017)) for y,w,d,z in leg_rings if child or self.id==4 or y<=.26],
                16,1 if self.id==1 else -1,.054)
            if self.id==0: self.cargo(side,thigh,knee)
            x=side*.091
            upper="f1e6d2" if self.id==0 else "33464a" if self.id==1 else "4a3830"
            for color,sections in [("372e29",[(.0,.052,.113,.042),(.01,.057,.122,.046),(.02,.058,.124,.046)]),
                    ("fff6e4" if self.id==0 else "dfcaa6",[(.019,.058,.124,.046),(.034,.059,.124,.046),(.038,.056,.121,.046)]),
                    (upper,[(.036,.057,.122,.046),(.057,.056,.117,.044),
                        (.071,.055,.101,.028),(.082,.052,.077,.007),(.103,.056,.068,-.005),
                        (.122,.053,.058,-.005),(.124,.04,.044,-.005)])]:
                self.loft(foot,color,[(y,w*.92,d*.9,z*.91,x) for y,w,d,z in sections],16)
            for j in range(3):
                self.cord(foot,"774636" if self.id==0 else "efd7a9",[(x+a*.034,.093-.008*j-abs(a)*.012,.066+.016*j-abs(a)*.01)
                    for a in (-1,0,1)],.003,5)
            def arm(p):
                if child and p[1]>1.07:
                    # Sew the inner cap to the collar, let the outside follow the arm.
                    inner=min(1,max(0,(.217-abs(p[0]))/.085))
                    return blend(shoulder,CHEST,inner*(p[1]-1.07)/.095)
                if child and p[1]<.77:
                    return blend(elbow,palm,(.77-p[1])/.075)
                return blend(shoulder,elbow,(.97-p[1])/.086)
            arm_rings=[(.705,.025,.026,.044,.217),(.726,.027,.03,.037,.215),
                (.754,.029,.032,.028,.214),(.845,.041,.043,-.009,.211),
                (.895,.044,.045,-.021,.208),(.924,.041,.042,-.025,.205),
                (.961,.041,.044,-.021,.201),(.996,.044,.043,-.015,.199)]
            self.loft(arm,self.skin,[(y,w,d,z,side*x) for y,w,d,z,x in arm_rings],14)
            cuff=[(.74,.039,.04,.032,.215),(.754,.041,.042,.031,.215),
                  (.779,.047,.046,.025,.214),(.852,.056,.055,-.009,.212),
                  (.919,.054,.055,-.025,.205)] if not child else []
            if self.id==0:
                cuff=[(.765,.044,.045,.025,.215),(.802,.047,.047,.012,.213),
                      (.814,.054,.057,.008,.213),(.831,.058,.058,-.003,.212),
                      (.849,.056,.054,-.01,.211),(.907,.058,.06,-.021,.206),(.93,.057,.058,-.024,.205)]
            self.loft(arm,"8d2e42" if self.id==0 else shirt,[(y,w,d,z,side*x) for y,w,d,z,x in cuff+[
                (.956,.052,.053,-.018,.202),(.97,.059,.06,-.016,.2),
                (1.003,.057,.058,-.015,.197),(1.065,.054,.061,-.01,.188),
                (1.109,.06,.069,0,.177),(1.147,.064,.066,0,.166),
                (1.166,.053,.052,0,.159),(1.174,.032,.035,0,.151),
                (1.175,.0002 if self.id==0 else .004,.0002 if self.id==0 else .009,0,.149)]],16,textile,.035)
            if self.id==0:
                self.loft(arm,"682335",[(y,w,d,z,side*x) for y,w,d,z,x in cuff[:3]])
                for sign in (-1,1):
                    self.cord(foot,"784730",[(x+sign*.047,.055,-.02),
                        (x+sign*.052,.058,.022),(x+sign*.049,.052,.061),
                        (x+sign*.042,.056,.094)],.007,6)
                self.loft(foot,"674131",[(.035,.056,.114,.042,x),(.046,.056,.113,.042,x),
                    (.051,.055,.112,.042,x)],20)
                self.loft(foot,"77422f",[(.084,.055,.073,.007,x),(.103,.055,.064,-.004,x),
                    (.108,.054,.062,-.005,x)],16)
            else:
                self.loft(shoulder,thread,[(.955,.058,.059,-.018,side*.202),
                    (.962,.061,.063,-.017,side*.202),(.97,.06,.061,-.016,side*.201)])
            if self.id==0 and side==-1:
                self.loft(elbow,"254847",[(.745,.032,.035,.031,-.215),(.768,.034,.038,.023,-.214)])
                self.oval(elbow,"e2b269",vec(-.244,.757,.027),(.007,.019,.019))
            if self.id==0 and side>0:
                # Semi-closed right hand. Grip runs along +Z, between thumb and fingers.
                self.oval(palm,self.skin,vec(.216,.695,.048),(.023,.043,.039),14,9)
                for j in range(4):
                    z=.021+j*.018
                    y=.646+(.006,.002,.001,.004)[j]
                    self.cord(palm,self.skin,[(.221,.68,z),(.218,y+.011,z+.002),
                        (.201,y,z+.004),(.177,y+.002,z+.005),(.161,y+.015,z+.005),
                        (.162,y+.026,z+.004),(.168,y+.029,z+.003)],[.011,.010,.009,.009,.008,.006,.003],8)
                self.cord(palm,self.skin,[(.214,.708,.064),(.193,.698,.077),
                    (.171,.692,.073),(.158,.68,.060),(.159,.67,.054)],[.015,.014,.012,.01,.005],9)
                continue
            if self.id==0:
                self.loft(palm,self.skin,[(.65,.014,.033,.053,-.213),(.664,.019,.039,.05,-.215),
                    (.694,.024,.038,.046,-.217),(.716,.023,.03,.042,-.217),(.728,.021,.027,.038,-.216)],14)
            else:
                self.loft(palm,self.skin,[(.648,.013,.031,.054,side*.214),(.66,.021,.037,.051,side*.216),
                    (.689,.024,.039,.047,side*.217),(.716,.023,.032,.042,side*.217),(.73,.02,.028,.038,side*.216)],14)
                if self.id<4:
                    self.loft(shoulder,thread,[(.94,.053,.055,-.018,side*.202),
                        (.946,.056,.057,-.018,side*.202),(.949,.056,.057,-.018,side*.202)],14)
            for j in range(4):
                z=.023+j*.016
                length=([.043,.052,.057,.051] if self.id==0 else [.043,.054,.059,.053])[j]
                self.cord(palm,self.skin,[(side*.219,.677,z),(side*.218,.652,z+.005),
                    (side*.208,.665-length,z+.012),(side*.198,.664-length,z+.014),
                    (side*.195,.67-length,z+.015)], [.010,.009,.008,.007,.003],7)
            self.cord(palm,self.skin,[(side*.212,.705,.065),(side*.201,.687,.082),
                (side*.19,.666,.086),(side*.187,.659,.085)],[.015,.014,.01,.003])
        if self.id==0:
            self.rucksack()


    def rucksack(self):
        for s in (-1,1):
            path=[(.119,.836,.001),(.123,.872,.077),(.112,.93,.095),(.107,.975,.103),
                  (.108,1.06,.116),(.114,1.126,.114),(.114,1.172,.080),
                  (.112,1.201,.022),(.112,1.208,-.047),(.108,1.194,-.094),(.092,1.125,-.131),(.084,1.067,-.167)]
            strap=[(s*x,y,z) for x,y,z in path]
            self.cord(CHEST,"594438",strap,.021)
            self.cord(CHEST,"ae8754",[(x+s*.011,y+.007,z+.014) for x,y,z in strap],.005)
            self.oval(CHEST,"c09d66",vec(s*.107,.971,.12),(.023,.014,.008))
        def squared(p,a,j,shade):
            p[0]*=1+.3*cos(a)**2
            p[2]=-0.155+(p[2]+.155)*(1+.25*sin(a)**2)
            return p,shade
        self.loft(CHEST,WHITE,[(.782,.001,.001,-.155),(.787,.103,.048,-.155),
            (.81,.135,.074,-.155),(.851,.141,.081,-.155),(.998,.136,.071,-.155),
            (1.083,.121,.067,-.155),(1.117,.109,.048,-.155),
            (1.135,.09,.041,-.155),(1.137,.001,.001,-.155)],24,2,.018,squared)
        self.loft(CHEST,"945932",[(.991,.126,.078,-.164),(.998,.145,.085,-.164),
            (1.04,.145,.086,-.164),(1.098,.136,.076,-.164),(1.129,.107,.051,-.164),
            (1.139,.058,.028,-.164),(1.14,.002,.002,-.164)],24,deform=squared)
        self.loft(CHEST,WHITE,[(.821,.055,.014,-.221),(.838,.102,.038,-.221),
            (.938,.107,.038,-.221),(.957,.099,.036,-.221),(.962,.068,.01,-.221)],20,2)
        for s in (-1,1):
            self.cord(CHEST,"523523",[(s*.076,1.122,-.207),(s*.076,1.076,-.247),
                (s*.076,.997,-.25),(s*.076,.929,-.258),(s*.076,.889,-.253)],.012)
            self.oval(CHEST,"d9ab5e",vec(s*.076,.967,-.264),(.017,.019,.007))
        self.cord(CHEST,"523523",[(-.048,1.125,-.161),(-.032,1.159,-.16),
            (0,1.164,-.16),(.032,1.159,-.16),(.048,1.125,-.161)],.009)
        # Piped outer pocket and a short cloth zipper pull.
        self.cord(CHEST,"ddb36c",[(-.095,.876,-.247),(-.088,.925,-.254),
            (-.068,.944,-.255),(.068,.944,-.255),(.088,.925,-.254),(.095,.876,-.247)],.0035)
        self.cord(CHEST,"3c716a",[(.038,.944,-.255),(.042,.915,-.266),(.052,.909,-.267)],.006)
        self.oval(CHEST,"e9bc68",vec(0,1.048,-.252),(.031,.031,.004))
        self.oval(CHEST,"285549",vec(0,1.048,-.256),(.026,.026,.004))
        self.oval(CHEST,"c3dd92",vec(0,1.048,-.26),(.009,.019,.004),tilt=-.6)


if __name__ == "__main__":
    import argparse
    names=["Hamza","Omar","Grandma","Grandpa","Vendor","Walker"]
    parser=argparse.ArgumentParser()
    parser.add_argument("--only",choices=names)
    args=parser.parse_args()
    for who,name in enumerate(names):
        if args.only and name!=args.only:
            continue
        model=Model(who)
        model.portrait()
        model.clothes()
        model.save(OUT/(name+".bytes"))


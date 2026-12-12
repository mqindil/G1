"""Author the four original Maadi meshes in metres, facing +Z.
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
SKINS = ["ba744d", "995737", "ae6b48", "ac6844"]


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
        self.head_scale = [1,.99,.89,.86][who]
        self.chin = [1.205,1.208,1.22,1.221][who]
        self.joints = [vec(0,.71),vec(0,.796),vec(0,self.chin+.032,-.009)]
        for s in (-1,1):
            self.joints.extend([vec(s*.168,1.155),vec(s*.205,.925,-.025),vec(s*.215,.726,.037)])
        for s in (-1,1):
            self.joints.extend([vec(s*.085,.713),vec(s*.087,.413,.035),vec(s*.091,.091)])
        self.is_head = False

    def vertex(self, p, bone, color, uv=(0,0,0)):
        if self.is_head:
            p = vec(0,self.chin,.008) + p*self.head_scale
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
        assert len(pos)<65536
        with gzip.GzipFile(str(path),"wb",mtime=0) as out:
            out.write(struct.pack("<4sHHI",b"OGS1",len(self.joints),len(pos),faces.size))
            out.write(np.asarray(self.joints,"<f4").tobytes())
            for i,(p,bone,col,(u,v,kind)) in enumerate(self.vertices):
                out.write(struct.pack("<3h3bHH7B",*np.rint(p*16000).astype(int),
                    *np.rint(normals[i]*127).astype(int),round(u*65535),round(v*65535),
                    *np.rint(col).astype(int),kind,*bone))
            out.write(faces.astype("<u2").tobytes())
        print(path,len(pos),len(faces),path.stat().st_size)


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
        if not child:
            profile[2:7,1] *= 1.065
            profile[:,3] *= 1.045
        shape = PchipInterpolator(profile[:,0],profile[:,1:])
        def skull(a,y):
            w,back,front = shape(y)
            x = w*sin(a)
            z = (front+back)/2+(front-back)*cos(a)/2
            return x,z
        def face(j,u,a):
            a -= pi
            y = .226*(j/48)**1.18
            x,z = skull(a,y)
            front = max(0,cos(a))
            k = abs(x)
            def bump(cx,cy,sx,sy):
                return exp(-((k-cx)/sx)**2-((y-cy)/sy)**2)
            nose = .016 if child else .021
            relief = (.009*bump(0,.087,.009,.029)+nose*bump(0,.071,.012,.010)
                      +.007*bump(.013,.069,.007,.007)-.003*bump(.009,.064,.004,.0025)
                      -.006*bump(.032,.103,.023,.012)+.004*bump(.032,.103,.012,.007)
                      +.005*bump(.034,.122,.027,.008)+.007*bump(.045,.081,.022,.018)
                      +.0035*bump(0,.044,.023,.004)+.003*bump(0,.035,.019,.004)
                      -.002*bump(.029,.044,.006,.006)+.004*bump(0,.016,.022,.01))
            z += front*(relief+.015*sin(a)**2)
            # Fade to matching plain skin before the temples and under the chin.
            fade = min(1,max(0,(front-.43)/.27),max(0,(.17-y)/.033),y/.009)
            if self.id>=2:
                fade = min(fade,max(0,(.065-k)/.013))
            tu = np.clip(.5-x/.137,.008,.992)
            tv = np.clip((y-.006)/.14,.01,.99)
            uv = atlas(4+self.id,tu,tv)
            self.vertex(vec(x,y,z),HEAD,dye(self.skin),(*uv[:2],2+round(253*fade)))
        self.grid(49,72,face)
        for s in (-1,1):
            self.oval(HEAD,self.skin,vec(s*.082,.091,-.009),(.013,.023,.012),12,9,-s*.19)
            self.oval(HEAD,dye(self.skin,.79),vec(s*.087,.092,-.001),(.006,.014,.006))
            self.oval(HEAD,self.skin,vec(s*.086,.085,.003),(.004,.007,.004))
        scarf = self.id==2
        hair = ["33221c","221a1b","853952","c9bba4"][self.id]
        def edge(a):
            if scarf:
                return -.035+.201*max(0,cos(a))**2
            return .141+.018*cos(a) if self.id==3 else .101+.051*cos(a)+.009*sin(a*3+.4)
        def hairline(j,u,a):
            a -= pi
            f=j/15
            lo=edge(a)
            y = lo+(.226-lo)*sin(f*pi/2)
            x,z=skull(a,max(.094 if scarf else .04,y))
            wave=.003*sin(11*a+f*4)+.002*cos(17*a-f*7)
            thick = (.022 if scarf else .007 if child else .012)+(wave if self.id!=3 else .001*cos(30*a))
            if scarf and y<.1:
                thick+=.025*(.1-y)/.14
            p=vec(x+sin(a)*thick*cos(f*pi/2), y+thick*(f+.12),
                  z+cos(a)*thick*cos(f*pi/2)+.018*max(0,cos(a))*sin(a)**2)
            if scarf and y<.094:
                p[2]-=.04*(.094-y)/.13
            if child:
                tint=dye(WHITE,.78+.17*f)
                self.vertex(p,HEAD,tint,atlas(3,u,f))
            else:
                self.vertex(p,HEAD,dye(hair,.88+.10*cos(14*a+f*2)+.05*sin(22*a)))
        self.grid(16,57,hairline,False)
        if child:
            # Overlapping tapered, swept locks. Shorter sides follow the jawline.
            for i in range(139 if self.id==0 else 98):
                a=i*2.39996
                h=(i+.1)/140 if self.id==0 else (i+.1)/99
                lo=edge(a)
                y=lo+(.223-lo)*h
                x,z=skull(a,y)
                normal=unit(vec(sin(a),max(0,y-.152)*17,cos(a)))
                tangent=unit(vec(cos(a),self.rng.uniform(-.75,.74),-sin(a)))
                up=unit(np.cross(normal,tangent))
                center=vec(x,y,z)+normal*.006
                r=(.010+.006*h)*self.rng.uniform(.66,1.36)*(1 if self.id==0 else .82)
                light=self.rng.uniform(.72,1.18)
                def lock(j,u,b):
                    t=(j/5-.5)*pi
                    p=center+r*(tangent*(1.26*sin(t))+up*(cos(t)*sin(b)+.38*sin(t*2))+
                                normal*(cos(t)*cos(b)+.44*cos(t*2)))
                    self.vertex(p,HEAD,dye(WHITE,light),atlas(3,u,j/5))
                self.grid(6,8,lock,flip=True)
        if self.id==3:
            # Knit edge of a light cotton taqiyah.
            def braid(j,u,a):
                y=edge(a)+.014*j/3
                x,z=skull(a,max(.04,y))
                r=.016+.0015*sin(40*a)
                col="f5ebd5" if j%3 else "b89866"
                self.vertex(vec(x+sin(a)*r,y,z+cos(a)*r+.018*max(0,cos(a))*sin(a)**2),HEAD,dye(col))
            self.grid(4,96,braid)
        if scarf:
            self.loft(HEAD,"94415e",[(-.133,.123,.116,.012),(-.102,.158,.112,.009),(-.075,.158,.115,.006),
                (-.058,.135,.098,.007),(-.043,.119,.106,.016),(-.035,.112,.098,.013),
                (-.017,.089,.084,.012),(-.008,.072,.078,.008)],32,folds=.056)
            self.loft(HEAD,"db997b",[(-.060,.14,.100,.009),(-.055,.14,.101,.01)],32)
        self.is_head=False


    def clothes(self):
        child=self.id<2
        shirt=[WHITE,"809cba","783652","b29b77"][self.id]
        thread=["aa6224","283f57","d69476","746551"][self.id]
        textile=[0,1,-1,-1][self.id]
        def waist(p):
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
        self.loft(CHEST,self.skin,[(1.107,.061,.053),(1.16,.055,.05),
            (1.194,.043,.045),(1.219,.044,.045,.005),(1.247,.046,.047,.002),(1.273,.044,.049,-.004),(1.293,.035,.034)])
        if child:
            self.loft(ROOT,WHITE,[(.64,.112,.07),(.667,.141,.097),
                (.711,.152,.106),(.78,.138,.09),(.791,.125,.078)],24,1)
            hem=[(.699,.136,.092),(.704,.156,.108),(.725,.162,.111),
                 (.763,.153,.107),(.787,.144,.099),(.817,.151,.101)]
        else:
            hem=[(.151,.196,.148),(.159,.205,.15),(.223,.201,.141),
                 (.384,.187,.137),(.61,.174,.124),(.713,.172,.125),(.81,.158,.116)]
        self.loft(waist,shirt,hem+[(.877,.146,.105),(.92,.147,.107),
            (1.015,.16,.116),(1.073,.173,.116),(1.12,.189,.105),
            (1.151,.194,.09),(1.169,.175,.077),(1.182,.105,.063),
            (1.199,.055,.052),(1.196,.043,.042)],32,textile,.035,fold)
        if child:
            # Contrast crew neck, folded collar and placket.
            self.panel(CHEST,"faf1d8",[(-.059,1.184,.087),(-.046,1.095,.13),
                (0,1.004,.128),(.05,1.095,.13),(.059,1.184,.087)])
            self.panel(CHEST,thread,[(-.127,1.018,.092),(-.113,.96,.098),(-.081,.941,.108),
                (-.050,.957,.115),(-.047,1.018,.116)])
            self.cord(CHEST,"f1c276",[(-.127,1.012,.094),(-.086,1.012,.109),(-.047,1.012,.12)],.002)
            for s in (-1,1):
                pts=[(s*.058,1.207,.025),(s*.112,1.16,.092),
                     (s*.082,1.098,.123),(s*.039,1.148,.111)]
                self.panel(CHEST,"d68b2d" if self.id==0 else "365370",pts[:: -s])
                self.cord(CHEST,thread,[pts[0],pts[3],(s*.037,1.101,.133),(0,1.006,.13)],.003)
            self.cord(CHEST,"bfa98b",[(-.05,1.186,.092),(-.028,1.17,.104),
                (0,1.164,.11),(.028,1.17,.104),(.05,1.186,.092)],.005)
            self.cord(CHEST,thread,[(0,1.006,.123),(0,.93,.113),(0,.857,.11),(0,.81,.108)],.003)
        else:
            self.loft(CHEST,thread,[(1.156,.072,.073),(1.19,.059,.054),(1.206,.048,.049)],20)
            for s in (-1,1):
                self.cord(CHEST,thread,[(s*.017,1.18,.066),(s*.017,1.11,.115),
                    (s*.017,.97,.122),(s*.017,.9,.113),(0,.876,.112)],.004)
            self.loft(ROOT,thread,[(.17,.208,.152),(.18,.208,.152)],28)
        for j in range(4):
            self.oval(CHEST,"dabc82",vec(.005,.831+.055*j,.113+.004*j),(.007,.007,.004),8,5)

        for side in (-1,1):
            shoulder,elbow,palm = (LA,LE,LH) if side<0 else (RA,RE,RH)
            thigh,knee,foot = (LT,LK,LF) if side<0 else (RT,RK,RF)
            # Interpolated joint weights keep sleeve and denim continuous in motion.
            def leg(p):
                return blend(thigh,knee,(.465-p[1])/.106)
            leg_rings=[(.086,.056,.061,0),(.10,.06,.064,0),(.12,.062,.065,0),
                (.145,.057,.056,0),(.18,.059,.058,.006),(.26,.068,.072,.008),
                (.33,.064,.069,.019),(.376,.061,.064,.028),(.405,.063,.066,.035),
                (.425,.066,.073,.032),(.45,.062,.073,.028),(.49,.068,.081,.018),
                (.58,.075,.086,.006),(.666,.078,.096,0),(.711,.076,.09,0),(.749,.067,.076,0)]
            self.loft(leg,WHITE if child else "60534b",
                [(y,w,d,z,side*(.092-y*.017)) for y,w,d,z in leg_rings],
                16,1 if child else -1,.054)
            x=side*.091
            upper="784729" if self.id==0 else "33464a" if self.id==1 else "4a3830"
            for color,sections in [("372e29",[(.0,.052,.113,.042),(.01,.057,.122,.046),(.02,.058,.124,.046)]),
                    ("dfcaa6",[(.019,.058,.124,.046),(.034,.059,.124,.046),(.038,.056,.121,.046)]),
                    (upper,[(.036,.057,.122,.046),(.057,.056,.117,.044),
                        (.071,.055,.101,.028),(.082,.052,.077,.007),(.103,.056,.068,-.005),
                        (.122,.053,.058,-.005),(.124,.04,.044,-.005)])]:
                self.loft(foot,color,[(y,w,d,z,x) for y,w,d,z in sections],16)
            for j in range(3):
                self.cord(foot,"efd7a9",[(x+a*.034,.093-.008*j-abs(a)*.012,.066+.016*j-abs(a)*.01)
                    for a in (-1,0,1)],.003,5)
            def arm(p):
                return blend(shoulder,elbow,(.97-p[1])/.086)
            arm_rings=[(.705,.025,.026,.044,.217),(.726,.027,.03,.037,.215),
                (.754,.029,.032,.028,.214),(.845,.041,.043,-.009,.211),
                (.895,.044,.045,-.021,.208),(.924,.041,.042,-.025,.205),
                (.961,.041,.044,-.021,.201),(.996,.044,.043,-.015,.199)]
            self.loft(arm,self.skin,[(y,w,d,z,side*x) for y,w,d,z,x in arm_rings],14)
            cuff=[(.74,.039,.04,.032,.215),(.754,.041,.042,.031,.215),
                  (.779,.047,.046,.025,.214),(.852,.056,.055,-.009,.212),
                  (.919,.054,.055,-.025,.205)] if not child else []
            self.loft(arm,shirt,[(y,w,d,z,side*x) for y,w,d,z,x in cuff+[
                (.956,.052,.053,-.018,.202),(.97,.059,.06,-.016,.2),
                (1.003,.057,.058,-.015,.197),(1.065,.054,.061,-.01,.188),
                (1.109,.06,.069,0,.177),(1.147,.064,.066,0,.166),
                (1.166,.053,.052,0,.159),(1.174,.032,.035,0,.151),
                (1.175,.004,.009,0,.149)]],16,textile,.035)
            self.loft(shoulder,thread,[(.955,.058,.059,-.018,side*.202),
                (.962,.061,.063,-.017,side*.202),(.97,.06,.061,-.016,side*.201)])
            if self.id==0 and side==-1:
                self.loft(elbow,"254847",[(.745,.032,.035,.031,-.215),(.768,.034,.038,.023,-.214)])
                self.oval(elbow,"e2b269",vec(-.244,.757,.027),(.007,.019,.019))
            self.oval(palm,self.skin,vec(side*.217,.692,.047),(.025,.053,.038))
            for j in range(4):
                z=.023+j*.016
                length=[.043,.054,.059,.053][j]
                self.cord(palm,self.skin,[(side*.219,.677,z),(side*.218,.652,z+.005),
                    (side*.208,.665-length,z+.012),(side*.198,.664-length,z+.014),
                    (side*.195,.67-length,z+.015)], [.010,.009,.008,.007,.003],7)
            self.cord(palm,self.skin,[(side*.212,.705,.065),(side*.201,.687,.082),
                (side*.19,.666,.086),(side*.187,.659,.085)],[.015,.014,.01,.003])
        if self.id==0:
            self.rucksack()


    def rucksack(self):
        for s in (-1,1):
            path=[(.119,.836,.001),(.123,.872,.066),(.112,.93,.085),(.107,.975,.093),
                  (.108,1.06,.097),(.117,1.126,.077),(.125,1.164,.052),
                  (.122,1.181,.014),(.116,1.174,-.041),(.092,1.125,-.131),(.084,1.067,-.167)]
            strap=[(s*x,y,z) for x,y,z in path]
            self.cord(CHEST,"594438",strap,.021)
            self.cord(CHEST,"ae8754",[(x+s*.011,y+.007,z+.014) for x,y,z in strap],.005)
            self.oval(CHEST,"c09d66",vec(s*.107,.971,.102),(.023,.014,.008))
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
        self.oval(CHEST,"e9bc68",vec(0,1.048,-.252),(.031,.031,.004))
        self.oval(CHEST,"285549",vec(0,1.048,-.256),(.026,.026,.004))
        self.oval(CHEST,"c3dd92",vec(0,1.048,-.26),(.009,.019,.004),tilt=-.6)


if __name__ == "__main__":
    for who,name in enumerate(["Hamza","Omar","Grandma","Grandpa"]):
        model=Model(who)
        model.portrait()
        model.clothes()
        model.save(OUT/(name+".bytes"))


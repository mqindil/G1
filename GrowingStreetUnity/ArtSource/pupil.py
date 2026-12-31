"""Run from GrowingStreetUnity. Hand-authored sections, fixed OGS1 bind pose.
Requires family.py, numpy, scipy and Inkscape. Units in metres before rig fit."""
from family import *
import subprocess, tempfile

def portraits(kin=False):
    svg = """<svg xmlns="http://www.w3.org/2000/svg" width="512" height="512">
    <defs>
    <radialGradient id="nose"><stop stop-color="#ffce8f"/><stop offset="1" stop-color="#f5b171" stop-opacity="0"/></radialGradient>
    <radialGradient id="shade"><stop stop-color="#b76439"/><stop offset="1" stop-color="#cb7744" stop-opacity="0"/></radialGradient>
    <radialGradient id="blush"><stop stop-color="#df7351"/><stop offset="1" stop-color="#de9766" stop-opacity="0"/></radialGradient>
    <linearGradient id="iris" x2="0" y2="1"><stop stop-color="#281416"/><stop offset=".6" stop-color="#673524"/><stop offset="1" stop-color="#b7682f"/></linearGradient>
    <linearGradient id="tea" x2="0" y2="1"><stop stop-color="#b76a46"/><stop offset=".32" stop-color="#e09a64"/><stop offset=".78" stop-color="#e49e6c"/><stop offset="1" stop-color="#c47d53"/></linearGradient>
    </defs>"""
    for mood in range(4):
        start=len(svg)
        role=mood
        if kin: mood=int(role==1)
        svg+=f'<g transform="translate({256*(role%2)} {256*(role//2)})"><path fill="url(#tea)" d="M0 0H256V256H0Z"/>'
        svg+="""<ellipse cx="128" cy="141" rx="38" ry="18" fill="url(#shade)"/>
        <ellipse cx="128" cy="127" rx="19" ry="27" fill="url(#nose)"/>
        <ellipse cx="128" cy="106" rx="11" ry="21" fill="url(#nose)" opacity=".64"/>
        <path d="M117 145 q11 6 22 -1 q-9 10 -22 1" fill="#bc7046"/>
        <ellipse cx="124" cy="127" rx="6" ry="4" fill="#ffd195" opacity=".79"/>"""
        for side in (0,1):
            lift=[0,-3,6 if side else -7,-5][mood]
            svg+=f"""<g transform="translate({256*side} 0) scale({1-2*side} 1)">
            <ellipse cx="54" cy="133" rx="49" ry="35" opacity=".75" fill="url(#blush)"/>
            <ellipse cx="65" cy="65" rx="55" ry="38" fill="url(#shade)" opacity=".82"/>
            <ellipse cx="106" cy="113" rx="12" ry="32" fill="url(#shade)" opacity=".55"/>
            <path d="M23 47 Q49 12 98 {34+lift} Q110 {45+lift} 94 {47+lift} Q51 31 23 47" fill="#42241b"/>
            <path d="M26 68 Q58 40 93 66 Q61 48 26 68" fill="#b16841"/>
            <g transform="translate(0 {7 if mood==1 else 0})">
            <path d="M30 81 Q51 45 91 71 Q102 83 94 91 Q55 110 30 81" fill="#a55938"/>
            <path d="M32 81 Q54 45 92 76 L95 88 Q55 105 32 81" fill="#fff2db"/>
            <circle cx="66" cy="78" r="20" fill="url(#iris)" stroke="#39201a" stroke-width="3"/>
            <circle cx="66" cy="76" r="13" fill="#23161a"/>
            <circle cx="{59+14*side}" cy="70" r="5.4" fill="#fff7dc"/><circle cx="73" cy="87" r="2.2" fill="#f7d6ac"/>
            <path d="M25 76 Q54 40 88 67 L98 84 Q63 44 32 84" fill="#301a17"/>
            </g>
            <path d="M107 144q6 -8 15 1q-6 4 -15 -1" fill="#9f5136"/>
            <path d="M38 123l4 -2m14 9l2 -2m14 4l3 -2" stroke="#b96c48" stroke-width="3" stroke-linecap="round"/>
            </g>"""
        path=['M78 177Q129 203 178 177Q128 215 78 177','M73 171Q128 198 183 171 Q128 242 73 171','M97 186Q126 175 159 180Q127 199 97 186','M90 194Q128 162 166 194Q128 178 90 194'][mood]
        svg+=f'<path d="{path}" fill="#6d3024"/><path d="M110 202Q128 207 146 202 Q130 214 110 202" fill="#eeae7a"/>'
        if mood==1: svg+='<path d="M86 180Q128 194 170 180 Q128 210 86 180" fill="#fff2d6"/>'
        if kin and role>=2:
            for side in range(2):
                svg+=f'''<g transform="translate({side*256} 0) scale({1-2*side} 1)">
                <path fill="#975236" opacity=".66" d="M31 98q29 24 57 2q-30 27-57-2 M28 86l-14 8 17-5 M84 152q-21 12-17 44q-9-30 17-44 M54 20Q76 6 107 18Q76 10 54 20"/>
                <path fill="#ffce98" opacity=".65" d="M37 106Q61 126 91 103Q63 129 37 106"/>
                </g>'''
            if role==3:
                svg=svg[:start]+svg[start:].replace('#42241b','#786059').replace('#e09a64','#ba7244')
                svg+='<path fill="#924f31" opacity=".36" d="M0 0H256V256H0Z"/>'
        svg+='</g>'
    with tempfile.TemporaryDirectory() as td:
        path=Path(td)/'face.svg'
        path.write_text(svg+'</svg>')
        subprocess.run(['inkscape',str(path),'--export-filename='+str(OUT/('Kin.png' if kin else 'Pupil.png'))],check=True)

class Pupil(Model):
    def __init__(self,g,far):
        super().__init__(0)
        self.g=g
        self.far=far
        self.skin="db9463"
        self.chin=1.5625*(1-1/(5,5.7,6.5)[g])
        self.head_scale=(1.31,1.15,1.01)[g]
        self.width=(.96,.974,.998)[g]
        self.draw_head()
        self.uniform()
        # Raise the seam into the new neck, preserving the wrist and tool bind.
        for p,b,*_ in self.vertices:
            if b[0]!=HEAD:
                t=np.clip((p[1]-.91)/.25,0,1)
                p[1]+=(.039,.076,.105)[g]*t*t*(3-2*t)

    def draw_head(self,sides=None):
        self.is_head=True
        rows=[(0,.01,.048,.069),(.006,.033,.035,.076),(.017,.053,.007,.08),
              (.033,.065,-.034,.082),(.05,.075,-.068,.082),(.07,.081,-.093,.082),
              (.08,.083,-.102,.081),(.093,.084,-.106,.08),(.105,.085,-.11,.079),
              (.123,.086,-.112,.081),(.142,.086,-.109,.081),(.158,.084,-.104,.076),
              (.18,.078,-.091,.064),(.206,.055,-.072,.044),(.221,.002,-.016,-.011)]
        def section(j,u,a):
            y,w,back,front=rows[j]
            a-=pi
            x=w*sin(a)
            z=(front+back+(front-back)*cos(a))/2
            def relief(cx,cy,wx,wy): return exp(-((abs(x)-cx)/wx)**2-((y-cy)/wy)**2)
            z+=max(cos(a),0)*(.02*sin(a)**2+.017*relief(0,.073,.012,.014)+.009*relief(0,.086,.011,.032)+.008*relief(.047,.076,.026,.023)-.004*relief(.032,.103,.021,.012)+.004*relief(.024,.044,.028,.012))
            mask=np.clip((cos(a)-.53)*6,0,1)*np.clip((.075-abs(x))*50,0,1)*min(1,y*60)
            self.vertex(vec(x,y,z),HEAD,dye(self.skin,.91+.09*cos(a)),(np.clip(.5-x/.136,.005,.995)/2,.5+np.clip((y-.006)/.142,.006,.994)/2,2+round(253*mask)))
        self.grid(len(rows),sides or (20 if self.far else 40),section)
        for s in (-1,1):
            self.oval(HEAD,self.skin,vec(.085*s,.085,-.005),(.019,.03,.013),7,5)
            self.oval(HEAD,"bc6744",vec(.089*s,.085,.004),(.011,.019,.006),6,4)
        self.hair()
        self.is_head=False

    def hair(self):
        # 0.958 linear radius gives 88% of the former curl volume.
        self.oval(HEAD,"301f1b",vec(0,.166,-.038),(.095,.071,.094),12,6)
        # Layer swept tufts across the brow, temples, crown and nape.
        for band,(y,rad,count) in enumerate([(.14,.085,16),(.185,.075,13),(.214,.043,8)]):
            for k in range(count):
                a=TAU*(k+.28*band)/count
                h=y+(.026*cos(a) if band==0 else 0)+self.rng.uniform(-.011,.009)
                c=vec(rad*sin(a),h,-.018+rad*1.14*cos(a))
                shade=("39261e","44291e","37211c","543426")[(k+band)%4]
                self.oval(HEAD,shade,c,(.0297,.0307,.0307),4 if self.far else 6,4 if self.far else 5,tilt=.71)
        if not self.far:
            # S-shaped crescents of reflected amber on the visible curls.
            for k in range(9):
                a=(k-4)*.36
                c=vec(.09*sin(a),.174+.009*cos(4*k),.095*cos(a)-.007)
                self.cord(HEAD,"724934",[c+vec(.014*sin(f),.018*cos(f),.004*cos(f)) for f in (-1.7,-.6,.39,1.32)],[.0004,.003,.002,.0003],4)

    def uniform(self):
        g=self.g
        tee=('f2c14e','5b7a4b','fff6e5')[g]
        outer=(tee,'c9b996','ede3d0')[g]
        trouser=('3c668c','b49a73','ab885f')[g]
        n=7 if self.far else 14
        self.loft(CHEST,self.skin,[(1.10,.06,.056),(1.14,.049,.05),(1.253,.047,.047)],n)
        def body(p): return blend(ROOT,CHEST,(p[1]-.71)/.15)
        self.loft(ROOT,trouser,[(.62,.122,.077),(.69,.15,.103),(.776,.14,.098)],n)
        self.loft(body,tee,[(.695,.156,.116),(.71,.165,.12),(.74,.163,.116),(.783,.15,.104),(.827,.154,.108),(.894,.15,.11),(1.025,.167,.117),(1.084,.18,.108),(1.125,.185,.091),(1.145,.13,.079),(1.159,.065,.058),(1.156,.045,.046)],n,folds=.024)
        self.loft(CHEST,('dc9632','375435','ddcdb4')[g],[(1.144,.081,.071),(1.154,.073,.062),(1.16,.05,.052)],n)
        for s,arm,elbow,wrist,hip,knee,foot in [(-1,LA,LE,LH,LT,LK,LF),(1,RA,RE,RH,RT,RK,RF)]:
            def limb(joint,col,rows):
                self.loft(joint,col,[(y,r,d,z,s*x) for y,r,d,z,x in rows],n,folds=.024)
            limb(lambda p:blend(elbow,arm,(p[1]-.88)/.10),self.skin,[(.704,.021,.028,.04,.218),(.74,.026,.03,.032,.215),(.794,.035,.039,.016,.212),(.844,.042,.045,-.007,.209),(.895,.041,.043,-.017,.207),(.94,.039,.042,-.018,.205),(1.04,.045,.05,0,.19)])
            hem=(.971,.957,.884)[g]
            limb(lambda p:blend(elbow,arm,(p[1]-.88)/.10),tee if g<2 else outer,[(hem,.052,.059,-.015,.203),(hem+.014,.061,.064,-.015,.203),(hem+.03,.057,.061,-.015,.202),(1.063,.058,.068,0,.188),(1.103,.064,.069,0,.175),(1.137,.055,.054,0,.156),(1.153,.009,.009,0,.135)])
            if g==2: limb(elbow,'d7be96',[(.875,.056,.06,-.014,.206),(.886,.063,.066,-.014,.207),(.923,.062,.067,-.015,.205),(.926,.054,.063,-.014,.205)])
            def leg(p): return blend(knee,hip,(p[1]-.36)/.12)
            if g==0:
                limb(leg,self.skin,[(.11,.04,.04,0,.096),(.252,.051,.052,.006,.095),(.312,.058,.055,.015,.092),(.367,.053,.054,.028,.092),(.412,.053,.055,.034,.091),(.532,.063,.065,.014,.087)])
                limb(knee,'7e824b',[(.098,.045,.049,0,.095),(.21,.049,.051,.007,.096),(.214,.044,.05,.007,.096)])
            bottom=.438 if g==0 else .119
            rows=[] if not g else [(.177,.074,.076,0,.095),(.206,.066,.066,.005,.096),(.291,.071,.073,.01,.095),(.339,.068,.072,.023,.094),(.393,.074,.076,.028,.092),(.442,.072,.078,.03,.09)]
            limb(leg,trouser,[(bottom,.077,.083,.027 if not g else 0,.094),(bottom+.034,.079,.086,.027 if not g else 0,.094)]+rows+[(.556,.079,.084,.015,.086),(.668,.088,.1,0,.079),(.739,.077,.082,0,.071)])
            limb(foot,'624334',[(.023,.073,.132,.048,.097),(.058,.074,.133,.048,.097),(.084,.068,.128,.044,.097),(.125,.061,.087,.016,.097),(.155,.056,.068,.003,.097),(.153,.035,.044,.003,.097)])
            limb(foot,'bf9463',[(0,.071,.128,.05,.097),(.013,.077,.138,.05,.097),(.037,.076,.136,.05,.097)],)
            for j in range(3 if not self.far else 1):
                self.cord(foot,'ecd19c',[(s*.097+x,.09+j*.013,.17-j*.024-.013*abs(x)/.04) for x in (-.036,0,.036)],.004,4)
            if g:
                def coat(j,u,a):
                    y,w,d=[(.727,.18,.135),(.747,.179,.132),(.91,.16,.124),(1.041,.18,.132),(1.113,.193,.113),(1.147,.15,.087),(1.161,.074,.064)][j]
                    a=s*((.26 if j<4 else .51)+u*(pi-(.26 if j<4 else .51)))
                    self.vertex(vec(w*sin(a),y,d*cos(a)),body(vec(0,y)),dye(outer,.87+.12*sin(u*pi*4+j*.35)**2))
                self.grid(7,n,coat,False,s<0)
                self.panel(CHEST,tee if g==1 else 'dac6a7',[(s*.029,1.108,.133),(s*.069,1.05,.128),(s*.102,1.136,.09),(s*.049,1.166,.065)][::s])
                for y in ([.796,.996] if g==1 else [.994]):
                    self.pocket(CHEST,s*.095,y,.107,.043,.047,'b29a71' if g==1 else 'dac5a1')
                self.pocket(hip,s*.117,.548,.092,.048,.058,trouser)
            if not g:
                self.cord(CHEST,'72713a',[(s*.123,.793,-.116),(s*.141,.91,.072),(s*.123,1.1,.088),(s*.117,1.149,0),(s*.117,1.073,-.14)],.021,6)
        if not self.far and g!=1:
            for y in (1.038,.959,.883):
                self.oval(CHEST,'d89536' if g==0 else 'a78356',(.002,y,.118 if y>1 else .113),(.008,.009,.006),5,3)
        if g==0:
            self.pocket(CHEST,0,.942,-.168,.142,.153,'68733f',-1)
            self.oval(CHEST,'e5bc61',(0,.962,-.229),(.047,.047,.005),10,4)
            self.oval(CHEST,'41654b',(0,.962,-.235),(.018,.034,.005),8,4,.55)
        if g==1:
            self.cord(CHEST,'81442a',[(-.134,.682,-.114),(-.065,.878,-.145),(.108,1.128,-.076),(.12,1.144,.05),(.081,1.028,.152),(-.064,.841,.154),(-.148,.72,.102)],.02,7)
            self.pocket(ROOT,-.128,.684,.108,.091,.108,'90502b')
        if g==2:
            self.loft(ROOT,'5e392a',[(.687,.167,.129),(.733,.167,.129)],n)
            self.pocket(ROOT,-.118,.669,.119,.059,.087,'36504c')
            self.cord(ROOT,'64412b',[(.056,.728,.128),(.089,.679,.161),(.124,.734,.113)],.009,5)
            for x in [.064,.131]:
                self.loft(ROOT,'303538',[(.578,.035,.033,.153,x),(.62,.033,.033,.153,x),(.657,.022,.021,.153,x),(.683,.023,.024,.153,x)],8)
                self.oval(ROOT,'557782',(x,.578,.153),(.027,.004,.027),6,3)
        # Retain the tool-grip islands exactly in both LODs.
        if self.far:
            for side,bone in [(-1,LH),(1,RH)]:
                self.oval(bone,self.skin,(side*.216,.681,.051),(.032,.06,.044),7,5)
                self.oval(bone,self.skin,(side*.188,.685,.073),(.016,.03,.017),6,4)
            return
        grip=Model(0)
        grip.skin=self.skin
        grip.clothes()
        # Same winding and segment counts as the grasp. Store the relaxed
        # finger x/y targets in the unused solid-colour UVs, in bind metres.
        open_hand=Model(0)
        for j in range(4):
            z=.021+j*.018
            y=(.622,.612,.606,.616)[j]
            open_hand.cord(RH,self.skin,[(.221,.68,z),(.219,.658,z+.002),
                (.217,.645,z+.004),(.213,y+.017,z+.005),(.207,y+.005,z+.005),
                (.199,y,z+.004),(.193,y+.002,z+.003)],[.011,.010,.009,.009,.008,.006,.003],8)
        open_hand.cord(RH,self.skin,[(.214,.708,.064),(.197,.697,.077),
            (.189,.675,.073),(.183,.666,.060),(.18,.658,.054)],[.015,.014,.012,.01,.005],9)
        fingers=[i for i,v in enumerate(grip.vertices) if v[1][0]==RH][14*9:]
        assert len(fingers)==len(open_hand.vertices)
        for i,(q,*_) in zip(fingers,open_hand.vertices):
            point,bone,color,_=grip.vertices[i]
            grip.vertices[i]=(point,bone,color,(q[0],q[1],0))
        ids={}
        for face in grip.faces:
            if all(grip.vertices[i][1][0] in (LH,RH) for i in face):
                for i in face:
                    if i not in ids:
                        ids[i]=len(self.vertices)
                        self.vertices.append(grip.vertices[i])
                self.faces.append(tuple(ids[i] for i in face))

    def pocket(self,joint,x,y,z,w,h,ink,side=1):
        d=min(.054,w*.45)
        n=6 if self.far else 10
        self.loft(joint,ink,[(y+h*k,w*f,d*f,z,x) for k,f in [(-1,.001),(-1,.55),(-.87,.96),(.88,1),(1,.76),(1,.001)]],n)
        self.loft(joint,dye(ink,1.12),[(y+h*k,w*f,d*f,z+side*.009,x) for k,f in [(.24,.9),(.32,1),(.91,1),(1,.16)]],n)
        self.oval(joint,'e4b563',(x,y+.38*h,z+side*(d+.011)),(.01,.011,.005),6,3)

if __name__=='__main__':
    portraits()
    for g,name in enumerate(['Junior','Hamza','Senior']):
        for far in [False,True]:
            model=Pupil(g,far)
            print(name,far,len(model.faces))
            with gzip.GzipFile(str(OUT/(name+('Far' if far else '')+'.bytes')),'wb',mtime=0) as stream:
                assert (3000<=len(model.faces)<=4200 if far else 6000<=len(model.faces)<=8500)
                model.write(stream)

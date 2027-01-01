"""Original family meshes. Run after family.py from GrowingStreetUnity."""
from pupil import Pupil, portraits
from family import *

class Relative(Pupil):
    def __init__(self,who,far):
        Model.__init__(self,who)
        self.far=far
        self.n=8 if far else 14
        self.boy=who==1
        self.teta=who==2
        self.skin=('','d58e60','dc9668','bf7c53')[who]
        self.chin=1.5625*(1-1/3.7) if self.boy else 1.20
        self.head_scale=1.58 if self.boy else 1.18
        self.draw_head(16 if far else 32)
        self.dress()
        if self.boy:
            # Clear the younger chin without moving shoulder or tool bones.
            for p,b,*_ in self.vertices:
                if b[0]!=HEAD and p[1]>.93:
                    p[1]-=.058*min(1,(p[1]-.93)/.22)
        if who==3: self.cane()

    def vertex(self,p,bone,color,uv=(0,0,0)):
        u,v,s=uv
        if s>=2: uv=(u+.5*(self.id%2),v-.5*(self.id//2),s)
        Model.vertex(self,p,bone,color,uv)

    def hair(self):
        n=self.n
        if self.teta:
            # Wrap around the face opening, sweeping into a soft knot below the chin.
            # Separate strips share their boundary positions but not their
            # dye. Roll the shell through the bend before binding the edge.
            bands=[
                ('29595b',[(.002,.002,-.142),(.089,.114,-.096),(.102,.143,-.036),(.103,.145,-.017)]),
                ('428588',[(.103,.145,-.017),(.102,.141,.006),(.098,.133,.034),(.094,.124,.047)]),
                ('7ab4a4',[(.094,.124,.047),(.090,.119,.056),(.085,.112,.061)]),
                ('efcf8c',[(.085,.112,.061),(.082,.108,.064),(.075,.099,.062),(.073,.097,.057)]),
                # Turn the lining back inside the opening at the cheeks.
                ('6b9690',[(.073,.097,.057),(.072,.096,.051),(.068,.093,.031)])]
            for col,rings in bands:
                def shawl(j,u,t):
                    rx,ry,z=rings[j]
                    # Leave clearance at ear height only on the outer fold.
                    if -.036 <= z <= .006:
                        rx+=.0038*sin(t)**12
                    if col in ('efcf8c','6b9690') and rx<.077:
                        z-=.010*sin(t)**4
                    self.vertex(vec(rx*sin(t),.086+ry*cos(t),z+.019*cos(t)**2),
                                HEAD,dye(col,.91+.09*cos(5*t)))
                self.grid(len(rings),20 if self.far else 36,shawl,flip=True)
            for s in (-1,1):
                self.oval(HEAD,'75645a',(.034*s,.155,.056),(.036,.016,.016),n,5,-s*.39)
            return
        if self.boy:
            self.oval(HEAD,'291e1c',(0,.167,-.037),(.098,.079,.1),n,6)
            self.oval(HEAD,'40261f',(-.014,.194,.032),(.071,.043,.044),n,6,.14)
            for k in range(14 if self.far else 18):
                a=TAU*k/(14 if self.far else 18)
                self.oval(HEAD,('392420','4c3025','35231f')[k%3],(.075*sin(a),.149+.025*cos(a)+.013*sin(2*a),-.021+.078*cos(a)),(.029,.047,.036),5 if self.far else 7,4 if self.far else 6,-.56)
        else:
            # Silver temples, high hairline, parted moustache and a low sweep above the ear.
            wire='644431'
            self.cord(HEAD,wire,[(-.012,.103,.1),(0,.108,.101),(.012,.103,.1)],.0024,4)
            for side in (-1,1):
                samples=12 if self.far else 22
                rim=[(side*(.034+.025*cos(t)),.098+.023*sin(t),.092-.007*cos(t))
                     for t in (TAU*j/samples for j in range(samples+1))]
                self.cord(HEAD,wire,rim,.0023,4)
                self.cord(HEAD,wire,[rim[0],(.078*side,.103,.058),(.088*side,.106,-.003)],.002,4)
            self.oval(HEAD,'baaca0',(0,.197,-.043),(.078,.032,.073),n,5)
            self.oval(HEAD,'938279',(0,.148,-.061),(.093,.075,.074),n,6)
            for s in [-1,1]:
                self.oval(HEAD,'f6e8cf',(.025*s,.051,.084),(.032,.0135,.013),n,5,-.25*s)
                self.oval(HEAD,'b6a598',(.078*s,.139,-.023),(.019,.051,.062),n,5,-.28*s)
                if not self.far:
                    for k in range(4):
                        self.cord(HEAD,'e2d3be',[(s*.093,.131+k*.008,.007),(s*.097,.146+k*.008,-.026),(s*.077,.16+k*.008,-.074)],[.0004,.002,.0005],4)
                    self.cord(HEAD,'f9e3c9',[(s*.004,.061,.088),(s*.022,.057,.094),(s*.046,.046,.087)],[.001,.002,.0003],4)

    def dress(self):
        n=self.n
        ink=('','5f95c4','2e7d7b','ebd6ad')[self.id]
        trim=('','fbd265','eba95b','926642')[self.id]
        self.loft(CHEST,self.skin,[(1.094,.07,.064),(1.168,.054,.055),(1.285,.049,.051)],n)
        def trunk(p):
            if not self.boy and p[1]<.7:
                t=min(1,max(0,.5+p[0]/.195))
                if p[1]<.39: return blend(LK,RK,t)
                if p[1]<.57: return blend(LT,RT,t)
                return blend(ROOT,LT if t<.5 else RT,(.71-p[1])/.21)
            return blend(ROOT,CHEST,(p[1]-.72)/.17)
        hem=.678 if self.boy else .16
        rows=[(hem,.159,.118),(.714,.161,.108)] if self.boy else [
            (hem,.221,.164),(.194,.22,.163),(.384,.207,.153),(.578,.192,.142),(.712,.186,.142)]
        self.loft(trunk,ink,rows+[(.786,.169,.134),(.932,.165,.132),(1.048,.178,.127),(1.113,.189,.094),(1.15,.112,.083),(1.16,.048,.048)],n*2,folds=.036)
        self.loft(CHEST,trim,[(1.136,.125,.099),(1.153,.109,.089),(1.172,.06,.065)],2*n)
        if self.id==3:
            self.loft(CHEST,ink,[(1.142,.116,.09),(1.154,.079,.086),(1.19,.061,.06),(1.193,.053,.054)],n)

        if self.teta:
            self.loft(CHEST,'407e7e',[(1.015,.032,.031,.116),(1.095,.165,.121,.017),(1.145,.186,.128),(1.211,.106,.113,-.006),(1.262,.091,.092,-.012)],n*2,folds=.047)
            for side in (-1,1):
                self.cord(CHEST,'f7e7bd',[(.018*side,1.06,.15),(.078*side,1.106,.139),(.121*side,1.138,.106),(.136*side,1.161,.058)],.005,5)
                for k in range(6):
                    x=(.063+(k%2)*.028)*side
                    y=.801+.039*k
                    z=.135-(k%2)*.01
                    self.panel(CHEST,'e7cf95',[(x,y-.013,z),(x+.011,y,z),(x,y+.013,z),(x-.011,y,z)])
            self.oval(CHEST,trim,(.049,1.1,.142),(.019,.021,.009),n,5)
        if self.boy:
            self.loft(ROOT,'2c405c',[(.587,.125,.093),(.685,.158,.107),(.716,.137,.098)],n)
            self.pocket(CHEST,-.079,1.01,.119,.04,.042,'4094af')
            self.loft(CHEST,'7ac7cb',[(.881,.177,.138),(.907,.177,.139)],n*2)
        else:
            self.loft(trunk,trim,[(.18,.229,.171),(.193,.227,.17)],n*2,folds=.015)
            if not self.teta: self.pocket(CHEST,-.091,1,.111,.046,.062,'debf93')
            for s in [-1,1]:
                self.cord(CHEST,trim,[(s*.02,.919,.137),(s*.023,1.042,.133),(s*.024,1.101,.115),(s*.026,1.16,.078)],.004,5)
            for i in range(4):
                self.oval(CHEST,trim,(0,.93+i*.04,.137-i*.002),(.007,.008,.005),5,3)
        for s,arm,elbow,wrist,hip,knee,foot in [(-1,LA,LE,LH,LT,LK,LF),(1,RA,RE,RH,RT,RK,RF)]:
            def limb(joint,col,rows):
                self.loft(joint,col,[(y,r,d,z,s*x) for y,r,d,z,x in rows],n,folds=.018)
            def sleeve(p): return blend(elbow,arm,(p[1]-.88)/.1)
            if self.boy:
                limb(sleeve,self.skin,[(.695,.022,.031,.04,.218),(.803,.038,.041,.012,.217),(.882,.045,.047,-.015,.207),(1.04,.046,.049,0,.192)])
            cuff=.978 if self.boy else .747
            z=-.012 if self.boy else .034
            rows=[] if self.boy else [(.823,.057,.061,.008,.215),(.919,.055,.059,-.019,.208)]
            limb(sleeve,ink,[(cuff,.054,.058,z,.213)]+rows+[(1.013,.061,.069,-.009,.198),(1.101,.069,.07,0,.172),(1.143,.048,.045,0,.143),(1.155,.01,.012,0,.123)])
            limb(sleeve,trim,[(cuff-.007,.056,.061,z,.213),(cuff+.014,.058,.062,z,.213)])
            limb(wrist,self.skin,[(.622,.008,.017,.061,.219),(.651,.031,.044,.053,.219),(.694,.035,.044,.048,.22),(.733,.026,.03,.037,.215),(.776,.03,.031,.028,.214)])
            self.oval(wrist,self.skin,(s*.194,.686,.079),(.016,.032,.019),7,4,s*.47)
            if not self.far:
                for k in range(4):
                    self.oval(wrist,self.skin,(s*.212,.638+abs(k-1)*.004,.023+.02*k),(.017,.029,.011),6,4,-s*.42)
            limb(knee,self.skin,[(.063,.043,.046,0,.092),(.29,.057,.061,.022,.093),(.455,.049,.052,.028,.09)])
            if self.boy:
                limb(lambda p:blend(knee,hip,(p[1]-.36)/.12),'2c405c',[(.427,.081,.089,.029,.091),(.458,.084,.092,.028,.09),(.64,.085,.102,0,.077),(.695,.079,.089,0,.072)])
            if self.boy:
                limb(foot,'673f2b',[(0,.071,.125,.049,.094),(.026,.076,.133,.049,.094),(.032,.073,.13,.049,.094)])
                self.oval(foot,self.skin,(s*.094,.054,.047),(.067,.04,.122),n,5)
                for j in range(2):
                    self.cord(foot,'8e5033',[(s*.094+x,.102-.018*j-10*x*x,.047+.072*j) for x in (-.063,-.04,0,.04,.063)],.014,5)
                continue
            limb(foot,'533b32',[(0,.072,.126,.046,.094),(.026,.077,.131,.048,.094),(.066,.073,.128,.051,.094),(.095,.066,.095,.026,.094),(.116,.048,.052,0,.094)])
            limb(foot,'ba8856',[(.012,.078,.132,.046,.094),(.033,.079,.134,.046,.094)])
            if not self.far:
                for j in range(2):
                    self.cord(foot,trim,[(s*.094+x,.085+.012*j-abs(x)*.4,.137-.022*j) for x in [-.054,0,.054]],.005,5)

if __name__=='__main__':
    portraits(True)
    for who in (1,2,3):
        for far in (False,True):
            model=Relative(who,far)
            name=names[who]+('Far' if far else '')
            print(name,len(model.faces))
            with gzip.GzipFile(str(OUT/(name+'.bytes')),'wb',mtime=0) as stream:
                model.write(stream)

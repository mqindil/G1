"""Bake original portrait paint onto the existing OGS1 UV landmarks. Run after pupil.py and relatives.py."""
from pathlib import Path
import subprocess,tempfile
ROOT=Path(__file__).resolve().parents[1]/'Assets/Resources/Maadi'

def gradients():
    out='<defs>'
    for name,tint in [('peach','ffcf8f'),('edge','803523'),('rouge','ee4823'),('gold','fff4c5'),('coffee','501c24')]:
        out+=f'<radialGradient id="{name}"><stop stop-color="#{tint}"/><stop offset="1" stop-color="#{tint}" stop-opacity="0"/></radialGradient>'
    for name,a,b in [('iris','42231b','af5721'),('white','c8a28b','fff4dd'),('lips','9d4937','ef8962')]:
        out+=f'<linearGradient id="{name}" x2="0%" y2="100%"><stop stop-color="#{a}"/><stop offset="1" stop-color="#{b}"/></linearGradient>'
    return out+'</defs>'

def wash(x,y,w,h,name,opacity):
    return f'<ellipse cx="{x}" cy="{y}" rx="{w}" ry="{h}" opacity="{opacity}" fill="url(#{name})"/>'

# Skin, brows, iris, eye width/height, brow tilt, lip width, eye angle.
cast = {
    'Junior':('d48352','47241b','995022',1.23,1.14, 8,.96,-1),
    'Senior':('c67548','37211c','844024',1.22,1.12, 7,1.04,-1),
    'Hamza':('ce7846','331a19','a75c29',1.27,1.22, 12, 1.03,-4),
    'Omar':('c87342','43201a','8e491e',1.21,1.17, 0, .96, 4),
    'Teta':('d38859','613328','854621',1.14,1.13, 8, 1.04,-6),
    'Gedo':('b56b48','e1cdaf','94552d',1.02,1.03, 6, .97, 3),
    'Saeed':('bc6d46','361d19','653521',1.17,1.12, 7,1.07, 1),
    'Walker':('d28750','5b2a20','957333',1.13,1.06, 6,.96,3),
    'Neighbour':('994b2e','45302a','71422e',1.04,1.15, 3,1.09, 5)
}
# Per-character lids. Coordinates run from the inner corner to the temple.
# The opening, crease, reflected light, and eyebrow have independent silhouettes.
# upper, lower, iris radius, upper lid weight, reflection (x, y, r), brow
drawing={
 'Junior':('M-38 3 C-32 -28 22 -36 38 -1','C30 25 -24 28 -38 3',23,4.1,(7,-8,6),'M-38 6Q-32 -15 4 -14Q29 -14 40 3Q6 -10 -31 10Q-37 12 -38 6'),
 'Hamza':('M-38 3 C-27 -28 16 -31 38 -3','C27 20 -19 25 -38 3',21.5,4.8,(8,-10,5.4),'M-40 6C-44 -3 -17 -18 6 -17Q28 -16 43 3Q19 -8 2 -4Q-15 -1 -32 10Q-39 13 -40 6'),
 'Senior':('M-39 4 Q-12 -29 39 -7','Q9 28 -39 4',19.5,3.8,(6,-7,4.8),'M-41 -2Q-17 -8 19 -10L43 0Q15 -3 -30 9Q-42 11 -41 -2'),
 'Omar':('M-36 2 C-35 -29 29 -38 37 1','C34 29 -26 30 -36 2',24,3.7,(5,-10,6.6),'M-35 6C-32 -17 -2 -27 27 -9L35 2Q5 -16 -25 8Q-32 13 -35 6'),
 'Teta':('M-37 1 C-28 -17 9 -27 37 2','C18 15 -21 19 -37 1',18,3.0,(6,-6,4.5),'M-37 4Q-8 -22 39 1C9 -7 0 -5 -25 9Q-39 14 -37 4'),
 'Gedo':('M-35 0 C-21 -23 26 -20 36 8','Q4 21 -35 0',17,2.5,(8,-5,4.3),'M-39 4Q-31 -20 -1 -13L-6 -17Q30 -16 42 9L27 2L30 7Q11 -5 -28 9L-24 4Z'),
 'Saeed':('M-38 2 Q-16 -20 37 -5','C23 14 -16 21 -38 2',17.5,3,(5,-5,3.9),'M-41 -7L-8 -9L17 -16L42 1L16 -4L-17 7L-39 6Z'),
 'Walker':('M-37 5 C-12 -18 4 -15 39 -11','Q10 26 -37 5',16.5,3.4,(8,-6,4.8),'M-42 0Q-22 -7 8 -11L38 -2L12 -4Q-14 1 -33 8Z'),
 'Neighbour':('M-38 0 Q4 -23 37 0','Q-8 16 -38 0',16,2.7,(5,-4,3.5),'M-37 -8L5 -8Q33 -5 38 6L11 1L-31 4Z')
}
eye_line={'Junior':92,'Hamza':88,'Senior':82,'Omar':93,'Teta':79,'Gedo':86,'Saeed':82,'Walker':80,'Neighbour':83}
def eyes(who,side,happy,iris,brow,sx,sy,angle,tilt):
    top,bottom,r,weight,light,browpath=drawing[who]
    # Keep a relaxed, asymmetrical squint rather than uniformly scaling the iris.
    if happy:
        bottom={'Teta':'Q0 -5 -37 1','Gedo':'Q9 -2 -35 0','Omar':'Q3 10 -36 2',
                'Saeed':'Q16 12 -38 2','Neighbour':'Q-2 6 -38 0',
                'Walker':'Q11 16 -37 5','Senior':'Q11 14 -39 4',
                'Junior':'C25 14 -17 14 -38 3','Hamza':'Q4 15 -38 3'}[who]
        if who=='Teta':top='M-37 1 C-14 -15 19 -17 37 2'
    x,y,light_r=light
    tag=f'eye{who}{side}'
    path=top+' '+bottom+'Z'
    kid=who in ('Junior','Hamza','Senior','Omar')
    old=who in ('Gedo','Teta')
    tone='43231c' if kid else '693828' if old else '502a22'
    bias={'Saeed':4,'Omar':-4,'Hamza':2,'Walker':-3,'Grandpa':0}.get(who,0)
    out=f'<g transform="translate(60 {(-2 if happy else 0)}) rotate({angle+side*(2 if happy else 1)}) scale({sx} {sy})">'
    out+=f'<defs><clipPath id="{tag}"><path d="{path}"/></clipPath></defs>'
    out+=f'<path d="{path}" fill="url(#white)"/><g clip-path="url(#{tag})">'
    out+=f'<g transform="translate({-3+side*bias} {-4 if who=="Omar" else -1})">'
    out+=f'<circle r="{r}" fill="#492920"/><circle r="{r-2}" fill="#{iris}"/><circle cy="-2" r="{r-3}" fill="url(#iris)"/>'
    out+=f'<circle cy="-1" r="{.63*r}" fill="#281617"/><circle cx="{-side*x}" cy="{y}" r="{light_r}" fill="#fff9ec"/>'
    if who in ("Junior","Hamza","Walker"):
        out+=f'<circle cx="{side*10}" cy="5" r="{2.5 if kid else 1.8}" fill="#ffdfa3"/>'
    out+='</g></g>'
    out+=f'<path d="{top}" fill="none" stroke="#{tone}" stroke-width="{weight}" stroke-linecap="round"/>'
    if old or who in ('Saeed','Walker','Senior'):
        out+=f'<path d="{top}" transform="translate(0 -6) scale(.89 1.08)" fill="none" stroke="#854630" stroke-width="2" opacity=".48"/>'
    out+='</g>'
    offset={'Saeed':6,'Omar':-3,'Hamza':-4,'Senior':-2,'Walker':-4,'Gedo':2}.get(who,1)
    yb=(-37 if old or who in ('Saeed','Neighbour','Walker') else -44)+side*offset-(1 if happy else 0)
    out+=f'<path transform="translate(59 {yb}) rotate({tilt}) scale({1.18 if kid else 1.09} {1 if kid or who in ("Gedo","Saeed") else .8})" d="{browpath}" fill="#{brow}"/>'
    return out

def mouth(who,happy):
    if not happy:
        return '<path d="M-46 -5 Q-25 -3 -9 -8 L1 -5 Q12 -10 22 -7 L46 -11 Q0 31 -46 -5" fill="url(#lips)"/><path d="M-48 -10 Q-4 6 48 -14 Q-2 14 -48 -10" fill="#763126"/><path d="M-22 7 Q0 12 17 5 Q-1 15 -22 7" fill="#ffc187"/>'
    if who in ('Gedo','Teta','Neighbour','Senior'):
        # Closed lips, lifted cheek, and a dimple on one side.
        left,right,low={'Teta':(-12,-17,15),'Gedo':(-6,-20,17),'Neighbour':(-12,-5,9),'Senior':(-10,-15,12)}[who]
        return (f'<path d="M-54 {left} Q-17 -1 -8 -5 L1 -3 Q18 -7 54 {right} Q8 {low+25} -54 {left}" fill="url(#lips)"/>'
                f'<path d="M-54 {left} Q-7 {low} 54 {right} Q-4 {low+10} -54 {left}" fill="#752c23"/>'
                '<path d="M-25 6Q-4 15 21 5Q0 19 -25 6" fill="#ffb182"/>')
    upper,lower,teeth={
      'Junior':('M-52 -11 Q-4 -5 52 -16','C38 19 -25 26 -52 -11','M-43 -10Q0 -6 43 -14Q20 3 -34 -2Z'),
      'Hamza':('M-60 -12 C-29 -8 -13 -13 2 -12 Q29 -8 58 -17','C39 20 -21 31 -60 -12','M-49 -11Q-22 -10 0 -11Q33 -8 49 -15Q36 -4 23 -4Q10 1 -12 -2Q-33 -1 -49 -11'),
      'Omar':('M-63 -13 Q-4 -5 62 -20','C47 34 -39 31 -63 -13','M-55 -12 Q-29 -8 -4 -10L-6 3Q-17 5 -22 1Q-43 2 -55 -12M2 -10Q27 -12 54 -17Q42 -2 27 -1Q19 4 3 2Z'),
      'Saeed':('M-55 -8Q-1 -2 64 -23','C39 11 -16 22 -55 -8','M-39 -7 Q-3 -3 54 -20 Q11 -1 -20 -3Z'),
      'Walker':('M-52 -18Q-20 -9 0 -10L50 -12','Q6 36 -52 -18','M-42 -15 Q1 -8 40 -12 Q5 1 -24 -6Z')
    }[who]
    return (f'<path d="{upper} {lower}Z" stroke="#bd6146" stroke-width="9" stroke-linejoin="round" fill="#632628"/>'
            f'<path d="{upper} {lower}Z" fill="#672329"/><path d="{teeth}" fill="#fff1d9"/>'
            + ('<path d="M-24 12Q-3 4 25 10Q4 23 -24 12" fill="#e78275"/>' if who=='Omar' else ''))


def paint(atlas,i,happy):
    who={'Pupil':['Hamza','Junior','Senior','Hamza'],'Kin':['Hamza','Omar','Teta','Gedo'],
         'Faces':['Walker','Saeed','Walker','Neighbour']}[atlas][i]
    base,brow,iris,sx,sy,tilt,lip,angle=cast[who]
    kid=who in ('Junior','Hamza','Senior','Omar')
    old=who in ('Teta','Gedo')
    eye=eye_line[who]
    out=f'<g transform="translate({256*(i%2)} {256*(i//2)})"><rect width="256" height="256" fill="#{base}"/>'
    out+=wash(128,109,161,181,'peach',.72 if kid else .58)+wash(128,246,100,45,'edge',.32)
    if who=='Gedo':
        out+='<path d="M55 10Q135 19 201 7 M75 19Q130 28 181 16" stroke="#814335" stroke-width="2" opacity=".62" fill="none"/>'
    for side in (1,-1):
        out+=f'<g transform="translate(128 {eye}) scale({side} 1)">'
        out+=wash(74,45 if happy else 50,57,42,'rouge',.52 if old else .41 if happy else .35)+wash(75,37,37,16,'gold',.23)
        out+=wash(60,-7,66,51,'coffee',.23)+wash(62,14,58,31,'edge',.19)
        out+=wash(19,43,15,41,'edge',.29)
        out+=eyes(who,side,happy,iris,brow,sx,sy,angle,tilt)
        if old and happy:
            out+='<path d="M91 2L109 -5 M95 9L116 9 M92 12L108 19 M33 14Q55 24 80 16" stroke="#9a4929" stroke-width="2.6" fill="none" opacity=".71"/>'
        if old:
            out+='<path d="M91 18Q111 15 116 7 M93 20L113 26 M41 26Q57 42 85 29 M39 72Q71 86 66 120" fill="none" stroke="#863e2a" stroke-width="2.1" opacity=".52"/>'
            out+='<path d="M46 33 Q65 46 89 31 M47 82Q65 92 61 115" fill="none" stroke="#ffc694" stroke-width="2"/>'
        if who=='Omar':
            out+='<path d="M62 46l2 1m10 6l2 -1m8 -9l2 1m-28 11l2 -1m-11 -12l2 1" stroke="#94402b" stroke-width="4.3" stroke-linecap="round"/>'
        if happy or who=='Saeed':out+=wash(65,92,10,13,'edge',.36)
        out+='</g>'
    if who=='Walker':out+='<circle cx="207" cy="148" r="3" fill="#663020"/>'
    size={'Omar':.63,'Junior':.83,'Gedo':1.08,'Teta':.89,'Walker':.91}.get(who,1)
    out+=f'<g transform="translate(128 {146 if who=="Omar" else 138}) scale({size}) translate(-128 -138)">'
    out+=wash(128,146,32,17,'edge',.65)+wash(128,111,15,42,'gold',.58)+wash(123,130,21,14,'peach',.95)
    out+='<path d="M102 139Q110 153 124 145Q111 138 102 139M154 139Q146 153 132 145Q145 138 154 139" fill="#8f4d34"/>'
    out+=wash(122,130,10,6,'gold',.4)+'</g>'+wash(128,214,47,17,'edge',.55)
    out+=f'<g transform="translate(128 {198 if who=="Gedo" else 185}) scale({lip} 1)">'
    out+=mouth(who,happy)
    if who in ('Neighbour','Saeed'):
        tint='d2c1a8' if who=='Neighbour' else '402323'
        out+=f'<path d="M-70 -13Q-43 -44 -2 -30 Q32 -43 70 -14Q45 -7 0 -22 Q-33 -8 -70 -13" fill="#{tint}"/>'
    return (out+'</g></g>').replace('eye'+who,'tile'+str(i))

def bake(atlas,happy):
    dim=1024 if atlas=='Faces' else 512
    with tempfile.TemporaryDirectory() as temp:
        svg=Path(temp)/'portrait.svg'
        svg.write_text(f'<svg xmlns="http://www.w3.org/2000/svg" width="{dim}" height="{dim}" viewBox="0 0 512 512">'+gradients()+''.join(paint(atlas,i,happy) for i in range(4))+'</svg>')
        png=svg.with_suffix('.png')
        subprocess.run(['inkscape',str(svg),'--export-filename='+str(png)],check=True)
        target=atlas+('Smile' if happy else '')
        if atlas=='Faces':subprocess.run(['convert',str(png),'-sampling-factor','4:4:4','-quality','96','-strip',str(ROOT/(target+'.jpg'))],check=True)
        else:(ROOT/(target+'.png')).write_bytes(png.read_bytes())

if __name__=='__main__':
    for name in ('Pupil','Kin','Faces'):
        for happy in (False,True): bake(name,happy)

"""Bake original portrait paint onto the existing OGS1 UV landmarks. Run after pupil.py and relatives.py."""
from pathlib import Path
import subprocess,tempfile
ROOT=Path(__file__).resolve().parents[1]/'Assets/Resources/Maadi'

def gradients():
    out='<defs><clipPath id="lid"><path d="M-38 2 C-30 -28 16 -36 38 0 Q7 39 -38 2"/></clipPath>'
    for name,tint in [('peach','ffcf8f'),('edge','803523'),('rouge','db5439'),('gold','fff4c5'),('coffee','501c24')]:
        out+=f'<radialGradient id="{name}"><stop stop-color="#{tint}"/><stop offset="1" stop-color="#{tint}" stop-opacity="0"/></radialGradient>'
    for name,a,b in [('iris','24151b','af5721'),('white','c7acaa','fff7e4'),('lips','863729','ef8962')]:
        out+=f'<linearGradient id="{name}" x2="0%" y2="100%"><stop stop-color="#{a}"/><stop offset="1" stop-color="#{b}"/></linearGradient>'
    return out+'</defs>'

def wash(x,y,w,h,name,opacity):
    return f'<ellipse cx="{x}" cy="{y}" rx="{w}" ry="{h}" opacity="{opacity}" fill="url(#{name})"/>'

# Skin, brows, iris, eye width/height, brow tilt, lip width, eye angle.
cast = {
    'Hamza':('ce7846','331a19','a75c29',1.27,1.22, 12, 1.03,-4),
    'Omar':('c87342','43201a','8e491e',1.24,1.36, 0, .96, 4),
    'Teta':('d38859','613328','854621',1.16,.98, 8, 1.04,-6),
    'Gedo':('b56b48','bfab9d','94552d',1.02,.96, 6, .97, 3),
    'Saeed':('bc6d46','361d19','653521',1.18,.93, 8,1.07, 1),
    'Walker':('d28750','5b2a20','957333',1.13,.98, 7,.96,-10),
    'Neighbour':('994b2e','45302a','71422e',1.07,.88, 3,1.09, 5)
}
def paint(atlas,i,happy):
    who={'Pupil':['Hamza']*4,'Kin':['Hamza','Omar','Teta','Gedo'],
         'Faces':['Walker','Saeed','Walker','Neighbour']}[atlas][i]
    base,brow,iris,sx,sy,tilt,lip,angle=cast[who]
    kid=who in ('Hamza','Omar')
    old=who in ('Teta','Gedo')
    eye=88 if who=='Hamza' else 85 if who=='Gedo' else 77 if kid or old else 82
    out=f'<g transform="translate({256*(i%2)} {256*(i//2)})"><rect width="256" height="256" fill="#{base}"/>'
    out+=wash(128,109,161,181,'peach',.72 if kid else .58)+wash(128,246,100,45,'edge',.32)
    if who=='Gedo':
        out+='<path d="M55 10Q135 19 201 7 M75 19Q130 28 181 16" stroke="#814335" stroke-width="2" opacity=".62" fill="none"/>'
    for side in (1,-1):
        out+=f'<g transform="translate(128 {eye}) scale({side} 1)">'
        out+=wash(78,49 if happy else 57,50,38,'rouge',.49 if kid or happy else .35)+wash(75,37,37,16,'gold',.41)
        out+=wash(60,-7,66,57,'coffee',.42)+wash(62,14,58,34,'edge',.39)
        out+=wash(19,43,15,41,'edge',.29)
        out+=f'<g transform="translate({59 if kid else 60} {(-3 if happy else 0)}) rotate({angle}) scale({sx} {sy*(.85 if happy else 1)})">'
        out+='<path d="M-38 2 C-30 -28 16 -36 38 0 Q7 39 -38 2" fill="url(#white)"/>'
        look=-4+side*(3 if who=='Hamza' else -3 if who=='Omar' else 0)
        out+=f'<g clip-path="url(#lid)"><g transform="translate({look} {-4 if who=="Omar" else -1})">'
        out+=f'<circle r="23" fill="#281416"/><circle r="20" fill="#{iris}"/><circle cy="-4" r="18" fill="url(#iris)"/>'
        out+='<path d="M-17 4Q-4 24 17 4Q1 32 -17 4" fill="#ffc160" opacity=".78"/><circle cy="-2" r="13.5" fill="#170e13"/>'
        out+='<path d="M-51 2 Q0 -26 48 5 V-43 H-51" fill="#32151c" opacity=".36"/>'
        out+=f'<circle cx="{-side*7}" cy="-9" r="6.2" fill="#ffffff"/><circle cx="{side*10}" cy="6" r="2.8" fill="#ffe5a2"/></g></g>'
        out+='<path d="M-39 4 C-34 -25 -1 -37 24 -23 Q31 -17 42 -20 L36 -13 Q43 -10 45 -12 L38 1 C18 -28 -18 -24 -39 4" fill="#2b1214"/>'
        out+='<path d="M-33 -15 Q1 -52 32 -19 Q-2 -43 -33 -15 M-31 9 Q-3 33 32 7 Q1 37 -31 9" fill="#82402e"/>'
        if who in ('Walker','Teta'):
            out+='<path d="M26 -16 Q39 -15 46 -27 Q42 -14 31 -10 L47 -14 L35 -5" fill="#371b20"/>'
        out+='</g>'
        asym=(-6 if side==1 and who=='Hamza' else 4 if side==-1 and who=='Saeed' else 0)
        out+=f'<g transform="translate(59 {(-42 if who in ("Hamza","Gedo") else -47)+asym-(1 if happy else 0)}) rotate({tilt}) scale({1.17 if who!="Teta" else 1.08} {1.03 if who in ("Saeed","Hamza","Gedo") else .83})">'
        if who in ('Hamza','Walker','Teta'):
            d='M-42 7C-45 -2 -18 -19 6 -18Q29 -17 45 4Q18 -8 2 -4Q-15 -1 -32 10Q-40 14 -42 7'
        elif who in ('Saeed','Neighbour'):
            d='M-43 -5 L-23 -8 L9 -15 L31 -8 L45 4 Q16 -4 4 3 L-30 11 Q-43 11 -43 -5'
        else:
            d='M-40 6 Q-29 -17 -7 -17 Q29 -18 40 4 Q8 -8 -9 0 Q-32 15 -40 6'
        out+=f'<path d="{d}" fill="#{brow}"/><path d="M-32 -2Q4 -24 28 -8Q3 -19 -32 -2" fill="#e2a568" opacity=".5"/></g>'
        if old:
            out+='<path d="M91 18Q111 15 116 7 M93 20L113 26 M41 26Q57 42 85 29 M39 72Q71 86 66 120" fill="none" stroke="#863e2a" stroke-width="3" opacity=".65"/>'
            out+='<path d="M46 33 Q65 46 89 31 M47 82Q65 92 61 115" fill="none" stroke="#ffc694" stroke-width="2"/>'
        if who=='Omar':
            out+='<path d="M62 46l2 1m10 6l2 -1m8 -9l2 1m-28 11l2 -1m-11 -12l2 1" stroke="#94402b" stroke-width="4.3" stroke-linecap="round"/>'
        if happy or who=='Saeed':out+=wash(65,92,10,13,'edge',.68)
        out+='</g>'
    if who=='Walker':out+='<circle cx="207" cy="148" r="3" fill="#663020"/>'
    out+=wash(128,146,32,17,'edge',.83)+wash(128,111,15,42,'gold',.58)+wash(123,130,21,14,'peach',.95)
    out+='<path d="M102 139Q110 153 124 145Q111 138 102 139M154 139Q146 153 132 145Q145 138 154 139" fill="#763326"/>'
    out+=wash(122,130,10,6,'gold',.52)+wash(128,214,47,17,'edge',.55)
    out+=f'<g transform="translate(128 {198 if who=="Gedo" else 185}) scale({lip} 1)">'
    if happy:
        # Compensate for the projected bend of the UV grid at the philtrum.
        width={'Gedo':.94,'Omar':1.04,'Saeed':1.05,'Teta':.92,'Walker':.89,'Neighbour':.95}.get(who,1)
        height={'Omar':1.22,'Hamza':1,'Gedo':.83,'Teta':.80,'Saeed':1.03,'Walker':.86,'Neighbour':.72}[who]
        out+=f'<g transform="scale({width} {height}) rotate({-3 if who=="Omar" else 2 if who=="Walker" else 0})">'
        out+='<path d="M-63 -12 C-41 -9 -20 -17 0 -17 S40 -10 63 -12 C46 19 31 32 0 33 C-29 32 -51 14 -63 -12" fill="url(#lips)"/>'
        out+='<path d="M-60 -10 C-36 -9 -19 -14 0 -14 S39 -8 60 -11 C38 28 -26 32 -60 -10" fill="#521c22"/>'
        out+='<path d="M-26 10 Q-5 3 22 11 Q2 22 -26 10" fill="#d86b65"/><path d="M-52 -9 Q-25 -10 0 -13 Q30 -9 52 -10 Q43 -2 34 0 Q0 -2 -35 0Z" fill="#fff5dd"/>'
        out+='<path d="M-66 -5 Q-68 -17 -53 -15 M66 -5Q68 -17 53 -15" fill="#ad543d"/></g>'
    else:
        out+='<path d="M-49 -5 Q-27 -4 -10 -9 L1 -6 Q12 -12 22 -7 L49 -14 Q0 37 -49 -5" fill="url(#lips)"/>'
        out+='<path d="M-52 -13 Q-4 7 52 -16 Q-2 16 -52 -13" fill="#562022"/><path d="M-24 7 Q0 12 17 6 Q-1 17 -24 7" fill="#ffb77a"/>'
    if who in ('Neighbour','Saeed'):
        tint='d2c1a8' if who=='Neighbour' else '402323'
        out+=f'<path d="M-70 -13Q-43 -44 -2 -30 Q32 -43 70 -14Q45 -7 0 -22 Q-33 -8 -70 -13" fill="#{tint}"/>'
    return out+'</g></g>'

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

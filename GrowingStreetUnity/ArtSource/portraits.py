"""Bake the four original hand-drawn expression cells used by Family.shader.
Run from project root with Python 3, Inkscape and ImageMagick.
The face centre is at x=256. Lids align to local UV y=.698 and .721.
"""
from pathlib import Path
import subprocess
from tempfile import TemporaryDirectory

def cell(i):
    young=i<2
    skin=['#df9d72','#bf845d','#d69671','#c88d65'][i]
    brow=['#452921','#35221f','#654037','#ebe1cf'][i]
    iris=['#935023','#925f2e','#955627','#784324'][i]
    eye_y=155 if young else 143
    height=[.79,.73,.80,.77][i]
    width=[.90,.88,.92,.93][i]
    smile=[.91,1.035,.96,.88][i]
    # The mirror repeats the eyelid shape, while catchlights stay on the same side.
    face=f'<g transform="translate({512*(i%2)} {512*(i//2)})"><rect width="512" height="512" fill="{skin}"/>'
    face+=f'<ellipse cx="256" cy="177" rx="203" ry="275" fill="url(#warm)" opacity=".33"/>'
    for side in (-1,1):
        face+=f'<g transform="translate(256 {eye_y}) scale({side} 1)">'
        face+='<ellipse cx="164" cy="103" rx="111" ry="82" fill="url(#blush)" opacity=".46"/>'
        face+=f'<g transform="translate(120 0) scale({width} {height})">'
        face+='<ellipse cx="0" cy="-7" rx="117" ry="82" fill="url(#socket)" opacity=".43"/>'
        face+='<path d="M-70 16 Q-62 -41 -5 -46 Q47 -51 72 4 Q23 59 -51 34 Q-66 27 -70 16" fill="url(#pearl)"/>'
        face+='<g clip-path="url(#lids)">'
        face+=f'<circle cx="-4" cy="-5" r="45" fill="#37232a"/><circle cx="-4" cy="-6" r="40" fill="{iris}"/>'
        face+='<circle cx="-4" cy="-6" r="41" fill="url(#umber)"/><circle cx="-4" cy="-9" r="27" fill="#241b20"/>'
        face+='<path d="M-36 4 Q-6 45 28 5 Q-2 56 -36 4" fill="#e89949" opacity=".46"/>'
        face+='<path d="M-72 0 L-72 -60 H73 V7 Q32 -35 -2 -30 Q-48 -27 -72 12" fill="#36212d" opacity=".26"/>'
        face+=f'<circle cx="{-4-14*side}" cy="-19" r="8" fill="#fffdf3"/><circle cx="{-4+18*side}" cy="10" r="3.2" fill="#ffdaaa" opacity=".82"/>'
        face+='''</g>
        <path d="M-71 17 Q-67 -41 -6 -51 Q44 -58 68 -8 Q72 0 82 -2 Q77 6 66 10 Q54 -9 39 -20 Q15 -41 -13 -37 Q-54 -33 -71 17" fill="#3e2626"/>
        <path d="M-54 34 Q14 57 66 10 Q35 53 -17 46 Q-42 43 -54 34" fill="#733a2e" opacity=".69"/>
        <path d="M-43 -53 Q9 -84 56 -38 Q15 -75 -43 -53" fill="#8e452d" opacity=".46"/>'''
        if i==1:
            face+=f'<path d="M-67 -92 Q-24 -129 43 -110 L76 -96 Q27 -103 -45 -80 Q-72 -76 -67 -92" fill="{brow}"/>'
        else:
            face+=f'<path d="M-69 -85 C-65 -108 -8 -121 26 -111 Q58 -102 77 -72 Q39 -96 9 -95 Q-21 -96 -55 -78 Q-71 -71 -69 -85" fill="{brow}"/>'
        face+='<path d="M-55 -96 Q3 -122 52 -91 Q11 -115 -55 -96" fill="#fdd9ad" opacity=".34"/>'
        if i==2: face+='<path d="M64 -6 Q80 -16 86 -30 Q85 -10 67 1 M60 -14 Q72 -27 74 -40 Q79 -25 65 -8" fill="#472726"/>'
        face+='</g>'
        if i>1: face+='<path d="M175 35 Q189 35 200 29 M181 44 Q190 44 196 40" stroke="#a35e47" stroke-width="3" fill="none" opacity=".53"/>'
        if i==0:
            for x,y,r in [(119,90,4.7),(141,99,5),(162,85,4.5),(96,102,4.4)]:
                face+=f'<circle cx="{x}" cy="{y}" r="{r}" fill="#9f5130" opacity=".54"/>'
        face+='</g>'
    face+='''<ellipse cx="256" cy="296" rx="55" ry="23" fill="url(#socket)" opacity=".58"/>
      <ellipse cx="256" cy="262" rx="38" ry="30" fill="url(#warm)" opacity=".43"/>
      <path d="M218 295 Q230 283 244 296 Q226 292 218 295 M294 295 Q282 283 268 296 Q286 292 294 295" fill="#87422e" opacity=".71"/>'''
    face+=f'<g transform="translate(256 386) scale({smile} 1)">'
    face+='''<path d="M-94 -24 Q0 14 94 -24 C58 30 -53 35 -94 -24" fill="url(#lip)" opacity=".9"/>
      <path d="M-99 -29 C-57 -4 46 1 99 -29 C67 9 -55 16 -99 -29" fill="#6a302c"/>
      <path d="M-109 -19 Q-107 -38 -86 -35 Q-99 -32 -109 -19 M109 -19 Q107 -38 86 -35 Q99 -32 109 -19" fill="#90412f" opacity=".7"/>
      <path d="M-34 9 Q0 14 30 8 Q3 23 -34 9" fill="#ffb48c" opacity=".68"/>'''
    if i==0:
        face+='<path d="M-81 -19 Q-14 12 76 -17 Q33 4 -13 3 Q-58 1 -81 -19" fill="#fff2d4"/>'
    if i==1:
        face+='<path d="M76 -36 Q102 -47 108 -14 Q99 -34 76 -36" fill="#98432d" opacity=".68"/>'
    if i==3:
        face+='''<path d="M-136 -11 Q-100 -84 -15 -75 Q-6 -75 0 -68 Q10 -79 39 -74 Q107 -65 135 -11 Q80 -27 32 -25 L10 -33 L15 -26 L0 -34 Q-55 -13 -136 -11" fill="url(#silver)"/>'''
    return face+'</g></g>'

defs='''<svg xmlns="http://www.w3.org/2000/svg" width="1024" height="1024" viewBox="0 0 1024 1024">
<defs>
<clipPath id="lids"><path d="M-70 16 Q-62 -41 -5 -46 Q47 -51 72 4 Q23 59 -51 34 Q-66 27 -70 16"/></clipPath>
'''
for name,c in [('blush','#e65d48'),('warm','#ffcf8f'),('socket','#803f25')]:
    defs+=f'<radialGradient id="{name}"><stop stop-color="{c}"/><stop offset="1" stop-color="{c}" stop-opacity="0"/></radialGradient>'
for name,a,b,o in [('pearl','#cfc4c8','#fff4e1',1),('umber','#25181f','#602419',0),('lip','#984039','#f19371',.75),('silver','#fff1d2','#c4ad99',1)]:
    defs+=f'<linearGradient id="{name}" x2="0" y2="1"><stop stop-color="{a}"/><stop offset="1" stop-color="{b}" stop-opacity="{o}"/></linearGradient>'
svg=defs+'</defs>'+''.join(cell(i) for i in range(4))+'</svg>'
with TemporaryDirectory() as folder:
    path=Path(folder)/'portraits.svg'
    path.write_text(svg)
    subprocess.run(['inkscape',str(path),'-o',str(path.with_suffix('.png'))],check=True)
    subprocess.run(['convert',str(path.with_suffix('.png')),'-sampling-factor','4:4:4','-quality','94','-strip','Assets/Resources/Maadi/Faces.jpg'],check=True)

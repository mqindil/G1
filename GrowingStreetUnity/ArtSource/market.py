"""Bake the fruit-market sprites and shaped Arabic labels off-device."""
from pathlib import Path
from subprocess import run
from PIL import Image, ImageDraw, ImageFont

out=Path(__file__).resolve().parents[1]/'Assets/Resources/Maadi'
svg="""<svg viewBox="0 0 512 512" xmlns="http://www.w3.org/2000/svg">
<defs>
 <linearGradient id="lid" x2="0.2" y2="1"><stop stop-color="#81ded2"/><stop offset="1" stop-color="#288886"/></linearGradient>
 <linearGradient id="bag" x2=".4" y2="1"><stop stop-color="#e5f6fc"/><stop offset="1" stop-color="#9bb9d0"/></linearGradient>
 <radialGradient id="orange" cx=".32" cy=".28" r=".74"><stop stop-color="#ffdc57"/><stop offset=".61" stop-color="#ff9921"/><stop offset="1" stop-color="#d45512"/></radialGradient>
 <radialGradient id="apple" cx=".29" cy=".25" r=".75"><stop stop-color="#ff9675"/><stop offset=".54" stop-color="#ef5042"/><stop offset="1" stop-color="#b62a31"/></radialGradient>
 <g id="leaf"><path d="M126 81Q128 43 115 28" stroke="#754426" stroke-width="10" fill="none" stroke-linecap="round"/>
 <path d="M122 59Q141 6 202 23Q181 76 122 59" fill="#59932f"/><path d="M122 59Q141 6 202 23Q155 34 122 59" fill="#98c843"/></g>
</defs>
<g stroke-linejoin="round" stroke-linecap="round">
<path d="M21 118L32 50Q34 30 53 30H203Q222 30 224 50L235 118" fill="url(#lid)" stroke="#176563" stroke-width="7"/>
<path d="M42 105L49 58Q50 47 61 47H195Q207 47 208 58L215 105Z" fill="#44a79d" stroke="#a0ede0" stroke-width="4"/>
<path d="M12 178L19 211Q21 228 43 228H213Q235 228 237 211L244 178" fill="url(#lid)" stroke="#13595e" stroke-width="7"/>
<path d="M36 99H220Q234 99 235 110L245 172Q249 192 227 192H29Q7 192 11 172L21 110Q22 99 36 99Z" fill="#fcf4da" stroke="#256562" stroke-width="7"/>
<path d="M43 112H213Q221 112 222 121L229 166Q231 178 219 178H37Q25 178 27 166L34 121Q35 112 43 112Z" fill="#d7b888"/>
<rect x="102" y="191" width="52" height="25" rx="8" fill="#ffd271" stroke="#8c6239" stroke-width="4"/>
<g transform="translate(256)">
<path d="M37 96L46 24Q71 14 84 30L87 75Q126 105 167 75L172 30Q188 15 211 24L219 96L231 219L208 229Q128 242 41 228L24 217Z" fill="url(#bag)" stroke="#527ca1" stroke-width="7"/>
<path d="M56 42L51 112L46 207M198 47L207 110L213 208M65 127L55 194M184 143L192 189M81 95L109 110" fill="none" stroke="#fff" stroke-opacity=".72" stroke-width="7"/>
<path d="M32 215L53 197L94 221M219 214L199 200L153 225" fill="#859fbd"/>
</g>
<g transform="translate(0 256)">
<ellipse cx="128" cy="144" rx="102" ry="89" fill="url(#orange)" stroke="#b9551d" stroke-width="6"/>
<path d="M57 125Q66 99 95 94" stroke="#ffea99" stroke-width="12" fill="none"/>
<path d="M98 69Q127 84 157 66Q144 90 114 86" fill="#d37214"/>
<path d="M178 185h1M190 162h1M151 204h1M171 199h1M200 149h1M168 167h1" stroke="#b95117" stroke-width="6"/><use href="#leaf"/>
</g>
<g transform="translate(256 256)">
<path d="M127 70C15 16 6 154 66 217Q87 241 126 226Q164 243 190 215C249 141 235 22 127 70" fill="url(#apple)" stroke="#9e3631" stroke-width="6"/>
<path d="M60 135Q55 96 89 89" stroke="#ffccac" stroke-width="13" fill="none"/><use href="#leaf"/>
</g></g></svg>"""
run(['inkscape','--pipe','-o',str(out/'Lunch.png')],input=svg.encode(),check=True)

# Index matches the strings in MarketTrip. Two columns, 16 rows, transparent padding.
labels=['اخرج من بوابة الجنينة','روح لبسطة الفاكهة','جهّز وجبتك','سوق الفاكهة','الجنينة','وقت الفسحة',
        'هآكل برتقالتين. اختار وجبة من غير هدر','هآكل تفاحة واحدة. اختار وجبة من غير هدر',
        'علبة قابلة لإعادة الاستخدام','كيس بلاستيك للاستعمال مرة واحدة','اختار وجبة','افتح وجبتي',
        'فضلت ثمرة وكيس هنرمِيه','فضلت ثمرة. خد على قد احتياجك','الكيس هيبقى مخلفات. جرّب العلبة',
        'أكلت الكمية كلها وهستخدم العلبة تاني','جرّب تاني','وجبة بكرة','خريطة الشارع','تحدّي الفصل',
        'جرّبوا بكرة وجبة من غير بواقي ولا أكياس','احصد الأول','البوابة','العودة للجنينة','تم تجهيز الوجبتين',
        'المستوى التالت','اقرب للبسطة','وجبة من غير هدر','حط السلة الأول',
        'راقب نبتة كل يوم لأسبوع وعلّم يومك',
        'تيتة بتسأل، هناخد قد إيه للفسحة؟',
        'جدو لمس التربة ولقاها رطبة، نسقي تاني؟']
assert len(labels)<=32
image=Image.new('RGBA',(1024,1024),'#ffffff00')
draw=ImageDraw.Draw(image)
for k,label in enumerate(labels):
    for size in range(38,17,-1):
        font=ImageFont.truetype('/usr/share/fonts/truetype/noto/NotoKufiArabic-Bold.ttf',size)
        l,t,r,b=draw.textbbox((0,0),label,font=font,direction='rtl')
        if r-l<496 and b-t<55: break
    draw.text((512*(k%2)+256-(l+r)/2,64*(k//2)+32-(t+b)/2),label,font=font,fill='white',direction='rtl')
image.save(out/'MarketAR.png',optimize=True)

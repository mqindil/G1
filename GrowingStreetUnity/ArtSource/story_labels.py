"""Build a single right-to-left label atlas using the same typeface as the market."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import json

rows="""Restore the garden|رمّم الجنينة
Grow and harvest|ازرع واحصد
Go to the Garden|روح الجنينة
Get cleaning tools|خد القفازات والملقاط
Collect litter|لمّ المخلفات
Sort at the station|افرز عند نقطة التجميع
Check the pool|بص على الميّه الراكدة
Watch Grandpa|راقب جدّك من بعيد
Get the planting kit|خد أدوات الزراعة
Dig here|احفر في المكان المحدد
Set the sapling|حط الشتلة
Cover the roots|غطّي الجذور
Fill at the clean tap|املأ من الحنفية النظيفة
Water the sapling|اسقِ الشتلة
Return Home|ارجع البيت
Go to bed|روح للسرير
Visit your tree|اطمّن على شجرتك
Go to the bins|ارجع لنقطة التجميع
Choose a place|اختار المكان
Follow your route|اتبع المسار
Level 1 complete|خلّصت المستوى الأول
Open door|افتح الباب
Explore|استكشف
Take kit|خد الأدوات
Pick up|التقط
Sort|افرز
Inspect|افحص
Start pump|راقب المضخة
Dig|احفر
Plant|ازرع
Cover|غطّي
Fill|املأ
Water|اسقِ
Return|ارجع
Sleep|نام
Look|بص
Choose|اختار
Interact|تفاعل
Continue|كمّل
Paper|ورق
Bottles|زجاجات
Wrappers|أغلفة
Collected water|الميّه المجمعة
Try another tray|جرّب صندوق تاني
Pick a tray|اختار صندوق
Hand|إيد
Grabber|ملقاط
Trowel|مجرفة
Sapling|شتلة
Can|سقّاية
Collect tools at the nursery|خد الأدوات من المشتل
Gloves on|لبست القفازات
Clean water   1 / 1|ميّه نظيفة ١ من ١
Clean water   0 / 1|ميّه نظيفة ٠ من ١
Paper collection|مركز تدوير الورق
Burn the paper|حرق الورق
Throw in the Nile|رميها في النيل
Plastic collection|مركز تدوير البلاستيك
Local waste bin|حاوية المخلفات
Leave in the street|رميها في الشارع
Empty into the Nile|تفريغها في النيل
Call the water service|طلب خدمة متخصصة
Paper desk|نقطة تسليم الورق
Air lookout|نقطة مشاهدة الهواء
Nile overlook|مطل النيل
Bottle desk|نقطة تسليم الزجاجات
Waste bin|حاوية المخلفات
Street corner|ناصية الشارع
Service call point|نقطة طلب الخدمة
Smoke can make breathing harder|الدخان ممكن يصعّب التنفس
Plastic can harm fish|البلاستيك ممكن يضر السمك
Blocked drains trap rain|المصرف المسدود بيحبس المطر
Dirty water can harm river life|الميّه الملوثة ممكن تضر كائنات النهر
This centre cannot recycle mixed film|المركز هنا ما بيدوّرش الأغلفة المركّبة
Where should this go?|نوديها فين؟
Call|اطلب الخدمة
Deliver|سلّم
NEXT DAYS|الأيام الجاية
WEEK   1|الأسبوع الأول
WEEK   2|الأسبوع التاني
WEEK   3|الأسبوع التالت
WEEK   4|الأسبوع الرابع
WHAT IF?|إيه اللي ممكن يحصل؟
DELIVERED|تم التسليم
Gloves on  /  Pick up  /  Sort|البس القفازات • التقط • افرز
With an adult  /  Closed tank|مع شخص كبير • خزان مغلق
Reuse|استخدم من جديد
Recycle|أعد التدوير
Dispose safely|تخلّص بأمان
Mission 01 Completed|المهمة الأولى اكتملت
Mission 02 Completed|المهمة التانية اكتملت
+50   /   Care for your tree|٥٠ نقطة • اعتنِ بشجرتك
Level 2 unlocked|فتحت المستوى التاني
Find the spot|حدّد المكان
Place the sapling|حط الشتلة
Water once|اسقِ مرة
Keep caring|واصل الرعاية
Open the bag|افتح الشنطة
Try again at the station|جرّب تاني عند نقطة التجميع
Sort your waste|افرز مخلفاتك
Complete both missions|كمّل المهمتين
Watch the marked items|بص على المخلفات
Next stop|المحطة الجاية
Check the ground|افحص التربة
Recycled notebooks and pots at the nursery|كراسات وأصص مُعاد تدويرها في المشتل
Clear drain. Tank collected safely.|المصرف سالك والخزّان اتنقل بأمان
A specialist takes the tank|المختص بينقل الخزّان
Saving… Keep the game open|بنحفظ… خلّي اللعبة مفتوحة
Copy report|انسخ التقرير
Copied|اتنسخ
Copy failed|النسخ فشل
Play|العب
Map|الخريطة
Inventory|الشنطة
Progress|تقدّمك
Challenge|التحدي
Family garden|جنينة العيلة
Waste and reuse|المخلّفات وإعادة الاستخدام
Compare outcomes|قارن النتيجتين
Visit the fruit market|روح سوق الفاكهة
Grow and harvest beans|ازرع الفول واحصده
Free garden|الجنينة المفتوحة
Interrupted. Tap Continue|اضغط كمّل عشان ترجع
Garden restored|الجنينة رجعت جميلة
Fig watered|رويت التينة
Fig planted|زرعت التينة
My garden|جنينتي
Open journal|افتح سجلك
Local challenge|تحدّي الأصحاب
Two players on this phone|لاعبين على نفس الموبايل
Take turns growing beans|ازرعوا الفول بالدور
How to play|طريقة اللعب
Fig sapling|شتلة تين
Watering can|سقّاية
Free hands|إيد فاضية
Collect safe litter|لمّ المخلّفات الآمنة
Place the root ball|حطّ الجذور في الحفرة
One clean dose|كمية واحدة من ميّه نظيفة
Dig and cover|احفر وغطّي
Carry or harvest|شيل أو احصد
Open inventory|افتح الشنطة
Locked for this task|الأداة دي مش متاحة دلوقتي
Drag to rotate|اسحب عشان تلفّ
Every harvest adds a pot to the herb shelf.|كل حصاد بيزوّد أصيص
Your herb shelf is full!|رف الزرع اتملّى
Check a plant each day|اطمّن على زرعة كل يوم
Two players   /   One phone|لاعبين على موبايل واحد
Grow a bean each|كل واحد يزرع حبة
Player 1 ready|اللاعب الأول جاهز
Our Growing Street|شارعنا بيكبر
The clock is running. Leaving ends this round.|الخروج هينهي الدور
Leave round|اخرج من الدور
Home|الرئيسية
PLAY AGAIN|العب تاني
Seeds|بذور
Move|اتحرّك
Swipe to move|اسحب عشان تتحرّك
Backpack|الشنطة
Destination|الهدف
Find the door|دور على الباب
Check the map|بصّ على الخريطة
Follow the path|امشي على الخط
Go downstairs|انزل السلم
Omar|عمر
Grandma|تِيتة
Grandpa|جدّو
Door|الباب
Mission 01|المهمة الأولى
Mission 02|المهمة التانية
Near|قريب
Far|بعيد
Wait for Grandpa|استنّى جدّو
Choose a route|اختار هتروح فين
Ask Grandpa|اطلب مساعدة جدّو
Watch with Grandpa|اتفرّج مع جدّو
Go to Grandpa|روح لجدّو
Follow Grandpa|امشي ورا جدّو
Go to the river|روح لمطلّ النيل
Ask|اطلب المساعدة
Dump|تخيّل الرمي
Watch|اتفرّج
Paper collected|الورق اتجمع
Bottles collected|الإزازات اتجمعت
Clear drain|البالوعة سالكة
Tank collected|الخزّان اتنقل
Clean ground|الأرض نضيفة
Smoke|دخان
Plastic in water|بلاستيك في الميّه
Blocked drain|البالوعة مسدودة
Dirty water|ميّه ملوّثة
What if?|ولو عملنا كده؟
Leave outside|سيبه برّه
Leave by the Nile|سيبها جنب النيل
By the Nile|جنب النيل
Call water service|اطلب خدمة نقل الميّه
Ask an adult|اطلب مساعدة حدّ كبير
Take to the river|خدها للنيل
Street lookout|مطلّ الشارع
Go|يلا
Try Again|جرّب تاني
Plastic bottle|إزازة بلاستيك
Wrapper|غلاف
Paper bin|صندوق الورق
Plastic bin|صندوق البلاستيك
Residual bin|صندوق الباقي
Day 1|أول يوم
Day 2|تاني يوم
Review|مراجعة
Previous|السابق
Replay|شوف تاني
Resume|كمّل
Pause|وقّف شوية
Start Task|ابدأ المهمة
Next|التالي
Stay back|خليك بعيد
Bring the tank|شوف الخزّان جاي
Watch the adult|راقب جدّو
Sealed tank|الخزّان مقفول
Plant the fig|ازرع التينة
Cover roots|غطّي الجذور
Fill at clean tap|املأ من الحنفية
Water, then stop|اسقِ مرة واحدة
Moist soil|التربة رطبة
Keep separate|افصل الأنواع
Take two|خد اتنين
Pack|جهّز أكلك
Use again|استخدم تاني
Two mornings|بعد يومين
Pick a ripe bean|اقطف الفول الناضج
Collected|اتجمع
Plant a bean|ازرع حبة فول
Plastic waste|مخلّفات بلاستيك
Left outside|اتساب برّه
Later • smoke|بعد شوية ظهر دخان
Untreated water • possible illness|الميّه الملوّثة ممكن تتعبنا
Care at the clinic|العلاج في العيادة
All 10 stops|كل المحطات
Tap|الحنفية
GARDEN MAP|خريطة الجنينة
Find bed|حدّد الحوض
Find|حدّد المكان
Outside the beds  /  Pick a destination|اختار مكان
UP|فوق
G|أرضي
N|ش
The little seed|البذرة الصغيرة
The lunchbox|علبة الأكل
The toy hospital|مستشفى اللعب
Home inspectors|مفتّشين البيت
Seeds we share|بذور بنشاركها
Hamza|حمزة
Day|يوم
Picked|الحصاد
Points|النقط
Herbs|أعشاب
Stops|المحطات
Bed|حوض
Player|لاعب
MAADI|المعادي
Misses|محاولات
Bag|الشنطة
Use the trowel|استخدم المجرفة
Sow one bean|ازرع حبّة فول
Fill the watering can|املأ السقّاية
Pick ripe beans|اقطف الفول الناضج
Find paper desk|روح لشباك الورق
Go to the lookout|روح للمطلّ
Find bottle desk|روح لشباك البلاستيك
Find the bin|روح لصندوق الباقي
Go to the corner|روح للناصية
Find the phone|روح لنقطة الاتصال
Bondok needs help|بندق محتاج مساعدة
Gloves|قفازات
Tank|خزّان
Pump|مضخة
Soil|تربة
Roots|جذور
Bean|حبّة فول
Clean water|ميّه نظيفة
Ripe bean|فول ناضج
Basket|سلّة
Cup|كوب
Tin|علبة معدن
Bin|صندوق
""".splitlines()
pairs=[s.split('|') for s in rows]
assert len(set(x[0] for x in pairs))==len(pairs)
assets=Path(__file__).resolve().parents[1]/'Assets'
sheet=Image.new('RGBA',(2048,2048),'#ffffff00')
draw=ImageDraw.Draw(sheet)
font='/usr/share/fonts/truetype/noto/NotoKufiArabic-Bold.ttf'
widths=[]
origins=[]
x=y=0
for i,(en,ar) in enumerate(pairs):
    for size in range(33,14,-1):
        face=ImageFont.truetype(font,size)
        l,t,r,b=draw.textbbox((0,0),ar,font=face,direction='rtl')
        if r-l<470 and b-t<47:break
    assert r-l<470 and b-t<47
    width=min(512,r-l+18)
    if x+width>2048:
        x=0
        y+=52
    assert y+52<=2048, 'Arabic atlas full'
    origins.append(str(x+2048*(y//52)))
    widths.append(str(width))
    draw.text((x+width/2-(l+r)/2,y+26-(t+b)/2),ar,font=face,fill='white',direction='rtl')
    x+=width
sheet.save(assets/'Resources/Maadi/StoryAR.png',optimize=True)
indices=''.join('            ['+json.dumps(en)+'] = '+str(i)+',\n' for i,(en,ar) in enumerate(pairs))
(assets/'Scripts/StoryArabic.cs').write_text("""// Generated by ArtSource/story_labels.py
using System.Collections.Generic;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        static readonly Dictionary<string,int> ArabicIndex=new()
        {
"""+indices+"""        };
        static readonly int[] ArabicOrigin={"""+",".join(origins)+"""};
        static readonly int[] ArabicWidth={"""+",".join(widths)+"""};
    }
}
""")

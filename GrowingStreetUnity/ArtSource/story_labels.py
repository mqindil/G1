"""Generate the TMP copy tables used by the game and offline station checks."""
from pathlib import Path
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
Local waste bin|سلة القمامة
Leave in the street|رميها في الشارع
Empty into the Nile|تفريغها في النيل
Call the water service|طلب خدمة متخصصة
Paper desk|نقطة تسليم الورق
Air lookout|نقطة مشاهدة الهواء
Nile overlook|مطل النيل
Bottle desk|نقطة تسليم الزجاجات
Waste bin|سلة القمامة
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
Residual bin|سلة القمامة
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
All 12 stops|كل المحطات الـ 12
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
Bin|سلة القمامة
""".splitlines()
# Pack the bilingual station vocabulary once, keeping all legacy cells intact.
station_rows="""What you did|كل اللي عملته
Who will get this envelope?|الظرف ده هيروح لمين؟
Room to plant|بقى فيه مكان نزرع
Our next crop is beans|هنزرع فول بعد كده
Grow|زرع
Prepare|تجهيز
Welcome|استقبال
Omar's envelope|ظرف عمر
Your grade|إنت في سنة كام؟
Start with help|ابدأ بالمساعدة
Try again|جرّب تاني
Close|اقفل
Check the soil|بص على التربة
Dry soil|تربة ناشفة
Damp soil|تربة رطبة
Too much water|الميّه زادت
One dose|سقية واحدة
Check again|راجعها تاني
Water the dry soil|اسقي التربة الناشفة
Take the basket to market|خد السلّة للسوق
Serve one per guest|حط كفاية لكل ضيف
Set the table|جهّز السفرة
Save food|احفظ الأكل
Peel|قشر
Food|أكل
Dry leaves|ورق ناشف
Compost|سماد
Sort the peel|افصل القشر
Keep good food|خلّي الأكل السليم
Grandma adds dry leaves|تِيتة بتحط ورق ناشف
Compost takes time|السماد بياخد وقت
Check the box|افحص الصندوق
Match the piece|ركّب القطعة
Loose|مفكوك
It does not fit|مش راكبة
Ask for repair|اطلب تصليحه
Use a spare|خد البديل السليم
Try a light load|جرّب حاجة خفيفة
Adult checked|الكبير اتأكد
Box ready|الصندوق جاهز
Find the drip|دور على التنقيط
Report the leak|بلّغ عن التنقيط
Switch off|اطفي النور
Ask for both|اطلب المساعدة للاتنين
Reported|بلّغنا
Still dripping|لسّه بتنقّط
Empty room|أوضة فاضية
Pack your bag|جهّز شنطتك
Borrow a case|استعير علبة
Use your bag|استعمل شنطتك
Envelope|ظرف
Pencil|قلم
Bottle|زجاجة
Remove a spare|شيل الزيادة
Check the list|راجع القائمة
Carry, write, drink|شيل، اكتب، اشرب
Test the sign|جرّب اللوحة
Move the sign|انقل اللوحة
Window|شبّاك
Shade|ضِل
Lamp|لمبة
Daylight|نهار
Evening|بالليل
Too dark|الضوء ضعيف
Enough light|النور كفاية
Omar can read it|عمر شايف العلامة
Meet Grandpa|قابل جدّك
At the crossing|عند المعبَر
Point the arrow|وجّه السهم
Clear path|طريق مفتوح
Steps ahead|قدّامك سلم
Wait with Grandpa|استنى مع جدّك
Walk with Grandpa|امشي مع جدّك
Get adult help|اطلب مساعدة كبير
Follow the sign|اتبع العلامة
At collection|عند التجميع
Compare the air|قارن الهوا
If it burns|لو اتحرق
Match the bag|طابِق الكيس
Hand it over|سلّمه للعامل
Book collection|حدّد ميعاد جمع
Waiting for pickup|مستني الجمع
Ask the collector|اسأل العامل
Smoke spreads|الدخان بينتشر
Choose a rest spot|اختار مكان الراحة
In the sun|في الشمس
Rest in shade|استريح في الضِل
Go later|أجّل مع جدّك
Extreme heat|حرّ شديد
Drink from your bottle|اشرب من زجاجتك
A cooler time|الجو بقى ألطف
Watch from the rail|راقب من ورا السور
Use binoculars|افتح المنظار
Picture|صورة
Watch for movement|راقب الحركة
Bird|طير
Plant life|نبات
Watch from a distance|راقب من بعيد
After the pods dry|بعد ما القرون تنشف
Choose dry seeds|اختار البذور الجافة
Damp seeds|بذور رطبة
Dry seeds|بذور جافة
Add a label|حطّ ملصق
Beans · 17 Dec|فول · ١٧ ديسمبر
Keep|احتفظ
Share|شارك
Keep some seeds|سيب شوية للزرع
Set up the stand|جهّز الحامل
Check the route|راجع الطريق
Give to the neighbour|سلّم الظرف للجار
The same envelope!|ده نفس الظرف!
A new corner grows|ركننا فتح ركن تاني
Stay|خلّيك هنا
Go home|ارجع البيت
Discoveries|اكتشافات
Another visit|زيارة تانية
A few days later|بعد كام يوم
Our corner|ركننا
Next stop|المحطة الجاية
Ready|جاهز
Try it|جرّب
Choose a symbol|اختار علامة
Help|مساعدة""".splitlines()
titles="""The family home and the planting corner|بيت العيلة وركن الزرع
The bean beds|أحواض الفول
A meal without waste|وجبة من غير هدر
The toolbox works again|الصندوق يرجع يشتغل
The drip and the light|التنقيط والنور
A bag only as big as the need|شنطة على قد الحاجة
The invitation board|لوحة الدعوة
The way for visitors|الطريق للزوار
From the pile to the air|من الكومة للهوا
A rest in the shade|استراحة في الظل
A note by the Nile|ملاحظة عند النيل
The seed swap table|طاولة تبادل البذور""".splitlines()
station_rows+=titles+["Locked|مقفولة","Complete|تمّت","View|اعرض"]
extra="""English|إنجليزي
Arabic|عربي
Week|أسبوع
Back to garden|ارجع للجنينة
Open at break|افتح في الفسحة
Garden tools|أدوات الجنينة
Street map|خريطة الشارع
BACKPACK|الشنطة
TO THE GARDEN|روح الجنينة
Equip|امسك
OUR GROWING STREET|شارعنا بيكبر
LANGUAGE|اللغة
DRAW|تعادل
EQUIP|امسك
PLAYER TWO|اللاعب التاني
READY|جاهز
GARDEN|الجنينة
CHALLENGE|التحدّي
LOCAL CHALLENGE|تحدّي على نفس الموبايل
RESUME|كمّل
INVENTORY|الأدوات
Open map|افتح الخريطة
Pass the phone to the next player.|ادّي الموبايل للاعب التاني
PLAY|العب
TO MARKET|روح السوق
Pack lunch|جهّز الغدا
PLAYER 1 WINS|اللاعب الأول كسب
PLAYER 2 WINS|اللاعب التاني كسب
PLAY AGAIN|العب تاني
Harvest first|احصد الأول
Complete both missions|كمّل المهمّتين
Water left|الميّه الباقية
Fill up at the tap|املأ السقّاية من الحنفية
Water the soil|اسقِ التربة
Fill the can|املأ السقّاية
Cover the bean|غطّي حبّة الفول
Dig a hole|احفر حفرة
Next day|اليوم اللي بعده
Harvest|احصد
Use|استخدم
Plant|ازرع
Cover|غطّي
Dig|احفر
Fill|املأ
Leave round|سيب الجولة
Home|البيت
Seconds|ثواني
Waiting for the neighbour|مستنيين الجارة
Leave on the table|سيب الظرف على الترابيزة""".splitlines()
known={r.split('|')[0] for r in rows+station_rows}
station_rows.extend(r for r in extra if r.split('|')[0] not in known)
pairs=[s.split('|') for s in rows]
legacy={key for key,_ in pairs}
pairs.extend(row.split('|') for row in station_rows if row.split('|')[0] not in legacy)
assert len(set(x[0] for x in pairs))==len(pairs)
assets=Path(__file__).resolve().parents[1]/'Assets'

# Stable row ids used by MarketTrip and GardenGuide.
market=['اخرج من بوابة الجنينة','روح لبسطة الفاكهة','جهّز وجبتك','سوق الفاكهة','الجنينة','وقت الفسحة',
        'هآكل برتقالتين. اختار وجبة من غير هدر','هآكل تفاحة واحدة. اختار وجبة من غير هدر',
        'علبة قابلة لإعادة الاستخدام','كيس بلاستيك للاستعمال مرة واحدة','اختار وجبة','افتح وجبتي',
        'فضلت ثمرة وكيس هنرمِيه','فضلت ثمرة. خد على قد احتياجك','الكيس هيبقى مخلفات. جرّب العلبة',
        'أكلت الكمية كلها وهستخدم العلبة تاني','جرّب تاني','وجبة بكرة','خريطة الشارع','تحدّي الفصل',
        'جرّبوا بكرة وجبة من غير بواقي ولا أكياس','احصد الأول','البوابة','العودة للجنينة','تم تجهيز الوجبتين',
        'المستوى التالت','اقرب للبسطة','وجبة من غير هدر','حط السلة الأول',
        'راقب نبتة كل يوم لأسبوع وعلّم يومك',
        'تيتة بتسأل، هناخد قد إيه للفسحة؟',
        'جدو لمس التربة ولقاها رطبة، نسقي تاني؟']

hints=dict(line.split("|") for line in """action_cover|غطّي
action_dig|احفر
action_fill|املأ
action_harvest|احصد
action_sow|ازرع
action_water|اسقِ
already_wet|التربة رطبة، ادّي الزرعة وقت
arabic|عربي
back_ui|رجوع
bare|تربة فاضية
basket_down|السلة على الأرض
basket_held|السلة في إيدك
basket_pick|شيل السلة
basket_put|حطّ السلة
basket_space|دوّر على مكان فاضي للسلة
begin_adventure|ابدأ المغامرة
can|سقّاية
check_stage|بصّ على الحوض واختار الأداة المناسبة
clear_path|جرّب من ناحية فاضية جنب الحوض
closer|قرّب من المكان المحدّد
collection|المجموعة
cover_hint|غطّي الحبّة بالجاروف
covered|متغطّية
dig_first|احفر حفرة صغيرة الأول
duel|تحدّي
empty|السقّاية فاضية، املأها من الحنفية
equip_tool|امسك الأداة
filled|السقّاية اتمَلَت، ارجع للحوض
free_garden|الجنينة الحرّة
full|السقّاية مليانة
garden_complete|خلّصت الجنينة
hamza|حمزة
hand|إيد فاضية
harvest_hint|القرون جاهزة، اقطفها بإيدك
hole|حفرة
home_hint|حرّك بإيدك الشمال وبصّ باليمين
inventory|الشنطة
language|اللغة
lesson|الدرس
level1|المستوى الأول
level2|المستوى التاني
level_map|خريطة المراحل
menu|القائمة
next_day|اليوم اللي بعده
next_target|الهدف الجاي
pass|سلّم الموبايل
pass_hint|ادّي الموبايل للاعب التاني
pick_can|اختار السقّاية عند الحنفية
picked|حصدت الفول ووفّرت حبّتين للزراعة
play_stage|العب
ready|جاهز
resume_adventure|كمّل المغامرة
ripe|جاهز للحصاد
seeds|بذور
shoot|برعم
sow_hint|حطّ حبّة في الحفرة
sown|مزروعة
stage_done|تمّت
stage_locked|مقفولة
start_hint|حرّك بإيدك الشمال وبصّ باليمين
tap|الحنفية
tap_front|روح للبلاط الأزرق قدّام الحنفية
tie|تعادل
title|زرعة
trowel|جاروف
use|استخدم
wait|اضغط على اليوم اللي بعده وشوفها بتكبر
water_hint|املأ السقّاية من الحنفية واسقِ التربة
wet|رطبة
win1|اللاعب الأول كسب
win2|اللاعب التاني كسب
working|شغّال""".splitlines())

hints.update({"stage"+str(i): title.split("|")[1] for i,title in enumerate(titles,1)})
def literal(text):
    return json.dumps(text,ensure_ascii=False)

def dictionary(name, rows):
    entries="".join(f"            [{literal(k)}] = {literal(v)},\n" for k,v in rows)
    return "        static readonly Dictionary<string,string> "+name+"=new()\n        {\n"+entries+"        };\n"

def array(name, values):
    return "        static readonly string[] "+name+"={"+",".join(map(literal,values))+"};\n"

source="""// Generated by ArtSource/story_labels.py
using System.Collections.Generic;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
"""
source+=array("LevelNames",(s.split("|")[0] for s in titles))
source+=dictionary("ArabicIndex",pairs)
source+=dictionary("GardenCopy",hints.items())
source+=array("MarketCopy",market)
(assets/"Scripts/StoryArabic.cs").write_text(source+"    }\n}\n",encoding="utf-8")

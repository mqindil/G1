# نقطة الاستكمال

**Corrective • Route and planting integration • from fb8c2fa** Import in 6000.0.58f2 and run ReviewTouch, RetryToPlant and FigPractice in Inspect Courtyard. Then inspect the routes, movement CSVs and phone views. Unity and device verification pending.

**Corrective • Responsive teaching and outcomes • from c5ca179** Inspect ClinicFilm and AirFilm. Confirm the untreated-water link, drain, smoke, play/pause and eye-level composition visually. Next work covers integration probes and handover. Unity and device verification pending.

**Corrective • Grip fit • from 637440f** Inspect GrabberView, GripView and CanView at rest and in motion. Check tool reach after crouch. Next source work covers alternative outcomes. Unity and device verification pending.

**Corrective • Outside and adult assistance • from 166cc01** Run PumpRun, RetryToPlant and check the hand grips, observer path, delivery and gate with NPCs. Next source work covers close grip and film detail. Unity and device verification pending.

**Corrective • Home and garden • from 6cbd4da** Check room cameras, wind, hand contact and planting in Play Mode. Next source work covers the street and assisted pump. Unity and device verification pending.

**Corrective • Lobby, map and directions • from 894e34e** Check LobbyPlay and FullMap with Back on 4:3 and a cutout phone. Walk from the balcony through the stairwell, turn GPS off, change objectives and inspect all three name callouts. Unity and device verification pending.

**Corrective • Comparison controls • from 61e6098** Run ReviewTouch and RetryToPlant in Inspect Courtyard. Both should reach the fig lesson with six deposits, the tank filled and no pending review. Then test full map and Back. Unity and device verification pending.

## استكمال [b10e331](https://github.com/mqindil/G1/commit/b10e33188493f287e1908e9322cd22707b2b99b7)

1. اسحب آخر نسخة من [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration). افتح GrowingStreetUnity بإصدار 6000.0.58f2 وتأكد من استيراد URP وظهور Courtyard من غير أخطاء. البناء يدوي عند صاحب المشروع.
2. من Growing Street → Inspect Courtyard ابدأ بـ StairRun ثم PatioRun. شغّل FirstWalk وتأكد من إن خطوة الحركة بتفتح إرشاد الشنطة وإن الحفظ بيرجّع لنفس الخطوة. راجع زمن الفريم والركبة والكاحل ودعم القدم في ملف CSV مع الفيديو. اختبر النزول والطلوع والوقوف واللف وزوايا الأدوات الأربعة.
3. نفّذ [مصفوفة الفحص](BUILD_GUIDE.md). جرّب البداية الجديدة والرجوع بحفظ قديم، البلكونتين والسلم وممر البرندة، الفرز، الجد والمضخة، اختيار صح من البداية ثم اختيار غلط وتصحيح، وإغلاق اللعبة عند شاشة المقارنة. جرّب FinalReview عند ١١٠ نقطة وتأكد إن الفيديو مش بيتكرر تلقائي.
4. سجّل صور من Unity ونتيجة تجربة جهاز Android متوسط بالعرض وزمن الفريم والحرارة والذاكرة. راجع اللوبي والتحدي والزرع والحصاد والوجبة بعد التحديث. أي مشكلة مؤكدة تتصلح وتتراجع قبل اعتماد النسخة.

## اختبار نسخة [6ef4385](https://github.com/mqindil/G1/commit/6ef4385aeb7856ba6fa1dc64fb91e58853a70fe1) • ١٥ ديسمبر

1. افتح GrowingStreetUnity في Unity 6000.0.58f2. ابدأ من Growing Street → Inspect Courtyard → LobbyPlay. جرّب 4:3 و16:9 و20:9. راجع تدوير حمزة والعتاد، السحب والإلغاء، الضغطة التانية والرجوع لكل معاينة. جرّب فتح التحدي وتمرير الموبايل بين اللاعبين.
2. امشِ من Bedroom للسلم والمطبخ وباب الجنينة. ارجع بالليل ولف الكاميرا. راجع ثبات السهم، خلو المسار ووقفة الرجلين ومسكة الإيد من المنظورين.
3. شغّل العروض السبعة من [دليل الاختبار](BUILD_GUIDE.md). وقّف كل عرض وأعد خطوة، اخرج من التطبيق وارجع له، وراجع النتيجة المتحركة. بعد Start Task لازم الطفل ينفّذ النشاط بنفسه. اختبر الحفظ المؤقت في Resume قبل تجربة ترقية حفظ قديم.
4. صوّر من تشغيل Unity فقط. سجّل الجهاز والنسخة وقياسات الأداء ومشاكل اللمس في TEST_REPORT.md. صاحب المشروع مسؤول عن الرفع اليدوي.

## مقارنة النسخة القديمة واختبارات الاستمرارية

1. [Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) نجح من `f46a9adf6a1af242f84d1604f590de4299e951df`. نزّل الناتج من Artifacts وافحص التوقيع وتوافق التحديث قبل التثبيت. جرّب على الموبايل وسجّل النتيجة في TEST_REPORT.md.
2. جرّب المشي للباب من الغرفة، الطريق بين الفيلا والحوض، الملقاط والفرز الخاطئ، إغلاق التطبيق وقطعة محمولة، المضخة وحدود الحوض والصنبور، ثم النوم وزيادة حجم الشتلة بعد أسابيع. بدّل المنظور وراجع تماس القدم واليد والحواف عند الالتفاف.
3. جرّب المسارات الثمانية واغلق التطبيق قبل وبعد التسليم. راجع لافتة ٥٠ ثم ٦٥ و٨٠ و٩٥ و١١٠، وبقاء الشجرة والمستوى التالي بعد إعادة الفتح. اختبر حفظًا قديمًا ٢/١٠، المرحلتين ٢ و٣ وتحدي لاعبين وتدوين ٧ أيام بالعربي والإنجليزي.
4. قِس الذاكرة وزمن الإطار والحرارة على جهاز متوسط بالعرض وراجع الإضاءة في الغرفة وليلًا. أي لقطات للمستخدم تكون من تشغيل اللعبة.

5. بدّل الأداة والطفل شايل المخلفات. راجع بقاء القطع في الشنطة ومشهد الري خلال الأسابيع. في حساب اختبار منفصل، اختبر تلف الحفظ الأساسي مرتين مع خطوة سليمة بينهما.

6. بعد الحصاد التالي تأكد من ظهور الكراسة والأصيصين عند المشتل، وبعد الوجبة راجع رسالة المصرف والخزان في السجل، ثم أغلق التطبيق وأعد فتحه. راجع الاقتراب من الصندوقين المتجاورين.

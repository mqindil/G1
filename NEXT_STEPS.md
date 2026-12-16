# نقطة الاستكمال

**V2 • NAV-01, STATE-01, CHOICE-02, MOTION-01 • from 83c4884** Recheck the final tree in a clean checkout. Run ReviewResume, RiverRecovery, StairRun and PatioRun in Unity. These player scenarios have only been compiled here.

**V2 • WORLD-02 • from 4dc6b1c** Re-run the clean integrated tests. On device capture NearCurb, FarCurb and NileWalk, inspect the bank, field legibility, traffic and cost with the actual shaders.

**V2 • UI-01, NAV-01, NAV-02 • from b871a97** Review low-rise village backdrop. In Unity exercise swipe, touch, expanded map, return, rotation and off-axis markers on the stairs and at the gate.

**V2 • CHOICE-01, CHOICE-02, FILM-01 • from bd23e7f** Run PumpDemo steps 1–4, PumpTransit, PumpRun, NileWalk, WaterRetry, RetryToPlant, ReviewTouch and ReviewResume. Check real grips, camera clearance and touch. Next refine HUD and route.

**V2 • WORLD-01 • from 9914f3f** Run NileRoute, NearCurb, FarCurb and NileWalk in a development player. Confirm the car stop, hinge, feet and crossing. Bind Dump to actual arrival.

**V2 • TOOL-01 • from bb0ba86** Walk the physical west gate and crossing. In Unity inspect both wrists through pickup, sorting, camera and tool switches.

**V2 • HOME-01, HOME-02, MOTION-01 • from 51f3de1** Inspect StairRun and all three Patio probes on device. Fit an ergonomic grabber to the measured wrist.

**V2 • STATE-01 • from ba6729d** Expand the stairwell and both bedrooms, then test the reported planter edge and grip.

## بعد [93f5ffb](https://github.com/mqindil/G1/commit/93f5ffb3aecf8adadcc7c3ee4c1e89b1dfc69622)

1. اسحب آخر نسخة من [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration). قارن مجلد اللعبة بسجل [التسليم](HANDOVER.md). افتح GrowingStreetUnity في Unity 6000.0.58f2 وراجع أول خطأ في Console لو ظهر.
2. من Growing Street → Inspect Courtyard شغّل ReviewTouch ثم RetryToPlant ثم FigPractice كل مرة لوحدها. راقب Replay وContinue بلمستين، رجوع التحكم، ست قطع محفوظة، خزان مقفول، وعدم ظهور مكافأة أو شجرة كبيرة بدري. جرّب إغلاق التطبيق والرجوع أثناء العرض وبعده على حساب اختبار.
3. شغّل FirstWalk وMapReturn ومشاهد التعريف بالعيلة. قارن صور اللوبي والخريطة بالحالة السابقة. تابع السهم الثابت على السلم وعند الباب. غيّر اتجاه الكاميرا واقفل GPS وافتحه.
4. راجع ملفات StairRun وPatioRun مع فيديو من الجنب. راقب القدمين والركب على الحواف. امشِ من الأوضتين والبلكونتين لحد الجنينة وارجع للسرير. راجع الكاميرا وورق الشجر والظلال ومسكة الأدوات من المنظورين.
5. جرّب PumpTransit وPumpRun، البوابة والكشك والمطل، وكل قرار بالترتيبين. كمّل الري والنوم والنمو والتسليمات لحد ١١٠ نقطة مرة واحدة. راجع الحفظ القديم والشنطة والمحصول وتحدي لاعبين.
6. سجّل الجهاز والدقة واللقطات والأداء الحقيقي والنتيجة في [سجل الاختبارات](TEST_REPORT.md). كل حالات الفحص في [دليل التشغيل](BUILD_GUIDE.md). البناء والرفع عند صاحب المشروع فقط.

---

**خطوات الإصدارات السابقة للرجوع ليها فقط**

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

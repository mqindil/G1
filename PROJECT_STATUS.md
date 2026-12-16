# Our Growing Street · 15 ديسمبر 2026

**V2 • NAV-01, STATE-01, CHOICE-02, MOTION-01 • from 83c4884** Checked the first turn from the actual player position against expanded footprints. Made the comparison redraw after repeated graphics losses. NileWalk now starts at the pump observation area. Added RiverRecovery through contextual Dump, retry, assisted pumping and planting. Out-and-back traces now reject incomplete travel. Device open.

**V2 • WORLD-02 • from 4dc6b1c** Grouped low rooftops near the river and varied setbacks around orchard lanes. Opened the sightline over the opposite bank with terraced strips, staggered trees and a distant tree belt. Kept the existing four batches, animated sailboats, materials, estate boundaries and number of balcony planting calls. Device open.

**V2 • UI-01, NAV-01, NAV-02 • from b871a97** Reframed the live orbit, kept other residents out of Play, compacted the carousel and HUD. Added floor plans, doorway and stair transfers, people and street symbols, thinner gold directions, tapered callouts and grid visibility shortcuts shared with guidance. Device open.

**V2 • CHOICE-01, CHOICE-02, FILM-01 • from bd23e7f** Both water decisions now derive a sealed symbol from the active save. Bottles keep the sorted tote. Dump requires an explicit action by the quay. A branch symbol, ripple, spreading plume, moving fish and care sequence share replay and retry logic. Added an adult trolley lesson and pump detail using the same equipment. Device open.

**V2 • WORLD-01 • from 9914f3f** Replaced the blocked west fence section with swinging leaves and a deck threshold. Added continuous walks, protected zebra, pedestrian priority, quay barrier and a true Nile destination. Kept the market gate and produce stall. Device open.

**V2 • TOOL-01 • from bb0ba86** Matched the packed right hand to a tilted D grip in both views. Added finger lever, articulated padded jaws and one grip-to-load offset for practice and film. Device open.

**V2 • HOME-01, HOME-02, MOTION-01 • from 51f3de1** Align both rear walls behind the staircase. Expand the house, guard and landing, reshape bedding and redirect both aisles. Keep crop beds non-walkable with a 319 mm boundary and tangent-limited controller requests. Add PatioSide and PatioFront. Device open.

**V2 • STATE-01 • from ba6729d** Guard nested playback, camera disposal, mobile graphics loss and re-entry after interruption. Add ReviewResume and record the owner’s V2 brief. Device open.

## التحديث التصحيحي على [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration)

آخر كود اتراجع من نسخة نظيفة هو [93f5ffb](https://github.com/mqindil/G1/commit/93f5ffb3aecf8adadcc7c3ee4c1e89b1dfc69622). [سجل التسليم](HANDOVER.md) فيه السبع مراحل والنتايج.

- اتوحّد استقبال اللمس في شاشة What If. الضغط المتكرر له استجابة واحدة، ولو العرض تعطل فيه رجوع للحفظ.
- اتعدلت الخريطة وإرشادات الطريق والبيت والبلكونات والجنينة ومسكة الأدوات وحركة الجد مع الخزان. التين بيتزرع في نفس الأرض بعد تنظيفها.
- نجحت فحوصات خارج Unity منها ١٣٠٠ مسار و٧٢٠ ترتيب لجمع المخلفات. تجربة اللعب على الموبايل لسه مطلوبة. ابدأ بـ ReviewTouch من [خطوات التحقق](NEXT_STEPS.md). البناء يدوي عند صاحب المشروع.

---

**سجل الإصدارات السابقة**

آخر كود اتراجع على فرع [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration) هو [b10e331](https://github.com/mqindil/G1/commit/b10e33188493f287e1908e9322cd22707b2b99b7). اتعملت التعديلات على نفس المشروع. [سجل الحفظ](HANDOVER.md) فيه كل مرحلة ورقمها.

- اتراجع المشي ومسكة الأدوات واتحسّنت موديلات الأسرة. البيت بقى فيه أوضتين ببلكونتين. المخلفات والمياه وزراعة التين بقوا في نفس منطقة الترميم.
- اتصلّح توقيت قراءة أول خطوة واستكمال تدريب الشنطة. اتضاف التعريف التدريجي وGPS والفرز المتحرك لكل نوع. الجد بيساعد في جمع المياه. القرار الصح بيعرض النتيجة ومقارنة «ماذا لو؟» والغلط بيرجّع الطفل لنقطة الاختيار.
- نجح الفحص الخارجي على نسخة نظيفة. صور Blender لفحص المجسمات بس. مفيش تجربة Unity أو موبايل ولا بناء سحابي جديد. [ابدأ باختبار السلم](NEXT_STEPS.md).

## النسخة السابقة

المرجع السابق لملفات اللعبة هو [6ef4385](https://github.com/mqindil/G1/commit/6ef4385aeb7856ba6fa1dc64fb91e58853a70fe1). اتطابق مع GitHub واتراجع من نسخة نظيفة. مفيش رفع على Unity. صاحب المشروع هيعمل البناء يدويًا.

- اتحدثت معاينات اللوبي، موديل حمزة، حركة السلم والأدوات، المطبخ والسفرة والجنينة. اتضافت عروض تفاعلية بإجمالي ٧ دروس و٢٩ خطوة.
- نجحت [الفحوص الخارجية](TEST_REPORT.md). صور Blender كانت لمراجعة المجسمات فقط. لسه مطلوب تشغيل Unity وتجربة الموبايل، خصوصًا اللمس ومسكة الأدوات والحفظ القديم.
- ابدأ من [الخطوة الجاية](NEXT_STEPS.md). سجل التعديلات على الفرع موجود في [التسليم](HANDOVER.md).

## سجل النسخ السابقة

- [Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) نجح من `f46a9adf6a1af242f84d1604f590de4299e951df` على Unity 6000.7.0f1. الناتج 38.37 MB والتجربة على الموبايل لسه مطلوبة.
- راجع [حالة التنفيذ](PROJECT_STATE.md) و[التسليم](HANDOVER.md) عند استئناف العمل من حساب آخر. أول نقطة استعادة للقصة هي `adff148`.
- F • فحص ٢٣ وجهة ومراجعة هندسية في Blender لخمس زوايا، مع تصحيح نقطة الوقوف وواجهة الكشك والغرفة. نجح تجميع السكربتات خارجيًا بتعريفي Android وWebGL ومراجع UnityEngine.Modules 2021.3.33. لم يتم اختبار Unity Play Mode أو الهاتف.
- E • واجهة القصة بالعربية والإنجليزية. الحفظ street.maadi.v1 منفصل عن أحواض الفاصوليا القديمة. إنهاء المهمتين يفتح المحطة الثانية دون إنقاص التقدم القديم.
- D • أربع قرارات بوجهات فعلية، مشاهد محاكاة مؤقتة وتسليم منفصل وخدمة خزان.
- C • تجهيز التربة والشتلة وري نظيف منفصل والغروب والعودة للغرفة ومشهد رعاية على مدار أسابيع.
- B • ست قطع فردية، ثلاث صوانٍ، ملقاط وقفازات وحقيبة، مشرف ومضخة وخزان. التحقق البرمجي خارجي.
- A • الغرفة والباب وتوجيه المسار وحفظ المهمات حتى وصول الحديقة. فحص منطق المهمتين خارج المحرر ناجح.

- [Android #11](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/11) نجح من `ccf75b0` على Unity 6000.7.0f1. حجم الناتج 38.39 MB. نقطة الرجوع `snapshot/android-11-ccf75b0`. فرع التطوير الجديد `feature/maadi-restoration` مبني على `aed1544`، وmain بقي على `ae2c2c2`.
- السابق [Android #10](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/10) بالكاش على Unity 6000.7.0f1 من [نقطة الرجوع 9e34dbc](https://github.com/mqindil/G1/tree/snapshot/android-10-9e34dbc).
- التحديث محفوظ في [wip/maadi-motion-11](https://github.com/mqindil/G1/tree/wip/maadi-motion-11) حتى [c60f9a9](https://github.com/mqindil/G1/commit/c60f9a9f2133d78e2b1f5fc3941e203437fbe52c). جرى ضبط الخطوة وأوزان مفاصل الولدين، والقبضة ونقطة خروج الماء والرؤية في المنظورين. صار للسوق واجهة وبائع خلف الكاونتر وموضع على الخريطة، وللنخيل سعف مجسّم.
- المتاح ١–٣. جدو يسأل عن التربة الرطبة وتيتة تربط العناية بالمحصول باختيار كمية تكفي في علبة قابلة لإعادة الاستخدام. سجل متابعة النبتة الحقيقية ٧ أيام اختياري في My Garden بمفتاح محلي `street.plantObservations` مستقل عن أيام اللعبة و`street.completedStages`.
- مرجع Growing Green Habits، ص ٦–٧ و٣١. تقسيم القصص الخمس لمحطتين لكل قصة اختيار تصميمي. ١–٢ البذرة والعناية، ٣–٤ الوجبة والسماد، ٥–٦ الإصلاح والتبرع، ٧–٨ الماء والكهرباء، ٩–١٠ حفظ البذور وتبادلها. ٤–١٠ مقفلة. اللعبة تساند أنشطة المعلّم للفئة ٧–١٢ سنة.
- نجحت فحوص C# خارج المحرر بتعريفي Android وWebGL، ودورة الزراعة والوجبة وإعادة المحاولة و٧٦ مساحة وفحص الأحذية عند الكاونتر. راجعنا المجسمات والقبضة برندر خارجي. ما زال التحقق من الحركة والإضاءة والأداء داخل اللعبة مطلوبًا.

## التشغيل والتصدير

- افتح `GrowingStreetUnity` في Unity 6 URP بإصدار `6000.0.58f2`. اختر Growing Street → Open Courtyard ثم Play. للفحص السريع من جذر المستودع شغّل `dotnet run --project GrowingStreetUnity/ArtSource/Checks/StrideTest.csproj -- GrowingStreetUnity/Assets/Resources/Maadi` باستخدام .NET 8.
- للموبايل استخدم Unity Cloud → Growing Street → Build Automation → Build History → Build → Default Android → Build مع الكاش. سجل رقم البناء ومراجعة المصدر.
- عند الحاجة للتصدير من المحرر، ثبّت دعم المنصة واختر Growing Street → Build Android APK أو Build WebGL Preview. قدّم مجلد الويب كاملًا عبر HTTP، بما فيه `index.html` و`Build/`.
- من داخل `GrowingStreetUnity` شغّل `python ArtSource/Checks/Space.py` لفحص المسافات. عند تعديل مجسّمات الشارع فقط أعد توليدها بـ `blender -b --python-exit-code 1 -P ArtSource/boulevard.py`.

- تصحيح الحفظ الاحتياطي وحمل المخلفات عند تبديل الأدوات وإمساك أداة الري في مشهد الأسابيع. الخريطة تعرض الحديقة مع بقاء فتح الباب يدويًا. مرّ اختبار جميع ترتيبات الجمع الـ٧٢٠ ورفض ١٤ حالة حفظ غير سليمة في الاختبار الخارجي.

- بعد أول حصاد لاحق، يظهر دفتر وأصيصان عند المشتل. يظهر أثر القرارات في السجل بعد الحصاد والوجبة. اختبار تقدّم الحفظ القديم لا يكشف النتيجة قبل نشاط لاحق.

- نجاح استرجاع مستقل لـ f46a9ad من GitHub وفحص ٣٨٠ ملف و١٧٠ معرّفًا وإعادة توليد النصوص العربية بلا فروق. راجع TEST_REPORT.

- اللوبي بخمس بطاقات ومعاينة قبل الفتح. اختبر السحب واللمس والرجوع على الموبايل.

- اختبر النزول والصعود والباب والنوم وثبات السهم والفرز بأي ترتيب. النسخة 12 تسبق التعديل.

- تعدّلت ملامح حمزة ووقفة اللوبي والسجادة بنفس الهيكل. الخطوة الجاية عروض المهام وفحص التشغيل.

- عروض التنظيف والمياه والشتلة والتدوير جاهزة في الكود. الخطوة الجاية إضافة مداخل فحص مستقلة عن حفظ اللاعب.

- نجحت اختبارات الكروت والوجهة والمهام وحفظ القصة خارجيًا. افتح Inspect Courtyard في Unity وابدأ بـ LobbyPlay. بناء 12 سابق للتعديل.

- أضفنا تربة مكشوفة وحامل للأداة من نفس الخامات. فحص المسار والحدود نجح، ولسه مطلوب اختبار Unity على الموبايل.

# Our Growing Street · 14 ديسمبر 2026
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

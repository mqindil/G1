# Our Growing Street · 14 ديسمبر 2026

- طلب [Android #10](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/10) بالكاش من `main` عند [9e34dbc](https://github.com/mqindil/G1/commit/9e34dbcc6fe218d7eb9c9e322d73d332b6d025f5). آخر رصد `Preparing builder` على Unity 6000.7.0f1، في انتظار رقم المراجعة. لا تكرر الطلب. لا توجد نتيجة نهائية بعد.
- آخر APK ناجح ومؤكد [Android #9](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/9) من `674365c`. [نقطة الرجوع](https://github.com/mqindil/G1/tree/snapshot/android-9-674365c).
- تحديث اللعبة على `main` تجمع تحسينات المشي واللمس والكاميرا وإمساك الأدوات مع بوابة بمفصلات وسوق وحنفية وأرضية حجرية وإضاءة للنباتات والشخصيات والنيل. يقرأ `Boulevard.cs` سبعة مجسّمات من `Boulevard.bytes`، ومصدرها `ArtSource/boulevard.py`.
- الزراعة والحصاد ثم الوجبة متاحة حتى ٣/١٠. الحفظ المحلي `street.completedStages` دون ترحيل. `MarketTrip` و`LunchRound` للسوق. `GardenOverview` و`DistrictMap` للخريطة. المراحل ٤–١٠ مبدئية.
- نجح تجميع C# خارج Unity بتعريفي Android وWebGL، وفحوص الحركة والأحذية والوجبة و٧٦ مساحة. روجعت ست زوايا برندر هندسي خارجي. اعتماد الإضاءة والتفاعل والأداء على أندرويد ما زال معلّقًا.

## التشغيل والتصدير

- افتح `GrowingStreetUnity` في Unity 6 URP بإصدار `6000.0.58f2`. اختر Growing Street → Open Courtyard ثم Play. للفحص السريع من جذر المستودع شغّل `dotnet run --project GrowingStreetUnity/ArtSource/Checks/StrideTest.csproj -- GrowingStreetUnity/Assets/Resources/Maadi` باستخدام .NET 8.
- للموبايل استخدم Unity Cloud → Growing Street → Build Automation → Build History → Build → Default Android → Build مع الكاش. سجل رقم البناء ومراجعة المصدر.
- عند الحاجة للتصدير من المحرر، ثبّت دعم المنصة واختر Growing Street → Build Android APK أو Build WebGL Preview. قدّم مجلد الويب كاملًا عبر HTTP، بما فيه `index.html` و`Build/`.

- من داخل `GrowingStreetUnity` شغّل `python ArtSource/Checks/Space.py` لفحص المسافات. عند تغيير المجسّمات فقط أعد توليدها بـ `blender -b --python-exit-code 1 -P ArtSource/boulevard.py`.

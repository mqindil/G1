# Our Growing Street · 13 ديسمبر 2026

- [Android #9](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/9) بدأ تجهيز بيئة البناء من `main`. رقم المراجعة لم يظهر في Unity بعد. آخر تعديل للعبة [674365c](https://github.com/mqindil/G1/commit/674365caf8dcee665e80dabab4713a7cca67aa7a). راجع حالة Unity قبل اعتبار الـAPK جاهزًا.
- آخر بناء ناجح مؤكد [Android #8](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/8). نقطة الرجوع [snapshot/android-8-f3fb8b0](https://github.com/mqindil/G1/tree/snapshot/android-8-f3fb8b0).
- المصدر يتيح الزرع والري والحصاد ثم سوق الفاكهة. `MarketTrip` يدير البوابة والواجهة، و`LunchRound` يفصل منطق تقليل هدر الطعام والبلاستيك عن Unity. يحفظ `street.completedStages` التقدم المحلي حتى ٣ من ١٠. المراحل ٤–١٠ تصوّر مبدئي.
- `GardenOverview` يعرض المشهد بكاميرته مع جزء من رسم `DistrictMap`. `StreetDetails` يحدد المواقع و`NeighbourhoodTraffic` يحرك السيارات. `FamilyWalk` يستخدم عينات KayKit المخبوزة وحل حركة القدمين حسب المسافة. أصول الوجوه والوجبات جاهزة في `Assets/Resources/Maadi`.
- نجحت فحوص C# خارج المحرر برموز Android وWebGL، و٩ مسارات للوجبات و٢١ ألف عينة حركة. لم يُختبر هذا التعديل في Play Mode أو على هاتف.

## التشغيل والتصدير

- افتح `GrowingStreetUnity` في Unity 6 URP بإصدار `6000.0.58f2`. اختر Growing Street → Open Courtyard ثم Play. للفحص السريع من جذر المستودع شغّل `dotnet run --project GrowingStreetUnity/ArtSource/Checks/StrideTest.csproj` باستخدام .NET 8.
- للموبايل استخدم Unity Cloud → Growing Street → Build Automation → Build History → Build → Default Android → Build مع الكاش. سجل رقم البناء ومراجعة المصدر.
- عند الحاجة للتصدير من المحرر، ثبّت دعم المنصة واختر Growing Street → Build Android APK أو Build WebGL Preview. قدّم مجلد الويب كاملًا عبر HTTP، بما فيه `index.html` و`Build/`.

# Project status

**MS-04 · Batch 8 · 1 January 2027**
Work on `feature/zar3a-ms04` under [V4](ZAR3A_V4_MASTER.md), [Appendix A](ZAR3A_V4_APPENDIX_A.md) and [later owner decisions](DECISIONS.md). Start with [HANDOVER.md](HANDOVER.md). [PR 4](https://github.com/mqindil/G1/pull/4) is a draft. Both connected Day 1 paths and cold restarts passed on [33db2be8](docs/ms04-review/batch-08/README.md). Review the new portraits and motion with the owner. A single free Android rebuild still requires approval. Keep GATE-04 open.

[Unity gallery and measurements](docs/ms04-review/batch-08/README.md) · [دليل تجربة الموبايل](docs/ms04-review/batch-08/phone.md)

---

## Historical archive through Batch 6

Earlier instructions, branch names, approvals and build links below describe their original dates. Use the current handover for decisions.

# Zar3a / Our Growing Street · 1 Jan 2027

**MS-04 · batch 6 · open** · [Draft PR 4](https://github.com/mqindil/G1/pull/4) · [Unity comparisons](docs/ms04-review/batch-06/README.md) · [مراجعة بالمصري](docs/ms04-review/batch-06/phone.md)

The working branch is `feature/zar3a-ms04` against `feature/zar3a-ms01`. Day 1 passed two connected Linux runs, including the post-C02 save. Review the phone report and voice playback before advancing. No additional Android package was built for this batch.

## Previous milestones

**PR 2 review** [Latest title and courtyard, Arabic typography and all 27 visual checks](docs/ms-02-review.md). GATE-02 remains open. The approved selection layouts, Hamza and the environment are unchanged.

**MS-02 before approval.** Owner confirmed the MS-01 APK opens and requested progression. [GATE-01 accepted](docs/ms-01-report.md). [Storage batch, tests and remaining device checks](docs/ms-02-save.md). [Profile, lobby and stair footage](docs/ms-02-profile.md) from the Linux player with synthetic input. [Draft PR 2](https://github.com/mqindil/G1/pull/2) on feature/zar3a-ms02 from bf33c6b. [Inventory and journal](docs/ms-02-inventory.md) now use bilingual uGUI. [Map controls and mission banner](docs/ms-02-map.md) now use uGUI. [Mission minimap, route and player markers](docs/ms-02-radar.md) now use a runtime uGUI mesh. [Onboarding and full-map station labels](docs/ms-02-guide.md) use uGUI. [Family introductions and guide arrows](docs/ms-02-family.md) use uGUI. [Contextual tool hints, door leader and offline .NET checks](docs/ms-02-tools.md) verified. [Lesson controls, projected captions and three mission tools](docs/ms-02-lessons.md) verified in the Linux player. [Anchored cup plant, open bin, bilingual sorting and post-cover watering](docs/ms-02-reuse.md) verified in the Linux player. [MS-02 and VP-01 review](docs/ms-02-vp-01.md) covers the uGUI title, language, grade, courtyard, decision screens and remaining HUD, renderer settings, lighting and outstanding visual checks. This replaces the earlier profile screenshots for visual review. Android verification and owner acceptance remain open. No new APK. The installed MS-01 build excludes these changes. V4 and Appendix A govern the next steps.

## Prior status (historical)

# Our Growing Street · 18 ديسمبر 2026

**18 Dec · [Maadi walk](docs/maadi-pupil-review.md)** اتعدّل توزيع أوضة الولاد ومدخل السوق ومسار الورشة واتربط طول حمزة بالصف. تجربة الموبايل لسه مطلوبة.

**18 Dec · Street and lobby** Six shared Blender sections packed and wired into CourtyardArt and Bedroom. Mirrored Arabic lobby tabs, twelve progress segments and separate Continue and Free garden actions after the meal. Source and offline probes passed. Visual acceptance remains open. See [handover](HANDOVER.md).

**18 Dec · WebGL #1** Confirmed bfc7a18 on the feature branch in Unity Cloud G2. New Cloud profile identifier follows 5d22c75. See [build audit](HANDOVER.md). Actual gameplay and final visuals open.

**18 Dec · C12** Delayed and blocked visitor handling added after a5295d7. [Test steps](docs/stations.md#c12--exchange-the-labelled-envelope-and-visit-again). Still awaiting real Unity verification.

**18 Dec · C01** Garden change linked to actual sorting, digging and morning progress. [Checkpoint](HANDOVER.md). Visual acceptance open.

**18 Dec · Web** Recovered branch at bfc7a18. [Source audit](HANDOVER.md) and clean WebGL packaging added. December 18 player identity still unverified.

**18 December 2026 · Last source `8e0d5a36c2ee18304e59fd0ffcb4d9dec99ef6bd`** on `feature/maadi-restoration`. C02 and C03 feedback, C04–12 world actions and role checks are pushed. Source and offline tests only. Full station acceptance, reliable post-meal cold recovery and final art are open. [Exact ledger](HANDOVER.md) and [validation](TEST_REPORT.md). The older Android 11 label at 6b397ef is historical. No stable device build confirmed for this code.

**18 Dec · C06 source `4455e4a3bc1a173904757e21b072f72a59567698`** on the feature/maadi-restoration line. C05 world feedback and C06 physical packing now follow station choices. [Latest code, proof, test limits and next step](HANDOVER.md). No Unity, phone or new platform build result.

**18 Dec · Source checkpoint `328b5ee6889c719aba68083f838c589e5b6e0bf6`** on `feature/maadi-restoration`. Profile repair, four cast meshes, C04 bench, twelve map callouts and home clearances pushed. See [handover](HANDOVER.md) for evidence and gaps. Offline checks only. No platform build or visual approval.

**18 Dec · Profile recovery** Verified feature/maadi-restoration at `e8ddf2ca36b9e7b616be68c786f1c719cb0316c3` before this change. C12, all twelve directory entries, profile and cast guards already exist. Fixed partial preference recovery and isolated inspection defaults. In 24 simulated profile and card paths, 144 partial or invalid preference cases passed. PhoneUI, SaveProbe and ReviewProbe passed offline. No Unity or phone run.

**18 Dec · Corrections** Owner rejected the tested visuals. APK identity unknown. Corrected first launch, text rendering and cast safeguards in source. [Checklist](docs/visual.md#rejected-visual-baseline-and-correction-checklist)

**18 December 2026 · Environment** — Environment source and offline reviews follow 0214f34. Runtime visual approval is pending. [Environment checkpoint](docs/visual.md#environment-references)

**18 December 2026 · Characters** — Character batch follows f516ed1. Check model renders and unresolved visual differences before acceptance. [Character checkpoint](docs/visual.md#character-sheets)

**18 December · Current** — [Visual implementation and pending capture](docs/visual.md). Keep the station ledger for C01–C12.
**17 December · V2** — C12 and the C04 repair ID are restored in source. Unity and phone acceptance remain open. [Recovery, evidence and phone checks](docs/stations.md#c12--exchange-the-labelled-envelope-and-visit-again). Earlier plans below are historical.

**Current · 17 December 2026** — Follow the [ordered work, verification and phone checks](docs/phone-review.md) and [local diagnostics build guide](BUILD_GUIDE.md). Earlier plans below are historical. No Unity Cloud or phone acceptance assumed.

## 17 December 2026 · What If recovery

اشتغلنا على استرجاع «ماذا لو؟» في d4889dd64 بعد 1b14a0e. لو صورة ما ظهرتش، الكارت يفضل شغال برمز. لو إعادة العرض تعطلت، يرجع للمقارنة أو للاختيار اللي الطفل حدده. لو العرض الأول نفسه فشل، يرجع لصفحة اللعب لاستكمال آخر نقطة سليمة. اختبارات معزولة فقط. لسه محتاجين جهاز بناء وتجربة أندرويد. مفيش تغيير في الحفظ أو المشاهد، ومشروع الفيديو خارج الأولويات الحالية.

## Archived plastic preview • base 2a647521d

Prepared an editor-only, three-shot plastic consequence at 10 seconds using the real Nile assets and Timeline/Cinemachine. Recorder and exact Unity camera PNG export are provided. Unity Editor unavailable; no real preview frames/video or approval. See [capture and approval instructions](docs/plastic-film-preview.md).

## V3 • NILE • moving boats and river review • parent 39d373dc9

After 02089e962 (pump) and 39d373dc9 (fig), both feluccas follow separate loops with their bows facing forward. Added bench supports. Fish now turn continuously away from pollution and keep their last pose during result capture. Run NileWalk and RiverRecovery in Unity URP first. Inspect both boats through a full 83-second cycle. Confirm fish continuity into the result photo for plastic and wastewater. Exercise Replay, Continue, retry, resume and RetryToPlant, followed by FigPractice, PumpTransit, PumpRun, map and house checks. Do not initiate cloud builds.

## V3 • FIG • root clearance • parent 02089e962

After the pump correction in 02089e962, shifted the cover stroke away from exposed roots, turned soil particles inward, aligned the sapling before release and pushed the lesson camera in during the stroke. [Blender planting study](docs/validation/fig-cover.jpg). Play FigPractice in both camera modes, watch placement through watering, then try RetryToPlant, PumpDemo, PumpTransit and PumpRun. Check the close-up and controls on a phone. Retain the earlier map, home and What If runtime checklist.

## V3 • PUMP • service trolley • parent 5c80fd0b9

Moved the stored intake clear of the motor, smoothed two turns, added a screened intake and synchronized paused trolley poses with the lesson clock. See [isolated trolley views](docs/validation/pump-hose.jpg). Run PumpDemo, PumpTransit and PumpRun in Unity. Pause, step back to the trolley shot, resume and watch the handle, feet, puddle and hose during collection and retraction. Check FigPractice next.

## V3 • HOME-01 • HOME-02 • parent 11160745d

Replaced overlapping rugs with a single edged mat. Hung pleated curtains clear of both balcony doors and added supports for the ceiling and bedside lamps. Run GrandparentsRoom, BrothersBalcony, GrandparentsBalcony and StairRun in Unity. Also run MapReturn, GardenGPS, ReviewResume, FinalReview and RetryToPlant before phone acceptance.

## V3 • STATE-01 • FILM-01 • parent 6c86aa2a8

Optional comparison thumbnail exceptions and stalls now fall back to an icon. A failed required film still returns to its unconsumed checkpoint. Removed the duplicate route rebuild on review resume. From GrowingStreetUnity run python ArtSource/Checks/ReviewProbe.py with .NET 8 on PATH. In a Unity development player run ReviewResume, ReviewTouch, FinalReview and RetryToPlant. Check background/resume during still repair, Continue and the next playable objective.

## V3 • MAP-01 • STATE-01 • parent 177f48596

The lobby map now uses the actual resume position, draws the current story route and restores the display pose on exit. Pending comparisons take precedence over later stage unlocks, including legacy progress counters. Run MapReturn from a fresh profile and FinalReview from the terminal checkpoint. Check returning to Play, comparison completion, inventory and preserved earned stages.

## V3 • STATE-01 • FILM-01 • UX-01 • parent 54412a4eb

Optional replay of a viewed consequence now returns to the same neutral choice and selection. Added road, river and call icons for the thumbnail and missing-image paths. No save schema or scoring changes. Start with WaterRetry and RetryDelivery in Unity development mode. These now dispatch Replay and check selection, memory and saved JSON. Next ReviewResume, ReviewPaper, ReviewPlastic, ReviewDrain, ReviewTank and RetryToPlant. Then GardenGPS, MapReturn, MapResume and StairRun. See TEST_REPORT for offline coverage.

## V3 • MAP-01 • MAP-02 • NAV-01 • HOME-02 • parent 006f84369

Added pinch focus and shared heading, corrected map-edge bearings, narrow layouts and marker orientation. Extended the existing survey and ground mesh to later single-player garden beds, tap and stall. Reframed ordinary chase camera and increased close-body hiding distance. Run MapReturn, MapResume, GardenGPS, DoorMarker and StairRun at 4:3 and 20:9 in a development player. Check off-centre pinch, first/third person, route toggles and the market gate. Then run ReviewResume and RetryToPlant.

## V3 • STATE-01 • parent 4732a4fab

Keep Replay and Continue responsive during picture repair. Limit retries to two per comparison and clean up failed cameras. Run ReviewResume and release Continue while the pictures rebuild. Repeat with Replay and each disposal branch on Android.

## V3 • PLANT-01 • UX-01

Move the planting camera across the trowel, leave a wider margin on narrow displays and track the descending root ball. Reduce clods that hid the blade. Only label the final result with Start Task. See [checks](TEST_REPORT.md).

## V3 • WORLD-01

Reshape both feluccas in the existing west mesh with submerged tapered hulls, painted gunwales, bench seats and split lateen sails. Separate opposite headings, fill two vacant field boundaries, shorten water strips and add a low amplitude directional ripple to the existing distance shader. See [checks](TEST_REPORT.md).

## V3 • FILM-01 • FILM-02 • STATE-01

Stage the isolated clinic with the existing visitor and care worker skins, a seated floor-constrained pose, supportive shoulder gesture and a furnished treatment room. Link rain to the blocked drain, animate the retreating shoal, float bottles at the waterline and dissipate smoke. In-engine playback stays offline. No encoded-video dependency. See [checks](TEST_REPORT.md).

## V3 • PUMP-01

Keep tank, motor, gauge, controls, wheels and reel on the same trolley from storage through collection. Roll wheel hubs with travel and turn, unwind the inlet down to the actual pool, animate reflections and use the family supervisor in the lesson. Restore his pose and location on exit. See [checks](TEST_REPORT.md).

## V3 • GARDEN-01 • PLANT-01

Read the fig anchor on demand from the live plot. Reuse the same soil boundary, root clump, trowel, lifted earth and covering motion for demonstration and practice. Show the tool before digging. See [checks](TEST_REPORT.md).

## V3 • HOME-01 • HOME-02 • NAV-01

Widened the home from 7.53 to 8.48 m, opened both bedroom aisles, remounted the art, moved foliage, kept the market flags and adjusted collision-aware camera recovery. Closed gate bypasses and checked straight route segments against actual footprints. See [checks](TEST_REPORT.md).

## V3 • MAP-01 • MAP-02 • NAV-01

Live village overview in lobby and gameplay with drag, pinch, recenter, stage directory and GPS. Local radar and solid room-side door arrow. Removed the misleading screen-space chevron. See [checks](TEST_REPORT.md).

## V3 • STATE-01 • GARDEN-01 • UX-01

Isolated later crops, their colliders and foot constraints. Added film pause, loss-tolerant comparisons, branch traces and lesson icons. See [checks](TEST_REPORT.md).

## تحديث V2 على [فرع التطوير](https://github.com/mqindil/G1/tree/feature/maadi-restoration)

آخر كود اتفحص من نسخة نظيفة هو [9f6ca93](https://github.com/mqindil/G1/commit/9f6ca9303e604dff4569ecccc4eac511be8250b1). التعديلات شملت استرجاع القرار، البيت والسلم، حركة حمزة وقبضة الملقاط، طريق النيل والعبور، المضخة، اللوبي والخريطة. كل بنود [المتابعة](ROADMAP.md) محتاجة تجربة فعلية. [نتائج الفحص](TEST_REPORT.md) بتفرّق بين اختبار الكود والمعاينات الهندسية وتجربة الموبايل.

ما اتعملش بناء أو رفع على Unity. حالة Android #12 تحت تخص نسخة أقدم. أول تجربة في Unity هي ReviewTouch وبعدها ReviewResume وRiverRecovery. [خطوات التنفيذ](NEXT_STEPS.md).

## التحديث التصحيحي السابق على [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration)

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

# ملحق A لوثيقة «زرعة» V4 — إضافات تنفيذية مختصرة
> ملحق لـ `ZAR3A_V4_MASTER.md`، وليس V5. V4 تظل المرجع، والملحق يصحّحها فقط حيث كُتب «تصحيح لـ V4».
> 29 ديسمبر 2026 · `mqindil/G1` (Public) · المسار: مجاني بالكامل (GitHub Actions + GameCI + Headless Blender) · المستخدم من الهاتف فقط.
> فحصت المستودع قراءةً فقط عند `main@ae2c2c2`. ما لم يُجرَّب عمليًا مكتوب أمامه **«غير مُختبَر»**.

---

## `APX-01` | حماية بيانات الحفظ السابقة وترحيلها بأمان

**الحالي (مؤكَّد بالقراءة):** الحفظ كله في `PlayerPrefs` بدون حقل إصدار. المفاتيح:
| المفتاح | الملف | ملاحظة |
|---|---|---|
| `bed0..bed2` | `GardenGame.cs`, `MaadiLobby.cs`, `AdventureScreens.cs` | حالة الأحواض 0–6 |
| `water`, `seeds`, `day`, `harvest` | `GardenGame.cs` | `seeds`=3 و`day`=1 افتراضيًا |
| `street.completedStages` | `GardenGame.Save()`, `AdventureScreens.LoadAdventure()` | لو غائب يُستنتج من `harvest`/`bed*`، ومحدود بـ 0–3 |
| `street.language` | `AdventureScreens.cs` | 1 = عربي |
| `street.maadiLanguage` | `AdventureScreens.cs` | لو غائب يُصفَّر الاختيار إلى الإنجليزية مرة واحدة |

على أندرويد يوجد الملف في `/data/data/<pkg>/shared_prefs/<pkg>.v2.playerprefs.xml` (توثيق Unity 6000.0).

**قواعد الترحيل (التنفيذ في `MS-02`، و`MS-01` يجرد المفاتيح فقط):**
1. **لا تغيّر `applicationIdentifier`** ولا `companyName`/`productName`؛ مسار `persistentDataPath` مشتق من الـ Bundle ID (موثّق)، فتغييره يفصل اللعبة عن حفظ الطفل.
2. **نسخة احتياطية أولًا:** صدّر المفاتيح الثمانية بقيمها الخام إلى `legacy_playerprefs_backup.json` قبل أي كتابة. لا تحذف أي مفتاح قديم أبدًا.
3. **الإصدار:** `zar3a_save.json` (`SYS-03`) يحتوي `schemaVersion` (يبدأ بـ 2) و`migratedFrom` و`checksum`.
4. **Idempotent:** لو الملف الجديد موجود وسليم لا يُعاد الترحيل. الكتابة ذرّية (`.tmp` ← تحقق ← استبدال مع `.bak`). تشغيل الترحيل مرتين يعطي نفس النتيجة.
5. **اللغة:** احترم قاعدة `street.maadiLanguage` الحالية حتى لا تتغير لغة لاعب عائد فجأة.
6. **Rollback:** ملف جديد تالف ← `.bak` ← `legacy_playerprefs_backup.json` ← القيم الافتراضية، برسالة لطيفة. النسخة القديمة تظل تقرأ `PlayerPrefs` لأنها باقية.
7. لا حفظ أثناء `What If` (`IsWhatIfPreview`).

**اختبارات EditMode:** لاعب جديد · حفظ قديم كامل · حفظ قديم بلا `street.completedStages` · ترحيل مرتين · JSON تالف مع `.bak` سليم · الاثنان تالفان مع وجود النسخة القديمة · `.tmp` ناقص بعد انقطاع · `What If` لا يغيّر شيئًا.

**تصحيح لـ V4 (`SYS-03`):** عبارة «`allowBackup="false"` **معًا** مع `dataExtractionRules`» غير دقيقة. حسب توثيق Android:
- `allowBackup="false"` يعطّل النسخ السحابي، لكن مع targetSdk 31+ قد لا يعطّل النقل من جهاز لجهاز عند بعض الشركات.
- targetSdk 31+ يحتاج `dataExtractionRules` (قسما `cloud-backup` و`device-transfer`) **وأيضًا** `fullBackupContent` لأجهزة Android 11 وأقدم.
- **التوصية:** لا تعطّل النسخ الاحتياطي خوفًا من ملف تالف، لأن الطفل قد يفقد تقدمه عند تغيير الهاتف. الأفضل إبقاؤه والاعتماد على `checksum` و`.bak`. القرار للمالك، ولا شيء من هذا يُنفَّذ في `MS-01`.

---

## `APX-02` | اختبار الإضاءة الديناميكية مقابل المخبوزة

**لماذا:** `ART-03` يعتمد Baked Lightmaps + Light Probes، لكن `ART-02` فيه 4 أوقات إضاءة والخَبز ثابت لوقت واحد، و`DayCycle.cs` يغيّر الإضاءة وقت التشغيل. كذلك إعدادات URP غير محفوظة في المستودع؛ `StreetRenderSetup.cs` يولّدها عند فتح المحرر. القرار بعد القياس في `MS-03`.

**النسخ (نفس الكاميرات ونفس مسار المشي):**
- `L-DYN`: شمس ديناميكية + ظلال Realtime (الحالي).
- `L-BAKE`: Lightmaps لكل وقت من الأربعة + Light Probes + شمس Mixed للشخصيات.
- `L-MIX`: خَبز للثابت + ظلال ديناميكية أقل دقة + تغيير لون الشمس واتجاهها.

**المقاييس:** متوسط FPS · زمن الإطار (الوسيط وp95) · Draw Calls/Batches · SetPass · Triangles · الذاكرة · حجم APK · زمن التحميل · لقطات لكل وقت إضاءة.

**الالتقاط:** الحكم هو **الهاتف**: Development Build وسكربت يكتب CSV لزمن الإطارات والذاكرة في `persistentDataPath` بزر تشخيص مخفي، والمالك يرسل الملف. CI يقارن Draw Calls وTriangles فقط، **ولا يقيس FPS** لأن رندره برمجي.

**النجاح (30 FPS):** متوسط ≥ 28 · p95 ≤ 33.3 ms · Draw Calls ≤ 150 · Tris ≤ 220K · ذاكرة الرسوم ≤ 300 MB. رقم 25 ms في `ART-03` هدف مريح وليس حد الرسوب. لا تُختار نسخة أسرع لو فقدت دفء الإضاءة في لقطات الموافقة.

**تعارض مسجّل:** `GardenGame.cs` يضبط `Application.targetFrameRate = 60`. لا يُغيَّر في `MS-01`، ويُعرض على المالك قبل `MS-03`.

---

## `APX-03` | تفعيل Unity Personal وGameCI من الهاتف

**تصحيح جوهري لـ V4 (`ENV-02`, `ENV-05` #1):** V4 تطلب إنشاء `Unity_lic.ulf` مرة واحدة عبر Unity Hub على خادم أو كمبيوتر مستعار. هذا لم يعد متاحًا للحساب المجاني:
- دعم Unity: «Unity no longer supports manual activation of Personal seats, which require online sign-in»، والتفعيل بسطر الأوامر لا يدعم Personal.
- كود GameCI الحالي (`game-ci/cli`، وضع `personal` منذ `v0.1.56` في 9 سبتمبر 2026) يقول إن `.ulf` «can no longer be obtained at all on a free account»، ويفعّل Personal مباشرة بحساب Unity.

صفحة GameCI الحالية https://game.ci/docs/github/activation ما زالت تصف `.ulf` عبر Hub، فهي متأخرة عن الكود. والصفحة القديمة https://game.ci/docs/3/github/activation/ تعرض طريقة `.alf` وتذكر أن Unity أوقفت التفعيل اليدوي لـ Personal.

**الطريقة المجانية المقترحة — غير مُختبَرة على هذا المشروع:**
1. استخدم `game-ci/unity-test-runner@v4` و`game-ci/unity-builder@v6` (مبنيان على `game-ci/cli`). تجنّب `unity-builder@v4` لأنه يحتاج `UNITY_LICENSE`.
2. ثبّت `cliVersion` على إصدار محدد (مثل `v0.1.86`) بدل `latest`.
3. Secrets: `UNITY_EMAIL` و`UNITY_PASSWORD` فقط. بدون `UNITY_LICENSE` أو `UNITY_SERIAL`.
4. الحساب ببريد وكلمة مرور Unity ID، وليس دخول Google/Apple/Facebook، و2FA مغلق لأن التفعيل بدون شاشة لا يرد على طلب التحقق. يُفضَّل حساب مخصص للـ CI.
5. مقعد Personal يُحجز ويُرجَع تلقائيًا. عند خطأ المقاعد راجع https://id.unity.com.
6. شغّل Workflow واحدًا: نجاح التفعيل وظهور `Requesting activation (personal license via Unity account)` في السجل يثبت الطريقة.

**من متصفح الهاتف:** إنشاء الحساب وضبط كلمة المرور و2FA، وإضافة Secrets (المستودع ← Settings ← Secrets and variables ← Actions ← New repository secret)، وتشغيل Workflows ومتابعتها. **يحتاج سطح مكتب:** فقط لو فشلت طريقة الحساب، وحينها يلزم Hub على كمبيوتر أو خادم بموافقة المالك.

**حماية الأسرار:** GitHub Secrets فقط، ولا طباعة ولا رفع في artifacts. لا تشغّل Unity على `pull_request_target` لأن PR من fork لا يحصل على الأسرار في الوضع العادي، وهذا الوضع قد يعرّضها. راجع محتوى أي artifact قبل رفعه.

---

## `APX-04` | التحقق من المعاينة البصرية الفعلية

**مؤكَّد من الكود:** صورة GameCI (`game-ci/docker`) تشغّل المحرر بـ `xvfb-run … -batchmode`، وسكربتا الاختبار والبناء على Ubuntu في `game-ci/cli` لا يضيفان `-nographics`. لكن الصورة تثبّت `libglu1` و`mesa-vulkan-drivers`، ولم أتحقق من عمل OpenGL البرمجي (llvmpipe) مع URP: **غير مُختبَر**.

**الإثبات في `MS-01`:**
1. سجّل `SystemInfo.graphicsDeviceType/Name/Version` مع كل لقطة.
2. التقط من كاميرا في PlayMode إلى `RenderTexture` ثم `ReadPixels` إلى PNG.
3. افحص آليًا نسبة البكسلات السوداء أو ذات اللون الواحد ومتوسط السطوع، واكتب النتيجة في ملف.
4. 3 لقطات على الأقل من `Courtyard` الحالي (افتراضية، قريبة، الواجهة الحالية كما هي).
5. ارفع artifact، وانسخ الصور إلى `ci-evidence/` في فرع الـ PR ليفتحها المالك من متصفح الهاتف بدون فك ZIP.

**Blender:** `blender -b` مع **Cycles CPU** هو المضمون بدون GPU. Eevee يدعم الرندر بدون شاشة على Linux منذ 3.4 لكنه يحتاج سياق OpenGL/EGL، فهو بديل اختياري. اختبار `ENV-05` #3: مكعب مضاء، صورة غير سوداء.

**شروط `GATE-01`:** Job أخضر + APK ناجح + سجل بلا أخطاء Compile/Exceptions + صورة Unity غير سوداء فيها محتوى معروف من `Courtyard` + صورة Blender غير سوداء + لقطة عربي RTL متصل وإنجليزي من مشهد اختبار معزول + المالك يثبّت APK ويفتحه.

**لو ظهرت صور URP سوداء (بالترتيب، مجانًا):**
1. تأكد من عدم وجود `-nographics` ومن `xvfb-run -a`.
2. جرّب `-force-glcore` ثم `-force-vulkan` (lavapipe).
3. `customImage` تضيف `libgl1-mesa-dri` و`libglx-mesa0`.
4. ابنِ Linux64 Development وشغّله تحت `xvfb-run`.
5. التقط من RenderTexture بإعداد URP بدون Post-processing للتشخيص.
6. لو فشل الكل: APK من Unity Build Automation الموجود، والمالك يصوّر شاشة هاتفه. معاينة حقيقية لكنها أبطأ، وتُسجَّل كقيد.

---

## `APX-05` | خطة تنفيذ مستقلة عن نموذج الذكاء الاصطناعي

**المصدر الوحيد للقواعد:** `AGENTS.md` في الجذر. هو موجود حاليًا، ويُحدَّث في `MS-01` ليطابق V4 وهذا الملحق مع إبقاء قواعد المستودع غير المتعارضة. ملاحظة: النسخة الحالية تقول «الإنجليزية هي الافتراضية والعربية اختيارية»، وهذا يتعارض مع `UI-02` في V4 (اختيار اللاعب بين عربي كامل وإنجليزي كامل).

**ما يقرؤه كل أداة (تم التحقق):**
| الأداة | الملف | المصدر |
|---|---|---|
| Codex / OpenAI | `AGENTS.md` | https://agents.md/ (تذكر Codex). دعم Astra تحديدًا لم يُتحقق منه مباشرة |
| Claude Code | `CLAUDE.md` أو `AGENTS.md` | https://code.claude.com/docs/en/memory |
| Cursor | `AGENTS.md` و`.cursor/rules` | https://agents.md/ تذكر Cursor |
| Grok Build | `AGENTS.md` و`.cursor/rules/*.mdc` | https://docs.grok.com/build/features/project-rules |
| Google Antigravity | `AGENTS.md` أو `GEMINI.md` | https://antigravity.google/docs/rules/ |

**محولات رقيقة (اختيارية):** `CLAUDE.md` و`GEMINI.md` بسطر واحد: «Read and follow /AGENTS.md and PROJECT_STATUS.md». لا تكرر القواعد حتى لا تتضارب النسخ.

**بطاقة المهمة:** المعرّف (`MS-01`/`GATE-01`) · الهدف · الملفات المسموحة · الممنوعات · التحقق · الأدلة · صيغة التقرير.

**تعريف الإنجاز:** بنود البوابة مثبتة بروابط · لا تغيير خارج النطاق · لا أسرار · `PROJECT_STATUS.md` محدّث.

**الأدلة:** رابط تشغيل Workflow + روابط الصور + ملخص السجل + نتائج الاختبارات. لا «تم» بدون رابط.

**بدون مزايا خاصة بنموذج:** لا MCP حي ولا ذاكرة دائمة مفترضة. الحلقة: Push ← CI ← قراءة الصور والسجلات ← إصلاح ← Push.

---

## المصادر التي فُتحت
https://game.ci/docs/github/activation · https://game.ci/docs/3/github/activation/ · https://game.ci/docs/troubleshooting/common-issues · https://github.com/game-ci/cli · https://github.com/game-ci/docker · https://github.com/game-ci/unity-builder · https://support.unity.com/hc/en-us/articles/4401914348436 · https://docs.unity3d.com/6000.1/Documentation/Manual/ManagingYourUnityLicense.html · https://developer.android.com/identity/data/autobackup · https://docs.unity3d.com/6000.0/Documentation/ScriptReference/PlayerPrefs.html · https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Application-persistentDataPath.html · https://docs.blender.org/manual/en/latest/advanced/command_line/arguments.html · https://agents.md/ · https://code.claude.com/docs/en/memory · https://docs.grok.com/build/features/project-rules · https://antigravity.google/docs/rules/

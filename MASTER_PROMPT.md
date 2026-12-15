# Our Growing Street • Master instructions

This file preserves the owner briefs in order. The latest two-part development update and its execution override are at the end. They take precedence on the points they change. Keep future approved amendments dated and append-only. Related inherited design choices and implementation assumptions are distinguished in DECISIONS.md. Internal tools, private data, account credentials and session metadata are outside the project brief.

## Original continuation brief

Our Growing Street — Project Continuation & Level 1 Implementation

هذه المحادثة امتداد لمحادثة تطوير المشروع السابقة، التي توقفت بسبب الوصول إلى الحد الأقصى لطول المحادثة، بعد بدء تنفيذ تعليمات القصة الجديدة بدقائق قليلة.

1. استرجاع المشروع

المشروع موجود على GitHub في مستودع G1، ويستخدم Unity 6 URP.

- راجع أحدث Commits والفروع وحالة main.
- اقرأ AGENTS.md وPROJECT_STATUS.md وNEXT_STEPS.md وأي ملفات توثيق أخرى.
- حدد آخر حالة فعلية للمشروع وآخر إصدار APK.
- تحقق من التعديلات التي حُفظت قبل توقف المحادثة السابقة.
- استكمل العمل المتبقي فقط.
- لا تبدأ مشروعًا جديدًا ولا تعد تنفيذ الأنظمة الموجودة.

اعتبر المشروع الحالي المصدر الأساسي لجميع الإنجازات السابقة.

2. الجودة المطلوبة

حافظ على جميع الإنجازات السابقة، بما يشمل الشخصيات والجرافيك والأنيميشن والأدوات والحقيبة واللوبي والخريطة والبيئة والأنظمة والتفاعلات.

استفد من المنهج الفني والهندسي الذي حققنا به نتيجة بصرية ناجحة في تجربة Three.js السابقة، ولكن استمر في تطوير مشروع Unity الأساسي.

استغل أقصى قدراتك الفنية والهندسية والإبداعية، واستهدف جودة الألعاب التجارية الاحترافية بما يتناسب مع الهواتف المستهدفة.

اهتم بالجرافيك والشخصيات والحركة والكاميرا والإضاءة والخامات والظلال والتفاصيل والواقعية، واكتشف بنفسك نقاط الضعف الأخرى دون التقيد فقط بالملاحظات المذكورة.

3. فلسفة اللعبة الجديدة

اللعبة موجهة لتلاميذ المرحلة الابتدائية، وتقدم مفاهيم الاستدامة من خلال قصة مترابطة وعالم ثلاثي الأبعاد تفاعلي.

استفد من أسلوب GTA في حرية الحركة ونظام المهام وتحديد الوجهات على الخريطة والتنقل والتفاعل مع البيئة والإخراج السينمائي.

التعليم يكون من خلال:

- Motion Graphics.
- Animated Visual Tutorials.
- Learning by Doing.
- Decision-Based Learning.
- Cause and Effect.
- Mastery-Based Progression.
- Persistent World.
- Dynamic Waypoints.

لا تعتمد على المحاضرات أو الحوارات التعليمية الطويلة. اجعل الطفل يتعلم من خلال المشاهدة والممارسة واتخاذ القرارات.

4. المستوى الأول — Mission 01: Garden Restoration & Tree Planting

بداية القصة

يبدأ الطفل داخل غرفته في المنزل باعتباره طفلًا عاديًا.

يستطيع التحكم في شخصيته والتحرك بحرية.

تظهر أول مهمة:

Go to the Garden.

تظهر علامة الحديقة على الخريطة المصغرة ومسار الوصول إليها.

يتحرك الطفل بنفسه ويفتح الباب ويخرج من المنزل ويتوجه إلى الحديقة بصورة طبيعية.

Task 1 — اكتشاف الحديقة وتنظيفها

عند وصوله، يجد:

- مخلفات ورقية.
- زجاجات بلاستيكية.
- أغلفة شيبسي.
- تجمعًا للمياه الراكدة.
- منطقة تحتاج إلى التجهيز للتشجير.

تتحرك الكاميرا بسلاسة لتحديد النفايات باستخدام مؤثرات بصرية مناسبة.

اعرض Motion Graphics تعليميًا قصيرًا يوضح يدًا تستخدم شبكة أو ملقاطًا مناسبًا لالتقاط النفايات وطريقة تجميعها وفرزها.

بعد انتهاء العرض تظهر علامة على كشك أدوات الحديقة.

يتوجه الطفل بنفسه إلى الكشك ويأخذ أدوات التنظيف والقفازات.

تُضاف الأدوات إلى نظام الحقيبة الحالي.

يتحرك الطفل داخل الحديقة ويلتقط كل عنصر بأنيميشن مناسب، ثم ينقله إلى مكان التجميع.

يضع الورق مع الورق، والزجاجات البلاستيكية مع الزجاجات، والأغلفة والمخلفات الأخرى في المكان المناسب.

تظهر مؤشرات تقدم واضحة.

تظل النفايات التي جمعها محفوظة داخل الحديقة، لأنها ستُستخدم في المهمة التالية.

Task 2 — إزالة المياه الراكدة

بعد انتهاء جمع النفايات، تظهر علامة على تجمع المياه.

اعرض Motion Graphics يوضح طريقة إزالة المياه وتجميعها بأمان.

يمكن استخدام نظام مضخة صغيرة وخزان مغلق أو حل أفضل تراه مناسبًا، تحت إشراف شخصية بالغة داخل اللعبة.

يتوجه الطفل إلى كشك الأدوات ويحصل على الأداة المطلوبة أو يتفاعل مع نظام التجميع الآمن.

تظهر المياه وهي تنخفض تدريجيًا مع مؤثرات بصرية وصوتية مناسبة.

تُحفظ المياه في خزان مخصص مؤقتًا لاستخدامها في المهمة التالية.

لا تستخدم المياه الراكدة مجهولة النظافة مباشرة في الري.

لا تتوسع الآن في شرح معالجة المياه وترشيدها، لأن استدامة المياه لها مستويات لاحقة.

Task 3 — تجهيز أدوات التشجير

بعد تنظيف الحديقة، يتم تحديد منطقة الزراعة بصريًا.

تظهر علامة كشك الأدوات مجددًا.

يتوجه الطفل إليه ويحصل على المجرفة والشتلة وأداة الري وأي أدوات ضرورية.

استخدم نظام الأدوات والحقيبة الموجود وطوره عند الحاجة.

Task 4 — تعليم طريقة الزراعة

اعرض Motion Graphics متحركًا وعالي الجودة يوضح العملية كاملة:

- تحديد مكان الزراعة.
- حفر التربة.
- وضع الشتلة.
- تغطية الجذور بالتربة.
- ري الشتلة.
- استمرار الرعاية.

استخدم حركة الأدوات والأسهم والرسوم والتربة والشتلة، وليس مجرد نصوص أو صور ثابتة.

بعد انتهاء العرض، أعد التحكم إلى اللاعب.

Task 5 — تنفيذ الزراعة

يتوجه الطفل إلى المنطقة المحددة وينفذ الخطوات بنفسه.

يختار المجرفة ويحفر التربة بأنيميشن واقعي، ثم يضع الشتلة داخل الحفرة ويغطي جذورها بالتربة.

يحصل على مياه نظيفة من المصدر المناسب في الحديقة، ويستخدم أداة الري بالكمية المناسبة.

يجب أن تكون كل خطوة تفاعلية ولها أثر بصري حقيقي.

لا تختصر العملية كلها في زر واحد.

Task 6 — تعاقب النهار والليل

بمجرد انتهاء الري، يبدأ انتقال سينمائي تدريجي:

Daylight → Sunset → Night.

تتغير السماء والإضاءة والظلال، وتضاء المنازل والمصابيح بصورة طبيعية.

تظهر مهمة Return Home.

تتغير علامة الخريطة إلى المنزل.

يتوجه الطفل بنفسه إلى منزله وغرفته.

عند الاقتراب من السرير يظهر خيار Sleep.

يضغط عليه، ويظهر أنيميشن النوم، ثم يبدأ اليوم التالي.

Task 7 — نمو الشجرة

في اليوم التالي تظهر علامة على الشجرة التي زرعها.

يتوجه الطفل إليها ويلاحظ تغيرًا بسيطًا.

يظهر Next Days.

اعرض Time-Lapse Animation سينمائيًا يوضح تعاقب الليل والنهار ومرور الأيام والأسابيع أو مدة أطول حسب طبيعة الشجرة، مع إظهار استمرار الري والرعاية والنمو التدريجي.

لا توحِ بأن الشجرة تنمو بالكامل في ليلة واحدة.

بعد انتهاء المشهد تظهر رسالة Mission 01 Completed ويحصل الطفل على النقاط.

الهدف التعليمي: التشجير والمحافظة على البيئة والعناية بالنباتات.

تظل الشجرة محفوظة في العالم، وتستمر في النمو مع تقدم القصة.

5. Mission 02 — Sustainable Waste Management

تبدأ المهمة الثانية من نتائج المهمة الأولى نفسها.

تظهر علامة منطقة تجميع النفايات.

يتوجه الطفل إليها ويجد نفس الورق والزجاجات والأغلفة والمياه التي جمعها سابقًا.

اعرض Motion Graphics قصيرًا يوضح مفاهيم إعادة الاستخدام وإعادة التدوير والتخلص الصحيح من المخلفات.

بعد انتهاء التعليم، اترك الطفل يتخذ القرارات بنفسه، دون كشف الإجابة الصحيحة مسبقًا.

Decision 1 — الورق

يختار الطفل طريقة التعامل مع الورق.

الاختيار الصحيح:

نقله إلى مركز تجميع الورق وإعادة التدوير.

تظهر علامة المكان على الخريطة، ويتوجه الطفل إليه ويسلم الورق بنفسه، ثم يحصل على نقاط.

يُحفظ الأثر الإيجابي دون إظهاره بالكامل الآن.

الاختيار الخاطئ:

اختيار حرق الورق.

تظهر الوجهة المرتبطة باختياره، ويتحرك اللاعب إليها، ثم يشاهد أنيميشن سينمائيًا يوضح انتشار الدخان وتلوث الهواء والأضرار البيئية والصحية.

لا تعرض خطوات إشعال النار أو استخدام أدوات خطرة.

بعد مشاهدة العواقب يعود الطفل إلى نفس القرار ويحاول مجددًا.

Decision 2 — الزجاجات البلاستيكية

يختار الطفل بين نقل الزجاجات إلى مركز إعادة التدوير أو التخلص منها في النيل.

عند اختيار إعادة التدوير:

تظهر الوجهة على الخريطة، ويتوجه الطفل إليها ويسلم الزجاجات ويحصل على نقاط.

عند اختيار النيل:

تظهر علامة ضفة النيل، ويتحرك الطفل إلى نقطة مشاهدة آمنة، ثم يظهر مشهد محاكاة يوضح تلوث المياه وتراكم البلاستيك وتضرر الكائنات المائية.

بعد ذلك يعود الطفل إلى نفس القرار ليحاول مرة أخرى.

Decision 3 — أغلفة الشيبسي والمخلفات الأخرى

يختار الطفل بين التخلص منها في حاوية المخلفات المناسبة أو إلقائها في الشارع.

عند اختيار الحاوية المناسبة، يتوجه إلى المكان وينفذ المهمة ويحصل على نقاط.

عند اختيار الشارع، يظهر أنيميشن يوضح تراكم المخلفات وانسداد المصارف وتدهور نظافة البيئة، ثم يعود الطفل إلى نفس القرار.

راعِ أن بعض الأغلفة متعددة الطبقات قد لا تكون قابلة لإعادة التدوير في جميع الأنظمة.

Decision 4 — المياه المجمعة

يختار الطفل طريقة التعامل مع المياه الراكدة التي جمعها سابقًا.

الاختيار الصحيح:

التعامل معها من خلال جهة أو نقطة خدمة مختصة بالتخلص الآمن أو المعالجة المناسبة، وفقًا لطبيعة المياه.

تظهر الوجهة على الخريطة، ويتفاعل الطفل مع نظام طلب الخدمة، ويتولى عامل مختص نقل المياه.

يحصل الطفل على نقاط.

الاختيار الخاطئ:

التخلص منها في النيل.

تظهر علامة الوجهة، ثم يشاهد الطفل محاكاة سينمائية توضح تلوث المياه والعواقب البيئية.

يعود بعدها إلى نفس القرار ويحاول مجددًا.

التفاصيل الخاصة بنوع المضخة والخزان ومركز التجميع وطريقة نقل المياه قابلة للتحسين وفقًا للمنطق الفني والتعليمي.

6. نظام الاختيارات والنجاح والخطأ

هذه نقطة أساسية يجب الحفاظ عليها.

يتعلم الطفل السلوك الصحيح أولًا، ثم يُترك ليتصرف بنفسه.

الاختيارات ليست مجرد أسئلة بإجابات صحيحة وخاطئة، وإنما تؤدي إلى وجهات وأحداث وتفاعلات مختلفة داخل العالم.

عند الاختيار الصحيح:

- يتغير المسار على الخريطة.
- ينفذ الطفل السلوك عمليًا.
- يحصل على نقاط بعد التنفيذ.
- يُحفظ أثر القرار الإيجابي.
- لا تظهر النتيجة الإيجابية طويلة المدى فورًا.
- يستمر في القصة.
- عند اكتمال جميع المهام المطلوبة يُفتح المستوى التالي.

عند الاختيار الخاطئ:

- يتغير المسار وفقًا للقرار.
- يتحرك اللاعب إلى الوجهة.
- يشاهد العواقب السلبية بأنيميشن مناسب.
- يعود إلى نفس المهمة أو نقطة القرار ويحاول مجددًا.

لا يوجد Game Over بسبب الخطأ.

لا يعيد المستوى بالكامل ولا يخسر التقدم السابق.

لا ينتقل للمستوى التالي قبل تنفيذ السلوك الصحيح.

لا يحصل على نقاط متكررة لنفس المهمة.

اجعل العواقب مناسبة للأطفال ومقنعة علميًا، دون تعليمهم كيفية تنفيذ سلوكيات خطرة في الواقع.

7. الخريطة والملاحة

طوّر نظام Dynamic Waypoints بصورة احترافية.

تتغير علامات الخريطة تلقائيًا حسب المهمة والأداة والاختيار والموقع ووقت اليوم وتقدم القصة.

تشمل الوجهات:

- المنزل.
- الحديقة.
- كشك الأدوات.
- منطقة النفايات.
- الشجرة.
- مصدر مياه الري.
- مركز إعادة التدوير.
- نقطة خدمة المياه.
- ضفة النيل.

اجعل المسارات تراعي الطرق والمباني والعقبات والتصادمات.

لا تعرض جميع الوجهات في الوقت نفسه.

لا تكشف صحة الاختيار من خلال لون أو رمز قبل اتخاذ القرار.

8. الترابط القصصي والتعليمي

لا تجعل المستويات العشرة ألعابًا مصغرة منفصلة.

احفظ حالة العالم ونتائج المهام والقرارات والنقاط والتقدم.

الشجرة التي زرعها الطفل تظل موجودة.

النفايات التي جمعها تصبح أساس المهمة التالية.

المياه المجمعة ترتبط بمفاهيم استدامة المياه لاحقًا.

مع تقدم القصة تظهر النتائج الإيجابية المتراكمة، ويفهم الطفل كيف ترتبط سلوكياته السابقة بتغير الحي والبيئة والمجتمع.

راجع الـ Proposal الأصلي إن كان متاحًا، وتأكد من مطابقة القصة والأنشطة لأهدافه التعليمية.

لا تدّعِ مطابقة الـ Proposal إن لم تتمكن من مراجعته.

راعِ محاور الاستدامة وأهداف التنمية المستدامة ذات الصلة، خصوصًا SDG 3 و6 و11 و12 و13 و15.

9. التحسينات الفنية السابقة

حافظ على جميع توجيهات الجودة السابقة، خصوصًا:

- إصلاح المشي غير الطبيعي والعرج وانزلاق الأقدام.
- تحسين مجسمات الشخصيات وتناسب أجسامها.
- تحسين الأنيميشن والانتقالات بين الحركات.
- اتصال الأقدام بالأرض.
- تناسب أحجام الأدوات وطريقة الإمساك بها.
- تحسين شكل النخيل ليبدو طبيعيًا وليس مثل المراوح.
- تحسين الإضاءة والمياه والتربة والنباتات والخامات والظلال.
- تحسين كاميرا First Person وThird Person.
- عدم تغطية الواجهة للأدوات التي يحملها اللاعب.
- وضع محل الفاكهة والأكشاك والمباني والعناصر في أماكنها المنطقية.
- منع التداخلات والاختراقات غير المقصودة بين المجسمات.
- السماح بالتداخلات الطبيعية والمقصودة.
- منع العناصر الطافية أو الغارقة في الأرض.
- تناسق أحجام الشخصيات والأدوات والبيئة.
- تحسين التصادمات والمنطق المكاني.
- الحفاظ على الهوية المصرية.
- تحسين واجهة المستخدم والخطوط ووضوح التعليمات.

هذه ليست قائمة حصرية. اكتشف بنفسك نقاط الضعف الأخرى وحسّنها وفقًا لأولويات الجودة.

10. البنية الهندسية

أعد استخدام الأنظمة الموجودة وطورها لتدعم:

- Mission State Machine.
- Task Sequencing.
- Dynamic Waypoints.
- Animated Tutorials.
- Inventory & Tools.
- Decision Branching.
- Consequence Cutscenes.
- Checkpoints.
- Save & Load.
- Persistent World State.
- Day/Night Cycle.
- Plant Growth.
- Level Unlocking.
- Sustainability Points.

اجعل الأنظمة قابلة لإعادة الاستخدام في المستويات التالية.

لا تعِد بناء الأنظمة الناجحة بلا ضرورة.

حافظ على استقرار المشروع والأداء على الهواتف متوسطة الإمكانيات.

11. كفاءة التنفيذ والتحقق

ترشيد الموارد لا يعني تقليل الجودة أو الطموح.

أريد تقليل الهدر، وليس تقليل قدراتك.

- لا تكرر الأعمال المكتملة.
- لا تعد اكتشاف المشروع من البداية.
- لا تعد بناء اللعبة بشكل متوازٍ في Unity وThree.js.
- استخدم Blender Python والتوليد الإجرائي والأدوات المناسبة عندما تحقق نتائج أفضل.
- استفد من المتصفح وThree.js في المعاينات المتخصصة عند الحاجة الفعلية.
- استخدم Unity Editor والمعاينة المحلية إن كانت متاحة.
- لا تستخدم Unity Cloud Build بعد كل تعديل.
- لا تستخدم خدمات مدفوعة دون موافقتي.
- لا تفتح X أو تبحث عن الفيديوهات المرجعية مجددًا دون ضرورة.
- تحقق من النتائج بصريًا ووظيفيًا.
- لا تعتبر نجاح الكود أو البناء دليلًا كافيًا على الجودة.
- لا تدّعِ تنفيذ اختبارات أو معاينات لم تحدث فعليًا.

12. ترتيب التنفيذ

Phase A:
استرجاع حالة المشروع وتنفيذ بداية المنزل والتنقل إلى الحديقة ونظام المهام.

Phase B:
تنظيف الحديقة وفرز النفايات وإزالة المياه.

Phase C:
الأنيميشن التعليمي والزراعة والري والنوم وتعاقب الليل والنهار ونمو الشجرة.

Phase D:
استدامة النفايات والاختيارات والوجهات والعواقب وإعادة المحاولة.

Phase E:
ربط حالة العالم والنقاط والتقدم والقصة والأهداف التعليمية وفتح المستوى التالي.

Phase F:
الفحص البصري والوظيفي والتحسينات النهائية وإصدار APK قابل للتجربة عند توفر رصيد البناء المجاني.

احفظ التقدم الفعلي على GitHub بعد كل مجموعة مستقرة من التعديلات، ولا تنتظر اكتمال جميع المراحل حتى تحفظ العمل.

حدّث AGENTS.md وPROJECT_STATUS.md وNEXT_STEPS.md باستمرار وباختصار، واحفظ هذه المواصفات داخل ملف تصميم بالمستودع ليكون مرجعًا دائمًا في المحادثات المستقبلية.

لا تحفظ كلمات المرور أو Tokens داخل المستودع.

حافظ على إمكانية العودة إلى آخر إصدار مستقر.

ابدأ التنفيذ الفعلي مباشرة، دون مقدمات طويلة أو إعادة تخطيط غير ضرورية.

المطلوب لعبة فعلية متكاملة داخل Unity، وليس مجرد خطة أو وثيقة أو ديمو بصري.

Continue from the latest checkpoint.
Restore project context.
Preserve all previous progress.
Maximize visual quality.
Teach through gameplay.
Connect every mission.
Validate actual results.
Minimize waste, not capability.

## Continuity supplement

OUR GROWING STREET

Development Continuation, Persistent Progress & Cross-Account Handover

Resume development immediately from the exact point where execution was interrupted due to credit exhaustion.

The original comprehensive development prompt and all subsequent approved instructions remain mandatory. This prompt supplements them and does not replace, modify, or reduce their requirements.

1. Resume Existing Development

- Review the entire conversation, original instructions, execution history, GitHub repository G1, existing project files, and latest commits.
- Determine the actual implementation status of every requirement.
- Identify completed, partially implemented, interrupted, and pending tasks.
- Continue from the exact last working state.
- Do not restart the project or duplicate completed work.
- Preserve all existing approved designs, assets, characters, environments, animations, UI, gameplay systems, and technical implementations.
- Complete all remaining requirements from the original comprehensive prompt without omissions.
- Resolve technical blockers autonomously.
- Continue actual implementation immediately, rather than merely producing plans or status reports.

2. Quality Assurance and Development Standards

Maintain the highest achievable professional standards throughout development.

- Ensure correct spatial and functional logic throughout all environments.
- Verify object placement, proportions, scale, grounding, collisions, and interactions.
- Prevent unintended mesh intersections, floating objects, clipping, and illogical environmental arrangements.
- Allow intentional natural overlaps, such as roots inside soil and tools held in hands.
- Maintain consistent visual quality, lighting, character animations, environmental detail, and UI design.
- Preserve educational objectives and approved mission sequences.
- Ensure smooth gameplay, intuitive controls, and clear player guidance.
- Maintain clean, modular, scalable, and optimized code.
- Optimize performance for mobile devices.
- Test and validate every meaningful implementation.
- Never claim that an implementation is complete or working unless verified.

3. Persistent Project Documentation

Make the entire project independently resumable by any authorized future AI agent, account, or development environment without requiring access to this conversation.

Create and continuously maintain the following files within the GitHub repository:

AGENTS.md

Complete agent instructions, mandatory development standards, constraints, workflows, and quality requirements.

MASTER_PROMPT.md

The complete original comprehensive development prompt and all subsequent approved instructions and changes, without omissions or unauthorized simplification.

PROJECT_STATE.md

The actual current implementation status, completed work, incomplete features, latest verified milestone, and exact next actions.

ROADMAP.md

A detailed development roadmap covering completed, in-progress, pending, and blocked tasks.

GAME_DESIGN.md

Complete game design, storyline, characters, levels, missions, educational objectives, gameplay mechanics, UI/UX, progression systems, animations, and visual direction.

ARCHITECTURE.md

Technical architecture, Unity version, render pipeline, project structure, scenes, scripts, dependencies, assets, systems, and integrations.

DECISIONS.md

All approved technical, artistic, educational, gameplay, and design decisions.

KNOWN_ISSUES.md

Existing bugs, incomplete implementations, limitations, technical blockers, and proposed solutions.

BUILD_GUIDE.md

Complete instructions for restoring, configuring, running, testing, and building the project, including Android APK and WebGL builds.

HANDOVER.md

Precise instructions allowing another agent to resume development immediately, including the latest verified state, unfinished tasks, relevant files, required dependencies, and exact next steps.

CHANGELOG.md

A chronological record of meaningful project changes, completed features, fixes, improvements, and verified milestones.

TEST_REPORT.md

Actual test results, build results, performance observations, discovered issues, and verification evidence.

4. GitHub Persistence and Recovery

- Use GitHub repository G1 as the primary persistent source of truth.
- Commit and push progress incrementally after every meaningful development milestone.
- Do not postpone saving progress until the end of the session.
- Update the handover documentation alongside ongoing implementation.
- Preserve all necessary Unity assets, scenes, scripts, prefabs, configurations, package manifests, and metadata files.
- Use appropriate Git LFS practices for large assets.
- Verify that required files are actually uploaded and recoverable from GitHub.
- Document all external assets, dependencies, licenses, and restoration requirements.
- Never commit passwords, access tokens, API keys, signing keys, or private credentials.
- Avoid destructive Git operations and preserve existing development history.
- Clearly distinguish verified working features from unverified or unfinished implementations.

5. Unexpected Interruption Protection

Treat credit exhaustion, session termination, environment resets, and account changes as expected possibilities.

At every meaningful milestone:

1. Save the actual project changes.
2. Record the current implementation status.
3. Record remaining and interrupted tasks.
4. Document the exact next development steps.
5. Commit and push the changes to GitHub.
6. Verify that the remote repository contains the saved progress.

Prioritize frequent recoverable checkpoints so that an unexpected interruption causes minimal loss of work.

6. Cross-Account and Cross-Agent Continuity

Ensure that another authorized AI agent can:

- Access the repository.
- Understand the complete original project requirements.
- Restore the development environment.
- Identify all approved decisions.
- Understand the actual implementation status.
- Identify incomplete and pending tasks.
- Continue development without restarting the project.
- Build and test the project using documented instructions.
- Maintain the same quality standards and project direction.

Do not make essential project knowledge dependent on this conversation, this account, or temporary local storage.

7. Execution Priority

Implement the essential project continuity and recovery documentation early, then maintain it continuously alongside actual game development.

Documentation must support development, not replace it.

Continue autonomously through all remaining original requirements. Do not reduce the project scope, unnecessarily replace working systems, or stop after generating documentation.

Focus on actual implementation, integration, testing, optimization, verification, and persistent delivery.

Do not ask unnecessary questions. Make reasonable technical decisions consistent with previously approved requirements and document them.

The objective is to complete the original Our Growing Street project at the highest achievable professional quality while ensuring that development can safely continue across future sessions, authorized accounts, and AI agents.

Begin execution immediately.

## 14 December 2026 • Owner amendment for the mobile adventure

This amendment records the preservation policy and master update. It supplements the earlier briefs and supersedes only incompatible presentation decisions. Keep the original educational proposal and [Level 1 contract](docs/level-01.md) authoritative for tasks, safety, timing, consequences and completion. Consult the actual latest branch before editing. The following describes design targets. Use TEST_REPORT for what has been verified.

### Preservation and review

Inspect each system before modifying it. Reuse and refine the current Unity 6 URP project, materials, shaders, lighting, rigs, meshes, textures, prefabs, animations, environments, utilities, scenes and scripts. Preserve high-quality work, working interactions, metadata, GUIDs, reference integrity, history and compatible saves. A replacement needs a specific quality, function or performance justification, testing and comparison to the previous working version before removing anything. Avoid unnecessary regeneration, downloads, speculative builds, paid services and repetitive reporting. Prefer small, recoverable milestones on feature/maadi-restoration. Fetch, test, record evidence and compare each remote tree. Use authorized connections independently. Never transfer credentials.

Use the available technical art, modeling, programming, visual QA and debugging tools together. Keep Unity as the production engine. A lightweight external experiment is appropriate only for a specific validation. Inspect the real result, reproduce defects, correct them and retest. Use licensed originals. Treat the [development article](https://developers.openai.com/blog/how-to-build-games-with-astra) and [additional example](https://x.com/Gal1an0/status/2132191656073974269) as method references only where accessible. Never infer unseen implementation details or substitute concept imagery for running-game captures.

### Visual direction

Create a confident, warm contemporary Nile-side community for grades 1–6. Use the bright five-card lobby, two-storey house and garden references as visual targets when provided. The multi-screen reference is guidance only. Aim for natural daylight, restrained warm accents, greenery, clean buildings, believable proportions, contact shadows and mobile performance. Avoid exaggerated faces, toy anatomy, raw primitive-looking final art, slanted cards, gold trim, ornamental clutter, wooden sign menus, heavy glow, artificial saturation and stereotyped or historical decoration. Use original work. The named adventure, mobile navigation and equipment-inspection references inform movement, menu clarity, world storytelling and camera transitions only.

### First priority and common interface

Keep the live full-body Hamza, including shoes, centered against the family garden and home. Show the title, actual task, checkpoint and saved stats outside his silhouette. English first with existing Arabic support retained for later work. Use a modern legible font, matching icons, comfortable spacing, high contrast, modest rounding, soft translucent panels, green, warm accents, child-sized touch targets and clear primary and secondary actions across landscape safe areas. Never invent currencies, earned rewards, commerce or online features.

Five equal straight cards run along the bottom in order. Play previews the mission and Play or Continue. Map previews the existing map and waits for confirmation. Inventory displays real 3D tools and allows eligible equipment. Progress shows the real garden, collections, achievements and journal. Challenge previews the existing local two-player game. Swipe and direct touch only select a preview. Provide smooth lightweight feedback and explicit opening actions. Prevent swipe activation. Preserve rotation, equipment inspection, saved progress, garden and journal access, map navigation and an appropriate camera and selected page on return.

### Character, house and garden

Hamza should read as a friendly confident young teenager around 13–14 with natural proportions, expressive face, contemporary fitted clothing and backpack, credible hands and shoes. Preserve the controller and improve the rig, materials and blended idle, travel, running, braking, turning, stepping, kneeling, pickup, equipping, carrying, digging, planting and watering. Match stride to displacement. Check ground contact, stair clearances and grips in multiple angles in the lobby and actual play. If the quality target requires a replacement, investigate appropriately licensed options and keep the original until verification.

Start new adventures upstairs in the bedroom. Walk downstairs through a coherent furnished house, through the entrance and into the garden. Restore saved tasks for returning players. Match the interior and exterior, windows, doors, light, stair landings and room clearance. Keep the family seating, equipment storage, planted areas, walking paths, grass, trees and flowers. Contrast these with naturally uneven unplanted soil, weeds, leaves and safe scattered litter. Changes arise through actual work. Never reveal an earned garden early. Preserve later water, planting, harvest, reuse, recycling and consequences. Defer final village routes and all ten station decisions until story and curriculum review.

### Guidance, lessons and story

Show player, facing direction, available route and destination on the mini-map. The world arrow belongs above the real target at a fixed offset. Camera motion and player motion cannot carry it. It may rotate in place. Hide or replace it on arrival or objective change. Keep any screen-edge cue separate. Verify from the bedroom, stairs and garden under rotated cameras.

Follow discovery, walking, garden reveal, demonstration, obtaining equipment, hands-on work, visible results and the next contracted task. Teach through short in-engine movement and focused shots of the real hands, object, tool and target. Prefer numbered steps with one clear action at a time. Allow enough viewing time, Previous, Replay, Next, a visible result and Start task. Use minimal short English labels. Optional audio remains supplementary. Keep asset and animation references, framing, timing, objective binding and completion validation reusable. Demonstrations grant no practice rewards or task results.

Show the gloves and grabber, safe pickup, carrying to a matching container and a clean patch. Keep hazardous objects and polluted water away from children. Show the adult-supervised sealed pump separately. Dig, place the contracted young fig, cover roots, take a measured dose from the clean tap, apply it to soil, stop and show damp soil. Keep gradual growth tied to days or weeks of care. Use brief skippable or short contextual in-engine moments, gestures, expression and reveals instead of long mandatory reading. Never break a save or move the player illogically for a cutscene.

### Acceptance and inspection

Check grounding, furniture, stairs, doors, window alignment, camera clearance, equipment storage, scale, grip, collision, reach, wall intersections, walkable surfaces, plant placement and marker position. Allow purposeful contacts such as buried roots, seeds in soil and handles in hands. Expose repeatable development-only entries for the lobby and every preview, bedroom, stairs, arrival, cleaning lesson and gameplay, planting lesson, tools and save/resume. Expose scene, mission, objective, player/target positions, pose, equipped item, checkpoint, timing and rendering statistics where supported. Capture deterministic camera views. Keep actual Unity play, phone acceptance, compile-only tests, geometric checks and external art inspections distinct. The supplied text stopped partway through the inspection section. Do not infer further instructions.

## Owner update • 15 December 2026

Keep the existing Unity project, GUIDs, saves and curriculum. The new multi-screen reference guides daylight, home greenery, a burgundy hoodie, cream tee, tan cargo trousers and backpack. The written brief wins over pictured sidebar, slants, currency and dialogue. Use dark translucent panels, five straight cards, green active state and a warm action. A repeat tap or action opens the chosen screen. Large district preview and rotating object inspection replace the central portrait on those pages. Keep returning screens reversible and challenge local.

Teaching is visual. Use one numbered animated action, pause, replay, back and manual advance. Finish with an animated recap and Start Task. Use objects alone or an anatomically complete performer. Never teach through detached limbs or NPC conversations. Keep safety, delayed growth and independent practice. The owner will upload manually. Do not submit Unity builds for this update.

---

# OUR GROWING STREET

# NEXT DEVELOPMENT UPDATE — PART 1 OF 2
## World Design, Family House, Characters, Movement, Navigation & UI/UX

Continue the existing Our Growing Street Unity 6 URP project from its latest verified development state.

Repository: https://github.com/mqindil/G1

Previously established development branch: `feature/maadi-restoration`

Verify the latest active branch and remote revision before making changes.

This update supplements all previously approved requirements and overrides only the specific decisions explicitly revised here.

Read both parts before beginning major implementation. Record them together as the latest approved development brief.

## 1. Existing Project Preservation

The current project contains valuable graphics, materials, textures, environments, architecture, animations, an improved Hamza character and working gameplay systems.

Preserve these achievements.

Follow the mandatory principle:

**Preserve → Reuse → Improve → Replace only when necessary.**

- Do not restart the project.
- Do not rebuild the existing city unnecessarily.
- Reuse existing meshes, textures, materials, shaders, prefabs, scripts, rigs, animations and utilities.
- Preserve existing asset GUIDs, references, metadata and dependencies.
- Preserve working gameplay systems and save compatibility.
- Improve individual weak components instead of replacing entire systems.
- Do not regenerate assets that already satisfy the requirements.
- Compare changes against the current working version.
- Preserve the approved educational proposal and mission foundations.

The objective is to improve the existing game, not create another game.

## 2. Approved Visual Direction

Maintain the established bright, premium stylized-realistic 3D direction.

The game should feel like an internationally designed adventure game taking place in a contemporary Egyptian village beside the Nile.

Preserve the attractive existing architecture and vegetation.

Use:

- Natural daylight.
- Pleasant greenery.
- Balanced colors.
- Convincing materials.
- Consistent proportions.
- Modern interfaces.
- Believable environmental details.
- Cheerful but mature artistic presentation.

Avoid excessive cultural stereotypes, childish exaggeration, primitive geometry, unnecessary decorations and visual clutter.

Maintain realistic mobile rendering requirements.

Use the previously approved reference images as visual targets, not as substitutes for actual implementation.

## 3. Fix Movement and Leg Glitches

The current character movement is generally good, but visible glitches occur when Hamza climbs raised platforms, stairs and uneven surfaces.

Reproduce these issues using actual gameplay before changing the movement system.

Inspect and correct:

- Foot sliding.
- Sudden leg snapping.
- Unnatural knee rotations.
- Incorrect foot placement.
- Feet penetrating raised surfaces.
- Floating feet.
- Incorrect pelvis height.
- Ground detection errors.
- Step transitions.
- Animation blending.
- Character collider alignment.
- Frame-rate-dependent movement.

Use appropriate step handling, ground detection, foot IK and smooth pelvis correction where practical.

Do not replace the entire character controller if targeted corrections are sufficient.

Ensure natural contact when climbing or descending platforms.

Slightly increase stair descent speed compared with the current implementation.

The movement should remain natural, smooth and controlled, not excessively fast.

Test walking, running, turning, stopping, climbing and descending across representative surfaces.

Distinguish actual performance stuttering from animation and IK defects.

## 4. Character Model Refinement

The current improved Hamza model is approved as the foundation.

Do not rebuild him unnecessarily.

Refine:

- Facial appearance.
- Facial expressions.
- Hands and fingers.
- Posture.
- Clothing fit.
- Backpack fit.
- Eye direction.
- Natural idle animation.
- Interaction animations.

Apply the same quality and artistic consistency to Grandpa, Grandma and Hamza's brother.

Preserve their established identities.

Improve their faces, body proportions, clothing, expressions and natural movement.

Reuse the successful character modeling, rigging and animation approach already used for Hamza.

Avoid spending unnecessary resources creating unrelated character systems.

## 5. Tool Models and Hand Interactions

Correct the unnatural tool grip visible in the current first-person gameplay.

Review the previous tool positioning adjustments that were made to accommodate the former bottom gameplay interface.

That interface has changed. Recalculate the tool presentation instead of retaining obsolete positioning offsets.

Inspect:

- Tool scale.
- Tool orientation.
- Grip positions.
- Wrist rotation.
- Finger placement.
- Elbow and shoulder posture.
- First-person camera framing.
- Third-person animation consistency.

Use recognizable real-world tool shapes converted into the established stylized-realistic game art style.

Relevant objects include:

- Gloves.
- Litter grabber.
- Paper and plastic waste.
- Waste containers.
- Pump.
- Sealed collection container.
- Garden rake.
- Trowel.
- Shovel.
- Seeds.
- Saplings.
- Watering can.
- Harvest basket.
- Other existing mission equipment.

Use appropriate grip sockets, animation constraints, IK and synchronized contact events.

Ensure fingers wrap naturally around handles.

Use two-handed grips where appropriate.

Prevent floating tools, detached limbs, intersecting geometry and unnatural orientations.

Do not force a tool into view using exaggerated or anatomically incorrect arm positioning.

Preserve functional inventory and equipment systems.

## 6. Family House — Architectural Specification

Adapt the existing house into a spacious, believable two-story family home overlooking the Nile.

Hamza lives with his brother, Grandpa and Grandma.

Reuse existing architectural modules, furniture, textures and materials.

Keep the interior attractive but reasonably simple to reduce unnecessary development cost.

The exterior and interior must represent the same building.

### Upper Floor

Create two main bedrooms connected through a logical landing and staircase.

### Bedroom 1 — Hamza and His Brother

Include:

- Two single beds.
- Two study desks.
- Two chairs.
- Shared or individual storage.
- Wardrobe.
- Appropriate simple personal belongings.
- Natural daylight.
- Windows overlooking the garden.
- Accessible balcony.

The room must clearly communicate that two children live there.

Provide realistic walking space between furniture.

### Bedroom 2 — Grandpa and Grandma

Include:

- One double bed.
- Two bedside tables.
- Wardrobe.
- Simple appropriate bedroom furniture.
- Natural daylight.
- Windows overlooking the garden.
- Accessible balcony.

Maintain a warm contemporary family-home appearance.

Both bedrooms must have logical entrances and balcony access.

Balconies require protective railings and believable doors.

### Staircase

Connect the upper floor and ground floor through a physically traversable staircase.

Ensure correct dimensions, collision geometry, camera clearance and natural movement.

Improve the current stair descent speed slightly.

### Ground Floor

Create a simple family living space containing:

- Living room.
- Sofa and appropriate seating.
- Dining table and chairs.
- Kitchen.
- Staircase connection.
- Entrance and circulation area.
- Direct garden access.

The kitchen and dining area should be visually understandable without excessive decorative details.

Correct the awkward spatial arrangement visible in the current screenshots.

Do not overcrowd rooms.

Fix visible floor flickering, striped artifacts, overlapping surfaces, possible z-fighting and camera clipping.

Investigate the actual cause before applying a correction.

Windows, balconies, doors and room positions must correspond logically to the exterior.

The player must be able to move naturally between the bedrooms, staircase, ground floor and garden.

Avoid disconnected decorative rooms and unnecessary teleportation.

## 7. Family Garden — Complete Spatial Restructuring

The current courtyard contains attractive graphics and reusable assets, but its excessive paving makes it look more like a public courtyard than a family garden.

Improve the layout without rebuilding all existing environmental assets.

The garden should feel like a large, organized private family garden.

Include:

- Connected green lawn areas.
- Trees and natural shade.
- Organized flower beds.
- Pleasant walking paths.
- Family seating.
- Practical gardening equipment storage.
- Existing planted areas.
- A coherent central restoration area.

Reduce excessive paving.

Avoid unnecessary decorative clutter.

### Existing Raised Planting Platforms

The three existing raised planting platforms may be relocated, reduced, redesigned or integrated into the new layout where necessary.

Do not retain them merely because they already exist.

However, preserve their functional planting systems and later educational activities.

Do not delete useful gameplay content when changing the environment.

### Central Restoration Area

The central neglected area must be the same physical area that the child restores and subsequently uses for the relevant planting or tree activity.

Do not clean one area and then direct the child toward an unrelated soil patch without educational justification.

The neglected area should contain:

- Visible stagnant or dirty water.
- Safe scattered litter.
- Paper.
- Plastic bottles.
- Other existing approved waste categories.
- Weeds.
- Neglected soil.

Make the water look visibly unsuitable without exaggerating the entire garden's condition.

The surrounding garden should remain attractive, organized and maintained.

Show progressive environmental improvement following actual player actions.

The restoration area's appearance must reflect the saved mission state.

Do not display a fully restored garden before the player completes the required activities.

## 8. Existing Village and Nile Environment

Preserve the current successful architecture, materials, vegetation and environmental assets.

Adapt the existing surroundings into a coherent village beside the Nile.

The family house should be situated in a believable riverside environment.

Improve:

- Environmental composition.
- Architectural consistency.
- Road connections.
- Riverbank appearance.
- Vegetation distribution.
- Background scenery.
- Visible landscape boundaries.

Improve the appearance of Nile water using lightweight URP-compatible materials, believable color, subtle movement and appropriate reflections.

Avoid excessive rendering cost.

Fill empty areas visible beyond the river, beyond roads and at map boundaries.

Reuse low-cost environmental assets such as:

- Distant houses.
- Agricultural fields.
- Trees.
- Vegetation.
- Natural terrain.
- Simplified roads and paths.

Use simplified meshes, instancing and LODs where appropriate.

Do not construct unnecessary fully accessible buildings or expensive new locations.

Prevent visibly empty terrain from breaking immersion.

Do not finalize the complete ten-station world map before the dedicated story review.

## 9. Mini-map and GPS Navigation

Improve the current mini-map using the readability principles of Red Dead Redemption and GTA mobile navigation.

Make it slightly larger and visually clearer.

Show:

- Player position.
- Player facing direction.
- Relevant buildings.
- Walkable areas.
- Current destination.
- GPS route.
- Relevant introduced family members.

Use clear symbols and appropriate visual contrast.

The route must follow actual traversable paths.

Do not route the player through walls, furniture, inaccessible terrain or the Nile.

Support logical navigation between building floors.

Introduce the mini-map gradually through the educational onboarding system.

### Ground-Level GPS

Add optional subtle route guidance directly on the ground.

Use lightweight arrows, short route segments or directional markers.

Show the upcoming walking direction instead of covering the entire environment with an excessive glowing path.

Update the route when the player deviates.

The GPS and mini-map must correspond to the same actual destination.

## 10. Fixed World-Space Destination Arrow

Redesign the existing mission arrow.

Use a clear, visually attractive, high-contrast warm yellow or amber marker.

The arrow must be easily recognizable from a reasonable distance.

Mandatory behavior:

- Anchor the arrow to the actual destination.
- Keep it above the relevant object, character or location.
- Do not attach it to the player.
- Do not allow it to follow the camera.
- Allow subtle pulsing or rotation without changing its spatial anchor.
- Hide or update it when the relevant interaction is completed.
- Move it only when the objective changes.

When an NPC is the target, the marker may follow that NPC's actual position, not the player.

Following an incorrect environmental choice, restore the appropriate marker to the correct retry objective.

The fixed marker, mini-map destination and ground GPS must always remain synchronized.

## 11. Gameplay HUD Improvements

Preserve the current useful objective panel at the top of the screen.

The user likes its general appearance.

Refine rather than unnecessarily redesign it.

Separate points from the main objective and move them to an appropriate compact side or corner indicator.

Keep the objective short and clear.

Prioritize:

- Current task.
- Mini-map.
- Relevant interaction button.
- Backpack access.
- Camera control.
- Relevant contextual information.

Avoid showing unrelated controls simultaneously.

Keep gameplay objects visible.

Use comfortable touch targets and mobile safe-area handling.

Maintain English as the primary interface language for this update.

Preserve existing Arabic localization infrastructure for future work.

## 12. Preserve the Approved Interactive Lobby

Preserve and improve the previously approved lobby direction.

Maintain:

- Live 3D character.
- Family house and garden background.
- Interactive character rotation.
- Existing equipment preview.
- Actual mission progress.
- Five straight bottom navigation categories.

The categories are:

**Play — Map — Inventory — Progress — Challenge.**

Maintain the approved navigation behavior:

- First tap or swipe previews the selected category.
- The bottom navigation remains visible during previews.
- Second tap or contextual confirmation opens the complete corresponding screen.
- The full screen hides the bottom navigation.
- Returning restores the corresponding preview.

The Map preview must replace the central lobby presentation with the actual map.

Do not replace it with a simple station list.

Preserve the existing local two-player challenge.

Do not introduce unsupported currencies, online systems or fictional rewards.

## 13. Spatial and Functional Quality

Inspect every modified environment and interaction.

Verify:

- Correct scale.
- Grounding.
- Collisions.
- Furniture placement.
- Staircase clearance.
- Balcony accessibility.
- Tool grips.
- NPC positions.
- Camera clearance.
- Mission marker anchoring.
- Object placement.
- Logical interaction distances.

Prevent floating objects and unintended mesh intersections.

Allow intentional natural overlaps such as roots inside soil and fingers wrapping around handles.

Every important object must have a believable purpose, position and relationship with its surroundings.

## 14. Efficient Development Workflow

Use available Astra development capabilities for actual implementation.

Where supported:

- Inspect existing project files.
- Modify game-ready models.
- Improve materials.
- Inspect actual rendered output.
- Run Unity.
- Capture screenshots.
- Test gameplay interactions.
- Identify defects.
- Correct and retest.

Do not deliver concept images as completed gameplay.

Avoid:

- Repeated full-repository scans.
- Unnecessary asset regeneration.
- Duplicate systems.
- Excessive status reports.
- Redundant downloads.
- Unnecessary cloud builds.
- Repeated tests of unchanged systems.
- Unrelated technical experiments.

Use targeted tests during development and complete regression tests at integration checkpoints.

Do not purchase assets or use additional paid services without authorization.

Maintain Android performance and Unity 6 URP compatibility.

## 15. Implementation Priorities

A. Correct leg glitches, stair movement and tool grips.

B. Refine existing character models and animations.

C. Restructure the family house.

D. Restructure the family garden.

E. Improve the mini-map, GPS, fixed markers and HUD.

F. Improve Nile water and distant background scenery.

G. Integrate the educational and decision systems defined in PART 2.

H. Test and prepare the next coherent Android build.

Commit and push recoverable progress after meaningful milestones.

Record actual verification results and remaining tasks in the existing project documentation.

Do not begin a complete world redesign.

PART 2 defines the mandatory educational experience, progressive onboarding, environmental choices, What If simulations, positive and negative consequences, and mission recovery system.

---

# NEXT DEVELOPMENT UPDATE — PART 2 OF 2
## Animation-First Learning, Environmental Decisions, What If Consequences & Mission Recovery

This is the continuation of PART 1.

Both parts form one mandatory development update.

Preserve all previous approved educational objectives, existing valid mission systems and working technical implementations.

## 16. Core Educational Philosophy

The game must teach children through observation, exploration, visual demonstrations, decision-making, practical gameplay and visible environmental consequences.

Use the following learning cycle:

**Watch → Understand → Choose → Perform → Compare Consequences → Improve.**

The experience must feel like a real adventure game, not a traditional classroom lesson.

The child must learn:

- What the objects and tools are.
- How to use them appropriately.
- What responsible environmental behavior looks like.
- Why that behavior matters.
- What might happen if the alternative behavior is chosen.

The child must understand both outcomes even when the correct choice is selected on the first attempt.

Never require the child to deliberately select an incorrect or unsafe action merely to unlock its educational explanation.

## 17. Progressive Introduction and Onboarding

Do not introduce all mechanics, tools, characters and interface features simultaneously.

Guide the child gradually.

The opening adventure begins in the shared upstairs bedroom.

Use the following logical introduction sequence:

1. Introduce basic movement.
2. Introduce Hamza's backpack.
3. Demonstrate how to open the backpack.
4. Introduce only the currently relevant equipment.
5. Introduce the destination marker.
6. Introduce the mini-map.
7. Introduce GPS route guidance.
8. Guide Hamza downstairs.
9. Introduce the family members naturally.
10. Guide Hamza into the garden.
11. Reveal the central neglected area.
12. Introduce the first relevant environmental task.

Do not unlock or highlight unrelated tools prematurely.

Keep previously obtained items and progress saved.

Introduce Grandpa, Grandma and Hamza's brother individually.

Use short name labels and arrows pointing toward the relevant character.

Do not turn character introductions into lengthy conversations.

Experienced returning players should not be forced to repeat completed onboarding.

## 18. Mandatory Animation-First Education

All educational instruction must primarily use numbered, visually understandable 3D demonstrations.

Do not use Grandpa, Grandma or other NPCs delivering educational lectures.

Do not use lengthy dialogue boxes.

Do not use isolated moving arms or disconnected hands.

Do not depend on reading fluency.

Use recognizable real-world objects represented in the game's stylized-realistic 3D style.

### Presentation Modes

Mode A — Object-focused demonstration:

Show the relevant tools and objects moving in a clear, controlled explanatory animation.

Use highlights, movement, arrows, close-up framing and before-and-after states.

No human arms are required.

Mode B — Complete-character demonstration:

Use a properly animated complete character when human movement is necessary to understand the action.

Hands and arms must remain anatomically connected to the character.

Use close-up camera framing without creating the appearance of detached limbs.

Choose the simplest effective mode for each lesson.

## 19. Object Identification and Visual Labels

Introduce every important object individually.

Focus the camera on the actual object.

Show a clear arrow pointing directly toward it.

Display a simple English label identifying it.

Examples:

- Backpack.
- Gloves.
- Paper.
- Plastic bottle.
- Grabber.
- Pump.
- Paper bin.
- Plastic bin.
- Soil.
- Trowel.
- Sapling.
- Watering can.

The arrow must correctly identify the object being taught.

Do not display all labels simultaneously.

Introduce one object, demonstrate its purpose, then introduce the next relevant object.

Use short labels and recognizable visuals instead of explanatory paragraphs.

## 20. Numbered Tutorial Structure

Each instructional sequence must contain:

1. The problem or task.
2. The relevant object or tool.
3. The object's name.
4. The correct action.
5. The expected immediate result.
6. Independent player practice.

Use clear numbered steps.

Show one action prominently at a time.

Provide:

- Previous.
- Replay.
- Pause where appropriate.
- Next.
- Start Task.

Allow sufficient observation time.

Do not automatically advance important steps before the child has time to understand them.

At the end, show a brief animated visual summary of the complete sequence.

Then allow the player to perform the activity independently.

A tutorial preview must never automatically complete the real mission or award its completion points.

Reuse the same models and relevant animations in tutorials and gameplay.

## 21. Opening Mission — Restore the Family Garden

The family garden should initially appear attractive except for one clearly neglected central area.

The neglected area contains scattered safe waste, stagnant water and unsuitable soil.

Reveal the problems gradually through visual storytelling.

Guide the child through the existing approved mission dependencies.

The overall sequence includes:

- Discover the neglected area.
- Learn about relevant equipment.
- Identify waste.
- Collect safe litter.
- Learn sorting.
- Resolve stagnant water safely.
- Prepare the same central soil area.
- Complete the approved planting or tree activity.
- Observe gradual environmental improvement.

Introduce meaningful environmental decisions at the appropriate points in the existing story.

Do not create artificial choices during every basic movement or routine button press.

Preserve the educational meaning of each task.

## 22. Waste Identification and Sorting

Teach each waste category through actual recognizable 3D objects.

First, show a piece of paper.

Point toward it using an arrow.

Display Paper.

Then animate it moving toward the appropriate paper container.

Introduce a plastic bottle separately.

Display Plastic bottle.

Animate it moving toward the appropriate plastic collection container.

Continue with other approved categories individually.

Preserve the existing sorting rules, including residual waste where recycling is unavailable.

Use object pictures, matching symbols and simple labels.

Do not rely exclusively on container color.

After the demonstration, allow Hamza to collect and sort real gameplay objects.

Use appropriate protective equipment and the approved collection tool.

Incorrect sorting must preserve the object and provide a brief visual correction.

Do not delete previously collected materials.

## 23. Reusable Two-Choice Decision System

Each important environmental decision must offer two visually understandable alternatives.

Use two large visual cards.

Each card should contain:

- A recognizable 3D object or location.
- A simple action label.
- A clear selection state.

Both choices should have equal visual treatment before selection.

Do not reveal the correct answer through green or red styling, reward information or a preselected checkmark.

Do not ask the child to read long explanations.

After selection, activate the relevant mission objective and GPS destination.

Allow normal player-controlled movement and appropriate interactions where safe.

The selection itself must not award points.

Award progress only after the correct real gameplay objective has been verified.

## 24. Mandatory What If — Counterfactual Learning System

This is a core requirement of this update.

The child must understand both the positive and negative consequences of important environmental decisions, regardless of which choice is selected first.

Do not teach negative consequences only when the player selects the incorrect choice.

Create a reusable What If consequence presentation system.

Use the same consequence scenes, animation assets, camera presets and environmental objects for both routes.

### Route A — Player Chooses Correctly

Follow this sequence:

1. The player selects the responsible option.
2. The player receives the appropriate GPS destination.
3. The player travels to the destination.
4. The player performs the responsible action.
5. The game shows the actual positive result.
6. A short What If visual sequence demonstrates what could have happened if the alternative choice had been selected.
7. Return to the real, correctly completed world state.
8. Continue to the next mission objective.

The What If sequence must be clearly presented as an alternative imagined outcome, not something that actually happened.

Use a simple transition, a thought or alternative-path symbol, visual distinction and an optional short label such as What If?

Do not depend on the child understanding the written label.

The player must not lose progress, rewards, objects or environmental improvements during the alternative demonstration.

### Route B — Player Chooses Incorrectly

Follow this sequence:

1. The player selects the inappropriate option.
2. Activate its corresponding destination.
3. Allow normal movement toward that location.
4. Use an appropriate safe confirmation interaction.
5. Show the relevant negative environmental consequence.
6. Return to the latest safe decision checkpoint.
7. Restore the relevant objects, NPCs and inventory.
8. Reactivate the objective and destination marker.
9. Allow the player to choose again.
10. Once the responsible option is selected, allow the correct real action and show its positive result.
11. Continue the adventure.

Do not restart the entire level.

Do not punish the child by deleting completed progress.

Do not award points for incorrect or harmful behavior.

### Avoid Repeated Consequences

Track whether each educational consequence has already been seen.

If the player already watched the negative consequence after an incorrect choice, do not force them to watch the same complete consequence again after choosing correctly.

Use a short reminder or comparison where useful.

Allow voluntary replay.

The essential requirement is that the child experiences or observes both educational outcomes without redundant mandatory scenes.

## 25. Consequence Comparison

At the end of each important environmental decision, briefly compare the two possible outcomes.

Use simple animated visuals or two clear images.

For example:

Responsible action → cleaner river and safer surroundings.

Irresponsible action → polluted water and possible harm.

Use checkmarks and appropriate contrasting symbols after the decision and explanation.

Avoid text-heavy summary screens.

The comparison should be understandable even to a Grade 1 student.

Do not use fear, humiliation or excessive punishment as teaching methods.

Keep the experience encouraging.

## 26. Stagnant Water and Pump Introduction

The central garden restoration area contains stagnant or contaminated water.

Reveal the problem using camera framing and environmental highlighting.

Introduce the existing pump.

Point toward it using an arrow.

Display the simple label Pump.

Introduce Grandpa or the relevant trusted adult using a recognizable character marker.

Demonstrate visually that the equipment requires adult assistance.

The child should learn to ask an adult rather than operating potentially hazardous equipment independently.

### Decision

Option A: Ask an adult.

Option B: Take the dirty water to the river.

Present both options clearly without indicating the correct answer beforehand.

### Responsible Route

Guide Hamza toward Grandpa or the appropriate adult.

Anchor the destination marker above the adult.

Use a simple request gesture or interaction.

Do not use lengthy instructional conversations.

The adult accompanies Hamza to the garden.

Use the existing pump and sealed collection system wherever possible.

The adult operates the equipment.

Hamza observes from a safe position.

Show the stagnant water decreasing while the collection container fills.

The contaminated water is collected for appropriate disposal.

Never use this water for watering the tree or other plants.

Show the garden improving.

Complete the relevant mission objective only after the real interaction is verified.

### Alternative Negative Consequence

If the player chose the responsible route, present this as a short What If simulation.

If the player chose the incorrect route, activate the riverfront objective and allow the player to walk toward a safe observation point.

Use a safe contextual confirmation interaction.

Do not provide practical instructions for handling contaminated water, operating the pump independently or dumping contaminated water into the river.

Show an age-appropriate hypothetical cutscene illustrating what could happen if polluted water entered the Nile.

The sequence should visually connect:

1. Polluted water entering the river.
2. Pollution spreading through the water.
3. Potential harm to fish and aquatic habitats.
4. Reduced water quality.
5. Possible illness if contaminated water is consumed without appropriate treatment.
6. A simple clinic or hospital scene where affected people receive care.

Show the progression through understandable animations rather than explanatory paragraphs.

Do not show graphic suffering.

Do not imply that every pollution incident immediately causes illness or that normal treated drinking water is automatically unsafe.

Use realistic cause-and-effect relationships.

### Final Outcome

If the player originally chose correctly, return to the successfully restored garden and continue.

If the player originally chose incorrectly, restore the previous decision checkpoint and allow the child to ask the adult for help.

Reuse the same negative consequence cinematic in both routes.

## 27. Waste Disposal — Environmental Decision

After collecting and sorting the relevant materials, introduce the waste-disposal decision.

Option A: Deliver the waste to the appropriate collection or recycling location.

Option B: Leave the waste in an unsuitable outdoor location.

Use recognizable destination visuals and short action labels.

### Responsible Route

Guide Hamza to the relevant collection point using the mini-map, GPS and fixed world-space marker.

Allow the player to deliver the collected materials through an actual interaction.

Preserve the existing waste categories and appropriate disposal rules.

Show the positive result through visual storytelling:

- Cleaner surroundings.
- Appropriate waste collection.
- Reduced visible litter.
- Relevant materials entering recycling where possible.
- Useful recycled products appearing later through existing mission relationships.

Preserve the previously established educational outcomes and later rewards.

Do not imply all waste can be recycled.

### Alternative Negative Consequence

If the player chooses the correct option, show what could have happened through the What If system.

If the player chooses the incorrect option, guide Hamza toward an unsuitable outdoor waste area outside the family property.

After the contextual interaction, show the hypothetical consequence cinematic.

An irresponsible waste handler arrives and collects the improperly discarded material.

Use an ordinary neutral character design.

Do not associate irresponsible behavior with poverty, homelessness, clothing, physical appearance or social class.

Through a distant cinematic transition, show that the waste has subsequently been burned.

Do not show ignition methods.

Do not allow the child to start a fire.

Show:

1. Waste left in an unsuitable location.
2. The waste being improperly handled.
3. Smoke rising.
4. Smoke spreading into surrounding areas.
5. Nearby people experiencing possible coughing or discomfort.
6. Animals moving away.
7. Vegetation and the surrounding environment exposed to air pollution.

Use a short, clear visual cause-and-effect sequence.

Represent possible impacts realistically.

Do not imply that all plants die immediately or that every exposed person becomes seriously ill.

### Final Outcome

If the player originally chose correctly, return to the real successful disposal state and continue.

If the player originally chose incorrectly, restore the collected waste and previous decision checkpoint.

Reactivate the responsible delivery objective.

Allow the player to try again.

The player must understand the alternative outcome even when they chose correctly from the beginning.

## 28. Apply What If to Other Existing Decisions

Preserve existing documented environmental decision branches.

Relevant examples include:

- Paper disposal and air pollution.
- Plastic bottles and river pollution.
- Mixed waste and blocked drains.
- Stagnant water and safe adult-assisted removal.
- Other previously approved environmental habits.

Use the same reusable decision and consequence framework.

Do not create a different technical system for each environmental lesson.

Do not unnecessarily invent new missions outside the approved educational proposal.

Where different incorrect choices share the same consequence, reuse the existing cinematic components.

Each meaningful decision must have an educationally appropriate positive and negative outcome.

## 29. GTA-Inspired Mission Retry and Checkpoint Recovery

Incorrect environmental choices must not permanently fail the level.

Use a lightweight mission recovery system integrated with the existing save architecture.

After a negative outcome:

- Show a simple Try Again indication.
- Restore the latest valid decision checkpoint.
- Restore the active mission state.
- Restore relevant objects.
- Restore relevant inventory.
- Restore NPC positions where necessary.
- Restore the player's safe position.
- Reactivate the destination arrow.
- Recalculate the GPS route.

Preserve all previously completed activities.

Do not restart the entire level.

Do not delete legitimate rewards.

Prevent duplicate rewards and duplicated inventory.

Keep hypothetical consequence scenes separate from the persistent gameplay world.

The child should be able to continue naturally and correct the mistake.

## 30. Soil Preparation and Planting

After the relevant waste and water objectives are complete, guide Hamza toward the same restored central garden area.

Introduce the necessary equipment individually.

Use arrows, recognizable 3D models, minimal labels and numbered animations.

Demonstrate the existing approved sequence:

1. Prepare or dig the soil.
2. Place the approved seed or sapling.
3. Cover it appropriately.
4. Obtain clean water.
5. Water correctly.
6. Observe the immediate planted result.

Use the actual existing mission plant species and equipment.

Do not replace an approved tree-planting activity with an unrelated vegetable activity.

Preserve later garden-bed planting and harvesting systems.

Teach growth through clearly represented elapsed time and care.

Do not show an instantly mature plant immediately after placing a seed.

## 31. Cinematic Direction

Use short in-engine cinematic scenes rather than extensive dialogue.

Prioritize:

- Natural camera movement.
- Object close-ups.
- Clear actions.
- Environmental transformation.
- Character gestures.
- Visual cause-and-effect.
- Before-and-after comparisons.

Keep the main educational presentations free from lectures.

Story-related interactions may remain where necessary, but they must not replace the visual teaching system.

Create visually distinct transitions for alternative What If outcomes.

The child must understand the difference between:

- What actually happened.
- What could have happened.
- What they need to do next.

Use the existing environments and reusable models.

Avoid building an entirely separate world for every cinematic.

Provide replay and appropriate pacing.

## 32. Reusable Technical Architecture

Inspect the existing mission, tutorial, animation, navigation and consequence systems before implementing new features.

Extend existing systems whenever suitable.

Create reusable lesson and decision data containing:

- Lesson identifier.
- Relevant objects.
- Short labels.
- Ordered demonstration steps.
- Animation references.
- Camera presets.
- Correct and incorrect options.
- Destination references.
- Interaction validation.
- Positive consequence reference.
- Negative consequence reference.
- What If playback state.
- Consequence-viewed flags.
- Retry checkpoint.
- Completion and reward conditions.

Use the existing state machine and save infrastructure.

Avoid parallel or incompatible mission systems.

Keep educational consequence playback isolated from persistent gameplay state.

Save educational progression consistently.

## 33. Gradual Feature Unlocking

Introduce interface features and equipment only when needed.

Gradually introduce:

- Movement.
- Backpack.
- Interaction controls.
- Mission markers.
- Mini-map.
- GPS.
- Relevant tools.
- Environmental choices.
- Progress information.

Highlight one important feature at a time.

Use an arrow pointing toward the relevant button or object.

Allow the child to practice each new interaction before introducing additional complexity.

Keep unrelated equipment and tasks unavailable or visually inactive until appropriate.

Preserve existing unlocked features for returning players.

## 34. Testing and Acceptance

Test the actual existing Unity project.

Verify:

- Foot placement on steps and raised surfaces.
- Stair traversal.
- Tool grip and orientation.
- Character animations.
- House interior navigation.
- Both bedrooms and balconies.
- Garden access.
- Central restoration area consistency.
- Fixed destination arrows.
- Mini-map and ground GPS synchronization.
- Progressive onboarding.
- Object labels and arrows.
- Numbered tutorial playback.
- Independent player practice.
- Correct choice on the first attempt.
- Incorrect choice followed by retry.
- What If playback after a correct choice.
- Prevention of repeated mandatory consequence scenes.
- Correct positive and negative outcomes.
- Checkpoint restoration.
- Inventory preservation.
- Reward duplication prevention.
- Save compatibility.
- Mobile rendering performance.

Specifically verify that a child who always selects the correct answers still observes the relevant negative consequences.

Also verify that hypothetical scenes never permanently change the correctly completed world state.

Capture genuine screenshots at meaningful visual milestones.

Distinguish source-code verification, Unity runtime testing and Android device testing.

Never claim testing that was not performed.

## 35. Credit and Resource Efficiency

Reuse existing:

- Materials.
- Meshes.
- Textures.
- Character rigs.
- Animations.
- Environment assets.
- Mission logic.
- Save infrastructure.
- Existing consequence scenes.
- Cameras.
- UI components.
- Navigation systems.

Use the same negative cinematic for both incorrect-choice feedback and correct-choice What If demonstrations.

Use one reusable lesson system.

Use one reusable decision system.

Use one reusable consequence presentation system.

Use one compatible checkpoint recovery system.

Reuse existing functionality before implementing replacements.

Avoid unnecessary asset regeneration, excessive documentation, repeated full-repository scans and redundant cloud builds.

Use targeted development tests followed by coherent integration testing.

Do not spend additional third-party money without authorization.

Credit efficiency must never justify incomplete educational behavior, unsafe design or false verification claims.

## 36. Execution Priorities

Complete the combined update in this order:

A. Fix movement, feet and hand interactions.

B. Refine existing characters.

C. Restructure the family house and garden.

D. Improve navigation, GPS, markers and HUD.

E. Implement progressive onboarding.

F. Implement numbered animation-first tutorials.

G. Extend existing environmental choices.

H. Implement the reusable What If consequence system.

I. Implement reliable retry and checkpoint recovery.

J. Integrate, test and optimize the complete experience.

K. Prepare a coherent Android build when the required integration checks pass.

Do not finalize the complete ten-station map during this update.

Preserve all valid previous development work.

## 37. Persistent Development and Handover

Treat credit exhaustion and session interruption as expected possibilities.

Maintain the existing project documentation:

- AGENTS.md
- MASTER_PROMPT.md
- PROJECT_STATE.md
- NEXT_STEPS.md
- HANDOVER.md
- ROADMAP.md
- GAME_DESIGN.md
- DECISIONS.md
- KNOWN_ISSUES.md
- TEST_REPORT.md
- CHANGELOG.md
- BUILD_GUIDE.md

Update existing documentation rather than creating redundant copies.

Record this combined two-part update as the latest approved direction.

At each meaningful milestone:

1. Save actual project changes.
2. Run relevant verification checks.
3. Record completed and unfinished work.
4. Record the exact next action.
5. Commit and push.
6. Verify remote persistence.

Never commit credentials, tokens or private keys.

Avoid destructive Git operations.

Do not wait until the entire update is complete before saving progress.

## 38. Final Acceptance Standard

The project must become a polished, coherent educational adventure that teaches children through gameplay, animation, meaningful decisions and visible consequences.

The child must learn both what to do and why alternative irresponsible actions may be harmful.

Correct choices must still provide counterfactual learning.

Incorrect choices must provide consequences and opportunities for correction.

Educational demonstrations must remain animation-first and visually understandable.

Preserve the strengths of the existing project.

Improve the specific weaknesses identified by the user.

Do not restart the game.

Do not replace working systems unnecessarily.

Do not claim unverified completion.

Communicate progress concisely in Egyptian Arabic.

**Begin actual implementation of both approved parts immediately.**

## Execution override • 15 December 2026

Use source, geometry, animation and diagnostic evidence for targeted corrections, including movement. Record pending Play Mode checks. Continue independent work without the editor. No cloud builds. The owner handles packaging.

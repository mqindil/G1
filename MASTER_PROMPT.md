# Our Growing Street • Master instructions

This file preserves the owner briefs in order. The latest corrective brief and its verification limits are at the end. They take precedence on the points they change. Keep future approved amendments dated and append-only. Related inherited design choices and implementation assumptions are distinguished in DECISIONS.md. Internal tools, private data, account credentials and session metadata are outside the project brief.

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


## Corrective brief • after 61e6098

# OUR GROWING STREET
## Corrective Visual, UX, Navigation, Environment and Gameplay Update

**Project:** Existing Unity 6 URP Android game
**Repository:** https://github.com/mqindil/G1
**Previously established development branch:** `feature/maadi-restoration` (verify the current active branch and latest remote revision before editing).

Read this entire document before implementation. Both parts form one continuous corrective update based on the latest actual screenshots and user feedback. All earlier approved requirements remain applicable unless explicitly superseded here. This is an incremental update, not a new project.

**Mandatory principle:** Preserve → Reuse → Refine → Replace only when necessary.

## PART 1 — Visual design, UX, navigation and environment

### 1. Lobby improvements

- Remove or reposition the large pump/container obstructing the lobby foreground. Preserve its gameplay functionality and correct mission location; use a dedicated lobby camera or presentation state if necessary.
- Keep Hamza clearly visible and improve camera composition, spacing, visual balance, lighting and overall polish.
- Retain the approved five straight bottom navigation cards: Play, Map, Inventory, Progress and Challenge. Improve their icon alignment, padding, proportions, typography and selected-state feedback.
- Refine the mission panel and player information, using actual saved data only. Maintain English as the primary interface language and preserve existing localization support.
- Preserve interactive character rotation, equipment previews and all existing working functionality. Do not add unsupported currencies, online systems or duplicate menus.
- Make targeted refinements rather than redesigning the entire lobby.

### 2. Lobby map preview and full-screen map

- First tap on Map or swipe to Map: replace the central lobby content with a large, clear preview of the actual map, retaining the bottom navigation bar.
- Second tap on the selected Map card or explicit confirmation: open a true full-screen map occupying the available display; hide the lobby navigation and unrelated HUD.
- Eliminate dark masked areas, partial dimming, split visibility, inappropriate overlays and incorrect viewport or canvas sizing.
- Provide a clear Back action that restores the Map preview. Preserve existing map interactions and saved progression.
- Apply the same preview/confirmation principle to the other lobby categories. Do not automatically enter a mission when swiping.
- Do not finalize or invent the ten-station layout before the dedicated story review.

### 3. Navigation guidance, arrows and mini-map

Distinguish three different navigation elements. Improve each independently while keeping their targets synchronized.

**Tutorial callout arrow**
- Use a clean literal arrow with a recognizable shaft and arrowhead, optionally a restrained curved doodle-style pointer.
- Point precisely to the object, interface button or person being introduced. Use simple labels and strong contrast.
- Avoid the current bulky block-like arrows and labels covering important objects or faces.

**Fixed world-space destination marker**
- Use a clean, high-contrast marker inspired by the readability of GTA and Red Dead Redemption, without copying their assets.
- Keep the marker anchored above the actual active target, not attached to the player or camera. If the target is a moving NPC, follow that NPC only.
- Use a restrained pulse, clear silhouette and appropriate distance scaling. Avoid giant opaque 3D arrows obstructing gameplay.
- Update or hide the marker only when the objective changes or completes.

**Continuous ground GPS**
- Replace disconnected, randomly appearing chevrons with a visually continuous route that leads all the way to the active destination, using a restrained connected path with directional indicators.
- Follow genuinely walkable routes through doors, corridors, stairs, gates and streets. Never route through furniture, walls, water or blocked terrain.
- Recalculate after deviations and mission changes. Keep the route anchored to the traversable world and avoid flickering or z-fighting.
- Preserve an option to disable ground guidance. Avoid excessive effects and expensive rendering.

**Mini-map**
- Substantially improve the current small, low-contrast and unclear mini-map. Use recognizable building outlines, paths, roads, floor-aware navigation and clear visual hierarchy.
- Show the player's position and facing direction, the destination X or equivalent symbol, relevant NPCs after introduction, and a continuous GPS route.
- Increase usable map size without obstructing the gameplay view. Maintain a readable mobile layout and clear GPS status.
- During onboarding, use a literal callout arrow pointing at the actual mini-map and a simple label such as Map. Demonstrate how the player follows the route.
- Ensure the mini-map, world target and ground route always refer to the same objective.

### 4. Progressive onboarding

- Introduce mechanics individually, not all at once. Preserve the existing progressive onboarding and improve its sequencing and presentation.
- Begin in the shared bedroom. Introduce movement, Backpack, the relevant item, Destination, Map and GPS in a logical order as needed.
- Introduce the family members naturally, then guide the player to the garden and the first relevant task.
- Use short labels, visual demonstrations and opportunities for practice. Do not reveal unrelated tools and controls prematurely.
- Preserve completed onboarding flags for returning players.

### 5. Character and NPC introductions

- When introducing Grandpa, Grandma and the brother, use clear camera framing that shows their faces and bodies appropriately.
- Place name labels beside or above the character with sufficient separation. Never place a rectangle over the face or eyes.
- Use a clean arrow pointing to the character without intersecting their head or body.
- Improve NPC presentation and minor visual defects while preserving their established identities and existing rigging.

### 6. Text and instructional UI

- Improve the current rectangular panels through better typography, alignment, spacing, contrast, restrained corners and visual hierarchy.
- Use concise English labels that Grade 1 children can recognize alongside visuals.
- Keep the current useful objective panel and separate compact points display, refining rather than replacing them unnecessarily.
- Avoid lengthy instructional text, redundant overlays and clutter.
- Respect landscape mobile safe areas and ensure comfortably sized touch targets.

### 7. House interior and architecture

The house must look and function like a spacious, believable two-story family home beside the Nile. Reuse current architecture, materials and furniture wherever appropriate.

**Upper floor**
- Widen rooms and circulation areas. Ensure the exterior dimensions match the interior.
- Shared bedroom: two properly modeled single beds, two study desks, chairs, appropriate storage, a window overlooking the garden and accessible balcony.
- Grandparents' bedroom: one believable double bed, two bedside tables, wardrobe, appropriate simple furniture, window and accessible balcony.
- Fix crude or malformed bed meshes, proportions, mattresses and placement. Leave enough space to walk around furniture.
- Connect both rooms through a logical landing and staircase.
- Both balconies must be accessible and have appropriate railings and doors.
- Reposition or prune the existing trees so no branches or leaves penetrate either balcony, bedroom, roof, or other interior spaces. Verify actual geometry and camera views, not merely the tree trunks.

**Ground floor**
- Enlarge and organize the living area, dining space, kitchen, staircase, entrance and garden access.
- Keep furniture simple but believable. Do not overcrowd the house or build unnecessary rooms.
- Fix clipping, intersecting geometry, blocked paths, floor flicker, camera clearance and mismatched door/window placements.
- Preserve natural movement between floors and slightly faster, believable stair descent. Address previously reported foot/leg glitches on raised surfaces through targeted corrections and documented verification.

### 8. Garden restructuring

- Retain the attractive existing vegetation, materials and environmental assets, but make the space clearly read as an organized private family garden rather than a random courtyard.
- Use connected lawn areas, intentional flower beds, paths, seating and equipment storage. Reduce excessive paving and unnecessary clutter.
- Make the central neglected restoration area look like natural ground containing the approved waste, weeds and stagnant water.
- Remove the premature circular raised planting surround at the tree location. The sapling should initially be planted directly in the restored ground. A protective surround may be added later only if justified by the approved growth stage.
- Preserve later planting-bed functionality; relocate or redesign the existing raised beds if needed rather than deleting working activities.
- The actual area cleaned and drained must logically connect to the soil restored and planted. Reflect the saved mission state in its visual appearance.
- Improve stagnant-water appearance, pump placement and equipment storage. Avoid random scattered machinery or objects without a gameplay purpose.

## PART 2 — Gameplay, consequences, world structure and stability

### 9. Village identity and distant environment

- Preserve the current successful architecture and visual assets. Make the setting more convincingly read as a contemporary village beside the Nile, not an isolated courtyard or generic city.
- Improve the spatial organization of houses, roads, riverbanks, vegetation and agricultural areas.
- Fill visibly empty horizon and corner views, including land beyond roads and across the Nile, using low-cost distant houses, fields, trees and terrain.
- Reuse meshes, materials, instancing and LODs. Do not build expensive accessible locations without a gameplay requirement.
- Maintain cheerful natural lighting and improve water appearance where needed with lightweight URP-compatible techniques.
- Inspect representative camera angles for empty terrain, floating scenery and illogical arrangements.

### 10. Gate, street and exterior destinations

- Make the family gate physically lead to a coherent outside street with safe traversable paths and a clear connection to the opposite side.
- Provide actual walkable routes to approved waste disposal destinations and a safe Nile observation area.
- Organize the vendor into a believable small shop or roadside stall situated beside the street, not randomly placed inside the garden or blocking the gate.
- Preserve existing vendor and later market functionality.
- Ensure navigation, colliders, objectives and camera behavior work when leaving and returning to the property. Keep crossings safe and avoid unnecessary traffic systems.

### 11. What If and environmental choice system

Preserve the previously approved animation-first and counterfactual learning design. Do not replace it with a static comparison screen alone.

Every significant environmental decision must teach both outcomes, even when the player chooses correctly first.

**Correct route:** choice → player-controlled travel → responsible interaction → actual positive result → short hypothetical What If animation showing the alternative negative result → return to the real completed world → next objective.

**Incorrect route:** choice → player-controlled travel along the selected branch → safe contextual confirmation → negative consequence cutscene → restore decision checkpoint → reactivate choice and guidance → allow the player to perform the correct route.

- Present both options neutrally before selection, without revealing the correct answer through color, checkmarks or rewards.
- Do not award points merely for choosing an option or for harmful choices.
- Preserve completed tasks and legitimate rewards when retrying. Restore relevant inventory, objects, NPCs, active objective and GPS.
- Track viewed consequences; reuse the same cinematic and avoid forcing the child to watch a previously completed negative consequence again after correcting the choice.
- Make hypothetical scenes visually distinct from actual world state. Allow voluntary replay.
- Keep the player involved through movement and safe interactions rather than merely selecting a card and watching an unrelated clip.

### 12. Specific consequence scenarios

**Dirty water**
- Preserve the correct adult-assisted removal route.
- For the incorrect alternative, allow Hamza to navigate toward the safe riverfront destination and confirm the hypothetical disposal choice. A nonfunctional symbolic carried prop may be used to preserve the gameplay feel without allowing realistic contaminated-water handling or teaching a dumping procedure.
- Show a clear animated causal sequence: polluted water entering the Nile in a simulation, pollution spreading, possible effects on aquatic life and water quality, and possible illness from consuming untreated contaminated water.
- Where appropriate, show a brief age-appropriate clinic scene without graphic suffering. Avoid implying that every incident causes immediate illness.
- Restore the relevant decision checkpoint after the incorrect route. If the player originally chose correctly, return to the correctly restored garden without losing progress.

**Wrong waste disposal**
- Give the child a meaningful choice between appropriate collection/recycling and leaving waste in an unsuitable outdoor location.
- Allow travel through the gate and street to the corresponding destination and a safe contextual interaction.
- Show the possible negative result through a short non-interactive cinematic: improperly discarded waste, an irresponsible handler, subsequent burning shown from a distance without ignition methods, smoke spreading, possible discomfort to people and effects on animals and vegetation.
- Use a neutral NPC design; do not associate irresponsible behavior with poverty or appearance.
- Reuse existing waste-category consequence scenes and preserve documented paper, plastic, mixed waste and drainage lessons. Do not falsely imply all waste is recyclable.
- On retry, restore the waste and relevant mission state without duplicating items or rewards.

### 13. Grandpa assistance and pump interaction

- Teach the name Pump through a literal arrow and simple label. Show that potentially hazardous equipment requires adult assistance.
- Guide Hamza to Grandpa using the fixed marker and GPS. Use a simple request gesture rather than an instructional dialogue.
- Grandpa should visibly retrieve or move the existing wheeled pump/collection equipment, position it at the stagnant-water area, and perform the assisted removal in a believable animated sequence.
- Hamza observes from a safe position. Show the water level falling and the sealed collection container filling in a synchronized way.
- Keep the correct disposal process separate from clean irrigation water. Never use the contaminated water to irrigate the tree.
- Preserve player agency through safe movement and request interactions. Reuse existing machinery, NPC movement, animation and mission infrastructure.

### 14. Cutscenes and animation-first educational quality

- Improve all existing instructional and consequence cutscenes: staging, camera composition, pacing, animation, object visibility, lighting and cause-and-effect clarity.
- Educational presentations must not become Grandpa/Grandma lectures or text-heavy conversations.
- Use recognizable 3D objects, one numbered step at a time, literal callout arrows, simple labels and clear animated demonstrations.
- Use object-only demonstrations or a properly animated complete character when necessary; never a disconnected floating arm.
- Provide Previous, Replay, Next and Start Task as appropriate. Give children enough time to understand before independent practice.
- Show the expected immediate result through animation. Preserve realistic plant growth over elapsed time.
- A static two-image What If comparison can serve as a brief summary only, not a substitute for the animated causal sequence.
- Reuse the same models, environments and cinematic components across teaching and gameplay.

### 15. Hand, tool and first-person interaction fixes

- Correct the visibly broken-looking hand and tool grip in the current gameplay screenshots.
- Inspect first-person tool offsets, wrist rotation, finger placement, grip sockets, handle scale, elbow posture and camera framing. Remove obsolete positioning adjustments made for the former HUD where applicable.
- Ensure fingers wrap naturally around handles and the working end of the tool is correctly oriented.
- Keep third-person interactions consistent, with natural posture and synchronized contact with the target object.
- Prevent floating tools, disconnected limbs, body clipping and awkward rotations. Preserve inventory and equipment bindings.

### 16. Planting and soil visual logic

- Remove the premature circular surround and other visually unexplained shapes from the early planting stage.
- Plant the approved sapling in the actual restored central ground area, using the existing mission sequence.
- Preserve the approved planting, covering, clean watering and gradual growth objectives.
- Add any future protective border only at a justified later stage. Do not show an already mature tree or finished garden before the player completes the relevant work.

### 17. Critical What If freeze and progression blocker

Treat the reported What If hang/stop as a high-priority blocker, not merely a visual issue.

- Inspect the existing mission state machine, UI button listeners, cutscene completion events, coroutine/Timeline lifecycle, time-scale and input locks, checkpoint serialization and transition guards.
- Determine the actual cause using available evidence. Do not assume that any specific mechanism is responsible without inspection.
- Ensure Replay, Continue and retry actions work reliably. Prevent duplicate listeners, overlapping transitions and callbacks that never complete.
- Make consequence completion idempotent; restore input, HUD, camera and appropriate time-scale when leaving the cinematic.
- Preserve the real mission state during hypothetical playback. Provide a recoverable fallback to the last valid checkpoint if a cinematic fails.
- Test correct-first-choice → What If → Continue; wrong-choice → consequence → retry → correct action; Replay followed by Continue; repeated taps; save/resume during or after consequence; and subsequent planting progression.
- Do not mark runtime behavior verified unless it was actually tested. If Unity is unavailable, use targeted source checks and prepare deterministic runtime regression cases, then continue other feasible work.

### 18. Coherent mission flow

- Verify the complete navigable route between bedroom, stairs, downstairs, garden, family members, gate, street, exterior disposal locations and the next task.
- All active objectives must point to the actual relevant destination. Do not leave stale arrows, obsolete GPS routes or conflicting prompts.
- Ensure the same restoration area and objects maintain coherent state across cleaning, water removal, planting, consequences, retry and save/resume.
- Preserve previously approved educational content, local two-player challenge, progression and later missions.

### 19. Focused QA and acceptance criteria

Verify at meaningful checkpoints:

- Lobby composition without foreground obstruction; five-category navigation and clear full-screen map behavior.
- Readable mini-map, continuous ground GPS, fixed world marker and literal instructional arrows.
- Character labels that never obscure faces; readable instructional UI and gradual onboarding.
- Spacious coherent house, correct beds, both balconies, vegetation clearance, stairs, grounded feet, collision and camera behavior.
- Organized garden, natural early planting ground, Nile village and populated distant scenery.
- Gate-to-street access, roadside shop and safe exterior destinations.
- Natural first-person and third-person tool grips.
- Adult-assisted pump sequence, both decision routes, animated counterfactual learning, reliable What If transitions and retry.
- Save compatibility, inventory and reward integrity, later planting progression and mobile performance.

Use actual rendered screenshots and runtime tests where available. Clearly distinguish static checks, Unity runtime results and Android-device verification. Never represent concept images or untested code as verified gameplay.

### 20. Execution order, resource efficiency and persistent progress

1. Inspect the latest actual project state and relevant existing systems. Establish a persistent checklist of all requirements in this document.
2. Prioritize the What If progression blocker and any reproducible critical regressions, then correct navigation and UI flow.
3. Refine lobby, house, garden, village layout and outside routes using existing assets.
4. Improve tools, character presentation, onboarding, pump interaction and animated educational consequences.
5. Run targeted checks as work progresses and integration regression checks at meaningful milestones.

- Reuse current meshes, textures, materials, prefabs, scripts, rigs, animations, mission logic, save systems, cameras, and existing consequence scenes.
- Preserve Unity GUIDs, metadata, dependencies and valid working functionality. Avoid rebuilding the entire city or duplicating systems.
- Avoid repeated full-repository scans, redundant downloads, unnecessary asset generation, excessive reports, unrelated experiments and repeated screenshots of unchanged scenes.
- Unity Editor unavailability must not block the whole update. Implement justified targeted corrections, document individual runtime blockers and continue other feasible tasks. Revisit deferred work when the necessary capability becomes available.
- Do not trigger Unity Cloud builds or upload builds to Unity. The user handles building separately. Do not incur paid external costs without permission.
- Commit and push meaningful recoverable checkpoints to GitHub incrementally, verify remote persistence, and update existing project state, next steps, handover, decisions and test documentation. Never commit credentials or secrets.
- Record completed, pending and blocked requirements, actual verification results and the exact next action. Do not wait until the entire update is finished to save progress.
- Continue across all feasible remaining requirements, not just one task. Do not restart, reduce the approved scope, stop for routine confirmations or deliver only a plan.
- Communicate concisely in Egyptian Arabic. Do not claim unverified completion.

Begin actual implementation of both parts immediately, using the latest verified project state as the foundation.

## Owner amendment • 16 December 2026

# OUR GROWING STREET
## Corrective Update V2 — Actual APK Defects, Navigation, House, Village and Consequence Gameplay

**Project:** Existing Unity 6 URP Android game.
**Repository:** https://github.com/mqindil/G1
**Basis:** Latest user gameplay screenshots and feedback (16 December 2026).

This is a targeted continuation of the existing project, not a new design or a remake. Read the latest approved briefs, existing corrective instructions and handover records. These requirements supersede older instructions only where explicitly changed. Do not assume an older branch or commit is the latest: verify the repository's actual active development branch, remote head, recent work and the source revision used for the latest tested APK. Preserve work completed since previous briefs.

**Mandatory principle: Preserve → Reuse → Improve → Replace only when necessary.** The current graphics, character art, lobby foundation, architecture, materials, vegetation, shaders, gameplay systems and educational content are valuable. Keep them. The user is reporting remaining implementation defects, not requesting another complete reconstruction. Treat repeated defects as unresolved until demonstrated otherwise.

## 1. Priority and evidence

- Inspect the attached latest APK screenshots before changing code. Record each defect below as a separate acceptance item; do not close items merely because a previous task was marked complete.
- Prioritize blockers and physical interaction defects: What If progression, house/stair clearance, step/leg glitches, tool grips, gate-to-river connectivity, and actual decision execution.
- Then refine navigation graphics, HUD, lobby, cutscenes and the village composition. Keep the existing approved visual style.
- Review the exact systems affected, their existing assets and tests. Do not scan or regenerate the entire project repeatedly.
- If the Unity Editor is unavailable, inspect the source, scene generation, transforms, geometry, colliders, animation and state logic; make targeted evidence-based changes and prepare runtime validation. Clearly record what is not runtime-verified. Continue other feasible work rather than stopping the entire update.

## 2. Lobby and compact icon-based HUD

### Lobby

- Preserve the approved live 3D lobby with Hamza, family garden and five aligned bottom categories: Play, Map, Inventory, Progress, Challenge.
- Make small but meaningful refinements to camera framing, character prominence, spacing, typography, card proportions, contrast and visual balance. Avoid rebuilding the lobby or discarding its working interactions.
- Ensure no unnecessary gardening container, equipment, NPC or foreground object distracts from or obscures the character. Do not remove mission assets from gameplay just to clean the lobby composition.
- Use the existing actual mission state and player progress. Keep English as the default interface language. Preserve existing localization infrastructure.
- First selection/swipe previews the category with the bottom bar visible. A second tap/confirmation opens the corresponding full feature screen without the bar. Map preview must show the actual map; full map fills the safe screen, with no unrelated dark mask or partially obscured map. Back restores the selected preview. Preserve this behavior for all five categories.

### Gameplay HUD

- Replace the unnecessarily large text-based points and nearby status/distance panels with coherent compact icon-led indicators.
- Show a recognizable points symbol (e.g. a star or leaf) with the actual numerical value. Use a destination/pin or route icon with the actual remaining distance (e.g. 9 m). No fake currency or invented counters. Use a clear GPS icon/toggle rather than a large always-visible GPS ON text panel if the state remains understandable.
- Retain essential information and accessibility: icons must be recognizable, have suitable contrast and, where needed, brief labels on first introduction. Do not hide numerical values or make controls ambiguous.
- Align backpack, camera, menu, points, GPS and distance controls within consistent safe-area margins. Keep the current central objective panel where useful, but reduce excessive visual weight, improve lettering and avoid blocking the world. Introduce controls gradually.
- Preserve useful touch target dimensions on landscape phones; decorative UI must not consume gameplay space or steal touch input.

## 3. Rework the three navigation arrow types

The current yellow line and very large white solid triangular arrows are an improvement in functionality but remain visually crude. The current minimap has large empty margins and simplified block shapes that are difficult to interpret.

Use the legibility and restraint of premium open-world navigation as inspiration, not copied proprietary UI or assets. For reference, Red Dead Redemption 2 distinguishes story objectives with yellow radar indicators and offers regular/expanded/compass radar modes. See https://blog.playstation.com/?p=204745 and the official RDR2 PC manual at https://media-rockstargames-com.akamaized.net/rockstargames-newsite/img/manuals/en_us/RDR2-PC-MANUAL-EN.pdf. The ground route below is an original design for this educational game, not a claim that RDR2 uses it.

### A. Instructional callout arrows

- Make a literal, elegant pointer: a clear shaft and arrowhead, optionally slightly curved like a clean doodle arrow. Use consistent stroke thickness, a restrained amber accent and dark outline when needed for contrast.
- The arrow tip precisely identifies the relevant object/person/button. Use a short English label beside it, with the minimum necessary text. Introduce one thing at a time.
- Place labels outside the character's face, object silhouette and relevant hand/tool contact. Automatically choose a safe empty side of the screen and clamp inside the safe area. No labels on Grandpa's or Grandma's faces.
- Reuse one callout component; avoid a different decorative arrow design per lesson.

### B. World-space destination marker

- Use an original small high-contrast downward-pointing arrow/chevron with a distinct silhouette, subtle dark outline and restrained amber highlight. Add a gentle pulse only if it aids visibility.
- Anchor to the exact target location or NPC. Do not attach it to the player or camera. Do not shift the anchor as Hamza walks. A moving NPC marker follows only that NPC.
- Ensure reasonable legibility at a distance and avoid giant opaque meshes, intersections, obscured targets and erratic size changes. Use a screen-edge direction indicator separately if the target is outside the view.
- Hide/update only when the objective is actually reached or changed. Restore the appropriate marker after retry. Preserve the X or agreed destination symbol on the minimap.

### C. Continuous ground GPS

- Keep the useful connected route concept. Replace the current thick bright strip and disproportionately large white triangular arrows with a refined narrow continuous warm-gold line/ribbon and small readable directional chevrons integrated into it. Use natural spacing and subtle contrast rather than excessive glow.
- The route must connect the player's walkable position to the actual destination all the way, including indoor segments, stair flights, garden paths, the open gate, sidewalks, the designated street crossing and riverfront approach.
- Do not route through a bed, wall, closed fence, raised obstacle, shop, vehicle path outside the crossing, or water. Route along a valid surface and conform to terrain/stairs without clipping or z-fighting; only visible route segments need render, but the underlying route must be continuous.
- Recalculate after deviation or objective changes, not unnecessarily every frame. Respect floor transitions and use appropriate occlusion. No stale route pointing to a previous objective or unreachable wall.
- Let the player toggle ground assistance off. Keep route, distance, minimap and destination marker synchronized using one navigation source of truth.

## 4. Minimap and exterior map readability

- Improve the actual map geometry and rendering, not merely its frame color. Remove wasteful blank margins, use the available area efficiently, and show clear building footprints, rooms/doors, streets, walkable paths, sidewalks, riverbank and the target where relevant.
- Use a restrained, high-contrast palette: distinguish walkable paths, structures, water and navigation route. Clearly distinguish Hamza's heading, target, and relevant introduced characters using recognizable symbols instead of unexplained letters.
- Ensure north/facing indication and floor-aware transitions are coherent. Show route continuity between interior and exterior without projecting paths through walls.
- Make the minimap easy to recognize at a glance on a phone. Permit tapping to expand. Teach the map once visually, then preserve completion of that onboarding step.
- Preserve existing station data and map functionality. Improve navigability of the current playable area; the final ten-station map remains deferred until story review. No invented stations or large new unsupported locations.

## 5. Expand the real family house and correct the bed

The grandparents' room currently has a crude oversized rectangular double bed with a thick frame/footer and very restricted walking clearances. The staircase view shows a tight landing beside a wall/partition. Fix the physical layout, not just camera angle or surface colors.

- Increase the actual house footprint and internal room/circulation dimensions where needed, preserving the approved exterior style and materials. Maintain consistent exterior walls, window positions, doors, floors and balconies with the new interior. Do not arbitrarily scale furniture or characters to hide clearance problems.
- Grandparents' bedroom: one genuinely modeled double bed with believable proportions, frame, mattress, pillows and bedding, two separate bedside tables, wardrobe and walkable clearance on both sides/at the foot wherever layout allows. Reuse and refine existing furniture meshes first; replace malformed bed geometry if necessary. No disconnected, overlapping or oversized slabs.
- Hamza and brother's bedroom: preserve two single beds, two desks, chairs and storage. Both bedrooms must remain accessible and have logical balcony access overlooking the garden.
- Ensure balcony doors and railings work; move/prune trees so foliage, branches and trunks do not penetrate balconies or rooms. Do not remove attractive existing vegetation unnecessarily.
- Ground floor: enlarge and logically organize the living room, dining table, kitchen, entrance, garden exit and circulation paths. Maintain a believable house for four family members; avoid expensive unnecessary additional rooms.

### Staircase and wall defect

- Inspect the exact stair, landing, adjacent wall/partition, rail, collider, ceiling clearance and camera geometry. Reposition or reshape the obstructing wall/partition as necessary. Do not simply remove colliders while leaving solid visual barriers.
- Provide sufficient clear stair width, headroom and upper/lower landing space relative to the character capsule and third-person camera. Add a logical handrail or protective parapet where appropriate. Keep appropriate collision on boundaries.
- Ensure the player can approach, turn onto the stairs, descend and ascend naturally without getting stuck on an invisible edge, being pushed into a wall or clipping through it. Preserve slightly faster natural descent as approved.
- Recheck floor flicker, mismatched surfaces, doors and all navigation waypoints after changing dimensions. Use furnished interior walkthroughs rather than only exterior screenshots.

## 6. Leg/foot glitch on raised beds — physical bug, not an art request

The latest screenshot shows Hamza's leg visibly sinking/intersecting a raised planting bed during traversal. The issue remains despite previous instructions. Preserve the current good character appearance and controller where possible.

- Reproduce stepping onto, across and off the specific raised beds/edges. Inspect actual capsule movement, ground probe/raycast hits, step offset, collider shape and height, pelvis compensation, animation timing and per-foot IK target validity. Distinguish animation snapping from frame-rate stutter.
- Use a consistent locomotion grounding solution. Avoid conflicting transform movement, physics corrections and IK updates. Smooth valid ground-height transitions, reject inappropriate side-wall/steep-surface hits and avoid invalid or rapidly switching support surfaces.
- Prevent leg collapse, extreme knee rotation, foot penetration, hovering, foot sliding or body clipping. Use the right stride for the actual speed and safe, coherent geometry.
- Decide whether raised beds should be walkable: if a bed is not intended as a walking surface, use a clear physical boundary and route around it; if intended to be traversable, implement believable stepping with correct height and sufficient space. Never allow a visibly broken pose simply because the collider permits traversal.
- Preserve the later planting mechanics of the beds. Prefer targeted corrections or relocation over duplicating systems. Verify normal lawn, curbs, doorstep, stairs and raised beds after the change.
- Acceptance: record a continuous actual walk across representative steps from front/side/back camera angles when runtime access exists. A single standing screenshot or successful compilation is not proof this bug is fixed.

## 7. First-person right-hand grabber grip

The latest first-person screenshot shows the right gloved hand grasping a straight end of the tool at an unnatural wrist/handle angle, with a poorly framed forearm. This must be fixed for actual interaction, not covered by UI.

- Inspect the complete existing grabber mesh, real handle/trigger location, hand socket, wrist axis, skeleton, animation/IK, first-person camera offsets and previous offsets made for the old interface.
- Make a recognizable ergonomic grabber handle and working jaws using existing assets where suitable. Position the right palm and fingers around the correct grip; orient the thumb/fingers and trigger naturally if visible. The forearm should extend naturally from the lower-right view, with neutral wrist alignment and appropriate scale. The tool's working end must reach the target logically.
- Provide consistent attachment transforms between first- and third-person; adjust view-specific pose/framing without moving the actual tool interaction origin incorrectly. Do not use a disconnected floating arm in tutorial shots.
- Test idle, walking, equipping, picking up, carrying, sorting, switching tools and camera modes. Prevent floating grips, hand-through-handle intersections, twisted elbows, obstructed targets and clipping. Verify other tools that reuse the same grip system; do not rebuild the successful character model.

## 8. Village identity, garden gate, road and two sidewalks

The current environment looks attractive but still reads as a repeated urban compound. The screenshot of the yard perimeter shows a fence/wall where the player needs a real exit. The user explicitly wants a coherent village by the Nile.

- Retain the existing architectural style, meshes, textures, plants, shaders and lighting. Change layout, density, variety and landscape composition rather than remaking every asset.
- Organize the family property as a large private garden plus a two-story family house, enclosed by a believable boundary with an actual openable pedestrian gate. The gate must have clear posts, opening width, visible connection to the street and matching collision/navigation opening. Replace the obstructing fence segment where appropriate.
- Build a physically continuous route: garden path → family gate → house-side sidewalk → designated pedestrian crossing → Nile-side sidewalk → safe riverfront access/interaction point. Include **two continuous sidewalks, one along each side of the road**, curbs and a recognizable crossing with safe curb transitions. Provide room for Hamza to walk without clipping fences, walls, trees or traffic.
- Route all related missions through this actual walkable geometry. Preserve existing roads and traffic systems where safe; use a simple controlled crossing/traffic pause or existing safe crossing behavior instead of adding a costly traffic simulation. No jump over fences or teleport to the Nile.
- Position the outside vendor in a small clearly identifiable shop or stall beside the road, not obstructing the gate, sidewalk or crossing. Preserve existing market and vendor interactions. Keep neighboring entrances, gardens and street furniture spatially logical.
- Make the surroundings recognizably contemporary rural riverside: varied clusters of low-rise houses, visible agricultural plots/fields, trees, smaller side roads, believable riverbank and village edges. Avoid stereotypical decorations or an entirely identical row of copied villas.
- Fill empty sightlines beyond the village, road, river and at the corners/horizon with low-cost distant terrain, fields, simplified houses and vegetation. Reuse instanced/LOD assets. Make distant scenery visually continuous, not an empty flat plane or floating facades. Avoid expanding the accessible world unnecessarily.
- Keep the organized family garden with one central neglected natural soil area. Preserve the same location for cleaning, draining and planting directly in the ground; no premature circular planting border. Keep the currently approved later agricultural gameplay.

## 9. Environmental choice sequence — actual gameplay to the Nile

The user specifically rejects a route that ends at a wall, ends before the river or jumps immediately into a cutscene after selecting the wrong choice. Preserve the existing two-choice educational and What If framework, while improving agency and spatial continuity. Keep all negative environmental effects fictional, age-appropriate and separate from the real persistent game state.

### Responsible branch: ask Grandpa

- Introduce Pump with a precise visual callout and simple name. The player walks to Grandpa and uses a short request gesture/button, not a lecture.
- Grandpa visibly retrieves the existing pump/wheeled collection equipment, moves it along a clear path to the actual stagnant-water patch, positions it correctly and handles the removal. Show the water level decreasing and closed collection container filling together. No unexplained prop teleport or equipment operating by itself.
- Hamza observes at a safe distance. Preserve proper disposal and use separate clean water for planting.
- Show the actual successful result. If the alternate consequence has not yet been viewed, show the short What If cinematic, then return to the actual restored garden and continue without losing any progress.

### Incorrect branch: river disposal

- If the player chooses the irresponsible alternative, retain real player control and update the objective to the riverfront. Use the existing symbolic/sealed fictional container or equivalent nonfunctional game prop so the player can visibly carry it, with believable body and hand animation. Do not teach actual handling of contaminated water or operating a pump unsupervised.
- The player must be able to walk from the restoration area through the gate, along the sidewalk, across the designated crossing, along the opposite sidewalk and to the Nile interaction point. Show the continuous GPS and anchored marker throughout.
- At a valid safe riverfront spot, display a contextual **Dump** button with a simple icon. It should be unavailable before arriving at the correct position; the player chooses when to press it. Do not automatically trigger the cutscene merely because the player selected the wrong option or reached the gate.
- On pressing Dump, show a short stylized, non-instructional animation representing the fictional disposal and a visible polluted-water effect entering the river, then seamlessly begin the negative consequence cinematic. The action is a hypothetical mission branch; no realistic free-form contaminated-water handling, instructive dumping technique, crossing barrier penetration or direct access to unsafe water is necessary.
- Show the cause-and-effect chain: polluted water enters the Nile, spreads, changes nearby water quality, can affect aquatic life, and may harm health if contaminated water is consumed untreated. If using a clinic scene, keep it brief and show possible outcomes, not guaranteed immediate illness or graphic suffering.
- No reward for the harmful decision. After the consequence, restore the valid decision checkpoint, container/inventory, relevant NPCs, real garden state, objective and GPS. Let Hamza choose again without losing earlier tasks. No permanent pollution in the correct persistent world.
- The same negative cinematic must be reusable as the What If preview after choosing correctly, so a child always learns both outcomes without being forced to choose wrong. Track viewed consequences; avoid repeated mandatory playback if already seen, and allow optional replay.

### Other environmental branches

Apply the same coherent player-controlled route → meaningful interaction → visible consequence → resume/retry pattern to existing waste disposal, paper, bottles, mixed waste and drainage lessons. Retain the earlier approved neutral waste-handler and non-interactive smoke/air-pollution consequence without showing how to ignite waste. Preserve actual educational objectives, material categories, existing later consequences and rewards.

## 10. Cutscene and educational presentation quality

The current demonstrations/cutscenes still feel crude or unrealistic. Improve the content and continuity, not only their UI.

- Use existing in-engine models, cinematic cameras, animation, scene management and effects before creating additional assets. Make each sequence read like a coherent scene from the same game.
- Stage actual positions, object scales, actors, props, directions and cause-and-effect. Avoid abrupt prop appearances, inexplicable camera jumps, actors inside geometry, excessive empty shots, random effects, stiff poses and inconsistent environments.
- Use short understandable shots with deliberate framing, natural camera movement, appropriate lighting, clear action, a visible immediate result and a smooth return to gameplay. Show what matters; avoid unnecessarily long or visually busy cinematics.
- Educational tutorials remain animation-first: recognizable 3D objects, one numbered step at a time, literal callout arrows, minimal English words, a clear final expected result, replay and Start Task. No Grandpa/Grandma instructional conversations, long text or isolated flying arms. Use complete characters for human-action demonstrations or clear object-only animation where appropriate.
- Differentiate a fictional What If outcome from the real world through a simple visual transition/alternative-path symbol, without relying on text. Show a concise comparison after the alternative. A static comparison card alone is not a complete consequence sequence.
- Preserve the positive/negative decision teaching logic and previous progressive onboarding. Correctly choosing every task must still teach each relevant alternative negative outcome.

## 11. What If stability and regression tests

Treat the previously reported freeze/stop at What If as unresolved unless verified in the latest tested version. Inspect existing state machines, animation completion events, UI listeners, time-scale, input locks, transitions, save and replay behavior. Avoid duplicating the mission system.

- Consequence playback must resolve exactly once, restore control/HUD/camera and preserve or restore the correct checkpoint. Provide a safe recovery path if playback fails or is interrupted; do not leave the player trapped on a dark/static screen.
- Check correct-first route → actual result → What If → Continue; wrong river route → player arrival → Dump button → cinematic → retry → correct Grandpa action; repeat/rapid taps; replay → Continue; save/resume before, during and after playback; later planting. Prevent duplicated items, rewards, callbacks and lost progress.
- Verify the same behavior for existing waste routes, and test return from both indoor and outdoor missions. Future scene improvements must not break earlier missions, save compatibility or local challenge functionality.

## 12. Acceptance checklist and implementation workflow

Keep a persistent requirement-by-requirement checklist with source locations, status and verification evidence. Use these as release gates for the corrective update:

| ID | Required acceptance |
| --- | --- |
| UI-01 | Lobby is refined without removing existing features; preview and full-screen map behave correctly. Points/distance/GPS status are compact icon-led controls with real values. |
| NAV-01 | Tutorial callouts point to the right object; destination marker stays on the target; ground GPS is visually refined, connected and routes around real obstacles. |
| NAV-02 | Minimap is recognizable, floor-aware, readable on a phone and synchronized with actual route and character heading. |
| HOME-01 | Expanded house contains both coherent bedrooms, correctly modeled grandparents' double bed, functional balconies and unclipped living/dining/kitchen spaces. |
| HOME-02 | Stair wall/partition no longer obstructs traversal; player and camera can ascend/descend safely, with believable feet. |
| MOTION-01 | No obvious leg collapse, penetration or snapping on the specific previously reported raised-bed route, steps and curb transitions. |
| TOOL-01 | First-person right hand visibly grips the correct grabber handle, wrist and tool orientation remain natural in motion; third-person interactions remain correct. |
| WORLD-01 | Family gate leads to street; continuous sidewalks exist on both sides, with a safe designated crossing and walkable riverfront access. Vendor does not block the route. |
| WORLD-02 | Existing visual quality retained, village identity and distant views improved, garden remains organized and mission soil remains coherent. |
| CHOICE-01 | Correct route: adult visibly moves pump, removes water safely and shows positive outcome plus alternate What If if needed. |
| CHOICE-02 | Wrong river route: normal movement with carried game prop, actual gate/street/crossing/Nile access, contextual Dump activation, visible simulated disposal then cinematic, and safe retry. |
| FILM-01 | Clear believable animated cause-and-effect, no detached tutorial arms or lectures, reusable alternative consequences, reliable return to gameplay. |
| STATE-01 | No What If progression deadlock, duplicate rewards/items or lost checkpoints; subsequent planting and other existing missions still work. |

Where Unity/runtime access exists, use deterministic views and actual gameplay recordings/screenshots to inspect changed areas, including both sides of each stair and road crossing, both hand perspectives, the entire wrong-branch route and before/after consequence state. Test correct and incorrect branches separately. Verify mobile layout at representative screen ratios and measured performance where possible.

Where runtime access does not exist, run targeted source/geometry/regression checks and record the exact unverified runtime cases. Do not claim that a device-visible glitch or freeze has been fixed merely because code compiles. The user's tested APK remains the acceptance reference until a newer revision is tested.

### Resource use and persistence

- First recover the latest real source and relevant defects. Reuse valid previous changes, existing meshes/materials/textures, character rigs, scene builders, navigation, mission state, cinematic assets and test utilities. Do not regenerate current successful assets or restart development.
- Make focused corrections in dependency order: critical state blocker; house geometry and traversability; motion/grip; gate/crossing/Nile path; navigation/HUD; cinematic and village polish; integrated regression checks. Resolve routine technical choices autonomously. If a specific task is genuinely blocked, record it and continue all other feasible requirements.
- Preserve Unity asset GUIDs, metadata, dependencies, all valid gameplay, curriculum and save behavior. Keep rendering/mobile resource budgets practical; use low-cost reusable assets for scenery.
- Avoid repeated full repository scans, redundant downloads, speculative asset generation, expensive tests on unchanged systems and lengthy reports. Do not sacrifice essential verification merely to save credits. Do not purchase assets or use paid external services without permission.
- **Do not trigger Unity Cloud Builds or upload builds to Unity. The user handles building separately.** Prepare source for the existing build pipeline; record source revision and test limitations for the next user-built APK.
- Commit and push meaningful recoverable checkpoints to the verified active development branch; verify remote persistence. Maintain the existing brief, project-state, handover, next-steps, issue and test records instead of creating redundant documentation. For each checkpoint record completed/pending/blocked IDs, actual evidence, changed files, revision and exact next action. No credentials in the repo, no destructive resets, no unauthorized automatic merge.
- Continue through all feasible acceptance items, not only the first defect. Save frequently so another authorized session can resume after credit exhaustion. If a runtime blocker remains, explicitly distinguish implemented-but-unverified from verified fixes. Never announce full completion while mandatory items are still open.

Report progress concisely in Egyptian Arabic, focusing on what changed, supporting evidence, remaining issues and the next action. **Begin actual targeted implementation immediately.**

# OUR GROWING STREET
## Corrective Update V3 — Interactive Map, House, Unified Planting Site & Cinematic Quality

**Project:** Existing Unity 6 URP Android adventure
**Repository:** https://github.com/mqindil/G1
**Basis:** Latest user feedback and seven gameplay screenshots, 16 December 2026. The latest observed Android delivery is Android5 / 7a43f8f; verify the actual current source, repository, active branch and APK revision before editing. Do not revert to this historical revision if newer valid work exists.

This document supplements all previous approved instructions. Its explicit corrections take precedence over conflicting previous choices. The user likes the existing visual style, character, lobby foundation and many of the latest improvements. This is targeted refinement of the real game, not a new project.

**Preserve → Reuse → Improve → Replace only when necessary.**

## 1. Recover the latest state and act on observed defects

- Read current repository instructions, handover, milestone records and previous approved briefs; inspect the latest actual implementation and the supplied screenshots. Do not assume that earlier tasks are complete merely because they were reported as done.
- Preserve the current successful character, UI improvements, roads, assets, materials, textures, vegetation, house style, animations, mission logic, navigation, checkpoint data and educational content unless explicitly changed below.
- Use the latest screenshots as defect evidence. Fix root causes rather than covering problems with new HUD elements, changing the camera arbitrarily or modifying unrelated systems.
- Maintain a compact checklist of each defect with implementation status, actual evidence, affected files, revision and next action. Continue through all feasible tasks. Do not stop after a single correction.
- Do not start a separate Three.js game or rebuild the whole Unity project.

## 2. Real interactive map (not an enlarged minimap)

There must be two distinct map experiences based on the same accurate world data.

### A. Gameplay minimap

- Refine the compact map in the upper left into a clear, readable open-world-style navigation radar, inspired by the clarity of GTA V without copying its visual assets or exact interface.
- Use a clean, compact preferably circular or softly rounded radar frame, a distinct player heading arrow, legible roads, walkable paths, building outlines, river and recognizable destination markers. Prioritize the immediate surrounding area instead of an overcrowded floor plan.
- Indoors, display the correct floor and useful corridor, doorway and stair information. Transition to the exterior navigation map when the player exits. North/heading, floor indication, player location and destination must remain accurate.
- Make useful route information visible at a glance. Avoid large empty margins, unclear shapes and unexplained initials. Use intuitive icons for relevant family members only when introduced.
- Maintain the existing compact points, backpack, camera, route toggle and distance indicators. Do not revert them to oversized text panels.

### B. Expanded interactive map

- Opening the map must NOT simply magnify the small top-left minimap. Implement a dedicated interactive map presentation with the actual village geography, readable terrain and accurate locations.
- Show the property, streets, sidewalks, crossing, Nile, nearby buildings/shops, accessible paths, current player position and active mission destination. The map must be grounded in the actual playable geometry.
- Support one-finger dragging/panning, pinch zoom and sensible zoom bounds. Support selecting available locations or waypoints where allowed by the existing progression, a recenter-on-player action and a clear Back action. Locked or unavailable locations should be recognizable and should not start unsupported missions.
- Use current objective and GPS route as a distinct connected line. Do not replace a mandatory mission target with an arbitrary waypoint. Show the player's position even when the map is panned or zoomed out, with a recenter control.
- From the lobby, first selecting or swiping to Map replaces the central preview with the real interactive map overview while the five bottom category cards remain visible. Second selecting Map opens the full-screen interactive map without the lobby navigation bar. Back restores the preview. From gameplay, tapping the minimap opens the dedicated full map and returning restores the exact gameplay state.
- No dimmed half-screen, unrelated overlay, duplicated HUD, inaccessible controls or loss of progression. Preserve Play, Inventory, Progress and Challenge interactions.
- Keep the final ten-station story/map distribution deferred; this task improves the real present map, local wayfinding and organization, not an invented complete campaign layout.

## 3. Navigation arrows and the missing door marker

The screenshot introducing the door shows a callout pointing at a tiny or missing target marker. Other screenshots show a circular downward icon apparently over the character or floor rather than above the actual intended objective. Distinguish the following three visual systems; never treat them as interchangeable.

### Tutorial identification arrows
- Use a clean literal arrow with a shaft, clear arrowhead, smooth shape, dark/contrasting outline and restrained warm yellow accent. A subtle curved doodle style is acceptable if consistent.
- The arrow must point exactly to the named object, interface element, character or destination. Position the short label beside it, without covering the object, face, hand or action.
- In the Destination onboarding step, show both the actual door and its visible fixed destination marker. The child should clearly learn what the marker means. Do not point to empty space or a barely visible artifact.

### Fixed mission destination marker
- Replace unclear circular/downward icons with an attractive, immediately recognizable original mission marker: a clean downward arrow/chevron, legible silhouette, consistent contrast and subtle motion if helpful.
- Anchor the marker at the actual destination, just above the door, stairs entry, NPC, equipment or other relevant target. The marker must never appear attached to Hamza, float at his feet or follow the camera.
- Check target transforms, floor coordinates, visibility distance, depth/occlusion, render layers, UI projection and scale. Fix the missing/intersecting door marker in the screenshot. A marker behind a wall may use a separate unobtrusive screen-edge indicator, not an incorrectly positioned target marker.
- Use a single active source of truth for the actual mission target. During floor transitions, guide to the proper stair/door route without falsely indicating a point directly through the floor. Update only when the objective changes or is completed.

### Continuous ground GPS
- Preserve the existing useful connected route but improve its appearance: a neat thin gold path, gentle corners where safe, well-sized directional chevrons at appropriate intervals, limited visual clutter and readable contrast. Avoid huge white triangle meshes, inconsistent orientation, heavy glow and z-fighting.
- Route continuously through actual walkable space around furniture, through accessible doorways, stairs, gates, both sidewalks and crosswalks to the real active target. No passing through beds, walls, trees, fences or river.
- Keep map, marker, route and remaining distance synchronized. Maintain the route toggle, recalculate efficiently on deviations or target changes, and test in both first- and third-person modes.

## 4. Enlarge and improve the family house — physical layout and decoration

Current screenshots show tree branches crowding and penetrating the balcony view; narrow rooms/camera clipping; a bed with poor placement; and outdoor decorative pennants extending into the interior. Correct the actual geometry and arrangement, not only the visual framing.

### House dimensions and rooms
- Increase the real house footprint and useful internal room areas to make it feel like a believable two-story family home with generous circulation for Hamza, brother, Grandpa and Grandma. Reuse the current attractive exterior materials and architectural style.
- Keep two upper bedrooms: shared boys' room with two single beds, two desks, chairs and a suitable wardrobe/storage; grandparents' room with one properly modeled double bed, two bedside tables and wardrobe.
- Position the bed headboards against suitable solid walls. Do not leave furniture arbitrarily facing open circulation, place a bed in front of a wardrobe, obstruct access to its doors, or overlap furniture. Leave adequate walking and camera clearance around beds and bedside tables.
- Improve bed proportions, mattress, bedding, pillows, headboards and frames where necessary. Use existing reusable models/materials first. Improve wall art/picture frames and simple interior decor; mount pictures correctly on walls at coherent heights, not floating or intersecting the surface. Match decoration with each room's function.
- Ensure both balconies remain genuinely accessible and have correct doors, railings and standing space. Align the external windows, doors, balconies, roof and interior dimensions.
- Enlarge the ground floor, keeping a comfortable simple living area, dining table and chairs, kitchen, entrance and traversable staircase. Maintain believable furniture spacing, usable doors and clear travel between rooms. Do not add expensive irrelevant rooms.

### Trees and exterior decoration
- Reposition the two trees nearest the house balconies, preserving their existing attractive models and completing their visible crowns where necessary. Place them where trunks, branches and foliage do not penetrate either balcony, windows, walls, roof, indoor rooms or camera travel space. Consider the full bounds of foliage, not merely the trunks.
- Audit exterior strings of flags/pennants, ornamental beams, fences, lights, flower boxes and other props. Move the decoration shown intruding into the house entirely outdoors or remove that particular conflicting decoration.
- Resolve clipping, z-fighting, mismatched geometry and unrealistic hanging/framing. Use natural intentional overlaps only.

### Camera, staircase and traversal
- Refine camera collision and close-range framing so the third-person camera does not become buried in Hamza's back/backpack, furniture or walls. Allow smooth recovery after a tight turn. Do not make the camera clip through the house to avoid an obstacle.
- Preserve the established locomotion, fix any remaining step/foot glitches and check sufficient stair width, landing and camera headroom. Keep the previously approved slightly faster natural stair descent.
- Walk through both bedrooms, balconies, stairs, living room and garden in both camera modes; inspect view from inside and outside. When Unity runtime is available, verify actual rendering, not merely source dimensions.

## 5. One approved planting site — no more misleading raised beds

**Mandatory design correction:** The existing central natural ground restoration area is now the only approved location for the first tree-planting mission. The three raised planting platforms shown in the screenshots are not approved as first-mission planting destinations.

- Remove the three raised planting beds/platforms from the current garden's visible Level 1 layout. Reuse their visual space as organized lawn, simple greenery or clean open ground, choosing the least costly coherent layout. The user explicitly authorizes their visual removal. Do not reintroduce them as planting destinations for the first mission.
- Preserve reusable later agricultural mechanics, assets, crop logic, save data and approved curriculum for future activities without requiring those three beds to remain physically present in the opening garden. If older progression references those objects, migrate or remap safely rather than breaking saves or deleting later mission code.
- Make the natural central neglected soil patch the single source of truth for first-mission cleanup, waste removal, stagnant-water removal, soil preparation, planting and follow-up care. Use a stable site/anchor reference in the existing mission system.
- Tutorial camera, object positions, lesson props, map pin, world-space marker, GPS destination, interaction/collision target, planting hole and actual sapling growth must all refer to THAT SAME LOCATION.
- Do not demonstrate planting on a raised platform and send the player somewhere else. Do not give instructions about three unused beds. Do not introduce an unexplained circle or raised border around the young tree; planting is directly in the ground.
- Keep the remainder of the garden organized, accessible, attractive and consistent with the previously approved family garden.

## 6. Correct the planting demonstration and actual planting animation

The current Cover roots tutorial shows a raised bed, largely featureless soil and a small tool/prop appearing without a clear planting action. It is not an understandable visual lesson.

- Rework the existing planting animation, camera, props and timing. Use the approved tree/sapling species and existing game assets. Show the relevant objects clearly within the actual restored ground area.
- Present a clear numbered sequence, one action per step: identify the appropriate soil and tool; dig the required planting hole; place the sapling with visible roots/root ball; cover the roots while keeping the trunk above ground; obtain clean water and water the soil appropriately; show the planted young sapling and correct final appearance.
- Use a properly posed complete character (or a carefully staged object-only demonstration) with identifiable tools and appropriate contact. Never show a disconnected floating arm, unexplained floating tool, invisible sapling, instant fully mature tree or a prop moving without a clear purpose.
- Make soil opening, sapling placement, covering and watering visually distinct via mesh/state animation, appropriate camera close-ups and economical soil/water effects. The real gameplay should make the same physical changes after the player performs each step.
- Keep the lesson demonstration separate from persistent gameplay state; it must not award points or complete the task for the player. Replay/Previous/Next/Start Task must work and return the player with the correct real site and objective.
- Preserve the approved gradual plant growth, sunset/night and next-day inspection, and all other already approved mission content. No use of contaminated water for irrigation.

## 7. Complete pump trolley and improve water animation

- Keep the existing adult-assisted pump scenario. The entire pump system must move together as one coherent wheeled assembly: pump/motor, frame, wheels, collection tank/container and associated visible hose/attachments as appropriate. Do not make separate necessary components appear later or teleport independently.
- Grandpa retrieves and guides the complete moving assembly to the SAME actual stagnant-water patch. Wheels contact the ground and rotate plausibly; the assembly does not pass through walls, plants, furniture or the character. Reuse the existing model and NPC animations.
- At the correct position, animate the adult-assisted operation from a safe distance: visible coherent connection to the relevant collection equipment, synchronized decreasing puddle level and increasing contained water/gauge, and an understandable completed state. Avoid invisible fluid transfer, unexplained disappearance or unsynchronized animations.
- Improve the dirty-water appearance as a contained, visibly different stagnant puddle, including believable shallow edges, color, lightweight surface motion and water-level change. Improve the Nile surface separately, with restrained directional ripples, natural color and reflections appropriate to URP/mobile.
- Keep contaminated water sealed and separate from clean irrigation. The fictional incorrect branch still uses the previous player-controlled travel to the river, contextual Dump action and consequence cinematic, with safe retry. Do not create unsafe real-world operating instructions.

## 8. Cinematic upgrade — short video clips where genuinely better

The latest What If clinic screenshot looks like two characters standing in front of an isolated flat wall and sign; the environment and animation do not communicate the intended consequence convincingly. Improve ALL educational and environmental films, beginning with the weak ones. The user is open to pre-rendered video rather than the current crude runtime scenes.

### Select the best practical production method
- Inspect actual available tooling and existing assets. Choose the least costly method that achieves a clear professional result: improved in-engine cinematics (Unity cameras/Timeline/animation), or short pre-rendered animated videos using the game's own models, rigs, textures and environments.
- If Unity Editor is not available but Blender is available, consider building small reusable scripted shot scenes using the established assets and rendering frames/animation through Blender's background/CLI rendering. Encode locally with an available tool such as FFmpeg. Inspect a low-resolution animatic and representative frames before spending resources on a final render.
- If an authorized video generation tool is genuinely available, investigate whether it can produce consistent short clips with character/object continuity and the approved visual style. Do not invent access to a video generator or assume an external repository is installed. Do not download huge model weights, install arbitrary unverified software, use paid video APIs or purchase assets without authorization.
- Do not abandon Unity or switch to another game engine. Do not depend on network streaming for essential lessons. No unrelated stock footage, inconsistent photorealistic characters or copyright-restricted assets.
- Useful verified documentation for implementation:
  - Blender background/command-line rendering: https://docs.blender.org/manual/en/latest/advanced/command_line/render.html
  - Unity video compatibility for target devices: https://docs.unity3d.com/6000.0/Documentation/Manual/video-sources-compatibility-target-platforms.html
  - Verify installed versions and supported features before selecting an implementation.

### Video playback and interaction
- If using video, integrate a reusable presentation layer into the existing tutorial/consequence system. Keep numbered steps, minimal identifying labels, visual callout arrows, replay, previous/next, pause and Start Task/Continue as applicable. Videos replace poor presentation, not the actual hands-on activity or decision logic.
- Prefer short mobile-friendly landscape MP4 clips (H.264 where supported) and reasonable resolution/bitrate appropriate for target Android devices. Verify native decoding on the actual target platform. Keep APK size, memory and startup costs practical; load only the current needed clip. Preserve source assets and reproducible render instructions.
- Test clip preparation, completion, error callbacks, pause/resume, replay, skipping where permitted and application background/resume. Ensure a failed or unavailable clip has a meaningful fallback and cannot block the mission. Release video resources and restore exact camera/HUD/input/mission state when leaving playback.
- Do not report a static concept image, an unrendered script, an animatic or placeholder wall scene as a completed cinematic.

### Content and storytelling
- Use short coherent shots with deliberate camera framing, clear motion, believable actors and real cause-and-effect. The clinic, if used, must have a recognizable clean interior with appropriate furniture, staff/patient staging and natural gestures; no empty wall with floating scenery or sky appearing through the sides.
- For the incorrect water choice, show a clear fictional environmental consequence: pollution enters and spreads in river water, possible effects on aquatic life and health if untreated contaminated water is consumed. A brief clinic shot can show possible illness and care, without graphic suffering, exaggerated inevitable effects or a medical lecture.
- For waste disposal, preserve the approved non-interactive environmental consequence of improper disposal, smoke and possible harm. No detailed fire-starting instructions or negative stereotypes.
- Correct choices must still show the alternate What If outcome when not yet viewed. Wrong choices continue through their actual interactive route before the film, followed by retry of the current decision only. Keep all earlier valid progress.
- For instruction clips, use real recognizable tools/objects stylized consistently with the game, clear movement and numbered steps. No NPC lectures, excessive text or floating human limbs.

## 9. What If progression blocker — verify every branch

The user reports that at least one What If sequence may still be broken; the exact branch is not confirmed. Investigate all existing branches rather than guessing one.

- Inspect the real mission state machine and consequence playback lifecycle, completion/error events, input locks, time-scale, camera/HUD transitions, retry and persistence. Reuse and fix the current infrastructure, not an incompatible second mission system.
- Ensure every branch has a deterministic exit and restores control, even if an animation/video fails or the user pauses/resumes the app. Completion must happen at most once.
- Test correct choice → positive result → unseen What If → Continue; incorrect choice → actual interaction → negative consequence → retry → correct choice; replay, repeated taps, save/resume, and subsequent planting progression. Verify each existing water, paper, plastic, mixed-waste and drainage branch as applicable.
- Do not award points for watching a clip or choosing a harmful option. Preserve prior items, legitimate rewards and completed stages. Do not force repeat full mandatory consequence viewing if it has already been seen; allow voluntary replay.
- Log the exact branch, state and reproduction steps for any remaining issue. Never mark a runtime freeze resolved solely because code compiles.

## 10. World layout, river craft and village coherence

- Preserve the successful existing environment while organizing the whole current playable village more deliberately: appropriate house footprints and property boundaries, family garden, village lanes, small shops, sidewalks on BOTH sides of roads, safe designated crossing, riverbank and existing mission locations.
- Improve boat models and their placement, proportions, silhouettes, hulls/sails where relevant, alignment to water level, motion and spacing. Reuse existing usable meshes and materials; avoid floating boats, sinking hulls, repetitive identical placement or unnecessary heavy simulation. Do not prioritize unnecessary boat gameplay.
- Improve the village identity with varied scale/density of contemporary low-rise housing, modest agricultural fields, trees and natural horizon context across the river and beyond roads. Fill visually empty distant areas using low-cost reusable geometry/vegetation and LODs. Do not build a completely new world.
- Inspect every modified location for random, purposeless, intersecting or illogically placed objects. Keep the playable map orderly and spatially legible, with coherent routes and believable surroundings. Avoid exaggerated cultural stereotypes and unnecessary ornaments.

## 11. Icons, tutorial visual hierarchy and transitions

- Keep the useful existing instruction design, but improve its presentation so a Grade 1 learner can understand the action without fluent reading.
- Use recognizable 3D object close-ups, purposeful lighting, readable labels, consistent arrow styles, clean negative space and clear camera composition. Introduce one object/action at a time; show the expected result before Start Task.
- Present two-choice options with a clear representative icon or visual thumbnail plus a short action label. Both options must receive neutral equal visual emphasis BEFORE choosing; do not reveal the correct answer through green/red color, checkmarks or reward indicators beforehand.
- Add consistent icons alongside the actual words for navigation and transition controls: Previous (left chevron), Replay (circular arrow), Pause (pause), Next (right chevron), Start Task/Continue (play or forward). Show meaningful enabled/disabled states and preserve actual touch behavior. Do not use decorative icons without meaning.
- Improve step numbers, progress indicators, spacing, alignment, panel typography and animation transitions. Keep buttons sufficiently large for mobile while avoiding oversized panels masking the action. Keep the interface English-first and preserve localization.
- Use brief in-engine or video-based visual education, not lengthy dialogue from Grandpa or Grandma. Do not show callouts over faces or important tools. Review the entire tutorial flow and the player's comprehension, not just individual screenshots.

## 12. Actual visual inspection and acceptance tests

**Visual development loop is mandatory where the environment supports it:**

Implement → Render/run actual output → Inspect images and motion → Identify defects → Correct → Retest.

- Capture genuine before/after renders from reproducible cameras and relevant actual gameplay moments. Use existing diagnostic scripts, scene-generation pipelines, Blender inspectors or Unity Editor/batch mode where supported.
- For moving interactions, inspect multiple frames or real recordings (planting, full pump movement, water transfer, camera, stairs, video transitions), not only a single still image.
- An isolated Blender render or geometry inspection is useful but does not prove Unity runtime, Android performance or interaction correctness. A generated concept image is a target only, never proof of completed work.
- If Unity/runtime is unavailable, make justified code and geometry fixes using available evidence, prepare targeted runtime tests and continue other feasible work. Record each unverified item explicitly. Do not block the entire update because of one unavailable tool.

| ID | Acceptance requirement |
| --- | --- |
| MAP-01 | Interactive full map supports pan/zoom/recenter; lobby Map preview retains bottom bar and full view removes it. Actual location and paths remain accurate. |
| MAP-02 | Gameplay radar is compact, recognizable, floor-aware and synchronized with player heading, destination and GPS. |
| NAV-01 | Door marker is clearly visible during its introduction; markers never follow Hamza; instructional arrows and continuous ground path point to the valid target. |
| HOME-01 | House is visibly and physically larger; beds have sensible wall placement, rooms and balconies are walkable, decor is correctly mounted, both trees and outdoor pennants are clear of interiors. |
| HOME-02 | Stair and camera traversal remain natural without object/wall clipping or leg glitches. |
| GARDEN-01 | Three raised beds are absent from opening garden; later educational functionality is preserved; all first-mission instruction, navigation, planting and growth target the same natural ground site. |
| PLANT-01 | Every planting step visibly demonstrates the correct tool, sapling, roots, soil and immediate result; actual player actions reproduce the same changes. |
| PUMP-01 | Entire wheeled assembly arrives together; plausible motion, connected collection process and synchronized water-level effects; correct adult assistance. |
| FILM-01 | Believable, clear, short animated lessons and consequence films with consistent art, meaningful cause-and-effect and no isolated floating arms or placeholder scenery. |
| FILM-02 | If pre-rendered videos are adopted, playback is reliable on the target platform with controls, completion/error recovery and offline availability. |
| STATE-01 | Every What If branch exits correctly; retries preserve prior progress, inventory and points; no deadlock or duplicated rewards. |
| WORLD-01 | Organized village layout, navigable sidewalks/crossing, natural water and believable boat geometry/placement; no visible random intersections or empty horizon gaps. |
| UX-01 | Clear icons with short labels for choice cards and transition controls; instructional steps remain uncluttered and understandable. |

## 13. Execution order, credit efficiency and continuous handover

1. Recover active source and identify the exact remaining defects using screenshot evidence and targeted source inspection. Prioritize the What If blocker and actual planting-site inconsistencies.
2. Fix the map interactions, arrow targeting, and navigation route. Restructure house layout, trees, decoration and camera. Remove the three raised platforms and reconnect the soil/task anchors.
3. Correct planting animations, full pump assembly animation and water appearance.
4. Improve educational/What If cinematics with the best feasible production method. Implement one reusable playback/presentation solution instead of one new system per clip. Improve choice icons and controls.
5. Refine boats and village organization, run integration and regression checks. Preserve all earlier valid gameplay and saves.

- Reuse existing assets, meshes, shaders, materials, textures, scripts, scene builders, characters, rigs, animations, mission state machine, camera, navigation, save infrastructure and tests. Preserve GUIDs and metadata.
- Avoid repeated full-repo scans, redundant asset downloads, unnecessary model regeneration, overlong reports, uncontrolled high-cost renders, speculative experiments and expensive new dependencies. Inspect prototype frames first; render reusable short final clips only when justified.
- Do not use paid third-party services or purchase assets without permission.
- **Do not trigger Unity Cloud builds or upload builds to Unity. The user handles building separately.** Prepare build-compatible source and document what is ready for the next Android test.
- Save and push meaningful recoverable milestones to the actual authorized development branch, verify remote persistence, keep existing state/next-step/handover/test records current and never include credentials. Do not reset/delete unrelated work or merge automatically without authorization.
- Treat credit exhaustion as expected. Record completed, partial, blocked and unverified acceptance IDs and precise next action at every checkpoint. Continue all remaining feasible requirements, not just one task. Do not declare complete while mandatory defects remain unresolved.
- Report concise Egyptian Arabic updates based on actual evidence. Preserve the approved scope and the previous successful visual/playable experience.

**Begin actual corrective implementation immediately.**

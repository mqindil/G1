# Our Growing Street • Master instructions

This file preserves the two full owner briefs for this continuation in order. The second supplements the first. Keep future approved amendments dated and append-only. Related inherited design choices and implementation assumptions are distinguished in DECISIONS.md. Internal tools, private data, account credentials and session metadata are outside the project brief.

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

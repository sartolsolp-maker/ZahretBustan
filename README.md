<div dir="rtl">

# مندوب المبيعات – زهرة بستان (المراحل 1–5)

> **الحالة:** أنظمة المراحل 1–5 مكتوبة، لكن المشروع **لم يُفتح في Unity ولم يُبنَ APK**. المرحلة 6 غير منفذة.

## المتطلبات
- Unity **6000.3.28f1** (Unity 6.3 LTS) مع Android Build Support (SDK & NDK و OpenJDK).
- الحزم (تُنزّل تلقائياً): URP 17.3.0، uGUI 2.0.0، Test Framework 1.6.0.

## الفتح والتشغيل
1. في Unity Hub: Add ← Add project from disk ← اختر هذا المجلد.
2. انتظر الاستيراد. تُنشأ أصول URP وإعدادات Android تلقائياً (أو: قائمة **Zahret ← 1. Setup Project**). إن ظهر تحذير Input handling أعد تشغيل المحرر.
3. افتح `Assets/_Project/Scenes/Boot.unity` ثم Play.

## المشاهد وربط Inspector
لا يلزم أي ربط يدوي. كل مشهد فيه كائن واحد بسكربت واحد، والباقي يُبنى بالكود عند التشغيل (لذلك يظهر المشهد فارغاً قبل Play):

| المشهد | السكربت |
|---|---|
| Boot | GameBootstrap |
| MainMenu | MainMenu |
| DrivingCity (المقر + المدينة) | DrivingSceneController |

لإعادة إنشاء مشهد يدوياً: مشهد فارغ ← Create Empty ← أضف السكربت ← احفظ بالاسم نفسه. أبعاد السيارات وسعاتها وأسعار المنتجات في `Scripts/Logic/Economy.cs` (Catalog).

## بناء APK
1. Zahret ← **2. Build Android APK** ← الناتج `Builds/Android/ZahretBustan.apk` (IL2CPP، ‏ARM64، ‏Android 7.1+، توقيع تجريبي).
2. التثبيت: `adb install -r Builds/Android/ZahretBustan.apk` أو انسخ الملف للهاتف واسمح بالتثبيت من مصدر غير معروف.

من سطر الأوامر: `Unity -batchmode -quit -projectPath . -buildTarget Android -executeMethod Zahret.EditorTools.ProjectSetup.BuildApk -logFile build.log`

## التحكم
لمس: مقود (أو أسهم من الإعدادات)، بنزين، فرامل، D/R، الكاميرا، الخريطة، فتح الصندوق، تقريب/إبعاد. لوحة المفاتيح: WASD أو الأسهم، R غيار، C كاميرا، M خريطة، O صندوق، Esc إيقاف.

## طريقة اللعب
1. داخل المقر: **الإدارة ← المستودع** وحمّل الطرود (تظهر داخل الصندوق).
2. **الإدارة ← الزبائن ← ملاحة**، وقف عند المحل ثم **فتح المحل**: بيع نقدي أو آجل، خصم، تحصيل.
3. **حسابات الشركة**: التقرير والفواتير، وإنهاء اليوم من المقر (تُخصم الأقساط).
4. تُفتح المناطق 4–14 بزيادة المبيعات. المعرض: شراء نقدي أو تقسيط، بيع، وقود، صيانة، طلاء، ترقيات.

## GitHub
```
git init && git add . && git commit -m "Phase 1"
git branch -M main && git remote add origin <رابط المستودع> && git push -u origin main
```
بعد أول فتح في Unity أضف ملفات `.meta` و`Settings` و`ProjectSettings` المولَّدة في commit ثانٍ.
ملف `.github/workflows/android.yml` يشغّل فحوص المنطق عند كل push، ويبني APK عند التشغيل اليدوي بعد إضافة أسرار `UNITY_LICENSE` و`UNITY_EMAIL` و`UNITY_PASSWORD` (لم يُجرَّب).

## الاختبارات المنفذة فعلاً
| الاختبار | النتيجة |
|---|---|
| `tools/run_tests.sh`: القيادة، الإشارات، الحفظ، الاقتصاد (تحميل، بيع، ديون، أقساط، صيانة) (Mono) | نجح |
| فحص ملفات meta ومراجع سكربتات المشاهد | نجح |
| ترجمة كل السكربتات مقابل **بدائل (stubs) كتبتها لواجهة Unity** | نجحت؛ لا تثبت صحة استدعاءات Unity الحقيقية |
| تشكيل العربية مقابل arabic-reshaper + python-bidi على 142 نصاً | 139 متطابقة؛ الفروق في موضع $ و% وعدم دمج لفظ الجلالة، ولم تُفحص بصرياً داخل Unity |

## قائمة اختبار يدوية (كلها **لم تُنفَّذ**)
- [ ] لا أخطاء Compile بعد الاستيراد
- [ ] القائمة تظهر بالعربية سليمة، وزر بدء العمل يعمل
- [ ] القيادة والغيار والفرامل والتصادم مع الجدران
- [ ] المنظوران والتبديل أثناء الحركة ورؤية لوحة القيادة
- [ ] الأبواب تفتح عند التوقف فقط وتمنع الانطلاق
- [ ] الإشارات وحركة المرور
- [ ] الخريطة والإيقاف والإعدادات
- [ ] الحفظ بعد إغلاق التطبيق
- [ ] التحميل وظهور الكراتين
- [ ] زيارة محل وبيع نقدي وآجل وتحصيل
- [ ] إنهاء اليوم والأقساط
- [ ] شراء سيارة وتبديلها، والوقود والصيانة
- [ ] تنسيق الشاشات على نسب هواتف مختلفة
- [ ] بناء APK وتثبيته، واللمس المتعدد، و30 FPS على هاتف متوسط

## المؤثرات البصرية (غير مجرّبة داخل Unity)
آلاف البلاطات بـ Instancing، خامات PBR مولّدة بالكود، شارع مبلول بانعكاس مستوٍ، نوافذ ويافطات مضيئة مع Bloom، حزم ضوء (محاكاة للضوء الحجمي)، وتلوين سينمائي. من الإعدادات: إيقاف المؤثرات أو «ليل دائم». الانعكاس والـ Bloom مكلفان على الهواتف الضعيفة؛ وإيقاف المؤثرات يعطلهما مع البلاطات.

## غير منفذ أو محدود
- لا لقطات شاشة أو فيديو (لا محرر).
- الرسوم مجسمات مؤقتة أقل بكثير من المراجع (انظر `Docs/ART_DIRECTION.md`).
- المرايا سطوح ثابتة غير عاكسة، ولا صوت، ولا مشاة، ولا إضاءة مخبوزة أو LOD.
- سيارات المرور مسارها ثابت وقد تتوقف خلف الفان.
- المناطق الـ14 منطقية (زبائن وتقدم) على **خريطة واحدة**، وليست 14 خريطة.
- Hyundai H100 تستخدم من الخارج نموذج صاحب المشروع (عجلاته لا تدور؛ المقصورة وفتح الأبواب بالمجسم المؤقت). Kia 4000K ما زالت مجسماً مؤقتاً.
- لا يوجد شعار على الكراتين ولا زي للمندوب ولا شاشة تحميل منفصلة. الإنجليزية غير مضافة.
- المرحلة 6 (عدة مندوبين ودول) غير منفذة.
- قيم افتراضية: رصيد 25000$، مخزون 30 لكل منتج، حد الآجل 500$، تقسيط بدفعة 30% وزيادة 10% على 10 أيام.

## شجرة الملفات
</div>

```
.gitattributes
.github/workflows/android.yml
.gitignore
Assets/_Project/Editor/ProjectSetup.cs
Assets/_Project/Resources/Fonts/DejaVuSans-Bold.ttf
Assets/_Project/Resources/VanConfig.asset
Assets/_Project/Resources/icon.png
Assets/_Project/Resources/logo.png
Assets/_Project/Resources/product0.png
Assets/_Project/Resources/product1.png
Assets/_Project/Resources/product2.png
Assets/_Project/Resources/product3.png
Assets/_Project/Resources/product4.png
Assets/_Project/Resources/product5.png
Assets/_Project/Resources/product6.png
Assets/_Project/Resources/product7.png
Assets/_Project/Scenes/Boot.unity
Assets/_Project/Scenes/DrivingCity.unity
Assets/_Project/Scenes/MainMenu.unity
Assets/_Project/Scripts/Camera/CameraRig.cs
Assets/_Project/Scripts/Core/GameBootstrap.cs
Assets/_Project/Scripts/Core/SaveSystem.cs
Assets/_Project/Scripts/Core/Visuals.cs
Assets/_Project/Scripts/Input/DriveInput.cs
Assets/_Project/Scripts/Input/TouchControls.cs
Assets/_Project/Scripts/Logic/ArabicText.cs
Assets/_Project/Scripts/Logic/Economy.cs
Assets/_Project/Scripts/Logic/GameRules.cs
Assets/_Project/Scripts/Logic/Zahret.Logic.asmdef
Assets/_Project/Scripts/UI/Hud.cs
Assets/_Project/Scripts/UI/MainMenu.cs
Assets/_Project/Scripts/UI/MapView.cs
Assets/_Project/Scripts/UI/Screens.cs
Assets/_Project/Scripts/UI/SettingsPanel.cs
Assets/_Project/Scripts/UI/UIFactory.cs
Assets/_Project/Scripts/Vehicle/VanBuilder.cs
Assets/_Project/Scripts/Vehicle/VanController.cs
Assets/_Project/Scripts/Vehicle/VehicleConfig.cs
Assets/_Project/Scripts/World/CityBuilder.cs
Assets/_Project/Scripts/World/DrivingSceneController.cs
Assets/_Project/Scripts/World/Shops.cs
Assets/_Project/Scripts/World/TrafficCar.cs
Assets/_Project/Scripts/World/TrafficLight.cs
Assets/_Project/Tests/EditMode/LogicChecks.cs
Assets/_Project/Tests/EditMode/LogicTests.cs
Assets/_Project/Tests/EditMode/Zahret.Tests.asmdef
Docs/ART_DIRECTION.md
Docs/DejaVu-LICENSE.txt
Packages/manifest.json
ProjectSettings/ProjectVersion.txt
tools/TestRunner.cs
tools/check_project.py
tools/make_logo.py
tools/run_tests.sh
```

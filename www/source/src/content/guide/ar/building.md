<!-- source: 5fdb34b8 -->
# البناء من الكود المصدري

## الأدوات

- Windows 10 الإصدار 1809 أو أحدث، 64 بت
- [Microsoft .NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- اختياري: Visual Studio 2026 مع حمل العمل **.NET desktop development**
- للنسخة النهائية من برنامج التحديث فقط: حمل العمل **Desktop development with C++**

## البناء

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

تجد البرنامج في `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`.

لا يحتوي المستودع على الخلفيات ولا على صور الألعاب ولا على المحاكيات. لاختبار البرنامج الذي بنيته مع ملفات تثبيت موجود، اضبط متغير البيئة `ORBISPRO_DATA` على مجلده:

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## المشاريع

| المشروع | المحتوى |
|---|---|
| `OrbisPro` | التطبيق (C#، WPF) |
| `OrbisProUpdate` | برنامج التحديث للإصدارات حتى 0.4.1 وللإصلاح (C#، ملف واحد يعمل دون تثبيت Microsoft .NET أولًا) |
| `LibOrbisPkg` | مكتبة برمجية لحزم PS4 من [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg)، بترخيص LGPL-3.0. لم تعد التواريخ والأسماء فيها تعتمد على لغة Windows |

## برنامج التحديث

ينشئ هذا الأمر النسخة النهائية من `OrbisProUpdate.exe`:

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

يشترك OrbisPro وبرنامج التحديث في الكود الموجود في `OrbisPro\Updates`. يقارن كلاهما إصداره بالملف `LatestBuild.txt` في المجلد الرئيسي للمستودع، ويثبّت الملف `Update.zip` المجاور له.

## بنية التطبيق

| المجلد | المحتوى |
|---|---|
| `Shell` | النافذة وصفحاتها ومربعات الحوار وإدخال النص والرسائل |
| `Home`، `Explorers`، `Multimedia`، `Queues`، `Dialogs`، `Settings`، `SystemSetup`، `EmulatorSetup` | الصفحات |
| `Controls`، `Themes` | عناصر الواجهة والأنماط المشتركة |
| `Input` | وحدات التحكم ورموز الأزرار |
| `Emulators` | فئة برمجية لكل محاكٍ: المجلدات وأنواع الملفات وسطر الأوامر وفحص BIOS ومكان أحدث إصدار |
| `Updates` | ينزّل الإصدارات الجديدة ويفحصها ويثبّتها. وهو جزء من برنامج التحديث أيضًا |
| `Services` | كل ما ليس له واجهة: المكتبة وصور الأقراص والبحث عن الألعاب والجلسات والشبكة والصوت |
| `Tasks` | عمليات التنزيل والنسخ والتثبيت في الخلفية |
| `Config` | محررات لملفات INI وTOML وYAML وJSON وملفات الإعدادات الأخرى |
| `Localization` | النصوص بجميع اللغات والخطوط واتجاه الكتابة |
| `Typing` | مفاتيح لوحة المفاتيح على الشاشة، وقواعد الكورية واليابانية والصينية |

بعض القواعد التي تُبقي الكود بسيطًا:

- توجد نافذة واحدة. كل صفحة مشتقة من `OrbisPage` وتستقبل أزرارها عبر `OnButton`. تصل أزرار لوحة المفاتيح والماوس ووحدات التحكم كلها في شكل `PadButton`.
- تعمل المهام البطيئة في الخلفية. وكل مهمة تستغرق أكثر من بضع ثوانٍ مشتقة من `BackgroundTask`.
- مكان النصوص هو `Localization`، وليس الكود.
- تُعامل التحذيرات كأخطاء.

## إضافة لغة

يرمز `xx` إلى رمز اللغة، مثل `fr` أو `pt-BR`.

1. انسخ `OrbisPro\Localization\Strings.resx` إلى `Strings.xx.resx` وترجم القيم. أبقِ العناصر النائبة مثل `{0}` كما هي.
2. انسخ `OrbisPro\Localization\Options.resx` إلى `Options.xx.resx`. يحتوي هذا الملف على نصوص إعدادات المحاكيات. النص الإنجليزي هو المفتاح. الكلمة بعد `|` تشرح المفتاح فقط، فلا تكتبها في الترجمة.
3. انسخ `OrbisProUpdate\Texts\en.txt` إلى `xx.txt` وترجم نصوص برنامج التحديث.
4. أضف الرمز إلى `LanguageCodes.cs`، واسم اللغة إلى القائمة `Languages` في `Loc.cs`، والرمز إلى `SatelliteResourceLanguages` في `OrbisPro.csproj`.
5. أضف مفاتيح لوحة المفاتيح على الشاشة إلى `Typing\KeyboardLayout.cs`، والرقم الذي تستخدمه أجهزة الألعاب لهذه اللغة إلى `Emulators\ConsoleLanguage.cs`.

إذا كان نص ناقصًا، يظهر النص الإنجليزي. ولا تحتاج اللغات التي تُكتب من اليمين إلى اليسار إلى أي شيء آخر: تعكس النافذة صفحاتها بنفسها.

## تغيير إعدادات المحاكيات

تأتي صفحات إعدادات المحاكيات من ملفات JSON في `Settings\Definitions`. يحدد كل عنصر القسم والمفتاح في ملف إعدادات المحاكي:

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

النصوص بالإنجليزية. وتوجد ترجماتها في ملفات `Options` في المجلد `Localization`.

| النوع | المعنى |
|---|---|
| `bool` | تشغيل أو إيقاف |
| `choice` | قائمة قيم ضمن `choices` |
| `number` | رقم مع `min` و`max` و`step` |
| `text` | نص حر |
| `files` | أحد الملفات في `folder` التي تطابق `pattern` |
| `folder` | مجلد يختاره المستخدم |

## إضافة محاكٍ

1. اشتق فئة من `Emulator` في المجلد `Emulators`. تحدد هذه الفئة المجلد والبرنامج وأجهزة الألعاب وأنواع الملفات ومصدر التنزيل، وتنشئ سطر الأوامر.
2. أضفها إلى `EmulatorCatalog`.
3. لإعدادات المحاكي، أضف ملفًا إلى `Settings\Definitions` وعنصرًا في `EmulatorSettings.cs`.

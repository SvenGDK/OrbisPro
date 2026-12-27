<!-- source: f5982af7 -->
# المجلدات والملفات

يحفظ OrbisPro كل شيء في مجلده الخاص.

| المجلد أو الملف | المحتوى |
|---|---|
| `OrbisPro.exe` وملفات أخرى | البرنامج |
| `Apps\AppsList.json` | تطبيقاتك |
| `Games\GamesList.json` | ألعابك |
| `Games\PS1` و`Games\PS2` وغيرهما | مكان صور الأقراص وملفات ROM الخاصة بك |
| `Assets\GameIcons` و`Assets\GameBackgrounds` | صور الألعاب. تجد الأغلفة التي تم تنزيلها من الإنترنت في `Assets\GameIcons\Covers` |
| `System\Settings.ini` | إعدادات OrbisPro |
| `System\Folders.json` | مجلداتك على الشاشة الرئيسية |
| `System\Emulators` | المحاكيات مع إعداداتها وملفات BIOS وملفات الحفظ |
| `System\Backgrounds` | الخلفيات المتحركة |
| `System\Downloads` | التنزيلات، ما لم تختر مجلدًا آخر |
| `System\Emulators\Versions.json` | إصدارات المحاكيات التي ثبّتها OrbisPro |
| `System\Cache` | قوائم بأسماء الألعاب، وصور الألعاب، وروابط إلى ألعاب في اسمها أحرف خاصة، وتحديثات غير مكتملة. يمكنك حذف هذا المجلد عندما يكون OrbisPro مغلقًا |
| `System\WebView2` | ملفات تعريف الارتباط وبيانات أخرى لمتصفح الويب |
| `System\Logs` | ملفات السجل |

## النسخ الاحتياطي

لحفظ إعدادك، انسخ هذه الملفات عندما يكون OrbisPro مغلقًا:

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

لحفظ ملفات الحفظ وملفات BIOS أيضًا، انسخ `System\Emulators`.

## نقل OrbisPro

أغلق OrbisPro وانقل المجلد كاملًا. تحتوي عناصر المكتبة على المسار الكامل لكل لعبة. إذا كانت ألعابك داخل المجلد الذي نقلته، فأضفها من جديد.

## الملفات التالفة

إذا لم يستطع OrbisPro قراءة إحدى قوائمه، يبدأ بقائمة فارغة ويحتفظ بالملف القديم بالامتداد `.damaged`. يمكنك إصلاح هذا الملف بمحرر نصوص ثم إعادة اسمه الأصلي إليه.

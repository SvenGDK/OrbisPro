<!-- source: 5fdb34b8 -->
# בנייה מקוד המקור

## כלים

- Windows 10 בגרסה 1809 ומעלה, 64 ביט
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- לא חובה: Visual Studio 2026 עם עומס העבודה **.NET desktop development**
- רק לתוכנית העדכון המוגמרת: עומס העבודה **Desktop development with C++**

## בנייה

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

התוכנית נמצאת בתיקייה `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`.

המאגר לא מכיל את הרקעים, את תמונות המשחקים ואת האמולטורים. כדי לבדוק גרסה שבניתם עם הקבצים של התקנה קיימת, הגדירו את משתנה הסביבה `ORBISPRO_DATA` לתיקייה שלה:

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## פרויקטים

| פרויקט | תוכן |
|---|---|
| `OrbisPro` | האפליקציה (C#, WPF) |
| `OrbisProUpdate` | תוכנית העדכון לגרסאות עד 0.4.1 ולתיקונים (C#, קובץ אחד שפועל בלי .NET) |
| `LibOrbisPkg` | ספריית קוד לחבילות PS4 מ-[OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg), LGPL-3.0. תאריכים ושמות כבר לא תלויים בשפה של Windows |

## תוכנית העדכון

הפקודה הזאת יוצרת את הקובץ המוגמר `OrbisProUpdate.exe`:

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

ל-OrbisPro ולתוכנית העדכון יש קוד משותף בתיקייה `OrbisPro\Updates`. שניהם משווים את הגרסה שלהם ל-`LatestBuild.txt` בתיקייה הראשית של המאגר ומתקינים את `Update.zip` שלידו.

## מבנה האפליקציה

| תיקייה | תוכן |
|---|---|
| `Shell` | החלון, הדפים שלו, תיבות דו-שיח, הזנת טקסט והודעות |
| `Home`, `Explorers`, `Multimedia`, `Queues`, `Dialogs`, `Settings`, `SystemSetup`, `EmulatorSetup` | הדפים |
| `Controls`, `Themes` | פקדים וסגנונות משותפים |
| `Input` | בקרי משחק וסמלי הכפתורים |
| `Emulators` | מחלקה אחת לכל אמולטור: תיקיות, סוגי קבצים, שורת פקודה, בדיקות של BIOS והמקום של הגרסה החדשה ביותר שלו |
| `Updates` | הורדה, בדיקה והתקנה של גרסאות חדשות. גם חלק מתוכנית העדכון |
| `Services` | כל מה שאין לו ממשק: ספרייה, תמונות דיסק, חיפוש משחקים, משחקים פעילים, רשת, צליל |
| `Tasks` | הורדות, העתקות והתקנות ברקע |
| `Config` | עורכים לקובצי INI, TOML, YAML, JSON ולקובצי הגדרות אחרים |
| `Localization` | טקסטים בכל השפות, גופנים וכיוון הכתיבה |
| `Typing` | המקשים של המקלדת על המסך, והכללים לקוריאנית, ליפנית ולסינית |

כמה כללים ששומרים על קוד פשוט:

- יש חלון אחד. כל דף יורש מ-`OrbisPage` ומקבל את הכפתורים שלו דרך `OnButton`. מקלדת, עכבר ובקרי משחק מגיעים כולם בתור `PadButton`.
- עבודה איטית מתבצעת ברקע. עבודה שנמשכת יותר מכמה שניות יורשת מ-`BackgroundTask`.
- טקסטים שייכים ל-`Localization`, לא לקוד.
- אזהרות נחשבות לשגיאות.

## הוספת שפה

`xx` מייצג את קוד השפה, לדוגמה `fr` או `pt-BR`.

1. העתיקו את `OrbisPro\Localization\Strings.resx` אל `Strings.xx.resx` ותרגמו את הערכים. השאירו את מצייני המיקום כמו `{0}`.
2. העתיקו את `OrbisPro\Localization\Options.resx` אל `Options.xx.resx`. הוא מכיל את הטקסטים של הגדרות האמולטורים. הטקסט האנגלי הוא המפתח. מילה אחרי `|` רק מסבירה את המפתח, לכן השמיטו אותה מהתרגום.
3. העתיקו את `OrbisProUpdate\Texts\en.txt` אל `xx.txt` ותרגמו את הטקסטים של תוכנית העדכון.
4. הוסיפו את הקוד ל-`LanguageCodes.cs`, את שם השפה לרשימה `Languages` ב-`Loc.cs`, ואת הקוד ל-`SatelliteResourceLanguages` ב-`OrbisPro.csproj`.
5. הוסיפו את המקשים של המקלדת על המסך ל-`Typing\KeyboardLayout.cs`, ואת המספר שהקונסולות משתמשות בו לשפה ל-`Emulators\ConsoleLanguage.cs`.

כשטקסט חסר, מופיע הטקסט האנגלי. שפות שנכתבות מימין לשמאל לא דורשות שום דבר נוסף: החלון הופך את הדפים שלו בעצמו.

## שינוי הגדרות של אמולטורים

הדפים של הגדרות האמולטורים נוצרים מקובצי ה-JSON שבתיקייה `Settings\Definitions`. כל פריט מציין את המקטע ואת המפתח בקובץ ההגדרות של האמולטור:

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

הטקסטים הם באנגלית. התרגומים שלהם נמצאים בקובצי `Options` שבתיקייה `Localization`.

| סוג | משמעות |
|---|---|
| `bool` | פועל או כבוי |
| `choice` | רשימה של ערכים תחת `choices` |
| `number` | מספר עם `min`, `max` ו-`step` |
| `text` | טקסט חופשי |
| `files` | אחד הקבצים ב-`folder` שמתאימים ל-`pattern` |
| `folder` | תיקייה לבחירת המשתמש |

## הוספת אמולטור

1. צרו מחלקה שיורשת מ-`Emulator` בתיקייה `Emulators`. היא מציינת את התיקייה, את התוכנית, את הקונסולות, את סוגי הקבצים ואת מקור ההורדות, ויוצרת את שורת הפקודה.
2. הוסיפו אותה ל-`EmulatorCatalog`.
3. להגדרות של האמולטור הוסיפו קובץ ל-`Settings\Definitions` ורשומה ב-`EmulatorSettings.cs`.

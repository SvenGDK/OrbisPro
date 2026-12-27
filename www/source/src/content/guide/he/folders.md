<!-- source: f5982af7 -->
# תיקיות וקבצים

OrbisPro שומר הכול בתיקייה שלו.

| תיקייה או קובץ | תוכן |
|---|---|
| `OrbisPro.exe` וקבצים אחרים | התוכנית |
| `Apps\AppsList.json` | האפליקציות שלכם |
| `Games\GamesList.json` | המשחקים שלכם |
| `Games\PS1`, `Games\PS2` ואחרות | מקום לתמונות הדיסק ולקובצי ה-ROM שלכם |
| `Assets\GameIcons`, `Assets\GameBackgrounds` | תמונות של משחקים. עטיפות מהאינטרנט נמצאות ב-`Assets\GameIcons\Covers` |
| `System\Settings.ini` | ההגדרות של OrbisPro |
| `System\Folders.json` | התיקיות שלכם במסך הבית |
| `System\Emulators` | האמולטורים עם ההגדרות, קובצי ה-BIOS וקובצי השמירה שלהם |
| `System\Backgrounds` | רקעים מונפשים |
| `System\Downloads` | הורדות, אלא אם כן בחרתם תיקייה אחרת |
| `System\Emulators\Versions.json` | הגרסאות של האמולטורים ש-OrbisPro התקין |
| `System\Cache` | רשימות של שמות משחקים, תמונות של משחקים, קישורים למשחקים עם תווים מיוחדים בשם ועדכונים שלא הסתיימו. אפשר למחוק את התיקייה כש-OrbisPro סגור |
| `System\WebView2` | קובצי Cookie ונתונים אחרים של דפדפן האינטרנט |
| `System\Logs` | קובצי יומן |

## גיבוי

כדי לגבות את ההגדרות ואת הרשימות שלכם, העתיקו את הקבצים האלה כש-OrbisPro סגור:

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

כדי לגבות גם קובצי שמירה וקובצי BIOS, העתיקו גם את `System\Emulators`.

## העברה של OrbisPro

סגרו את OrbisPro והעבירו את כל התיקייה. הפריטים בספרייה מכילים את הנתיב המלא של כל משחק. אם המשחקים שלכם נמצאים בתוך התיקייה שהעברתם, הוסיפו אותם מחדש.

## קבצים פגומים

אם OrbisPro לא יכול לקרוא אחת מהרשימות שלו, הוא מתחיל עם רשימה ריקה ושומר את הקובץ הישן עם הסיומת `.damaged`. אפשר לתקן את הקובץ הזה בעורך טקסט ולהחזיר לו את השם הקודם.

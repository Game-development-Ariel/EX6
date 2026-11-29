<div dir="rtl" lang="he">

# Light in the Tunnel — מטלה 6: תהליך הפתיחה ובניית עולם

מאגר של מטלה 6 (חלק א) בקורס פיתוח משחקי מחשב (5787) באוניברסיטת אריאל. כאן המשחק האמיתי, "אור במנהרה", **בתלת-ממד ובגוף ראשון**.

* **לשחק:** (הקישור לאיץ' ייכנס כאן אחרי ההעלאה)
* חלק ב של המטלה (רמה אחת בדו-ממד עם Tilemap) נמצא במאגר נפרד: [Game-development-Ariel/tilemap](https://github.com/Game-development-Ariel/tilemap)
* מסמך העיצוב של המשחק, מהמטלה הקודמת: [dramatic-elements.md](https://github.com/Game-development-Ariel/ex5/blob/main/dramatic-elements.md)

## מצב העבודה

| סעיף | מצב |
|---|---|
| **א1, תהליך הפתיחה** | גרסה ראשונה עובדת: סרט הפתיחה, ההתעוררות, ושלב הלימוד מתחילתו ועד סופו |
| **א2, שלוש רמות נוספות ותפריט** | עוד לא התחלנו. התשתית מוכנה: כל רמה היא נכס [LevelLayout](Assets/Scripts/Level/LevelLayout.cs) של טקסט, ו-[LevelBuilder](Assets/Scripts/Editor/LevelBuilder.cs) בונה ממנו מנהרה |

מה עוד חסר ב-א1 (ראו גם "מה עוד לא בנוי" למטה): צלילי ההתקפה של הפתיחה, אזהרת התוכן, דמות לשומר במקום הצורה הזמנית, ובדיקה עם שחקנים שה-30 השניות הראשונות ברורות.

## תהליך הפתיחה: מה רואים

1. **סרט הפתיחה** (55 שניות, בלי שליטה, כמו במסמך העיצוב). מסך שחור: "Play with headphones, in the dark." אחריו המסיבה: כתמי אור צבעוניים ומטושטשים שפועמים בקצב המוזיקה. בשנייה 18 המוזיקה נקטעת, הצבעים דוהים והתמונה רועדת, נשארים רק דופק ונשימה, ואז שחור: "The seventh of October." בפעם הראשונה אי אפשר לדלג. מהפעם השנייה Enter מדלג.
2. **ההתעוררות.** העיניים נפתחות לאט, נעצמות שוב, ונפתחות. מהרגע הזה השחקן שולט.
3. **שלב הלימוד (הבור, יום 5).** כל צעד מציג מחשבה של הגיבור, את המקשים בתיבה למטה (עם חץ קטן שזז), וחץ תלת-ממדי שמרחף ומסתובב מעל המקום שאליו הולכים:

| צעד | מה השחקן לומד | מתי הצעד נגמר |
|---|---|---|
| 1 | להסתכל סביב עם העכבר | כשהסתובב 120 מעלות |
| 2 | ללכת עם WASD, אל היומן שליד הקיר | כשהגיע ליומן |
| 3 | לפתוח את דלת התא עם E | כשהדלת נפתחה |
| 4 | להביא את בקבוק המים בלי להיכנס לאור הפנס של השומר | כשהרים את הבקבוק |
| 5 | לחזור עם המים למזרן | כשהגיע למזרן. השלב נגמר |

השומר מסייר במסדרון שמקיף את התא. שומעים את הצעדים שלו בתלת-ממד (מאיזה כיוון ובאיזה מרחק), ורואים את אור הפנס שלו על הקירות. **מי שנכנס לאור נתפס:** יורדות 5 נקודות תקווה, הבקבוק חוזר למקומו, והגיבור חוזר לתא. בשלב הזה התקווה לא יורדת מתחת ל-25, כך שאי אפשר להפסיד בשלב הלימוד.

## איך משחקים

* **עכבר:** מבט. הלחיצה הראשונה תופסת את העכבר, ו-Esc משחרר אותו.
* **WASD או חצים:** הליכה.
* **E:** פתיחת הדלת.
* **Enter או רווח:** דילוג על הפתיחה, מהפעם השנייה.

## המחלקות

| תיקייה | מחלקה | מה היא עושה |
|---|---|---|
| Opening | [OpeningTimeline](Assets/Scripts/Opening/OpeningTimeline.cs#L20), [OpeningBeat](Assets/Scripts/Opening/OpeningBeat.cs) | הסרט כנתונים: רשימת חלקים, ולכל חלק זמן התחלה, כיתוב, צבע, עוצמת אורות, רעידה וצליל. משנים את התזמון ב-Inspector, בנכס [OpeningTimeline](Assets/Data/OpeningTimeline.asset) |
| Opening | [OpeningFilm](Assets/Scripts/Opening/OpeningFilm.cs#L53) | מנגן את ציר הזמן, מטפל בדילוג, ובסוף מרים את OpeningFinished |
| UI | [OpeningScreen](Assets/Scripts/UI/OpeningScreen.cs) | מצייר את הסרט: רקע, אורות המסיבה, כיתוב ורעידה |
| Audio | [OpeningAudio](Assets/Scripts/Audio/OpeningAudio.cs) | המוזיקה של המסיבה והצליל של כל חלק |
| UI | [EyesOpening](Assets/Scripts/UI/EyesOpening.cs#L68) | העיניים שנפתחות. בסוף מרים את HeroAwake. גם המסך השחור של היתפסות ושל סוף השלב |
| Tutorial | [TutorialDirector](Assets/Scripts/Tutorial/TutorialDirector.cs#L45) | מריץ את צעדי ההדרכה אחד אחרי השני |
| Tutorial | [TutorialStep](Assets/Scripts/Tutorial/TutorialStep.cs) | צעד אחד: מחשבה, מקשים, יעד לחץ, ו"מתי נגמר" |
| Tutorial | [LookAroundStep](Assets/Scripts/Tutorial/LookAroundStep.cs), [ReachStep](Assets/Scripts/Tutorial/ReachStep.cs), [EventStep](Assets/Scripts/Tutorial/EventStep.cs) | שלושת סוגי הצעדים: הסתובב מספיק, הגיע למקום, או שאירוע הורם |
| Tutorial | [GuideArrow](Assets/Scripts/Tutorial/GuideArrow.cs#L49) | החץ התלת-ממדי שמרחף מעל היעד של הצעד |
| UI | [TutorialHint](Assets/Scripts/UI/TutorialHint.cs) | תיבת המקשים והמחשבה של הצעד |
| Player | [FirstPersonMovement](Assets/Scripts/Player/FirstPersonMovement.cs#L75) | הליכה בתלת-ממד עם CharacterController וכוח משיכה |
| Player | [MouseLook](Assets/Scripts/Player/MouseLook.cs#L45) | מבט עם העכבר: הגוף מסתובב לצדדים, והראש נוטה למעלה ולמטה |
| Player | [TurnMeter](Assets/Scripts/Player/TurnMeter.cs) | סופר כמה מעלות הגיבור הסתובב (לצעד הראשון) |
| Player | [PlayerFreeze](Assets/Scripts/Player/PlayerFreeze.cs) | אין שליטה בזמן הסרט ואחרי סוף השלב |
| Player | [Hope](Assets/Scripts/Player/Hope.cs), [BottleCarrier](Assets/Scripts/Player/BottleCarrier.cs), [PlayerRespawn](Assets/Scripts/Player/PlayerRespawn.cs) | התקווה (עם רצפה), הבקבוק, והחזרה לתא |
| Guard | [GuardWalk](Assets/Scripts/Guard/GuardWalk.cs) | השומר הולך בין נקודות המסלול |
| Guard | [GuardVision](Assets/Scripts/Guard/GuardVision.cs#L59) | השומר רואה רק את מה שבתוך אור הפנס: מרחק, זווית, ו-Linecast שבודק שאין קיר באמצע |
| Level | [LevelLayout](Assets/Scripts/Level/LevelLayout.cs) | המפה של רמה כטקסט, תו לכל משבצת |
| Level | [Door](Assets/Scripts/Level/Door.cs) | דלת התא, שנפתחת על ציר |
| Items | [WaterBottle](Assets/Scripts/Items/WaterBottle.cs), [MattressGoal](Assets/Scripts/Items/MattressGoal.cs) | הבקבוק והמזרן |
| Game | [TutorialRound](Assets/Scripts/Game/TutorialRound.cs) | החוקים של השלב: מחיר ההיתפסות, והניצחון |
| Events | [GameEvent](Assets/Scripts/Events/GameEvent.cs) | אירוע כנכס: השולח והמאזינים לא מכירים זה את זה |
| UI, Audio | [ThoughtLine](Assets/Scripts/UI/ThoughtLine.cs), [ThoughtOnEvent](Assets/Scripts/UI/ThoughtOnEvent.cs), [HopeBar](Assets/Scripts/UI/HopeBar.cs), [SoundOnEvent](Assets/Scripts/Audio/SoundOnEvent.cs), [LoopOnEvent](Assets/Scripts/Audio/LoopOnEvent.cs), [WalkingSteps](Assets/Scripts/Audio/WalkingSteps.cs) | המחשבות, מד התקווה והצלילים |
| Editor | [SceneBuilder](Assets/Scripts/Editor/SceneBuilder.cs), [LevelBuilder](Assets/Scripts/Editor/LevelBuilder.cs#L23), [HudBuilder](Assets/Scripts/Editor/HudBuilder.cs), [GameAssets](Assets/Scripts/Editor/GameAssets.cs), [SetupTools](Assets/Scripts/Editor/SetupTools.cs), [ProjectBuilder](Assets/Scripts/Editor/ProjectBuilder.cs) | כלי העורך שבונים את הסצנה מקוד |

כל המספרים (מהירויות, זמנים, טווחים, טקסטים) הם שדות ב-Inspector או נכסים ב-`Assets/Data`, ולא קבועים בקוד המשחק.

### סדר האירועים

<div dir="ltr">

```mermaid
flowchart LR
    OpeningFilm ==> OpeningFinished([OpeningFinished])
    OpeningFinished ==> EyesOpening
    OpeningFinished ==> OpeningScreen
    EyesOpening ==> HeroAwake([HeroAwake])
    HeroAwake ==> PlayerFreeze
    HeroAwake ==> TutorialDirector
    HeroAwake ==> GuardVision
    TutorialDirector -. StepStarted .-> TutorialHint
    TutorialDirector -. StepStarted .-> GuideArrow
    Door ==> DoorOpened([DoorOpened]) ==> EventStep
    GuardVision ==> PlayerCaught([PlayerCaught])
    PlayerCaught ==> TutorialRound
    PlayerCaught ==> PlayerRespawn
    PlayerCaught ==> BottleCarrier
    PlayerCaught ==> EyesOpening
    BottleCarrier ==> BottlePicked([BottlePicked]) ==> EventStep
    BottleCarrier ==> BottleDelivered([BottleDelivered]) ==> TutorialRound
    TutorialRound ==> LevelWon([LevelWon])
    LevelWon ==> PlayerFreeze
    LevelWon ==> EyesOpening
```

</div>

### המפה של שלב הלימוד

המפה היא טקסט בנכס [TutorialLayout](Assets/Data/TutorialLayout.asset). `#` קיר, `.` רצפה, `@` הגיבור, `S` המזרן, `N` היומן, `D` הדלת, `W` המים, `L` נורה, והספרות הן נקודות המסלול של השומר לפי הסדר.

<div dir="ltr">

```
####################
#S..L#1.......2#####
#....#.#######.#####
#N.@.D.#######L.W###
#....#.#######.#####
#....#4...L...3#####
####################
```

</div>

## בדיקות יחידה

ב-[Assets/Tests/EditMode](Assets/Tests/EditMode), מ-Window > General > Test Runner:

| קובץ | מה נבדק |
|---|---|
| [OpeningTimelineTests](Assets/Tests/EditMode/OpeningTimelineTests.cs) | איזה חלק של הסרט מתנגן בכל שנייה |
| [TurnMeterTests](Assets/Tests/EditMode/TurnMeterTests.cs) | הסיבוב מצטבר לשני הכיוונים, ומעבר דרך 360 נספר נכון |
| [LevelLayoutTests](Assets/Tests/EditMode/LevelLayoutTests.cs) | קריאת המפה: קירות, מיקום בעולם, חיפוש תווים, מסלול השומר |

## מה עוד לא בנוי

| במסמך העיצוב | בגרסה הזאת |
|---|---|
| אזהרת תוכן לפני הפתיחה | אין עדיין |
| בפתיחה: יריות, צעקות, אזעקה, צלליות רוקדות, הצמיד | רק אורות, מוזיקה, דופק ונשימה |
| הימים הקפואים (ימים 1 עד 5) לפני שלב 1 | הגיבור מתעורר ישר לשלב 1 |
| להשתחרר מהחבל, דפי היומן, מקש ההאזנה, מצלמת אבטחה | אין עדיין. היומן הוא שורה אחת |
| שומר עם דמות | קפסולה זמנית עם פנס |
| הקירות, הרצפה והחפצים | קוביות עם הטקסטורות של הגרסה הדו-ממדית |
| תפריט, שלוש רמות נוספות (א2) | אין עדיין |

## איך מריצים

1. אחרי `git clone` מריצים `git lfs pull`, כי התמונות והצלילים שמורים ב-Git LFS.
2. ב-Unity Hub פותחים את התיקייה של המאגר, בגרסה 6000.3.25f1.
3. פותחים את הסצנה `Assets/Scenes/Tutorial` ולוחצים Play.

הסצנה נבנית מקוד. אחרי שינוי במפה או בכלי העורך מריצים `Tools > Tunnel > Build Tutorial Scene`. בנייה לדפדפן: `Tools > Tunnel > Build WebGL` (יוצאת לתיקייה `../ex6-webgl-build`, מחוץ למאגר).

</div>

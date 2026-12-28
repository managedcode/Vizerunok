# Візерунок

[English](https://github.com/managedcode/Vizerunok/blob/main/README.md) · **Українська**

[![Перевірки](https://github.com/managedcode/Vizerunok/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/managedcode/Vizerunok/actions/workflows/ci.yml)
[![Випуск](https://github.com/managedcode/Vizerunok/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/managedcode/Vizerunok/actions/workflows/release.yml)
[![NuGet ManagedCode.Vizerunok](https://img.shields.io/nuget/v/ManagedCode.Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/ManagedCode.Vizerunok)
[![NuGet Vizerunok](https://img.shields.io/nuget/v/Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/Vizerunok)
[![MIT](https://img.shields.io/github/license/managedcode/Vizerunok.svg?style=flat-square)](https://github.com/managedcode/Vizerunok/blob/main/LICENSE)

**Введи ім’я й отримай український візерунок разом з його історією.**

[![Чотири назви — Київ, Львів, Одеса, Харків](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/vizerunok.svg)](https://vizerunok.managed-code.com/uk/)

[Створити свій візерунок](https://vizerunok.managed-code.com/uk/) · [Усі школи і джерела](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md)

## Що це

«Візерунок» малює орнамент для імені людини, назви міста чи проєкту. Збережи квадратну плитку для аватара, листівку, обкладинку або довгу смугу для сторінки. Кожен малюнок має свою історію. Її можна прочитати українською або англійською.

## Як це працює

1. **Введи ім’я.** Регістр і пробіли по краях не впливають на малюнок.
2. **Поглянь, яку історичну школу обрало ім’я.** Будь-яку школу можна вибрати за ключем.
3. **Зміни форму й барви.** Якщо зафіксувати версію, те саме ім’я з тими самими налаштуваннями завжди дає однаковий візерунок.

**У версії 0.8.0 те саме ім’я може отримати інший візерунок.** Тепер у каталозі 40 записів. Ми вилучили сім ключів, додали одинадцять і переглянули малюнки та барви. Навіть якщо вказати школу, малюнок може змінитися. Щоб відтворити давніший візерунок, зафіксуйте попередню версію. Перегляньте [джерела та зміни](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#changes).

**У версії 0.7.0 змінилася типова композиція.** Ми порівняли її з версією 0.5.0 на 2 000 іменах. Усі обкладинки змінилися. Кожне ім’я зберегло свою школу, а окремі плитки збіглися байт у байт. До виходу 1.0 для відтворення давнішої обкладинки фіксуй і школу, і версію.

## Швидкий старт

### У терміналі

Для встановлення потрібен SDK .NET 10 або 11. На підтримуваних платформах SDK вибирає автономну версію Native AOT. На решті платформ він установлює версію для `net10.0`. Якщо .NET 10 немає, вона працює на .NET 11.

```sh
dotnet tool install --global Vizerunok
vizerunok generate Київ --shape cover
```

У поточній папці з’являться `Київ-cover.svg` і `Київ-cover.txt`. Щоб побачити ключі шкіл і назви українською, виконай `vizerunok schools --language ukrainian`. Без цього параметра список буде англійською. Фільтруй список за допомогою `vizerunok schools --group historical` або `vizerunok schools --group modern`. У списку JSON групу вказано в полі `group`, а в C# — у `School.Group`.

### C# · .NET 10 і 11

Пакет NuGet містить окремі збірки для `net10.0` і `net11.0`.

```sh
dotnet add package ManagedCode.Vizerunok
```

```csharp
using ManagedCode.Vizerunok;

var pattern = PatternGenerator.Generate("Київ", new PatternOptions
{
    Shape = PatternShape.Cover
});

File.WriteAllText("Київ-cover.svg", pattern.Svg);
File.WriteAllText("Київ-cover.txt", pattern.Explain());
```

## Пакети

| Пакет | Версія | Призначення |
| --- | --- | --- |
| [ManagedCode.Vizerunok](https://www.nuget.org/packages/ManagedCode.Vizerunok) | [![NuGet ManagedCode.Vizerunok](https://img.shields.io/nuget/v/ManagedCode.Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/ManagedCode.Vizerunok) | Бібліотека .NET для малюнків, пояснень і перевірки кольорів. |
| [Vizerunok](https://www.nuget.org/packages/Vizerunok) | [![NuGet Vizerunok](https://img.shields.io/nuget/v/Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/Vizerunok) | Інструмент .NET для створення візерунків і значків у терміналі. |

## Композиція й конструктор плиток

Для обкладинки ім’я добирає схему провідної школи, головний мотив і мотиви, що його доповнюють. На картці й стрічці візерунок зазвичай іде смугами. Повтори та смуги можна стикувати без швів. Натисни на малюнок, щоб прочитати історію й побачити команду.

| Повтор | Смуги | Медальйон | По колу | Вісь |
| --- | --- | --- | --- | --- |
| [![Повтор](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/structure-repeat.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/structure-repeat.txt) | [![Смуги](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/structure-bands.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/structure-bands.txt) | [![Медальйон](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/structure-medallion.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/structure-medallion.txt) | [![По колу](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/structure-radial.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/structure-radial.txt) | [![Вісь](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/structure-axis.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/structure-axis.txt) |

```sh
vizerunok generate --shape cover --school plakhta --scheme repeat --grid 4 --variety 2 --arrangement checkerboard Київ
```

- **Схема** визначає будову візерунка. Для квадрата підійде будь-яка з п’яти схем вище. Для картки й стрічки доступні смуги (`bands`) і повтор (`repeat`). Залиш усі чотири параметри порожніми, щоб отримати звичну окрему плитку або автоматичну композицію.
- **Сітка** задає кількість клітинок уздовж короткого боку повтору (1, 2, 3, 4, 6 чи 8), кількість рядів у смугах або крок обрамлення навколо центру. Якщо для квадрата задати лише сітку, вийде повтор. На сітках 6 і 8 дрібні деталі зникають, лишаються дві або три барви.
- **Кількість мотивів** можна обмежити від 1 до 4. Скільки їх поміститься, залежить від школи, фігури й вільного місця. Кожній школі в поєднанні потрібен хоча б один мотив, а в повторі ще й окрема клітинка.
- **Розташування** стосується повтору. Мотиви можна викласти рівними рядами (`straight`), у шаховому порядку (`checkerboard`), зі зсувом на пів клітинки (`brick`) або дзеркальними парами (`mirror`). На непарній сітці без шва стикуються лише рівні ряди.

У C# додай до `PatternOptions` параметри `Scheme = PatternScheme.Repeat, Grid = 4, Variety = 2, Arrangement = PatternArrangement.Checkerboard`. Для команди `batch` використовуй поля `scheme`, `grid`, `variety` та `arrangement` з тими самими значеннями, що й у терміналі.

## Стиль і барви

На всіх чотирьох обкладинках — назва **Київ** і гуцульська вишивка. Порівняй кожну з першою, щоб побачити, як один параметр змінює малюнок.

| Абстрактний · гострий, рясний | Природний | Округлий | Стриманий |
| --- | --- | --- | --- |
| ![Абстрактний](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/abstract.svg) | ![Природний](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/natural.svg) | ![Округлий](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/round.svg) | ![Стриманий](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/calm.svg) |
| `Style = Abstract` | `Style = Natural` | `Roundness = 1` | `Calm = 1` |

**Стиль** змінює характер малюнка. У природному стилі видно дрібні штрихи й облямівку. **Округлість** (`Roundness`) пом’якшує кути, а **спокій** (`Calm`) прибирає дрібні деталі. Обидва параметри змінюються від 0 до 1.

### 24 палітри

| [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-traditional.svg" alt="Традиційна" title="--theme traditional">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-traditional.txt)<br>Традиційна | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-managedcode.svg" alt="Фірмова" title="--theme managed-code">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-managedcode.txt)<br>Фірмова | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-managedcodesoft.svg" alt="Пастельна" title="--theme managed-code-soft">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-managedcodesoft.txt)<br>Пастельна | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-kupalanight.svg" alt="Купальська ніч" title="--theme kupala-night">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-kupalanight.txt)<br>Купальська ніч |
| :---: | :---: | :---: | :---: |
| [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-steppeandsky.svg" alt="Степ і небо" title="--theme steppe-and-sky">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-steppeandsky.txt)<br>Степ і небо | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-poppies.svg" alt="Маки" title="--theme poppies">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-poppies.txt)<br>Маки | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-carpathianforest.svg" alt="Карпатський ліс" title="--theme carpathian-forest">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-carpathianforest.txt)<br>Карпатський ліс | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-mono.svg" alt="Чорно-біла" title="--theme mono">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-mono.txt)<br>Чорно-біла |
| [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-viburnum.svg" alt="Калина" title="--theme viburnum">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-viburnum.txt)<br>Калина | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-sunflower.svg" alt="Соняшник" title="--theme sunflower">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-sunflower.txt)<br>Соняшник | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-lavender.svg" alt="Лаванда" title="--theme lavender">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-lavender.txt)<br>Лаванда | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-flax.svg" alt="Цвіт льону" title="--theme flax">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-flax.txt)<br>Цвіт льону |
| [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-cherryorchard.svg" alt="Вишневий сад" title="--theme cherry-orchard">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-cherryorchard.txt)<br>Вишневий сад | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-blacksea.svg" alt="Чорне море" title="--theme black-sea">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-blacksea.txt)<br>Чорне море | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-dniproreeds.svg" alt="Дніпрові очерети" title="--theme dnipro-reeds">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-dniproreeds.txt)<br>Дніпрові очерети | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-hoverla.svg" alt="Сніг на Говерлі" title="--theme hoverla">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-hoverla.txt)<br>Сніг на Говерлі |
| [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-linen.svg" alt="Льон" title="--theme linen">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-linen.txt)<br>Льон | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-firedclay.svg" alt="Випалена глина" title="--theme fired-clay">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-firedclay.txt)<br>Випалена глина | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-indigo.svg" alt="Індиго" title="--theme indigo">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-indigo.txt)<br>Індиго | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-brass.svg" alt="Латунь" title="--theme brass">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-brass.txt)<br>Латунь |
| [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-kyivneon.svg" alt="Київський неон" title="--theme kyiv-neon">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-kyivneon.txt)<br>Київський неон | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-odesadawn.svg" alt="Світанок в Одесі" title="--theme odesa-dawn">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-odesadawn.txt)<br>Світанок в Одесі | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-autumnvines.svg" alt="Осінні виноградники" title="--theme autumn-vines">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-autumnvines.txt)<br>Осінні виноградники | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-saltlakes.svg" alt="Солоні озера" title="--theme salt-lakes">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/theme-saltlakes.txt)<br>Солоні озера |

Натисни на зразок, щоб прочитати історію й скопіювати команду. Для вишневого саду задай `--theme cherry-orchard` або `Theme = PatternTheme.CherryOrchard`.

### Палітри з одного кольору

Так виглядає **Київ** у петриківському розписі з тріадою на основі `#195bbb`.

| Світле тло | Темне тло | Основний колір тла |
| :---: | :---: | :---: |
| [<img width="188" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/triadic-light.svg" alt="Світле тло" title="--ground light">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/triadic-light.txt) | [<img width="188" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/triadic-dark.svg" alt="Темне тло" title="--ground dark">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/triadic-dark.txt) | [<img width="188" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/triadic-primary.svg" alt="Основний колір тла" title="--ground primary">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/triadic-primary.txt) |

Вибери монохромну палітру, сусідні або доповняльні кольори, розділено-доповняльну палітру, тріаду чи поєднання з нейтральними відтінками. Кожне поєднання має світлий і темний варіанти. Основний колір можна взяти за тло, якщо вистачає контрасту для нитки й контуру.

Генератор працює в OKLCH і перевіряє всі пари кольорів для п’яти типів зору. Якщо для контрасту треба змінити світлоту основної барви, у TXT буде вказано обидва значення. Сам параметр `Color` без `Harmony` працює як раніше.

```sh
vizerunok palettes --color '#195bbb' --json
vizerunok generate Київ --school petrykivka --shape card --color '#195bbb' --harmony triadic --ground dark
```

```csharp
var palettes = PaletteGenerator.Generate("#195bbb");
var choice = palettes.Single(p => p.Harmony == PaletteHarmony.Triadic && p.Ground == PaletteGround.Dark);
var card = PatternGenerator.Generate("Київ", new()
{
    School = "petrykivka", Shape = PatternShape.Card,
    Color = choice.Primary, Harmony = choice.Harmony, Ground = choice.Ground
});
```

Для пакетної генерації вкажи ті самі поля `[{"name":"Київ","color":"#195bbb","harmony":"triadic","ground":"dark"}]`.

## Як поєднати школи

| Вишивка й кераміка | Розпис і писанка | Бісер і різьблення | Вибійка, писанка й вишивка |
| --- | --- | --- | --- |
| [![Вишивка й кераміка](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-hutsul-kosiv.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-hutsul-kosiv.txt) | [![Розпис і писанка](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-petrykivka-hutsul-pysanka.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-petrykivka-hutsul-pysanka.txt) | [![Бісер і різьблення](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-kryvulka-rizba.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-kryvulka-rizba.txt) | [![Вибійка, писанка й вишивка](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-vybiika-lemko-poltava.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-vybiika-lemko-poltava.txt) |
| `hutsul+kosiv` | `petrykivka+hutsul-pysanka` | `kryvulka+rizba` | `vybiika+lemko+poltava` |

Починаючи з версії 0.5.0 можна поєднати дві або три різні школи. Перша задає композицію, ритм і традиційні барви. Решту можна міняти місцями. Вибрана палітра чи власний колір діє на весь візерунок. Натисни на обкладинку, щоб прочитати історію.

```sh
vizerunok generate Київ --school hutsul+kosiv --shape cover
```

Так само працює `--school hutsul --school kosiv`. У C# задай `new PatternOptions { Schools = ["hutsul", "kosiv"] }`. У пакетному запиті можна вказати `"school": "hutsul+kosiv"` або `"schools": ["hutsul", "kosiv"]`.

## Як додати візерунок

1. Скопіюйте папку `patterns/_template` і дайте копії коротку назву латинкою.
2. Вкажіть місце й два джерела поза Вікіпедією. Для `documented` засвідчіть місцеве побутування до 1950 року. Для `modern` вкажіть авторство, рік, основу й підставу для публікації.
3. У `motifs/` створіть по файлу на кожен із щонайменше п’яти мотивів. Вкажіть джерело та спосіб відтворення.
4. Виконайте `vizerunok validate patterns/my-key` і `./eng/regenerate.sh`.
5. Перегляньте малюнки й тексти та відкрийте запит на злиття з папкою й оновленими таблицями.

[Покрокова інструкція з прикладами](https://github.com/managedcode/Vizerunok/blob/main/docs/AddPattern.uk.md)

## Школи орнаменту

За іменем програма добирає історичний візерунок. Новий чи осучаснений орнамент оберіть за ключем `--school KEY`. Натисніть на зображення, щоб прочитати розповідь, або на назву, щоб переглянути джерела. У [довіднику](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md) наведено найдавніші свідчення, джерела малюнків і пояснення, як їх відтворено. Трипільський орнамент позначено як археологічний.

<!-- patterns:start -->

### Історичні візерунки

| Візерунок | Школа | Регіон | Застосування |
| --- | --- | --- | --- |
| [<img width="80" alt="Петриківський розпис" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/petrykivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/petrykivka/preview/tile.txt) | [Петриківський розпис](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/petrykivka/pattern.json) | Середня Наддніпрянщина | Квітами та ягодами оздоблювали побілені стіни хат. |
| [<img width="80" alt="Кролевецьке ткацтво" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/krolevets/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/krolevets/preview/tile.txt) | [Кролевецьке ткацтво](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/krolevets/pattern.json) | Сіверщина | На кінцях білих обрядових рушників ткали червоні смуги. |
| [<img width="80" alt="Косівська кераміка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kosiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kosiv/preview/tile.txt) | [Косівська кераміка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kosiv/pattern.json) | Гуцульщина | Гончарі обводили й розфарбовували мотиви на мисках і пічних кахлях. |
| [<img width="80" alt="Гуцульська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hutsul/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hutsul/preview/tile.txt) | [Гуцульська вишивка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/hutsul/pattern.json) | Гуцульщина | Щільні смуги прикрашають уставки сорочок. |
| [<img width="80" alt="Археологічний орнамент Трипілля" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/trypillia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/trypillia/preview/tile.txt) | [Археологічний орнамент Трипілля](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/trypillia/pattern.json) | Верхнє та Середнє Подністров’я | На розписному посуді повторюються криві та замкнуті фігури. |
| [<img width="80" alt="Клембівська вишивка низзю" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/podillia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/podillia/preview/tile.txt) | [Клембівська вишивка низзю](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/podillia/pattern.json) | Східне Поділля | Вишивали уставки, середину кокетки, смугу на грудях і манжети. На чоловічих сорочках візерунок ішов на пазуху, комір і манжети. |
| [<img width="80" alt="Орнек" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ornek/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ornek/preview/tile.txt) | [Орнек](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/ornek/pattern.json) | Крим | Знаки поєднують у вишивці, ткацтві та оздобленні посуду. |
| [<img width="80" alt="Бойківська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/boiko/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/boiko/preview/tile.txt) | [Бойківська вишивка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/boiko/pattern.json) | Бойківщина | Стежки закріплюють складки, частина рукава залишається без вишивки. |
| [<img width="80" alt="Яворівська іграшка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/yavoriv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/yavoriv/preview/tile.txt) | [Яворівська іграшка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/yavoriv/pattern.json) | Яворівщина, Галичина | Мазками оздоблюють корпуси й коліщата дерев’яних іграшок. |
| [<img width="80" alt="Волинська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/volyn/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/volyn/preview/tile.txt) | [Волинська вишивка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/volyn/pattern.json) | Волинь | Зірками вишивали жіночі сорочки й чоловічі манжети, а дрібним узором пазуху та комір чоловічої сорочки. |
| [<img width="80" alt="Борщівська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/borshchiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/borshchiv/preview/tile.txt) | [Борщівська вишивка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/borshchiv/pattern.json) | Західне Поділля | Рукав вишивали від плеча: угорі широка смуга, нижче ряди квіток або скісні смуги. Уздовж пазухи йдуть вузькі смужки. На чоловічій сорочці з Ланівців смуги дрібних квіток на білому полотні спускаються до густої облямівки внизу рукава. |
| [<img width="80" alt="Опішнянська кераміка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/opishnia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/opishnia/preview/tile.txt) | [Опішнянська кераміка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/opishnia/pattern.json) | Полтавщина | Кольоровими ангобами розписують миски зсередини. |
| [<img width="80" alt="Поліська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/polissia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/polissia/preview/tile.txt) | [Поліська вишивка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/polissia/pattern.json) | Полісся | Смугами прикрашали плечі, рукави, манжети, комір і поділ сорочки. |
| [<img width="80" alt="Витинанка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/vytynanka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/vytynanka/preview/tile.txt) | [Витинанка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/vytynanka/pattern.json) | Україна, зокрема Поділля | Паперовими витинанками прикрашали стіни, вікна, сволоки та печі. |
| [<img width="80" alt="Чернігівська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/chernihiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/chernihiv/preview/tile.txt) | [Чернігівська вишивка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/chernihiv/pattern.json) | Чернігівщина | На плечах лежать щільні смуги, по рукавах розсіяні окремі квітки, а подолом тягнеться облямівка. |
| [<img width="80" alt="Полтавська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/poltava/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/poltava/preview/tile.txt) | [Полтавська вишивка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/poltava/pattern.json) | Полтавщина | Рельєфною білою вишивкою оздоблюють білі сорочки й сукні. |
| [<img width="80" alt="Бубнівська кераміка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/bubnivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/bubnivka/preview/tile.txt) | [Бубнівська кераміка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/bubnivka/pattern.json) | Східне Поділля | Гончарі виводять лінії кольоровим ангобом усередині мисок. |
| [<img width="80" alt="Полтавські рослинні килими Решетилівки" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kylym/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kylym/preview/tile.txt) | [Полтавські рослинні килими Решетилівки](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kylym/pattern.json) | Полтавщина | Квітами заповнюють поле вовняного килима. Каймою часто біжить гірлянда. |
| [<img width="80" alt="Лемківська писанка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/lemko/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/lemko/preview/tile.txt) | [Лемківська писанка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/lemko/pattern.json) | Лемківщина | Шпилькою витягують краплі воску в пелюстки, промені й хвоїнки на шкаралупі. |
| [<img width="80" alt="Городоцький стіб" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/horodok/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/horodok/preview/tile.txt) | [Городоцький стіб](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/horodok/pattern.json) | Городоччина, Галичина | Сорочки прикрашають рядами вишитих місячиків. |
| [<img width="80" alt="Ліжник" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/lizhnyk/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/lizhnyk/preview/tile.txt) | [Ліжник](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/lizhnyk/pattern.json) | Гуцульщина | Зі смуг вовни ткали товстий ліжник, який міг входити до посагу. |
| [<img width="80" alt="Писанка &#171;Іканича&#187;" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ikanycha/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ikanycha/preview/tile.txt) | [Писанка &#171;Іканича&#187;](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/ikanycha/pattern.json) | Надазов’я | Рослинні форми повторюються довкола яйця. Для цих фрагментів на світлинах не вказано окремих сіл. |
| [<img width="80" alt="Лемківська кривулька" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kryvulka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kryvulka/preview/tile.txt) | [Лемківська кривулька](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kryvulka/pattern.json) | Лемківщина | Жінки носили заокруглений бісерний комір на шиї. |
| [<img width="80" alt="Гуцульське різьблення" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/rizba/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/rizba/preview/tile.txt) | [Гуцульське різьблення](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/rizba/pattern.json) | Гуцульщина | Геометричні орнаменти вирізьблюють на дерев’яному начинні. |
| [<img width="80" alt="Гуцульське мосяжництво" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/mosiazh/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/mosiazh/preview/tile.txt) | [Гуцульське мосяжництво](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/mosiazh/pattern.json) | Гуцульщина | Карбовані узори прикрашають дві половини застібки намиста. |
| [<img width="80" alt="Плахти Чернігівщини" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/plakhta/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/plakhta/preview/tile.txt) | [Плахти Чернігівщини](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/plakhta/pattern.json) | Чернігівщина | На поясному вбранні, плахті, ткалі заповнюють клітинки узорами. |
| [<img width="80" alt="Харківське коцарство" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kots/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kots/preview/tile.txt) | [Харківське коцарство](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kots/pattern.json) | Слобожанщина | Коцами застеляли долівку, лави й сани, вішали їх на стіни, вкривали ними коней. На попоні рідкі вузли ворсу утворюють рельєфний узор на гладкому тлі. |
| [<img width="80" alt="Березьке ткацтво і вишивка хрестиком" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/bereg/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/bereg/preview/tile.txt) | [Березьке ткацтво і вишивка хрестиком](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/bereg/pattern.json) | Берегівщина, Закарпаття | На полотні виткують смуги рослинних мотивів. |
| [<img width="80" alt="Вибійка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/vybiika/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/vybiika/preview/tile.txt) | [Вибійка](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/vybiika/pattern.json) | Східна Галичина | Для оздоблення тканини на одяг багато разів відтискають різьблену дошку. |
| [<img width="80" alt="Настінні рушники греків Надазов’я" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/azov-greek/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/azov-greek/preview/tile.txt) | [Настінні рушники греків Надазов’я](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/azov-greek/pattern.json) | Надазов’я | Ними прикрашали стіни в хаті. Невеликі настінні вироби розміром 60–80 см називали &#171;тахма&#187; або &#171;тохма&#187;. |
| [<img width="80" alt="Шовкові пішкірі болгар Надазов’я" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hirsivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hirsivka/preview/tile.txt) | [Шовкові пішкірі болгар Надазов’я](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/hirsivka/pattern.json) | Надазов’я | У болгарських оселях рушниками оздоблювали стіни й вікна. |
| [<img width="80" alt="Птахи на сорочці з Голованівського району" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/holovanivsk/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/holovanivsk/preview/tile.txt) | [Птахи на сорочці з Голованівського району](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/holovanivsk/pattern.json) | Кіровоградщина | На плечах вишито пари птахів, на комірі — дрібні квітки. |
| [<img width="80" alt="Гуцульські писанки Косівщини" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/preview/tile.txt) | [Гуцульські писанки Косівщини](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/pattern.json) | Гуцульщина | На писанці з Москалівки смуги перетинаються. На писанці з Пістиня проміжки між смугами заповнюють трикутники. На писанці з Косова між смугами йдуть коники. |
| [<img width="80" alt="Манишка з Козацької Слободи" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kozatska/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kozatska/preview/tile.txt) | [Манишка з Козацької Слободи](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kozatska/pattern.json) | Нижня Наддніпрянщина | На чоловічій сорочці вишито манишку й манжети. По краях манжета йдуть червоні смуги з трикутників і гребінців. |
| [<img width="80" alt="Чорна вишивка з підвісками із села Куча" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kucha/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kucha/preview/tile.txt) | [Чорна вишивка з підвісками із села Куча](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kucha/pattern.json) | Східне Поділля | Вишивкою вкрито плечові вставки, манжети й верх рукавів. Вузькі смуги спускаються по грудях і спині. |
| [<img width="80" alt="Смуги із завитками на Запоріжжі" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/malynivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/malynivka/preview/tile.txt) | [Смуги із завитками на Запоріжжі](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/malynivka/pattern.json) | Степ | Над окремими галузками впоперек рукава йдуть дві смуги. |
| [<img width="80" alt="Сорочки й білий рушник із Миколаївщини" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/mykolaiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/mykolaiv/preview/tile.txt) | [Сорочки й білий рушник із Миколаївщини](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/mykolaiv/pattern.json) | Степ | Сорочки, серед них одна чоловіча, та рушник 220 &#215; 50 см. |
| [<img width="80" alt="Ткані завіски з Народичів" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/narodychi/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/narodychi/preview/tile.txt) | [Ткані завіски з Народичів](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/narodychi/pattern.json) | Середнє Полісся | Розмір узорної завіски — 526 на 27 см. |
| [<img width="80" alt="Килими з трояндами з Одещини" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/odesa-kylym/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/odesa-kylym/preview/tile.txt) | [Килими з трояндами з Одещини](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/odesa-kylym/pattern.json) | Причорномор’я | Килим із Левадівки ткали для стіни. |
| [<img width="80" alt="Червоні ткані рушники Переяслава" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/pereiaslav/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/pereiaslav/preview/tile.txt) | [Червоні ткані рушники Переяслава](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/pereiaslav/pattern.json) | Середня Наддніпрянщина | Довгий домашній рушник. Цей був в ужитку з 1880 до 1961 року. |
| [<img width="80" alt="Путильські уставки" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/putyla/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/putyla/preview/tile.txt) | [Путильські уставки](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/putyla/pattern.json) | Буковинська Гуцульщина | За таблицею в альбомі більшість цих узорів вишивали на плечиках сорочки. Зубчасті ромби із Сторонця-Путилова призначено для рукава. |
| [<img width="80" alt="Рукав із Рудівки, 1914 рік" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/rudivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/rudivka/preview/tile.txt) | [Рукав із Рудівки, 1914 рік](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/rudivka/pattern.json) | Слобожанщина | Уздовж рукава поруч із довгими гілками тягнеться ряд дрібних квіток. |
| [<img width="80" alt="Мальовані миски Смотрича" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/smotrych/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/smotrych/preview/tile.txt) | [Мальовані миски Смотрича](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/smotrych/pattern.json) | Поділля | Розпис укриває миски зсередини. Смотрицькі гончарі робили також іграшки, підсвічники й маслянки у вигляді качки. |
| [<img width="80" alt="Вишиті рушники Суботова" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/subotiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/subotiv/preview/tile.txt) | [Вишиті рушники Суботова](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/subotiv/pattern.json) | Середня Наддніпрянщина | Упоперек кінця рушника йдуть десять вишитих смуг. |
| [<img width="80" alt="Рукави з трояндами з Волновахи й околиць" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/volnovakha/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/volnovakha/preview/tile.txt) | [Рукави з трояндами з Волновахи й околиць](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/volnovakha/pattern.json) | Степ | Угорі рукава троянди утворюють смуги, під збірками розміщені окремо. |
| [<img width="80" alt="Тридільний рукав Заставнівщини" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/zastavna/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/zastavna/preview/tile.txt) | [Тридільний рукав Заставнівщини](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/zastavna/pattern.json) | Буковина | Таблиця в альбомі розподіляє узори за частинами сорочки: плечика, морщинка, рукав, груди й спина. &#171;Церкви&#187; вишивали на плечиках, &#171;павуків&#187; на морщинці, медальйон на рукаві. |
| [<img width="80" alt="Сорочки з Жубровичів із тканими подолами" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/zhubrovychi/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/zhubrovychi/preview/tile.txt) | [Сорочки з Жубровичів із тканими подолами](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/zhubrovychi/pattern.json) | Середнє Полісся | Широкому полю на рукаві відповідає вузька смуга на подолі. |
| [<img width="80" alt="Золотоніські рушники з червоним деревом" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/zolotonosha/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/zolotonosha/preview/tile.txt) | [Золотоніські рушники з червоним деревом](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/zolotonosha/pattern.json) | Середня Наддніпрянщина | Середнє стебло здіймається між двома вузькими квітчастими облямівками. |

### Сучасні візерунки

| Візерунок | Школа | Регіон | Застосування |
| --- | --- | --- | --- |
| [<img width="80" alt="Тюльпан і ковила Асканії-Нової" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/askania/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/askania/preview/tile.txt) | [Тюльпан і ковила Асканії-Нової](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/askania/pattern.json) · Візерунок, 2026 | Херсонський степ | Намальовано як рапорт для тканини й паперу. |
| [<img width="80" alt="Виноградники Херсонеса" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/chersonesos/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/chersonesos/preview/tile.txt) | [Виноградники Херсонеса](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/chersonesos/pattern.json) · Візерунок, 2026 | Крим | Намальовано як рапорт для тканини й кахлів. |
| [<img width="80" alt="Київський каштан" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kashtan/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kashtan/preview/tile.txt) | [Київський каштан](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kashtan/pattern.json) · Візерунок, 2026 | Київ | Намальовано як рапорт для паперу й тканини. |
| [<img width="80" alt="Черешня з Мелітополя" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/melitopol/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/melitopol/preview/tile.txt) | [Черешня з Мелітополя](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/melitopol/pattern.json) · Візерунок, 2026 | Приазовський степ | Намальовано як рапорт для тканини й паперу. |
| [<img width="80" alt="Кам’яна вишиванка, для Нової Каховки" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/nova-kakhovka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/nova-kakhovka/preview/tile.txt) | [Кам’яна вишиванка, для Нової Каховки](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/nova-kakhovka/pattern.json) · Візерунок, 2026 | Нижня Наддніпрянщина | Намальовано як рапорт для фасадів, кахлів і тканини. |
| [<img width="80" alt="Степова півонія Луганщини" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/pivoniia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/pivoniia/preview/tile.txt) | [Степова півонія Луганщини](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/pivoniia/pattern.json) · Візерунок, 2026 | Луганський степ | Намальовано як рапорт для хусток і тканини. |
| [<img width="80" alt="Самчиківка, новий малюнок" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/samchykivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/samchykivka/preview/tile.txt) | [Самчиківка, новий малюнок](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/samchykivka/pattern.json) · Візерунок, 2026 | Південна Волинь | У Самчиках розпис прикрашає стіни хат, паркани й зупинки. Цей варіант намальовано як рапорт для стін, тканини й паперу. |
| [<img width="80" alt="Сіль Соледара" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/soledar/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/soledar/preview/tile.txt) | [Сіль Соледара](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/soledar/pattern.json) · Візерунок, 2026 | Донбас | Намальовано як рапорт для тканини, кахлів і паперу. |

<!-- patterns:end -->

## Чому саме такий візерунок?

Програма обчислює число для кожної історичної школи за її ключем та іменем. Перемагає школа з найбільшим числом. Для назви **Київ** це [гуцульська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#hutsul). У файлі TXT поруч із кожним малюнком описано мотиви й пояснено вибір школи.

Зв’язок імені з орнаментом придумали ми. [Що засвідчують джерела, а що є сучасною інтерпретацією](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#interpretation).

## Перевірка кольорів

Для кожного малюнка перевіряємо контраст контуру з тлом (щонайменше 3∶1) і різницю між сусідніми кольорами (від 0,08). На сайті можна порівняти оригінал із виглядом за протанопії, дейтеранопії, тританопії та у відтінках сірого.

Перевірити всі 24 іменовані палітри можна командою `vizerunok check`. У C# результат доступний через `pattern.Accessibility`.

## Що у файлі TXT

Відкрий [приклад історії](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/abstract.txt), щоб дізнатися про техніку, мотиви й барви візерунка. Наприкінці є посилання на джерела. На сайті малюнок та історія завантажуються разом у ZIP-архіві. Мова сторінки визначає мову історії та параметр мови в скопійованій команді.

У терміналі та під час виклику `pattern.Explain()` мова залежить від імені. Якщо в ньому є хоча б одна кирилична літера, історія буде українською. В інших випадках — англійською. Вибрати мову можна й самостійно за допомогою `--language ukrainian` чи `--language english`. У коді для цього є `pattern.Explain(PatternLanguage.Ukrainian)` та `pattern.Explain(PatternLanguage.English)`.

Якщо створюєш кілька візерунків командою `batch`, для кожного імені можна вказати свою мову в полі `language`. Цей вибір має перевагу над параметром команди. У результаті `batch --json` поле `language` показує обрану мову, а обидва тексти зберігаються окремо в полях `explanation.ukrainian` та `explanation.english`.

## Як зібрати статичний сайт

Браузер малює візерунки на твоєму пристрої. Для цього той самий код C# заздалегідь компілюється в модуль `vizerunok.wasm`. Сторінки складає Astro. Установи SDK для .NET 10 і 11 та Node.js 24, запусти Docker і виконай команду в кореневій папці проєкту. Для збирання проєкту використовується SDK 11, а для модуля WebAssembly у Docker — SDK 10.0.405. Docker Buildx запускає визначену в проєкті версію компілятора для Linux x64 і на Mac із процесором Apple.

```sh
dotnet publish src/ManagedCode.Vizerunok.Site -c Release -warnaserror
```

Розмісти вміст папки `src/ManagedCode.Vizerunok.Site/bin/Release/net10.0/publish/wwwroot` на localhost або на сервері з HTTPS. Для модуля вкажи тип `application/wasm`. Тоді браузер зможе компілювати модуль під час завантаження й перевірити його контрольну суму SHA-256 перед запуском.

Запит `{"schools":true}` до модуля WebAssembly повертає один рядок JSON із масивом записів `{key, en, uk, group}`. Порожній запит, як і раніше, повертає трійки `key, en, uk` для редактора.

## Як оновити приклади

Встанови SDK .NET 10 і 11 та виконай `./eng/regenerate.sh` у кореневій папці проєкту. Скрипт оновить таблиці в обох README, усі попередні перегляди, еталонні хеші SVG, а також ілюстрації й тексти до документації обома мовами.

## Джерела

[Школи, мотиви й джерела](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md) · [Правила для учасників](https://github.com/managedcode/Vizerunok/blob/main/AGENTS.md)

---

<p align="center">
  <a href="https://managed-code.com">Managed Code</a><br>
  <a href="https://vizerunok.managed-code.com/uk/">Сайт</a> ·
  <a href="https://github.com/managedcode/Vizerunok">GitHub</a> ·
  <a href="https://github.com/managedcode/Vizerunok/blob/main/LICENSE">Ліцензія MIT</a><br>
  <sub>© 2026</sub>
</p>

# Візерунок

[English](https://github.com/managedcode/Vizerunok/blob/main/README.md) · **Українська**

[![Перевірки](https://github.com/managedcode/Vizerunok/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/managedcode/Vizerunok/actions/workflows/ci.yml)
[![Випуск](https://github.com/managedcode/Vizerunok/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/managedcode/Vizerunok/actions/workflows/release.yml)
[![NuGet ManagedCode.Vizerunok](https://img.shields.io/nuget/v/ManagedCode.Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/ManagedCode.Vizerunok)
[![NuGet Vizerunok](https://img.shields.io/nuget/v/Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/Vizerunok)
[![MIT](https://img.shields.io/github/license/managedcode/Vizerunok.svg?style=flat-square)](https://github.com/managedcode/Vizerunok/blob/main/LICENSE)

**Введи ім’я й отримай український візерунок разом з його історією.**

[![Чотири назви — Київ, Львів, Одеса, Харків](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/vizerunok.svg)](https://vizerunok.managed-code.com/uk/)

[Створити свій візерунок](https://vizerunok.managed-code.com/uk/) · [Усі 36 шкіл і джерела](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md)

## Що це

«Візерунок» малює орнамент для імені людини, назви міста чи проєкту. Збережи квадратну плитку для аватара, листівку, обкладинку або довгу смугу для сторінки. Кожен малюнок має свою історію. Її можна прочитати українською або англійською.

## Як це працює

1. **Введи ім’я.** Регістр і пробіли по краях не впливають на малюнок.
2. **Поглянь, яку школу обрало ім’я.** Можна також вибрати одну з 36 шкіл на мапі.
3. **Зміни форму й барви.** Якщо зафіксувати версію, те саме ім’я з тими самими налаштуваннями завжди дає однаковий візерунок.

До виходу 1.0 у нових версіях можуть з’являтися школи. У версії 0.4.0 приблизно кожне третє ім’я отримало одну з нових шкіл. Щоб закріпити за іменем волинську вишивку, задай `School = "volyn"`. У палітрі `managed-code-soft` замість сірого тепер світло-бузковий.

**У версії 0.7.0 змінилася типова композиція.** Ми порівняли її з версією 0.5.0 на 2 000 іменах. Усі обкладинки змінилися. Кожне ім’я зберегло свою школу, а окремі плитки збіглися байт у байт. До виходу 1.0 для відтворення давнішої обкладинки фіксуй і школу, і версію.

## Швидкий старт

### У терміналі

Для встановлення потрібен SDK .NET 10 або 11. На підтримуваних платформах SDK вибирає автономну версію Native AOT. На решті платформ він установлює версію для `net10.0`. Якщо .NET 10 немає, вона працює на .NET 11.

```sh
dotnet tool install --global Vizerunok
vizerunok generate Київ --shape cover
```

У поточній папці з’являться `Київ-cover.svg` і `Київ-cover.txt`. Щоб побачити ключі шкіл і назви українською, виконай `vizerunok schools --language ukrainian`. Без цього параметра список буде англійською.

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
| [![Вишивка й кераміка](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-hutsul-kosiv.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-hutsul-kosiv.txt) | [![Розпис і писанка](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-petrykivka-ruzha.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-petrykivka-ruzha.txt) | [![Бісер і різьблення](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-kryvulka-rizba.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-kryvulka-rizba.txt) | [![Вибійка, писанка й вишивка](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-vybiika-lemko-poltava.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mix-vybiika-lemko-poltava.txt) |
| `hutsul+kosiv` | `petrykivka+ruzha` | `kryvulka+rizba` | `vybiika+lemko+poltava` |

Починаючи з версії 0.5.0 можна поєднати дві або три різні школи. Перша задає композицію, ритм і традиційні барви. Решту можна міняти місцями. Вибрана палітра чи власний колір діє на весь візерунок. Натисни на обкладинку, щоб прочитати історію.

```sh
vizerunok generate Київ --school hutsul+kosiv --shape cover
```

Так само працює `--school hutsul --school kosiv`. У C# задай `new PatternOptions { Schools = ["hutsul", "kosiv"] }`. У пакетному запиті можна вказати `"school": "hutsul+kosiv"` або `"schools": ["hutsul", "kosiv"]`.

## 36 шкіл

У кожному рядку та сама назва — Київ. Відкрий назву школи, щоб прочитати про техніку й побачити джерела.

| Візерунок | Школа | Місце | Історія |
| --- | --- | --- | --- |
| <img width="80" alt="Петриківський розпис" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/petrykivka.svg"> | [Петриківський розпис](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#petrykivka) | Дніпропетровщина | Ягоду можна намалювати одним дотиком пальця. |
| <img width="80" alt="Кролевецьке ткацтво" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/krolevets.svg"> | [Кролевецьке ткацтво](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#krolevets) | Сумщина | Червоний узор з’являється вже на верстаті. |
| <img width="80" alt="Косівська кераміка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/kosiv.svg"> | [Косівська кераміка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#kosiv) | Косів, Пістинь і Кути | Зелені патьоки після випалу гончарі звуть «сльозами». |
| <img width="80" alt="Гуцульська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/hutsul.svg"> | [Гуцульська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#hutsul) | Гуцульщина | У Космачі люблять помаранчеве й червоне, у Ворохті — синє й фіолетове. |
| <img width="80" alt="Самчиківський розпис" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/samchykivka.svg"> | [Самчиківський розпис](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#samchykivka) | Хмельниччина | У Самчиках розписали навіть автобусні зупинки. |
| <img width="80" alt="Трипільська кераміка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/trypillia.svg"> | [Трипільська кераміка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#trypillia) | Київщина | Назву культурі дало село Трипілля під Києвом. |
| <img width="80" alt="Подільська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/podillia.svg"> | [Подільська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#podillia) | Клембівка, Вінниччина | Про клембівських вишивальниць писав Михайло Коцюбинський. |
| <img width="80" alt="Орнек" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/ornek.svg"> | [Орнек](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#ornek) | Крим, Україна | Після повернення до Криму Зулейха Бекірова навчила орьнеку дванадцятьох дівчат. |
| <img width="80" alt="Бойківська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/boiko.svg"> | [Бойківська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#boiko) | Бойківщина, зокрема Закарпаття | Між узорами на рукавах залишали чисте полотно. |
| <img width="80" alt="Яворівська іграшка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/yavoriv.svg"> | [Яворівська іграшка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#yavoriv) | Львівщина | Школа іграшкарів у Яворові відкрилася 1886 року. |
| <img width="80" alt="Волинська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/volyn.svg"> | [Волинська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#volyn) | Волинь | Восьмикутну зірку тут назвали «волинською звіздою». |
| <img width="80" alt="Писанка «сорок клинів»" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/sorokoklyn.svg"> | [Писанка «сорок клинів»](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#sorokoklyn) | Більшість регіонів України | У «сорока клинцях» зазвичай 48 трикутників. |
| <img width="80" alt="Борщівська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/borshchiv.svg"> | [Борщівська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#borshchiv) | Борщівщина | Вишивали переважно чорним, кольорових ниток додавали небагато. |
| <img width="80" alt="Опішнянська кераміка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/opishnia.svg"> | [Опішнянська кераміка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#opishnia) | Полтавщина | У 1893 році в Опішні працювали 288 гончарів. |
| <img width="80" alt="Поліська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/polissia.svg"> | [Поліська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#polissia) | Полісся | Червону нитку протягують так, що вишивка нагадує тканий узор. |
| <img width="80" alt="Витинанка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/vytynanka.svg"> | [Витинанка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#vytynanka) | Поділля | Паперовими витинанками прикрашали і вікна, і печі. |
| <img width="80" alt="Чернігівська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/chernihiv.svg"> | [Чернігівська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#chernihiv) | Чернігівщина | Маленькі квадрати обшивають і вирізають, щоб узор став ажурним. |
| <img width="80" alt="Писанка «ружа»" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/ruzha.svg"> | [Писанка «ружа»](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#ruzha) | Поділля | Ружею називають і троянду, і мальву. |
| <img width="80" alt="Полтавська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/poltava.svg"> | [Полтавська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#poltava) | Решетилівка, Полтавщина | Повернеш полотно до світла — біла вишивка то блищить, то зникає. |
| <img width="80" alt="Бубнівська кераміка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/bubnivka.svg"> | [Бубнівська кераміка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#bubnivka) | Вінниччина | Брати Яким і Яків Герасименки уславили місцеві миски. |
| <img width="80" alt="Решетилівські килими" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/kylym.svg"> | [Решетилівські килими](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#kylym) | Решетилівка, Полтавщина | Нитки для килимів фарбували, зокрема, цибулинням. |
| <img width="80" alt="Лемківська писанка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/lemko.svg"> | [Лемківська писанка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#lemko) | Лемківщина | Узор на яйці пишуть звичайною шпилькою. |
| <img width="80" alt="Городоцький стіб" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/horodok.svg"> | [Городоцький стіб](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#horodok) | Львівщина | На світлинах 1887 року на сорочках видно ряди «місячиків». |
| <img width="80" alt="Ліжник" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/lizhnyk.svg"> | [Ліжник](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#lizhnyk) | Яворів, Гуцульщина | Після валяння у воді ліжник меншає приблизно на п’яту частину. |
| <img width="80" alt="Таврійський розпис" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/tavriia.svg"> | [Таврійський розпис](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#tavriia) | Куцуруб, Миколаївщина | Любов Паранюк оздобила розписом автобусну зупинку. |
| <img width="80" alt="Писанка «Іканича»" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/ikanycha.svg"> | [Писанка «Іканича»](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#ikanycha) | Маріуполь, Україна, під російською окупацією | За світлинами майстрині відтворили писанки надазовських греків. |
| <img width="80" alt="Лемківська кривулька" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/kryvulka.svg"> | [Лемківська кривулька](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#kryvulka) | Лемківщина, нині Монастириська | Із трьох смуг бісеру виплітають широкий комір. |
| <img width="80" alt="Гуцульське різьблення" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/rizba.svg"> | [Гуцульське різьблення](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#rizba) | Яворів, Косівщина | Ружу розмічають циркулем. |
| <img width="80" alt="Гуцульське мосяжництво" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/mosiazh.svg"> | [Гуцульське мосяжництво](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#mosiazh) | Брустури, Косівщина | Застібки нашийних прикрас бувають до семи сантиметрів у діаметрі. |
| <img width="80" alt="Плахта" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/plakhta.svg"> | [Плахта](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#plakhta) | Дігтярі, Чернігівщина | Картаті плахти ткали для хорів і танцювальних колективів. |
| <img width="80" alt="Харківське коцарство" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/kots.svg"> | [Харківське коцарство](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#kots) | Харків | На кінській попоні частину узору утворюють ділянки без ворсу. |
| <img width="80" alt="Слобожанські пряники" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/panianky.svg"> | [Слобожанські пряники](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#panianky) | Котельва, Полтавщина | Різдвяні панянки підфарбовують буряковим соком. |
| <img width="80" alt="Березьке ткацтво" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/bereg.svg"> | [Березьке ткацтво](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#bereg) | Великі Береги, Закарпаття | У 1992 році в місцевій школі відкрили музей ткацтва. |
| <img width="80" alt="Гагаузькі килими" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/gagauz.svg"> | [Гагаузькі килими](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#gagauz) | Виноградівка, Буджак, Україна | На гагаузькому килимі для посагу часом можна побачити імена молодят. |
| <img width="80" alt="Вибійка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/vybiika.svg"> | [Вибійка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#vybiika) | Дрогобич і Самбір | Дрібними цвяшками в дерев’яній дошці вибивали цятки на полотні. |
| <img width="80" alt="Коболчинська кераміка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/kobolchyn.svg"> | [Коболчинська кераміка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#kobolchyn) | Коболчин, Буковина | Зубчастим коліщатком виводили спіралі всередині макітер. |

## Чому саме такий візерунок?

Програма обчислює число для кожної школи за її ключем та іменем. Перемагає школа з найбільшим числом. Для назви **Київ** це [гуцульська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#hutsul). У файлі TXT поруч із кожним малюнком названо школу, мотиви й причину вибору.

Зв’язок імені з орнаментом придумали ми. [Що засвідчують джерела, а що є сучасною інтерпретацією](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#interpretation).

## Перевірка кольорів

Для кожного малюнка перевіряємо контраст контуру з тлом (щонайменше 3∶1) і різницю між сусідніми кольорами (від 0,08). На сайті можна порівняти оригінал із виглядом за протанопії, дейтеранопії, тританопії та у відтінках сірого.

Перевірити всі 24 іменовані палітри можна командою `vizerunok check`. У C# результат доступний через `pattern.Accessibility`.

## Що у файлі TXT

Відкрий [приклад історії](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/uk/abstract.txt), щоб дізнатися про техніку, мотиви й барви візерунка. Наприкінці є посилання на джерела. На сайті малюнок та історія завантажуються разом у ZIP-архіві. Мова сторінки визначає мову історії та параметр мови в скопійованій команді.

У терміналі та під час виклику `pattern.Explain()` мова залежить від імені. Якщо в ньому є хоча б одна кирилична літера, історія буде українською. В інших випадках — англійською. Вибрати мову можна й самостійно за допомогою `--language ukrainian` чи `--language english`. У коді для цього є `pattern.Explain(PatternLanguage.Ukrainian)` та `pattern.Explain(PatternLanguage.English)`.

Якщо створюєш кілька візерунків командою `batch`, для кожного імені можна вказати свою мову в полі `language`. Цей вибір має перевагу над параметром команди. У результаті `batch --json` поле `language` показує обрану мову, а обидва тексти зберігаються окремо в полях `explanation.ukrainian` та `explanation.english`.

## Як зібрати статичний сайт

Браузер малює візерунки на твоєму пристрої. Для цього той самий код C# заздалегідь компілюється в модуль `vizerunok.wasm`. Установи SDK для .NET 10 і 11, запусти Docker і виконай команду в кореневій папці проєкту. Для збирання проєкту використовується SDK 11, а для модуля WebAssembly у Docker — SDK 10.0.405. Docker Buildx запускає визначену в проєкті версію компілятора для Linux x64 і на Mac із процесором Apple.

```sh
dotnet publish src/ManagedCode.Vizerunok.Site -c Release -warnaserror
```

Розмісти вміст папки `src/ManagedCode.Vizerunok.Site/bin/Release/net10.0/publish/wwwroot` на localhost або на сервері з HTTPS. Для модуля вкажи тип `application/wasm`. Тоді браузер зможе компілювати модуль під час завантаження й перевірити його контрольну суму SHA-256 перед запуском.

## Як оновити приклади

Для цього потрібен SDK .NET 11. У кореневій папці проєкту виконай `dotnet run --file docs/DrawExamples.cs -c Release`. Програма збереже малюнки й тексти в папках `docs/images/uk` і `docs/images/en`. Для початку кожного опису вона об’єднає чотири обкладинки в одне зображення.

## Джерела

[36 шкіл, мотиви й джерела](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md) · [Правила для учасників](https://github.com/managedcode/Vizerunok/blob/main/AGENTS.md)

---

<p align="center">
  <a href="https://managed-code.com">Managed Code</a><br>
  <a href="https://vizerunok.managed-code.com/uk/">Сайт</a> ·
  <a href="https://github.com/managedcode/Vizerunok">GitHub</a> ·
  <a href="https://github.com/managedcode/Vizerunok/blob/main/LICENSE">Ліцензія MIT</a><br>
  <sub>© 2026</sub>
</p>

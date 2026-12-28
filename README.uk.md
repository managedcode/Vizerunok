# Візерунок

[English](https://github.com/managedcode/Vizerunok/blob/main/README.md) · **Українська**

[![CI](https://github.com/managedcode/Vizerunok/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/managedcode/Vizerunok/actions/workflows/ci.yml)
[![Release](https://github.com/managedcode/Vizerunok/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/managedcode/Vizerunok/actions/workflows/release.yml)
[![NuGet ManagedCode.Vizerunok](https://img.shields.io/nuget/v/ManagedCode.Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/ManagedCode.Vizerunok)
[![NuGet Vizerunok](https://img.shields.io/nuget/v/Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/Vizerunok)
[![MIT](https://img.shields.io/github/license/managedcode/Vizerunok.svg?style=flat-square)](https://github.com/managedcode/Vizerunok/blob/main/LICENSE)

**Введи ім’я й отримай український візерунок разом з його історією.**

[![Чотири імені й назви — Леся, Олена, Київ, Роман](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/vizerunok.svg)](https://vizerunok.managed-code.com/)

[Створити свій візерунок](https://vizerunok.managed-code.com/) · [Усі 24 школи й джерела](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md)

## Що це

«Візерунок» малює орнамент для імені людини, назви міста чи проєкту. Збережи квадратну плитку для аватара, листівку, обкладинку або довгу смугу для сторінки. До кожного SVG додається історія українською й англійською.

## Як це працює

1. **Введи ім’я.** Регістр і пробіли по краях не впливають на малюнок.
2. **Поглянь, яку школу обрало ім’я.** Можна також вибрати одну з 24 шкіл на мапі.
3. **Зміни форму й барви.** За однакових налаштувань те саме ім’я завжди дає той самий візерунок.

## Швидкий старт

### У терміналі

На підтримуваних платформах .NET встановлює версію Native AOT, на решті — версію, яка потребує середовища виконання .NET.

```sh
dotnet tool install --global Vizerunok
vizerunok generate Леся --shape cover
```

У поточній папці з’являться `Леся-cover.svg` і `Леся-cover.txt`. Команда `vizerunok schools` покаже ключі шкіл.

### C# · .NET 10

```sh
dotnet add package ManagedCode.Vizerunok
```

```csharp
using ManagedCode.Vizerunok;

var pattern = PatternGenerator.Generate("Леся", new PatternOptions
{
    Shape = PatternShape.Cover
});

File.WriteAllText("Леся-cover.svg", pattern.Svg);
File.WriteAllText("Леся-cover.txt", pattern.Explain());
```

## Пакети

| Пакет | Версія | Призначення |
| --- | --- | --- |
| [ManagedCode.Vizerunok](https://www.nuget.org/packages/ManagedCode.Vizerunok) | [![NuGet ManagedCode.Vizerunok](https://img.shields.io/nuget/v/ManagedCode.Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/ManagedCode.Vizerunok) | Бібліотека .NET для малюнків, пояснень і перевірки кольорів. |
| [Vizerunok](https://www.nuget.org/packages/Vizerunok) | [![NuGet Vizerunok](https://img.shields.io/nuget/v/Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/Vizerunok) | Інструмент .NET для створення візерунків і значків у терміналі. |

## Стиль і барви

У всіх прикладах нижче — ім’я **Леся** й волинська вишивка. Змінюй по одному параметру, щоб побачити різницю.

| Абстрактний · гострий, рясний | Природний | Округлий | Стриманий |
| --- | --- | --- | --- |
| ![Абстрактний](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/abstract.svg) | ![Природний](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/natural.svg) | ![Округлий](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/round.svg) | ![Стриманий](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/calm.svg) |
| `Style = Abstract` | `Style = Natural` | `Roundness = 1` | `Calm = 1` |

**Стиль** змінює характер малюнка. У природному стилі видно дрібні штрихи й облямівку. **Округлість** (`Roundness`) пом’якшує кути, а **спокій** (`Calm`) прибирає дрібні деталі. Обидва параметри змінюються від 0 до 1.

### Палітри

| Традиційна | Managed Code | Пастельна | Купальська ніч |
| --- | --- | --- | --- |
| ![Традиційна](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-traditional.svg) | ![Managed Code](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-managedcode.svg) | ![Пастельна](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-managedcodesoft.svg) | ![Купальська ніч](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-kupalanight.svg) |
| Степ і небо | Маки | Карпатський ліс | Чорно-біла |
| ![Степ і небо](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-steppeandsky.svg) | ![Маки](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-poppies.svg) | ![Карпатський ліс](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-carpathianforest.svg) | ![Чорно-біла](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-mono.svg) |

Для власної палітри задай колір бренду, наприклад `Color = "#195bbb"`.

## 24 школи

У кожному рядку те саме ім’я — Леся. Відкрий назву школи, щоб прочитати про техніку й побачити джерела.

| Візерунок | Школа | Місце | Історія |
| --- | --- | --- | --- |
| <img width="80" alt="Петриківський розпис" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/petrykivka.svg"> | [Петриківський розпис](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#petrykivka) | Дніпропетровщина | Ягоду можна намалювати одним дотиком пальця. |
| <img width="80" alt="Кролевецьке ткацтво" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/krolevets.svg"> | [Кролевецьке ткацтво](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#krolevets) | Сумщина | Червоний узор з’являється вже на верстаті. |
| <img width="80" alt="Косівська кераміка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/kosiv.svg"> | [Косівська кераміка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#kosiv) | Івано-Франківщина | Зелені патьоки після випалу гончарі звуть «сльозами». |
| <img width="80" alt="Гуцульська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/hutsul.svg"> | [Гуцульська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#hutsul) | Гуцульщина | У Космачі люблять помаранчеве й червоне, у Ворохті — синє й фіолетове. |
| <img width="80" alt="Самчиківський розпис" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/samchykivka.svg"> | [Самчиківський розпис](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#samchykivka) | Хмельниччина | У Самчиках розписали навіть автобусні зупинки. |
| <img width="80" alt="Трипільська кераміка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/trypillia.svg"> | [Трипільська кераміка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#trypillia) | Київщина | Назву культурі дало село Трипілля під Києвом. |
| <img width="80" alt="Подільська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/podillia.svg"> | [Подільська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#podillia) | Клембівка, Вінниччина | Про клембівських вишивальниць писав Михайло Коцюбинський. |
| <img width="80" alt="Орнек" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/ornek.svg"> | [Орнек](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#ornek) | Крим, Україна | Після повернення до Криму Зулейха Бекірова навчила орьнеку дванадцятьох дівчат. |
| <img width="80" alt="Бойківська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/boiko.svg"> | [Бойківська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#boiko) | Бойківщина | Між узорами на рукавах залишали чисте полотно. |
| <img width="80" alt="Яворівська іграшка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/yavoriv.svg"> | [Яворівська іграшка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#yavoriv) | Львівщина | Школа іграшкарів у Яворові відкрилася 1886 року. |
| <img width="80" alt="Волинська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/volyn.svg"> | [Волинська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#volyn) | Волинь | Восьмикутну зірку тут назвали «волинською звіздою». |
| <img width="80" alt="Писанка «сорок клинів»" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/sorokoklyn.svg"> | [Писанка «сорок клинів»](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#sorokoklyn) | Більшість регіонів України | У «сорока клинцях» зазвичай 48 трикутників. |
| <img width="80" alt="Борщівська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/borshchiv.svg"> | [Борщівська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#borshchiv) | Тернопільщина | Вишивали переважно чорним, кольорових ниток додавали небагато. |
| <img width="80" alt="Опішнянська кераміка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/opishnia.svg"> | [Опішнянська кераміка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#opishnia) | Полтавщина | У 1893 році в Опішні працювали 288 гончарів. |
| <img width="80" alt="Поліське ткацтво" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/polissia.svg"> | [Поліське ткацтво](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#polissia) | Полісся | Червону нитку протягують так, що вишивка нагадує тканий узор. |
| <img width="80" alt="Витинанка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/vytynanka.svg"> | [Витинанка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#vytynanka) | Поділля | Паперовими витинанками прикрашали і вікна, і печі. |
| <img width="80" alt="Чернігівська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/chernihiv.svg"> | [Чернігівська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#chernihiv) | Чернігівщина | Маленькі квадрати обшивають і вирізають, щоб узор став ажурним. |
| <img width="80" alt="Писанка «ружа»" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/ruzha.svg"> | [Писанка «ружа»](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#ruzha) | Поділля | Ружею тут називають мальву. |
| <img width="80" alt="Полтавська вишивка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/poltava.svg"> | [Полтавська вишивка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#poltava) | Решетилівка, Полтавщина | Повернеш полотно до світла — біла вишивка то блищить, то зникає. |
| <img width="80" alt="Бубнівська кераміка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/bubnivka.svg"> | [Бубнівська кераміка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#bubnivka) | Вінниччина | Брати Яким і Яків Герасименки уславили місцеві миски. |
| <img width="80" alt="Килимарство" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/kylym.svg"> | [Килимарство](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#kylym) | Решетилівка, Полтавщина | Нитки для килимів фарбували, зокрема, цибулинням. |
| <img width="80" alt="Лемківська писанка" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/lemko.svg"> | [Лемківська писанка](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#lemko) | Лемківщина | Узор на яйці пишуть звичайною шпилькою. |
| <img width="80" alt="Городоцький стіб" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/horodok.svg"> | [Городоцький стіб](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#horodok) | Львівщина | На світлинах 1887 року на сорочках видно ряди «місячиків». |
| <img width="80" alt="Ліжник" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/lizhnyk.svg"> | [Ліжник](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#lizhnyk) | Яворів, Гуцульщина | Після валяння у воді ліжник меншає приблизно на п’яту частину. |

## Чому в Лесі саме такий візерунок?

Для кожної пари «ім’я + школа» програма обчислює число. Для імені Леся найбільше число отримує Волинь. На обкладинці повторюється восьмикутна зірка. У цій місцевості її називали [волинською звіздою](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#volyn).

Зв’язок імені з орнаментом придумали ми. [Що засвідчують джерела, а що є сучасною інтерпретацією](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md#interpretation).

## Перевірка кольорів

Для кожного малюнка перевіряємо контраст контуру з тлом (щонайменше 3∶1) і різницю між сусідніми кольорами (від 0,08). На сайті можна порівняти оригінал із виглядом за протанопії, дейтеранопії, тританопії та у відтінках сірого.

Перевірити всі палітри можна командою `vizerunok check`. У C# результат доступний через `pattern.Accessibility`.

## Що у файлі TXT

Відкрий [історію Лесі](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/abstract.txt). У ній є місце, техніка, мотиви, барви й посилання на джерела. На сайті обидва файли завантажуються одним ZIP-архівом. Для тексту лише українською виклич `pattern.Explain(PatternLanguage.Ukrainian)`.

## Джерела

[24 школи, мотиви й джерела](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md) · [Правила для учасників](https://github.com/managedcode/Vizerunok/blob/main/AGENTS.md)

---

<p align="center">
  <a href="https://managed-code.com">Managed Code</a><br>
  <a href="https://vizerunok.managed-code.com/">Сайт</a> ·
  <a href="https://github.com/managedcode/Vizerunok">GitHub</a> ·
  <a href="https://github.com/managedcode/Vizerunok/blob/main/LICENSE">Ліцензія MIT</a><br>
  <sub>Copyright © 2026 Managed Code</sub>
</p>

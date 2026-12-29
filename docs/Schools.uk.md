[Англійською](Schools.md) · [Візерунок](../README.uk.md)

# Каталог орнаментів

## Дві групи

**Історичні візерунки** належать до місцевих традицій. За іменем програма добирає візерунок лише з цієї групи. Позначка «До 1950 року» означає, що джерела засвідчують місцеве побутування до цього часу. «Записано пізніше» означає, що маємо пізніше свідчення чи розповідь. Сама традиція може бути давнішою за запис.

**Сучасні візерунки** — нові або осучаснені орнаменти. Для кожного вказуємо авторство, рік, місце, джерело натхнення й підставу для публікації. Перелік ключів покаже `vizerunok schools --group modern --language ukrainian`. Оберіть візерунок за допомогою `--school KEY`. Нові записи цієї групи не змінюють вибору за іменем.

## Як ім’я стає візерунком

Для схеми «Літери» ми створили сучасну абетку з 33 розеток. Латинку читаємо за звучанням, починаючи з найдовших сполук. Наголоси й апострофи пропускаємо. До цифри додаємо один, розділювачі дають нуль. Якщо в тексті немає літер чи цифр, генератор отримує три знаки з хешу тексту.

Додаємо порядкові номери всіх літер в українській абетці, множимо суму на чотири й ділимо на 15 — остачі 0–2, 3–5, 6–9, 10–12 і 13–14 дають відповідно один, два, три, чотири або п’ять орнаментів.

[Перелік імен і джерела](../src/ManagedCode.Vizerunok/names.json) пов’язує написання з місцевістю за публікаціями. Українське написання та його українські варіанти мають пріоритет. Якщо латинське написання спільне для кількох імен, перевагу має запис, де воно перше у списку `en`. За рівних умов беремо раніший запис. Повтор у межах одного запису нічого не змінює.

Перше слово визначає провідний орнамент. Беремо його з першої вказаної області, для якої є історичні орнаменти. Якщо такої області немає або ім’я в переліку `everywhere`, починаємо з першої придатної літери. Шукаємо в українській назві слово принаймні з трьох літер, яке починається з цієї літери. Кожну літеру беремо один раз у порядку першої появи. Після першого орнаменту чергуємо літери прізвища й імені, починаючи з прізвища. Так само працюють два імені через `+` або `&`. За потреби знову йдемо по колу, пропускаючи вже вибрані школи. Коли збігів більше немає, беремо решту історичного каталогу.

Для точного відтворення впорядковуємо ключі за кодами символів. Для кожної частини окремо додаємо до суми номерів знаків добутки цих номерів на порядкові місця знаків від одиниці. Пропускаємо розділювачі. Для вибору за областю додаємо подвоєну довжину першого слова. Для вибору за літерою додаємо її позицію від нуля, помножену на 33, та кількість пройдених кіл. Ділимо на кількість доступних варіантів. Остача дає позицію від нуля. Коли слово одне, для наступних орнаментів відводимо щонайменше дванадцять місць, щоб часта літера з кількома збігами не давала щоразу ті самі орнаменти. Якщо місце порожнє, переходимо до наступної літери. Після цілого кола без збігів повторюємо пошук уже без порожніх місць.

Коли школа одна, почніть угорі ліворуч під облямівкою. Читайте прямі ряди зліва направо й згори вниз. Коротке ім’я повторюється. Хрестик позначає пробіл, дефіс або порожній ромб. Два імені через `+` або `&` читайте через ряд. Коли шкіл кілька, читайте знаки над широкою центральною смугою або під нею. Між іменами є проміжок. Решта шкіл у порядку вибору утворюють пари смуг від знаків до країв. Ненульове значення `Variation` змінює малюнок уже після вибору шкіл.

<a id="interpretation"></a>

## Як читати свідчення

За іменем програма добирає сучасну композицію. Вона не вказує на походження людини. Відтворення спирається на конкретну річ або ілюстрацію. Іноді на фото видно плями кольору, але неможливо полічити кожен стібок. У файлі малюнка вказано фрагмент, авторство та обмеження. Інтерпретація — це авторська версія засвідченого мотиву. Композиції та екранні барви дібрано нині.

Указано найдавніші знайдені свідчення. Сама традиція може бути засвідчена раніше за конкретну річ. Дата внесення до реєстру стосується лише визнання. Місце збирання може відрізнятися від місця виготовлення. Цифри ведуть до джерел кожного твердження.

<a id="changes"></a>

## Зміни у версії 0.8.0

Вилучено сім ключів. Датування й місце походження допомогли відрізнити місцеві традиції від окремих узорів.

- Опис [`tavriia`](<https://ocnt.com.ua/tavrijskij-rozpis-divo-prichornomorya/>) спирається на пізніші спогади. У матеріалах про [`samchykivka`](<https://www.ukrainer.net/samchykivskyy-rozpys/>) не вдалося встановити, яку саме хату, річ чи замальовку датовано часом до 1950 року.
- [`panianky`](<https://mincult.gov.ua/news/tradycziyu-vypikannya-rizdvyanyh-pryanykiv-na-slobozhanshhyni-vnesly-do-naczionalnogo-pereliku-nematerialnoyi-spadshhyny-ukrayiny/>) — це оздоблена різдвяна випічка. На той час до каталогу не включали харчові вироби. Тепер до нього можна додавати й оздоблені пряники.
- У праці про [`gagauz`](<https://dspace.onu.edu.ua/server/api/core/bitstreams/378621ba-8a80-471f-abd7-b8a786dba36d/content#page=4>) описано зміни моди на килими. В описі [збірки у Виноградівці](<https://thegard.city/articles/486370/hto-taki-gagauzi-z-odeschini>) немає датованого зразка, який засвідчив би місцевий узор на Одещині до 1950 року.
- [Обласний центр](<https://bukcentre.cv.ua/index.php/tradytsiina-kultura/tradytsiini-remesla/5559-bessarabs-ke-goncharstvo-ta-samobutnya-tvorchist-ivana-gonchara.html>) описує коболчинське гончарство. Серед наведених зразків для `kobolchyn` чорна лощена миска й посудина, обплетена дротом, не мають датування.
- [`ruzha`](<https://omeka.nibu.kyiv.ua/files/original/69473cde95461e6d55795080c0fc78fe58cbefa2.pdf#page=148>) і [`sorokoklyn`](<https://omeka.nibu.kyiv.ua/files/original/69473cde95461e6d55795080c0fc78fe58cbefa2.pdf#page=149>) — назви окремих узорів. На [таблиці 18](<https://omeka.nibu.kyiv.ua/files/original/69473cde95461e6d55795080c0fc78fe58cbefa2.pdf#page=208>) каталогу Кульжинського під № 1221 подано писанку з околиць Немирова на Поділлі. [Писанки Косівщини](#hutsul-pysanka) мають власні музейні описи.

У розповіді про [`tsvitne`](<https://babayelka.kr.ua/news/82-traditsiini-vishiti-sorochki-kirovohradschini-istoriia-ta-elementi>) ідеться про сорочку з двох частин. Час вишивання ягідок не встановлено. [Сорочку з Голованівщини](#holovanivsk) датували в музеї. [Трипілля](#trypillia) позначено окремо як археологічний орнамент.

## Історичні візерунки

[Петриківський розпис](#petrykivka) · [Кролевецьке ткацтво](#krolevets) · [Косівська кераміка](#kosiv) · [Гуцульська вишивка](#hutsul) · [Археологічний орнамент Трипілля](#trypillia) · [Клембівська вишивка низзю](#podillia) · [Орнек](#ornek) · [Бойківська вишивка](#boiko) · [Яворівська іграшка](#yavoriv) · [Волинська вишивка](#volyn) · [Борщівська вишивка](#borshchiv) · [Опішнянська кераміка](#opishnia) · [Поліська вишивка](#polissia) · [Витинанка](#vytynanka) · [Чернігівська вишивка](#chernihiv) · [Полтавська вишивка](#poltava) · [Бубнівська кераміка](#bubnivka) · [Полтавські рослинні килими Решетилівки](#kylym) · [Лемківська писанка](#lemko) · [Городоцький стіб](#horodok) · [Ліжник](#lizhnyk) · [Писанка «Іканича»](#ikanycha) · [Лемківська кривулька](#kryvulka) · [Гуцульське різьблення](#rizba) · [Гуцульське мосяжництво](#mosiazh) · [Плахти Чернігівщини](#plakhta) · [Харківське коцарство](#kots) · [Березьке ткацтво і вишивка хрестиком](#bereg) · [Вибійка](#vybiika) · [Шовкові пішкірі болгар Надазов’я](#hirsivka) · [Птахи на сорочці з Голованівського району](#holovanivsk) · [Гуцульські писанки Косівщини](#hutsul-pysanka) · [Манишка з Козацької Слободи](#kozatska) · [Смуги із завитками на Запоріжжі](#malynivka) · [Ткані завіски з Народичів](#narodychi) · [Рукав із Рудівки, 1914 рік](#rudivka) · [Вишиті рушники Суботова](#subotiv) · [Рукави з трояндами з Волновахи й околиць](#volnovakha) · [Сорочки з Жубровичів із тканими подолами](#zhubrovychi) · [Золотоніські рушники з червоним деревом](#zolotonosha)

<a id="petrykivka"></a>

## Петриківський розпис

[`petrykivka`](../src/ManagedCode.Vizerunok/patterns/petrykivka/pattern.json) · Петриківка, Дніпропетровська область [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)

**Найдавніше свідчення** — У музеї зберігають копії стінописів, зроблені 1913 року. [3](<https://www.museum.dp.ua/uk/petrikovka/>)

Тетяна Пата викладала в школі декоративного малювання. Портал «Автентична Україна» датує її відкриття 1935 роком, а енциклопедія — 1936-м. [4](<https://authenticukraine.com.ua/blog/petrikivskij-rozpis>) [5](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CP%5CE%5CPetrykivkapainting.htm>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>) У 2013 році петриківський розпис внесли до списку ЮНЕСКО. [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>)

**Техніка** — Малюють від руки без попереднього контуру. Тонким пензликом виводять стебла. [5](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CP%5CE%5CPetrykivkapainting.htm>) [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>)

**Ужиток** — Квітами та ягодами оздоблювали побілені стіни хат. [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)

**Барви** — На копіях 1913 року червоні й жовті квіти видно на світлому тлі. [6](<https://petrykivka.org/exhibitions/evenbakh-petrykivka-1913/>)

**Наша композиція** — пари обабіч осі або медальйон у центрі й облямівка. [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/petrykivka/motifs/01.json) — **Кучерявка** — Вигадана квітка; назва означає «кучерява». [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/petrykivka/motifs/02.json) — **Цибулька** — Вигадана квітка, якої немає в природі; назва походить від цибулі. [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/petrykivka/motifs/03.json) — **Папороть** — Довгий пірчастий листок, схожий на листок аканта. [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/petrykivka/motifs/04.json) — **Калина** — Грона круглих ягід. [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/petrykivka/motifs/05.json) — Без назви. Квітка зі смуги. [6](<https://petrykivka.org/exhibitions/evenbakh-petrykivka-1913/>) · Петриківка, нині Дніпропетровська область, Подніпров’я, 1913 р.

### Джерела

1. [Внесення до переліку спадщини](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>)
2. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)
3. [У музеї зберігають копії стінописів, зроблені 1913 року.](<https://www.museum.dp.ua/uk/petrikovka/>)
4. [Відкриття школи у 1935 році](<https://authenticukraine.com.ua/blog/petrikivskij-rozpis>)
5. [Відкриття школи у 1936 році й малювання від руки](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CP%5CE%5CPetrykivkapainting.htm>)
6. [Квітка зі смуги](<https://petrykivka.org/exhibitions/evenbakh-petrykivka-1913/>)

<a id="krolevets"></a>

## Кролевецьке ткацтво

[`krolevets`](../src/ManagedCode.Vizerunok/patterns/krolevets/pattern.json) · Кролевець, Сумська область [3](<https://cnt.sumy.ua/wp-content/uploads/krolevetski-rushnyky-2018-trytoriia.pdf>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)

**Найдавніше свідчення** — І. Пурига описує рушники з витканими датами 1837 та 1841. [3](<https://cnt.sumy.ua/wp-content/uploads/krolevetski-rushnyky-2018-trytoriia.pdf>)

Рум’янцевський опис 1765–1769 років згадує 34 ткацькі двори в цеху. Збереглися датовані рушники з 1830-х років. [3](<https://cnt.sumy.ua/wp-content/uploads/krolevetski-rushnyky-2018-trytoriia.pdf>) Ідучи кликати на весілля, наречена й дружка підперізувалися червоними рушниками. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [3](<https://cnt.sumy.ua/wp-content/uploads/krolevetski-rushnyky-2018-trytoriia.pdf>)

**Техніка** — Тчуть на ручному верстаті з чотирма підніжками та човником; червоний візерунок утворюється під час ткання, а не вишивається зверху. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)

**Ужиток** — На кінцях білих обрядових рушників ткали червоні смуги. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)

**Барви** — Червоний і білий. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)

**Наша композиція** — пари обабіч осі або паралельні смуги. [3](<https://cnt.sumy.ua/wp-content/uploads/krolevetski-rushnyky-2018-trytoriia.pdf>) [4](<https://honchar.org.ua/collections/detail/1861>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/krolevets/motifs/01.json) — Без назви. Птах зі східчастим хвостом стоїть на вузькій смужці. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/krolevets/motifs/02.json) — Без назви. Між двома листками розкривається тюльпан. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/krolevets/motifs/03.json) — **Ромб** — Ромбічна фігура, що повторюється рядами. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/krolevets/motifs/04.json) — Без назви. Зигзаги лягають рівними рядами. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/krolevets/motifs/05.json) — Без назви. Кролевецький рушник, ромб збоку від пари птахів. [4](<https://honchar.org.ua/collections/detail/1861>) · Кролевець, Конотопський район, Сумська область. Поле регіону в каталозі — Київщина, середина ХІХ ст.

### Джерела

1. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>)
2. [Історія й техніка в регіоні](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)
3. [Краї на с. 8, цех на с. 15, датовані рушники на с. 18–19, верстат на с. 22](<https://cnt.sumy.ua/wp-content/uploads/krolevetski-rushnyky-2018-trytoriia.pdf>)
4. [Кролевецький рушник, ромб збоку від пари птахів](<https://honchar.org.ua/collections/detail/1861>)

<a id="kosiv"></a>

## Косівська кераміка

[`kosiv`](../src/ManagedCode.Vizerunok/patterns/kosiv/pattern.json) · Косів і Пістинь на Івано-Франківщині. До традиції зараховують і Кути. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)

**Найдавніше свідчення** — Бібліотека наводить кахлю 1840 року. Збірка Фіголів також засвідчує кахлі середини ХІХ століття. [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>) [4](<https://nz.lviv.ua/archiv/2012-4/18.pdf>)

Бібліотека КНУКіМ наводить зображення мальованої кахлі 1840 року. [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>) Традицію внесли до списку ЮНЕСКО у 2019 році. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>)

**Техніка** — Виріб із місцевої сірої глини вкривають білою глиною, малюнок продряпують металевим вістрям, далі випалюють, розфарбовують оксидами металів, поливають і випалюють удруге. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)

**Ужиток** — Гончарі обводили й розфарбовували мотиви на мисках і пічних кахлях. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)

**Барви** — Зелений, жовтий і коричневий на білому або кремовому тлі; інколи трохи синього. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)

**Наша композиція** — мотиви навколо осердя або медальйон у центрі й облямівка. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kosiv/motifs/01.json) — Без назви. Прості контурні квіти з листям. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kosiv/motifs/02.json) — Без назви. Прості контурні квіти з листям. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kosiv/motifs/03.json) — Без назви. Темні лінії окреслюють парні хвилі. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/kosiv/motifs/04.json) — Без назви. Миска, півкруг на вінцях. [5](<https://honchar.org.ua/collections/detail/1938>) · Косів, Косівський район, Івано-Франківська область, Гуцульщина, кінець ХІХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/kosiv/motifs/05.json) — Без назви. Миска, три частини пагона. [6](<https://honchar.org.ua/collections/detail/2124>) · Пістинь, Косівський район, Івано-Франківська область, Гуцульщина, друга половина ХІХ ст.

### Джерела

1. [Внесення до переліку спадщини](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>)
2. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>)
3. [Місцеві звичаї й термінологія](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)
4. [Кахлі середини ХІХ століття](<https://nz.lviv.ua/archiv/2012-4/18.pdf>)
5. [Миска, півкруг на вінцях](<https://honchar.org.ua/collections/detail/1938>)
6. [Миска, три частини пагона](<https://honchar.org.ua/collections/detail/2124>)

<a id="hutsul"></a>

## Гуцульська вишивка

[`hutsul`](../src/ManagedCode.Vizerunok/patterns/hutsul/pattern.json) · Гуцульщина [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://uk.wikipedia.org/wiki/%D0%9D%D0%B8%D0%B7%D1%8C>) [3](<https://uk.wikipedia.org/wiki/%D0%93%D1%83%D1%86%D1%83%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D0%BE%D1%80%D0%BD%D0%B0%D0%BC%D0%B5%D0%BD%D1%82>) [4](<https://kyiv.ua.museum-digital.org/object/3073>)

**Найдавніше свідчення** — У 1885 році Шухевич показав вишивки з Гуцульщини й Покуття. [6](<https://nz.lviv.ua/archiv/2025-4/9.pdf>)

У 1912–1918 роках зразки вишивки зі збірки Шухевича надійшли до Національного музею у Львові. [6](<https://nz.lviv.ua/archiv/2025-4/9.pdf>)

**Техніка** — Низь, або низинку, вишивають із вивороту, зазвичай через непарну кількість ниток. Проміжки заповнюють іншими кольорами. У Космачі переважає дрібний хрестик. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://uk.wikipedia.org/wiki/%D0%9D%D0%B8%D0%B7%D1%8C>) [4](<https://kyiv.ua.museum-digital.org/object/3073>)

**Ужиток** — Щільні смуги прикрашають уставки сорочок. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://uk.wikipedia.org/wiki/%D0%9D%D0%B8%D0%B7%D1%8C>) [3](<https://uk.wikipedia.org/wiki/%D0%93%D1%83%D1%86%D1%83%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D0%BE%D1%80%D0%BD%D0%B0%D0%BC%D0%B5%D0%BD%D1%82>) [4](<https://kyiv.ua.museum-digital.org/object/3073>)

**Барви** — На зразку з Космача поєднано жовтогарячий, червоний, жовтий, чорний, синій та зелений. [4](<https://kyiv.ua.museum-digital.org/object/3073>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://uk.wikipedia.org/wiki/%D0%9D%D0%B8%D0%B7%D1%8C>) [3](<https://uk.wikipedia.org/wiki/%D0%93%D1%83%D1%86%D1%83%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D0%BE%D1%80%D0%BD%D0%B0%D0%BC%D0%B5%D0%BD%D1%82>) [4](<https://kyiv.ua.museum-digital.org/object/3073>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/hutsul/motifs/01.json) — Без назви. У нашому малюнку ромби вкладено один в один. [4](<https://kyiv.ua.museum-digital.org/object/3073>) [5](<https://honchar.org.ua/collections/detail/3081>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/hutsul/motifs/02.json) — Без назви. Наше відтворення ліченого узору на уставці. [4](<https://kyiv.ua.museum-digital.org/object/3073>) [5](<https://honchar.org.ua/collections/detail/3081>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/hutsul/motifs/03.json) — Без назви. Зигзаг у нашому малюнку. [4](<https://kyiv.ua.museum-digital.org/object/3073>) [5](<https://honchar.org.ua/collections/detail/3081>)
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/hutsul/motifs/04.json) — Без назви. Уставка жіночої сорочки, червона й зелена фігури. [7](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_444.pdf#page=14>) · Верховинський район, Івано-Франківська область, Гуцульщина, початок ХХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/hutsul/motifs/05.json) — Без назви. Уставка жіночої сорочки, блакитна фігура. [7](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_444.pdf#page=14>) · Верховинський район, Івано-Франківська область, Гуцульщина, початок ХХ ст.

### Джерела

1. [Місцеві звичаї та майстри](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>)
2. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%9D%D0%B8%D0%B7%D1%8C>)
3. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%93%D1%83%D1%86%D1%83%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D0%BE%D1%80%D0%BD%D0%B0%D0%BC%D0%B5%D0%BD%D1%82>)
4. [Предмети та їх оздоблення](<https://kyiv.ua.museum-digital.org/object/3073>)
5. [До музейного строю входить гуцульська вишита сорочка початку двадцятого століття.](<https://honchar.org.ua/collections/detail/3081>)
6. [Виставка 1885 року й надходження до музею](<https://nz.lviv.ua/archiv/2025-4/9.pdf>)
7. [Уставка жіночої сорочки, червона й зелена фігури](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_444.pdf#page=14>)

<a id="trypillia"></a>

## Археологічний орнамент Трипілля

[`trypillia`](../src/ManagedCode.Vizerunok/patterns/trypillia/pattern.json) · Заліщицька група на Дністрі, орієнтир — Заліщики на Тернопільщині [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>) [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>)

**Найдавніше свідчення** — Ткачук датує заліщицьку групу приблизно 4200–4000 роками до нашої ери. [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)

Назва культури походить від села Трипілля на Київщині. Усі п’ять фігур відтворено за таблицею 8 Яковишиної для заліщицької групи. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CT%5CR%5CTrypilliaculture.htm>) [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>) Описи сучасні. Як називали ці фігури гончарі, невідомо. Тяглість до сучасної народної вишивки не встановлена. [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)

**Техніка** — Розпис кераміки відтворено за опублікованими схемами. [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)

**Ужиток** — На розписному посуді повторюються криві та замкнуті фігури. [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)

**Барви** — Таблиця чорно-біла. Кольори для екрана дібрано нині. [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)

**Наша композиція** — паралельні смуги або мотиви навколо осердя. [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/trypillia/motifs/01.json) — Без назви. Спіраль із довгим вигнутим хвостом. [5](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf#page=11>) [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) · Заліщицька група, Верхнє та Середнє Подністров’я, Близько 4200–4000 років до нашої ери
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/trypillia/motifs/02.json) — Без назви. Незамкнена петля з подвійним контуром. [5](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf#page=11>) [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) · Заліщицька група, Верхнє та Середнє Подністров’я, Близько 4200–4000 років до нашої ери
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/trypillia/motifs/03.json) — Без назви. Спіраль із двома протилежними завитками. [5](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf#page=11>) [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) · Заліщицька група, Верхнє та Середнє Подністров’я, Близько 4200–4000 років до нашої ери
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/trypillia/motifs/04.json) — Без назви. Кільце з цяткою в центрі. [5](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf#page=11>) [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) · Заліщицька група, Верхнє та Середнє Подністров’я, Близько 4200–4000 років до нашої ери
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/trypillia/motifs/05.json) — Без назви. Подвійний ромб. [5](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf#page=11>) [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) · Заліщицька група, Верхнє та Середнє Подністров’я, Близько 4200–4000 років до нашої ери

### Джерела

1. [Історичний і регіональний контекст](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CT%5CR%5CTrypilliaculture.htm>)
2. [Історія й техніка в регіоні](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)
3. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%A2%D1%80%D0%B8%D0%BF%D1%96%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D1%83%D0%BB%D1%8C%D1%82%D1%83%D1%80%D0%B0>)
4. [Хронологія заліщицької групи](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>)
5. [Розписаний посуд, елемент з таблиці](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf#page=11>)

<a id="podillia"></a>

## Клембівська вишивка низзю

[`podillia`](../src/ManagedCode.Vizerunok/patterns/podillia/pattern.json) · Клембівка, Яланець, Стіна й Городківка, Східне Поділля, Вінниччина [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=8>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%BE%D0%B4%D1%96%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%B0%D0%BD%D0%BA%D0%B0>) [6](<https://honchar.org.ua/collections/detail/2488>)

**Найдавніше свідчення** — Музей фіксує побутування весільної сорочки з Клембівки з 1932 року. Ажурний з’єднувальний шов відрізняється від низі. [6](<https://honchar.org.ua/collections/detail/2488>)

Укрінформ пов’язує статтю про підготовку клембівських вишивальниць до виставки в Чикаго з Михайлом Коцюбинським і початком 1890-х років. Оригінал статті не підтверджено. [5](<https://www.ukrinform.ua/rubric-culture/3904533-klembivska-kvitka-edina-v-sviti-arhaicna-i-prekrasna.html>) [4](<https://files.znu.edu.ua/files/Bibliobooks/Inshi84/0064555.pdf#page=19>) Технологію створення клембівської сорочки «з квіткою» внесли до Національного переліку 13 жовтня 2020 року. [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=8>)

**Техніка** — У статті про клембівську сорочку у Вікіпедії описано низь — лічильний шов, який виконують із вивороту. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BB%D0%B5%D0%BC%D0%B1%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D1%81%D0%BE%D1%80%D0%BE%D1%87%D0%BA%D0%B0>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%BE%D0%B4%D1%96%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%B0%D0%BD%D0%BA%D0%B0>)

**Ужиток** — Геометричним узором оздоблюють пазуху й уставку сорочки. [6](<https://honchar.org.ua/collections/detail/2488>) [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=8>) [5](<https://www.ukrinform.ua/rubric-culture/3904533-klembivska-kvitka-edina-v-sviti-arhaicna-i-prekrasna.html>)

**Барви** — На музейній сорочці поєднано чорний, червоний, синій та жовтий. Вікіпедія згадує і білу весільну вишивку. [6](<https://honchar.org.ua/collections/detail/2488>) [1](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BB%D0%B5%D0%BC%D0%B1%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D1%81%D0%BE%D1%80%D0%BE%D1%87%D0%BA%D0%B0>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BB%D0%B5%D0%BC%D0%B1%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D1%81%D0%BE%D1%80%D0%BE%D1%87%D0%BA%D0%B0>) [6](<https://honchar.org.ua/collections/detail/2488>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/podillia/motifs/01.json) — Без назви. У нашому малюнку з кожного боку ромба є гачок. [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%BE%D0%B4%D1%96%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%B0%D0%BD%D0%BA%D0%B0>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/podillia/motifs/02.json) — **Гребінці** — У статті про подільську вишиванку серед геометричних мотивів названо гребінці. [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%BE%D0%B4%D1%96%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%B0%D0%BD%D0%BA%D0%B0>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/podillia/motifs/03.json) — **Квітка** — На уставці вишито геометричний мотив, який називають квіткою. [5](<https://www.ukrinform.ua/rubric-culture/3904533-klembivska-kvitka-edina-v-sviti-arhaicna-i-prekrasna.html>) [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=8>) [1](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BB%D0%B5%D0%BC%D0%B1%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D1%81%D0%BE%D1%80%D0%BE%D1%87%D0%BA%D0%B0>)
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/podillia/motifs/04.json) — Без назви. Чоловіча весільна сорочка, середина пазухи, жовта перемичка. [6](<https://honchar.org.ua/collections/detail/2488>) · Клембівка, Могилів-Подільський район, Вінницька область, Поділля, перша половина ХХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/podillia/motifs/05.json) — Без назви. Весільна чоловіча сорочка, обрамлена фігура на пазусі. [6](<https://honchar.org.ua/collections/detail/2488>) · Клембівка, Могилів-Подільський район, Вінницька область, Східне Поділля, перша половина ХХ ст.

### Джерела

1. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BB%D0%B5%D0%BC%D0%B1%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D1%81%D0%BE%D1%80%D0%BE%D1%87%D0%BA%D0%B0>)
2. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%9F%D0%BE%D0%B4%D1%96%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%B0%D0%BD%D0%BA%D0%B0>)
3. [Внесення до переліку спадщини, с. 8 (2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=8>)
4. [Розгляд публікації про Клембівку за 1892 рік](<https://files.znu.edu.ua/files/Bibliobooks/Inshi84/0064555.pdf#page=19>)
5. [Сучасний виклад історії чиказької виставки](<https://www.ukrinform.ua/rubric-culture/3904533-klembivska-kvitka-edina-v-sviti-arhaicna-i-prekrasna.html>)
6. [Чоловіча весільна сорочка, середина пазухи, жовта перемичка](<https://honchar.org.ua/collections/detail/2488>)

<a id="ornek"></a>

## Орнек

[`ornek`](../src/ManagedCode.Vizerunok/patterns/ornek/pattern.json) · Крим, Україна [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)

**Найдавніше свідчення** — Савченко датує музейну групу вишитих кисетів кінцем 18 — початком 20 століття. Кисет Т-5742 датовано 1800–1900 роками. [5](<https://doi.org/10.15407/orientw2025.02.099>) [4](<https://www.nmiu.org/exhibits/museum/landmarks/1476>)

Після повернення до Криму Зулейха Бекірова (1913–1999) навчила першу групу з дванадцяти дівчат. [2](<https://www.ornek-crimea.com/about-ornek-en>) У 2021 році орьнек внесли до списку ЮНЕСКО. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>)

**Техніка** — Система знаків, яку використовують у вишивці, ткацтві, гончарстві, гравіюванні, ювелірній справі, різьбленні та розписі скла й стін; переважають рослинні форми, а у ткацтві вони стають геометричними. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)

**Ужиток** — Знаки поєднують у вишивці, ткацтві та оздобленні посуду. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)

**Барви** — Добір кольорів підкреслює рослинні знаки. На музейному кисеті металеві нитки видно на темному оксамиті. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [4](<https://www.nmiu.org/exhibits/museum/landmarks/1476>)

**Наша композиція** — пари обабіч осі або медальйон у центрі й облямівка. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/ornek/motifs/01.json) — **Тюльпан** — Високу квітку з гострими пелюстками часто пов’язують із юнаком, а тюльпан усередині троянди — з коханням або шлюбом. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/ornek/motifs/02.json) — **Троянда** — Круглу багатопелюсткову квітку часто тлумачать як образ заміжньої жінки. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/ornek/motifs/03.json) — **Мигдаль** — Мигдаль або його цвіт часто пов’язують із незаміжньою дівчиною. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/ornek/motifs/04.json) — Без назви. Кисет «Нішан кисесі», квітка з цятками. [4](<https://www.nmiu.org/exhibits/museum/landmarks/1476>) · Крим, кримські татари, село не вказане, 1800–1900 р.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/ornek/motifs/05.json) — Без назви. Кисет «Нішан кисесі», ліва промениста фігура. [4](<https://www.nmiu.org/exhibits/museum/landmarks/1476>) · Крим, кримські татари, село не вказане, 1800–1900 р.

### Джерела

1. [Внесення до переліку спадщини](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>)
2. [Місцеві звичаї й термінологія](<https://www.ornek-crimea.com/about-ornek-en>)
3. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%9E%D1%80%D0%BD%D0%B5%D0%BA_(%D0%BE%D1%80%D0%BD%D0%B0%D0%BC%D0%B5%D0%BD%D1%82)>)
4. [На обох боках оксамитового кисета з Криму вишито орьнек. Музей датує його 1800–1900 роками.](<https://www.nmiu.org/exhibits/museum/landmarks/1476>)
5. [Вишиті кисети Національного музею](<https://doi.org/10.15407/orientw2025.02.099>)

<a id="boiko"></a>

## Бойківська вишивка

[`boiko`](../src/ManagedCode.Vizerunok/patterns/boiko/pattern.json) · Бойківщина на Львівщині, Івано-Франківщині й Закарпатті [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

**Найдавніше свідчення** — На ілюстрації 5 Семчук показує сорочку початку ХХ століття з Витвиці. [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

У бойківських селах Рожнятівщини й Долинщини до 1930-х років переважали геометричні узори з ручнопрядених сірих, чорних, червоних і синіх ниток. [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

**Техніка** — Шви кладуть поверх дрібних складок (брижів) зібраного полотна, тож шов водночас тримає складки й утворює узор; поширена також низинка. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

**Ужиток** — Стежки закріплюють складки, частина рукава залишається без вишивки. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

**Барви** — Переважно червоний, часто із синім або чорним. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

**Наша композиція** — паралельні смуги. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/boiko/motifs/01.json) — **Кривулька** — Ламана зигзагоподібна лінія, основа більшості узорів на брижах. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/boiko/motifs/02.json) — **Кривулька** — Ламана зигзагоподібна лінія, основа більшості узорів на брижах. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/boiko/motifs/03.json) — **Кривулька** — Ламана зигзагоподібна лінія, основа більшості узорів на брижах. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/boiko/motifs/04.json) — **Кривулька** — Ламана зигзагоподібна лінія, основа більшості узорів на брижах. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/boiko/motifs/05.json) — Без назви. Пазуха жіночої сорочки, трикутник при бічній смузі. [3](<https://honchar.org.ua/collections/detail/3297>) · Щирець, Львівський район, Львівська область, Бойківщина за каталогом, 1930 р.

### Джерела

1. [Місцеві звичаї та майстри](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>)
2. [Історія й техніка в регіоні](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)
3. [Пазуха жіночої сорочки, трикутник при бічній смузі](<https://honchar.org.ua/collections/detail/3297>)
4. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%91%D0%BE%D0%B9%D0%BA%D0%B8>)

<a id="yavoriv"></a>

## Яворівська іграшка

[`yavoriv`](../src/ManagedCode.Vizerunok/patterns/yavoriv/pattern.json) · Яворів та околиці, зокрема Івано-Франкове й Старичі, Львівська область [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>) [8](<https://www.ukrinform.ua/rubric-regions/3084735-do-avorova-po-zabavki.html>) [4](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=10>)

**Найдавніше свідчення** — Львівський Музей етнографії датує мальовані яворівські іграшки першою третиною ХХ століття. [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>)

У 1896 році в Яворові відкрили Забавкарську школу. [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>) На Яворівщині вербівкою спершу оздоблювали скрині, згодом — іграшки. [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) [3](<https://www.radiosvoboda.org/a/yavoriv-zabavka-tradytsiya-vatykan-shopka/32737184.html>) [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>)

**Техніка** — Іграшку вирізають із м’якої деревини й розписують від руки. [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>) [3](<https://www.radiosvoboda.org/a/yavoriv-zabavka-tradytsiya-vatykan-shopka/32737184.html>)

**Ужиток** — Мазками оздоблюють корпуси й коліщата дерев’яних іграшок. [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>) [8](<https://www.ukrinform.ua/rubric-regions/3084735-do-avorova-po-zabavki.html>) [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) [2](<https://uk.wikipedia.org/wiki/%D0%AF%D0%B2%D0%BE%D1%80%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B7%D0%B0%D0%B1%D0%B0%D0%B2%D0%BA%D0%B0>)

**Барви** — Червоні й зелені мотиви, часто на жовтому тлі, з дрібними білими, коричневими або чорними деталями. [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>) [8](<https://www.ukrinform.ua/rubric-regions/3084735-do-avorova-po-zabavki.html>) [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) [2](<https://uk.wikipedia.org/wiki/%D0%AF%D0%B2%D0%BE%D1%80%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B7%D0%B0%D0%B1%D0%B0%D0%B2%D0%BA%D0%B0>)

**Наша композиція** — мотиви навколо осердя або медальйон у центрі й облямівка. [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) [2](<https://uk.wikipedia.org/wiki/%D0%AF%D0%B2%D0%BE%D1%80%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B7%D0%B0%D0%B1%D0%B0%D0%B2%D0%BA%D0%B0>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/yavoriv/motifs/01.json) — **Колко** — У репортажі «Захід» так названо кільце з короткими рисками по краю. [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/yavoriv/motifs/02.json) — **Сонечко** — Радіо Свобода згадує сонечка на іграшках. [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) [3](<https://www.radiosvoboda.org/a/yavoriv-zabavka-tradytsiya-vatykan-shopka/32737184.html>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/yavoriv/motifs/03.json) — **Вербівка** — У розмові з Укрінформом так називають і сам спосіб розпису. [8](<https://www.ukrinform.ua/rubric-regions/3084735-do-avorova-po-zabavki.html>) [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>)
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/yavoriv/motifs/04.json) — Без назви. Коник, ряд мазків. [6](<https://nz.lviv.ua/archiv/2022-3/12.pdf#page=2>) · Яворів, Львівська область, Галичина, перша третина ХХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/yavoriv/motifs/05.json) — Без назви. Візок, двоколірна смуга. [7](<https://nz.lviv.ua/archiv/2022-3/12.pdf#page=5>) · Яворів, Львівська область, Галичина, кінець 1950-х років

### Джерела

1. [Місцеві звичаї та майстри](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>)
2. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%AF%D0%B2%D0%BE%D1%80%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B7%D0%B0%D0%B1%D0%B0%D0%B2%D0%BA%D0%B0>)
3. [Місцеві звичаї та майстри](<https://www.radiosvoboda.org/a/yavoriv-zabavka-tradytsiya-vatykan-shopka/32737184.html>)
4. [Внесення до переліку спадщини, с. 10 (2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=10>)
5. [Мальовані коник і візок, іл. 1–2. Історія школи.](<https://nz.lviv.ua/archiv/2022-3/12.pdf>)
6. [Коник, ряд мазків](<https://nz.lviv.ua/archiv/2022-3/12.pdf#page=2>)
7. [Візок, двоколірна смуга](<https://nz.lviv.ua/archiv/2022-3/12.pdf#page=5>)
8. [Інтерв’ю Укрінформу про розпис вербівкою й барви](<https://www.ukrinform.ua/rubric-regions/3084735-do-avorova-po-zabavki.html>)

<a id="volyn"></a>

## Волинська вишивка

[`volyn`](../src/ManagedCode.Vizerunok/patterns/volyn/pattern.json) · Волинська й Рівненська області, зокрема Кисилин, Гощанщина, Здолбунівщина й Тучин [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>) [3](<https://uk.wikipedia.org/wiki/%D0%92%D0%BE%D0%BB%D0%B8%D0%BD%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%81%D1%82%D1%80%D1%96%D0%B9>) [4](<https://honchar.org.ua/collections/detail/3215>)

**Найдавніше свідчення** — Музей датує вишиту чоловічу сорочку з Кисилина 1865 роком. [4](<https://honchar.org.ua/collections/detail/3215>)

Восьмикутну зірку називають звіздою або вітряком. Наталія Бендюк показує її на жіночій сорочці кінця ХІХ століття з Гощанщини та чоловічому манжеті 1912 року зі Здолбунівщини. [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)

**Техніка** — Сорочки оздоблювали тканням, заволіканням і настилуванням. На зламі ХІХ і ХХ століть поширився хрестик. Чоловічі сорочки часто вишивали гладдю. [3](<https://uk.wikipedia.org/wiki/%D0%92%D0%BE%D0%BB%D0%B8%D0%BD%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%81%D1%82%D1%80%D1%96%D0%B9>) [2](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [4](<https://honchar.org.ua/collections/detail/3215>)

**Ужиток** — Зірками вишивали жіночі сорочки, зокрема манжети. [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)

**Барви** — Переважно червоний, часто з чорним. [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>) [4](<https://honchar.org.ua/collections/detail/3215>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>) [4](<https://honchar.org.ua/collections/detail/3215>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/volyn/motifs/01.json) — **Волинська звізда** — Восьмикутна зірка, яку також називають «вітряк». [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/volyn/motifs/02.json) — **Рожа** — Квітка з вісьмома пелюстками. [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/volyn/motifs/03.json) — **Ромб** — Ромб, окремий або в рядах. [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/volyn/motifs/04.json) — **Волинська звізда** — Восьмикутна зірка, яку також називають «вітряк». [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/volyn/motifs/05.json) — Без назви. Чоловіча сорочка, червона фігура на пазусі. [4](<https://honchar.org.ua/collections/detail/3215>) · Кисилин, Володимирський район, Волинська область, Волинь, 1865 р.

### Джерела

1. [Зірка на сорочці з Гощанщини та манжеті 1912 року](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)
2. [Місцеві звичаї та майстри](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>)
3. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%92%D0%BE%D0%BB%D0%B8%D0%BD%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%81%D1%82%D1%80%D1%96%D0%B9>)
4. [Чоловіча сорочка, червона фігура на пазусі](<https://honchar.org.ua/collections/detail/3215>)

<a id="borshchiv"></a>

## Борщівська вишивка

[`borshchiv`](../src/ManagedCode.Vizerunok/patterns/borshchiv/pattern.json) · Борщівщина, Тернопільська область [7](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=7>) [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>) [1](<https://uk.wikipedia.org/wiki/%D0%91%D0%BE%D1%80%D1%89%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) [2](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>)

**Найдавніше свідчення** — За повідомленням Радіо Свобода, у Борщівському музеї є сорочка кінця ХІХ століття з Горошової. Каталог Музею Гончара фіксує зразок початку ХХ століття з Ланівців. [3](<https://www.radiosvoboda.org/a/festyval-borshchivska-vyshyvanka/29481976.html>) [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>)

За повідомленням Радіо Свобода, у Борщівському музеї зберігають сорочку з Горошової кінця ХІХ століття. [3](<https://www.radiosvoboda.org/a/festyval-borshchivska-vyshyvanka/29481976.html>)

**Техніка** — У Тернопільському музеї розповідають про густу вишивку вовною й рельєфний шов верхоплут. [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>) [2](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>)

**Ужиток** — Музейники описують рукави, густо вишиті темною вовною. [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>)

**Барви** — На багатьох сорочках переважає чорний. Трапляються вкраплення вишневого, коричневого, синього, фіолетового й жовтого. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>) [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>) [1](<https://uk.wikipedia.org/wiki/%D0%91%D0%BE%D1%80%D1%89%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) [2](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>)

**Наша композиція** — паралельні смуги. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>) [5](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=18>) [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/borshchiv/motifs/01.json) — Без назви. Наше поєднання ромбів контрастних кольорів. [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>) [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/borshchiv/motifs/02.json) — Без назви. У Тернопільському музеї описують різнобарвний рослинний орнамент сорочок із Кривчого. [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/borshchiv/motifs/03.json) — Без назви. Наше поєднання ромбів контрастних кольорів. [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>) [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>)
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/borshchiv/motifs/04.json) — Без назви. Низ рукава чоловічої сорочки, фіолетова фігура. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>) · Ланівці, Чортківський район (колишній Борщівський), Тернопільська область, Поділля, початок ХХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/borshchiv/motifs/05.json) — Без назви. Синя фігура на пазусі чоловічої сорочки. [5](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=18>) · Ланівці, Чортківський район (колишній Борщівський), Тернопільська область, Поділля, початок ХХ ст.

### Джерела

1. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%91%D0%BE%D1%80%D1%89%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>)
2. [Місцеві звичаї та майстри](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>)
3. [Музейна збірка, сорочка з Горошової](<https://www.radiosvoboda.org/a/festyval-borshchivska-vyshyvanka/29481976.html>)
4. [Низ рукава чоловічої сорочки, фіолетова фігура](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>)
5. [Синя фігура на пазусі чоловічої сорочки](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=18>)
6. [Укрінформ про сорочки з Кривчого й чорну вовну за розповідями тернопільських музейників](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>)
7. [Громади Борщівщини, запис 024, с. 7 (2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=7>)

<a id="opishnia"></a>

## Опішнянська кераміка

[`opishnia`](../src/ManagedCode.Vizerunok/patterns/opishnia/pattern.json) · Опішня, Полтавська область [3](<https://honchar.org.ua/collections/detail/2086>) [4](<https://honchar.org.ua/collections/detail/1534>)

**Найдавніше свідчення** — Музейну миску з Опішні датують кінцем дев’ятнадцятого або початком двадцятого століття. [3](<https://honchar.org.ua/collections/detail/2086>)

У музеї зберігаються мальовані миски з Опішні. Завиток відтворено за смугою на мисці КН-15556. [3](<https://honchar.org.ua/collections/detail/2086>) [4](<https://honchar.org.ua/collections/detail/1534>)

**Техніка** — Музей Гончара зазначає, що миски розписано ангобами. [3](<https://honchar.org.ua/collections/detail/2086>) [4](<https://honchar.org.ua/collections/detail/1534>)

**Ужиток** — Кольоровими ангобами розписують миски зсередини. [3](<https://honchar.org.ua/collections/detail/2086>) [4](<https://honchar.org.ua/collections/detail/1534>) [1](<https://uk.wikipedia.org/wiki/%D0%9E%D0%BF%D1%96%D1%88%D0%BD%D1%8F%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [2](<https://en.wikipedia.org/wiki/Opishnia_decorative_ceramics>)

**Барви** — За оглядом у Вікіпедії, жовтий узор наносили на червоно-коричневе, біле або зелене тло. Тут барви підібрано для екрана. [1](<https://uk.wikipedia.org/wiki/%D0%9E%D0%BF%D1%96%D1%88%D0%BD%D1%8F%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [2](<https://en.wikipedia.org/wiki/Opishnia_decorative_ceramics>)

**Наша композиція** — мотиви навколо осердя або медальйон у центрі й облямівка. [3](<https://honchar.org.ua/collections/detail/2086>) [4](<https://honchar.org.ua/collections/detail/1534>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/opishnia/motifs/01.json) — Без назви. Миска, квітка в центрі. [5](<https://honchar.org.ua/collections/detail/2264>) · Опішня, Полтавський район і область, Полтавщина, кінець ХІХ – початок ХХ ст.
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/opishnia/motifs/02.json) — Без назви. Гроно ягід у нашому варіанті рослинного орнаменту, описаного у Вікіпедії. [1](<https://uk.wikipedia.org/wiki/%D0%9E%D0%BF%D1%96%D1%88%D0%BD%D1%8F%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [2](<https://en.wikipedia.org/wiki/Opishnia_decorative_ceramics>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/opishnia/motifs/03.json) — Без назви. У малюнку ми повторюємо колові смуги всередині миски. [3](<https://honchar.org.ua/collections/detail/2086>) [4](<https://honchar.org.ua/collections/detail/1534>)
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/opishnia/motifs/04.json) — Без назви. Миска, петля з листком. [3](<https://honchar.org.ua/collections/detail/2086>) · Опішня, Полтавський район і область, Полтавщина, кінець ХІХ – початок ХХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/opishnia/motifs/05.json) — Без назви. Миска, завиток при смузі. [4](<https://honchar.org.ua/collections/detail/1534>) · Опішня, Полтавський район і область, Полтавщина, початок ХХ ст.

### Джерела

1. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%9E%D0%BF%D1%96%D1%88%D0%BD%D1%8F%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>)
2. [Огляд і термінологія](<https://en.wikipedia.org/wiki/Opishnia_decorative_ceramics>)
3. [Музейну миску з Опішні датують кінцем дев’ятнадцятого або початком двадцятого століття.](<https://honchar.org.ua/collections/detail/2086>)
4. [Миска, завиток при смузі](<https://honchar.org.ua/collections/detail/1534>)
5. [Миска, квітка в центрі](<https://honchar.org.ua/collections/detail/2264>)

<a id="polissia"></a>

## Поліська вишивка

[`polissia`](../src/ManagedCode.Vizerunok/patterns/polissia/pattern.json) · Полісся: північ Рівненської, Волинської, Житомирської та Київської областей (приклад: Сарни, Рівненська область) [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [1](<https://uk.wikipedia.org/wiki/%D0%97%D0%B0%D0%B2%D0%BE%D0%BB%D1%96%D0%BA%D0%B0%D0%BD%D0%BD%D1%8F>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)

**Найдавніше свідчення** — Сорочку з Глинного датують кінцем дев’ятнадцятого століття. [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)

Лічені стібки нагадують тканий узор. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_16415.pdf#page=9>) [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>)

**Техніка** — Вишиваючи заволіканням, майстриня лічить нитки полотна й протягує між ними голку з червоною ниткою. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [1](<https://uk.wikipedia.org/wiki/%D0%97%D0%B0%D0%B2%D0%BE%D0%BB%D1%96%D0%BA%D0%B0%D0%BD%D0%BD%D1%8F>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)

**Ужиток** — Ряди лічених стібків утворюють смуги на сорочках. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [1](<https://uk.wikipedia.org/wiki/%D0%97%D0%B0%D0%B2%D0%BE%D0%BB%D1%96%D0%BA%D0%B0%D0%BD%D0%BD%D1%8F>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)

**Барви** — Червоний на білому, інколи з тонкою чорною або синьою смугою. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [1](<https://uk.wikipedia.org/wiki/%D0%97%D0%B0%D0%B2%D0%BE%D0%BB%D1%96%D0%BA%D0%B0%D0%BD%D0%BD%D1%8F>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_16415.pdf#page=9>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/polissia/motifs/01.json) — Без назви. Ромби, окремі або вписані один в одного. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/polissia/motifs/02.json) — Без назви. Ромби, окремі або вписані один в одного. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/polissia/motifs/03.json) — Без назви. Ромби, окремі або вписані один в одного. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/polissia/motifs/04.json) — Без назви. Ромби, окремі або вписані один в одного. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/polissia/motifs/05.json) — Без назви. Жіноча сорочка, верхня фігура уставки. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_16415.pdf#page=9>) · Кисоричі, Сарненський район, Рівненська область, Західне Полісся, перша половина ХХ ст.

### Джерела

1. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%97%D0%B0%D0%B2%D0%BE%D0%BB%D1%96%D0%BA%D0%B0%D0%BD%D0%BD%D1%8F>)
2. [Історія та приклади](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>)
3. [Сорочку з Глинного датують кінцем дев’ятнадцятого століття.](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)
4. [Жіноча сорочка, верхня фігура уставки](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_16415.pdf#page=9>)

<a id="vytynanka"></a>

## Витинанка

[`vytynanka`](../src/ManagedCode.Vizerunok/patterns/vytynanka/pattern.json) · По всій Україні. У 1920–1930-х роках провідним осередком стало Поділля. [4](<https://esu.com.ua/article-34221>) [1](<https://uk.wikipedia.org/wiki/%D0%92%D0%B8%D1%82%D0%B8%D0%BD%D0%B0%D0%BD%D0%BA%D0%B0>)

**Найдавніше свідчення** — Західноподільські витинанки експонували в Тернополі 1887 року. [3](<https://vocnt.org.ua/statti/vitinanka_kosakivskiy>)

У ХІХ столітті сільські оселі прикрашали витинанками. [4](<https://esu.com.ua/article-34221>) [3](<https://vocnt.org.ua/statti/vitinanka_kosakivskiy>) У 1912 році Шухевич показав витинанки в Коломиї. Національний музей у Львові зберігає зразки з Бучаччини. [5](<https://nz.lviv.ua/archiv/2025-4/9.pdf>) [4](<https://esu.com.ua/article-34221>)

**Техніка** — Папір складають удвоє, вчетверо або ввосьмеро й вирізають ножицями чи ножем, тому після розгортання візерунок виходить симетричним. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)

**Ужиток** — Паперовими витинанками прикрашали стіни, вікна, сволоки та печі. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)

**Барви** — Витинанки бувають одноколірні та з паперу кількох барв. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)

**Наша композиція** — пари обабіч осі. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/vytynanka/motifs/01.json) — **Пташки** — Пташки, окремі або на гілках дерева. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/vytynanka/motifs/02.json) — **Дерево** — Рослина, побудована довкола вертикальної осі, часто з птахами на гілках. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/vytynanka/motifs/03.json) — **Розетка** — Кругла ажурна зірка або квітка. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/vytynanka/motifs/04.json) — **Вазон** — Посудина і стебло вздовж згину. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)
- [05 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/vytynanka/motifs/05.json) — **Стрічка** — У нашій стрічці вздовж краю повторюється один виріз. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)

### Джерела

1. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%92%D0%B8%D1%82%D0%B8%D0%BD%D0%B0%D0%BD%D0%BA%D0%B0>)
2. [Історія й техніка в регіоні](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)
3. [Західноподільські витинанки експонували в Тернополі 1887 року.](<https://vocnt.org.ua/statti/vitinanka_kosakivskiy>)
4. [Хатні витинанки й осередки](<https://esu.com.ua/article-34221>)
5. [Витинанки на виставці 1912 року й у львівських збірках](<https://nz.lviv.ua/archiv/2025-4/9.pdf>)

<a id="chernihiv"></a>

## Чернігівська вишивка

[`chernihiv`](../src/ManagedCode.Vizerunok/patterns/chernihiv/pattern.json) · Чернігівщина, Чернігівська область [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)

**Найдавніше свідчення** — Пискун і Горелько описують дерева на рушниках 18–19 століть. Сорочка з Батурина походить із кінця ХІХ століття. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>) [3](<https://honchar.org.ua/to-learn/sorochka-zhinocha-dodilna-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-u-zirky-kin-i86>)

На сорочках переважав геометричний орнамент. На початку ХХ століття масово поширилися квіткові узори. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>) На рушниках дерева й вазони відомі з 18–19 століть. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)

**Техніка** — Лічильна гладь білою ниткою в поєднанні з вирізуванням: дрібні квадрати обшивають, а полотно всередині вирізають. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)

**Ужиток** — Вирізування утворює ажурні віконця на вишитих сорочках. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)

**Барви** — Найпоширеніше біле по білому; нитка могла мати сірий, голубуватий або коричневий відтінок, а білий також поєднували з червоним. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/chernihiv/motifs/01.json) — **Ромб** — Ромб у багатьох варіантах, найпопулярніша геометрична фігура в цьому краї. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/chernihiv/motifs/02.json) — **Зірка** — Зірка в геометричній смузі. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/chernihiv/motifs/03.json) — **Меандр** — Лінія, що раз у раз повертає під прямим кутом. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/chernihiv/motifs/04.json) — Без назви. Рукав жіночої сорочки, верхня смуга. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_12105.pdf#page=9>) · Смяч, Корюківський район, Чернігівська область, Східне Полісся, початок ХХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/chernihiv/motifs/05.json) — Без назви. Рукав жіночої сорочки, хвиляста смуга. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_12105.pdf#page=9>) · Смяч, Корюківський район, Чернігівська область, Східне Полісся, початок ХХ ст.

### Джерела

1. [Історія й техніка в регіоні](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)
2. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%92%D0%B8%D1%80%D1%96%D0%B7%D1%83%D0%B2%D0%B0%D0%BD%D0%BD%D1%8F>)
3. [Сорочку з Батурина датують кінцем дев’ятнадцятого століття.](<https://honchar.org.ua/to-learn/sorochka-zhinocha-dodilna-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-u-zirky-kin-i86>)
4. [Рукав жіночої сорочки, верхня смуга](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_12105.pdf#page=9>)

<a id="poltava"></a>

## Полтавська вишивка

[`poltava`](../src/ManagedCode.Vizerunok/patterns/poltava/pattern.json) · Полтавщина, зокрема майстерня в Решетилівці [4](<https://honchar.org.ua/collections/detail/3195>) [5](<https://nibu.kyiv.ua/exhibitions/646/>)

**Найдавніше свідчення** — У музейному описі сорочки з Полтавщини першої половини двадцятого століття згадано біль. [4](<https://honchar.org.ua/collections/detail/3195>)

Бібліотека датує відкриття майстерні в Решетилівці 1905 роком. Наведена музейна сорочка представляє ширшу традицію Полтавщини. [5](<https://nibu.kyiv.ua/exhibitions/646/>) [4](<https://honchar.org.ua/collections/detail/3195>) Решетилівську вишивку білим по білому внесли до Національного переліку 2017 року. [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=3>)

**Техніка** — Біла нитка на білому полотні, п’ять-сім технік в одному виробі: лиштва, мережка, вирізування та дрібні «солов’їні вічка». [6](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>) [5](<https://nibu.kyiv.ua/exhibitions/646/>)

**Ужиток** — Рельєфною білою вишивкою оздоблюють білі сорочки й сукні. [6](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>) [5](<https://nibu.kyiv.ua/exhibitions/646/>)

**Барви** — Білим по білому, інколи з невибіленою або попелястою ниткою для контрасту. [6](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>) [5](<https://nibu.kyiv.ua/exhibitions/646/>)

**Наша композиція** — паралельні смуги або пари обабіч осі. [6](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>) [5](<https://nibu.kyiv.ua/exhibitions/646/>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/poltava/motifs/01.json) — **Барвінок** — Стилізований барвінок. [1](<https://uk.wikipedia.org/wiki/%D0%A0%D0%B5%D1%88%D0%B5%D1%82%D0%B8%D0%BB%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) [2](<https://web.archive.org/web/20240913114540/http://pednauki.pnpu.edu.ua/article/download/289406/282963/668010>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/poltava/motifs/02.json) — **Ламане дерево** — Гілка, стебло якої ламається під кутом. [1](<https://uk.wikipedia.org/wiki/%D0%A0%D0%B5%D1%88%D0%B5%D1%82%D0%B8%D0%BB%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) [2](<https://web.archive.org/web/20240913114540/http://pednauki.pnpu.edu.ua/article/download/289406/282963/668010>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/poltava/motifs/03.json) — Без назви. У великій зірці сховалася менша. [1](<https://uk.wikipedia.org/wiki/%D0%A0%D0%B5%D1%88%D0%B5%D1%82%D0%B8%D0%BB%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) [2](<https://web.archive.org/web/20240913114540/http://pednauki.pnpu.edu.ua/article/download/289406/282963/668010>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/poltava/motifs/04.json) — **Ромб** — У нашому ромбі вміщено хрест. [6](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>)
- [05 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/poltava/motifs/05.json) — **Скісний хрест** — Наша версія косого хреста у квадраті. [6](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>)

### Джерела

1. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%A0%D0%B5%D1%88%D0%B5%D1%82%D0%B8%D0%BB%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>)
2. [Історія й техніка в регіоні](<https://web.archive.org/web/20240913114540/http://pednauki.pnpu.edu.ua/article/download/289406/282963/668010>)
3. [Внесення до переліку спадщини, с. 3 (2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=3>)
4. [У музейному описі сорочки з Полтавщини першої половини двадцятого століття згадано біль.](<https://honchar.org.ua/collections/detail/3195>)
5. [Майстерня й техніки білої вишивки](<https://nibu.kyiv.ua/exhibitions/646/>)
6. [Шви й геометричні мотиви](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>)

<a id="bubnivka"></a>

## Бубнівська кераміка

[`bubnivka`](../src/ManagedCode.Vizerunok/patterns/bubnivka/pattern.json) · Бубнівка, Гайсинський район, Вінницька область [3](<https://museum.vinnytsia.ua/exhibitions/2021/from-origin-to-present>) [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>) [2](<https://uk.wikipedia.org/wiki/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>)

**Найдавніше свідчення** — За матеріалами музею, традиція гончарства склалася в середині дев’ятнадцятого століття. [3](<https://museum.vinnytsia.ua/exhibitions/2021/from-origin-to-present>)

Брати Яким і Яків Герасименки прославили бубнівські миски далеко за межами села. [5](<https://esu.com.ua/article-29186>) [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>) У 1935 році вони працювали в Києві. [5](<https://esu.com.ua/article-29186>) [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>)

**Техніка** — За описом Укрінформу, гончар малює кольоровими ангобами з ріжка з пером і протягує лінії по вологому розпису. [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>) [4](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>)

**Ужиток** — Гончарі виводять лінії кольоровим ангобом усередині мисок. [6](<https://honchar.org.ua/collections/detail/2217>) [7](<https://honchar.org.ua/collections/detail/1898>) [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>) [2](<https://uk.wikipedia.org/wiki/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>)

**Барви** — Кремові, зелені й темно-коричневі мазки на червонуватій глині. [4](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [6](<https://honchar.org.ua/collections/detail/2217>) [7](<https://honchar.org.ua/collections/detail/1898>)

**Наша композиція** — мотиви навколо осердя або медальйон у центрі й облямівка. [4](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [6](<https://honchar.org.ua/collections/detail/2217>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/bubnivka/motifs/01.json) — Без назви. Спаська описала квітку з крапок і рисок як кучеряву. [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>) [4](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/bubnivka/motifs/02.json) — **Вилоги** — Квітка у формі ліри, схожа на тюльпан. [4](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/bubnivka/motifs/03.json) — **Косиці** — Сталий елемент розпису. [4](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>)
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/bubnivka/motifs/04.json) — Без назви. Миска, група світлих штрихів. [6](<https://honchar.org.ua/collections/detail/2217>) · Бубнівка, Гайсинський район, Вінницька область, Поділля, початок ХХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/bubnivka/motifs/05.json) — Без назви. Полумисок, зелена хвиля. [7](<https://honchar.org.ua/collections/detail/1898>) · Бубнівка, Гайсинський район, Вінницька область, Поділля, початок ХХ ст.

### Джерела

1. [Місцеві звичаї та майстри](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>)
2. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>)
3. [За матеріалами музею, традиція гончарства склалася в середині дев’ятнадцятого століття.](<https://museum.vinnytsia.ua/exhibitions/2021/from-origin-to-present>)
4. [Елементи розпису й мальований посуд](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>)
5. [Гончарі Бубнівки](<https://esu.com.ua/article-29186>)
6. [Миска, група світлих штрихів](<https://honchar.org.ua/collections/detail/2217>)
7. [Полумисок, зелена хвиля](<https://honchar.org.ua/collections/detail/1898>)

<a id="kylym"></a>

## Полтавські рослинні килими Решетилівки

[`kylym`](../src/ManagedCode.Vizerunok/patterns/kylym/pattern.json) · Решетилівка, Полтавська область [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)

**Найдавніше свідчення** — Харковина наводить полтавський килим ТК-204 із витканою датою 28 березня 1799 року. Атрибуція ТК-159 як решетилівського килима зламу ХІХ і ХХ століть попередня. [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)

У 2018 році традицію ткання решетилівських килимів із рослинними узорами внесли до Національного переліку нематеріальної культурної спадщини. [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=3>) [4](<https://mincult.gov.ua/wp-content/uploads/2026/10/nacz%E3%80%93onalnyy%E3%80%93-perelik-elementiv-nks_compressed.pdf#page=3>)

**Техніка** — Для рослинних узорів із плавними лініями полтавські ткалі використовують гребінкову техніку кругляння. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)

**Ужиток** — Рослинними мотивами заповнюють поле вовняного килима. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)

**Барви** — У полтавських килимах м’які золотаво-жовті, сіро-зелені, ніжно-сині та рожеві тони. Давні барвники були природними: лушпиння цибулі, кошеніль, дубові горішки, кора вільхи. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)

**Наша композиція** — медальйон у центрі й облямівка. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kylym/motifs/01.json) — Без назви. Медальйон розростається сходинками від середини. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kylym/motifs/02.json) — Без назви. Східці складаються у квітку. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kylym/motifs/03.json) — Без назви. Східчасті смуги утворюють ромб. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kylym/motifs/04.json) — **Вазон** — З вазона виростає квітуча рослина. [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>) [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>)
- [05 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kylym/motifs/05.json) — **Гілка** — Гілка з листям обабіч. [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>) [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>)

### Джерела

1. [Історичний і регіональний контекст](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>)
2. [Історія й техніка в регіоні](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)
3. [Внесення до переліку спадщини, с. 3 (2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=3>)
4. [Внесення до переліку спадщини, с. 3 (2026)](<https://mincult.gov.ua/wp-content/uploads/2026/10/nacz%E3%80%93onalnyy%E3%80%93-perelik-elementiv-nks_compressed.pdf#page=3>)
5. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%A0%D0%B5%D1%88%D0%B5%D1%82%D0%B8%D0%BB%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B5_%D0%BA%D0%B8%D0%BB%D0%B8%D0%BC%D0%B0%D1%80%D1%81%D1%82%D0%B2%D0%BE>)

<a id="lemko"></a>

## Лемківська писанка

[`lemko`](../src/ManagedCode.Vizerunok/patterns/lemko/pattern.json) · Історична Лемківщина. Шпилькові зразки походять із Чорнорік та Лукавиці в сучасній Польщі. [3](<https://nz.lviv.ua/archiv/2024-5/24.pdf>) [5](<https://www.pysanka.org.ua/pysanka/p-001.html>) [6](<https://www.pysanka.org.ua/pysanka/p-003.html>)

**Найдавніше свідчення** — Лемківська писанка зі Сторожів Великих 1911 року виконана писачком. Шпилькові зразки з Чорнорік датовано 1913 роком. [4](<https://www.pysanka.org.ua/pysanka/p-021.html>) [5](<https://www.pysanka.org.ua/pysanka/p-001.html>) [3](<https://nz.lviv.ua/archiv/2024-5/24.pdf>)

Музей датує зразки з Чорнорік 1913 роком, а з Лукавиці — 1928-м. [5](<https://www.pysanka.org.ua/pysanka/p-001.html>) [6](<https://www.pysanka.org.ua/pysanka/p-003.html>) [7](<https://www.pysanka.org.ua/pysanka/p-132.html>)

**Техніка** — Перед фарбуванням шпилькою наносять короткі воскові краплі. Так писали також на Бойківщині й Надсянні. [3](<https://nz.lviv.ua/archiv/2024-5/24.pdf>)

**Ужиток** — Шпилькою витягують краплі воску в пелюстки на шкаралупі. [1](<https://www.ukrinform.ua/rubric-regions/2682236-lemkivska-pisanka-prosto-svidko-i-stilno.html>) [2](<https://pysanky.info/Lemko/Pysanky.html>)

**Барви** — На музейних шпилькових писанках 1913–1928 років тло здебільшого цибулясте чи брунатне. Трапляється червоне, фіолетове, гірчичне, зрідка чорне. [3](<https://nz.lviv.ua/archiv/2024-5/24.pdf>) [5](<https://www.pysanka.org.ua/pysanka/p-001.html>) [6](<https://www.pysanka.org.ua/pysanka/p-003.html>)

**Наша композиція** — мотиви навколо осердя. [3](<https://nz.lviv.ua/archiv/2024-5/24.pdf>) [5](<https://www.pysanka.org.ua/pysanka/p-001.html>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/lemko/motifs/01.json) — **Квітка** — Пелюстки з крапель довкола центру. [1](<https://www.ukrinform.ua/rubric-regions/2682236-lemkivska-pisanka-prosto-svidko-i-stilno.html>) [2](<https://pysanky.info/Lemko/Pysanky.html>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/lemko/motifs/02.json) — **Сонце** — Риски, що розходяться від однієї точки в усі боки. [1](<https://www.ukrinform.ua/rubric-regions/2682236-lemkivska-pisanka-prosto-svidko-i-stilno.html>) [2](<https://pysanky.info/Lemko/Pysanky.html>)
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/lemko/motifs/03.json) — Без назви. Писанка, хрест. [5](<https://www.pysanka.org.ua/pysanka/p-001.html>) · Чорноріки, повіт Кросно, Підкарпатське воєводство, Польща, Лемківщина, 1913 р.
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/lemko/motifs/04.json) — Без назви. Писанка, радіальні штрихи. [6](<https://www.pysanka.org.ua/pysanka/p-003.html>) · Лукавиця, повіт Ліско, Підкарпатське воєводство, Польща, Лемківщина, 1928 р.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/lemko/motifs/05.json) — Без назви. Писанка, верхня розетка. [7](<https://www.pysanka.org.ua/pysanka/p-132.html>) · Чорноріки, повіт Кросно, Підкарпатське воєводство, Польща, Лемківщина, 1913 р.

### Джерела

1. [Місцеві звичаї та майстри](<https://www.ukrinform.ua/rubric-regions/2682236-lemkivska-pisanka-prosto-svidko-i-stilno.html>)
2. [Місцеві звичаї й термінологія](<https://pysanky.info/Lemko/Pysanky.html>)
3. [Шпилькові писанки та кольори тла, сторінки 11 і 18 у файлі](<https://nz.lviv.ua/archiv/2024-5/24.pdf>)
4. [Робота писачком 1911 року](<https://www.pysanka.org.ua/pysanka/p-021.html>)
5. [Писанка, хрест](<https://www.pysanka.org.ua/pysanka/p-001.html>)
6. [Писанка, радіальні штрихи](<https://www.pysanka.org.ua/pysanka/p-003.html>)
7. [Писанка, верхня розетка](<https://www.pysanka.org.ua/pysanka/p-132.html>)
8. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%9B%D0%B5%D0%BC%D0%BA%D1%96%D0%B2%D1%89%D0%B8%D0%BD%D0%B0>)

<a id="horodok"></a>

## Городоцький стіб

[`horodok`](../src/ManagedCode.Vizerunok/patterns/horodok/pattern.json) · Городок, Львівська область [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)

**Найдавніше свідчення** — На світлинах з виставки 1887 року видно ряди місячиків. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)

Ряди «місячиків» видно на сорочках на світлинах із тернопільської виставки 1887 року. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>) Згодом цю вишивку витіснив простіший хрестик. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>) У 2024 році Городоцький шов внесли до Національного переліку як відроджену після перерви традицію. [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=33>)

**Техніка** — Це не один шов, а сталий набір: ланцюжковий і петельний шви утворюють ажурні «драбинки», а густа гладь робить рельєфні фігури між ними. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)

**Ужиток** — Сорочки прикрашають рядами вишитих місячиків. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)

**Барви** — Переважно червоний, із білими лініями та невеликою кількістю чорного або синього. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)

**Наша композиція** — паралельні смуги. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/horodok/motifs/01.json) — **Місячики** — Круглі рельєфні розетки, вишиті дуже густо. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/horodok/motifs/02.json) — **Половинкові місячики** — Половинки таких самих розеток уздовж кривульки. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/horodok/motifs/03.json) — **Місячики** — Круглі рельєфні розетки, вишиті дуже густо. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/horodok/motifs/04.json) — **Кривулька** — Хвиляста або ламана лінія, яку ще називають «вужиком». [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/horodok/motifs/05.json) — Без назви. Уставка жіночої сорочки, мала квітка при хвилястій гілці. [4](<https://nz.lviv.ua/archiv/2020-4/6.pdf#page=6>) · Городок, Львівська область, Галичина, ХІХ ст.

### Джерела

1. [Історія й техніка в регіоні](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)
2. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%93%D0%BE%D1%80%D0%BE%D0%B4%D0%BE%D1%86%D1%8C%D0%BA%D0%B8%D0%B9_%D1%88%D0%BE%D0%B2>)
3. [Внесення до переліку спадщини, с. 33 (2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=33>)
4. [Уставка жіночої сорочки, мала квітка при хвилястій гілці](<https://nz.lviv.ua/archiv/2020-4/6.pdf#page=6>)

<a id="lizhnyk"></a>

## Ліжник

[`lizhnyk`](../src/ManagedCode.Vizerunok/patterns/lizhnyk/pattern.json) · Яворів, Косівський район, Івано-Франківська область (Гуцульщина) [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)

**Найдавніше свідчення** — В Яворові візерунчасті ліжники почали ткати наприкінці ХІХ — на початку ХХ століття. Давніші мали смуги. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>)

В Яворові візерунчасті ліжники почали ткати наприкінці ХІХ — на початку ХХ століття. Давніші мали смуги. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) За кілька годин валяння у проточній воді вовна ущільнюється, а ліжник меншає. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [3](<https://www.ukrinform.ua/rubric-regions/3163608-guculski-lizniki-aki-pasuut-do-zimovih-svat.html>)

**Техніка** — Грубу овечу пряжу тчуть на ручному верстаті, а потім ліжник годинами збиває вода, що падає в дерев’яне «валило», доки він не стане щільним і пухнастим. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)

**Ужиток** — Зі смуг вовни ткали товстий ліжник, який міг входити до посагу. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)

**Барви** — Природні кольори вовни: білий, сірий, коричневий і чорний; у візерунчастих ліжниках додають яскраві фарбовані нитки. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/lizhnyk/motifs/01.json) — **Кривулі** — Широкі зигзагоподібні смуги кількох кольорів. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/lizhnyk/motifs/02.json) — **Кривулі** — Широкі зигзагоподібні смуги кількох кольорів. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/lizhnyk/motifs/03.json) — **Кривулі** — Широкі зигзагоподібні смуги кількох кольорів. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/lizhnyk/motifs/04.json) — Без назви. Дві барви чергуються в широких зигзагоподібних смугах. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)
- [05 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/lizhnyk/motifs/05.json) — **Вічка** — Ромби вкладено один в один. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>)

### Джерела

1. [Історія й техніка в регіоні](<https://nz.lviv.ua/archiv/2018-5/6.pdf>)
2. [Огляд і термінологія](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)
3. [Місцеві звичаї та майстри](<https://www.ukrinform.ua/rubric-regions/3163608-guculski-lizniki-aki-pasuut-do-zimovih-svat.html>)

<a id="ikanycha"></a>

## Писанка «Іканича»

[`ikanycha`](../src/ManagedCode.Vizerunok/patterns/ikanycha/pattern.json) · Грецькі села довкола Маріуполя, зокрема Малий Янісоль, Чердакли й Богатир, Донецька область [1](<https://honchar.org.ua/exhibitions/ikanycha-mariupolska-pysanka-i515>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>)

**Найдавніше свідчення** — Музей Гончара відносить традицію до кінця ХІХ століття. Музейниця повідомляє про збір 1904 року. Збережені замальовки датовано 1928 роком. [1](<https://honchar.org.ua/exhibitions/ikanycha-mariupolska-pysanka-i515>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>)

За розповіддю музейниці Укрінформу, 1904 року для Маріупольської гімназії зібрали майже 500 писанок. У 1928 році музейники замалювали узори на картках. [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) Після втрати маріупольської збірки 2022 року Зоя Сташук за оцифрованими картками відтворила понад сто писанок. Ці малюнки виконано безпосередньо за картками. [1](<https://honchar.org.ua/exhibitions/ikanycha-mariupolska-pysanka-i515>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>)

**Техніка** — Воском закривають лінії, які мають залишитися білими. Яйце занурюють у щораз темнішу фарбу. [1](<https://honchar.org.ua/exhibitions/ikanycha-mariupolska-pysanka-i515>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>)

**Ужиток** — Рослинні форми повторюються довкола яйця. Для цих фрагментів на світлинах не вказано окремих сіл. [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>)

**Барви** — На картках світлі контури, червоний і жовтий на темному тлі. [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>)

**Наша композиція** — паралельні смуги або мотиви навколо осердя. [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/ikanycha/motifs/01.json) — Без назви. Замальовка писанки, верхня квітка ліворуч. [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) · Грецькі поселення Надазов’я, Донеччина, окреме село не визначено, 1928, картка
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/ikanycha/motifs/02.json) — Без назви. Замальовка писанки, верхній пагін. [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) · Грецькі поселення Надазов’я, Донеччина, окреме село не визначено, 1928, картка
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/ikanycha/motifs/03.json) — Без назви. Замальовка писанки, дзеркальна пара. [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) · Грецькі поселення Надазов’я, Донеччина, окреме село не визначено, 1928, картка
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/ikanycha/motifs/04.json) — Без назви. Зустрічні листки, друга картка ліворуч. [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) · Грецькі поселення Надазов’я, Донеччина, окреме село не визначено, 1928, картка
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/ikanycha/motifs/05.json) — Без назви. Ромб між зустрічними квітами на четвертій картці. [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) · Грецькі поселення Надазов’я, Донеччина, окреме село не визначено, 1928, картка

### Джерела

1. [Предмети та їх оздоблення](<https://honchar.org.ua/exhibitions/ikanycha-mariupolska-pysanka-i515>)
2. [Місцеві звичаї та майстри](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>)
3. [Фото картки із замальовкою 1928 року](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>)
4. [Фото картки із замальовкою 1928 року](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>)
5. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B8%D1%81%D0%B0%D0%BD%D0%BA%D0%B0>)

<a id="kryvulka"></a>

## Лемківська кривулька

[`kryvulka`](../src/ManagedCode.Vizerunok/patterns/kryvulka/pattern.json) · Східна Лемківщина, околиці Команчі, нині Польща. Зразки зберігає музей у Монастириськах на Тернопільщині. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [2](<https://lemkovillage.org.ua/>) [3](<https://mincult.gov.ua/wp-content/uploads/2026/10/nacz%E3%80%93onalnyy%E3%80%93-perelik-elementiv-nks_compressed.pdf#page=27>)

**Найдавніше свідчення** — На зламі дев’ятнадцятого й двадцятого століть у кривульках кінський волос почали замінювати лляною ниткою. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>)

Після депортації кривульки продовжували плести в лемківських громадах Тернопільщини й Львівщини. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>) Кривульку внесли до Національного переліку 5 січня 2026 року за номером 119. [3](<https://mincult.gov.ua/wp-content/uploads/2026/10/nacz%E3%80%93onalnyy%E3%80%93-perelik-elementiv-nks_compressed.pdf#page=27>)

**Техніка** — Дрібний бісер виплітають у широку заокруглену сітку з вузькою смужкою біля шиї й оздобленим нижнім краєм. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)

**Ужиток** — Жінки носили заокруглений бісерний комір на шиї. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)

**Барви** — Серед різнобарвного бісеру вирізняється червоний. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)

**Наша композиція** — паралельні смуги. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kryvulka/motifs/01.json) — Без назви. Бісер іншого кольору окреслює ромби. [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kryvulka/motifs/02.json) — Без назви. Поміж намистинами в’ється ламана лінія. [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kryvulka/motifs/03.json) — Без назви. Ряди бісерин сходяться в трикутники. [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kryvulka/motifs/04.json) — Без назви. Петельки або торочки з бісеру завершують нижній край. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)
- [05 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kryvulka/motifs/05.json) — Без назви. Контрастні цятки увиразнюють ряди ромбів. [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)

### Джерела

1. [Місцеві звичаї й термінологія](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)
2. [Предмети та їх оздоблення](<https://lemkovillage.org.ua/>)
3. [Внесення до переліку спадщини, с. 27 (2026)](<https://mincult.gov.ua/wp-content/uploads/2026/10/nacz%E3%80%93onalnyy%E3%80%93-perelik-elementiv-nks_compressed.pdf#page=27>)
4. [На зламі дев’ятнадцятого й двадцятого століть у кривульках кінський волос почали замінювати лляною ниткою.](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>)
5. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D2%90%D0%B5%D1%80%D0%B4%D0%B0%D0%BD>)

<a id="rizba"></a>

## Гуцульське різьблення

[`rizba`](../src/ManagedCode.Vizerunok/patterns/rizba/pattern.json) · Гуцульщина. З Яворова Косівського району походить родина різьбярів Шкрібляків. [4](<https://kolomyya.org/museum/wood.htm>) [2](<https://www.kmu.gov.ua/news/vidteper-tradytsiia-hutsulskoho-khudozhnoho-derevorizblennia-sered-natsionalnoho-pereliku-elementiv-nematerialnoi-kulturnoi-spadshchyny-ukrainy>)

**Найдавніше свідчення** — Музей описує різьблені дерев’яні речі з Косівщини 18 століття. [4](<https://kolomyya.org/museum/wood.htm>) [3](<https://nz.lviv.ua/archiv/2018-5/13.pdf>)

Щоб розмітити ружу, різьбяр креслить циркулем коло й ділить його на п’ять, шість або вісім частин. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)

**Техніка** — Майстри вирізають трикутні заглибини, а проміжки між ними заповнюють густими паралельними штрихами. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)

**Ужиток** — Геометричні орнаменти вирізьблюють на дерев’яному начинні. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)

**Барви** — Для інкрустації поєднують деревину різних кольорів. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>) [4](<https://kolomyya.org/museum/wood.htm>)

**Наша композиція** — мотиви навколо осердя. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>) [3](<https://nz.lviv.ua/archiv/2018-5/13.pdf>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/rizba/motifs/01.json) — **Ільчасте письмо** — Короткі паралельні штрихи лягають уздовж грані кожного зубця. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/rizba/motifs/02.json) — **Ружа** — Коло поділене на п’ять, шість або вісім променів-листків. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/rizba/motifs/03.json) — **Драбинки** — Короткі щаблі з’єднують пари довгих ліній. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/rizba/motifs/04.json) — **Кружечки** — Круглі вставки з деревини іншого кольору. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)
- [05 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/rizba/motifs/05.json) — **Зубці** — Ряд трикутників. З кружечками на вершинах це зубці з головками. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)

### Джерела

1. [Історія й техніка в регіоні](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)
2. [Місцеві звичаї та майстри](<https://www.kmu.gov.ua/news/vidteper-tradytsiia-hutsulskoho-khudozhnoho-derevorizblennia-sered-natsionalnoho-pereliku-elementiv-nematerialnoi-kulturnoi-spadshchyny-ukrainy>)
3. [Різьблення першої половини ХІХ століття](<https://nz.lviv.ua/archiv/2018-5/13.pdf>)
4. [Різьблені речі з Косівщини](<https://kolomyya.org/museum/wood.htm>)
5. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%A8%D0%BA%D1%80%D1%96%D0%B1%D0%BB%D1%8F%D0%BA%D0%B8>)

<a id="mosiazh"></a>

## Гуцульське мосяжництво

[`mosiazh`](../src/ManagedCode.Vizerunok/patterns/mosiazh/pattern.json) · Гуцульщина, зокрема Річка й Брустури на Косівщині, Верховина та Красноїлля [3](<https://esu.com.ua/article-69400>) [2](<https://zaxid.net/traditsiyu_mosyazhnitstva_gutsulshhini_vnesli_do_nematerialnoyi_kulturnoyi_spadshhini_n1613629>)

**Найдавніше свідчення** — У дослідженні гуцульського металіцтва першої половини дев’ятнадцятого століття описано зґарди. [4](<https://lib-repo.pnu.edu.ua/bitstream/123456789/15520/1/%E2%84%965%20%D0%AE%D1%81%D0%B8%D0%BF%D1%87%D1%83%D0%BA%20%D0%9D%D0%B0%D1%80%D0%BE%D0%B4%D0%BE%D0%B7%D0%BD%D0%B0%D0%B2%D1%87%D1%96%20%D0%B7%D0%BE%D1%88%D0%B8%D1%82%D0%B8.pdf#page=6>)

Застібки гуцульських нашийних прикрас часом сягають семи сантиметрів у діаметрі. [1](<https://ntp.kolomyya.org/museum/publications/05.htm>)

**Техніка** — Дві пластини застібки оздоблюють карбуванням або ажурним прорізуванням. [1](<https://ntp.kolomyya.org/museum/publications/05.htm>) [3](<https://esu.com.ua/article-69400>)

**Ужиток** — Карбовані узори прикрашають дві половини застібки намиста. [1](<https://ntp.kolomyya.org/museum/publications/05.htm>) [3](<https://esu.com.ua/article-69400>)

**Барви** — Латунь, або мосяж, згодом також нейзильбер. [3](<https://esu.com.ua/article-69400>)

**Наша композиція** — мотиви навколо осердя. [1](<https://ntp.kolomyya.org/museum/publications/05.htm>) [3](<https://esu.com.ua/article-69400>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/mosiazh/motifs/01.json) — **Кривулька** — На нашому малюнку тонка ламана лінія огинає промені. [2](<https://zaxid.net/traditsiyu_mosyazhnitstva_gutsulshhini_vnesli_do_nematerialnoyi_kulturnoyi_spadshhini_n1613629>) [3](<https://esu.com.ua/article-69400>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/mosiazh/motifs/02.json) — **Сонце** — Колесо із чотирма, шістьма або вісьмома спицями. [1](<https://ntp.kolomyya.org/museum/publications/05.htm>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/mosiazh/motifs/03.json) — **Ружа** — Музей описує шестипроменеву розетку. У нашому варіанті вісім променів. [1](<https://ntp.kolomyya.org/museum/publications/05.htm>) [2](<https://zaxid.net/traditsiyu_mosyazhnitstva_gutsulshhini_vnesli_do_nematerialnoyi_kulturnoyi_spadshhini_n1613629>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/mosiazh/motifs/04.json) — **Грабельки** — На нашому малюнку над поперечиною стирчать три короткі зубці. [2](<https://zaxid.net/traditsiyu_mosyazhnitstva_gutsulshhini_vnesli_do_nematerialnoyi_kulturnoyi_spadshhini_n1613629>) [3](<https://esu.com.ua/article-69400>)
- [05 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/mosiazh/motifs/05.json) — **Очкате** — На нашому малюнку кожну опуклу цятку обведено кільцем. [2](<https://zaxid.net/traditsiyu_mosyazhnitstva_gutsulshhini_vnesli_do_nematerialnoyi_kulturnoyi_spadshhini_n1613629>) [3](<https://esu.com.ua/article-69400>)

### Джерела

1. [Предмети та їх оздоблення](<https://ntp.kolomyya.org/museum/publications/05.htm>)
2. [Місцеві звичаї та майстри](<https://zaxid.net/traditsiyu_mosyazhnitstva_gutsulshhini_vnesli_do_nematerialnoyi_kulturnoyi_spadshhini_n1613629>)
3. [Історія й техніка в регіоні](<https://esu.com.ua/article-69400>)
4. [У дослідженні гуцульського металіцтва першої половини дев’ятнадцятого століття описано зґарди.](<https://lib-repo.pnu.edu.ua/bitstream/123456789/15520/1/%E2%84%965%20%D0%AE%D1%81%D0%B8%D0%BF%D1%87%D1%83%D0%BA%20%D0%9D%D0%B0%D1%80%D0%BE%D0%B4%D0%BE%D0%B7%D0%BD%D0%B0%D0%B2%D1%87%D1%96%20%D0%B7%D0%BE%D1%88%D0%B8%D1%82%D0%B8.pdf#page=6>)
5. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%9C%D0%BE%D1%81%D1%8F%D0%B6%D0%BD%D0%B8%D1%86%D1%82%D0%B2%D0%BE>)

<a id="plakhta"></a>

## Плахти Чернігівщини

[`plakhta`](../src/ManagedCode.Vizerunok/patterns/plakhta/pattern.json) · Чернігівщина, Лівобережна Україна [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)

**Найдавніше свідчення** — Чернігівський історичний музей зберігає плахту кінця 18 століття зі збірки Тарновського, И-122. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)

Найдавніша плахта в чернігівській збірці походить з кінця 18 століття. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>) Плахти носили по всій Чернігівщині. У ХХ столітті артіль у Дігтярях ткала їх для хорів і танцювальних колективів. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>) [2](<https://www.museum-ukraine.info/?p=11557>)

**Техніка** — Кольорові смуги основи й піткання перетинаються, утворюючи клітинки. У кожній виткано дрібний геометричний узор. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)

**Ужиток** — На поясному вбранні, плахті, ткалі заповнюють клітинки узорами. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)

**Барви** — На плахті И-122 на синьому тлі видно білу бавовну, гірчичний шовк і червону вовну. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)

**Наша композиція** — повтор на всій площині. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/plakhta/motifs/01.json) — **Розетка** — Квітка вміщується в одній клітинці. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/plakhta/motifs/02.json) — **Чотиричастинний ромб** — Чотири малі ромби складаються у великий. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/plakhta/motifs/03.json) — **Зірка** — Посеред зірки з вісьмома довгими променями видно дрібний ромб. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/plakhta/motifs/04.json) — **Картки** — Тонкі смужки ділять полотно на квадрати. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/plakhta/motifs/05.json) — Без назви. Повна плахта, чотири групи білих ниток. [3](<https://honchar.org.ua/collections/detail/2812>) · Макишин, Чернігівський район і область, Східне Полісся, кінець ХІХ ст.

### Джерела

1. [Предмети та їх оздоблення](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)
2. [Місцеві звичаї та майстри](<https://www.museum-ukraine.info/?p=11557>)
3. [Повна плахта, чотири групи білих ниток](<https://honchar.org.ua/collections/detail/2812>)
4. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%9F%D0%BB%D0%B0%D1%85%D1%82%D0%B0>)

<a id="kots"></a>

## Харківське коцарство

[`kots`](../src/ManagedCode.Vizerunok/patterns/kots/pattern.json) · Харків, Валки й Ков’яги на Харківщині [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>) [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=29>)

**Найдавніше свідчення** — Харківський музей простежує промисел від 18 століття. Павлюк наводить зображення збережених коців ХІХ століття. [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>) [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>)

До 1902 року промисел занепав. У музеї збереглися три коци. Як розповіли в інтерв’ю «Накипіло», на коці-попоні частину узору утворюють ділянки без ворсу. [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>) [2](<https://radio.nakypilo.ua/vidnovyty-zabute-tradyczijne-harkivske-koczarstvo/>) [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>) За цими зразками ремесло відновлюють. До Національного переліку внесли практику його охорони. [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=29>) [2](<https://radio.nakypilo.ua/vidnovyty-zabute-tradyczijne-harkivske-koczarstvo/>)

**Техніка** — Коцарі в’яжуть довгий вовняний ворс рядами, а між ними залишають смуги гладкого ткання. [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)

**Ужиток** — На кінській попоні ділянки з ворсом і без нього утворюють узор. [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>) [2](<https://radio.nakypilo.ua/vidnovyty-zabute-tradyczijne-harkivske-koczarstvo/>)

**Барви** — Музей описує синю, червону, білу й зелену вовну. [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)

**Наша композиція** — повтор на всій площині. [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>) [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kots/motifs/01.json) — **Ромбова сітка** — Наш варіант сітки з ромбів. [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>) [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kots/motifs/02.json) — **Ромб** — У великому ромбі видно менший. [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kots/motifs/03.json) — **Кайма** — Наша кайма повторює ромбічну сітку. [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>) [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kots/motifs/04.json) — Без назви. Коло за описом Бабенка в переказі видання «Накипіло». [2](<https://radio.nakypilo.ua/vidnovyty-zabute-tradyczijne-harkivske-koczarstvo/>) [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>)
- [05 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/kots/motifs/05.json) — Без назви. Півкола за описом Бабенка в переказі видання «Накипіло». [2](<https://radio.nakypilo.ua/vidnovyty-zabute-tradyczijne-harkivske-koczarstvo/>) [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>)

### Джерела

1. [Предмети та їх оздоблення](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)
2. [Місцеві звичаї та майстри](<https://radio.nakypilo.ua/vidnovyty-zabute-tradyczijne-harkivske-koczarstvo/>)
3. [Внесення до переліку спадщини, с. 29 (2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=29>)
4. [Історичні коци, ілюстрації на сторінках 5–7 у файлі](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>)
5. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%86>)

<a id="bereg"></a>

## Березьке ткацтво і вишивка хрестиком

[`bereg`](../src/ManagedCode.Vizerunok/patterns/bereg/pattern.json) · Угорські громади історичного комітату Берег на Закарпатті. Великі Береги — сучасний осередок навчання. [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>)

**Найдавніше свідчення** — Музей Полоні в Берегові зберігає два вишиті чоловічі фартухи початку ХХ століття з Великої Доброні. Поширення червоного з чорним у березькій вишивці музей датує ХІХ–ХХ століттями. [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)

За описом крайового товариства, до 1930-х років на рушниках і скатертинах вишивали червоним із синім або чорним. Шкільний музей у Великих Берегах відкрився 1992 року. [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>)

**Техніка** — Перебірні узори тчуть смугами. Деякі з тих самих рослинних мотивів вишивають хрестиком. [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)

**Ужиток** — На полотні виткують смуги рослинних мотивів. [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)

**Барви** — За даними музею, найдавніше поєднання — червоний із синім. У ХІХ–ХХ століттях поширилося поєднання червоного з чорним. [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)

**Наша композиція** — пари обабіч осі або паралельні смуги. [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>) [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/bereg/motifs/01.json) — **Тюльпан** — Над двома листками здіймаються три східчасті пелюстки. [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/bereg/motifs/02.json) — **Гвоздика** — Широка квітка має зубчастий край. [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/bereg/motifs/03.json) — **Жолудь** — З-під широкої шапочки визирає загострений жолудь. [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/bereg/motifs/04.json) — **Дубовий листок** — Лопаті листка розходяться попарно. [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)
- [05 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/bereg/motifs/05.json) — **Гранат** — Над округлим плодом височіє коронка. [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)

### Джерела

1. [Предмети та їх оздоблення](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)
2. [Історія й техніка в регіоні](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>)
3. [Місцеві звичаї й термінологія](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>)
4. [Для додаткового читання](<https://en.wikipedia.org/wiki/Bereg_cross_stitch>)

<a id="vybiika"></a>

## Вибійка

[`vybiika`](../src/ManagedCode.Vizerunok/patterns/vybiika/pattern.json) · Бойківщина й Підгір’я, Старосамбірщина, Самбір і Дрогобич, Львівська область [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

**Найдавніше свідчення** — Болюк описує вибійчані дошки кінця ХІХ століття з Галівки. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

Іван Франко записав назви узорів 1904 року. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>) Музейна збірка також засвідчує вибійчані спідниці на початку ХХ століття. [3](<https://www.ifkm.if.ua/page237.html>)

**Техніка** — Різьбленою дошкою на полотно наносять повторюваний узор. Назви мотивів походять із заходу України. Для порівняння наводимо й чернігівську збірку. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

**Ужиток** — Для оздоблення тканини на одяг багато разів відтискають різьблену дошку. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

**Барви** — Темно-синя чи чорна фарба на полотні, іноді обидві. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

**Наша композиція** — повтор на всій площині. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

### Мотиви

- [01 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/vybiika/motifs/01.json) — **Барвінканя** — Вісім пелюсток оточують серединку. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)
- [02 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/vybiika/motifs/02.json) — **Дзябканя** — Великі й малі цятки лягають рядами. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)
- [03 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/vybiika/motifs/03.json) — **Дуганистий** — Тонкі смужки біжать уздовж товстих ліній. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)
- [04 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/vybiika/motifs/04.json) — **Устріканя** — Дрібні ромби шикуються у вузькі смужки. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)
- [05 · інтерпретація](../src/ManagedCode.Vizerunok/patterns/vybiika/motifs/05.json) — **Галузаня** — Листки тягнуться вздовж вигнутої гілочки. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

### Джерела

1. [Історія й техніка в регіоні](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)
2. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%92%D0%B8%D0%B1%D1%96%D0%B9%D0%BA%D0%B0_%D1%82%D0%BA%D0%B0%D0%BD%D0%B8%D0%BD%D0%B8>)
3. [Музей описує вибійчані спідниці початку двадцятого століття.](<https://www.ifkm.if.ua/page237.html>)

<a id="hirsivka"></a>

## Шовкові пішкірі болгар Надазов’я

[`hirsivka`](../src/ManagedCode.Vizerunok/patterns/hirsivka/pattern.json) · Гірсівка, Запорізька область, місце придбання рушників [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) [3](<https://insula.in.ua/wp-content/uploads/2019/08/%D0%97%D0%B0%D0%BF%D0%BE%D0%B2%D1%96%D0%B4%D0%BD%D0%B0-%D0%A5%D0%BE%D1%80%D1%82%D0%B8%D1%86%D1%8F.-2018..pdf11.pdf#page=180>)

**Найдавніше свідчення** — О. Чайка датує чотири шовкові пішкірі кінцем ХІХ — початком ХХ століття. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)

У червні 1981 року обласний музей придбав у Гірсівці чотири рушники. Де саме їх виткали, невідомо. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)

**Техніка** — Домотканий шовк оздоблювали мережкою, вишивкою і плетеним мереживом. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)

**Ужиток** — У болгарських оселях рушниками оздоблювали стіни й вікна. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)

**Барви** — На Етн-460 шовк кремовий зі світло-коричневими кінцями, на Етн-461 білий із жовтим. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)

**Наша композиція** — паралельні смуги або медальйон у центрі й облямівка. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/hirsivka/motifs/01.json) — Без назви. Дракон посередині рушника. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) · Гірсівка, місце придбання, Кінець ХІХ — початок ХХ століття
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/hirsivka/motifs/02.json) — Без назви. Складене крило ліворуч від шиї. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) · Гірсівка, місце придбання, Кінець ХІХ — початок ХХ століття
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/hirsivka/motifs/03.json) — Без назви. Перетин жовтих смуг над драконом. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) · Гірсівка, місце придбання, Кінець ХІХ — початок ХХ століття
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/hirsivka/motifs/04.json) — Без назви. Темний східчастий кут на правому рушнику. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) · Гірсівка, місце придбання, Кінець ХІХ — початок ХХ століття
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/hirsivka/motifs/05.json) — Без назви. Дрібна кутова фігура скраю ліворуч. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) · Гірсівка, місце придбання, Кінець ХІХ — початок ХХ століття

### Джерела

1. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%A0%D1%83%D1%88%D0%BD%D0%B8%D0%BA>)
2. [Музейний вісник 19, с. 18–20, іл. 1. Пішкірі Етн-459–462.](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)
3. [Інший текстиль болгарської громади, фартух Тш-590](<https://insula.in.ua/wp-content/uploads/2019/08/%D0%97%D0%B0%D0%BF%D0%BE%D0%B2%D1%96%D0%B4%D0%BD%D0%B0-%D0%A5%D0%BE%D1%80%D1%82%D0%B8%D1%86%D1%8F.-2018..pdf11.pdf#page=180>)

<a id="holovanivsk"></a>

## Птахи на сорочці з Голованівського району

[`holovanivsk`](../src/ManagedCode.Vizerunok/patterns/holovanivsk/pattern.json) · Голованівський район, Кіровоградська область, село невідоме [2](<https://honchar.org.ua/collections/detail/3603>)

**Найдавніше свідчення** — Музей датує сорочку КН-21619 першою половиною ХХ століття. [2](<https://honchar.org.ua/collections/detail/3603>)

У музеї визначили район виготовлення сорочки. Село та ім’я майстрині невідомі. [2](<https://honchar.org.ua/collections/detail/3603>)

**Техніка** — В описі названо хрестик, верхоплут і вишивку по рясах. [2](<https://honchar.org.ua/collections/detail/3603>)

**Ужиток** — На плечах вишито пари птахів, на комірі — дрібні квітки. [2](<https://honchar.org.ua/collections/detail/3603>)

**Барви** — Червоні квіти й темні обриси на світлому полотні. [2](<https://honchar.org.ua/collections/detail/3603>) [3](<https://babayelka.kr.ua/news/82-traditsiini-vishiti-sorochki-kirovohradschini-istoriia-ta-elementi>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [2](<https://honchar.org.ua/collections/detail/3603>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/holovanivsk/motifs/01.json) — Без назви. Птах, обернений праворуч. [2](<https://honchar.org.ua/collections/detail/3603>) · Голованівський район, Кіровоградська область, село невідоме, Перша половина ХХ століття
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/holovanivsk/motifs/02.json) — Без назви. Червоне крило в темному обрамленні. [2](<https://honchar.org.ua/collections/detail/3603>) · Голованівський район, Кіровоградська область, село невідоме, Перша половина ХХ століття
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/holovanivsk/motifs/03.json) — Без назви. Похилі пера хвоста. [2](<https://honchar.org.ua/collections/detail/3603>) · Голованівський район, Кіровоградська область, село невідоме, Перша половина ХХ століття
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/holovanivsk/motifs/04.json) — Без назви. Квітка між двома листками. [2](<https://honchar.org.ua/collections/detail/3603>) · Голованівський район, Кіровоградська область, село невідоме, Перша половина ХХ століття
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/holovanivsk/motifs/05.json) — Без назви. Брунька між птахами. [2](<https://honchar.org.ua/collections/detail/3603>) · Голованівський район, Кіровоградська область, село невідоме, Перша половина ХХ століття

### Джерела

1. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%A3%D0%BA%D1%80%D0%B0%D1%97%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>)
2. [Місце створення, шви, комір і плечі](<https://honchar.org.ua/collections/detail/3603>)
3. [Польовий огляд вишивки червоним і чорним на Кіровоградщині](<https://babayelka.kr.ua/news/82-traditsiini-vishiti-sorochki-kirovohradschini-istoriia-ta-elementi>)

<a id="hutsul-pysanka"></a>

## Гуцульські писанки Косівщини

[`hutsul-pysanka`](../src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/pattern.json) · Москалівка й Пістинь, колишній Косівський повіт, Івано-Франківська область [2](<https://www.pysanka.org.ua/pysanka/p-238.html>) [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) [4](<https://www.pysanka.org.ua/pysanka/p-060.html>)

**Найдавніше свідчення** — Музей датує писанку ЕП 54762 з Москалівки 1890 роком. [2](<https://www.pysanka.org.ua/pysanka/p-238.html>)

Для писанки 1911 року зазначено лише Косівський повіт. Зразки з клинцями на таблиці 18 каталогу Кульжинського 1899 року походять із Поділля, тож тут їх не використано. [4](<https://www.pysanka.org.ua/pysanka/p-060.html>) [5](<https://omeka.nibu.kyiv.ua/files/original/69473cde95461e6d55795080c0fc78fe58cbefa2.pdf#page=208>)

**Техніка** — Писачком наносять воскові лінії, зберігаючи попередні кольори. [2](<https://www.pysanka.org.ua/pysanka/p-238.html>) [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) [6](<https://nz.lviv.ua/archiv/2024-5/24.pdf#page=20>)

**Ужиток** — На писанці з Москалівки смуги перетинаються. На писанці з Пістиня проміжки між смугами заповнюють трикутники. [2](<https://www.pysanka.org.ua/pysanka/p-238.html>) [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) [6](<https://nz.lviv.ua/archiv/2024-5/24.pdf#page=20>)

**Барви** — На писанці з Пістиня світлі лінії, жовтий і зелений на червонуватому тлі. [2](<https://www.pysanka.org.ua/pysanka/p-238.html>) [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) [6](<https://nz.lviv.ua/archiv/2024-5/24.pdf#page=20>)

**Наша композиція** — мотиви навколо осердя або паралельні смуги. [2](<https://www.pysanka.org.ua/pysanka/p-238.html>) [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) [4](<https://www.pysanka.org.ua/pysanka/p-060.html>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/motifs/01.json) — Без назви. Писанка, перетин смуг. [2](<https://www.pysanka.org.ua/pysanka/p-238.html>) · Москалівка, повіт Косів, Івано-Франківська область, Гуцульщина, 1890 р.
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/motifs/02.json) — Без назви. Писанка, поле між смугами. [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) · Пістинь, повіт Косів, Івано-Франківська область, Гуцульщина, перша третина ХХ ст.
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/motifs/03.json) — Без назви. Писанка, вісім секторів. [4](<https://www.pysanka.org.ua/pysanka/p-060.html>) · повіт Косів, Івано-Франківська область, Гуцульщина, 1911 р.
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/motifs/04.json) — Без назви. Хрест над трикутними полями. [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) · Пістинь, повіт Косів, Івано-Франківська область, Гуцульщина, перша третина ХХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/motifs/05.json) — Без назви. Сітка збоку від трикутників. [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) · Пістинь, повіт Косів, Івано-Франківська область, Гуцульщина, перша третина ХХ ст.

### Джерела

1. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%93%D1%83%D1%86%D1%83%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%BF%D0%B8%D1%81%D0%B0%D0%BD%D0%BA%D0%B0>)
2. [Писанка, перетин смуг](<https://www.pysanka.org.ua/pysanka/p-238.html>)
3. [Писанка, поле між смугами](<https://www.pysanka.org.ua/pysanka/p-049.html>)
4. [Писанка, вісім секторів](<https://www.pysanka.org.ua/pysanka/p-060.html>)
5. [Таблиця 18, подільські зразки для порівняння](<https://omeka.nibu.kyiv.ua/files/original/69473cde95461e6d55795080c0fc78fe58cbefa2.pdf#page=208>)
6. [Писанки з Пістиня](<https://nz.lviv.ua/archiv/2024-5/24.pdf#page=20>)

<a id="kozatska"></a>

## Манишка з Козацької Слободи

[`kozatska`](../src/ManagedCode.Vizerunok/patterns/kozatska/pattern.json) · Козацька Слобода, раніше Князе-Григорівка, Херсонська область [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) [4](<https://cnap.vlep-gromada.gov.ua/news/174151-selo-kniaze-grigorivka-pereimenovane-na-selo-kozacka-sloboda>)

**Найдавніше свідчення** — Музей датує чоловічу сорочку на фото 26 кінцем ХІХ століття. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>)

У каталозі село назване Князе-Григорівкою. За повідомленням громади, 2024 року його перейменували на Козацьку Слободу. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) [4](<https://cnap.vlep-gromada.gov.ua/news/174151-selo-kniaze-grigorivka-pereimenovane-na-selo-kozacka-sloboda>)

**Техніка** — У підписі до сорочки названо низинку, лічильну гладь і штапівку. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>)

**Ужиток** — Ромбічні смуги на манжеті перегукуються з геометрією манишки. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>)

**Барви** — Червоний із тонкою чорною облямівкою на білому. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/kozatska/motifs/01.json) — Без назви. Манишка, дев’ять малих ромбів. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) · Князе-Григорівка, нині Козацька Слобода, колишній Великолепетиський район, Херсонщина, Нижнє Подніпров’я, кінець ХІХ ст.
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/kozatska/motifs/02.json) — Без назви. Манишка, центральний ромб із цяткою. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) · Князе-Григорівка, нині Козацька Слобода, колишній Великолепетиський район, Херсонщина, Нижнє Подніпров’я, кінець ХІХ ст.
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/kozatska/motifs/03.json) — Без назви. Манишка, шість зубців чорної смуги. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) · Князе-Григорівка, нині Козацька Слобода, колишній Великолепетиський район, Херсонщина, Нижнє Подніпров’я, кінець ХІХ ст.
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/kozatska/motifs/04.json) — Без назви. Зубчастий ромб на манжеті. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) · Князе-Григорівка, нині Козацька Слобода, колишній Великолепетиський район, Херсонщина, Нижнє Подніпров’я, кінець ХІХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/kozatska/motifs/05.json) — Без назви. Один поворот облямівки манжета. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) · Князе-Григорівка, нині Козацька Слобода, колишній Великолепетиський район, Херсонщина, Нижнє Подніпров’я, кінець ХІХ ст.

### Джерела

1. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%A3%D0%BA%D1%80%D0%B0%D1%97%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>)
2. [Каталог сорочок, с. 25](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>)
3. [Фрагмент вишивки, фото 27](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>)
4. [Перейменування села](<https://cnap.vlep-gromada.gov.ua/news/174151-selo-kniaze-grigorivka-pereimenovane-na-selo-kozacka-sloboda>)

<a id="malynivka"></a>

## Смуги із завитками на Запоріжжі

[`malynivka`](../src/ManagedCode.Vizerunok/patterns/malynivka/pattern.json) · Малинівка, Попівка та Федорівка (у каталозі Чубарівка), Запорізька область [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) [4](<https://fedorivkarada.gov.ua/news/23-informatsiia_pro_fedorivsku_silsku_radu_pologivskogo_raionu_zaporizkoi_oblasti.html>)

**Найдавніше свідчення** — Музей у Пирогові датує сорочки з Малинівки та Чубарівки кінцем ХІХ століття. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>)

На фото 19 зібрано сорочки з трьох сіл. Лівий фрагмент на фото 20 може належати сорочці з Малинівки, проте села під ним не вказано. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>)

**Техніка** — Вишивка хрестиком на домотканому полотні. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>)

**Ужиток** — Над окремими галузками впоперек рукава йдуть дві смуги. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>)

**Барви** — Червоне й чорне на світлому полотні. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/malynivka/motifs/01.json) — Без назви. Рукав, малий завиток. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) · Запоріжжя, група сіл Чубарівка, Малинівка та Попівка. Ймовірно Малинівка, колишній Гуляйпільський район, кінець ХІХ – початок ХХ ст., група
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/malynivka/motifs/02.json) — Без назви. Рукав, трійка червоних пелюсток. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) · Запоріжжя, група сіл Чубарівка, Малинівка та Попівка. Ймовірно Малинівка, колишній Гуляйпільський район, кінець ХІХ – початок ХХ ст., група
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/malynivka/motifs/03.json) — Без назви. Рукав, двоколірний пуп’янок. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) · Запоріжжя, група сіл Чубарівка, Малинівка та Попівка. Ймовірно Малинівка, колишній Гуляйпільський район, кінець ХІХ – початок ХХ ст., група
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/malynivka/motifs/04.json) — Без назви. Подвійний темний завиток середньої смуги ліворуч. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) · Запоріжжя, група сіл Чубарівка, Малинівка та Попівка. Ймовірно Малинівка, колишній Гуляйпільський район, кінець ХІХ – початок ХХ ст., група
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/malynivka/motifs/05.json) — Без назви. Букет на лівому рукаві. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) · Запоріжжя, група сіл Чубарівка, Малинівка та Попівка. Ймовірно Малинівка, колишній Гуляйпільський район, кінець ХІХ – початок ХХ ст., група

### Джерела

1. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%A3%D0%BA%D1%80%D0%B0%D1%97%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>)
2. [Каталог сорочок, с. 20](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>)
3. [Фрагмент вишивки, фото 20](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>)
4. [Перейменування села](<https://fedorivkarada.gov.ua/news/23-informatsiia_pro_fedorivsku_silsku_radu_pologivskogo_raionu_zaporizkoi_oblasti.html>)

<a id="narodychi"></a>

## Ткані завіски з Народичів

[`narodychi`](../src/ManagedCode.Vizerunok/patterns/narodychi/pattern.json) · Народичі, Житомирська область [2](<https://honchar.org.ua/collections/detail/1950>)

**Найдавніше свідчення** — Завіску КН-1458 виткали в Народичах у другій половині ХІХ століття. [2](<https://honchar.org.ua/collections/detail/1950>)

У музеї цей узор названо «у козаки». У регіоні довгі рушники вішали над іконами. [2](<https://honchar.org.ua/collections/detail/1950>) [3](<https://www.ukrinform.ua/rubric-regions/3029644-visivani-tradicii-zitomirskogo-polissa.html>)

**Техніка** — Музей указує перебірне й закладне ткання. [2](<https://honchar.org.ua/collections/detail/1950>)

**Ужиток** — Розмір узорної завіски — 526 на 27 см. [2](<https://honchar.org.ua/collections/detail/1950>)

**Барви** — Червоні й чорні нитки на білому. [2](<https://honchar.org.ua/collections/detail/1950>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [2](<https://honchar.org.ua/collections/detail/1950>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/narodychi/motifs/01.json) — Без назви. Двоколірний східчастий хрест. [2](<https://honchar.org.ua/collections/detail/1950>) · Народичі, Житомирська область, Друга половина ХІХ століття
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/narodychi/motifs/02.json) — Без назви. Світлі трикутники на червоному. [2](<https://honchar.org.ua/collections/detail/1950>) · Народичі, Житомирська область, Друга половина ХІХ століття
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/narodychi/motifs/03.json) — Без назви. Восьмипроменева зірка з червоною серединою. [2](<https://honchar.org.ua/collections/detail/1950>) · Народичі, Житомирська область, Друга половина ХІХ століття
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/narodychi/motifs/04.json) — Без назви. Темний ромб у світлій зірці. [2](<https://honchar.org.ua/collections/detail/1950>) · Народичі, Житомирська область, Друга половина ХІХ століття
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/narodychi/motifs/05.json) — Без назви. Темні й світлі сходинки над ромбом. [2](<https://honchar.org.ua/collections/detail/1950>) · Народичі, Житомирська область, Друга половина ХІХ століття

### Джерела

1. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%A0%D1%83%D1%88%D0%BD%D0%B8%D0%BA>)
2. [Ткана завіска, смуги та назва «у козаки»](<https://honchar.org.ua/collections/detail/1950>)
3. [Обласний музей, завіски над іконами](<https://www.ukrinform.ua/rubric-regions/3029644-visivani-tradicii-zitomirskogo-polissa.html>)

<a id="rudivka"></a>

## Рукав із Рудівки, 1914 рік

[`rudivka`](../src/ManagedCode.Vizerunok/patterns/rudivka/pattern.json) · Рудівка, Сватівський район, Луганська область [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>)

**Найдавніше свідчення** — Музей у Пирогові датує додільну сорочку з Рудівки на фото 7 1914 роком. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>)

На сорочці праворуч на фото 7 рукав вишито червоним і синім. На цій самій таблиці є зразки білої вишивки. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>)

**Техніка** — Лічений хрестик на сорочці з трьох пілок полотна. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>)

**Ужиток** — Уздовж рукава поруч із довгими гілками тягнеться ряд дрібних квіток. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>)

**Барви** — Синій і червоний на світлому полотні. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/rudivka/motifs/01.json) — Без назви. Рукав, двоколірна квітка. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) · Рудівка, Сватівський район, Луганська область, Слобожанщина, 1914 р.
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/rudivka/motifs/02.json) — Без назви. Рукав, сім синіх відгалужень. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) · Рудівка, Сватівський район, Луганська область, Слобожанщина, 1914 р.
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/rudivka/motifs/03.json) — Без назви. Рукав, червоні пари на зламі. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) · Рудівка, Сватівський район, Луганська область, Слобожанщина, 1914 р.
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/rudivka/motifs/04.json) — Без назви. Розвилка на верхівці синього стебла. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) · Рудівка, Сватівський район, Луганська область, Слобожанщина, 1914 р.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/rudivka/motifs/05.json) — Без назви. Нижня частина квітки, сині стібки між червоними пелюстками. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) · Рудівка, Сватівський район, Луганська область, Слобожанщина, 1914 р.

### Джерела

1. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%A3%D0%BA%D1%80%D0%B0%D1%97%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>)
2. [Каталог сорочок, с. 8](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>)
3. [Фрагмент вишивки, фото 8](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>)
4. [«Східний варіант» про альбом вишитих сорочок Луганщини](<https://v-variant.com.ua/vyshyti-sorochky-luhanshchyny-2/>)

<a id="subotiv"></a>

## Вишиті рушники Суботова

[`subotiv`](../src/ManagedCode.Vizerunok/patterns/subotiv/pattern.json) · Суботів, Черкаська область [2](<https://honchar.org.ua/collections/detail/1193>)

**Найдавніше свідчення** — Музей датує рушник КН-163 із Суботова початком ХХ століття. [2](<https://honchar.org.ua/collections/detail/1193>)

Музей нумерує десять смуг. Деякі шви повторюються в кількох смугах. [3](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_163.pdf#page=1>)

**Техніка** — Вирізування з віконцем, гладь, ретязь і хрестик. [2](<https://honchar.org.ua/collections/detail/1193>) [3](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_163.pdf#page=1>)

**Ужиток** — Упоперек кінця рушника йдуть десять вишитих смуг. [2](<https://honchar.org.ua/collections/detail/1193>) [3](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_163.pdf#page=1>)

**Барви** — Червоне, чорне й біле на світлому полотні. [2](<https://honchar.org.ua/collections/detail/1193>) [3](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_163.pdf#page=1>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [2](<https://honchar.org.ua/collections/detail/1193>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/subotiv/motifs/01.json) — Без назви. Віяло листків на зовнішньому краї. [2](<https://honchar.org.ua/collections/detail/1193>) · Суботів, Черкаська область, Початок ХХ століття
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/subotiv/motifs/02.json) — Без назви. Розетка з відкритою серединою. [2](<https://honchar.org.ua/collections/detail/1193>) · Суботів, Черкаська область, Початок ХХ століття
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/subotiv/motifs/03.json) — Без назви. Хрестик між віялами. [2](<https://honchar.org.ua/collections/detail/1193>) · Суботів, Черкаська область, Початок ХХ століття
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/subotiv/motifs/04.json) — Без назви. Трикутник над ажуром. [2](<https://honchar.org.ua/collections/detail/1193>) · Суботів, Черкаська область, Початок ХХ століття
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/subotiv/motifs/05.json) — Без назви. Хрест і парні вершинки в нижній смузі. [2](<https://honchar.org.ua/collections/detail/1193>) · Суботів, Черкаська область, Початок ХХ століття

### Джерела

1. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%A0%D1%83%D1%88%D0%BD%D0%B8%D0%BA>)
2. [Вишитий рушник, десять смуг](<https://honchar.org.ua/collections/detail/1193>)
3. [О. Шуляр і Н. Голубнича, послідовність смуг, фото Н. Телікової](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_163.pdf#page=1>)
4. [Порівняння з іншими рушниками краю, с. 95–96](<https://er.chdtu.edu.ua/bitstream/ChSTU/1900/1/%D0%9A%D1%83%D0%BB%D1%8C%D1%82%D1%83%D1%80%D0%BD%D0%BE-%D1%96%D1%81%D1%82%D0%BE%D1%80%D0%B8%D1%87%D0%BD%D0%B0%20%D1%81%D0%BF%D0%B0%D0%B4%D1%89%D0%B8%D0%BD%D0%B0_%D0%A7%D0%B0%D1%81%D1%82%D0%B8%D0%BD%D0%B0%201.pdf#page=96>)

<a id="volnovakha"></a>

## Рукави з трояндами з Волновахи й околиць

[`volnovakha`](../src/ManagedCode.Vizerunok/patterns/volnovakha/pattern.json) · Єгорівка, Зачатівка та Нікольське, Волноваський район, Донецька область [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>)

**Найдавніше свідчення** — Три сорочки на фото 17 датовано початком ХХ століття. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>)

Музей називає села разом. На фото 18 село для фрагмента не зазначено. Друковані квіткові узори поширювалися в різних краях. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) [4](<https://honchar.org.ua/events/lektsiya-pro-brokarivsku-vyshyvku-oleksandra-storchaj-i535>)

**Техніка** — Хрестик зі зміною барви всередині квіток. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>)

**Ужиток** — Угорі рукава троянди утворюють смуги, під збірками розміщені окремо. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>)

**Барви** — Червоні пелюстки й чорне листя на білому. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/volnovakha/motifs/01.json) — Без назви. Рукав, квітка на вузькому краї. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) · Єгорівка, Зачатівка, Нікольське, Волноваський район, Донеччина, Степ. Село окремої речі не встановлене, початок ХХ ст.
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/volnovakha/motifs/02.json) — Без назви. Рукав, квітка з білими проміжками. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) · Єгорівка, Зачатівка, Нікольське, Волноваський район, Донеччина, Степ. Село окремої речі не встановлене, початок ХХ ст.
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/volnovakha/motifs/03.json) — Без назви. Рукав, ланка ромбічної сітки. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) · Єгорівка, Зачатівка, Нікольське, Волноваський район, Донеччина, Степ. Село окремої речі не встановлене, початок ХХ ст.
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/volnovakha/motifs/04.json) — Без назви. Троянда на крайній лівій гілочці під збірками. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) · Єгорівка, Зачатівка, Нікольське, Волноваський район, Донеччина, Степ. Село окремої речі не встановлене, початок ХХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/volnovakha/motifs/05.json) — Без назви. Дрібна гілочка під збірками ліворуч. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) · Єгорівка, Зачатівка, Нікольське, Волноваський район, Донеччина, Степ. Село окремої речі не встановлене, початок ХХ ст.

### Джерела

1. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%A3%D0%BA%D1%80%D0%B0%D1%97%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>)
2. [Каталог сорочок, с. 18](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>)
3. [Фрагмент вишивки, фото 18](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>)
4. [Поширення друкованих узорів](<https://honchar.org.ua/events/lektsiya-pro-brokarivsku-vyshyvku-oleksandra-storchaj-i535>)

<a id="zhubrovychi"></a>

## Сорочки з Жубровичів із тканими подолами

[`zhubrovychi`](../src/ManagedCode.Vizerunok/patterns/zhubrovychi/pattern.json) · Жубровичі, колишній Олевський район, Житомирська область [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

**Найдавніше свідчення** — «Відкрита скриня» датує обидві сорочки кінцем ХІХ — початком ХХ століття. [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

В описі КВС1188 названо ромби, хрести, хвильки й виноград. В описі другої сорочки йдеться про геометричний орнамент. [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

**Техніка** — Рукави вишито. Смуги подолу виткано на домотканому лляному полотні. [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

**Ужиток** — Широкому полю на рукаві відповідає вузька смуга на подолі. [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

**Барви** — По подолу КВС1188 ідуть червоні й чорні смуги різної ширини. [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

**Наша композиція** — паралельні смуги або повтор на всій площині. [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/zhubrovychi/motifs/01.json) — Без назви. Поділ жіночої сорочки, основна фігура смуги. [3](<https://kyiv.ua.museum-digital.org/object/2597>) · Жубровичі, колишній Олевський район, Житомирщина, Центральне Полісся, кінець ХІХ – початок ХХ ст.
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/zhubrovychi/motifs/02.json) — Без назви. Поділ жіночої сорочки, три виступи на краї смуги. [3](<https://kyiv.ua.museum-digital.org/object/2597>) · Жубровичі, колишній Олевський район, Житомирщина, Центральне Полісся, кінець ХІХ – початок ХХ ст.
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/zhubrovychi/motifs/03.json) — Без назви. Поділ жіночої сорочки, нерівні ткані смуги. [2](<https://kyiv.ua.museum-digital.org/object/2596>) · Жубровичі, колишній Олевський район, Житомирщина, Центральне Полісся, кінець ХІХ – початок ХХ ст.
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/zhubrovychi/motifs/04.json) — Без назви. Рукав жіночої сорочки, ромб праворуч від перехрестя. [3](<https://kyiv.ua.museum-digital.org/object/2597>) · Жубровичі, колишній Олевський район, Житомирщина, Центральне Полісся, кінець ХІХ – початок ХХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/zhubrovychi/motifs/05.json) — Без назви. Верхівка вишитої смуги на рукаві. [2](<https://kyiv.ua.museum-digital.org/object/2596>) · Жубровичі, колишній Олевський район, Житомирщина, Центральне Полісся, кінець ХІХ – початок ХХ ст.

### Джерела

1. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%A3%D0%BA%D1%80%D0%B0%D1%97%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>)
2. [Рукав і тканий поділ](<https://kyiv.ua.museum-digital.org/object/2596>)
3. [Рукав і тканий поділ](<https://kyiv.ua.museum-digital.org/object/2597>)

<a id="zolotonosha"></a>

## Золотоніські рушники з червоним деревом

[`zolotonosha`](../src/ManagedCode.Vizerunok/patterns/zolotonosha/pattern.json) · Золотоноша, Черкаська область [2](<https://honchar.org.ua/collections/detail/1647>)

**Найдавніше свідчення** — Музей датує золотоніський рушник КН-681 кінцем ХІХ століття. [2](<https://honchar.org.ua/collections/detail/1647>)

КН-681 походить із міста. Другий рушник, КН-677, походить із Вереміївки на Золотоніщині. [2](<https://honchar.org.ua/collections/detail/1647>) [3](<https://honchar.org.ua/collections/detail/1639>)

**Техніка** — На конопляному полотні фігури заповнено рушниковими швами бавовняною ниткою. [2](<https://honchar.org.ua/collections/detail/1647>)

**Ужиток** — Середнє стебло здіймається між двома вузькими квітчастими облямівками. [2](<https://honchar.org.ua/collections/detail/1647>)

**Барви** — Червона нитка на світлому конопляному полотні. [2](<https://honchar.org.ua/collections/detail/1647>)

**Наша композиція** — пари обабіч осі або паралельні смуги. [2](<https://honchar.org.ua/collections/detail/1647>)

### Мотиви

- [01 · відтворення](../src/ManagedCode.Vizerunok/patterns/zolotonosha/motifs/01.json) — Без назви. Рушник, листок і гроно. [2](<https://honchar.org.ua/collections/detail/1647>) · Золотоноша, Золотоніський район, Черкаська область, Середня Наддніпрянщина, кінець ХІХ ст.
- [02 · відтворення](../src/ManagedCode.Vizerunok/patterns/zolotonosha/motifs/02.json) — Без назви. Рушник, верхня квітка з сітчастою серединою. [2](<https://honchar.org.ua/collections/detail/1647>) · Золотоноша, Золотоніський район, Черкаська область, Середня Наддніпрянщина, кінець ХІХ ст.
- [03 · відтворення](../src/ManagedCode.Vizerunok/patterns/zolotonosha/motifs/03.json) — Без назви. Рушник, квітка ліворуч від стовбура. [2](<https://honchar.org.ua/collections/detail/1647>) · Золотоноша, Золотоніський район, Черкаська область, Середня Наддніпрянщина, кінець ХІХ ст.
- [04 · відтворення](../src/ManagedCode.Vizerunok/patterns/zolotonosha/motifs/04.json) — Без назви. Горщик біля основи дерева. [2](<https://honchar.org.ua/collections/detail/1647>) · Золотоноша, Золотоніський район, Черкаська область, Середня Наддніпрянщина, кінець ХІХ ст.
- [05 · відтворення](../src/ManagedCode.Vizerunok/patterns/zolotonosha/motifs/05.json) — Без назви. Чотири пелюстки на лівій облямівці. [2](<https://honchar.org.ua/collections/detail/1647>) · Золотоноша, Золотоніський район, Черкаська область, Середня Наддніпрянщина, кінець ХІХ ст.

### Джерела

1. [Для додаткового читання](<https://uk.wikipedia.org/wiki/%D0%A0%D1%83%D1%88%D0%BD%D0%B8%D0%BA>)
2. [Дерево, горщик і виноградна лоза](<https://honchar.org.ua/collections/detail/1647>)
3. [Рушник із Вереміївки](<https://honchar.org.ua/collections/detail/1639>)

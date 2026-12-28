using ManagedCode.Vizerunok;

namespace Prerender;

internal sealed partial class Edition
{
    private int RingSide => (schools.Count + 3) / 4;

    private string Home() => $"""
        <section class="hero">
          <h1>{string.Join(' ', HomeLines)}</h1>
          <div class="hero-text">
            <p>{T("People embroidered them, wove, painted and carved them. Choose a piece of the map and read where the ornament comes from.",
            "Їх вишивали, ткали, малювали й різьбили. Обери клапоть на мапі та прочитай, звідки взявся орнамент.")}</p>
            <a class="solid construct" href="#editor">{T("Make your own", "Зібрати свій")} <span aria-hidden="true">↓</span></a>
            {Legend()}
          </div>
          {Map("")}
        </section>
        {Maker()}
        {Shirt()}
        {Passport()}
        {Atlas(false)}
        {Questions()}
        <script id="names" type="application/json">{Json(names)}</script>
        """;

    private string Legend() => $"""
        <ul class="legend">
          <li><a href="#schools"><i class="scrap"></i><span><b>{Historical.Length} {Plural(Historical.Length, "historical", "історичний", "історичні", "історичних")}</b> {T("with evidence from before 1950", "з доказами до 1950 року")}</span></a></li>
          <li><a href="#modern"><i class="stud"></i><span><b>{Modern.Length} {Plural(Modern.Length, "modern", "сучасний", "сучасні", "сучасних")}</b> {T("with author and year", "з автором і роком")}</span></a></li>
        </ul>
        """;

    private string Maker() => $"""
        <section class="maker" id="editor">
          <div class="maker-side">
            <h2>{T("A pattern from your name", "Візерунок із твого імені")}</h2>
            <div class="field">
              <label for="name">{T("Type a name", "Введи ім’я")}</label>
              <input id="name" type="text" dir="auto" placeholder="{names[0]}" autocomplete="off" spellcheck="false" aria-describedby="status">
              <button type="button" id="shuffle">{T("Another name", "Інше ім’я")}</button>
            </div>
            <p id="status" role="status" data-unavailable="{T("The constructor could not load. Refresh the page to try again.", "Не вдалося завантажити конструктор. Онови сторінку.")}"
              data-error="{T("Please try again.", "Спробуй ще раз.")}" data-copied="{T("Link copied", "Посилання скопійовано")}"></p>
            <noscript>{T("Enable JavaScript to draw your name.", "Увімкни JavaScript, щоб намалювати візерунок імені.")}</noscript>
            {Settings()}
          </div>
          <div class="maker-view">
            <div id="result"><img src="cover.svg" alt="{names[0]}"></div>
          </div>
        </section>
        """;

    private School[] Ring()
    {
        string[] order = ["volyn", "petrykivka", "lizhnyk", "kosiv", "trypillia", "boiko", "samchykivka",
            "chernihiv", "lemko", "podillia", "opishnia", "borshchiv", "poltava", "hutsul", "ornek",
            "polissia", "bubnivka", "krolevets", "kylym", "ruzha", "vytynanka", "horodok", "yavoriv", "sorokoklyn"];
        var known = schools.Select(s => s.Key).ToArray();
        return order.Union(known).Intersect(known).Select(Schools.Get).ToArray();
    }

    private (int Row, int Column) RingCell(int i, int size)
    {
        var step = i % RingSide;
        return (i / RingSide) switch
        {
            0 => (0, step),
            1 => (step, size),
            2 => (size, size - step),
            _ => (size - step, 0),
        };
    }

    private string Shirt()
    {
        static string Choice(string name, string value, string label, bool on = false) =>
            $"<label><input type=\"radio\" name=\"{name}\" value=\"{value}\"{(on ? " checked" : "")}><span>{label}</span></label>";
        return $"""
            <section id="shirt">
              <div class="fitting">
                <h2>{T("Try it on a vyshyvanka", "Приміряй на вишиванку")}</h2>
                <p>{T("Your pattern is already on the sleeves, the neckline and the cuffs. Turn the shirt with your finger or mouse.",
                "Твій візерунок уже на рукавах, комірі й манжетах. Крути сорочку пальцем або мишею.")}</p>
                <fieldset class="tabs"><legend class="hidden">{T("Cut", "Крій")}</legend>{Choice("garment", "women", T("Women’s", "Жіноча"), true)}{Choice("garment", "men", T("Men’s", "Чоловіча"))}</fieldset>
                <fieldset class="tabs"><legend class="hidden">{T("Linen", "Полотно")}</legend>{Choice("linen", "#fbfaf6", T("White linen", "Біле полотно"), true)}{Choice("linen", "#17130f", T("Black linen", "Чорне полотно"))}</fieldset>
              </div>
              <canvas tabindex="0" role="img" aria-label="{T("A 3D embroidered shirt with your pattern. Turn it with the arrow keys.", "Об’ємна вишиванка з твоїм візерунком. Повертай її стрілками.")}"></canvas>
              <p class="sorry">{T("This browser cannot show 3D graphics.", "Цей браузер не вміє показувати об’ємну графіку.")}</p>
            </section>
            """;
    }

    private string Passport() => $"""
        <section id="passport" class="wrap" hidden>
          <div>
            <h2>{T("Why this one", "Чому саме такий")}</h2>
            <p class="big" id="reason"></p>
            <p id="composition"></p>
            <div id="traditions"></div>
          </div>
          <details><summary>{T("How people with different colour vision see it", "Як його бачать люди з різним зором")}</summary>
            <p id="contrast"></p>{Check()}
          </details>
          <details><summary>{T("Sources", "Джерела")}</summary><div id="citations"></div>
            <a id="txt" href="cover.txt" download>{T("Save this explanation as text", "Зберегти це пояснення текстом")}</a>
          </details>
        </section>
        """;

    private string Questions() => $"""
        <section class="faq"><div class="wrap">
          <h2>{T("Questions and answers", "Запитання й відповіді")}</h2>
          <dl>
            <div><dt>{T("Are these patterns authentic?", "Чи справжні ці орнаменти?")}</dt>
            <dd>{T("The historical ones are. Museums or books show them before 1950, and each page lists the sources. The drawings are ours: some repeat an old object, some follow its description, and the page says which.",
                "Історичні — так. Музеї або книжки засвідчують їх до 1950 року, а джерела вказано на кожній сторінці. Малюнки наші: одні повторюють стару річ, інші зроблено за описом, і на сторінці про це сказано.")}</dd></div>
            <div><dt>{T("What is a modern ornament?", "Що таке сучасний орнамент?")}</dt>
            <dd>{T("A new drawing that grew from a Ukrainian place, plant or painting school. It has an author, a year and an explanation, and we never pass it off as an old one.",
                "Новий малюнок, що виріс з українського місця, рослини чи школи розпису. Має автора, рік і пояснення, і ми не видаємо його за старовинний.")}</dd></div>
            <div><dt>{T("Can I embroider this pattern?", "Чи можна вишити цей візерунок?")}</dt>
            <dd>{T("The SVG file is a vector picture, not a cross-stitch chart. Convert it to a chart first.",
                "Файл SVG є векторним малюнком, а не схемою хрестиком. Для вишивання його треба спершу перевести у схему.")}</dd></div>
            <div><dt>{T("Does the pattern have a secret meaning?", "Чи має візерунок таємне значення?")}</dt>
            <dd>{T("No. We say where a motif comes from and what it is called, but we do not invent magic for it.",
                "Ні. Ми розповідаємо, звідки мотив і як його називають, але не вигадуємо йому магічного змісту.")}</dd></div>
            <div><dt>{T("Can I use the name of a project or a city?", "Чи можна ввести назву проєкту або міста?")}</dt>
            <dd>{T("Yes. Any name works: a team, a city, a package or an event.", "Так. Підійде будь-яка назва: команда, місто, пакет чи подія.")}</dd></div>
            <div><dt>{T("Where does my name go?", "Куди потрапляє моє ім’я?")}</dt>
            <dd>{T("Nowhere. The pattern is drawn in your browser.", "Нікуди. Візерунок малюється у твоєму браузері.")}</dd></div>
          </dl></div>
        </section>
        """;

    private string Check()
    {
        string View(string id, string label) => $"""
            <figure id="view-{id}"><img alt="" loading="lazy" src="cover.svg"><b>{label}</b><div></div><strong>{T("Pass", "Пройдено")}</strong><strong hidden>{T("Fail", "Не пройдено")}</strong></figure>
            """;
        return $"""
            <section id="check">
              <p>{T("Compare five views of your pattern. We check the outline against the background (at least 3∶1) and the difference between adjacent colors (at least 0.08).",
                  "Поглянь на візерунок у п’яти варіантах. Перевіряємо контраст контуру з тлом (від 3∶1) і різницю між сусідніми кольорами (від 0,08).")}</p>
              {File.ReadAllText("Prerender/filters.svg")}
              <div id="visions">
                {View("Full", T("Full color", "Повний спектр"))}
                {View("Protanopia", T("Protanopia", "Протанопія"))}
                {View("Deuteranopia", T("Deuteranopia", "Дейтеранопія"))}
                {View("Tritanopia", T("Tritanopia", "Тританопія"))}
                {View("Grayscale", T("Grayscale", "Відтінки сірого"))}
              </div>
            </section>
            """;
    }
}

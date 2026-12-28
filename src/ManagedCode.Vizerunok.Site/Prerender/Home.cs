using System.Text;
using ManagedCode.Vizerunok;

namespace Prerender;

internal sealed partial class Edition
{
    private int RingSide => (schools.Count + 3) / 4;

    private string Home() => $"""
        <section class="split" id="editor">
          <div class="side">
            {Header("")}
            <div class="intro">
              <h1>{string.Join(' ', HomeLines)}</h1>
              <p>{T($"Explore {schools.Count} Ukrainian ornaments by region. Type a name to make a pattern in the traditional colours of one of them.",
              $"В атласі — {schools.Count} орнаментів з різних регіонів України. Введи ім’я, і генератор складе візерунок у традиційних барвах одного з них.")}</p>
            </div>
            {Entry()}
            {Settings()}
          </div>
          <div class="picture">
            <div id="wall" style="--frame:{RingSide + 1}">
              {Border()}
              <div id="art"><img src="cover.svg" alt="{names[0]}"></div>
            </div>
            <div id="result"></div>
          </div>
        </section>
        {Passport()}
        {Atlas(false)}
        {How()}
        {Questions()}
        <script id="names" type="application/json">{Json(names)}</script>
        """;

    private string Entry() => $"""
        <div class="entry">
          <label class="k" for="name">{T("Type your name", "Введи своє ім’я")}</label>
          <div class="field">
            <input id="name" disabled type="text" dir="auto" placeholder="{names[0]}" autocomplete="off" spellcheck="false" aria-describedby="status">
            <button id="clear" aria-label="{T("Clear name", "Очистити поле")}" title="{T("Clear name", "Очистити поле")}" hidden><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M5 5L19 19M5 19L19 5"/></svg></button>
          </div>
          <p class="hint">
            <button id="shuffle"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M3 7H7L17 17H21M3 17H7L10 14M14 10L17 7H21M18 4L21 7L18 10M18 14L21 17L18 20"/></svg>{T("Random name", "Випадкове ім’я")}</button>
            <span>{T("Free, no sign-up", "Безкоштовно, без реєстрації")}</span>
          </p>
          <div class="answer">
            <button type="button" id="choose" aria-haspopup="dialog">{T("Ornaments", "Орнаменти")} <span aria-hidden="true">＋</span></button>
            <a href="#passport">{T("Why this pattern?", "Чому цей візерунок?")}</a>
          </div>
          <div id="chips" aria-live="polite"></div>
          <p id="status" role="status" data-unavailable="{T("The editor could not load. Refresh the page to try again.", "Не вдалося завантажити редактор. Онови сторінку.")}"
            data-error="{T("Please try again.", "Спробуй ще раз.")}" data-copied="{T("Copied", "Скопійовано")}"></p>
          <noscript>{T("Enable JavaScript to draw your name.", "Увімкни JavaScript, щоб намалювати візерунок імені.")}</noscript>
        </div>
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

    private string Border()
    {
        var ring = Ring();
        var side = RingSide;
        var tiles = new StringBuilder();
        for (var i = 0; i < side * 4; i++)
        {
            var (row, column) = RingCell(i, side);
            var school = ring[i];
            var title = H(school.Title.In(language));
            tiles.Append($"<a href=\"schools/{school.Key}/\" style=\"grid-area:{row + 1}/{column + 1}\" title=\"{title}\"><img src=\"schools/{school.Key}.svg\" alt=\"{title}\"></a>");
        }
        return tiles.ToString();
    }

    private string Passport() => $"""
        <section id="passport" hidden>
          <div class="band"></div>
          <div class="pass">
            <div class="stamp">
              <div class="initial"><b></b></div>
              <h2 class="k">{T("Pattern passport", "Паспорт візерунка")}</h2>
              <p>{T("The same name and settings give the same drawing in this version.", "У цій версії те саме ім’я з тими самими налаштуваннями дає такий самий малюнок.")}</p>
            </div>
            <div class="record">
              <h3 dir="auto" id="owner"></h3>
              <div><h4 class="k">{T("Ornaments", "Орнаменти")}</h4><div id="traditions"></div></div>
              <div><h4 class="k">{T("Why this pattern?", "Чому цей візерунок?")}</h4><p id="reason"></p></div>
              <div><h4 class="k">{T("Style", "Стиль")}</h4><p id="style-note"></p></div>
              <div><h4 class="k">{T("Colour check", "Перевірка кольорів")}</h4><p id="contrast"></p></div>
              <div class="wide"><h4 class="k" id="version"></h4><code id="command"></code>
                <div class="copies">
                  <button id="cli">{T("Copy command", "Копіювати команду")}</button>
                  <button id="svg">{T("Copy SVG", "Копіювати SVG")}</button>
                  <a id="txt" href="cover.txt" download>TXT ↓</a>
                </div>
              </div>
              <div class="wide"><h4 class="k">{T("Sources", "Джерела")}</h4><div id="citations"></div></div>
            </div>
          </div>
          <details class="wrap"><summary>{T("Composition and five colour views", "Композиція й п’ять типів зору")}</summary>
            <p id="composition"></p>{Check()}
          </details>
        </section>
        """;

    private string How() => $"""
        <section class="wrap how">
          <h2>{T("How a name becomes a pattern", "Як ім’я стає візерунком")}</h2>
          <ol>
            <li><h3>{T("The name picks a school", "Ім’я обирає школу")}</h3>
            <p>{T($"The generator works out a number for each of the {schools.Count} schools from the letters of the name. The highest one wins. You can also choose a school yourself.",
                $"Для кожної з {schools.Count} шкіл генератор рахує своє число з літер імені. Перемагає найбільше. Школу можна обрати й самостійно.")}</p></li>
            <li><h3>{T("The school gives motifs and colors", "Школа дає мотиви й барви")}</h3>
            <p>{T("Diamonds, stars, flowers, birds and colors come from a documented tradition. The name decides which of them appear and in what order.",
                "Ромби, зірки, квіти, птахи й кольори взяті з описаної традиції. Ім’я визначає, які з них потраплять в орнамент і в якому порядку.")}</p></li>
            <li><h3>{T("The pattern stays the same", "Візерунок не змінюється")}</h3>
            <p>{T("The same name with the same settings always gives the same picture. Save it as a link and open it whenever you like.",
                "Те саме ім’я з тими самими налаштуваннями завжди дає той самий малюнок. Його можна зберегти як посилання й відкрити будь-коли.")}</p></li>
          </ol>
        </section>
        """;

    private string Questions() => $"""
        <section class="wrap faq">
          <h2>{T("Questions and answers", "Запитання й відповіді")}</h2>
          <dl>
            <div><dt>{T("Are these patterns authentic?", "Чи справжні ці орнаменти?")}</dt>
            <dd>{T("Motifs, techniques and colors come from documented traditions, and every school lists its sources. We compose a new drawing from those motifs.",
                "Мотиви, техніки й кольори взяті з описаних традицій, і для кожної школи ми вказуємо джерела. Із цих мотивів ми складаємо новий малюнок.")}</dd></div>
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
          </dl>
        </section>
        """;

    private string Check()
    {
        string View(string id, string label) => $"""
            <figure id="view-{id}"><img alt="" loading="lazy" src="cover.svg"><b>{label}</b><div></div><strong>{T("Pass", "Пройдено")}</strong><strong hidden>{T("Fail", "Не пройдено")}</strong></figure>
            """;
        return $"""
            <section id="check">
              <h2>{T("Color check", "Перевірка кольорів")}</h2>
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

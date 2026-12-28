using System.Text;
using ManagedCode.Vizerunok;

namespace Prerender;

internal sealed partial class Edition
{
    private int RingSide => (schools.Count + 3) / 4;

    private string Home(Artwork opening, List<Example> examples)
    {
        var heading = HomeLines;
        var catalog = new
        {
            names = examples,
            schools = schools.ToDictionary(s => s.Key, s => new
            {
                s.Label,
                title = s.Data.Title.In(language),
                s.Palette,
                place = s.Data.Place.In(language),
                history = s.Data.Story.In(language),
                technique = s.Data.Technique.In(language),
                motifs = Motifs(s),
                colors = s.Data.Colors.In(language),
                sources = s.Data.Sources.Select(uri => new { name = SourceName(uri), url = uri.AbsoluteUri }),
            }),
            themes = palettes.Keys,
        };
        return $"""
            <section class="split" id="editor">
              <div class="side">
                {Header("")}
                <div class="intro">
                  <h1>{heading[0]} {heading[1]} {T(heading[2], $"<span>{heading[2]}</span>")}</h1>
                  <p class="lead">{T(
                      $"Type a name, and the generator draws a pattern for it in one of {schools.Count} folk schools, from Volyn embroidery to Petrykivka painting.",
                      $"Введи ім’я, і генератор складе для нього орнамент в одній із {schools.Count} народних шкіл, від волинської вишивки до петриківського розпису.")}</p>
                </div>
                {Entry()}
                {Settings()}
              </div>
              <div class="picture">
                <div id="wall" inert style="--frame:{RingSide + 1}">
                  {Border()}
                  <p class="offline">{T("Only school examples are available while the editor is offline.", "Поки редактор недоступний, можна переглянути приклади шкіл.")}</p>
                  <div id="sample"><div id="art" role="img" aria-label="{names[0]}">{opening.Svg}</div></div>
                </div>
                <div id="result"></div>
              </div>
            </section>
            {Story()}
            <section class="wrap" id="schools">
              <h2>{Count}</h2>
              <p>{T("Choose a school to see your name in that tradition.", "Вибери школу, щоб побачити своє ім’я в цій традиції.")}</p>
              {Map(hub: false)}
              <a class="explore" href="schools/">{HubTitle} →</a>
            </section>
            {How()}
            {Questions()}
            {Check()}
            {Project()}
            <div class="band" aria-hidden="true"></div>
            <script id="catalog" type="application/json">{Json(catalog)}</script>
            """;
    }

    private string Entry() => $"""
        <div class="entry">
          <label for="name">{T("Type your name", "Введи своє ім’я")}</label>
          <div class="field">
            <input id="name" type="text" dir="auto" placeholder="{names[0]}" autocomplete="off" spellcheck="false" aria-describedby="status">
            <button id="clear" aria-label="{T("Clear name", "Очистити поле")}" title="{T("Clear name", "Очистити поле")}" hidden><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M5 5L19 19M5 19L19 5"/></svg></button>
          </div>
          <p class="hint">
            <button id="shuffle"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M3 7H7L17 17H21M3 17H7L10 14M14 10L17 7H21M18 4L21 7L18 10M18 14L21 17L18 20"/></svg>{T("Random name", "Випадкове ім’я")}</button>
            <span>{T("Free, no sign-up", "Безкоштовно, без реєстрації")}</span>
          </p>
          <p class="answer"><button id="choice" hidden title="{T("Let the name pick a school", "Повернутися до школи імені")}">{T("School", "Школа")}: <span></span> <b aria-hidden="true">×</b></button><strong id="caption" aria-live="polite"></strong><a href="#why">{T("Why this one?", "Чому саме цей?")}</a></p>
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
            var step = i % side;
            // Retain a smaller sample frame on phones so each visible school
            // still has a full touch target. The map always lists every school.
            var (row, column) = RingCell(i, side);
            var (smallRow, smallColumn) = RingCell(i, 6);
            var position = step < 6
                ? $"style=\"--cell:{row + 1}/{column + 1};--small:{smallRow + 1}/{smallColumn + 1}\""
                : $"style=\"--cell:{row + 1}/{column + 1}\" class=\"extra\"";
            if (i >= ring.Length)
            {
                tiles.Append($"<div {position}>{Star}</div>");
                continue;
            }
            var school = ring[i];
            var title = H(school.Title.In(language));
            tiles.Append($"<button value=\"{school.Key}\" {position} title=\"{title}\" aria-label=\"{title}\"><img src=\"schools/{school.Key}.svg\" alt=\"\"></button>");
        }
        return tiles.ToString();
    }

    private string Story() => $"""
        <section class="split" id="why">
          <div class="story">
            <h2>{T("Why this pattern?", "Чому саме цей візерунок?")}</h2>
            <p id="reason"></p><p id="composition"></p>
            <h3><a id="tradition"></a></h3>
            <div id="facts">{Facts()}</div>
            <details><summary>{T("Read the full TXT", "Прочитати весь TXT")}</summary><pre id="text"></pre></details>
          </div>
          <div id="shirt"><h2>{T("On a shirt", "На сорочці")}</h2>{File.ReadAllText("shirt.svg")}</div>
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
            <dd>{T("Motifs, techniques and colors come from documented traditions, and every school lists its sources. The picture itself is a modern interpretation, not a copy of a museum piece.",
                "Мотиви, техніки й кольори взяті з описаних традицій, і для кожної школи ми вказуємо джерела. Сам малюнок є сучасною інтерпретацією, а не копією музейної речі.")}</dd></div>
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
            <section class="wrap" id="check">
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

    private string Project()
    {
        var example = T("Ruta", "Рута");
        return $"""
            <section class="wrap" id="project">
              <h2>{T("For your project", "Для твого проєкту")}</h2>
              <h3><a href="{Library}">NuGet</a></h3>
              <div><pre><span>dotnet add package</span> <span>ManagedCode.Vizerunok</span>

            using ManagedCode.Vizerunok;

            var pattern = PatternGenerator.Generate("{example}");
            File.WriteAllText("{example}.svg", pattern.Svg);
            File.WriteAllText("{example}.txt", pattern.Explain(<wbr>PatternLanguage.{language}));</pre>
              <button id="svg">{T("Copy SVG", "Копіювати SVG")}</button></div>
              <h3><a href="{Tool}">{T("Command line", "Командний рядок")}</a></h3>
              <div><pre><span>dotnet tool install</span> <span>--global Vizerunok</span>
            <code id="command"><span>vizerunok generate</span> <span>{example}</span> <span>--shape cover</span></code></pre>
              <button id="cli">{T("Copy command", "Копіювати команду")}</button></div>
              <h3>{T("README badge", "Значок для README")}</h3>
              <pre><span>vizerunok badge</span> <span>{example}</span> <span>--output docs</span>

            ![{example}](docs/{example}.svg)</pre>
            </section>
            """;
    }
}

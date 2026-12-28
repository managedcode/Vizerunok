using ManagedCode.Vizerunok;

namespace Prerender;

internal sealed partial class Edition
{
    private string ShapeName(string key) => key switch
    {
        "tile" => T("Tile", "Плитка"),
        "cover" => T("Cover", "Обкладинка"),
        "card" => T("Card", "Листівка"),
        "strip" => T("Strip", "Смуга"),
        "badge" => T("Badge", "Значок"),
        _ => throw new ArgumentOutOfRangeException(nameof(key)),
    };

    private string ThemeName(string key) =>
        PatternThemes.Name(Enum.Parse<PatternTheme>(key, true)).In(language);

    private static string Radio(string group, string key, string label, string? path = null)
    {
        var option = key is "abstract" or "any" or "cover" or "wide" ? " checked" : "";
        var face = path is null ? label : $"<svg viewBox=\"0 0 28 28\" aria-hidden=\"true\"><path d=\"{path}\"/></svg>";
        return $"<label title=\"{label}\"><input type=\"radio\" name=\"{group}\" value=\"{key}\" aria-label=\"{label}\"{option}><span>{face}</span></label>";
    }

    private static string Range(string id, string start, string end) => $"""
        <label><span>{start}</span><span>{end}</span><input id="{id}" type="range" min="0" max="100" value="{(id == "richness" ? 100 : 0)}"></label>
        """;

    private string Dialog(string id, string title, string body) => $"""
        <dialog id="{id}" aria-labelledby="{id}-title">
          <div class="dialog-head"><h2 id="{id}-title">{title}</h2>
            <form method="dialog"><button aria-label="{T("Close", "Закрити")}">×</button></form>
          </div>
          {body}
        </dialog>
        """;

    private string PalettePicker()
    {
        var items = palettes.Select(pair => $"""
            <button value="{pair.Key}" aria-pressed="{(pair.Key == "traditional" ? "true" : "false")}" data-inks="{string.Join(' ', pair.Value)}">
              <canvas width="112" height="112" aria-hidden="true"></canvas>{ThemeName(pair.Key)}
            </button>
            """);
        var harmonies = new[]
        {
            ("monochrome", T("Monochrome", "Монохромна")),
            ("analogous", T("Analogous", "Сусідні кольори")),
            ("complementary", T("Complementary", "Доповняльні")),
            ("split-complementary", T("Split-complementary", "Розділено-доповняльна")),
            ("triadic", T("Triadic", "Тріада")),
            ("with-neutrals", T("With neutrals", "З нейтральними")),
        };
        var rows = harmonies.Select(h => $"<div data-harmony=\"{h.Item1}\"><b>{h.Item2}</b></div>");
        return Dialog("palettes", T("Palette", "Палітра"), $"""
            <div class="pick words tabs">
              <button aria-pressed="true" id="named">{T("All palettes", "Усі палітри")}</button>
              <button aria-pressed="false" id="custom">{T("From my colour", "З мого кольору")}</button>
            </div>
            <div id="themes">{string.Concat(items)}</div>
            <div id="generate" hidden>
              <div class="colour-input">
                <label><input id="color" type="color" value="#195bbb">{T("My colour", "Мій колір")}</label>
                <input id="hex" maxlength="7" value="#195bbb" pattern="#[a-fA-F0-9]{6}" aria-label="HEX">
                <button id="original">{T("Use colour alone", "Лише цей колір")}</button>
              </div>
              <div class="grounds k"><span></span><span>{T("Light", "Світле тло")}</span><span>{T("Dark", "Темне тло")}</span><span>{T("Primary", "Моє тло")}</span></div>
              {string.Concat(rows)}
              <p id="adjustment" role="status"></p>
            </div>
          """);
    }

    private string Designer()
    {
        string Options(string key, string heading, params (string Value, string Label)[] items)
        {
            var choices = items.Prepend(("", T("Auto", "Авто"))).Select(item => $"""
                <label><input name="{key}" value="{item.Item1}" type="radio" {(item.Item1.Length == 0 ? "checked" : "")}>
                  <span><canvas width="144" height="144" aria-hidden="true"></canvas>{item.Item2}</span>
                </label>
                """);
            return $"<fieldset id=\"{key}\"><legend class=\"k\">{heading}</legend><div class=\"pick\">{string.Concat(choices)}</div></fieldset>";
        }
        return Dialog("designer", T("Tile designer", "Конструктор плитки"), $"""
            <div class="design-preview"><canvas width="540" height="540"></canvas><p class="k" id="resolved"></p></div>
            {Options("scheme", T("Layout", "Композиція"), ("repeat", T("Repeat", "Рапорт")), ("bands", T("Bands", "Смуги")), ("medallion", T("Medallion", "Медальйон")), ("radial", T("Radial", "Промені")), ("axis", T("Axis", "Вісь")))}
            <p class="typical">{T("✦ Typical of the leading tradition", "✦ Властиво провідній традиції")}</p>
            {Options("grid", T("Grid", "Сітка"), ("1", "1"), ("2", "2"), ("3", "3"), ("4", "4"), ("6", "6"), ("8", "8"))}
            {Options("variety", T("Motifs, up to", "Кількість мотивів, до"), ("1", "1"), ("2", "2"), ("3", "3"), ("4", "4"))}
            {Options("arrangement", T("Arrangement", "Розташування"), ("straight", T("Rows", "Ряди")), ("checkerboard", T("Checks", "Шахівниця")), ("brick", T("Offset", "Зсув")), ("mirror", T("Mirror", "Дзеркало")))}
            """);
    }

    private string Share() => Dialog("share", T("Share a card", "Поділитися карткою"), $"""
        <div class="pick words">
          {Radio("size", "wide", "1200 × 630")}
          {Radio("size", "post", "1080 × 1350")}
          {Radio("size", "story", "1080 × 1920")}
        </div>
        <canvas id="card"></canvas>
        <button class="button primary" id="save-card" data-share="{T("Share", "Поділитися")}">{T("Download PNG", "Завантажити PNG")}</button>
        """);

    private string Settings()
    {
        const string square = "M5 5H23V23H5Z";
        var ornaments = Dialog("ornaments", T("Ornaments", "Орнаменти"), $"""
            <p>{T("Choose up to three. The first sets the composition and traditional colours.", "Обери до трьох. Перший задає композицію й традиційні барви.")}</p>
            <div class="mix"><button id="auto">{T("Choose by name", "За іменем")}</button><div id="mix-chips"></div></div>
            <div id="picker"></div>
            """);
        string Shape(string key, string path) => Radio("shape", key, ShapeName(key), path);
        return $"""
            <form id="settings" autocomplete="off">
              <div class="style-row"><div class="style" role="radiogroup" aria-labelledby="style-label">
                <b id="style-label">{T("Style", "Стиль")}</b>
                <div class="pick words">{Radio("style", "abstract", T("Abstract", "Абстрактний"))}{Radio("style", "natural", T("Natural", "Природний"))}</div>
              </div>
                <button id="design" type="button" class="button" aria-haspopup="dialog">{T("Tile designer", "Плитка")} ＋</button>
              </div>
              <div class="sliders">
                {Range("roundness", T("Sharp", "Гостро"), T("Round", "Округло"))}
                {Range("richness", T("Simple", "Простіше"), T("Rich", "Складніше"))}
              </div>
              <div class="groups">
                <div role="radiogroup" aria-labelledby="figure-label">
                  <b id="figure-label">{T("Figure", "Фігура")}</b> <span id="figure-name"></span>
                  <div class="pick icons">
                    {Radio("figure", "any", T("Any", "Будь-яка"), "M14 3L17 11L25 14L17 17L14 25L11 17L3 14L11 11Z")}
                    {Radio("figure", "round", T("Round", "Кругла"), "M4 14a10 10 0 1 0 20 0a10 10 0 1 0-20 0")}
                    {Radio("figure", "square", T("Square", "Квадратна"), square)}
                    {Radio("figure", "triangular", T("Triangular", "Трикутна"), "M14 4L25 23H3Z")}
                  </div>
                </div>
                <div role="radiogroup" aria-labelledby="shape-label">
                  <b id="shape-label">{T("Format", "Формат")}</b> <span id="shape-name"></span>
                  <div class="pick icons">
                    {Shape("tile", square)}
                    {Shape("cover", "M4 4H24V24H4ZM4 9H24M4 19H24")}
                    {Shape("card", "M3 7H25V21H3Z")}
                    {Shape("strip", "M2 11H26V17H2Z")}
                    {Shape("badge", "M2 10H26V18H2ZM10 10V18")}
                  </div>
                </div>
              </div>
              <button id="palette" type="button" aria-haspopup="dialog">
                <span class="k">{T("Palette", "Палітра")} · <span id="palette-name"></span></span>
                <span id="colors-row"></span><span class="more">{T("All colours", "Усі барви")} ＋</span>
              </button>
              <fieldset id="actions" disabled>
                <button type="button" id="download" class="button primary" title="{T("Download ZIP with SVG and TXT", "Завантажити ZIP із SVG і TXT")}">{T("Download", "Завантажити")}</button>
                <button type="button" id="png" class="button">{T("PNG only", "Лише PNG")}</button>
                <button type="button" id="share-button" class="button">{T("Card", "Картка")}</button>
                <button type="button" id="link">{T("Copy link", "Копіювати посилання")}</button>
                <label id="tiling" hidden><input type="checkbox" id="repeat">{T("Show repeat", "Показати повтор")} 3 × 3</label>
              </fieldset>
            </form>
            {ornaments}
            {PalettePicker()}
            {Designer()}
            {Share()}
            """;
    }
}

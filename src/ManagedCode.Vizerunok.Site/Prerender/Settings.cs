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

    private string ThemeName(string key) => key switch
    {
        "traditional" => T("Traditional", "Традиційна"),
        "managedcode" => "Managed Code",
        "managedcodesoft" => T("Soft tones", "Пастельна"),
        "kupalanight" => T("Kupala night", "Купальська ніч"),
        "steppeandsky" => T("Steppe and sky", "Степ і небо"),
        "poppies" => T("Poppies", "Маки"),
        "carpathianforest" => T("Carpathian forest", "Карпатський ліс"),
        "mono" => T("Black and white", "Чорно-біла"),
        _ => throw new ArgumentOutOfRangeException(nameof(key)),
    };

    private static string Radio(string group, string key, string label, string? path = null)
    {
        var option = key is "abstract" or "any" or "cover" ? " checked" : "";
        var face = path is null ? label : $"<svg viewBox=\"0 0 28 28\" aria-hidden=\"true\"><path d=\"{path}\"/></svg>";
        return $"<label title=\"{label}\"><input type=\"radio\" name=\"{group}\" value=\"{key}\" aria-label=\"{label}\"{option}><span>{face}</span></label>";
    }

    private static string Range(string id, string start, string end) => $"""
        <label><span>{start}</span><span>{end}</span><input id="{id}" type="range" min="0" max="1" step=".01" value="0"></label>
        """;

    private string Swatch(string key)
    {
        var label = ThemeName(key);
        var stripes = string.Concat(palettes[key].Select(c => $"<i style=\"background:{c}\"></i>"));
        return $"<button type=\"button\" value=\"{key}\" title=\"{label}\" aria-label=\"{label}\" aria-pressed=\"{(key == "traditional" ? "true" : "false")}\">{stripes}</button>";
    }

    private string Settings()
    {
        const string square = "M5 5H23V23H5Z";
        var custom = T("Custom color", "Свій колір");
        string Shape(string key, string path) => Radio("shape", key, ShapeName(key), path);
        return $"""
            <form id="settings" autocomplete="off">
              <div class="style" role="radiogroup" aria-labelledby="style-label">
                <b id="style-label">{T("Style", "Стиль")}</b>
                <div class="pick words">{Radio("style", "abstract", T("Abstract", "Абстрактний"))}{Radio("style", "natural", T("Natural", "Природний"))}</div>
              </div>
              <div class="sliders">
                {Range("roundness", T("Sharp", "Гостро"), T("Round", "Округло"))}
                {Range("calm", T("Busy", "Рясно"), T("Calm", "Стримано"))}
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
              <div role="group" aria-labelledby="palette-label">
                <b id="palette-label">{T("Palette", "Палітра")}</b> <span id="palette-name"></span>
                <div id="colors-row">
                  {string.Concat(palettes.Keys.Select(Swatch))}
                  <label title="{custom}"><input type="color" id="color" aria-label="{custom}" value="#b72027"></label>
                </div>
              </div>
              <fieldset id="actions" disabled>
                <button type="button" id="download" class="primary" title="{T("Download ZIP with SVG and TXT", "Завантажити ZIP із SVG і TXT")}">{T("Download", "Завантажити")}</button>
                <button type="button" id="png">{T("PNG only", "Лише PNG")}</button>
                <button type="button" id="link">{T("Copy link", "Посилання")}</button>
              </fieldset>
            </form>
            """;
    }
}

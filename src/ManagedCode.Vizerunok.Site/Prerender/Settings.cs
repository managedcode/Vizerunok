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
        var option = key is "any" or "cover" or "wide" ? " checked" : "";
        var face = path is null ? label : $"<svg viewBox=\"0 0 28 28\" aria-hidden=\"true\"><path d=\"{path}\"/></svg>";
        return $"<label title=\"{label}\"><input type=\"radio\" name=\"{group}\" value=\"{key}\" aria-label=\"{label}\"{option}><span>{face}</span></label>";
    }

    private static string Range(string id, string start, string end) => $"""
        <label><span>{start}</span><span>{end}</span><input id="{id}" type="range" min="0" max="100" value="{(id == "richness" ? 100 : 0)}"></label>
        """;

    /// <summary>A window of the constructor: the pattern itself on one side, the choice on the other, the buttons below.</summary>
    private string Bench(string id, string title, string lead, string body) => $"""
        <dialog id="{id}" class="bench" aria-labelledby="{id}-title">
          <div class="bench-view"><canvas class="live" width="900" height="900" aria-hidden="true"></canvas></div>
          <div class="bench-body">
            <h2 id="{id}-title" tabindex="-1">{title}</h2>
            <p>{lead}</p>
            {body}
          </div>
          <form method="dialog" class="bench-foot">
            <button class="quiet" value="cancel">{T("Cancel", "Скасувати")}</button>
            <button class="solid" value="done">{T("Done", "Готово")}</button>
          </form>
        </dialog>
        """;

    private string Ornaments() => Bench("ornaments", T("Choose an ornament", "Обери орнамент"),
        T("One, or a mix of up to three. The first one sets the layout and the colours.", "Один або суміш до трьох. Перший задає побудову й барви."),
        $"""
        <button type="button" id="auto" class="auto" aria-pressed="true"><b>{T("Let the name choose", "Нехай обере ім’я")}</b><span>{T("Every name leads to its own ornament", "Кожне ім’я веде до свого орнаменту")}</span></button>
        <div id="picker"></div>
        """);

    private string PalettePicker()
    {
        var items = palettes.Select(pair => $"""
            <button type="button" value="{pair.Key}" aria-pressed="{(pair.Key == "traditional" ? "true" : "false")}" data-inks="{string.Join(' ', pair.Value)}"><span class="inks"></span>{ThemeName(pair.Key)}</button>
            """);
        static string Choice(string name, string value, string label, string note, bool on = false) => $"""
            <label><input type="radio" name="{name}" value="{value}"{(on ? " checked" : "")}><span><b>{label}</b>{note}</span></label>
            """;
        return Bench("palettes", T("Choose the colours", "Обери барви"),
            T("Keep the traditional ones, take a ready palette or turn your own.", "Залиш традиційні, візьми готову палітру або накрути свою."), $"""
            <div class="tabs">
              <button type="button" aria-pressed="true" id="named">{T("Ready palettes", "Готові палітри")}</button>
              <button type="button" aria-pressed="false" id="custom">{T("My own colour", "Мій колір")}</button>
            </div>
            <div id="themes">{string.Concat(items)}</div>
            <div id="generate" hidden>
              <div class="wheel">
                <div class="disc"><canvas id="wheel" width="560" height="560"></canvas><i class="knob side" hidden></i><i class="knob side" hidden></i>
                  <button type="button" class="knob" id="knob" role="slider" aria-valuemin="0" aria-valuemax="359" aria-label="{T("Colour: arrow keys turn it", "Колір: крути стрілками")}"></button></div>
                <div class="wheel-side">
                  <label class="hex"><span>{T("Paste a colour", "Встав колір")}</span><input id="hex" maxlength="7" value="#195bbb" spellcheck="false" autocomplete="off"></label>
                  <label class="turn-light"><span>{T("Darker", "Темніше")}</span><span>{T("Lighter", "Світліше")}</span><input id="light" type="range" min="22" max="78" value="42"></label>
                  <span id="own-inks" class="inks"></span>
                  <p id="adjustment" role="status"></p>
                </div>
              </div>
              <fieldset class="choice"><legend>{T("How many colours", "Скільки кольорів")}</legend>
                {Choice("count", "monochrome", T("One", "Один"), T("shades of it", "і його відтінки"), true)}
                {Choice("count", "analogous", T("Two alike", "Два схожі"), T("neighbours on the wheel", "сусіди на колі"))}
                {Choice("count", "complementary", T("Two opposite", "Два навпроти"), T("a strong contrast", "сильний контраст"))}
                {Choice("count", "split-complementary", T("Three softly", "Три м’яко"), T("one and two far from it", "один і два здалека"))}
                {Choice("count", "triadic", T("Three boldly", "Три дзвінко"), T("evenly round the wheel", "рівно по колу"))}
              </fieldset>
              <fieldset class="choice"><legend>{T("Mood", "Настрій")}</legend>
                {Choice("mood", "light", T("Major", "Мажор"), T("on a light cloth", "на світлій тканині"), true)}
                {Choice("mood", "dark", T("Minor", "Мінор"), T("on a dark cloth", "на темній тканині"))}
                {Choice("mood", "primary", T("Loud", "Гучно"), T("your colour is the cloth", "тканина твого кольору"))}
              </fieldset>
            </div>
            """);
    }

    private string Designer()
    {
        string Options(string key, string heading, params (string Value, string Label)[] items)
        {
            var choices = items.Prepend(("", T("As usual", "Як заведено"))).Select(item => $"""
                <label><input name="{key}" value="{item.Item1}" type="radio"{(item.Item1.Length == 0 ? " checked" : "")}><span><canvas width="240" height="240" aria-hidden="true"></canvas>{item.Item2}</span></label>
                """);
            return $"<fieldset id=\"{key}\" class=\"samples-row\"><legend>{heading}</legend><div>{string.Concat(choices)}</div></fieldset>";
        }
        return Bench("designer", T("Build the tile", "Склади плитку"),
            T("Every picture below is your pattern built another way. Pick what you like.", "Кожна картинка нижче — твій візерунок, складений інакше. Обирай, що подобається."), $"""
            {Options("scheme", T("How to build it", "Як його скласти"), ("repeat", T("Same motif in a grid", "Однакові в сітці")), ("bands", T("In bands, like a towel", "Смугами, як на рушнику")), ("medallion", T("One large in the middle", "Один великий посередині")), ("radial", T("Rays from the middle", "Променями від середини")), ("axis", T("Like a tree, in two halves", "Деревом, на дві половини")))}
            {Options("grid", T("How many in a row", "Скільки в ряд"), ("1", "1"), ("2", "2"), ("3", "3"), ("4", "4"), ("6", "6"), ("8", "8"))}
            {Options("variety", T("How many different motifs", "Скільки різних мотивів"), ("1", T("one", "один")), ("2", T("two", "два")), ("3", T("three", "три")), ("4", T("four", "чотири")))}
            {Options("arrangement", T("How to place them", "Як їх розкласти"), ("straight", T("Evenly", "Рівно")), ("checkerboard", T("Like a chessboard", "Шахівницею")), ("brick", T("Like bricks", "Цеглою")), ("mirror", T("Face to face", "Обличчям одне до одного")))}
            """);
    }

    private string Share() => $"""
        <dialog id="share" class="share" aria-labelledby="share-title">
          <h2 id="share-title" tabindex="-1">{T("A card to share", "Картка, щоб поділитися")}</h2>
          <div class="tabs">
            {Radio("size", "wide", T("Post", "Допис"))}{Radio("size", "post", T("Portrait", "Вертикальна"))}{Radio("size", "story", T("Story", "Сторіс"))}
          </div>
          <canvas id="card"></canvas>
          <form method="dialog" class="bench-foot">
            <button class="quiet">{T("Close", "Закрити")}</button>
            <button type="button" class="solid" id="save-card" data-share="{T("Share", "Поділитися")}">{T("Download", "Завантажити")}</button>
          </form>
        </dialog>
        """;

    private string Settings()
    {
        const string square = "M5 5H23V23H5Z";
        string Shape(string key, string path) => Radio("shape", key, ShapeName(key), path);
        string Step(string id, string label, string inside, string value) => $"""
            <button type="button" id="{id}" class="step" aria-haspopup="dialog">{inside}<span class="step-text"><small>{label}</small><b id="{value}"></b></span><em>{T("Change", "Змінити")}</em></button>
            """;
        return $"""
            <form id="settings" autocomplete="off">
              {Step("choose", T("Ornament", "Орнамент"), "<span id=\"chosen\" class=\"face\"></span>", "chosen-name")}
              {Step("palette", T("Colours", "Барви"), "<span id=\"colors-row\" class=\"face inks\"></span>", "palette-name")}
              {Step("design", T("Tile", "Плитка"), "<canvas id=\"design-face\" class=\"face\" width=\"144\" height=\"144\"></canvas>", "design-name")}
              <div class="sliders">
                {Range("roundness", T("Sharper", "Гостріше"), T("Rounder", "Округліше"))}
                {Range("richness", T("Simpler", "Простіше"), T("Richer", "Багатше"))}
              </div>
              <div class="pickers">
                <div role="radiogroup" aria-label="{T("Figure", "Фігура")}" class="icons">
                  {Radio("figure", "any", T("Any figure", "Будь-яка фігура"), "M14 3L17 11L25 14L17 17L14 25L11 17L3 14L11 11Z")}
                  {Radio("figure", "round", T("Circles", "Кола"), "M4 14a10 10 0 1 0 20 0a10 10 0 1 0-20 0")}
                  {Radio("figure", "square", T("Squares", "Квадрати"), square)}
                  {Radio("figure", "triangular", T("Triangles", "Трикутники"), "M14 4L25 23H3Z")}
                </div>
                <div role="radiogroup" aria-label="{T("Format", "Формат")}" class="icons">
                  {Shape("tile", square)}
                  {Shape("cover", "M4 4H24V24H4ZM4 9H24M4 19H24")}
                  {Shape("card", "M3 7H25V21H3Z")}
                  {Shape("strip", "M2 11H26V17H2Z")}
                </div>
                <label class="natural"><input type="checkbox" id="natural">{T("Closer to nature", "Ближче до природи")}</label>
              </div>
              <fieldset id="actions" disabled>
                <button type="button" id="download" class="solid">{T("Download", "Завантажити")}</button>
                <button type="button" id="share-button" class="quiet">{T("Card to share", "Картка для друзів")}</button>
                <button type="button" id="png" class="plain">PNG</button>
                <button type="button" id="link" class="plain">{T("Copy link", "Копіювати посилання")}</button>
                <label id="tiling" hidden><input type="checkbox" id="repeat">{T("Show it repeated", "Показати повтор")}</label>
              </fieldset>
            </form>
            {Ornaments()}
            {PalettePicker()}
            {Designer()}
            {Share()}
            """;
    }
}

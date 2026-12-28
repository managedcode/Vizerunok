// The same module hosts .NET off the main thread. Only the most recent edit needs painting.
if (typeof document === "undefined") {
  const { dotnet } = await import("./_framework/dotnet.js");
  const runtime = await dotnet.create();
  const { Program } = await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName);
  self.postMessage("ready");
  self.onmessage = ({ data: { id, method, args } }) => {
    try {
      self.postMessage({ id, result: Program[method](...args) });
    } catch (error) {
      self.postMessage({ id, error: error.message });
    }
  };
} else {
  start();
}

function start() {
  const $ = id => document.getElementById(id);
  const { schools, palettes } = JSON.parse($("catalog").textContent);
  const themes = {
    traditional: ["Традиційна", "Traditional"], managedcode: ["Managed Code", "Managed Code"],
    managedcodesoft: ["Пастельна", "Soft tones"], kupalanight: ["Купальська ніч", "Kupala night"],
    steppeandsky: ["Степ і небо", "Steppe and sky"], poppies: ["Маки", "Poppies"],
    carpathianforest: ["Карпатський ліс", "Carpathian forest"], mono: ["Чорно-біла", "Black and white"]
  };
  const views = {
    Full: ["Повний спектр", "Full color"], Protanopia: ["Протанопія", "Protanopia"],
    Deuteranopia: ["Дейтеранопія", "Deuteranopia"], Tritanopia: ["Тританопія", "Tritanopia"],
    Grayscale: ["Відтінки сірого", "Grayscale"]
  };
  let uk = navigator.language.startsWith("uk");
  try { uk = (localStorage.getItem("language") || navigator.language).startsWith("uk"); } catch {}
  const t = (ua, en) => uk ? ua : en;
  const worker = new Worker(import.meta.url, { type: "module" });
  const calls = new Map();
  let serial = 0, ready = false;
  function call(method, ...args) {
    return new Promise((resolve, reject) => {
      const id = ++serial;
      calls.set(id, { resolve, reject });
      worker.postMessage({ id, method, args });
    });
  }
  worker.onmessage = ({ data }) => {
    if (data === "ready") {
      ready = true;
      $("controls").disabled = false;
      registerTools(schools, Object.keys(palettes), generate);
      update();
      return;
    }
    const task = calls.get(data.id);
    calls.delete(data.id);
    if (data.error) task.reject(new Error(data.error));
    else task.resolve(data.result);
  };
  worker.onerror = () => {
    ready = false;
    $("status").textContent = t("Не вдалося завантажити редактор. Онови сторінку.", "Couldn't load the editor. Refresh the page.");
  };

  const title = school => school.title[uk ? "uk" : "en"];
  const name = $("name");
  const defaultName = name.defaultValue;
  const sliders = ["roundness", "calm"];
  const selectedStyle = () => document.querySelector("input[name=style]:checked").value;
  let theme = "traditional", custom = false, drawing, version = 0, busy = false, timer;
  const element = (tag, text) => {
    const node = document.createElement(tag);
    if (text) node.textContent = text;
    return node;
  };
  const inks = colors => colors.map(color => {
    const ink = element("i");
    ink.style.setProperty("--color", color);
    return ink;
  });
  const schoolsByKey = new Map(schools.map(s => [s.key, s]));
  const map = $("map");
  for (const school of schools) {
    const button = element("button");
    const { x, y, above } = school.layout;
    button.style.setProperty("--x", x);
    button.style.setProperty("--y", y);
    if (above) button.classList.add("above");
    button.value = school.key;
    const image = element("img");
    image.alt = "";
    image.loading = "lazy";
    image.src = "schools/" + school.key + ".svg";
    button.append(image, element("span"));
    const line = $("to-" + school.key);
    if (line) {
      button.onpointerenter = event => {
        if (event.pointerType !== "touch") line.classList.add("hovered");
      };
      button.onpointerleave = () => line.classList.remove("hovered");
      button.onfocus = () => line.classList.add("focused");
      button.onblur = () => line.classList.remove("focused");
    } else {
      const note = element("small", "майже вся Україна");
      note.id = "nationwide";
      note.dataset.en = "almost all of Ukraine";
      button.setAttribute("aria-describedby", note.id);
      button.append(note);
    }
    button.onclick = () => {
      $("school").value = school.key;
      update();
      name.focus({ preventScroll: true });
      $("editor").scrollIntoView();
    };
    map.append(button);
    $("school").add(new Option(title(school), school.key));
  }
  const tiles = map.querySelectorAll("button");
  for (const [key, colors] of Object.entries(palettes)) {
    const button = element("button");
    button.value = key;
    const row = element("span");
    row.append(...inks(colors));
    button.append(row, element("span"));
    button.onclick = () => {
      theme = key;
      custom = false;
      closeMenu();
      update();
    };
    $("choices").append(button);
  }

  function closeMenu() {
    $("palettes").open = false;
    document.querySelector("summary").focus({ preventScroll: true });
  }
  document.addEventListener("keydown", event => {
    if (event.key === "Escape" && $("palettes").open) closeMenu();
  });
  document.addEventListener("click", event => {
    if (!$("palettes").contains(event.target)) $("palettes").open = false;
  });
  for (const link of document.querySelectorAll('a[href^="#"]')) {
    const section = $(link.hash.slice(1));
    link.onclick = event => {
      event.preventDefault();
      section.tabIndex = -1;
      section.focus({ preventScroll: true });
      section.scrollIntoView();
    };
  }
  function language() {
    document.documentElement.lang = t("uk", "en");
    document.title = t("Візерунок — український орнамент для твого імені", "Vizerunok — a Ukrainian pattern for your name");
    for (const node of document.querySelectorAll("[data-en]")) {
      node.dataset.uk ??= node.textContent;
      node.textContent = t(node.dataset.uk, node.dataset.en);
    }
    for (const button of $("languages").children) {
      button.setAttribute("aria-pressed", button.lang === document.documentElement.lang);
    }
    $("references").href = "https://github.com/managedcode/Vizerunok/blob/main/docs/Schools" + t(".uk.md", ".md");
    $("interpretation").href = $("references").href + "#interpretation";
    for (const option of $("school").options) {
      if (option.value) option.textContent = title(schoolsByKey.get(option.value));
    }
    for (const button of tiles) {
      const school = schoolsByKey.get(button.value);
      button.title = title(school);
      const label = school.label[document.documentElement.lang];
      button.querySelector("span").textContent = label;
      button.setAttribute("aria-label", label === button.title ? label : label + " · " + button.title);
    }
    for (const button of $("choices").children) button.lastChild.textContent = t(...themes[button.value]);
    update();
  }
  for (const button of $("languages").children) {
    button.onclick = () => {
      uk = button.lang === "uk";
      try { localStorage.setItem("language", button.lang); } catch {}
      language();
    };
  }

  function options() {
    return {
      name: name.value.trim() || defaultName, school: $("school").value, style: selectedStyle(),
      shape: $("shape").value, roundness: Number($("roundness").value), calm: Number($("calm").value),
      theme, color: custom ? $("color").value : ""
    };
  }
  function readHash() {
    const hash = new URLSearchParams(location.hash.slice(1));
    name.value = hash.get("name")?.trim() || defaultName;
    $("school").value = schoolsByKey.has(hash.get("school")) ? hash.get("school") : "";
    $("shape").value = ["tile", "cover", "card", "badge", "strip"].includes(hash.get("shape")) ? hash.get("shape") : "cover";
    const style = hash.get("style") === "natural" ? "natural" : "abstract";
    document.querySelector('input[value="' + style + '"]').checked = true;
    for (const slider of sliders) $(slider).value = Number(hash.get(slider)) || 0;
    theme = Object.hasOwn(palettes, hash.get("theme")) ? hash.get("theme") : "traditional";
    custom = /^#[a-f0-9]{6}$/i.test(hash.get("color"));
    if (custom) $("color").value = hash.get("color");
  }
  function sharedLink(o) {
    const params = new URLSearchParams(Object.entries(o).filter(([,v]) => v !== ""));
    return location.href.split("#")[0] + "#" + params;
  }
  window.onhashchange = () => { readHash(); update(); };
  name.oninput = update;
  $("clear").onclick = () => { name.value = ""; name.focus(); update(); };
  name.onfocus = () => { if (name.value === defaultName) name.select(); };
  $("controls").oninput = event => {
    if (event.target === $("color")) custom = true;
    if (event.target === $("custom")) {
      const hex = event.target.value.replace(/^#/, "");
      if (hex && !/^[a-f0-9]{6}$/i.test(hex)) return;
      custom = Boolean(hex);
      if (custom) $("color").value = "#" + hex;
    }
    update();
  };
  $("custom").onblur = () => {
    $("custom").value = custom ? $("color").value : "";
  };

  async function generate({ name: input, school = "", shape = "cover", style = "abstract", roundness = 0,
    calm = 0, theme: palette = "traditional", color = "" }) {
    const [svg, key, story, ...results] = await call("Generate", input, school, shape, style, roundness, calm, palette, color);
    const text = shape === "badge" ? story.replace(/^vizerunok generate /gm, "vizerunok badge ") : story;
    return { svg, key, story: text, results };
  }
  function update() {
    $("clear").hidden = !name.value;
    $("status").textContent = "";
    $("palette-name").textContent = custom ? t("Своя", "Custom") : t(...themes[theme]);
    if (document.activeElement !== $("custom")) $("custom").value = custom ? $("color").value : "";
    $("inks").replaceChildren(...inks(custom ? [$("color").value] : palettes[theme]));
    for (const button of $("choices").children) button.setAttribute("aria-pressed", !custom && button.value === theme);
    for (const slider of sliders) $(slider).setAttribute("aria-valuetext", Math.round(Number($(slider).value) * 100) + "%");
    version++;
    clearTimeout(timer);
    $("actions").disabled = true;
    if (ready && !busy) draw();
  }
  async function draw() {
    busy = true;
    const revision = version, o = options();
    try {
      const result = await generate(o);
      if (revision !== version) return;
      const school = schoolsByKey.get(result.key);
      const colors = [...new Set(result.svg.match(/(?<=")#[0-9a-f]{6}(?=")/gi))];
      const accent = colors.filter(c => contrast(c) >= 4.5).sort((a,b) => chroma(b) - chroma(a))[0] || "#17120f";
      document.documentElement.style.setProperty("--accent", accent);
      if (!custom) {
        $("color").value = accent;
        $("custom").placeholder = accent;
      }
      if (custom || colors.length) $("inks").replaceChildren(...inks(colors.slice(0, 5)));
      if (theme === "traditional" && !custom) $("choices").firstChild.firstChild.replaceChildren(...inks(colors.slice(0, 5)));
      $("art").setAttribute("aria-label", title(school) + " · " + o.name);
      const image = element("img");
      image.alt = "";
      image.src = svgUrl(result.svg);
      if (drawing) URL.revokeObjectURL(drawing.image.src);
      drawing = { ...result, o, image };
      $("art").classList.toggle("wide", o.shape !== "tile" && o.shape !== "cover");
      $("art").replaceChildren(image);
      $("caption").textContent = title(school);
      $("actions").disabled = !name.value.trim();
      for (const button of tiles) button.setAttribute("aria-pressed", button.value === result.key);
      map.querySelector(".selected")?.classList.remove("selected");
      $("to-" + result.key)?.classList.add("selected");
      timer = setTimeout(() => {
        if (revision !== version) return;
        history.replaceState(null, "", sharedLink(o));
        details(drawing, school, colors, revision).catch(showError);
      }, 110);
    } catch { showError(); }
    finally {
      busy = false;
      if (revision !== version) draw();
    }
  }

  let tileUrl, stripUrl;
  async function details({ o, image, results }, school, colors, revision) {
    const [place, story, technique, traditional, ...sources] = await call("Describe", school.key, uk);
    if (revision !== version) return;
    $("reason").textContent = o.school
      ? t("Школу обрано вручну. Ім’я «" + o.name + "» визначає деталі композиції.",
        "You chose the school. The details come from the name “" + o.name + "”.")
      : t("Для імені «" + o.name + "» кожна школа отримує своє число. Перемагає найбільше. За тих самих налаштувань візерунок завжди той самий.",
        "Each school gets a score from “" + o.name + "”. The highest wins. The same name and settings always give you this design.");
    // The full explanation is authoritative. Surface the layout paragraph when present.
    const layout = t("Композиція — ", "The design takes the form of ");
    const paragraph = drawing.story.split("\n\n").find(p => p.includes("\n" + layout));
    $("composition").textContent = paragraph ? paragraph.slice(paragraph.indexOf(layout)) : "";
    $("text").textContent = drawing.story;
    $("tradition").textContent = title(school);
    $("place").textContent = place;
    $("story").textContent = story;
    $("technique").textContent = technique;
    $("motifs").textContent = school.motifs[document.documentElement.lang];
    $("colors").textContent = traditional;
    $("swatches").replaceChildren(...colors.map(color => {
      const chip = element("span", color);
      chip.prepend(...inks([color]));
      return chip;
    }));
    $("sources").replaceChildren(...sources.map(source => {
      const link = element("a", new URL(source).hostname.replace(/^www\./, ""));
      link.href = source;
      return link;
    }));
    $("visions").replaceChildren(...results.map(row => {
      const [vision, ratio, delta, pass] = row.split(" ");
      const figure = element("figure"), preview = image.cloneNode();
      if (vision !== "Full") preview.style.filter = "url(#" + vision + ")";
      const numbers = ratio + "∶1 · Δ " + delta;
      figure.append(preview, element("b", t(...views[vision])),
        element("div", uk ? numbers.replaceAll(".", ",") : numbers),
        element("strong", pass === "True" ? t("Пройдено", "Pass") : t("Не пройдено", "Fail")));
      return figure;
    }));
    const tile = await generate({ ...o, shape: "tile" });
    if (revision !== version) return;
    const strip = await generate({ ...o, shape: "strip" });
    if (revision !== version) return;
    if (tileUrl) URL.revokeObjectURL(tileUrl);
    if (stripUrl) URL.revokeObjectURL(stripUrl);
    tileUrl = svgUrl(tile.svg);
    stripUrl = svgUrl(strip.svg);
    $("tile-print").setAttribute("href", tileUrl);
    $("strip-print").setAttribute("href", stripUrl);
    document.querySelector(".band").style.backgroundImage = 'url("' + stripUrl + '")';
  }

  function showError() {
    $("status").textContent = t("Не вдалося виконати дію. Спробуй ще раз.", "That didn't work. Please try again.");
  }
  const stem = o => Array.from(o.name.replace(/[^\p{L}\p{N}_-]/gu, "-")).slice(0, 48).join("") + "-" + o.shape;
  $("download").onclick = async () => {
    const { o, svg, story } = drawing;
    try {
      const bytes = await call("Bundle", stem(o), svg, story);
      save(new Blob([bytes], { type: "application/zip" }), stem(o) + ".zip");
    } catch { showError(); }
  };
  $("png").onclick = async () => {
    const { image, o, svg } = drawing;
    try {
      await image.decode();
      const [, w, h] = svg.match(/viewBox="[^ ]+ [^ ]+ ([\d.]+) ([\d.]+)"/);
      const width = 2160;
      const height = Math.max(1, Math.round(width * h / w));
      const canvas = typeof OffscreenCanvas === "function" ? new OffscreenCanvas(width, height) : element("canvas");
      canvas.width = width;
      canvas.height = height;
      canvas.getContext("2d").drawImage(image, 0, 0, canvas.width, canvas.height);
      const blob = canvas.convertToBlob ? await canvas.convertToBlob() : await new Promise(resolve => canvas.toBlob(resolve));
      if (blob) save(blob, stem(o) + ".png");
      else showError();
    } catch { showError(); }
  };
  for (const [key, getText] of Object.entries({ svg: d => d.svg, link: d => sharedLink(d.o), cli: d => command(d.o) })) {
    $(key).onclick = async () => {
      try {
        await navigator.clipboard.writeText(getText(drawing));
        $("status").textContent = t("Скопійовано", "Copied");
      } catch { showError(); }
    };
  }
  readHash();
  $("caption").textContent = title(schoolsByKey.get($("caption").dataset.school));
  language();
}

function svgUrl(svg) {
  return URL.createObjectURL(new Blob([svg], { type: "image/svg+xml" }));
}

function save(blob, filename) {
  const link = document.createElement("a");
  link.href = URL.createObjectURL(blob);
  link.download = filename;
  link.click();
  setTimeout(() => URL.revokeObjectURL(link.href), 30000);
}

function rgb(color) {
  return color.slice(1).match(/../g).map(c => parseInt(c, 16));
}

function chroma(color) {
  return Math.max(...rgb(color)) - Math.min(...rgb(color));
}

function contrast(color) {
  const [r, g, b] = rgb(color).map(x => x / 255).map(x => x <= .04045 ? x / 12.92 : ((x + .055) / 1.055) ** 2.4);
  return 1.05 / (.2126 * r + .7152 * g + .0722 * b + .05);
}

function command(o) {
  const args = ["vizerunok", o.shape === "badge" ? "badge" : "generate"];
  if (o.shape !== "badge") args.push("--shape", o.shape);
  if (o.school) args.push("--school", o.school);
  args.push("--style", o.style, "--roundness", o.roundness, "--calm", o.calm);
  if (o.color) args.push("--color", "'" + o.color + "'");
  const themes = { managedcode: "managed-code", managedcodesoft: "managed-code-soft",
    kupalanight: "kupala-night", steppeandsky: "steppe-and-sky", carpathianforest: "carpathian-forest" };
  args.push("--theme", themes[o.theme] || o.theme);
  args.push("--", "'" + o.name.replaceAll("'", "'\\''") + "'");
  return args.join(" ");
}

function registerTools(schools, themes, generate) {
  const text = { type: "string" };
  const level = { type: "number", minimum: 0, maximum: 1 };
  const choice = values => ({ type: "string", enum: values });
  const schema = (properties, required = Object.keys(properties)) => ({ type: "object", properties, required, additionalProperties: false });
  const input = schema({
    name: { type: "string", minLength: 1 }, school: choice(schools.map(s => s.key)),
    style: choice(["abstract", "natural"]), shape: choice(["tile", "card", "cover", "strip", "badge"]),
    roundness: level, calm: level, theme: choice(themes), color: { type: "string", pattern: "^#[a-fA-F0-9]{6}$" }
  }, ["name"]);
  async function register(name, description, inputSchema, outputSchema, execute) {
    try {
      const metadata = { description, inputSchema, outputSchema };
      const context = navigator.modelContext ?? document.modelContext;
      if (context?.registerTool) {
        await context.registerTool({ name, ...metadata, execute });
      } else if (window.toolManager?.registerTool) {
        await window.toolManager.registerTool({ name, naturalLanguageProperties: metadata, execute });
      }
    } catch { /* Optional API or permission unavailable. */ }
  }
  register("generate_pattern", "Draw a Ukrainian pattern for a name and return SVG and bilingual TXT.", input,
    schema({ svg: text, story: text, school: text }), async args => {
      const { svg, story, key } = await generate(args);
      return { svg, story, school: key };
    });
  register("explain_pattern", "Explain a name’s pattern in English and Ukrainian, with sources.", input,
    schema({ story: text }), async args => ({ story: (await generate(args)).story }));
  register("list_schools", "List the regional traditions and their keys.", schema({}),
    schema({ schools: { type: "array", items: schema({ key: text, en: text, uk: text }) } }),
    async () => ({ schools: schools.map(s => ({ key: s.key, ...s.title })) }));
}

import { command, download, engine } from "./engine.js";
import { paint, picture, shirt, surface, svgUrl } from "./render.js";
import { registerTools } from "./tools.js";

const $ = id => document.getElementById(id);
const { names, schools, themes } = JSON.parse($("catalog").textContent);
const field = $("name");
const status = $("status");
const sliderIds = ["roundness", "calm"];
const groups = ["style", "figure", "shape"];
const selected = group => document.querySelector('input[name="' + group + '"]:checked');
const currentName = () => field.value.trim();
const samplePath = index => index ? "names/" + index + ".svg" : "cover.svg";
const wall = $("wall");
const map = $("map");
const choice = $("choice");
const swatches = $("colors-row");
const random = (...except) => {
  const candidates = names.filter(name => !except.includes(name));
  return candidates[Math.floor(Math.random() * candidates.length)];
};

function examples() {
  const motion = matchMedia("(prefers-reduced-motion: reduce)");
  let timer, stopped = motion.matches || !!currentName() || !!choice.value || document.activeElement === field;
  function stop() {
    stopped = true;
    clearTimeout(timer);
  }
  async function next() {
    if (stopped || document.hidden) return;
    const name = random(field.placeholder);
    const i = names.indexOf(name);
    try {
      const image = await picture(samplePath(i), name);
      if (stopped || document.hidden) return;
      field.placeholder = name;
      paint($("sample"), surface(image));
    } catch {
      stop(); // Keep the last complete example if the next image is unavailable.
    } finally {
      if (!stopped && !document.hidden) timer = setTimeout(next, 4000);
    }
  }
  for (const event of ["pointerdown", "keydown"]) window.addEventListener(event, stop, { once: true });
  field.addEventListener("focus", stop, { once: true });
  motion.addEventListener("change", stop, { once: true });
  document.addEventListener("visibilitychange", () => {
    clearTimeout(timer);
    if (!document.hidden && !stopped) timer = setTimeout(next, 4000);
  });
  if (stopped) {
    // Keep the static example for reduced motion, with the same pixel alignment as the editor.
    const art = $("art");
    const src = svgUrl(art.firstElementChild.outerHTML);
    picture(src, field.placeholder).then(image => art.replaceWith(surface(image)), stop)
      .finally(() => URL.revokeObjectURL(src));
  } else next();
  return stop;
}

function readHash() {
  const hash = new URLSearchParams(location.hash.slice(1));
  field.value = hash.get("name")?.trim() || "";
  const school = hash.get("school");
  choice.value = Object.hasOwn(schools, school) ? school : "";
  for (const group of groups) {
    const radios = [...document.getElementsByName(group)];
    const radio = radios.find(item => item.value === hash.get(group)) || radios.find(item => item.defaultChecked);
    radio.checked = true;
  }
  for (const id of sliderIds) $(id).value = Number(hash.get(id)) || 0;
  const theme = hash.get("theme");
  swatches.dataset.theme = themes.includes(theme) ? theme : "traditional";
  const color = hash.get("color");
  if (/^#[0-9a-f]{6}$/i.test(color)) {
    $("color").value = color;
    swatches.dataset.custom = color;
  } else swatches.dataset.custom = "";
}

function settings() {
  const { theme, custom } = swatches.dataset;
  return {
    name: currentName(), school: choice.value,
    ...Object.fromEntries(groups.map(group => [group, selected(group).value])),
    ...Object.fromEntries(sliderIds.map(id => [id, Number($(id).value)])),
    theme, color: custom
  };
}

function share(options) {
  const entries = Object.entries(options).filter(([, value]) => value !== "");
  return location.href.split("#")[0] + "#" + new URLSearchParams(entries);
}

function controls(options) {
  const { name, school, theme, color } = options;
  const active = !!(name || school);
  document.body.classList.toggle("active", active);
  document.body.classList.toggle("named", !!name);
  $("clear").hidden = !field.value;
  choice.hidden = !school;
  choice.querySelector("span").textContent = schools[school]?.title || "";
  wall.inert = active;
  for (const id of ["figure", "shape"]) $(id + "-name").textContent = selected(id).ariaLabel;
  for (const id of sliderIds) $(id).setAttribute("aria-valuetext", Math.round(options[id] * 100) + "%");
  for (const swatch of swatches.querySelectorAll("button")) {
    swatch.setAttribute("aria-pressed", !color && theme === swatch.value);
    if (theme === swatch.value) $("palette-name").textContent = color ? $("color").ariaLabel + " " + color : swatch.title;
  }
  $("color").parentElement.classList.toggle("chosen", !!color);
}

function chip(hex) {
  const node = document.createElement("i");
  node.style.background = hex;
  return node;
}

function highlight(key) {
  const school = schools[key];
  $("caption").textContent = school?.title || "";
  for (const button of map.querySelectorAll("button")) button.setAttribute("aria-pressed", button.value === key);
  map.querySelector(".selected")?.classList.remove("selected");
  $("to-" + key)?.classList.add("selected");
  if (school && swatches.dataset.school !== key) {
    swatches.dataset.school = key;
    swatches.firstElementChild.replaceChildren(...school.palette.map(chip));
  }
}

function details(drawing, lang) {
  const { key, svg, story, results, src } = drawing;
  const school = schools[key];
  const colors = [...new Set(svg.match(/(?<=")#[0-9a-f]{6}(?=")/gi))];
  shirt($("shirt"), colors);
  const [reason, ...composition] = story.split("\n\n")[2].split("\n");
  $("reason").textContent = reason;
  $("composition").textContent = composition.join(" ");
  $("text").textContent = story;
  $("tradition").textContent = school.title;
  $("tradition").href = "schools/" + key + "/";
  for (const part of ["place", "history", "technique", "motifs", "colors"]) {
    $("facts").querySelector("." + part).textContent = school[part];
  }
  document.querySelector(".swatches").replaceChildren(...colors.map(hex => {
    const span = document.createElement("span");
    span.append(chip(hex), hex);
    return span;
  }));
  document.querySelector(".sources").replaceChildren(...school.sources.map(({ name, url }, index) => {
    const link = document.createElement("a");
    link.href = url;
    link.textContent = (index + 1) + ". " + name;
    return link;
  }));
  for (const row of results) {
    const [vision, ratio, delta, pass] = row.split(" ");
    const view = $("view-" + vision);
    const preview = view.querySelector("img");
    preview.src = src;
    if (vision !== "Full") preview.style.filter = "url(#" + vision + ")";
    const numbers = ratio + "∶1 · Δ " + delta;
    view.querySelector("div").textContent = lang === "uk" ? numbers.replaceAll(".", ",") : numbers;
    const [ok, fail] = view.querySelectorAll("strong");
    ok.hidden = pass !== "True";
    fail.hidden = !ok.hidden;
  }
}

export function start(lang, syncLanguage) {
  let ready = false, drawing, version = 0, busy = false, timer;
  const initialCommand = $("command").textContent;
  let placeholder = field.placeholder, lastRandom, previewIndex = -1;
  const initialInput = field.value;
  readHash();
  if (initialInput) field.value = initialInput;
  const stop = examples();
  let call;
  function onReady() {
    ready = true;
    registerTools(schools, themes, generate, call);
    draw();
  }
  function onFailure() {
    ready = false;
    status.textContent = status.dataset.unavailable;
    document.body.classList.add("unavailable");
    fallback();
  }
  try { call = engine(onReady, onFailure); } catch { onFailure(); }

  async function generate({ name, school = "", shape = "cover", style = "abstract", figure = "any",
    roundness = 0, calm = 0, theme = "traditional", color = "" }) {
    const [svg, key, story, ...results] = await call("Generate", name, school, shape, style,
      figure, roundness, calm, theme, color, lang === "uk");
    return { svg, key, story, results };
  }

  async function fallback() {
    const school = choice.value;
    // A typed value must never select a network resource, even if it matches an example.
    if (!school && previewIndex < 0) {
      document.body.classList.remove("painted");
      wall.inert = false;
      return;
    }
    const revision = version;
    const src = school ? "pictures/" + school + "/cover.svg" : samplePath(previewIndex);
    try {
      const image = await picture(src, schools[school]?.title || names[previewIndex]);
      if (!ready && revision === version) show(surface(image));
    } catch { showError(); }
  }

  function show(canvas) {
    $("result").classList.toggle("wide", canvas.width !== canvas.height);
    paint($("result"), canvas);
    document.body.classList.add("painted");
  }

  // Slider input can fire faster than browsers permit history writes.
  let saved;
  function saveSettings(options) {
    clearTimeout(saved);
    const url = options.name || options.school ? share(options) : location.href.split("#")[0];
    const save = () => {
      saved = null;
      history.replaceState(null, "", url);
      syncLanguage();
    };
    if (document.activeElement?.type === "range" && document.activeElement.matches(":active")) saved = setTimeout(save, 80);
    else save();
  }

  function update(edit = true) {
    version++;
    clearTimeout(timer);
    const options = settings();
    if (edit) {
      stop();
      saveSettings(options);
    }
    if (ready) status.textContent = "";
    controls(options);
    $("actions").disabled = $("svg").disabled = $("cli").disabled = true;
    if (!field.dataset.school) placeholder = field.placeholder;
    field.dataset.school = options.school;
    field.placeholder = schools[options.school]?.label || placeholder;
    if (!options.name || options.school) highlight(options.school);
    if (!options.name && !options.school) {
      document.body.classList.remove("painted");
      $("command").textContent = initialCommand;
      return;
    }
    if (ready) draw();
    else if (options.school || document.body.classList.contains("unavailable")) fallback();
  }

  async function draw() {
    if (busy) return;
    const options = settings();
    options.name ||= schools[options.school]?.label;
    if (!options.name) return;
    const revision = version;
    busy = true;
    let src;
    try {
      const result = await generate(options);
      if (revision !== version) return;
      src = svgUrl(result.svg);
      const image = await picture(src, schools[result.key].title + " · " + options.name);
      if (revision !== version) return;
      const [, w, h] = result.svg.match(/viewBox="0 0 ([\d.]+) ([\d.]+)"/);
      const canvas = surface(image, w / h);
      if (drawing) URL.revokeObjectURL(drawing.src);
      drawing = { ...result, options, src, canvas };
      show(canvas);
      highlight(result.key);
      $("command").textContent = command(options, lang);
      $("actions").disabled = $("svg").disabled = $("cli").disabled = false;
      if (currentName()) {
        details(drawing, lang);
        timer = setTimeout(() => prints(options, revision).catch(showError), 140);
      }
    } catch { showError(); }
    finally {
      if (src && src !== drawing?.src) URL.revokeObjectURL(src);
      busy = false;
      if (revision !== version && ready) draw();
    }
  }

  async function prints(options, revision) {
    for (const shape of ["tile", "strip"]) {
      const { svg } = await generate({ ...options, shape });
      if (revision !== version) return;
      const print = $(shape + "-print");
      URL.revokeObjectURL(print.getAttribute("href"));
      const src = svgUrl(svg);
      print.setAttribute("href", src);
      if (shape === "strip") document.querySelector(".band").style.backgroundImage = 'url("' + src + '")';
    }
  }

  function showError() {
    status.textContent = ready ? status.dataset.error : status.dataset.unavailable;
  }

  function selectSchool(value) {
    choice.value = value;
    update();
    field.focus({ preventScroll: true });
    $("editor").scrollIntoView();
  }

  window.addEventListener("hashchange", () => {
    if (location.hash && !location.hash.includes("=")) return;
    clearTimeout(saved);
    previewIndex = -1;
    readHash();
    stop();
    update(false);
  });
  for (const link of document.querySelectorAll('a[href^="#"], a.dev')) {
    link.onclick = event => {
      const section = $(link.hash.slice(1));
      event.preventDefault();
      section.tabIndex = -1;
      section.focus({ preventScroll: true });
      section.scrollIntoView();
    };
  }
  for (const tile of document.querySelectorAll("#map button, #wall button")) {
    tile.onclick = () => selectSchool(tile.value);
  }
  choice.onclick = () => selectSchool("");
  field.oninput = () => {
    previewIndex = -1;
    update();
  };
  $("shuffle").onclick = () => {
    lastRandom = random(field.placeholder, lastRandom);
    previewIndex = names.indexOf(lastRandom);
    field.value = lastRandom;
    update();
    field.focus({ preventScroll: true });
  };
  $("clear").onclick = () => {
    previewIndex = -1;
    field.value = "";
    choice.value = "";
    update();
    field.focus({ preventScroll: true });
  };
  $("settings").onchange = () => { if (saved) saveSettings(settings()); };
  $("settings").oninput = event => {
    if (event.target === $("color")) swatches.dataset.custom = event.target.value;
    update();
  };
  for (const button of swatches.querySelectorAll("button")) {
    button.onclick = () => {
      swatches.dataset.theme = button.value;
      swatches.dataset.custom = "";
      update();
    };
  }
  for (const id of ["download", "png"]) {
    $(id).onclick = () => download(drawing, call, id === "png").catch(showError);
  }
  for (const id of ["link", "svg", "cli"]) {
    $(id).onclick = async () => {
      try {
        await navigator.clipboard.writeText(id === "link" ? share(settings()) : id === "svg" ? drawing.svg : $("command").textContent);
        status.textContent = status.dataset.copied;
      } catch { showError(); }
    };
  }
  update(false);
}

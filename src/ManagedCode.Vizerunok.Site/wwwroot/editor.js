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
const wall = $("wall");
const choice = $("choice");
const swatches = $("colors-row");
const pickOne = items => items[Math.floor(Math.random() * items.length)];

function random(previous, theme, name) {
  return pickOne(names.filter(item => item !== previous && item.name !== name &&
    item.theme !== previous?.theme && item.theme !== theme));
}

function examples(pick, display) {
  const motion = matchMedia("(prefers-reduced-motion: reduce)");
  let timer, stopped = motion.matches || !!currentName() || !!choice.value || document.activeElement === field;
  function stop() {
    stopped = true;
    clearTimeout(timer);
  }
  async function next() {
    if (stopped || document.hidden) return;
    const example = pick();
    try {
      const image = await picture(example.src, example.name);
      if (stopped || document.hidden) return;
      display(example, surface(image));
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
  if (!stopped) timer = setTimeout(next, 4000);
  return stop;
}

function readSettings(hash = new URLSearchParams()) {
  $("settings").reset();
  field.value = hash.get("name")?.trim() || "";
  const school = hash.get("school");
  choice.value = Object.hasOwn(schools, school) ? school : "";
  for (const group of groups) {
    const radio = [...document.getElementsByName(group)].find(item => item.value === hash.get(group));
    if (radio) radio.checked = true;
  }
  for (const id of sliderIds) $(id).value = Number(hash.get(id)) || 0;
  const theme = hash.get("theme");
  swatches.dataset.theme = themes.includes(theme) ? theme : "traditional";
  const color = hash.get("color");
  swatches.dataset.custom = /^#[0-9a-f]{6}$/i.test(color) ? color : "";
  if (swatches.dataset.custom) $("color").value = color;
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

function fragment(options) {
  const entries = Object.entries(options).filter(([, value]) => value !== "");
  return "#" + new URLSearchParams(entries);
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

export function start(lang, syncLanguage, connectMap) {
  const markSchool = connectMap($("map"), selectSchool);
  let ready = false, drawing, version = 0, busy = false, timer;
  const initialCommand = [...$("command").childNodes];

  function highlight(key, preview) {
    const school = schools[key];
    $("caption").textContent = school?.title || "";
    markSchool(key);
    const source = key || preview;
    if (source && swatches.dataset.school !== source) {
      swatches.dataset.school = source;
      swatches.firstElementChild.replaceChildren(...schools[source].palette.map(chip));
    }
  }

  function showCommand(parts) {
    const nodes = [];
    for (const part of parts) {
      const span = document.createElement("span");
      span.textContent = part;
      if (nodes.length) nodes.push(" ");
      nodes.push(span);
    }
    $("command").replaceChildren(...nodes);
  }

  let example, shuffled = false;
  const pick = () => random(example, swatches.dataset.theme, currentName());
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

  async function generate({ name, school = "", shape = "cover", style = "abstract", figure = "any",
    roundness = 0, calm = 0, theme = "traditional", color = "" }) {
    const [svg, key, story, ...results] = await call("Generate", name, school, shape, style,
      figure, roundness, calm, theme, color, lang === "uk");
    return { svg, key, story, results };
  }

  async function fallback() {
    const { school, name, theme, color } = settings();
    // A typed value must never select a network resource, even if it matches an example.
    const schoolCover = school && (!name || document.body.classList.contains("unavailable"));
    const sample = shuffled && !school && theme === example?.theme;
    document.body.classList.remove("painted");
    if (!schoolCover && (!sample || color)) {
      if (document.body.classList.contains("unavailable")) wall.inert = false;
      return;
    }
    const revision = version;
    const src = schoolCover ? "pictures/" + school + "/cover.svg" : example.src;
    try {
      const image = await picture(src, schools[school]?.title || example.name);
      if (!ready && revision === version) show(surface(image));
    } catch { showError(); }
  }

  function show(canvas) {
    $("result").classList.toggle("wide", canvas.width !== canvas.height);
    paint($("result"), canvas);
    document.body.classList.add("painted");
  }

  function display(next, canvas, fill = false) {
    example = next;
    shuffled = fill;
    field.value = fill ? next.name : "";
    choice.value = "";
    swatches.dataset.theme = next.theme;
    swatches.dataset.custom = "";
    return update(false, canvas);
  }

  async function preview(next, canvas) {
    const sample = $("sample");
    if (canvas) return paint(sample, canvas);
    try {
      const image = await picture(next.src, next.name);
      if (example === next) sample.replaceChildren(surface(image));
    } catch { showError(); }
  }

  function update(edit = true, canvas) {
    version++;
    clearTimeout(timer);
    const options = settings();
    if (edit) stop();
    const active = options.name || options.school;
    syncLanguage(active ? fragment(options) : "");
    // Keep the selected palette when backspacing, with a static example until the next edit.
    if (!active && edit && (!example || example.theme !== options.theme || options.color)) {
      example = pickOne(names.filter(item => item.theme === options.theme)) || pick();
    }
    const shown = names.find(item => item.name === options.name) || example;
    const index = names.indexOf(shown);
    if (history.state?.example !== index || history.state?.theme !== options.theme)
      history.replaceState({ ...history.state, example: index, theme: options.theme }, "");
    if (ready) status.textContent = "";
    controls(options);
    $("actions").disabled = $("svg").disabled = $("cli").disabled = true;
    field.placeholder = schools[options.school]?.label || example?.name || "";
    if (!options.name || options.school) highlight(options.school, example?.school);
    if (!active) {
      document.body.classList.remove("painted");
      $("command").replaceChildren(...initialCommand);
      return preview(example, canvas);
    }
    if (ready) draw();
    else fallback();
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
      showCommand(command(options, lang));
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

  function openPattern(initial = false) {
    const hash = new URLSearchParams(location.hash.slice(1));
    const linked = hash.has("name") || hash.has("school");
    if (!initial && !linked) return;
    if (linked) history.replaceState(history.state, "", location.href.split("#")[0]);
    const reload = initial && performance.getEntriesByType("navigation")[0]?.type === "reload";
    readSettings(linked && !reload ? hash : undefined);
    shuffled = false;
    if (!currentName() && !choice.value) {
      const previous = names[history.state?.example];
      const theme = linked ? hash.get("theme") || "traditional" : history.state?.theme;
      return display(random(previous, theme, hash.get("name")));
    }
    example = undefined;
    update(!initial);
  }
  Promise.all([openPattern(true), document.fonts.ready]).then(() => $("editor").classList.add("ready"));
  const stop = examples(pick, display);
  try { call = engine(onReady, onFailure); } catch { onFailure(); }
  window.addEventListener("hashchange", () => openPattern());
  window.addEventListener("pageshow", event => { if (event.persisted) openPattern(); });
  for (const link of document.querySelectorAll('a[href^="#"], a.dev')) {
    link.onclick = event => {
      const section = $(link.hash.slice(1));
      event.preventDefault();
      section.tabIndex = -1;
      section.focus({ preventScroll: true });
      section.scrollIntoView();
    };
  }
  for (const tile of wall.querySelectorAll("button")) {
    tile.onclick = () => selectSchool(tile.value);
  }
  choice.onclick = () => selectSchool("");
  field.oninput = () => {
    shuffled = false;
    update();
  };
  $("shuffle").onclick = () => {
    stop();
    display(pick(), null, true);
    field.focus({ preventScroll: true });
  };
  $("clear").onclick = () => {
    stop();
    display(pick());
    field.focus({ preventScroll: true });
  };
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
        const text = id === "link" ? location.href.split("#")[0] + fragment(settings())
          : id === "svg" ? drawing.svg : $("command").textContent;
        await navigator.clipboard.writeText(text);
        status.textContent = status.dataset.copied;
      } catch { showError(); }
    };
  }
}

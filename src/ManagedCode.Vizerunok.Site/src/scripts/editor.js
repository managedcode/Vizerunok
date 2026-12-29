import { engine } from "./engine.js";
import { download } from "./files.js";
import { latest, preview, render } from "./render.js";
import { automatic, designer, normalize } from "./designer.js";
import { palettePicker, themes } from "./palette.js";
import { passport } from "./passport.js";
import { shareCards } from "./card.js";
import { choices, defaults, fragment, generate as ask, remember } from "./pattern.js";
import { home } from "./place.js";

const $ = id => document.getElementById(id);
const field = $("name");
const status = $("status");
const groups = ["shape", "figure"];
const radios = group => [...document.getElementsByName(group)];
const error = () => { status.textContent = status.dataset.error; };
/** Nothing but the format is set, so the name alone makes the pattern. */
const byName = options => !options.schools.length && Object.keys(defaults).every(key => key === "shape" || options[key] === defaults[key]);

function read(params, schools) {
  const values = { ...defaults, schools: [] };
  const keys = (params.get("school") || "").split(/[ +]/);
  values.schools = [...new Set(keys.filter(key => Object.hasOwn(schools, key)))].slice(0, 5);
  for (const key of groups) {
    if (radios(key).some(r => r.value === params.get(key))) values[key] = params.get(key);
  }
  if (params.get("style") === "natural") values.style = "natural";
  const variation = Number(params.get("variation"));
  if (Number.isInteger(variation) && variation > 0 && variation < 10000) values.variation = variation;
  for (const key of ["roundness", "calm"]) {
    const n = Number(params.get(key));
    if (n >= 0 && n <= 1) values[key] = n;
  }
  if (/^#[0-9a-f]{6}$/i.test(params.get("color"))) {
    values.color = params.get("color");
    values.harmony = params.get("harmony") || "";
    if (values.harmony) values.ground = params.get("ground") || "light";
  } else if (themes.includes(params.get("theme"))) values.theme = params.get("theme");
  for (const key of Object.keys(automatic)) {
    if (!params.get(key)) continue;
    values[key] = automatic[key] === null ? Number(params.get(key)) : params.get(key);
  }
  for (const [key, allowed] of Object.entries(choices)) {
    if (allowed.includes(params.get(key))) values[key] = params.get(key);
  }
  if (["true", "false"].includes(params.get("invent"))) values.invent = params.get("invent") === "true";
  return normalize(values);
}

function picker(schools, select) {
  const buttons = [];
  let shown;
  for (const group of ["historical", "modern"]) {
    const heading = document.createElement("h3"), shelf = document.createElement("div");
    heading.textContent = $("picker").dataset[group];
    for (const [key, school] of Object.entries(schools)) {
      if (school.modern !== (group === "modern")) continue;
      const button = document.createElement("button"), picture = new Image(180, 180);
      button.type = "button";
      button.value = key;
      picture.loading = "lazy";
      picture.alt = "";
      picture.src = home + "schools/" + key + ".svg";
      button.append(picture, school.title);
      buttons.push(button);
      shelf.append(button);
    }
    $("picker").append(heading, shelf);
  }
  let mix = [], slot = -1;
  $("auto").onclick = () => { slot = -1; select([]); };
  const button = (text, act) => Object.assign(document.createElement("button"), { type: "button", textContent: text, onclick: act });
  /** The mix as it lies on the cloth. A chosen place takes the next ornament from the shelves below. */
  function places() {
    const { add, lead, remove } = $("mix-slots").dataset;
    const tiles = mix.map((key, i) => {
      const tile = button("", () => { slot = slot === i ? -1 : i; places(); }), picture = new Image(110, 110);
      picture.src = home + "schools/" + key + ".svg";
      picture.alt = "";
      tile.append(picture, schools[key].title);
      tile.setAttribute("aria-pressed", slot === i);
      return tile;
    });
    if (mix.length < 5) {
      const more = button("+", () => { slot = -1; places(); });
      more.className = "add";
      more.ariaLabel = more.title = add;
      more.setAttribute("aria-pressed", slot < 0);
      tiles.push(more);
    }
    const focused = [...$("mix-slots").children].indexOf(document.activeElement);
    $("mix-slots").replaceChildren(...tiles);
    tiles[Math.min(focused, tiles.length - 1)]?.focus({ preventScroll: true });
    $("mix-tools").replaceChildren(...(slot < 0 ? [] : [
      ...(slot > 0 ? [button(lead, () => { const key = mix[slot]; const rest = mix.filter(k => k !== key); slot = 0; select([key, ...rest]); })] : []),
      ...(mix.length > 1 ? [button(remove, () => { const rest = mix.filter((_, i) => i !== slot); slot = -1; select(rest); })] : []),
    ]));
    $("mix-hint").textContent = $("mix-hint").dataset[slot < 0 ? mix.length < 5 ? "add" : "full" : "replace"];
    for (const shelf of buttons) {
      const order = mix.indexOf(shelf.value);
      shelf.setAttribute("aria-pressed", order >= 0);
      shelf.dataset.order = order + 1;
      shelf.disabled = order < 0 && slot < 0 && mix.length >= 5;
    }
  }
  for (const shelf of buttons) shelf.onclick = () => {
    const order = mix.indexOf(shelf.value);
    if (order >= 0) {
      if (mix.length > 1) { slot = -1; select(mix.filter(k => k !== shelf.value)); }
    } else select(slot < 0 ? [...mix, shelf.value] : mix.with(slot, shelf.value));
  };
  return (selected, keys) => {
    mix = selected.length ? selected : keys;
    if (slot >= mix.length) slot = -1;
    $("auto").setAttribute("aria-pressed", !selected.length);
    $("ornaments").classList.toggle("chosen", selected.length > 0);
    places();
    if (shown === keys.join()) return;
    shown = keys.join();
    $("chosen").replaceChildren(...keys.map(key => {
      const part = document.createElement("i");
      part.style.cssText = 'flex:1;background:url("' + home + 'schools/' + key + '.svg") center/55px';
      return part;
    }));
    $("chosen-name").textContent = keys.map(key => schools[key].title).join(" + ");
  };
}

/** The three choices: tabs beside the cloth on a wide screen, a sheet below it on a phone. "Cancel" and Escape bring back what was there before. */
function panels(remember, restore) {
  const wide = matchMedia("(width >= 1000px)"), steps = [...document.querySelectorAll(".step")];
  const panel = step => $(step.getAttribute("aria-controls"));
  let front = null, before;
  function open(step) {
    before = remember();
    front = step;
    for (const other of steps) {
      other.setAttribute("aria-expanded", other === step);
      panel(other).hidden = other !== step;
    }
    if (!step) return;
    const now = panel(step);
    now.querySelector(".bench-body").scrollTop = 0;
    now.dispatchEvent(new Event("open"));
    if (!wide.matches) now.querySelector("h2").focus();
  }
  function close(cancel) {
    const step = front, old = before;
    open(null);
    step.focus({ preventScroll: true });
    if (cancel) restore(old);
  }
  for (const step of steps) {
    step.onclick = () => open(step);
    for (const button of panel(step).querySelectorAll("[data-end]")) button.onclick = () => close(button.dataset.end === "cancel");
  }
  document.addEventListener("keydown", event => { if (event.key === "Escape" && front && !wide.matches) close(true); });
  document.addEventListener("pointerdown", event => {
    if (front && !wide.matches && !event.target.closest(".bench, #result")) close(false);
  });
  const fit = hand => open(hand && wide.matches ? front || steps[0] : null);
  wide.onchange = () => fit($("editor").dataset.way === "hand");
  return fit;
}

function show(drawing) {
  const { canvas } = drawing, tile = drawing.options.shape === "tile";
  let view = $("result").querySelector("canvas");
  const long = canvas.width > 6 * canvas.height, width = long ? canvas.width : 1440;
  const height = Math.round(width * canvas.height / canvas.width);
  if (view?.height !== height) {
    view = Object.assign(document.createElement("canvas"), { width, height });
    view.setAttribute("role", "img");
    // The ready-made picture of the same name stays until the drawn one covers it.
    const still = $("result").querySelector("img");
    if (still?.naturalWidth && height === width && !tile) view.getContext("2d").drawImage(still, 0, 0, width, height);
    $("result").replaceChildren(view);
  }
  view.setAttribute("aria-label", canvas.getAttribute("aria-label"));
  $("result").dataset.shape = drawing.options.shape;
  // A strip is moved sideways, with a finger or with the arrow keys.
  $("result").tabIndex = long ? 0 : -1;
  preview(view, canvas, tile);
}

export async function start(lang, schools, syncLanguage, fail) {
  const uk = lang === "uk";
  let options = { ...defaults, schools: [] };
  let call, drawing, version = 0, touched = false, timer, told, handmade;
  const ready = await new Promise(resolve => {
    call = engine(() => resolve(true), () => { fail(); resolve(false); });
  });
  if (!ready) return;
  const share = shareCards();
  const fit = panels(() => ({ ...options, schools: [...options.schools] }), before => { options = before; update(); });
  const palette = palettePicker(call, uk, change);
  const design = designer(generate, change);
  const choose = picker(schools, selected => change({ schools: selected }));

  function generate(o) {
    return ask(call, uk, o);
  }

  const draw = latest(async (o, last) => {
    try {
      const result = await generate(o);
      const title = result.keys.map(key => schools[key].title).join(" + ");
      drawing = { ...result, options: o, title, canvas: await render(result.svg, title + ", " + o.name, 1080) };
    } catch {
      return error();
    }
    show(drawing);
    palette.update(o, schools[drawing.key].palette);
    clearTimeout(timer);
    if (!last()) return;
    choose(o.schools, drawing.keys);
    $("by-name").textContent = drawing.summary;
    timer = setTimeout(settle, 160, drawing);
  });

  /** The hand has stopped: draw the picture in full size and tell the rest of the page. */
  async function settle(now) {
    const canvas = await render(now.svg, now.title + ", " + now.options.name);
    if (drawing !== now) return;
    drawing.canvas = canvas;
    show(drawing);
    design(drawing);
    passport(drawing, schools, uk);
    remember(now.options);
    const { name, calm, roundness } = now.options;
    document.dispatchEvent(new CustomEvent("pattern", { detail: { name: name || drawing.title, key: drawing.key, land: schools[drawing.key].land, calm, roundness } }));
    $("actions").disabled = false;
  }

  function change(delta) {
    touched = true;
    options = normalize({ ...options, ...delta });
    update();
  }

  /** "The name decides" puts the choices aside, "I choose" takes them out again. */
  function decide(way) {
    $("editor").dataset.way = way;
    radios("way").find(r => r.value === way).checked = true;
    fit(way === "hand");
  }

  function update() {
    version++;
    const typed = field.value.trim();
    const name = typed || field.placeholder;
    syncLanguage(typed || touched ? fragment({ name, ...options }) : "");
    status.textContent = "";
    for (const key of [...groups, ...Object.keys(choices)]) radios(key).find(r => r.value === options[key]).checked = true;
    $("use").textContent = radios("shape").find(r => r.checked).dataset.use;
    $("natural").checked = options.style === "natural";
    $("roundness").value = Math.round(options.roundness * 100);
    $("richness").value = Math.round((1 - options.calm) * 100);
    draw({ ...options, name });
  }

  $("settings").oninput = ({ target }) => {
    if (target.name === "way") {
      const { shape } = options;
      if (target.value === "name") handmade = { ...options, of: field.value };
      // Editing goes on from the mix that the name has just made.
      const { of, ...before } = handmade?.of === field.value ? handmade : { ...options, schools: drawing?.keys ?? [], scheme: drawing?.scheme === "letters" ? "letters" : "" };
      options = normalize(target.value === "name" ? { ...defaults, schools: [], shape } : { ...before, shape });
      decide(target.value);
      update();
    }
    else if (target.id === "richness") change({ calm: (100 - Number(target.value)) / 100 });
    else if (target.id === "roundness") change({ roundness: Number(target.value) / 100 });
    else if (target.name === "figure") change({ figure: target.value, roundness: target.value === "round" ? 1 : 0 });
    else if (target.name === "shape") change({ shape: target.value });
    else if (Object.hasOwn(choices, target.name)) change({ [target.name]: target.value });
    else if (target.id === "natural") change({ style: target.checked ? "natural" : "abstract" });
  };
  $("remix").onclick = () => change({ variation: 1 + Math.floor(Math.random() * 9999) });
  $("share-button").onclick = () => share({ name: drawing.options.name, summary: drawing.summary, picture: drawing.canvas });
  $("settings").onsubmit = event => event.preventDefault();
  for (const button of $("actions").querySelectorAll("[data-save]")) button.onclick = () => download(drawing, button.dataset.save).catch(error);
  $("link").onclick = async () => {
    const value = location.href.split("#")[0] + fragment({ name: drawing.options.name, ...options });
    try {
      // The address is copied first. Where the system can share, its window opens as well.
      const copied = navigator.clipboard.writeText(value);
      if (navigator.share) navigator.share({ url: value }).catch(() => {});
      await copied;
      const button = $("link");
      button.dataset.label ??= button.textContent;
      button.textContent = status.textContent = status.dataset.copied;
      clearTimeout(told);
      told = setTimeout(() => { button.textContent = button.dataset.label; status.textContent = ""; }, 2600);
    } catch {
      const box = document.createElement("textarea");
      box.readOnly = true;
      box.value = value;
      status.replaceChildren(box);
      box.select();
    }
  };
  return {
    generate: args => generate({ ...args, schools: args.schools || (args.school ? [args.school] : []) }),
    call,
    drawing: () => drawing,
    async open(params) {
      if (params) {
        const parsed = read(params, schools);
        const id = ++version;
        await palette.restore(parsed);
        if (id !== version) return;
        options = parsed;
        handmade = undefined;
        decide(byName(options) ? "name" : "hand");
        touched = true;
      }
      update();
    }
  };
}

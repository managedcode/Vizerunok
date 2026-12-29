import { engine } from "./engine.js";
import { download } from "./files.js";
import { laid, latest, preview, render, repeated } from "./render.js";
import { automatic, fits, layoutOf, layouts, normalize } from "./designer.js";
import { find, split } from "./search.js";
import { palettePicker, themes } from "./palette.js";
import { passport } from "./passport.js";
import { shareCards } from "./card.js";
import { choices, defaults, fragment, generate as ask, remember } from "./pattern.js";
import { home } from "./place.js";
import { fitted, soft } from "./field.js";

const $ = id => document.getElementById(id);
const field = $("name"), fit = fitted(field);
const status = $("status");
const radios = group => [...document.getElementsByName(group)];
const error = () => { status.textContent = status.dataset.error; };
/** Nothing but the format is set, so the name alone makes the pattern. */
const byName = options => !options.schools.length && Object.keys(defaults).every(key => key === "shape" || options[key] === defaults[key]);

function read(params, schools) {
  const values = { ...defaults, schools: [] };
  const keys = (params.get("school") || "").split(/[ +]/);
  values.schools = [...new Set(keys.filter(key => Object.hasOwn(schools, key)))].slice(0, 5);
  for (const key of ["shape", "figure"]) if (radios(key).some(r => r.value === params.get(key))) values[key] = params.get(key);
  if (params.get("style") === "natural") values.style = "natural";
  const variation = Number(params.get("variation")), size = Number(params.get("size"));
  if (Number.isInteger(variation) && variation > 0 && variation < 10000) values.variation = variation;
  if ([2, 3, 4].includes(size)) values.size = size;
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
    if (params.get(key)) values[key] = automatic[key].includes(params.get(key)) ? params.get(key) : Number(params.get(key));
  }
  for (const [key, allowed] of Object.entries(choices)) {
    if (allowed.includes(params.get(key))) values[key] = params.get(key);
  }
  if (["true", "false"].includes(params.get("invent"))) values.invent = params.get("invent") === "true";
  return normalize(values);
}

/** The mix as it lies on the cloth, and the window with all the ornaments. */
function picker(schools, select) {
  const window = $("ornaments"), shelf = $("picker"), seek = $("seek"), slots = $("mix-slots");
  let mix = [], slot = 0, buttons, index;
  const face = (key, size) => Object.assign(new Image(size, size), { src: home + "schools/" + key + ".png", alt: "", loading: "lazy", decoding: "async" });

  /** The shelves are filled when somebody opens them for the first time. */
  function fill() {
    buttons = new Map(Object.entries(schools).map(([key, school]) => {
      const button = Object.assign(document.createElement("button"), { type: "button", value: key });
      button.append(face(key, 200), school.title);
      return [key, button];
    }));
    shelf.replaceChildren(...buttons.values());
    shelf.onclick = ({ target }) => {
      const key = target.closest("button")?.value;
      if (!key) return;
      window.close();
      if (!mix.includes(key)) select(mix.toSpliced(slot, 1, key));
    };
  }
  async function search() {
    index ??= fetch(home + "search.json").then(r => r.json()).then(data => Object.entries(data).map(([key, fields]) => [key, fields.map(split)]));
    const query = seek.value.trim();
    const keys = query ? find(await index, query).keys.filter(key => buttons.has(key)) : [...buttons.keys()];
    if (query !== seek.value.trim()) return;
    shelf.replaceChildren(...keys.map(key => buttons.get(key)));
    $("nothing").hidden = keys.length > 0;
    window.scrollTop = 0;
  }
  function open(place) {
    slot = place;
    if (!buttons) fill();
    if (seek.value) { seek.value = ""; search(); }
    for (const [key, button] of buttons) button.setAttribute("aria-pressed", mix.includes(key));
    $("lead").hidden = !(slot > 0 && slot < mix.length);
    window.showModal();
    window.scrollTop = 0;
    $("ornaments-title").focus();
  }
  seek.oninput = search;
  $("lead").onclick = () => { window.close(); select([mix[slot], ...mix.filter((_, i) => i !== slot)]); };

  slots.onclick = ({ target }) => {
    const button = target.closest("button");
    if (!button) return;
    const place = Number(button.value);
    if (button.className === "drop") select(mix.filter((_, i) => i !== place)); else open(place);
  };
  return keys => {
    if (mix.join() === keys.join() && slots.children.length) return;
    mix = keys;
    const { add, change, remove } = slots.dataset;
    slots.replaceChildren(...mix.map((key, i) => {
      const place = document.createElement("div"), button = Object.assign(document.createElement("button"), { type: "button", value: i, title: change + ": " + schools[key].title });
      button.append(face(key, 200), Object.assign(document.createElement("span"), { textContent: soft(schools[key].title) }));
      place.append(button);
      if (mix.length > 1) {
        const drop = Object.assign(document.createElement("button"), { type: "button", value: i, className: "drop", textContent: "×" });
        drop.ariaLabel = drop.title = remove + ": " + schools[key].title;
        place.append(drop);
      }
      return place;
    }), ...(mix.length < 5 ? [Object.assign(document.createElement("button"), { type: "button", value: mix.length, className: "add", textContent: "+", title: add, ariaLabel: add })] : []));
  };
}

/** How wide the picture on the page is, in real pixels. */
const VIEW = 1200;
const wide = shape => shape === "card" ? 2 * VIEW : VIEW;
function show(drawing) {
  const { options } = drawing, canvas = laid(drawing.unit, options.size), tile = options.shape === "tile";
  let view = $("result").querySelector("canvas");
  const long = canvas.width > 6 * canvas.height, width = long ? canvas.width : wide(options.shape);
  const height = Math.round(width * canvas.height / canvas.width);
  if (view?.height !== height || view.width !== width) {
    view = Object.assign(document.createElement("canvas"), { width, height });
    view.setAttribute("role", "img");
    // The ready-made picture of the same name stays until the drawn one covers it.
    const still = $("result").querySelector("img");
    if (still?.naturalWidth && height === width && !tile) view.getContext("2d").drawImage(still, 0, 0, width, height);
    $("result").replaceChildren(view);
  }
  view.setAttribute("aria-label", canvas.getAttribute("aria-label"));
  $("result").dataset.shape = options.shape;
  // A strip is moved sideways, with a finger or with the arrow keys.
  $("result").tabIndex = long ? 0 : -1;
  preview(view, canvas, tile);
}

export async function start(lang, schools, syncLanguage, fail) {
  const uk = lang === "uk";
  let options = { ...defaults, schools: [] };
  let call, drawing, version = 0, touched = false, timer, told, last = {};
  const ready = await new Promise(resolve => {
    call = engine(() => resolve(true), () => { fail(); resolve(false); });
  });
  if (!ready) return;
  const share = shareCards();
  const palette = palettePicker(call, uk, change);
  const choose = picker(schools, selected => change({ ...pinned(), schools: selected }));

  /** The size only lays the same picture more often, so it needs no new drawing. */
  async function generate(o) {
    const { size, ...rest } = o, key = JSON.stringify(rest);
    if (last.key !== key) last = { key, result: await ask(call, uk, o) };
    return last.result;
  }

  const draw = latest(async (o, newest) => {
    try {
      const result = await generate(o), across = wide(o.shape) / o.size, old = drawing;
      const title = result.keys.map(key => schools[key].title).join(" + ");
      const same = old?.svg === result.svg && old.across === across;
      drawing = { ...result, options: o, title, across, unit: same ? old.unit : await render(result.svg, title + ", " + o.name, wide(o.shape), o.size) };
    } catch {
      return error();
    }
    show(drawing);
    if (!newest()) return;
    palette.update(o, schools[drawing.key].palette);
    choose(drawing.keys);
    const layout = layoutOf(drawing);
    for (const input of radios("layout")) {
      input.checked = input.value === layout;
      input.disabled = !fits(input.value, o.shape);
    }
    $("by-name").textContent = drawing.summary;
    $("actions").disabled = false;
    remember(o);
    clearTimeout(timer);
    timer = setTimeout(settle, 400, drawing);
  });

  /** The hand has stopped: tell the rest of the page. */
  function settle(now) {
    if (drawing !== now) return;
    passport(now, schools, uk);
    const { name, calm, roundness } = now.options;
    document.dispatchEvent(new CustomEvent("pattern", { detail: { name: name || now.title, key: now.key, land: schools[now.key].land, calm, roundness } }));
  }

  /** The picture for a file or a card, in full size. It is drawn only when somebody asks for it. */
  async function finished() {
    const now = drawing, { size, name } = now.options;
    return { ...now, svg: repeated(now.svg, size), canvas: laid(await render(now.svg, now.title + ", " + name, 2160, size), size) };
  }

  /** From here on the visitor decides, starting from the mix that the name has made. */
  const pinned = () => options.schools.length || !drawing ? {} : { schools: drawing.keys, scheme: options.scheme || drawing.scheme };

  function change(delta) {
    touched = true;
    options = normalize({ ...options, ...delta });
    update();
  }

  function update() {
    version++;
    const typed = field.value.trim();
    fit();
    const name = typed || field.placeholder;
    syncLanguage(typed || touched ? fragment({ name, ...options }) : "");
    status.textContent = "";
    const lines = options.style === "natural" ? "natural" : options.roundness >= .5 ? "round" : "sharp";
    for (const [key, value] of [["shape", options.shape], ["figure", options.figure], ["scale", options.size], ["lines", lines]])
      radios(key).find(r => r.value === String(value)).checked = true;
    $("use").textContent = radios("shape").find(r => r.checked).dataset.use;
    $("reset").hidden = byName(options);
    draw({ ...options, name });
  }

  $("editor").addEventListener("change", ({ target: { name, value } }) => {
    if (name === "shape") change({ shape: value });
    else if (name === "layout") change({ ...pinned(), ...layouts[value], grid: null });
    else if (name === "scale") change({ size: Number(value) });
    else if (name === "figure") change({ ...pinned(), figure: value });
    else if (name === "lines") change({ style: value === "natural" ? "natural" : "abstract", roundness: value === "round" ? 1 : 0 });
  });
  // On a phone the music button stays away while the generator is on the screen, so it covers no choice.
  new IntersectionObserver(([{ isIntersecting }]) => document.body.classList.toggle("making", isIntersecting), { rootMargin: "0px 0px -50% 0px" }).observe($("editor"));
  // A mouse drags the strip along; a finger scrolls it by itself.
  $("result").addEventListener("pointermove", event => { if (event.pointerType === "mouse" && event.buttons === 1) event.currentTarget.scrollLeft -= event.movementX; });
  $("remix").onclick = () => change({ variation: 1 + Math.floor(Math.random() * 9999) });
  $("reset").onclick = () => { palette.close(); options = { ...defaults, schools: [], shape: options.shape }; update(); $("remix").focus({ preventScroll: true }); };
  $("share-button").onclick = async () => { const { options: { name }, summary, canvas } = await finished(); share({ name, summary, picture: canvas }); };
  $("settings").onsubmit = event => event.preventDefault();
  for (const button of $("actions").querySelectorAll("[data-save]")) button.onclick = () => finished().then(file => download(file, button.dataset.save)).catch(error);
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
        // Somebody has typed a name meanwhile: the wheel shuts unless they have opened it.
        if (id !== version) { if (!options.color) palette.close(); return; }
        options = parsed;
        touched = true;
      }
      update();
    }
  };
}

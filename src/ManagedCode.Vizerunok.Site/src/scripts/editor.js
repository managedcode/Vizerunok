import { download, engine } from "./engine.js";
import { latest, preview, render } from "./render.js";
import { automatic, designer, normalize } from "./designer.js";
import { palettePicker, themes } from "./palette.js";
import { passport } from "./passport.js";
import { shareCards } from "./card.js";
import { home } from "./place.js";

const $ = id => document.getElementById(id);
const field = $("name");
const status = $("status");
const defaults = { style: "abstract", shape: "cover", figure: "any", roundness: 0, calm: 0,
  theme: "traditional", color: "", harmony: "", ground: "", ...automatic };
const groups = ["shape", "figure"];
const radios = group => [...document.getElementsByName(group)];
const error = () => { status.textContent = status.dataset.error; };
/** Nothing but the format is set, so the name alone makes the pattern. */
const byName = options => !options.schools.length && Object.keys(defaults).every(key => key === "shape" || options[key] === defaults[key]);

function read(params, schools) {
  const values = { ...defaults, schools: [] };
  const keys = (params.get("school") || "").split(/[ +]/);
  values.schools = [...new Set(keys.filter(key => Object.hasOwn(schools, key)))].slice(0, 3);
  for (const key of groups) {
    if (radios(key).some(r => r.value === params.get(key))) values[key] = params.get(key);
  }
  if (params.get("style") === "natural") values.style = "natural";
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
  return normalize(values);
}

function fragment({ schools, ...options }) {
  const params = new URLSearchParams();
  if (schools.length) params.set("school", schools.join("+"));
  for (const [key, value] of Object.entries(options)) {
    if (value !== defaults[key] && value !== "" && value != null) params.set(key, value);
  }
  return "#" + params;
}

function picker(schools, select, open) {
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
  $("choose").onclick = () => open($("ornaments"));
  $("auto").onclick = () => select([]);
  return (selected, keys) => {
    $("auto").setAttribute("aria-pressed", !selected.length);
    for (const button of buttons) {
      const order = selected.indexOf(button.value);
      button.setAttribute("aria-pressed", order >= 0);
      button.dataset.order = order + 1;
      button.disabled = order < 0 && selected.length >= 3;
      button.onclick = () => select(order >= 0 ? selected.filter(k => k !== button.value) : [...selected, button.value]);
    }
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

/** The windows show the pattern while it changes. "Cancel" and Escape bring back what was there before. */
function windows(remember, restore) {
  let drawing, before;
  const dialogs = [...document.querySelectorAll(".bench")];
  const copy = dialog => { if (drawing) preview(dialog.querySelector(".live"), drawing.canvas); };
  for (const dialog of dialogs) {
    dialog.addEventListener("cancel", () => { dialog.returnValue = "cancel"; });
    dialog.addEventListener("close", () => { if (dialog.returnValue === "cancel") restore(before); });
  }
  return {
    open(dialog) {
      before = remember();
      dialog.returnValue = "";
      dialog.showModal();
      dialog.querySelector("h2").focus();
      dialog.querySelector(".bench-body").scrollTop = 0;
      copy(dialog);
    },
    draw(next) {
      drawing = next;
      const front = dialogs.find(dialog => dialog.open);
      if (front) copy(front);
      return front;
    }
  };
}

function show(drawing) {
  const { canvas, scheme } = drawing;
  const canRepeat = ["repeat", "bands"].includes(scheme);
  $("tiling").hidden = !canRepeat;
  if (!canRepeat) $("repeat").checked = false;
  let view = $("result").querySelector("canvas");
  const height = Math.round(1440 * canvas.height / canvas.width);
  if (view?.height !== height) {
    view = Object.assign(document.createElement("canvas"), { width: 1440, height });
    view.setAttribute("role", "img");
    $("result").replaceChildren(view);
  }
  view.setAttribute("aria-label", canvas.getAttribute("aria-label"));
  preview(view, canvas, $("repeat").checked ? 3 : 1);
}

export async function start(lang, schools, syncLanguage, fail) {
  const uk = lang === "uk";
  let options = { ...defaults, schools: [] };
  let call, drawing, version = 0, touched = false, timer, handmade;
  const ready = await new Promise(resolve => {
    call = engine(() => resolve(true), () => { fail(); resolve(false); });
  });
  if (!ready) return;
  const share = shareCards();
  const bench = windows(() => ({ ...options, schools: [...options.schools] }), before => { options = before; update(); });
  const palette = palettePicker(call, uk, change, bench.open);
  const design = designer(generate, change, bench.open);
  const choose = picker(schools, selected => change({ schools: selected }), bench.open);

  async function generate(o) {
    const { name, schools: keys, shape, style, figure, roundness, calm, theme, color,
      scheme, grid, variety, arrangement, harmony, ground } = o;
    const fields = await call("Generate", name, keys, shape, style, figure, roundness, calm, theme, color, uk,
      { scheme, grid, variety, arrangement, harmony, ground });
    const [svg, key, story] = fields;
    return { svg, key, story, results: fields.slice(3, 8), scheme: fields[8], grid: fields[9],
      variety: fields[10], arrangement: fields[11], keys: fields.slice(12) };
  }

  const draw = latest(async (o, last) => {
    try {
      const result = await generate(o);
      const title = result.keys.map(key => schools[key].title).join(" + ");
      drawing = { ...result, options: o, title, canvas: await render(result.svg, title + ", " + o.name, 1080) };
    } catch {
      return error();
    }
    // While a finger is still moving, only the picture in front and the colours follow it.
    if (!bench.draw(drawing)) show(drawing);
    palette.update(o, schools[drawing.key].palette);
    clearTimeout(timer);
    if (!last()) return;
    choose(o.schools, drawing.keys);
    $("by-name").textContent = o.name + " → " + drawing.title;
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
  }

  function update() {
    version++;
    const typed = field.value.trim();
    const name = typed || field.placeholder;
    syncLanguage(typed || touched ? fragment({ name, ...options }) : "");
    status.textContent = "";
    for (const key of groups) radios(key).find(r => r.value === options[key]).checked = true;
    $("use").textContent = radios("shape").find(r => r.checked).dataset.use;
    $("natural").checked = options.style === "natural";
    $("roundness").value = Math.round(options.roundness * 100);
    $("richness").value = Math.round((1 - options.calm) * 100);
    draw({ ...options, name });
  }

  $("settings").oninput = ({ target }) => {
    if (target.id === "repeat") show(drawing);
    else if (target.name === "way") {
      const { shape } = options;
      if (target.value === "name") handmade = options;
      options = normalize(target.value === "name" ? { ...defaults, schools: [], shape } : { ...options, ...handmade, shape });
      decide(target.value);
      update();
    }
    else if (target.id === "richness") change({ calm: (100 - Number(target.value)) / 100 });
    else if (target.id === "roundness") change({ roundness: Number(target.value) / 100 });
    else if (target.name === "figure") change({ figure: target.value, roundness: target.value === "round" ? 1 : 0 });
    else if (target.name === "shape") change({ shape: target.value, ...(target.value === "tile" ? automatic : {}) });
    else if (target.id === "natural") change({ style: target.checked ? "natural" : "abstract" });
  };
  $("share-button").onclick = () => share({ name: drawing.options.name, title: drawing.title, picture: drawing.canvas });
  for (const id of ["download", "png"]) $(id).onclick = () => download(drawing, call, id === "png").catch(error);
  $("link").onclick = async () => {
    const value = location.href.split("#")[0] + fragment({ name: drawing.options.name, ...options });
    try {
      await navigator.clipboard.writeText(value);
      status.textContent = status.dataset.copied;
    } catch {
      const box = document.createElement("textarea");
      box.readOnly = true;
      box.value = value;
      status.replaceChildren(box);
      box.select();
    }
  };
  return {
    generate: args => generate({ ...defaults, ...args, schools: args.schools || (args.school ? [args.school] : []) }),
    call,
    repeat: generate,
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
        $("repeat").checked = false;
      }
      update();
    }
  };
}

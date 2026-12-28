import { download, engine } from "./engine.js";
import { preview, render } from "./render.js";
import { automatic, designer, normalize } from "./designer.js";
import { palettePicker, themes } from "./palette.js";
import { passport } from "./passport.js";
import { shareCards } from "./card.js";

const $ = id => document.getElementById(id);
const field = $("name");
const status = $("status");
const defaults = { style: "abstract", shape: "cover", figure: "any", roundness: 0, calm: 0,
  theme: "traditional", color: "", harmony: "", ground: "", ...automatic };
const groups = ["shape", "figure"];
const radios = group => [...document.getElementsByName(group)];
const error = () => { status.textContent = status.dataset.error; };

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
    if (value !== "" && value != null) params.set(key, value);
  }
  return "#" + params;
}

function picker(schools, select, open) {
  const buttons = [];
  for (const card of document.querySelectorAll("#schools .card")) {
    const button = document.createElement("button");
    button.type = "button";
    button.value = card.dataset.school;
    button.append(card.querySelector("img").cloneNode(), schools[button.value].title);
    buttons.push(button);
  }
  $("picker").append(...buttons);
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
    $("chosen").replaceChildren(...keys.map(key => {
      const part = document.createElement("i");
      part.style.cssText = 'flex:1;background:url("schools/' + key + '.svg") center/72px';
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
      for (const dialog of dialogs) if (dialog.open) copy(dialog);
    }
  };
}

function show(drawing) {
  const { canvas, scheme } = drawing;
  const canRepeat = ["repeat", "bands"].includes(scheme);
  $("tiling").hidden = !canRepeat;
  if (!canRepeat) $("repeat").checked = false;
  const output = $("result");
  if (!$("repeat").checked) return output.replaceChildren(canvas);
  const grid = canvas.cloneNode();
  preview(grid, canvas, 3);
  output.replaceChildren(grid);
}

export async function start(lang, schools, syncLanguage, fail) {
  const uk = lang === "uk";
  let options = { ...defaults, schools: [] };
  let call, drawing, version = 0, timer, touched = false;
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
    const create = chosen => call("Generate", name, chosen, shape, style, figure, roundness, calm, theme, color, uk,
      { scheme, grid, variety, arrangement, harmony, ground });
    let fields = await create(keys);
    // A name may lead to an ornament that the atlas does not show: the name then picks one that it does.
    if (!Object.hasOwn(schools, fields[1])) {
      const shown = Object.keys(schools);
      const sum = [...name].reduce((hash, letter) => (hash * 31 + letter.codePointAt(0)) >>> 0, 7);
      fields = await create([shown[sum % shown.length]]);
    }
    const [svg, key, story] = fields;
    return { svg, key, story, results: fields.slice(3, 8), scheme: fields[8], grid: fields[9],
      variety: fields[10], arrangement: fields[11], keys: fields.slice(12) };
  }

  async function draw(o, id) {
    const result = await generate(o);
    if (id !== version) return;
    const title = result.keys.map(key => schools[key].title).join(" + ");
    const canvas = await render(result.svg, title + ", " + o.name);
    if (id !== version) return;
    drawing = { ...result, options: o, title, canvas };
    document.dispatchEvent(new CustomEvent("pattern", { detail: { name: o.name || title, key: result.key, calm: o.calm, roundness: o.roundness } }));
    show(drawing);
    choose(options.schools, drawing.keys);
    palette.update(o, schools[drawing.key].palette);
    design(drawing);
    bench.draw(drawing);
    passport(drawing, schools, uk);
    $("actions").disabled = false;
    $("editor").removeAttribute("aria-busy");
  }

  function change(delta) {
    touched = true;
    options = normalize({ ...options, ...delta });
    update();
  }

  function update() {
    clearTimeout(timer);
    const id = ++version;
    const typed = field.value.trim();
    const name = typed || field.placeholder;
    syncLanguage(typed || touched ? fragment({ name, ...options }) : "");
    $("actions").disabled = true;
    status.textContent = "";
    for (const key of groups) radios(key).find(r => r.value === options[key]).checked = true;
    $("natural").checked = options.style === "natural";
    $("roundness").value = Math.round(options.roundness * 100);
    $("richness").value = Math.round((1 - options.calm) * 100);
    $("editor").setAttribute("aria-busy", "true");
    timer = setTimeout(() => draw({ ...options, name }, id).catch(error), 30);
  }

  $("settings").oninput = ({ target }) => {
    if (target.id === "repeat") show(drawing);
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
        touched = true;
        $("repeat").checked = false;
      }
      update();
    }
  };
}

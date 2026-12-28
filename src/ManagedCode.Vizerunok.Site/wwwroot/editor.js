import { download, engine } from "./engine.js";
import { preview, picture, render, svgUrl } from "./render.js";
import { automatic, designer, normalize } from "./designer.js";
import { palettePicker, themes } from "./palette.js";
import { passport } from "./passport.js";
import { shareCards } from "./card.js";

const $ = id => document.getElementById(id);
const field = $("name");
const status = $("status");
const defaults = { style: "abstract", shape: "cover", figure: "any", roundness: 0, calm: 0,
  theme: "traditional", color: "", harmony: "", ground: "", ...automatic };
const groups = ["style", "shape", "figure"];
const radios = group => [...document.getElementsByName(group)];
const error = () => { status.textContent = status.dataset.error; };

function read(params, schools) {
  const values = { ...defaults, schools: [] };
  const keys = (params.get("school") || "").split(/[ +]/);
  values.schools = [...new Set(keys.filter(key => Object.hasOwn(schools, key)))].slice(0, 3);
  for (const key of groups) {
    if (radios(key).some(r => r.value === params.get(key))) values[key] = params.get(key);
  }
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

function picker(schools, select) {
  const buttons = [];
  for (const region of document.querySelectorAll(".region")) {
    const title = region.querySelector("h3").cloneNode(true);
    const group = document.createElement("div");
    for (const card of region.querySelectorAll(".card")) {
      const key = card.dataset.school;
      const button = document.createElement("button");
      button.value = key;
      button.append(card.querySelector("img").cloneNode(), schools[key].title);
      buttons.push(button);
      group.append(button);
    }
    $("picker").append(title, group);
  }
  $("choose").onclick = () => $("ornaments").showModal();
  $("auto").onclick = () => { select([]); $("ornaments").close(); };
  return (selected, lead) => {
    for (const button of buttons) {
      const chosen = selected.includes(button.value);
      button.setAttribute("aria-pressed", chosen);
      button.disabled = !chosen && selected.length >= 3;
      button.onclick = () => select(chosen ? selected.filter(k => k !== button.value) : [...selected, button.value]);
    }
    for (const host of [$("chips"), $("mix-chips")]) {
      host.replaceChildren(...selected.map(key => {
        const chip = document.createElement("button");
        chip.textContent = schools[key].title + " ×";
        chip.onclick = () => select(selected.filter(k => k !== key));
        return chip;
      }));
    }
    if (!selected.length && lead) {
      const title = document.createElement("em");
      title.textContent = schools[lead].title;
      $("chips").append(title);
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

export async function start(lang, schools, syncLanguage, fail, resetExample) {
  const uk = lang === "uk";
  let options = { ...defaults, schools: [] };
  let call, drawing, version = 0, timer;
  const ready = await new Promise(resolve => {
    call = engine(() => resolve(true), () => { fail(); resolve(false); });
  });
  if (!ready) return;
  const share = shareCards();
  const palette = palettePicker(call, uk, change);
  const design = designer(generate, schools, change);
  const choose = picker(schools, selected => {
    if (!selected.length && !field.value.trim()) field.value = field.placeholder;
    change({ schools: selected });
  });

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

  async function print(o, shape) {
    const { svg } = await generate({ ...o, ...automatic, shape });
    const url = svgUrl(svg);
    try { return await picture(url, ""); }
    catch (e) { URL.revokeObjectURL(url); throw e; }
  }

  async function draw(o, id) {
    const result = await generate(o);
    if (id !== version) return;
    const title = result.keys.map(key => schools[key].title).join(" · ");
    const [canvas, tile, strip] = await Promise.all([
      render(result.svg, title + " · " + o.name), print(o, "tile"), print(o, "strip")
    ]);
    const old = id === version ? drawing : { tile, strip };
    if (old) for (const image of [old.tile, old.strip]) URL.revokeObjectURL(image.src);
    if (id !== version) return;
    drawing = { ...result, options: o, title, canvas, tile, strip };
    show(drawing);
    choose(options.schools, drawing.key);
    palette.update(o, schools[drawing.key].palette);
    design(drawing);
    passport(drawing, schools, uk);
    $("actions").disabled = false;
    $("design").disabled = false;
    $("editor").removeAttribute("aria-busy");
  }

  function change(delta) {
    options = normalize({ ...options, ...delta });
    update();
  }

  function update() {
    clearTimeout(timer);
    const id = ++version;
    const name = field.value.trim();
    const lead = options.schools[0];
    const active = !!(name || lead);
    syncLanguage(active ? fragment({ name, ...options }) : "");
    $("clear").hidden = !active;
    document.body.classList.toggle("active", active);
    $("actions").disabled = $("design").disabled = true;
    status.textContent = "";
    if (!active) {
      $("passport").hidden = true;
      $("editor").removeAttribute("aria-busy");
      return;
    }
    field.placeholder = schools[lead]?.label || "";
    for (const key of groups) {
      const radio = radios(key).find(r => r.value === options[key]);
      radio.checked = true;
      if (key !== "style") $(key + "-name").textContent = radio.ariaLabel;
    }
    $("roundness").value = Math.round(options.roundness * 100);
    $("richness").value = Math.round((1 - options.calm) * 100);
    choose(options.schools, lead || drawing?.key);
    $("editor").setAttribute("aria-busy", "true");
    const o = { ...options, name: name || schools[lead].label };
    timer = setTimeout(() => draw(o, id).catch(error), 30);
  }

  $("clear").onclick = () => {
    field.value = "";
    $("repeat").checked = false;
    change({ ...defaults, schools: [] });
    resetExample();
    field.focus({ preventScroll: true });
  };
  $("settings").oninput = ({ target }) => {
    if (target.id === "repeat") show(drawing);
    else if (target.id === "richness") change({ calm: (100 - Number(target.value)) / 100 });
    else if (target.id === "roundness") change({ roundness: Number(target.value) / 100 });
    else if (target.name === "figure") change({ figure: target.value, roundness: target.value === "round" ? 1 : 0 });
    else if (target.name === "shape") change({ shape: target.value, ...(target.value === "tile" ? automatic : {}) });
    else change({ style: target.value });
  };
  $("share-button").onclick = () => share({ ...drawing, name: drawing.options.name });
  for (const id of ["download", "png"]) $(id).onclick = () => download(drawing, call, id === "png").catch(error);
  for (const id of ["link", "svg", "cli"]) {
    $(id).onclick = async () => {
      const value = id === "link" ? location.href.split("#")[0] + fragment({ ...options, name: field.value.trim() })
        : id === "svg" ? drawing.svg : $("command").textContent;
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
  }
  return {
    generate: args => generate({ ...defaults, ...args, schools: args.schools || (args.school ? [args.school] : []) }),
    call,
    async open(params) {
      if (params) {
        const parsed = read(params, schools);
        const id = ++version;
        await palette.restore(parsed);
        if (id !== version) return;
        options = parsed;
        $("repeat").checked = false;
      }
      if (!field.value.trim() && !options.schools.length) {
        options = { ...defaults, schools: [] };
        resetExample();
      }
      update();
    }
  };
}

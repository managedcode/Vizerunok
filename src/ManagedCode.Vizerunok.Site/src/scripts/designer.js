import { fade, picture, preview, svgUrl } from "./render.js";

const $ = id => document.getElementById(id);
export const automatic = { scheme: "", grid: null, variety: null, arrangement: "" };
const radios = key => [...document.getElementsByName(key)];
const allowed = (key, value) => radios(key).some(input => input.value === String(value));
const rectangle = shape => shape === "card" || shape === "strip";

function valid(o) {
  const repeat = o.scheme === "repeat" || (!o.scheme && (o.arrangement || (o.grid && !rectangle(o.shape))));
  if (rectangle(o.shape) && o.scheme && !["letters", "bands", "repeat"].includes(o.scheme)) return false;
  if (o.scheme === "letters") return !o.grid && !o.variety && !o.arrangement;
  if (o.variety && o.variety < o.schools.length) return false;
  if (o.arrangement && (!repeat || (o.grid % 2 === 1 && o.arrangement !== "straight"))) return false;
  return !(repeat && o.grid === 1 && o.schools.length > 1 && !rectangle(o.shape));
}

export function normalize(o) {
  for (const key of Object.keys(automatic)) {
    if (!allowed(key, o[key])) o[key] = automatic[key];
  }
  if (o.scheme && rectangle(o.shape) && !["letters", "bands", "repeat"].includes(o.scheme)) Object.assign(o, automatic);
  if (o.scheme === "letters") Object.assign(o, automatic, { scheme: "letters" });
  if (o.variety < o.schools.length) o.variety = null;
  if (!valid(o)) o.arrangement = "";
  if (!valid(o)) o.grid = null;
  return o;
}

async function sample(canvas, svg) {
  const url = svgUrl(svg);
  try {
    const image = await picture(url, "");
    const size = canvas.width, scale = Math.min(size / image.naturalWidth, size / image.naturalHeight);
    const width = image.naturalWidth * scale, height = image.naturalHeight * scale;
    fade(canvas, ctx => ctx.drawImage(image, (size - width) / 2, (size - height) / 2, width, height), 240);
  } finally {
    URL.revokeObjectURL(url);
  }
}

/** Every choice of the layout is a picture of the same pattern, built in that way. */
export function designer(generate, change) {
  const panel = $("designer");
  let drawing, version = 0;
  function selection(key, value) {
    const { options, scheme } = drawing;
    if (key === "scheme" && (!value || value === "letters")) return { ...automatic, scheme: value };
    const delta = { [key]: key === "grid" || key === "variety" ? Number(value) || null : value };
    if (key === "grid" && value && !options.scheme && options.shape === "cover") delta.scheme = scheme;
    if (key === "scheme" && value !== "repeat" || key === "grid" && value % 2 && options.arrangement !== "straight")
      delta.arrangement = "";
    return delta;
  }
  async function show() {
    const id = ++version;
    if (!drawing || panel.hidden) return;
    const { options } = drawing;
    const jobs = [];
    for (const key of Object.keys(automatic)) {
      $(key).hidden = key === "arrangement" && drawing.scheme !== "repeat" || key !== "scheme" && drawing.scheme === "letters";
      for (const input of radios(key)) {
        const next = { ...options, ...selection(key, input.value) };
        input.checked = input.value === String(options[key] || "");
        input.disabled = input.parentElement.hidden = !valid(next);
        const canvas = input.parentElement.querySelector("canvas");
        if (canvas && !input.disabled && !$(key).hidden) jobs.push([canvas, next]);
      }
    }
    for (const [canvas, next] of jobs) {
      const { svg } = await generate(next);
      if (id !== version || panel.hidden) return;
      await sample(canvas, svg);
      if (id !== version) return;
    }
  }
  panel.addEventListener("open", show);
  panel.onchange = event => {
    const { name, value } = event.target;
    if (Object.hasOwn(automatic, name)) change(selection(name, value));
  };
  return result => {
    drawing = result;
    const label = radios("scheme").find(input => input.value === result.scheme)?.parentElement.textContent.trim();
    $("design-name").textContent = label || "";
    preview($("design-face"), result.canvas);
    show();
  };
}

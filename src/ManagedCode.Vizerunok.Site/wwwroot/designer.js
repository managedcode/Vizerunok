import { render, preview } from "./render.js";

const $ = id => document.getElementById(id);
export const automatic = { scheme: "", grid: null, variety: null, arrangement: "" };
const radios = key => [...document.getElementsByName(key)];
const allowed = (key, value) => radios(key).some(input => input.value === String(value));
const rectangle = shape => shape === "card" || shape === "strip";

function valid(o) {
  const repeat = o.scheme === "repeat" || (!o.scheme && (o.arrangement || (o.grid && !rectangle(o.shape))));
  if (rectangle(o.shape) && o.scheme && !["bands", "repeat"].includes(o.scheme)) return false;
  if (o.variety && o.variety < o.schools.length) return false;
  if (o.arrangement && (!repeat || (o.grid % 2 === 1 && o.arrangement !== "straight"))) return false;
  return !(repeat && o.grid === 1 && o.schools.length > 1 && !rectangle(o.shape));
}

export function normalize(o) {
  if (o.shape === "badge") return Object.assign(o, automatic);
  for (const key of Object.keys(automatic)) {
    if (!allowed(key, o[key])) o[key] = automatic[key];
  }
  if (o.scheme && rectangle(o.shape) && !["bands", "repeat"].includes(o.scheme)) Object.assign(o, automatic);
  if (o.variety < o.schools.length) o.variety = null;
  if (!valid(o)) o.arrangement = "";
  if (!valid(o)) o.grid = null;
  return o;
}

function motif(canvas, key, value, inks) {
  const ctx = canvas.getContext("2d");
  const grid = key === "grid" ? value : 4;
  const step = canvas.width / grid;
  ctx.fillStyle = inks[0];
  ctx.fillRect(0, 0, canvas.width, canvas.height);
  for (let y = 0; y < grid; y++) {
    for (let x = -1; x <= grid; x++) {
      const index = key === "variety" ? (grid * y + x + 4) % value : 0;
      ctx.save();
      ctx.translate((x + .5 + (value === "brick" && y % 2 ? .5 : 0)) * step, (y + .5) * step);
      const size = value === "checkerboard" && (x + y) % 2 ? .25 : .44;
      ctx.scale(step * size * (value === "mirror" && x % 2 ? -1 : 1), step * size);
      ctx.fillStyle = inks[1];
      ctx.fill(new Path2D(["M-1 -1L1 0L-1 1L-.5 0Z", "M0 -1L1 0L0 1L-1 0Z",
        "M-1 -.4H-.4V-1H.4V-.4H1V.4H.4V1H-.4V.4H-1Z", "M-.85 -.85H.85V.85H-.85Z"][index]));
      ctx.restore();
    }
  }
}

export function designer(generate, schools, change) {
  const dialog = $("designer");
  let drawing, version = 0;
  function selection(key, value) {
    const { options, scheme } = drawing;
    if (key === "scheme" && !value) return { ...automatic };
    const delta = { [key]: key === "grid" || key === "variety" ? Number(value) || null : value };
    if (key === "grid" && value && !options.scheme && options.shape === "cover") delta.scheme = scheme;
    if (key === "scheme" && value !== "repeat" || key === "grid" && value % 2 && options.arrangement !== "straight")
      delta.arrangement = "";
    return delta;
  }
  async function show() {
    const id = ++version;
    if (!drawing || !dialog.open) return;
    const { options, canvas, key: lead } = drawing;
    const typical = schools[lead].schemes;
    const inks = [...new Set(drawing.svg.match(/#[a-f0-9]{6}/gi))];
    preview(dialog.querySelector("canvas"), canvas);
    const labels = [];
    for (const key of Object.keys(automatic)) {
      $(key).hidden = key === "arrangement" && drawing.scheme !== "repeat";
      for (const input of radios(key)) {
        const { value } = input;
        const label = input.parentElement;
        const sample = label.querySelector("canvas");
        const next = { ...options, ...selection(key, value) };
        input.checked = value === String(options[key] || "");
        input.disabled = label.hidden = !valid(next);
        if (input.disabled || $(key).hidden) continue;
        if (value && value === String(drawing[key])) labels.push(label.textContent.trim());
        if (key === "scheme") {
          label.classList.toggle("typical-choice", typical.includes(value));
          const art = await generate(next);
          if (id !== version) return;
          const unit = await render(art.svg, "");
          if (id !== version) return;
          preview(sample, unit);
        } else if (value) motif(sample, key, value, inks);
        else preview(sample, canvas);
      }
    }
    $("resolved").textContent = labels.join(" · ") || document.querySelector('[name="shape"]:checked').ariaLabel;
  }
  $("design").onclick = () => { dialog.showModal(); show(); };
  dialog.onchange = event => {
    const { name, value } = event.target;
    change(selection(name, value));
  };
  return result => {
    drawing = result;
    $("design").hidden = result.options.shape === "badge";
    show();
  };
}

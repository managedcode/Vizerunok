import { latest } from "./render.js";

const $ = id => document.getElementById(id);
const buttons = [...$("themes").children];
export const themes = buttons.map(b => b.value);
const SIDES = { "monochrome": [], "analogous": [30], "complementary": [180], "split-complementary": [150, 210], "triadic": [120, 240] };

function toHex({ h, s, l }) {
  const a = s * Math.min(l, 1 - l);
  const channel = n => {
    const k = (n + h / 30) % 12;
    return Math.round(255 * (l - a * Math.max(-1, Math.min(k - 3, 9 - k, 1)))).toString(16).padStart(2, "0");
  };
  return "#" + channel(0) + channel(8) + channel(4);
}

function fromHex(hex) {
  const [r, g, b] = [1, 3, 5].map(i => parseInt(hex.slice(i, i + 2), 16) / 255);
  const max = Math.max(r, g, b), min = Math.min(r, g, b), l = (max + min) / 2, d = max - min;
  if (!d) return { h: 0, s: 0, l };
  const h = max === r ? ((g - b) / d + 6) % 6 : max === g ? (b - r) / d + 2 : (r - g) / d + 4;
  return { h: h * 60, s: d / (1 - Math.abs(2 * l - 1)), l };
}

// Several ink roles can share one colour: each colour is shown once.
function distinct(inks) {
  const kept = [];
  for (const ink of inks) {
    const rgb = [1, 3, 5].map(i => parseInt(ink.slice(i, i + 2), 16));
    if (!kept.some(other => other.rgb.reduce((sum, value, i) => sum + Math.abs(value - rgb[i]), 0) < 36)) kept.push({ ink, rgb });
  }
  return kept.map(item => item.ink);
}

/** The strips stay in place and change their colour and width, so the change can be smooth. */
function stripes(host, inks) {
  const colours = distinct(inks);
  while (host.children.length < 5) host.append(document.createElement("i"));
  [...host.children].forEach((strip, i) => {
    strip.style.flexGrow = colours[i] ? 1 : 0;
    strip.style.backgroundColor = colours[i] || colours.at(-1);
  });
}

export function palettePicker(call, uk, change, open) {
  const dialog = $("palettes"), disc = dialog.querySelector(".disc"), wheel = $("wheel");
  const knob = $("knob"), sides = [...disc.querySelectorAll(".side")], hex = $("hex"), light = $("light");
  let current, inks = null, colour = fromHex("#195bbb"), painted;
  const radio = name => dialog.querySelector('[name="' + name + '"]:checked').value;
  const pick = (name, value) => {
    const input = dialog.querySelector('[name="' + name + '"][value="' + value + '"]');
    if (input) input.checked = true;
  };

  function paint() {
    if (painted === colour.l) return;
    painted = colour.l;
    const ctx = wheel.getContext("2d"), r = wheel.width / 2, l = colour.l * 100;
    const hues = ctx.createConicGradient(-Math.PI / 2, r, r);
    for (let i = 0; i <= 24; i++) hues.addColorStop(i / 24, "hsl(" + i * 15 + " 100% " + l + "%)");
    ctx.fillStyle = hues;
    ctx.fillRect(0, 0, r * 2, r * 2);
    const grey = ctx.createRadialGradient(r, r, 0, r, r, r);
    grey.addColorStop(0, "hsl(0 0% " + l + "%)");
    grey.addColorStop(1, "hsl(0 0% " + l + "% / 0)");
    ctx.fillStyle = grey;
    ctx.fillRect(0, 0, r * 2, r * 2);
  }

  function put(node, h) {
    const angle = (h - 90) * Math.PI / 180, r = colour.s * 46;
    node.style.left = 50 + Math.cos(angle) * r + "%";
    node.style.top = 50 + Math.sin(angle) * r + "%";
    node.style.background = toHex({ ...colour, h: h % 360 });
  }

  function turn() {
    paint();
    put(knob, colour.h);
    const turns = SIDES[radio("count")] || [];
    sides.forEach((side, i) => {
      side.hidden = turns[i] === undefined;
      if (!side.hidden) put(side, colour.h + turns[i]);
    });
    light.value = Math.round(colour.l * 100);
    knob.setAttribute("aria-valuenow", Math.round(colour.h));
    knob.setAttribute("aria-valuetext", toHex(colour));
  }

  async function choose(primary, harmony, ground) {
    const values = await call("Palettes", { color: primary, uk });
    const found = [];
    for (let i = 0; i < values.length; i += 8) {
      found.push({ harmony: values[i], ground: values[i + 1], inks: values.slice(i + 2, i + 7), caption: values[i + 7] });
    }
    return found.find(item => item.harmony === harmony && item.ground === ground)
      || found.find(item => item.harmony === harmony);
  }

  const mix = latest(async primary => {
    const best = await choose(primary, radio("count"), radio("mood"));
    if (!best || !dialog.open) return;
    inks = best.inks;
    stripes($("own-inks"), inks);
    $("adjustment").textContent = best.caption;
    change({ theme: "traditional", color: primary, harmony: best.harmony, ground: best.ground });
  });
  function apply(typed = false) {
    const primary = toHex(colour);
    if (!typed) hex.value = primary;
    hex.classList.remove("wrong");
    turn();
    mix(primary);
  }

  function tab(custom) {
    $("custom").setAttribute("aria-pressed", custom);
    $("named").setAttribute("aria-pressed", !custom);
    $("generate").hidden = !custom;
    $("themes").hidden = custom;
  }
  $("custom").onclick = () => { tab(true); apply(); };
  $("named").onclick = () => tab(false);
  $("palette").onclick = () => {
    if (current?.color) {
      colour = fromHex(current.color);
      hex.value = current.color;
      pick("count", current.harmony);
      pick("mood", current.ground);
      turn();
      if (inks) stripes($("own-inks"), inks);
    }
    tab(!!current?.color);
    open(dialog);
  };
  for (const button of buttons) {
    button.onclick = () => { inks = null; change({ theme: button.value, color: "", harmony: "", ground: "" }); };
  }

  function drag(event) {
    const box = disc.getBoundingClientRect();
    const x = (event.clientX - box.left) / box.width - .5, y = (event.clientY - box.top) / box.height - .5;
    colour = { ...colour, h: (Math.atan2(y, x) * 180 / Math.PI + 450) % 360, s: Math.min(1, Math.hypot(x, y) / .46) };
    apply();
  }
  disc.onpointerdown = event => {
    event.preventDefault();
    disc.setPointerCapture(event.pointerId);
    knob.focus({ preventScroll: true });
    drag(event);
  };
  disc.onpointermove = event => { if (disc.hasPointerCapture(event.pointerId)) drag(event); };
  knob.onkeydown = event => {
    const step = { ArrowLeft: [-5, 0], ArrowRight: [5, 0], ArrowUp: [0, .05], ArrowDown: [0, -.05] }[event.key];
    if (!step) return;
    event.preventDefault();
    colour = { ...colour, h: (colour.h + step[0] + 360) % 360, s: Math.max(0, Math.min(1, colour.s + step[1])) };
    apply();
  };
  light.oninput = () => { colour = { ...colour, l: light.value / 100 }; apply(); };
  hex.oninput = () => {
    const text = hex.value.trim().replace(/^#/, "");
    const full = /^[0-9a-f]{3}$/i.test(text) ? [...text].map(c => c + c).join("") : text;
    if (!/^[0-9a-f]{6}$/i.test(full)) return hex.classList.toggle("wrong", text.length > 5);
    colour = fromHex("#" + full.toLowerCase());
    apply(true);
  };
  for (const input of dialog.querySelectorAll('[name="count"],[name="mood"]')) input.onchange = () => apply();

  function update(options, traditional) {
    current = options;
    buttons[0].dataset.inks = traditional.join(" ");
    for (const button of buttons) {
      const own = button.dataset.inks.split(" ");
      stripes(button.firstElementChild, own);
      const active = !options.color && options.theme === button.value;
      button.setAttribute("aria-pressed", active);
      if (active) {
        $("palette-name").textContent = button.textContent.trim();
        stripes($("colors-row"), own);
      }
    }
    if (options.color) {
      $("palette-name").textContent = options.color;
      stripes($("colors-row"), inks || [options.color]);
    }
  }

  turn();
  return { update, restore: async options => {
    current = options;
    inks = null;
    if (!options.harmony) return;
    const best = await choose(options.color, options.harmony, options.ground);
    if (best) inks = best.inks; else options.harmony = options.ground = "";
  } };
}

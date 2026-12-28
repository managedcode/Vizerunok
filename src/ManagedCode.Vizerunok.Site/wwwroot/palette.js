const $ = id => document.getElementById(id);
const buttons = [...$("themes").children];
export const themes = buttons.map(b => b.value);
const rows = [...document.querySelectorAll("[data-harmony]")];

function thumbnail(canvas, [ground, main, second, accent, outline]) {
  const ctx = canvas.getContext("2d");
  ctx.fillStyle = ground;
  ctx.fillRect(0, 0, 112, 112);
  ctx.save();
  ctx.translate(56, 56);
  for (let i = 0; i < 8; i++) {
    ctx.rotate(Math.PI / 4);
    ctx.fillStyle = i % 2 ? main : second;
    ctx.fill(new Path2D("M0 -55L13 -31L0 -16L-13 -31Z"));
    ctx.fillStyle = outline;
    ctx.fillRect(-3, -38, 6, 6);
  }
  ctx.rotate(Math.PI / 4);
  ctx.fillStyle = main;
  ctx.fillRect(-16, -16, 32, 32);
  ctx.fillStyle = accent;
  ctx.fillRect(-9, -9, 18, 18);
  ctx.restore();
}

export function palettePicker(call, uk, change) {
  let selected, current, version = 0;
  const dialog = $("palettes");
  const color = $("color");
  const hex = $("hex");
  const groundLabels = [...document.querySelectorAll(".grounds span")];
  const choices = async primary => {
    const values = await call("Palettes", { color: primary, uk });
    const result = [];
    for (let i = 0; i < values.length; i += 8) {
      result.push({ harmony: values[i], ground: values[i + 1], inks: values.slice(i + 2, i + 7), caption: values[i + 7] });
    }
    return result;
  };

  // Several ink roles can share one colour: show each colour once.
  function distinct(inks) {
    const kept = [];
    for (const ink of inks) {
      const rgb = [1, 3, 5].map(i => parseInt(ink.slice(i, i + 2), 16));
      if (!kept.some(other => other.rgb.reduce((sum, value, i) => sum + Math.abs(value - rgb[i]), 0) < 36)) kept.push({ ink, rgb });
    }
    return kept.map(item => item.ink);
  }

  function show(inks) {
    $("colors-row").replaceChildren(...distinct(inks).map(ink => {
      const strip = document.createElement("i");
      strip.style.backgroundColor = ink;
      return strip;
    }));
  }

  function update(options, traditional) {
    current = options;
    buttons[0].dataset.inks = traditional.join(" ");
    for (const button of buttons) {
      const inks = button.dataset.inks.split(" ");
      thumbnail(button.firstElementChild, inks);
      const active = !options.color && options.theme === button.value;
      button.setAttribute("aria-pressed", active);
      if (active) {
        $("palette-name").textContent = button.textContent.trim();
        show(inks);
      }
    }
    if (options.color) {
      hex.value = color.value = options.color;
      $("palette-name").textContent = options.color;
      show(selected?.inks || [options.color]);
    }
  }

  async function build(primary, restore = false) {
    const id = ++version;
    for (const row of rows) row.querySelectorAll("button").forEach(button => button.remove());
    const results = await choices(primary);
    if (id !== version) return;
    selected = results.find(item => item.harmony === current.harmony && item.ground === current.ground);
    if (restore && current.harmony && !selected) {
      current.harmony = current.ground = "";
    }
    $("adjustment").textContent = selected?.caption || "";
    for (const item of results) {
      const row = rows.find(r => r.dataset.harmony === item.harmony);
      const column = ["light", "dark", "primary"].indexOf(item.ground) + 1;
      const button = document.createElement("button");
      button.type = "button";
      button.title = row.firstElementChild.textContent + " · " + groundLabels[column].textContent;
      button.setAttribute("aria-label", button.title);
      button.style.gridColumn = column + 1;
      button.setAttribute("aria-pressed", item === selected);
      const canvas = document.createElement("canvas");
      canvas.width = canvas.height = 112;
      thumbnail(canvas, item.inks);
      button.append(canvas);
      row.append(button);
      button.onclick = () => {
        selected = item;
        $("generate").querySelectorAll("[aria-pressed]").forEach(b => b.setAttribute("aria-pressed", b === button));
        $("adjustment").textContent = item.caption;
        change({ theme: "traditional", color: primary, harmony: item.harmony, ground: item.ground });
      };
    }
  }

  function switchTab(custom) {
    $("custom").setAttribute("aria-pressed", custom);
    $("named").setAttribute("aria-pressed", !custom);
    $("generate").hidden = !custom;
    $("themes").hidden = custom;
    if (custom) build(color.value);
  }
  $("custom").onclick = () => switchTab(true);
  $("named").onclick = () => switchTab(false);
  $("palette").onclick = () => {
    switchTab(!!current.color);
    dialog.showModal();
  };
  for (const button of buttons) {
    button.onclick = () => {
      selected = null;
      change({ theme: button.value, color: "", harmony: "", ground: "" });
      dialog.close();
    };
  }
  $("original").onclick = () => {
    selected = null;
    change({ theme: "traditional", color: color.value, harmony: "", ground: "" });
    dialog.close();
  };
  hex.oninput = () => {
    if (hex.validity.valid && hex.value) {
      color.value = hex.value;
      build(color.value);
    }
  };
  color.oninput = () => { hex.value = color.value; build(color.value); };
  return { update, restore: options => {
    current = options;
    selected = null;
    if (options.harmony) return build(options.color, true);
  } };
}

import { shareCards } from "./card.js";
import { download, engine } from "./engine.js";
import { fragment, generate, lot, surprise, defaults } from "./pattern.js";
import { home } from "./place.js";
import { latest, preview, render } from "./render.js";

const $ = id => document.getElementById(id);
const uk = document.documentElement.lang === "uk";

/** The generator of the first page. The heavy module wakes up when the visitor comes to it. */
export function studio(section) {
  const { names, places } = JSON.parse($("names").textContent);
  const field = $("name"), status = $("status"), stage = $("cloth");
  const chosen = group => section.querySelector(`[name=${group}]:checked`).value;
  const error = () => { status.textContent = status.dataset.error; };
  const share = shareCards();
  let turn = Number(section.dataset.first), number = lot(), module, drawing, timer;

  const wake = () => module ??= new Promise((resolve, reject) => {
    const call = engine(() => resolve(call), () => reject(new Error("WebAssembly")));
  });
  const make = async options => generate(await wake(), uk, options);
  const request = () => chosen("way") === "name"
    ? { ...defaults, schools: [], name: field.value.trim() || names[turn][0] }
    : surprise(number, chosen("mix"), chosen("subject"));

  /** Every ornament of the pattern leads to its page. */
  function origins(keys) {
    $("origins").replaceChildren(...keys.flatMap((key, i) => {
      const link = document.createElement("a"), [title, land] = places[key];
      link.href = home + "schools/" + key + "/";
      link.textContent = title;
      return [...(i ? [" + "] : []), link, ...(keys.length === 1 ? [", " + land] : [])];
    }));
  }

  function parts(motifs) {
    $("parts").replaceChildren(...motifs.map(entry => {
      const [, key, motif, own] = entry.match(/^(.+)\/(\d+)(~.*)?$/), item = document.createElement("li"), link = document.createElement("a"), picture = new Image(89, 89);
      link.href = home + "schools/" + key + "/#motifs";
      picture.src = home + "pictures/" + key + "/" + motif + ".svg";
      picture.alt = "";
      picture.loading = "lazy";
      link.append(picture, (own ? $("parts").dataset.own + " " : "") + places[key][0]);
      item.append(link);
      return item;
    }));
  }

  function show({ canvas }) {
    let view = stage.querySelector("canvas");
    if (!view) {
      view = Object.assign(document.createElement("canvas"), { width: 1440, height: 1440 });
      view.setAttribute("role", "img");
      const still = stage.querySelector("img");
      if (still.complete && still.naturalWidth) view.getContext("2d").drawImage(still, 0, 0, 1440, 1440);
      stage.replaceChildren(view);
    }
    view.setAttribute("aria-label", canvas.getAttribute("aria-label"));
    preview(view, canvas);
  }

  const draw = latest(async (options, last) => {
    try {
      const result = await make(options), title = result.keys.map(key => places[key][0]).join(" + ");
      drawing = { ...result, options, title, canvas: await render(result.svg, title + ", " + options.name, 1080) };
    } catch {
      return error();
    }
    show(drawing);
    clearTimeout(timer);
    if (last()) timer = setTimeout(settle, 160, drawing);
  });

  /** The hand has stopped: the picture in full size, then the shirt, the tune and the links. */
  async function settle(now) {
    now.canvas = await render(now.svg, now.title + ", " + now.options.name);
    if (drawing !== now) return;
    show(now);
    origins(now.keys);
    parts(now.motifs);
    $("customise").href = home + "create/" + fragment(now.options);
    section.dataset.ready = "";
    document.dispatchEvent(new CustomEvent("pattern", { detail: { name: now.options.name, key: now.key, land: places[now.key][2] } }));
  }

  function update() {
    status.textContent = "";
    section.dataset.way = chosen("way");
    $("number").textContent = "№ " + number;
    draw(request());
  }

  /** The first picture is ready-made. A button first draws the same one for real. */
  const finished = () => new Promise(resolve => {
    if (section.dataset.ready !== undefined) return resolve(drawing);
    document.addEventListener("pattern", () => resolve(drawing), { once: true });
    if (!drawing) update();
  });

  field.oninput = update;
  field.onfocus = () => {
    wake().catch(error);
    // On a phone the field and the cloth stay together above the keyboard.
    if (matchMedia("(width < 1000px)").matches) field.closest(".field").scrollIntoView({ block: "start", behavior: "smooth" });
  };
  field.onkeydown = event => { if (event.key === "Enter") field.blur(); };
  $("shuffle").onclick = () => {
    turn = (turn + 1 + Math.floor(Math.random() * (names.length - 1))) % names.length;
    field.value = names[turn][0];
    update();
  };
  const again = () => {
    number = lot();
    section.querySelector("[name=way][value=chance]").checked = true;
    update();
  };
  for (const button of section.querySelectorAll(".again")) button.onclick = again;
  section.addEventListener("change", ({ target }) => { if (target.type === "radio") update(); });
  for (const button of section.querySelectorAll(".save")) button.onclick = async () => download(await finished(), null, true).catch(error);
  $("with-story").onclick = async () => download(await finished(), await wake(), false).catch(error);
  $("share-button").onclick = async () => {
    const { options, title, canvas } = await finished();
    share({ name: options.name, title, picture: canvas });
  };
  $("try-on").onclick = () => { if (!drawing) update(); };

  // The module comes when half of the cloth has been in sight for a moment.
  let pause;
  const seen = new IntersectionObserver(([entry]) => {
    clearTimeout(pause);
    if (entry.isIntersecting) pause = setTimeout(() => { seen.disconnect(); wake().catch(() => { module = undefined; }); }, 700);
  }, { threshold: .5 });
  if (!navigator.connection?.saveData) seen.observe(stage);

  // On a phone the main buttons stay at hand while the real ones are off the screen.
  const bar = $("handy"), inside = new Map();
  const watch = new IntersectionObserver(entries => {
    for (const entry of entries) inside.set(entry.target, entry.isIntersecting);
    bar.classList.toggle("on", inside.get(stage) && !inside.get($("deeds")));
  }, { threshold: .3 });
  watch.observe(stage);
  watch.observe($("deeds"));

  return { make, drawing: () => drawing };
}

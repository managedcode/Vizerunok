import { shareCards } from "./card.js";
import { engine } from "./engine.js";
import { download } from "./files.js";
import { defaults, fragment, generate, lot, recall, remember, surprise } from "./pattern.js";
import { fitted } from "./field.js";
import { home } from "./place.js";
import { latest, preview, render } from "./render.js";

const $ = id => document.getElementById(id);
const uk = document.documentElement.lang === "uk";

/** The generator of the first page. The heavy module wakes up when the visitor comes to it. */
export function studio(section) {
  const { names, places } = JSON.parse($("names").textContent);
  const field = $("name"), fit = fitted(field), status = $("status"), stage = $("cloth");
  const chosen = group => section.querySelector(`[name=${group}]:checked`).value;
  const folds = [...section.querySelectorAll(".about-it details")];
  /** What an open section says until its text is ready. */
  const meanwhile = text => {
    for (const [id, tag] of [["why", "p"], ["parts", "li"]]) $(id).replaceChildren(Object.assign(document.createElement(tag), { textContent: text }));
  };
  const error = () => {
    status.textContent = status.dataset.error;
    if (section.dataset.ready === undefined) meanwhile(status.dataset.error);
  };
  const share = shareCards();
  let turn = Number(section.dataset.first), number = lot(), kept = null, module, drawing, timer;

  const wake = () => module ??= new Promise((resolve, reject) => {
    const call = engine(() => resolve(call), () => { module = undefined; reject(new Error("WebAssembly")); });
  });
  const make = async options => generate(await wake(), uk, options);
  const request = () => kept ? kept : chosen("way") === "name"
    ? { ...defaults, schools: [], name: field.value.trim() || names[turn][0] }
    : surprise(number, chosen("mix"), chosen("subject"));

  /** Every ornament of the pattern leads to its page. */
  function origins({ keys, summary }) {
    $("summary").textContent = summary;
    $("origins").replaceChildren(...keys.flatMap((key, i) => {
      const link = document.createElement("a");
      link.href = home + "schools/" + key + "/";
      link.textContent = places[key][0];
      return i ? [" + ", link] : [link];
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

  /** Why it is so, in plain words. The full text with the sources goes into the archive. */
  function explain({ story, letters, homelands }) {
    const [, about, layout] = story.split("\n\n");
    // The steps of a name go line by line.
    $("why").replaceChildren(...(letters.length ? about.split("\n") : [about, layout]).map(text => {
      const paragraph = document.createElement("p");
      paragraph.textContent = text.replaceAll("\n", " ");
      return paragraph;
    }));
    // When research links the name to a region, the reader can open it.
    const source = Object.values(homelands).find(home => home.url);
    if (!source) return;
    const link = document.createElement("a");
    link.href = source.url;
    link.textContent = $("why").dataset.source;
    const line = [...$("why").children].find(p => p.textContent.endsWith("*"));
    if (line) line.textContent = line.textContent.slice(0, -1) + " ";
    (line ?? $("why").lastElementChild).append(link);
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
    origins(now);
    parts(now.motifs);
    explain(now);
    remember(now.options);
    $("customise").href = home + "create/" + fragment(chosen("way") === "name" && !now.options.schools.length ? { ...now.options, schools: now.keys, scheme: now.scheme === "letters" ? "letters" : "" } : now.options);
    section.dataset.ready = "";
    document.dispatchEvent(new CustomEvent("pattern", { detail: { name: now.options.name, key: now.key, land: places[now.key][2] } }));
  }

  function update() {
    status.textContent = "";
    fit();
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

  const changed = () => { kept = null; update(); };

  field.oninput = changed;
  field.onfocus = () => {
    wake().catch(error);
    // On a phone the field and the cloth stay together above the keyboard.
    if (matchMedia("(width < 1000px)").matches) field.closest(".field").scrollIntoView({ block: "start", behavior: "smooth" });
  };
  field.onkeydown = event => { if (event.key === "Enter") field.blur(); };
  $("shuffle").onclick = () => {
    turn = (turn + 1 + Math.floor(Math.random() * (names.length - 1))) % names.length;
    field.value = names[turn][0];
    changed();
  };
  const again = () => {
    number = lot();
    section.querySelector("[name=way][value=chance]").checked = true;
    changed();
  };
  for (const button of section.querySelectorAll(".again")) button.onclick = again;
  section.addEventListener("change", ({ target }) => { if (target.type === "radio") changed(); });
  for (const button of section.querySelectorAll("[data-save]")) button.onclick = async () => download(await finished(), button.dataset.save).catch(error);
  $("share-button").onclick = async () => {
    const { options, summary, canvas } = await finished();
    share({ name: options.name, summary, picture: canvas });
  };

  // The first picture is ready-made and has no text yet, so opening a section draws it for real.
  for (const fold of folds) fold.addEventListener("toggle", () => {
    if (!fold.open || section.dataset.ready !== undefined) return;
    meanwhile(status.dataset.wait);
    finished();
  });

  // The module comes when half of the cloth has been in sight for a moment.
  let pause;
  const seen = new IntersectionObserver(entries => {
    clearTimeout(pause);
    if (entries.at(-1).isIntersecting) pause = setTimeout(() => { seen.disconnect(); wake().catch(() => {}); }, 700);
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

  // The pattern made a page ago is still on the cloth.
  const last = recall();
  if (last) {
    const { school, ...options } = Object.fromEntries(last), surprising = /^№ (\d+)$/.exec(options.name);
    for (const key of ["grid", "variety", "roundness", "calm"]) if (key in options) options[key] = Number(options[key]);
    if ("invent" in options) options.invent = options.invent === "true";
    kept = { ...defaults, ...options, shape: "cover", schools: school?.split(/[ +]/) ?? [] };
    if (surprising) {
      number = Number(surprising[1]);
      section.querySelector("[name=way][value=chance]").checked = true;
      for (const group of ["mix", "subject"]) section.querySelector(`[name=${group}][value=${kept[group]}]`).checked = true;
    } else field.value = kept.name;
    update();
  }

  return { finished, drawing: () => drawing };
}

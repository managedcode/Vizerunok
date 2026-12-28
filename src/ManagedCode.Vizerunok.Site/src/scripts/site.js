import { connectMap } from "./map.js";
import { home } from "./place.js";

const $ = id => document.getElementById(id);
const language = $("language");
const target = language.getAttribute("href");
const field = $("name");
const lang = document.documentElement.lang;
const syncLanguage = hash => { language.href = target + hash; };

language.addEventListener("click", () => {
  try { localStorage.setItem("language", language.hreflang); } catch { /* Storage is optional. */ }
});

const names = () => JSON.parse($("names").textContent);
const linked = () => {
  const params = new URLSearchParams(location.hash.slice(1));
  return params.has("name") || params.has("school") ? params : null;
};
const shuffled = list => list.map(item => [Math.random(), item]).sort(([a], [b]) => a - b).map(([, item]) => item);

// The first page invites to the constructor. Every visit shows other names.
function invitation(form) {
  const all = names(), create = form.getAttribute("action");
  const open = name => { location.href = create + "#name=" + encodeURIComponent(name); };
  const [mine, ...others] = shuffled([...all.keys()]);
  field.placeholder = all[mine];
  document.querySelectorAll(".samples a").forEach((link, i) => {
    const index = others[i];
    link.href = create + "#name=" + encodeURIComponent(all[index]);
    link.querySelector("img").src = home + (index ? "names/" + index : "cover") + ".svg";
    link.querySelector("b").textContent = all[index];
  });
  form.addEventListener("submit", event => {
    event.preventDefault();
    open(field.value.trim() || field.placeholder);
  });
}

function constructor(section) {
  const all = shuffled(names());
  let editor, turn = 0;
  const another = () => all[turn++ % all.length];
  const fail = () => {
    $("status").textContent = $("status").dataset.unavailable;
    for (const control of section.querySelectorAll("button, input")) control.disabled = true;
  };
  const catalog = fetch(home + "catalog.json").then(r => r.json());
  const load = () => editor ??= Promise.all([import("./editor.js"), catalog])
    .then(([module, schools]) => module.start(lang, schools, syncLanguage, fail))
    .catch(fail);

  function draw(params) {
    if (params?.has("name")) field.value = params.get("name");
    return load().then(ui => ui?.open(params));
  }

  // A shared link opens its own pattern, then the address is clean again.
  function shared() {
    const params = linked();
    if (!params) return false;
    history.replaceState(history.state, "", location.href.split("#")[0]);
    draw(params);
    return true;
  }

  field.placeholder = another();
  field.oninput = () => draw();
  $("shuffle").onclick = () => { field.value = another(); draw(); };
  window.addEventListener("hashchange", shared);
  if (!shared()) draw();
  dress($("shirt"), load);
  if (navigator.modelContext || document.modelContext || window.toolManager) {
    Promise.all([import("./tools.js"), catalog]).then(([{ registerTools }, schools]) => registerTools(
      Object.keys(schools),
      [...$("themes").children].map(button => button.value),
      async args => (await load()).generate(args), async method => (await load()).call(method))).catch(() => { /* The tools are optional. */ });
  }
}

/** Brings a 3D shirt to life when it is about to be seen. */
function dress(shirt, wardrobe) {
  const near = new IntersectionObserver(([entry]) => {
    if (!entry.isIntersecting) return;
    near.disconnect();
    Promise.all([wardrobe(), import("./shirt.js")]).then(([ui, module]) => module.mount(shirt, ui))
      .catch(() => { shirt.dataset.failed = ""; });
  }, { rootMargin: "600px" });
  near.observe(shirt);
}

// The shirt of the first page wears another ornament on every visit.
function model(shirt) {
  const [link] = shuffled([...shirt.querySelectorAll(".worn a")]);
  link.hidden = false;
  dress(shirt, async () => {
    const svg = await fetch(link.dataset.strip).then(r => r.ok ? r.text() : Promise.reject(new Error(link.dataset.strip)));
    return { drawing: () => ({ options: {} }), repeat: async () => ({ svg }) };
  });
}

// Music plays only after a press. Its code loads when the pointer comes to the button.
function music(button) {
  const lands = Object.fromEntries([...document.querySelectorAll(".card")].map(card => [card.dataset.school, card.dataset.land]));
  const { school, land } = document.querySelector("main").dataset;
  const some = Object.keys(lands);
  let pattern = school ? { name: school, key: school } : { name: document.title, key: some[Math.floor(Math.random() * some.length)] };
  let player;
  const prepare = () => player ??= import("./music.js").then(module => {
    module.load().catch(() => { /* A press tries again. */ });
    return module.player(button, () => ({ ...pattern, land: pattern.land ?? (school === pattern.key ? land : lands[pattern.key]) }));
  });
  document.addEventListener("pattern", ({ detail }) => { pattern = detail; }, true);
  for (const type of ["pointerenter", "pointerdown", "focus"]) button.addEventListener(type, prepare, { once: true });
  button.onclick = async () => (await prepare()).toggle();
}

// A click beside a dialog closes it.
for (const dialog of document.querySelectorAll("dialog")) {
  const outside = ({ clientX: x, clientY: y, target }) => {
    const box = dialog.getBoundingClientRect();
    return target === dialog && (x < box.left || x > box.right || y < box.top || y > box.bottom);
  };
  let started = false;
  dialog.addEventListener("pointerdown", event => { started = outside(event); });
  dialog.addEventListener("click", event => { if (started && outside(event)) dialog.close(); });
}

if ($("invitation") && linked()) location.replace(home + "create/" + location.hash); // Links from before the constructor had a page
else {
  if ($("map")) connectMap($("map"));
  if ($("invitation")) invitation($("invitation"));
  if ($("model")) model($("model"));
  if ($("editor")) constructor($("editor"));
  music($("music"));
}

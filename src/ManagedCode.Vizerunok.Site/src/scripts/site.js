import { connectMap } from "./map.js";

const $ = id => document.getElementById(id);
const language = $("language");
const target = language.getAttribute("href");
const field = $("name");
const lang = document.documentElement.lang;
const syncLanguage = hash => { language.href = target + hash; };

function redirect() {
  if (!field || lang !== "en" || !/^uk(-|$)/i.test(navigator.languages[0] || navigator.language)) return false;
  try {
    if (localStorage.getItem("language")) return false;
    localStorage.setItem("language", "uk");
    location.replace(target + location.hash);
    return true;
  } catch {
    return false;
  }
}

language.addEventListener("click", () => {
  try { localStorage.setItem("language", language.hreflang); } catch { /* Storage is optional. */ }
});

function home() {
  const names = JSON.parse($("names").textContent);
  const section = $("editor");
  let editor, last = -1;
  function another() {
    let index = Math.floor(Math.random() * names.length);
    if (index === last) index = (index + 1) % names.length;
    last = index;
    return names[index];
  }
  const fail = () => {
    $("status").textContent = $("status").dataset.unavailable;
    for (const control of section.querySelectorAll("button, input")) control.disabled = true;
  };

  function load() {
    return editor ??= Promise.all([import("./editor.js"), fetch("catalog.json").then(r => r.json())])
      .then(([module, schools]) => module.start(lang, schools, syncLanguage, fail))
      .catch(fail);
  }

  function draw(params) {
    if (params?.has("name")) field.value = params.get("name");
    return load().then(ui => ui?.open(params));
  }

  // A shared link opens its own pattern. Otherwise every visit starts with another name.
  function shared() {
    const params = new URLSearchParams(location.hash.slice(1));
    if (!params.has("name") && !params.has("school")) return false;
    history.replaceState(history.state, "", location.href.split("#")[0]);
    draw(params);
    section.scrollIntoView();
    return true;
  }

  field.placeholder = another();
  field.oninput = () => draw();
  $("shuffle").onclick = () => { field.value = another(); draw(); };
  for (const link of document.querySelectorAll(".construct")) {
    link.addEventListener("click", () => { load(); setTimeout(() => field.focus({ preventScroll: true }), 500); });
  }
  window.addEventListener("hashchange", shared);
  if (!shared()) {
    // The drawing engine loads when the constructor comes near the screen.
    const watch = new IntersectionObserver(([entry]) => {
      if (!entry.isIntersecting) return;
      watch.disconnect();
      draw();
    }, { rootMargin: "500px" });
    watch.observe(section);
  }
  const shirt = $("shirt");
  const fitting = new IntersectionObserver(([entry]) => {
    if (!entry.isIntersecting) return;
    fitting.disconnect();
    Promise.all([load(), import("./shirt.js")]).then(([ui, module]) => module.mount(shirt, ui))
      .catch(() => { shirt.dataset.failed = ""; });
  }, { rootMargin: "600px" });
  fitting.observe(shirt);
  if (navigator.modelContext || document.modelContext || window.toolManager) {
    import("./tools.js").then(({ registerTools }) => registerTools(
      [...document.querySelectorAll(".card")].map(link => link.dataset.school),
      [...$("themes").children].map(button => button.value),
      async args => (await load()).generate(args), async method => (await load()).call(method)));
  }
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
    return module.player(button, () => ({ ...pattern, land: school === pattern.key ? land : lands[pattern.key] }));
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

if (!redirect()) {
  if ($("map")) connectMap($("map"));
  if (field) home();
  music($("music"));
}

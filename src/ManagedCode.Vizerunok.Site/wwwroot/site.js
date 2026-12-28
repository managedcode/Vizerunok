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
  const motion = matchMedia("(prefers-reduced-motion: reduce)");
  let timer, revision = 0, editor;
  const stop = () => { clearTimeout(timer); revision++; };
  function random() {
    const last = history.state?.example;
    let index = Math.floor(Math.random() * names.length);
    if (index === last) index = (index + 1) % names.length;
    return index;
  }
  async function example(rotate) {
    const id = ++revision;
    const index = random();
    const image = new Image();
    image.alt = names[index];
    image.src = index ? "names/" + index + ".svg" : "cover.svg";
    try { await image.decode(); } catch { return; }
    if (id !== revision || field.value) return;
    field.placeholder = image.alt;
    $("art").replaceChildren(image);
    history.replaceState({ example: index }, "");
    if (rotate && !motion.matches) timer = setTimeout(() => example(true), 5000);
  }
  const fail = () => {
    $("status").textContent = $("status").dataset.unavailable;
    document.body.classList.remove("active");
    $("passport").hidden = true;
    field.disabled = true;
    $("shuffle").disabled = true;
    document.querySelector(".construct").href = "schools/";
  };

  function load() {
    stop();
    return editor ??= Promise.all([import("./editor.js"), fetch("catalog.json").then(r => r.json())])
      .then(([module, schools]) => module.start(lang, schools, syncLanguage, fail, () => example(false)))
      .catch(fail);
  }

  function draw(params) {
    stop();
    if (params?.has("name")) field.value = params.get("name");
    load().then(ui => ui?.open(params));
  }

  function shared(initial) {
    const params = new URLSearchParams(location.hash.slice(1));
    const linked = params.has("name") || params.has("school") || location.hash === "#editor";
    if (linked) history.replaceState(history.state, "", location.href.split("#")[0]);
    if (linked && !(initial && performance.getEntriesByType("navigation")[0]?.type === "reload")) {
      if (location.hash === "" && !params.has("school") && !params.has("name")) field.value = field.placeholder;
      draw(params);
      $("editor").scrollIntoView();
    } else if (initial) {
      field.value = "";
      example(true);
    }
  }

  field.disabled = false;
  field.onfocus = load;
  field.oninput = () => draw();
  $("shuffle").onclick = () => {
    field.value = names[random()];
    draw();
    field.focus({ preventScroll: true });
  };
  document.querySelector(".construct").onclick = event => {
    event.preventDefault();
    if (!document.body.classList.contains("active")) {
      field.value ||= field.placeholder;
      draw();
    }
    field.focus({ preventScroll: true });
    field.select();
    $("editor").scrollIntoView();
  };
  for (const event of ["pointerdown", "keydown", "wheel"]) window.addEventListener(event, stop, { once: true });
  motion.addEventListener("change", stop, { once: true });
  document.addEventListener("visibilitychange", stop, { once: true });
  window.addEventListener("hashchange", () => shared(false));
  shared(true);
  if (navigator.modelContext || document.modelContext || window.toolManager) {
    import("./tools.js").then(({ registerTools }) => registerTools(
      [...document.querySelectorAll(".card")].map(link => link.dataset.school),
      [...$("themes").children].map(button => button.value),
      async args => (await load()).generate(args), async method => (await load()).call(method)));
  }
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
}

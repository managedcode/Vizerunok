const language = document.getElementById("language");
const target = language.getAttribute("href");
const isHome = !!document.getElementById("editor");
const lang = document.documentElement.lang;

function syncLanguage(hash) {
  language.href = target + hash;
}

function redirect() {
  if (!isHome || lang !== "en" || !/^uk(-|$)/i.test(navigator.languages[0] || navigator.language)) return false;
  try {
    if (localStorage.getItem("language")) return false;
    localStorage.setItem("language", "uk");
    // Let Firefox finish the Cyrillic font request shared by both pages.
    document.fonts.ready.then(() => location.replace(target + location.hash));
    return true;
  } catch {
    return false;
  }
}

if (!isHome) {
  syncLanguage(location.hash);
  window.addEventListener("hashchange", () => syncLanguage(location.hash));
}
language.addEventListener("click", () => {
  try { localStorage.setItem("language", language.hreflang); } catch { /* Storage is optional. */ }
});

if (!redirect()) {
  const map = document.getElementById("map");
  for (const tile of map?.querySelectorAll("button, a") ?? []) {
    const line = document.getElementById("to-" + (tile.value || tile.dataset.school));
    if (!line) continue;
    for (const event of ["pointerenter", "pointerleave", "focus", "blur"]) {
      tile.addEventListener(event, () => line.classList.toggle("highlight", tile.matches(":hover, :focus")));
    }
  }
  if (isHome) {
    const { start } = await import("./editor.js");
    start(lang, syncLanguage);
  }
}

const cover = document.querySelector(".school .picture img");
if (cover) {
  const { surface } = await import("./render.js");
  await cover.decode();
  cover.replaceWith(surface(cover));
}

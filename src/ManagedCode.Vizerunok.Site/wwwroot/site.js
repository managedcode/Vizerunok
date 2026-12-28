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
  if (map) {
    const { connectMap } = await import("./map.js");
    if (isHome) {
      const { start } = await import("./editor.js");
      start(lang, syncLanguage, connectMap);
    } else {
      connectMap(map);
    }
  }
}

const cover = document.querySelector(".school .picture img");
if (cover) {
  const { surface } = await import("./render.js");
  await cover.decode();
  cover.replaceWith(surface(cover));
}

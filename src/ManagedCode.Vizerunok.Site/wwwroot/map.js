// The same pair of links opens an article on the hub or chooses a school
// in the live editor. Without scripting both links go to the static article.
export function connectMap(map, choose) {
  const links = [...map.querySelectorAll("a[data-school]")];
  const atlas = map.querySelector(".atlas");
  let hovered, focused, tapped, selected;

  function mark() {
    const current = tapped || hovered || focused;
    for (const link of links) {
      const key = link.dataset.school;
      const active = key === current || selected === key;
      link.classList.toggle("marked", active);
      if (choose) link.setAttribute("aria-pressed", selected === key);
      if (link.classList.contains("pin")) {
        document.getElementById("to-" + key).classList.toggle("marked", active);
        link.classList.toggle("preview", key === current);
      }
    }
    const label = map.querySelector(".preview span");
    if (!label || atlas.clientWidth) return;
    label.style.removeProperty("--nudge");
    const box = label.getBoundingClientRect();
    const bounds = map.getBoundingClientRect();
    label.style.setProperty("--nudge", Math.max(bounds.left - box.left, Math.min(0, bounds.right - box.right)) + "px");
  }

  for (const link of links) {
    const key = link.dataset.school;
    if (choose) {
      link.setAttribute("role", "button");
      link.addEventListener("keydown", event => {
        if (event.key === " ") {
          event.preventDefault();
          link.click();
        }
      });
    }
    link.addEventListener("pointerenter", event => {
      if (event.pointerType === "touch") return;
      hovered = key;
      mark();
    });
    link.addEventListener("pointerleave", () => { hovered = null; mark(); });
    link.addEventListener("focus", () => {
      hovered = null;
      focused = key;
      mark();
    });
    link.addEventListener("blur", () => { focused = null; mark(); });
    link.addEventListener("click", event => {
      if (event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
      const pin = map.querySelector('.pin[data-school="' + key + '"]');
      // First tap previews a place. Tap its name or either partner to open it.
      if (pin && !atlas.clientWidth && event.detail && tapped !== key) {
        event.preventDefault();
        tapped = key;
        mark();
        const bounds = pin.querySelector("span").getBoundingClientRect();
        if (bounds.top < 12 || pin.getBoundingClientRect().bottom > innerHeight - 12) {
          pin.scrollIntoView({ block: "center" });
        }
        return;
      }
      tapped = null;
      if (choose) {
        event.preventDefault();
        choose(key);
      }
    });
  }
  document.addEventListener("pointerdown", event => {
    if (tapped && event.target.closest("[data-school]")?.dataset.school !== tapped) {
      tapped = null;
      mark();
    }
  });
  document.addEventListener("keydown", event => {
    if (tapped || event.key === "Escape") {
      tapped = null;
      if (event.key === "Escape") focused = hovered = null;
      mark();
    }
  });
  new ResizeObserver(mark).observe(map);
  return key => { selected = key; mark(); };
}

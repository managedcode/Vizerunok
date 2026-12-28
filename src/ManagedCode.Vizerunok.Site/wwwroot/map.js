export function connectMap(map) {
  const pins = [...map.querySelectorAll(".pin")];
  const links = [...map.querySelectorAll("a[data-school]")];
  const label = map.querySelector("#map-label");
  const hint = label.textContent;
  const dialog = map.querySelector("dialog");
  let hovered, focused;
  let region = "", regionLabel = "";
  const oblasts = [...map.querySelectorAll(".oblasts path")];

  // A small card with the ornament's tile stands by the pin that is pointed at.
  const land = map.querySelector(".land");
  const card = document.createElement("div");
  card.id = "map-card";
  card.hidden = true;
  land.append(card);
  function show(current) {
    const pin = current && pins.find(item => item.dataset.school === current.dataset.school);
    card.hidden = !pin;
    if (!pin) return;
    const tile = map.querySelector('.map-tile[data-school="' + pin.dataset.school + '"]');
    const image = new Image();
    image.src = tile.querySelector("img").src;
    image.alt = "";
    const text = document.createElement("span");
    const region = oblasts.find(shape => shape.id === pin.dataset.oblast)?.querySelector("title").textContent || "";
    const small = document.createElement("small");
    small.textContent = region;
    text.append(pin.ariaLabel, small);
    card.replaceChildren(image, text);
    card.style.left = pin.style.left;
    card.style.top = pin.style.top;
    card.classList.toggle("below", parseFloat(pin.style.top) < 30);
  }

  function mark() {
    const current = hovered || focused;
    show(current);
    for (const link of links) {
      link.classList.toggle("marked", current?.dataset.school === link.dataset.school);
    }
    for (const shape of oblasts) shape.classList.toggle("marked", shape.id === (current?.dataset.oblast || region));
    label.textContent = current?.ariaLabel || regionLabel || hint;
  }

  // An oblast lights up with every ornament that belongs to it.
  for (const shape of oblasts) {
    const own = links.filter(link => link.dataset.oblast === shape.id);
    shape.onpointerenter = () => {
      region = shape.id;
      const names = [...new Set(own.map(link => link.ariaLabel))];
      regionLabel = shape.querySelector("title").textContent + (names.length ? ": " + names.join(", ") : "");
      mark();
      for (const link of own) link.classList.add("marked");
    };
    shape.onpointerleave = () => { region = regionLabel = ""; mark(); };
  }

  for (const link of links) {
    link.onpointerenter = () => { hovered = link; mark(); };
    link.onpointerleave = () => { hovered = null; mark(); };
    link.onfocus = () => { focused = link; mark(); };
    link.onblur = () => { focused = hovered = null; mark(); };
  }

  // Let a single tap reach every overlapping target, including co-located traditions.
  for (const pin of pins) {
    pin.onclick = event => {
      if (!event.detail || event.metaKey || event.ctrlKey || event.shiftKey) return;
      const origin = pin.getBoundingClientRect();
      const close = pins.filter(other => {
        const rect = other.getBoundingClientRect();
        return Math.abs(origin.left - rect.left) < rect.width && Math.abs(origin.top - rect.top) < rect.height;
      });
      if (close.length < 2) return;
      event.preventDefault();
      const options = close.map(item => {
        const tile = map.querySelector('.map-tile[data-school="' + item.dataset.school + '"]').cloneNode(true);
        tile.classList.remove("marked");
        tile.lastChild.textContent = item.ariaLabel;
        return tile;
      });
      dialog.querySelector(".near-list").replaceChildren(...options);
      dialog.showModal();
    };
  }
}

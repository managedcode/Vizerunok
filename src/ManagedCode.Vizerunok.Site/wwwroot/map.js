const SVG = "http://www.w3.org/2000/svg";

function element(tag, className, text) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (text) node.textContent = text;
  return node;
}

export function connectMap(map) {
  const land = map.querySelector(".land");
  const svg = land.querySelector("svg");
  const pins = [...land.querySelectorAll(".pin")];
  const oblasts = [...land.querySelectorAll(".oblasts path")];
  const names = [...land.querySelectorAll(".names text")];
  const label = map.querySelector("#map-label");
  const hint = label.textContent;
  const { words, cards } = JSON.parse(map.querySelector("#map-data").textContent);
  const tile = pin => pin.getAttribute("href").replace(/\/$/, ".svg");
  const title = shape => shape.querySelector("title").textContent;

  // The card stands by its pin on a wide screen and under the map on a narrow one.
  const card = element("aside");
  card.id = "map-card";
  card.hidden = true;
  land.after(card);
  let shown = null, pinned = false, timer = 0, touch = false, hovered = "", width = innerWidth;

  // The oblast of the chosen ornament is covered with that ornament, like a piece of cloth.
  const cloth = document.createElementNS(SVG, "path");
  cloth.setAttribute("class", "cloth");
  land.querySelector(".oblasts").after(cloth);
  const defs = svg.insertBefore(document.createElementNS(SVG, "defs"), svg.firstChild);
  function weave(pin) {
    const id = "cloth-" + pin.dataset.school;
    if (!svg.getElementById(id)) {
      const pattern = document.createElementNS(SVG, "pattern");
      pattern.id = id;
      for (const [name, value] of [["patternUnits", "userSpaceOnUse"], ["width", 46], ["height", 46]]) pattern.setAttribute(name, value);
      const image = document.createElementNS(SVG, "image");
      for (const [name, value] of [["href", tile(pin)], ["width", 46.3], ["height", 46.3]]) image.setAttribute(name, value);
      pattern.append(image);
      defs.append(pattern);
    }
    return "url(#" + id + ")";
  }

  function mark(pin, region = hovered) {
    const shape = pin && oblasts.find(item => item.id === pin.dataset.oblast);
    cloth.setAttribute("d", shape ? shape.getAttribute("d") : "");
    if (shape) cloth.style.fill = weave(pin);
    for (const name of names) name.classList.toggle("off", !!shape && name.dataset.for === shape.id);
    for (const item of oblasts) item.classList.toggle("marked", item.id === region);
    for (const item of pins) item.classList.toggle("marked", item === pin);
  }

  // Under a narrow map the card keeps its place until another ornament is chosen.
  const fixed = () => getComputedStyle(card).position !== "absolute";

  function near(pin) {
    const origin = pin.getBoundingClientRect();
    return pins.filter(other => {
      if (other === pin) return false;
      const rect = other.getBoundingClientRect();
      return Math.hypot(origin.left - rect.left, origin.top - rect.top) < 30;
    });
  }

  function closeButton() {
    const button = element("button", "close", "×");
    button.type = "button";
    button.ariaLabel = words.close;
    button.tabIndex = -1;
    button.onclick = () => hide(true);
    return button;
  }

  function row(name, text) {
    const line = element("span", "row");
    line.append(element("b", "", name), element("span", "", text));
    return line;
  }

  function fill(pin) {
    const data = cards[pin.dataset.school];
    const link = element("a", "go");
    link.href = pin.href;
    link.tabIndex = -1;
    const band = element("span", "band");
    band.style.backgroundImage = 'url("' + tile(pin) + '")';
    const head = element("span", "head");
    head.append(element("span", "k", data.craft), element("strong", "", pin.ariaLabel), element("span", "where", data.place));
    const rows = element("span", "rows");
    rows.append(row(words.what, data.what));
    if (data.old) rows.append(row(words.old, data.old));
    const foot = element("span", "foot");
    const inks = element("span", "inks");
    inks.append(...data.inks.map(ink => {
      const dot = element("i");
      dot.style.background = ink;
      return dot;
    }));
    foot.append(inks, element("span", "more", words.open + " →"));
    link.append(band, head, rows, foot);
    card.replaceChildren(link, closeButton());
    const close = near(pin);
    if (close.length) {
      const list = element("div", "near");
      list.append(element("span", "k", words.near));
      for (const other of close) {
        const button = element("button");
        button.type = "button";
        const image = new Image();
        image.src = tile(other);
        image.alt = "";
        button.append(image, cards[other.dataset.school].label);
        button.tabIndex = -1;
        button.onclick = () => show(other, true);
        list.append(button);
      }
      card.append(list);
    }
  }

  function place(x, y) {
    card.style.left = card.style.top = "";
    if (fixed()) {
      if (pinned) card.scrollIntoView({ block: "nearest", behavior: "smooth" });
      return;
    }
    const box = map.getBoundingClientRect(), area = land.getBoundingClientRect();
    const width = card.offsetWidth, height = card.offsetHeight, gap = 26;
    const left = area.right - x > x - area.left ? x + gap : x - gap - width;
    const top = y - Math.min(height / 2, 110);
    card.style.left = Math.max(0, Math.min(left - box.left, box.width - width)) + "px";
    card.style.top = Math.max(area.top - box.top, Math.min(top - box.top, area.bottom - box.top - height)) + "px";
  }

  function show(pin, keep = false) {
    clearTimeout(timer);
    pinned = keep;
    if (shown !== pin) {
      shown = pin;
      fill(pin);
      card.hidden = false;
    }
    card.classList.toggle("pinned", keep);
    const at = pin.getBoundingClientRect();
    place(at.left + at.width / 2, at.top + at.height / 2);
    mark(pin);
    label.textContent = hint;
  }

  function hide(now = false) {
    clearTimeout(timer);
    const close = () => {
      shown = null;
      pinned = false;
      card.hidden = true;
      mark(null);
    };
    if (now) close(); else timer = setTimeout(close, 240);
  }

  function showOblast(shape, event) {
    clearTimeout(timer);
    shown = shape;
    pinned = true;
    const own = pins.filter(pin => pin.dataset.oblast === shape.id);
    const head = element("span", "head");
    head.append(element("strong", "", title(shape)));
    card.replaceChildren(head, closeButton());
    if (own.length) {
      const list = element("div", "near all");
      for (const pin of own) {
        const link = element("a");
        link.href = pin.href;
        const image = new Image();
        image.src = tile(pin);
        image.alt = "";
        const text = element("span", "", pin.ariaLabel);
        text.append(element("small", "", cards[pin.dataset.school].craft));
        link.append(image, text);
        list.append(link);
      }
      card.append(list);
    } else card.append(element("p", "", words.none));
    card.classList.add("pinned");
    card.hidden = false;
    place(event.clientX, event.clientY);
    mark(null, shape.id);
  }

  for (const pin of pins) {
    pin.onpointerdown = event => { touch = event.pointerType !== "mouse"; };
    pin.onpointerenter = event => { if (event.pointerType === "mouse") show(pin); };
    pin.onpointerleave = event => { if (event.pointerType === "mouse" && !pinned && !fixed()) hide(); };
    pin.onfocus = () => { if (!touch) show(pin); };
    pin.onblur = () => { if (!pinned && !fixed()) hide(); };
    // A finger first opens the card: the second tap, or a tap on the card, opens the page.
    pin.onclick = event => {
      if (!event.detail || !touch || (shown === pin && pinned)) return;
      event.preventDefault();
      show(pin, true);
    };
  }
  card.onpointerenter = () => clearTimeout(timer);
  card.onpointerleave = event => { if (event.pointerType === "mouse" && !pinned && !fixed()) hide(); };

  for (const shape of oblasts) {
    const own = pins.filter(pin => pin.dataset.oblast === shape.id);
    shape.onpointerenter = event => {
      if (event.pointerType !== "mouse" || pinned) return;
      const names = own.map(pin => pin.ariaLabel);
      label.textContent = title(shape) + (names.length ? ": " + names.join(", ") : "");
      hovered = shape.id;
      for (const item of oblasts) item.classList.toggle("marked", item === shape);
    };
    shape.onpointerleave = () => {
      hovered = "";
      if (pinned) return;
      label.textContent = hint;
      shape.classList.remove("marked");
    };
    shape.onclick = event => showOblast(shape, event);
  }

  document.addEventListener("pointerdown", event => {
    if (pinned && !card.contains(event.target) && !event.target.closest?.(".pin, .oblasts path")) hide(true);
  });
  document.addEventListener("keydown", event => { if (event.key === "Escape" && shown) hide(true); });
  document.addEventListener("keydown", () => { touch = false; }, true);
  // A phone resizes the window while it scrolls: only a new width moves the map.
  addEventListener("resize", () => {
    if (shown && innerWidth !== width) hide(true);
    width = innerWidth;
  });

}

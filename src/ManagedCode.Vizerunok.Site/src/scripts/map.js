const SVG = "http://www.w3.org/2000/svg";

function element(tag, className, ...content) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  node.append(...content);
  return node;
}

/** The patchwork map: a patch rises under the pointer and its swatch says what, where from and since when. */
export async function connectMap(map) {
  const svg = map.querySelector("svg");
  const lift = svg.querySelector(".lift");
  const tags = [...svg.querySelectorAll(".tags text")];
  const { words, cards, oblasts } = await (await fetch(map.dataset.cards)).json();
  const card = element("aside", "swatch");
  card.id = "map-card";
  card.hidden = true;
  map.append(card);
  let shown = null, pinned = false, timer = 0, touch = false;

  const sheet = matchMedia("(width < 1000px)"), header = document.querySelector("header");
  const narrow = () => sheet.matches;

  function raise(shape) {
    lift.replaceChildren();
    if (!shape) return;
    const shadow = document.createElementNS(SVG, "path");
    shadow.setAttribute("class", "fall");
    shadow.setAttribute("d", shape.getAttribute("d"));
    const piece = shape.cloneNode();
    for (const name of ["tabindex", "role", "aria-label", "data-oblast", "data-name"]) piece.removeAttribute(name);
    piece.setAttribute("class", "piece");
    lift.append(shadow, piece);
  }

  function row(name, text) {
    return element("div", "row", element("b", "", name), element("p", "", text));
  }

  function closeButton() {
    const button = element("button", "close", "×");
    button.type = "button";
    button.ariaLabel = words.close;
    button.onclick = () => hide(true);
    return button;
  }

  /** The other ornaments of the same oblast: small swatches that change the card. */
  function neighbours(key, code) {
    const { title, keys } = oblasts[code], shelf = element("div", "shelf-of");
    for (const other of keys) {
      const button = element("button");
      button.type = "button";
      button.title = button.ariaLabel = cards[other].title;
      button.ariaPressed = other === key;
      button.style.backgroundImage = 'url("' + cards[other].tile + '")';
      button.onclick = () => {
        pinned = true;
        card.classList.add("pinned");
        fill(ornament(other, code));
        card.querySelector('.shelf-of [aria-pressed="true"]').focus();
      };
      shelf.append(button);
    }
    return element("div", "oblast", element("b", "", title, " ", element("i", "", keys.length)), shelf);
  }

  function ornament(key, code) {
    const data = cards[key];
    const cloth = element("div", "cloth", element("span", "kind", data.kind));
    cloth.style.backgroundImage = 'url("' + data.tile + '")';
    const link = element("a", "go", words.open, element("span", "", "→"));
    link.href = data.page;
    const text = element("div", "text", element("h3", "", data.title), row(words.what, data.what), row(words.where, data.place));
    for (const key of ["when", "author"]) if (data[key]) text.append(row(words[key], data[key]));
    text.append(link);
    return [neighbours(key, code), cloth, text];
  }

  function place(shape) {
    card.style.left = card.style.top = "";
    if (narrow()) return;
    const at = shape.getBoundingClientRect(), gap = 14, ceiling = header.getBoundingClientRect().bottom + gap;
    const width = card.offsetWidth, height = card.offsetHeight;
    const room = innerWidth - at.right > width + gap * 2;
    const left = room ? at.right + gap : Math.max(gap, at.left - gap - width);
    const top = Math.max(ceiling, Math.min(at.top + at.height / 2 - height / 2, innerHeight - height - gap));
    card.style.left = left + "px";
    card.style.top = top + "px";
  }

  function fill(content) {
    card.replaceChildren(element("div", "paper", ...content), closeButton());
    // On a phone the shelf is one long row: the chosen piece comes to its middle.
    const chosen = card.querySelector('.shelf-of [aria-pressed="true"]'), shelf = chosen?.parentElement;
    if (shelf) shelf.scrollLeft = chosen.offsetLeft - shelf.offsetLeft - (shelf.clientWidth - chosen.offsetWidth) / 2;
  }

  function show(target, keep = false) {
    clearTimeout(timer);
    pinned = keep;
    card.classList.toggle("pinned", keep);
    if (shown === target) return;
    shown = target;
    const shape = target.matches("a") ? target.firstElementChild : target;
    const key = target.dataset.school;
    fill(key ? ornament(key, target.dataset.code)
      : [element("div", "text", element("small", "", target.dataset.name), element("h3", "", words.none), element("p", "", words.why))]);
    card.classList.toggle("plain", !key);
    card.hidden = false;
    raise(shape);
    for (const tag of tags) tag.classList.toggle("off", true);
    place(shape);
  }

  function hide(now = false) {
    clearTimeout(timer);
    const close = () => {
      shown = null;
      pinned = false;
      card.hidden = true;
      raise(null);
      for (const tag of tags) tag.classList.remove("off");
    };
    if (now) close(); else timer = setTimeout(close, 260);
  }

  for (const target of svg.querySelectorAll(".patch, .linen path, .button")) {
    target.addEventListener("pointerdown", event => { touch = event.pointerType !== "mouse"; });
    target.addEventListener("pointerenter", event => { if (event.pointerType === "mouse" && !pinned) show(target); });
    target.addEventListener("pointerleave", event => { if (event.pointerType === "mouse" && !pinned) hide(); });
    target.addEventListener("focus", () => { if (!touch) show(target); });
    target.addEventListener("blur", () => { if (!pinned) hide(); });
    // A finger first opens the swatch: the second tap, or its button, opens the page.
    target.addEventListener("click", event => {
      if (target.dataset.school && (!touch || (shown === target && pinned))) return;
      event.preventDefault();
      show(target, true);
    });
  }
  card.onpointerenter = () => clearTimeout(timer);
  card.onpointerleave = event => { if (event.pointerType === "mouse" && !pinned) hide(); };
  document.addEventListener("pointerdown", event => {
    if (shown && !card.contains(event.target) && !event.target.closest?.(".patch, .linen path, .button")) hide(true);
  });
  document.addEventListener("keydown", event => {
    touch = false;
    if (event.key === "Escape" && shown) hide(true);
  }, true);
  // The swatch always stays whole on the screen: it follows its patch and leaves together with it.
  const follow = () => {
    if (!shown || narrow()) return;
    const shape = shown.matches("a") ? shown.firstElementChild : shown, at = shape.getBoundingClientRect();
    if (at.bottom < header.getBoundingClientRect().bottom || at.top > innerHeight) hide(true); else place(shape);
  };
  addEventListener("scroll", follow, { passive: true });
  addEventListener("resize", follow);
}

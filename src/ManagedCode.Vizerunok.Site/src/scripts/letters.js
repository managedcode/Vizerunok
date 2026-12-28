const SVG = "http://www.w3.org/2000/svg";
const digits = "0123456789abcdefghijklmnopq";
const kinds = { v: "vowel", c: "consonant", d: "digit" };

/** The module packs three stitches of a sign into one character. */
const stitches = sign => Array.from(sign).flatMap(c => {
  const value = digits.indexOf(c);
  return [Math.floor(value / 9), Math.floor(value / 3) % 3, value % 3];
});

function picture(sign) {
  const svg = document.createElementNS(SVG, "svg"), cells = stitches(sign);
  svg.setAttribute("viewBox", "0 0 9 9");
  svg.setAttribute("aria-hidden", "true");
  for (const role of [1, 2]) {
    const path = document.createElementNS(SVG, "path");
    path.setAttribute("d", cells.map((cell, i) => cell === role ? `M${i % 9} ${Math.floor(i / 9)}h1v1h-1z` : "").join(""));
    svg.append(path);
  }
  return svg;
}

/** The same pattern with yellow behind every sign of one letter. */
function lit(svg, number) {
  return svg.replace(new RegExp(`(<g id="[^"]*s${number}" transform="[^"]*">)`), '$1<path fill="#ffd21f" d="M4.5-3.6 12.6 4.5 4.5 12.6-3.6 4.5z"/>');
}

/** Shows the letters under the cloth. A touched letter lights up on the cloth through find(svg), then find(null) puts it out. */
export function letters(section, find) {
  const list = section.querySelector("ol");
  let said, timer;
  return ({ letters, svg }) => {
    clearTimeout(timer);
    section.hidden = !letters.length;
    const now = letters.map(l => l.typed + l.sign).join();
    const symbols = [];
    const numbers = letters.map(({ kind, number }) => {
      if (kind === "s") return -1;
      const key = kind === "d" ? "d" + number : number;
      if (!symbols.includes(key)) symbols.push(key);
      return symbols.indexOf(key);
    });
    const press = (button, i) => {
      clearTimeout(timer);
      for (const other of list.querySelectorAll("[aria-pressed=true]")) other.ariaPressed = false;
      button.ariaPressed = true;
      find(lit(svg, numbers[i]));
      timer = setTimeout(() => { button.ariaPressed = false; find(null); }, 1800);
    };
    // The same name keeps its letters in place: only a new one is sewn anew.
    if (now !== said) {
      said = now;
      list.replaceChildren(...letters.map(({ typed, letter, number, kind, sign }, i) => {
        const item = document.createElement("li");
        item.className = kinds[kind] ?? "space";
        if (kind === "s") return item;
        const button = document.createElement("button"), name = document.createElement("b"), place = document.createElement("small");
        button.type = "button";
        button.ariaPressed = false;
        button.style.setProperty("--turn", i);
        name.textContent = kind === "d" ? typed : letter;
        place.textContent = "№ " + number;
        button.ariaLabel = name.textContent + ", " + place.textContent + ", " + list.dataset[kinds[kind]];
        button.append(picture(sign), name, place);
        item.append(button);
        return item;
      }));
    }
    for (const [i, item] of [...list.children].entries()) if (item.firstChild) item.firstChild.onclick = () => press(item.firstChild, i);
  };
}

const plain = text => text.toLowerCase().replace(/[’'ʼ`´]/g, "").replaceAll("ґ", "г").normalize("NFC");
export const split = text => plain(text).split(/[^\p{L}\p{N}]+/u).filter(Boolean);
/** Endings change in Ukrainian, so a word is also compared without its last vowels: килим and килими, писанок and писанка. */
function stems(word) {
  const stem = word.length < 4 ? word : word.replace(/(ими|ого|ому|ий|ій|ою|ею|ах|ів|[аеиіїоуюяйьyes])$/u, "");
  const short = stem.replace(/[ео](?=[бвгджзклмнпрстфхцчшщ]$)/u, "");
  return { word, long: stem.length > 3 ? stem : word, parts: [stem, short].filter(part => part.length > 2) };
}
/** A short stem fits only a short word, or "рожа" would bring everything "рожеве". */
const fits = ({ word, parts }, other) => other.startsWith(word) || parts.some(part => other.startsWith(part) && (part.length > 3 || other.length < part.length + 3));
const near = ({ long }, other) => long.length > 3 && other.length > 3 && distance(long, other) <= (long.length > 6 ? 2 : 1);

/** How many letters differ between the word and the beginning of another one. */
function distance(word, other) {
  let row = Array.from({ length: other.length + 1 }, (_, i) => i);
  for (let i = 1; i <= word.length; i++) {
    const next = [i];
    for (let j = 1; j <= other.length; j++) next[j] = Math.min(next[j - 1] + 1, row[j] + 1, row[j - 1] + (word[i - 1] !== other[j - 1]));
    row = next;
  }
  return Math.min(...row.slice(Math.max(0, word.length - 2)));
}

const weights = [8, 4, 3, 1];

/** Keys of the ornaments that hold every word of the query, best first. Without any it takes the nearest spelling. */
export function find(index, query) {
  const words = split(query).map(stems);
  if (!words.length) return { keys: [], exact: true };
  const rank = same => index.map(([key, fields], order) => {
    let score = 0;
    for (const word of words) {
      const best = Math.max(...fields.map((field, i) => field.some(other => same(word, other)) ? weights[i] : 0));
      if (!best) return null;
      score += best;
    }
    return { key, score, order };
  }).filter(Boolean).sort((a, b) => b.score - a.score || a.order - b.order).map(({ key }) => key);
  const exact = rank(fits);
  if (exact.length) return { keys: exact, exact: true };
  return { keys: rank((word, other) => fits(word, other) || near(word, other)), exact: false };
}

/** The field over the atlas. The answers take the place of the map and the shelves. */
export function connectSearch(form) {
  const field = form.querySelector("input"), found = document.getElementById("found");
  const [title, cards] = found.children;
  // A ready pattern comes with its download buttons.
  const shown = new Map([...document.querySelectorAll(".shelf .card")].reverse().map(card => [card.dataset.school, card.closest(".swatches>div") ?? card]));
  let index;
  const load = () => index ??= fetch(form.dataset.index).then(r => { if (!r.ok) throw new Error(r.status); return r.json(); })
    .then(data => Object.entries(data).map(([key, fields]) => [key, fields.map(split)]))
    .catch(error => { index = undefined; throw error; });

  async function show() {
    const query = field.value.trim();
    const address = new URL(location);
    if (query) address.searchParams.set("q", query); else address.searchParams.delete("q");
    history.replaceState(history.state, "", address);
    if (!query) { document.body.classList.remove("searching"); found.hidden = true; return; }
    let keys = [], text;
    try {
      const result = find(await load(), query);
      if (query !== field.value.trim()) return;
      keys = result.keys;
      text = !keys.length ? form.dataset.none : result.exact ? `${form.dataset.found}: ${keys.length}` : form.dataset.near;
    } catch { text = form.dataset.failed; }
    title.textContent = text;
    cards.replaceChildren(...keys.map(key => shown.get(key)?.cloneNode(true)).filter(Boolean));
    found.hidden = false;
    document.body.classList.add("searching");
  }

  field.addEventListener("focus", () => load().catch(() => { /* Typing tries again. */ }), { once: true });
  field.addEventListener("input", show);
  field.addEventListener("keydown", event => { if (event.key === "Escape" && field.value) { event.preventDefault(); field.value = ""; show(); } });
  form.addEventListener("submit", event => { event.preventDefault(); field.blur(); });
  field.value = new URLSearchParams(location.search).get("q") ?? field.value;
  if (field.value) show();
}

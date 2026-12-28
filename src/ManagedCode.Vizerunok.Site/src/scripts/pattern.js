/** What a pattern is made of when nobody has chosen anything. */
export const defaults = { style: "abstract", shape: "cover", figure: "any", roundness: 0, calm: 0, theme: "traditional", color: "", harmony: "", ground: "",
  scheme: "", grid: null, variety: null, arrangement: "", mix: "one", subject: "any", invent: null };

export const choices = { mix: ["one", "blend", "free"], subject: ["any", "geometric", "plants", "animals", "things"] };

/** Asks the module for a pattern and gives its answer names. */
export async function generate(call, uk, options) {
  const { name, schools = [], shape, style, figure, roundness, calm, theme, color, invent, ...rest } = { ...defaults, ...options };
  const { scheme, grid, variety, arrangement, harmony, ground, mix, subject } = rest;
  const settings = { scheme, grid, variety, arrangement, harmony, ground, mix, subject, ...(invent === null ? {} : { invent }) };
  const fields = await call("Generate", name, schools, shape, style, figure, roundness, calm, theme, color, uk, settings);
  const [svg, key, story] = fields;
  const [built, across, different, laid, motifs, seamless, ...keys] = fields.slice(8);
  return { svg, key, story, results: fields.slice(3, 8), scheme: built, grid: across, variety: different, arrangement: laid,
    motifs: motifs.split(" "), seamless: seamless === "true", keys };
}

/** The last pattern of this visit goes from page to page. A reload starts with a new name. */
export function remember(options) {
  try { sessionStorage.setItem("pattern", fragment(options)); } catch { /* Storage is optional. */ }
}
export function recall() {
  try {
    if (performance.getEntriesByType("navigation")[0]?.type === "reload") sessionStorage.removeItem("pattern");
    const kept = sessionStorage.getItem("pattern");
    return kept ? new URLSearchParams(kept.slice(1)) : null;
  } catch { return null; }
}

/** The address of a pattern: only what differs from the usual. */
export function fragment({ schools = [], ...options }) {
  const params = new URLSearchParams();
  if (schools.length) params.set("school", schools.join("+"));
  for (const [key, value] of Object.entries(options)) {
    if (value !== defaults[key] && value !== "" && value != null) params.set(key, value);
  }
  return "#" + params;
}

const moods = ["kupalanight", "steppeandsky", "poppies", "viburnum", "sunflower", "flax", "blacksea", "dniproreeds", "hoverla", "firedclay", "indigo", "brass", "autumnvines"];

/** A numbered surprise. The number repeats it: half of them keep the colours of the ornament. */
export function surprise(number, mix, subject) {
  const theme = number % 2 ? moods[Math.floor(number / 2) % moods.length] : "traditional";
  return { ...defaults, schools: [], name: "№ " + number, mix, subject, theme: mix === "one" ? "traditional" : theme };
}

export const lot = () => 10000 + Math.floor(Math.random() * 90000);

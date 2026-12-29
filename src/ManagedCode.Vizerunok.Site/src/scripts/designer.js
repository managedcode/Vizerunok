/** The buttons of the layout, each with what it asks of the module. */
export const layouts = {
  letters: { scheme: "letters", arrangement: "" }, repeat: { scheme: "repeat", arrangement: "straight" },
  checkerboard: { scheme: "repeat", arrangement: "checkerboard" }, brick: { scheme: "repeat", arrangement: "brick" },
  bands: { scheme: "bands", arrangement: "" }, medallion: { scheme: "medallion", arrangement: "" },
  radial: { scheme: "radial", arrangement: "" }, axis: { scheme: "axis", arrangement: "" }
};
/** Links may still carry a grid and a number of motifs. */
export const automatic = { scheme: ["letters", "repeat", "bands", "medallion", "radial", "axis"], arrangement: ["straight", "checkerboard", "brick", "mirror"],
  grid: [1, 2, 3, 4, 6, 8], variety: [1, 2, 3, 4, 5] };
const rectangle = shape => shape === "card" || shape === "strip";
/** A long picture has no middle, so it takes only what runs along it. */
export const fits = (layout, shape) => !rectangle(shape) || !["medallion", "radial", "axis"].includes(layout);
export const layoutOf = ({ scheme, arrangement }) => scheme === "repeat" && ["checkerboard", "brick"].includes(arrangement) ? arrangement : scheme;

function valid(o) {
  const repeat = o.scheme === "repeat" || (!o.scheme && (o.arrangement || (o.grid && !rectangle(o.shape))));
  if (o.arrangement && (!repeat || (o.grid % 2 === 1 && o.arrangement !== "straight"))) return false;
  return !(repeat && o.grid === 1 && o.schools.length > 1 && !rectangle(o.shape));
}

/** Leaves only the settings that go together. */
export function normalize(o) {
  for (const [key, values] of Object.entries(automatic)) if (!values.includes(o[key])) o[key] = key === "grid" || key === "variety" ? null : "";
  if (!fits(o.scheme, o.shape)) Object.assign(o, { scheme: "bands", arrangement: "" });
  if (o.scheme === "letters") Object.assign(o, { grid: null, variety: null, arrangement: "" });
  if (o.variety < o.schools.length) o.variety = null;
  if (!valid(o)) o.arrangement = "";
  if (!valid(o)) o.grid = null;
  return o;
}

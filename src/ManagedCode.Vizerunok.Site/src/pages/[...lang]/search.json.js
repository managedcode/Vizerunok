import { edition, languages } from "../../lib/site.js";

export const getStaticPaths = languages;

/** The words of every ornament for the search, the most telling first: name, place, kind, the rest. */
export function GET({ props: { lang } }) {
  const { schools, lands, shelves } = edition(lang);
  const twin = edition(lang === "uk" ? "en" : "uk");
  const shelved = (groups, key) => groups.filter(g => g.schools.some(s => s.key === key)).map(g => g.title);
  const text = parts => parts.flat().filter(Boolean).join(" ");
  return new Response(JSON.stringify(Object.fromEntries(schools.map(s => {
    const other = twin.find(s.key);
    return [s.key, [
      text([s.title, s.label, other.title, other.label]),
      text([s.place.text, s.region, s.oblast, shelved(lands, s.key), other.place.text, shelved(twin.lands, s.key)]),
      text([s.craft, shelved(shelves, s.key), s.author?.text, other.craft, shelved(twin.shelves, s.key)]),
      text([s.description.text, s.usage.text, s.technique.text, s.colors.text, s.motifs.flatMap(m => [m.name, m.description])]),
    ]];
  }))));
}

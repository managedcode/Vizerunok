import { edition, languages } from "../../lib/site.js";

export const getStaticPaths = languages;

/** What the swatch on the map says: every ornament, and the ornaments of each oblast. */
export function GET({ props: { lang } }) {
  const { t, map, lands, schools, page, tile } = edition(lang);
  const words = {
    what: t("What it is", "Що це"), where: t("Where from", "Звідки"), when: t("Since when", "Відколи"),
    author: t("Author and year", "Автор і рік"), open: t("Read the story", "Читати історію"), close: t("Close", "Закрити"),
    none: t("Still plain canvas", "Поки чиста канва"),
    why: t("We are looking for ornaments from here. A new one appears only when a museum object or a publication confirms it.",
      "Шукаємо орнаменти звідси. Новий з’явиться тут, щойно його підтвердить музейна річ або публікація."),
  };
  const cards = Object.fromEntries(schools.map(s => [s.key, {
    kind: s.modern ? t("Modern ornament", "Сучасний орнамент") : s.craft,
    title: s.title, place: s.place.text, tile: tile(s.key), page: page(s.key),
    what: s.modern ? s.description.text : s.usage.text || s.description.text,
    when: s.earliest?.text, author: s.author && `${s.author.text}, ${s.created}`,
  }]));
  // Kyiv lies inside its oblast and Sevastopol beside Crimea: on the map they share one piece.
  const joined = { "UA-32": ["UA-30"], "UA-43": ["UA-40"] };
  const pieces = [...map.patches, ...map.buttons];
  const oblasts = Object.fromEntries([...new Set(pieces.map(p => p.code))].map(code => {
    const own = lands.filter(l => l.key === code || joined[code]?.includes(l.key));
    const keys = [...own.flatMap(l => l.schools.map(s => s.key)), ...pieces.filter(p => p.code === code).map(p => p.key)];
    return [code, { title: own.map(l => l.title).join(", "), keys: [...new Set(keys)] }];
  }));
  return new Response(JSON.stringify({ words, cards, oblasts }));
}

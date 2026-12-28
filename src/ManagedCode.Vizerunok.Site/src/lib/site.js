import en from "../data/en.json";
import uk from "../data/uk.json";
import { museum } from "./names.js";

const editions = { en, uk };
export const base = import.meta.env.BASE_URL.replace(/\/?$/, "/");
export const repository = "https://github.com/managedcode/Vizerunok";

/** Both languages share every page: English at the root and Ukrainian under uk/. */
export const languages = () => [{ params: { lang: undefined }, props: { lang: "en" } }, { params: { lang: "uk" }, props: { lang: "uk" } }];

export const json = value => JSON.stringify(value).replaceAll("<", "\\u003c");

/** The atlas goes from the west to the south. The last words are the lands of the data that belong here. */
const regions = [
  ["carpathians", "Carpathians and Bukovyna", "Карпати й Буковина", "carpathians"],
  ["halychyna", "Halychyna and Podillia", "Галичина й Поділля", "podillia"],
  ["north", "Volyn, Polissia and Chernihiv region", "Волинь, Полісся й Чернігівщина", "north"],
  ["dnipro", "Dnipro lands and Slobozhanshchyna", "Наддніпрянщина й Слобожанщина", "dnipro"],
  ["south", "South, east and Crimea", "Південь, схід і Крим", "steppe", "crimea"],
];

export function edition(lang) {
  const data = editions[lang];
  const uk = lang === "uk";
  const t = (english, ukrainian) => uk ? ukrainian : english;
  const home = base + t("", "uk/");
  const plural = (n, english, one, few, many) => {
    if (!uk) return english;
    if (n % 100 >= 11 && n % 100 <= 14) return many;
    return n % 10 === 1 ? one : n % 10 >= 2 && n % 10 <= 4 ? few : many;
  };
  const historical = data.schools.filter(s => !s.modern), modern = data.schools.filter(s => s.modern);
  const lands = regions.map(([key, english, ukrainian, ...parts]) => ({ key, title: t(english, ukrainian), schools: historical.filter(s => parts.includes(s.land)) }));
  const brand = t("Vizerunok", "Візерунок");
  const year = n => n < 0 ? t(`${-n} BC`, `${-n} до н. е.`) : String(n);
  return { ...data, lang, uk, t, home, plural, historical, modern, lands, brand, year,
    page: key => `${home}schools/${key}/`,
    tile: key => `${home}schools/${key}.svg`,
    find: key => data.schools.find(s => s.key === key) };
}

export function kindName(kind, t) {
  return {
    Museum: t("Museum", "Музей"), Book: t("Book", "Книжка"), Article: t("Article", "Стаття"), Register: t("Heritage register", "Реєстр спадщини"),
    Encyclopedia: t("Encyclopedia", "Енциклопедія"), Wikipedia: t("Wikipedia", "Вікіпедія"), News: t("News", "Новини"), Website: t("Website", "Сайт"),
  }[kind];
}

/** The way our constructor puts the motifs together, in words. */
export function composition(schemes, t) {
  const names = {
    bands: t("in bands, like a towel or a sleeve", "смугами, як на рушнику чи рукаві"),
    repeat: t("in an even grid", "у рівній сітці"),
    radial: t("in rays from the middle", "променями від середини"),
    medallion: t("one large motif in the middle and a border around it", "великий мотив посередині й облямівка довкола"),
    axis: t("in two mirrored halves, like a tree", "двома дзеркальними половинами, як дерево"),
  };
  return schemes.map(s => names[s]).join(t(", or ", " або "));
}

/** Author, title and year. Some titles already carry the other two. */
export function sourceTitle({ author, title, year }, uk) {
  const known = author && title.includes(author.split(" ").at(-1));
  return (author && !known ? `${author}. ` : "") + museum(title, uk) + (year && !title.includes(year) ? `, ${year}` : "");
}

import en from "../data/en.json";
import uk from "../data/uk.json";
import { museum } from "./names.js";
import occasions from "./occasions.json";
import looks from "./patterns.json";

const editions = { en, uk };
export const base = import.meta.env.BASE_URL.replace(/\/?$/, "/");
export const repository = "https://github.com/managedcode/Vizerunok";

/** Both languages share every page: English at the root and Ukrainian under uk/. */
export const languages = () => [{ params: { lang: undefined }, props: { lang: "en" } }, { params: { lang: "uk" }, props: { lang: "uk" } }];

export const json = value => JSON.stringify(value).replaceAll("<", "\\u003c");

/** Oblasts: code, the word that names each one in the data, and the names of the two editions. */
const oblasts = [
  ["UA-05", "Вінницьк", "Vinnytsia", "Вінниччина"], ["UA-07", "Волинськ", "Volyn", "Волинь"], ["UA-12", "Дніпропетровськ", "Dnipropetrovsk", "Дніпропетровщина"],
  ["UA-14", "Донецьк", "Donetsk", "Донеччина"], ["UA-18", "Житомирськ", "Zhytomyr", "Житомирщина"], ["UA-21", "Закарпатськ", "Zakarpattia", "Закарпаття"],
  ["UA-23", "Запорізьк", "Zaporizhzhia", "Запоріжжя"], ["UA-26", "Івано-Франківськ", "Ivano-Frankivsk", "Івано-Франківщина"], ["UA-30", "місто Київ", "Kyiv city", "Київ"],
  ["UA-32", "Київська", "Kyiv oblast", "Київщина"], ["UA-35", "Кіровоградськ", "Kirovohrad", "Кіровоградщина"], ["UA-43", "Крим", "Crimea", "Крим"],
  ["UA-09", "Луганськ", "Luhansk", "Луганщина"], ["UA-46", "Львівськ", "Lviv", "Львівщина"], ["UA-48", "Миколаївськ", "Mykolaiv", "Миколаївщина"],
  ["UA-51", "Одеськ", "Odesa", "Одещина"], ["UA-53", "Полтавськ", "Poltava", "Полтавщина"], ["UA-56", "Рівненськ", "Rivne", "Рівненщина"],
  ["UA-40", "Севастополь", "Sevastopol", "Севастополь"], ["UA-59", "Сумськ", "Sumy", "Сумщина"], ["UA-61", "Тернопільськ", "Ternopil", "Тернопільщина"],
  ["UA-63", "Харківськ", "Kharkiv", "Харківщина"], ["UA-65", "Херсонськ", "Kherson", "Херсонщина"], ["UA-68", "Хмельницьк", "Khmelnytskyi", "Хмельниччина"],
  ["UA-71", "Черкаськ", "Cherkasy", "Черкащина"], ["UA-77", "Чернівецьк", "Chernivtsi", "Чернівеччина"], ["UA-74", "Чернігівськ", "Chernihiv", "Чернігівщина"],
  ["abroad", "нині Польща", "Now in Poland", "Нині Польща"],
];

/** What people decorated. The last words are the objects of the data that belong here. */
const kinds = [
  ["shirts", "Embroidered shirts", "Вишиванки", "shirts"],
  ["wedding", "Wedding", "Весільне"],
  ["feast", "Feasts", "Святкове"],
  ["rite", "Rites", "Обрядове"],
  ["rushnyky", "Rushnyky, ritual towels", "Рушники", "rushnyky"],
  ["carpets", "Carpets and blankets", "Килими, коци, ліжники", "carpets", "runners", "blankets"],
  ["pysanky", "Pysanky, Easter eggs", "Писанки", "eggs"],
  ["houses", "Painted houses", "Розпис хат", "walls", "stoves", "facades"],
  ["dishes", "Dishes and tiles", "Посуд і кахлі", "pottery"],
  ["cloth", "Skirts, cloth, kerchiefs and belts", "Плахти, тканини, хустки й пояси", "cloth", "kerchiefs", "belts"],
  ["beads", "Beads and jewellery", "Бісер і прикраси", "collars"],
  ["wood", "Wood", "Дерево", "wood"],
  ["metal", "Metal", "Метал", "metal"],
  ["paper", "Paper", "Папір", "paper"],
  ["bread", "Gingerbread and ritual bread", "Пряники й обрядовий хліб", "gingerbread"],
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
  const collect = (groups, of) => groups.map(([key, english, ukrainian, ...parts]) => ({ key, title: t(english, ukrainian), schools: data.schools.filter(s => of(s, key, parts)) })).filter(g => g.schools.length);
  // An ornament of several oblasts stands in each of them.
  const homes = Object.fromEntries(editions.uk.schools.map(s => {
    const named = oblasts.filter(([, word]) => s.oblast.includes(word)).map(([code]) => code);
    return [s.key, named.includes("abroad") ? ["abroad"] : named.length ? named : [s.code]];
  }));
  const lands = collect(oblasts.map(([code, , english, ukrainian]) => [code, english, ukrainian]), (s, code) => homes[s.key].includes(code)).sort((a, b) => a.title.localeCompare(b.title, lang));
  const shelves = collect(kinds, (s, key, parts) => parts.includes(s.thing) || occasions[s.key]?.[key]);
  // What the seamless tile of an ornament shows. An ornament that nobody has sorted yet counts as geometric.
  const patterns = [["geometric", "Geometric patterns", "Геометричні патерни"], ["floral", "Floral patterns", "Квіткові й рослинні патерни"], ["figures", "Birds, animals and figures", "Птахи, звірі й фігури"]]
    .map(([key, english, ukrainian]) => ({ key, title: t(english, ukrainian), schools: data.schools.filter(s => key === (looks.floral.includes(s.key) ? "floral" : looks.figures.includes(s.key) ? "figures" : "geometric")) }));
  const brand = t("Vizerunok", "Візерунок");
  const year = n => n < 0 ? t(`${-n} BC`, `${-n} до н. е.`) : String(n);
  return { ...data, lang, uk, t, home, plural, historical, modern, lands, shelves, patterns, occasions, brand, year,
    page: key => `${home}schools/${key}/`,
    tile: key => `${home}schools/${key}.svg`,
    seamless: key => `${home}patterns/${key}.svg`,
    find: key => data.schools.find(s => s.key === key) };
}

export function kindName(kind, t) {
  return {
    Museum: t("Museum", "Музей"), Book: t("Book", "Книжка"), Article: t("Article", "Стаття"), Register: t("Heritage register", "Реєстр спадщини"),
    Encyclopedia: t("Encyclopedia", "Енциклопедія"), Wikipedia: t("Wikipedia", "Вікіпедія"), News: t("News", "Новини"), Website: t("Website", "Сайт"),
  }[kind];
}

/** The way our generator puts the motifs together, in words. */
export function composition(schemes, t) {
  const names = {
    bands: t("in bands, like a towel or a sleeve", "смугами, як на рушнику чи рукаві"),
    repeat: t("in an even grid", "у рівній сітці"),
    radial: t("in rays from the middle", "променями від середини"),
    medallion: t("around one large motif in the middle", "довкола одного великого посередині"),
    axis: t("in two mirrored halves, like a tree", "двома дзеркальними половинами, як дерево"),
  };
  // A comparison closes with a comma before the next way.
  return schemes.map(s => names[s]).reduce((all, next) => all + t(", or ", all.includes(", як") ? ", або " : " або ") + next);
}

/** What a search engine shows under the title: the name, the land, what the ornament looks like and what the page gives. */
export function summary({ title, region, description }, t) {
  // «Волинська писанка» already says «Волинь».
  const land = region.split(", ").filter(part => !title.includes(part.slice(0, 5))).join(", ");
  const name = land ? `${title}, ${land}.` : `${title}.`;
  // An initial before a surname does not end a sentence.
  const sentences = description.text.split(/(?<!(?:^|[^\p{L}])\p{Lu}\.)(?<=[.!?]) (?=\p{Lu}|\d)/u);
  const full = t("Motifs, history, sources and a free seamless SVG.", "Мотиви, історія, джерела й безшовний патерн у SVG.");
  for (const rest of [full, t("Free seamless SVG.", "Безшовний патерн у SVG.")]) {
    let count = sentences.length;
    while (count && [name, ...sentences.slice(0, count), rest].join(" ").length > 165) count--;
    if (count) return [name, ...sentences.slice(0, count), rest].join(" ");
  }
  return `${name} ${full}`;
}

/** Author, title and year. Some titles already carry the other two. */
export function sourceTitle({ author, title, year }, uk) {
  const known = author && title.includes(author.split(" ").at(-1));
  return (author && !known ? `${author}. ` : "") + museum(title, uk) + (year && !title.includes(year) ? `, ${year}` : "");
}

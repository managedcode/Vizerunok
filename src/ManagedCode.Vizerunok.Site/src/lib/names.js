/** Museum names in English. The data keeps every source in its own language. */
const museums = [
  ["Музей Івана Гончара", "Ivan Honchar Museum"],
  ["Музей етнографії та художнього промислу, Львів", "Museum of Ethnography and Crafts, Lviv"],
  ["Музей етнографії та художнього промислу", "Museum of Ethnography and Crafts, Lviv"],
  ["Колекція «Відкрита скриня»", "Open Chest collection"],
  ["Національний музей історії України", "National Museum of the History of Ukraine"],
  ["Музей народної архітектури та побуту України · «Вишиваний оберіг»", "Museum of Folk Architecture and Life of Ukraine"],
  ["Музейний фонд України · портал", "Museum Fund of Ukraine"],
  ["Запорізький обласний краєзнавчий музей", "Zaporizhzhia Regional Museum of Local History"],
  ["Харківський історичний музей імені М. Ф. Сумцова", "Sumtsov Kharkiv Historical Museum"],
  ["Російський етнографічний музей, Санкт-Петербург, Росія", "Russian Museum of Ethnography, Saint Petersburg, Russia"],
  ["Маріупольський краєзнавчий музей · Укрінформ", "Mariupol Museum of Local History, photo by Ukrinform"],
  ["Маріупольський краєзнавчий музей", "Mariupol Museum of Local History"],
  ["Петриківка 1913 року", "Petrykivka in 1913"],
  ["Крымское историческое обозрение", "Krymskoe istoricheskoe obozrenie"],
  ["Этнография Крыма XIX–XXI вв. и современные этнокультурные процессы", "Etnografiya Kryma XIX–XXI vv. i sovremennye etnokulturnye protsessy"],
];

/** Page and picture numbers. */
const words = [["вып", "issue"], ["с", "p."], ["стор", "p."], ["рис", "fig."], ["іл", "fig."], ["мал", "fig."], ["Арк", "sheet"], ["Табл", "plate"], ["Фото", "photo"], ["фото", "photo"], ["Картка", "card"], ["картка", "card"], ["манжет", "cuff"], ["і", "and"]]
  .map(([word, english]) => [new RegExp(`(?<!\\p{L})${word}(?!\\p{L})\\.?`, "giu"), english]);

const first = { є: "ye", ї: "yi", й: "y", ю: "yu", я: "ya" };
const letters = {
  а: "a", б: "b", в: "v", г: "h", ґ: "g", д: "d", е: "e", є: "ie", ж: "zh", з: "z", и: "y", і: "i", ї: "i", й: "i", к: "k", л: "l", м: "m", н: "n", о: "o",
  п: "p", р: "r", с: "s", т: "t", у: "u", ф: "f", х: "kh", ц: "ts", ч: "ch", ш: "sh", щ: "shch", ь: "", ю: "iu", я: "ia", "’": "",
};

/** The official Ukrainian romanization of 2010. */
const romanize = text => text.replace(/[\u0400-\u04ff][\u0400-\u04ff’]*/g, word => Array.from(word, (letter, i) => {
  const small = letter.toLowerCase();
  const latin = (i === 0 && first[small]) || (small === "г" && word[i - 1]?.toLowerCase() === "з" ? "gh" : letters[small] ?? letter);
  if (letter === small) return latin;
  return word.length > 1 && word === word.toUpperCase() ? latin.toUpperCase() : latin.charAt(0).toUpperCase() + latin.slice(1);
}).join(""));

/** The museum in the reader's language, for a title that otherwise keeps its own. */
export const museum = (text, uk) => uk ? text : museums.reduce((all, [ukrainian, english]) => all.replace(ukrainian, english), text);

/** Where an object is kept, without a Ukrainian letter for an English reader. */
export const keeper = (text, uk) => uk ? text : romanize(words.reduce((all, [word, english]) => all.replace(word, english), museum(text, uk)));

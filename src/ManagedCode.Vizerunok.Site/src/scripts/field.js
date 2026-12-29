/** Keeps a long name whole: its letters grow smaller until it fits the line. */
export function fitted(field) {
  const fit = () => {
    field.style.fontSize = "";
    const part = field.clientWidth / field.scrollWidth;
    if (part < 1) field.style.fontSize = parseFloat(getComputedStyle(field).fontSize) * part * .98 + "px";
  };
  new ResizeObserver(fit).observe(field.parentElement);
  return fit;
}

const vowel = "[аеєиіїоуюя]", consonant = "[бвгґджзйклмнпрстфхцчшщ]";
const syllable = new RegExp(`(${vowel}(?:${consonant}|[ьʼ'’])*?)(?=${consonant}[ьʼ'’]?${vowel})`, "giu");

/** Places where a long Ukrainian word may break in a narrow caption. Browsers know no such rules, so words would break anywhere. */
export const soft = text => text.replace(/[\p{L}ʼ'’]{9,}/gu, word =>
  word.replace(syllable, (part, _, at) => at + part.length < 3 || word.length - at - part.length < 3 ? part : part + "\u00ad"));

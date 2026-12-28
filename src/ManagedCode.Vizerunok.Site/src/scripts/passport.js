import { home } from "./place.js";
import { svgUrl } from "./render.js";

const $ = id => document.getElementById(id);

function link(url, label) {
  const a = document.createElement("a");
  a.href = url;
  a.textContent = label;
  return a;
}

export function passport(drawing, schools, uk) {
  const { options, story, keys, results } = drawing;
  const sections = story.split("\n\n");
  // A name in letters explains itself in one part, an ornament in two.
  const spelt = drawing.letters.length > 0;
  const composition = spelt ? sections[1].split("\n") : sections[2].split("\n").slice(1);
  const style = sections[spelt ? 2 : 3].split("\n");
  $("traditions").replaceChildren(...keys.map(k => link(home + "schools/" + k + "/", schools[k].title)));
  $("reason").textContent = options.schools.length
    ? uk ? "Орнамент обрано вручну, а ім’я «" + options.name + "» розставляє його мотиви." : "You picked the ornament, and the name “" + options.name + "” arranges its motifs."
    : uk ? "Ім’я «" + options.name + "» завжди дає цей візерунок: завтра, через рік і на іншому пристрої." : "The name “" + options.name + "” always gives this pattern: tomorrow, next year and on any device.";
  $("composition").textContent = composition.join(" ");
  $("contrast").textContent = style.at(-1);
  const sources = new Map(keys.flatMap(k => schools[k].sources.map(s => [s.url, s.name])));
  $("citations").replaceChildren(...Array.from(sources, ([url, label]) => link(url, label + " ↗")));
  if ($("txt").href.startsWith("blob:")) URL.revokeObjectURL($("txt").href);
  $("txt").href = URL.createObjectURL(new Blob([story], { type: "text/plain;charset=utf-8" }));
  $("txt").download = "vizerunok.txt";
  const src = svgUrl(drawing.svg);
  for (const row of results) {
    const [vision, ratio, delta, pass] = row.split(" ");
    const view = $("view-" + vision);
    const preview = view.querySelector("img");
    if (vision === "Full" && preview.src.startsWith("blob:")) URL.revokeObjectURL(preview.src);
    preview.src = src;
    if (vision !== "Full") preview.style.filter = "url(#" + vision + ")";
    const numbers = ratio + "∶1 · Δ " + delta;
    view.querySelector("div").textContent = uk ? numbers.replaceAll(".", ",") : numbers;
    const [ok, fail] = view.querySelectorAll("strong");
    ok.hidden = pass !== "True";
    fail.hidden = !ok.hidden;
  }
  $("passport").hidden = false;
}

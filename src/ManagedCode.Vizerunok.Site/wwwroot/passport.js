import { initial } from "./card.js";
import { svgUrl } from "./render.js";

const $ = id => document.getElementById(id);

function link(url, label) {
  const a = document.createElement("a");
  a.href = url;
  a.textContent = label;
  return a;
}

function command(line) {
  const parts = [];
  const end = line.indexOf(" -- ");
  const prefix = line.slice(0, end).split(/ (?=--)/);
  for (const option of [...prefix, line.slice(end + 1)]) {
    const span = document.createElement("span");
    span.textContent = option;
    if (parts.length) parts.push(" ");
    parts.push(span);
  }
  $("command").replaceChildren(...parts);
}

export function passport(drawing, schools, uk) {
  const { options, story, keys, tile, strip, results } = drawing;
  const { name } = options;
  const sections = story.split("\n\n");
  const [why, ...composition] = sections[2].split("\n");
  const style = sections[3].split("\n");
  const [version, line] = sections[4].split("\n");
  $("owner").textContent = uk ? "«" + name + "»" : "“" + name + "”";
  const stamp = document.querySelector(".initial");
  stamp.style.backgroundImage = 'url("' + tile.src + '")';
  stamp.firstElementChild.textContent = initial(name);
  document.querySelector(".band").style.backgroundImage = 'url("' + strip.src + '")';
  $("traditions").replaceChildren(...keys.map(k => link("schools/" + k + "/", schools[k].title)));
  $("reason").textContent = why;
  $("composition").textContent = composition.join(" ");
  $("style-note").textContent = style.slice(0, options.harmony ? 2 : 1).join(" ");
  $("contrast").textContent = style.at(-1);
  $("version").textContent = version;
  command(line);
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

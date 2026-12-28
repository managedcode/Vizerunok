import { lands, pass, theme } from "./music/score.js";
import { band } from "./music/band.js";

const names = { carpathians: ["Carpathians", "Карпати"], north: ["Polissia", "Полісся"], dnipro: ["Dnipro", "Наддніпрянщина"],
  podillia: ["Podillia", "Поділля"], steppe: ["The Steppe", "Степ"], crimea: ["Crimea", "Крим"] };
const loading = {};
export const load = () => loading.tone ??= import("./vendor/tone/Tone.js").then(() => globalThis.Tone).catch(error => { delete loading.tone; throw error; });

/** Plays the tune of the current pattern while the button is pressed. */
export function player(button, current) {
  const still = matchMedia("(prefers-reduced-motion: reduce)");
  const label = button.querySelector("span"), quiet = label.textContent;
  let Tone, players, meter, on = false, tune, number, queue, begin, timer, frame, change;

  function choose() {
    const { name, land: wanted, calm = 0, roundness = 0 } = current();
    const land = lands[wanted] ? wanted : "dnipro";
    tune = theme(name, land);
    tune.calm = calm;
    players.tone.frequency.rampTo(7600 - 3400 * roundness, .5);
    number = 0;
    queue = [];
    begin = Tone.now() + .15;
    button.dataset.tune = wanted + "/" + name;
    label.textContent = names[land][document.documentElement.lang === "uk" ? 1 : 0];
  }
  function feed() {
    // Notes are written a little ahead of the ear, so a busy page does not break the rhythm.
    const horizon = Tone.now() + .9;
    while (!queue.length || begin + queue[0].time < horizon) {
      if (!queue.length) {
        const next = pass(tune, number, tune);
        if (number) begin += tune.length;
        if (begin + next.notes[0].time > horizon + 2 && number) break;
        tune.length = next.length;
        queue = next.notes;
        number++;
        continue;
      }
      const note = queue.shift();
      if (begin + note.time > Tone.now()) players.play(note, begin + note.time);
      if (!queue.length) queue = [];
    }
  }
  const fade = (level, seconds) => {
    const { gain } = players.master;
    gain.cancelScheduledValues(Tone.now());
    gain.rampTo(level, seconds);
  };

  // The button is a small embroidery: its stitches rise with the sound, the same on all four sides.
  const cells = [...button.querySelectorAll("rect")];
  function draw(time) {
    frame = requestAnimationFrame(draw);
    if (time - (draw.last || 0) < 85) return;
    draw.last = time;
    const levels = meter.getValue();
    const heights = [1, 3, 6, 12].map((bin, i) => Math.max(0, Math.min(4, (levels[bin] + 74 - i * -4) / 11)));
    cells.forEach((cell, i) => {
      const x = Math.abs(i % 7 - 3), y = Math.abs(Math.floor(i / 7) - 3);
      cell.style.opacity = y < heights[x] - x * .35 || x + y === 0 ? 1 : .14;
    });
  }

  async function start() {
    Tone = await load();
    // Some phones let sound begin only inside a touch: if this one came too late, the next one starts it.
    document.addEventListener("pointerup", () => Tone.start(), { once: true });
    Tone.start();
    if (!players) {
      meter = new Tone.Analyser("fft", 32);
      const out = new Tone.Gain(1);
      out.connect(meter);
      out.toDestination();
      players = await band(Tone, out);
    }
    if (!on) return;
    choose();
    fade(1, 1.2);
    feed();
    timer = setInterval(feed, 180);
    if (!still.matches) frame = requestAnimationFrame(draw);
  }
  function stop() {
    clearInterval(timer);
    clearTimeout(change);
    cancelAnimationFrame(frame);
    for (const cell of cells) cell.style.opacity = "";
    label.textContent = quiet;
    if (players) fade(0, .5);
  }
  function toggle() {
    on = !on;
    button.setAttribute("aria-pressed", on);
    if (on) start().catch(() => { on = false; button.setAttribute("aria-pressed", false); button.hidden = true; });
    else stop();
  }
  document.addEventListener("pattern", () => {
    if (!on || !players) return;
    clearTimeout(change);
    change = setTimeout(() => {
      const { name, land } = current();
      if (button.dataset.tune === land + "/" + name) return;
      clearInterval(timer);
      fade(0, .7);
      change = setTimeout(() => { choose(); fade(1, .8); feed(); timer = setInterval(feed, 180); }, 950);
    }, 700);
  });
  document.addEventListener("visibilitychange", () => {
    if (!on || !players) return;
    const context = Tone.getContext().rawContext;
    if (document.hidden) context.suspend(); else context.resume();
  });
  return { toggle };
}

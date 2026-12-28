// Every tune here is composed by this file. It quotes no song and plays no recording:
// a land gives the scale, the metre and the habits of its music, the pattern gives the melody.
export const lands = {
  // Kolomyika verse, 4 + 4 + 6 syllables, in the Hutsul scale with a raised fourth.
  carpathians: { beats: 2, bpm: [100, 112], scale: [0, 2, 3, 6, 7, 9, 10], tonic: [50, 52, 55], range: [-1, 9],
    chords: [[0, 0, 1, 0], [0, 1, 4, 0], [0, 4, 1, 0]],
    verse: [[.5, .5, .5, .5], [.5, .5, .5, .5], [.5, .5, .5, .5], [1, 1]], grace: .34, pattern: "dance", voices: ["tsymbaly", "sopilka"], drymba: true },
  // Narrow, slow spring songs over a drone.
  north: { beats: 3, bpm: [72, 82], scale: [0, 2, 3, 5, 7, 9, 10], tonic: [50, 52, 53], range: [-1, 5],
    chords: [[0, 6, 0, 0], [0, 3, 6, 0], [0, 0, 6, 0]],
    cells: [[1, 1, 1], [2, 1], [1.5, .5, 1], [1, .5, .5, 1]], grace: .16, pattern: "drone", voices: ["bandura", "sopilka"] },
  // Lyrical minor with running bandura figures.
  dnipro: { beats: 3, bpm: [84, 94], scale: [0, 2, 3, 5, 7, 8, 10], leading: true, tonic: [50, 52, 55], range: [-1, 8],
    chords: [[0, 3, 4, 0], [0, 6, 2, 4], [0, 5, 3, 4], [0, 2, 4, 0]],
    cells: [[1, 1, 1], [1.5, .5, 1], [1, .5, .5, 1], [2, 1], [.5, .5, 1, 1]], grace: .14, pattern: "waltz", voices: ["bandura", "sopilka"] },
  // A light dance in a bright scale.
  podillia: { beats: 2, bpm: [104, 114], scale: [0, 2, 4, 5, 7, 9, 11], tonic: [50, 53, 55], range: [-1, 8],
    chords: [[0, 3, 4, 0], [0, 0, 4, 0], [0, 4, 3, 0], [0, 5, 4, 0]],
    cells: [[.5, .5, .5, .5], [1, .5, .5], [.5, .5, 1], [.75, .25, .5, .5], [.25, .25, .5, 1]], grace: .2, pattern: "dance", voices: ["tsymbaly", "sopilka"] },
  // Long lines with room between them.
  steppe: { beats: 4, bpm: [80, 90], scale: [0, 2, 3, 5, 7, 9, 10], tonic: [48, 50, 52], range: [-2, 8],
    chords: [[0, 6, 3, 0], [0, 2, 6, 0], [0, 3, 6, 0]],
    cells: [[1, 1, 2], [1.5, .5, 1, 1], [2, 1, 1], [1, .5, .5, 2], [1.5, .5, 2]], grace: .12, pattern: "wide", voices: ["bandura", "sopilka"] },
  // Seven beats, 3 + 2 + 2, with the lowered second.
  crimea: { beats: 3.5, bpm: [104, 114], scale: [0, 1, 4, 5, 7, 8, 10], tonic: [50, 52], range: [-1, 7],
    chords: [[0, 0, 1, 0], [0, 6, 1, 0], [0, 3, 1, 0]],
    cells: [[1.5, 1, 1], [.5, .5, .5, 1, 1], [1, .5, 1, .5, .5], [1.5, .5, .5, 1]], grace: .3, pattern: "seven", voices: ["tsymbaly", "sopilka"] }
};

function chance(text) {
  let h = 2166136261;
  for (const c of text) h = Math.imul(h ^ c.codePointAt(0), 16777619);
  const next = () => {
    h = h + 0x6d2b79f5 | 0;
    let t = Math.imul(h ^ h >>> 15, 1 | h);
    t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t;
    return ((t ^ t >>> 14) >>> 0) / 4294967296;
  };
  next.pick = list => list[Math.floor(next() * list.length)];
  next.weigh = pairs => {
    let at = next() * pairs.reduce((sum, [, w]) => sum + w, 0);
    for (const [value, w] of pairs) if ((at -= w) <= 0) return value;
    return pairs[0][0];
  };
  return next;
}

const mod = (a, n) => (a % n + n) % n;
const inChord = (degree, root) => [0, 2, 4].includes(mod(degree - root, 7));

function pitch(land, tonic, degree, root) {
  const step = mod(degree, 7);
  const lift = land.leading && step === 6 && root === 4 ? 1 : 0;
  return tonic + land.scale[step] + lift + 12 * Math.floor(degree / 7);
}

/** One line of four bars: a motif, its answer, a way to the top and a cadence. */
function line(random, land, chords, [from, peak, to], motif) {
  const [low, high] = land.range;
  const bars = [];
  let previous = from, leap = 0;
  const rhythm = land.verse || (() => {
    const a = random.pick(land.cells), b = random.pick(land.cells);
    const last = land.beats === 3.5 ? [1.5, 2] : land.beats === 2 ? [.5, .5, 1] : land.beats === 3 ? [1, 2] : [1, 3];
    return random() < .6 ? [a, a, b, last] : [a, b, a, last];
  })();
  for (let bar = 0; bar < 4; bar++) {
    const cell = bar === 0 && motif ? motif.map(n => n.length) : rhythm[bar];
    const notes = [];
    let at = 0;
    // An answer: the motif again, one step lower or higher.
    const shift = bar === 1 && rhythm[1] === rhythm[0] && random() < .72 ? random.pick([-1, 1, -1, 0, -2]) : null;
    cell.forEach((length, i) => {
      const t = (bar + at / land.beats) / 4;
      const aim = t < .55 ? from + (peak - from) * t / .55 : peak + (to - peak) * (t - .55) / .45;
      const strong = at === 0 || at === 1.5 && land.beats === 3.5 || at === 2 && land.beats === 4;
      let degree;
      if (bar === 0 && motif) degree = motif[i].degree;
      else if (bar === 3 && i === cell.length - 1) degree = to;
      else {
        if (shift !== null && bars[0][i]) degree = bars[0][i].degree + shift;
        else {
          const steps = leap ? [[-Math.sign(leap), 5], [-2 * Math.sign(leap), 1.4], [0, .6]]
            : [[-1, 4], [1, 4], [0, i ? .9 : .3], [2, 1.3], [-2, 1.3], [3, .4], [-3, .3], [4, .2]];
          degree = previous + random.weigh(steps.map(([step, w]) => {
            const d = previous + step;
            if (d < low || d > high) return [step, 0];
            return [step, w * Math.exp(-Math.abs(d - aim) * .5) * (strong && inChord(d, chords[bar]) ? 4 : 1)];
          }));
        }
        if (strong && !inChord(degree, chords[bar])) degree += inChord(degree - 1, chords[bar]) ? -1 : 1;
        degree = Math.max(low, Math.min(high, degree));
      }
      leap = Math.abs(degree - previous) > 2 ? degree - previous : 0;
      previous = degree;
      notes.push({ at, length, degree, strong });
      at += length;
    });
    bars.push(notes);
  }
  return bars;
}

/** A theme belongs to its pattern: A A′ B A″. */
export function theme(seed, name) {
  const land = lands[name];
  const random = chance(name + "/" + seed);
  const tonic = random.pick(land.tonic), bpm = Math.round(land.bpm[0] + random() * (land.bpm[1] - land.bpm[0]));
  const high = land.range[1];
  const first = random.pick(land.chords), second = random.pick(land.chords);
  const start = random.pick([0, 2, 4]), peak = Math.min(high, start + 2 + Math.floor(random() * 3));
  const half = random.pick([4, 1, 2]);
  const a = line(random, land, first, [start, peak, inChord(half, first[3]) ? half : 4]);
  const close = line(random, land, first, [start, peak, 0], a[0]);
  const b = line(random, land, second, [Math.min(high, 4 + Math.floor(random() * 3)), high, 4]);
  return { land, name, tonic, bpm, chords: [first, first, second, first],
    lines: [a, [a[0], a[1], close[2], close[3]], b, [a[0], close[1], close[2], close[3]]] };
}

// Who plays: the tune first sounds on strings, then on the flute, then thins out and comes back together.
const settings = [
  { lead: 0, intro: true },
  { lead: 1, drum: 1 },
  { lead: 0, drum: 1, second: true },
  { lead: 1, sparse: true },
  { lead: 1, drum: 1, second: true, full: true }
];

/** One pass of the tune as notes in seconds. Passes go on for ever, and no two are the same. */
export function pass(tune, number, { calm = 0 } = {}) {
  const { land, tonic, chords, lines } = tune;
  const random = chance(tune.name + tonic + JSON.stringify(lines[0].flat().map(n => n.degree)) + "/" + number);
  const who = settings[number % settings.length];
  const beat = 60 / tune.bpm, bar = land.beats * beat;
  const notes = [];
  const intro = who.intro ? (number ? 2 : 4) : 0;
  const lead = land.voices[who.lead], strings = land.voices[0];
  const add = (voice, time, midi, length, velocity) => notes.push({ voice, time: Math.max(0, time + (random() - .5) * .012), midi, length, velocity: velocity * (.92 + random() * .16) });
  const order = number % 5 === 3 ? [2, 1, 2, 3] : [0, 1, 2, 3];

  function backing(at, root, index, thin) {
    const p = (degree, up = 0) => pitch(land, tonic, root + degree, root) + up;
    const bass = pitch(land, tonic, root, root) - 12 + (root > 4 ? -12 : 0);
    const low = bass < 34 ? bass + 12 : bass;
    const soft = thin ? .7 : 1;
    if (land.pattern === "dance") {
      add("bass", at, low, beat * .9, .62 * soft);
      if (!thin) add("bass", at + beat, index % 2 ? low : low + 7, beat * .8, .46);
      for (const off of thin ? [.5] : [.5, 1.5]) {
        add(strings, at + off * beat, p(2), beat * .5, .26 * soft);
        add(strings, at + off * beat + .012, p(4), beat * .5, .24 * soft);
        if (who.full && calm < .6) add(strings, at + (off + .25) * beat, p(7), beat * .3, .14);
      }
    } else if (land.pattern === "waltz") {
      add("bass", at, low, beat * 2, .56 * soft);
      const figure = random.pick([[0, 4, 7, 9, 7, 4], [0, 4, 7, 4, 9, 4], [0, 7, 4, 9, 7, 4]]);
      figure.forEach((d, i) => { if (i && (!(thin || calm > .7) || i % 2 === 0)) add("bandura", at + i * beat / 2, p(d), beat * 1.4, (i % 2 ? .2 : .27) * soft); });
    } else if (land.pattern === "wide") {
      add("bass", at, low, beat * 3, .58 * soft);
      if (!thin && random() < .6) add("bass", at + beat * 2.5, low + 7, beat, .34);
      [0, 4, 7, 9].forEach((d, i) => add("bandura", at + (.5 + i * (thin ? .75 : .5)) * beat, p(d), beat * 2.4, (.24 - i * .02) * soft));
      if (!thin && calm < .6) [11, 9, 7].forEach((d, i) => { if (random() < .6) add("bandura", at + (2.5 + i * .5) * beat, p(d), beat * 1.4, .15); });
    } else if (land.pattern === "seven") {
      add("bass", at, low, beat * 1.2, .6 * soft);
      if (!thin) add("bass", at + 2.5 * beat, low + 7, beat * .8, .38);
      for (const off of [1.5, 2.5]) { add(strings, at + off * beat, p(4), beat * .6, .22 * soft); add(strings, at + off * beat + .01, p(7), beat * .6, .2 * soft); }
      if (!thin && calm < .6) add(strings, at + beat * .5, p(7), beat * .4, .14);
    } else {
      if (index % 2 === 0) add("bass", at, low, bar * 1.7, .5 * soft);
      add("bandura", at + (index % 2 ? beat : 0), p(0), beat * 2.6, .24 * soft);
      add("bandura", at + beat * (index % 2 ? 1.5 : 1), p(4), beat * 2.4, .2 * soft);
      if (!thin) add("bandura", at + 2 * beat, p(random.pick([7, 9])), beat * 2, .17);
    }
    if ((land.pattern === "drone" || thin) && index % 4 === 0) {
      add("lira", at, tonic, bar * 4 - .1, .5);
      add("lira", at, tonic + 7, bar * 4 - .1, .36);
    }
    if (land.drymba && (thin || who.intro)) [0, .5, 1, 1.5].forEach(x => { if (x % 1 === 0 || random() < .7) add("drymba", at + x * beat, tonic - 12, beat * .4, x % 1 ? .4 : .62); });
    if (who.drum && !thin) {
      add("drum", at, 38, .2, .5);
      const taps = land.beats === 2 ? [.5, 1, 1.5] : land.beats === 3 ? [1, 2] : land.beats === 4 ? [1.5, 2, 3, 3.5] : [1, 1.5, 2.5, 3];
      for (const tap of taps) if (random() < .92 - calm * .5) add(tap % 1 || tap === 3 && land.beats === 4 ? "rattle" : "tap", at + tap * beat, 45, .1, tap === 1.5 && land.beats === 3.5 ? .4 : .26);
    }
  }

  function melody(at, bars, roots, part) {
    bars.forEach((cell, index) => {
      cell.forEach((note, i) => {
        const time = at + (index * land.beats + note.at) * beat;
        const root = roots[index];
        let { degree } = note;
        // Later passes walk around the same tune.
        if (number > 0 && !note.strong && index < 3 && random() < .16) degree += random.pick([-1, 1]);
        const up = 12, midi = pitch(land, tonic, degree, root) + up;
        const length = note.length * beat;
        const swell = .54 + .16 * Math.sin(Math.PI * (index + note.at / land.beats) / 4) + (note.strong ? .06 : 0) + (part === 2 ? .05 : 0);
        const flute = lead === "sopilka";
        if (random() < land.grace && note.strong && length > .24) add(lead, time - .075, pitch(land, tonic, degree + 1, root) + up, .07, swell * .6);
        if (!flute && length > beat * 1.4 && lead === "tsymbaly") {
          // Hammers roll on a long string.
          const count = Math.floor(length * .8 / .092);
          for (let k = 0; k < count; k++) add(lead, time + k * .092, midi, .2, swell * (k ? .52 * (1 - k / count * .6) : 1));
        } else add(lead, time, midi, length * (flute ? .94 : 1.5), swell);
        if (flute && note.length >= 1 && calm < .7 && random() < .22 && i < cell.length - 1 && cell[i + 1].degree < degree) add(lead, time + length * .72, pitch(land, tonic, degree - 1, root) + up, length * .22, swell * .75);
        if (who.second && (note.strong || note.length >= 1)) {
          let below = degree - 2;
          if (!inChord(below, root) && note.strong) below = inChord(degree - 3, root) ? degree - 3 : below;
          add(strings, time + .008, pitch(land, tonic, below, root) + up, length * 1.3, swell * (flute ? .5 : .42));
        }
      });
    });
  }

  for (let i = 0; i < intro; i++) backing(i * bar, chords[0][i % 4], i, i < 2);
  order.forEach((part, place) => {
    const at = (intro + place * 4) * bar;
    for (let i = 0; i < 4; i++) backing(at + i * bar, chords[part][i], i, who.sparse);
    melody(at, lines[part], chords[part], part);
  });
  notes.sort((x, y) => x.time - y.time);
  return { notes, length: (intro + 16) * bar };
}

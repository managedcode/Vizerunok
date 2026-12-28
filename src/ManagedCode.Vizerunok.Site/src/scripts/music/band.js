// The instruments. Strings are computed from the physics of a plucked string, the rest is synthesized with Tone.js.

/** A plucked string: a burst of noise runs round a delay line and loses its high tones first. */
function string(rate, frequency, { seconds, bright, ring, pluck, detune }) {
  const out = new Float32Array(Math.floor(rate * seconds));
  detune.forEach((cents, course) => {
    const period = rate / (frequency * 2 ** (cents / 1200));
    const size = Math.floor(period - .5), slack = period - size - .5;
    const tune = (1 - slack) / (1 + slack);
    const line = new Float32Array(size);
    let seed = 1234 + course * 77 + Math.round(frequency), smooth = 0;
    for (let i = 0; i < size; i++) {
      seed = seed * 16807 % 2147483647;
      smooth += (seed / 1073741823.5 - 1 - smooth) * bright;
      line[i] = smooth;
    }
    // Where the finger or the hammer meets the string some overtones stay silent.
    const gap = Math.max(1, Math.round(size * pluck));
    const burst = line.map((v, i) => v - line[(i + size - gap) % size]);
    const mean = burst.reduce((sum, v) => sum + v, 0) / size;
    const peak = burst.reduce((top, v) => Math.max(top, Math.abs(v - mean)), 1e-6);
    burst.forEach((v, i) => { line[i] = (v - mean) / peak; });
    const loss = .001 ** (1 / (frequency * ring));
    let last = 0, x1 = 0, y1 = 0;
    for (let n = 0, at = 0; n < out.length; n++) {
      const v = line[at];
      out[n] += v / detune.length;
      const half = (v + last) * .5 * loss;
      last = v;
      y1 = tune * (half - y1) + x1;
      x1 = half;
      line[at] = y1;
      at = at + 1 === size ? 0 : at + 1;
    }
  });
  const fade = Math.floor(rate * .25), rise = Math.floor(rate * .0015);
  for (let i = 0; i < rise; i++) out[i] *= i / rise;
  for (let i = 0; i < fade; i++) out[out.length - 1 - i] *= i / fade;
  return out;
}

const strung = {
  bandura: { from: 38, to: 86, seconds: 3, bright: .34, ring: 3.2, pluck: .21, detune: [0, 2.5], gain: -1 },
  tsymbaly: { from: 46, to: 90, seconds: 2.6, bright: .62, ring: 2.5, pluck: .12, detune: [-4, 0, 5], gain: -5 },
  bass: { from: 26, to: 58, seconds: 2.4, bright: .16, ring: 2.6, pluck: .3, detune: [0], gain: -9 }
};

export async function band(Tone, output) {
  const nodes = [];
  const keep = node => { nodes.push(node); return node; };
  const master = keep(new Tone.Gain(0));
  const tone = keep(new Tone.Filter(7200, "lowpass", -12));
  const cut = keep(new Tone.Filter(38, "highpass"));
  const press = keep(new Tone.Compressor({ threshold: -22, ratio: 2.6, attack: .02, release: .24 }));
  const limit = keep(new Tone.Limiter(-3));
  const room = keep(new Tone.Reverb({ decay: 2.6, preDelay: .018, wet: 1 }));
  const send = keep(new Tone.Gain(.24));
  const lift = keep(new Tone.Gain(1.5));
  tone.chain(cut, press, lift, master, limit, output);
  send.chain(room, tone);
  const place = (node, pan, gain, wet = 1) => {
    const spot = keep(new Tone.Panner(pan)), level = keep(new Tone.Volume(gain));
    node.chain(level, spot, tone);
    if (wet) { const some = keep(new Tone.Gain(wet)); spot.connect(some); some.connect(send); }
    return node;
  };

  const voices = {};
  const rate = Tone.getContext().sampleRate;
  Object.entries(strung).forEach(([name, set], index) => {
    const urls = {};
    for (let midi = set.from; midi <= set.to; midi += 4) {
      urls[midi] = Tone.ToneAudioBuffer.fromArray(string(rate, 440 * 2 ** ((midi - 69) / 12), set));
    }
    const sampler = place(keep(new Tone.Sampler({ urls, release: name === "bass" ? .35 : .7 })), [-.28, .3, 0][index], set.gain, name === "bass" ? .25 : 1);
    voices[name] = ({ midi, length, velocity }, time) => sampler.triggerAttackRelease(Tone.Frequency(midi, "midi"), Math.max(.12, length), time, velocity);
  });

  // Sopilka: a soft pipe with a little breath and a tremble that comes after the start of a tone.
  const tremble = place(keep(new Tone.Vibrato({ frequency: 5.1, depth: .07 })), .08, -16, 1.4);
  const pipe = keep(new Tone.Synth({ portamento: .022, oscillator: { type: "custom", partials: [1, .16, .2, .035, .05, .01] },
    envelope: { attack: .05, decay: .12, sustain: .82, release: .13, attackCurve: "sine" } })).connect(tremble);
  const mouth = keep(new Tone.Filter(2600, "bandpass"));
  mouth.Q.value = 1.4;
  place(mouth, .08, -31);
  const breath = keep(new Tone.NoiseSynth({ noise: { type: "pink" }, envelope: { attack: .03, decay: .16, sustain: .3, release: .1 } })).connect(mouth);
  voices.sopilka = ({ midi, length, velocity }, time) => {
    pipe.triggerAttackRelease(Tone.Frequency(midi, "midi"), length, time, velocity);
    breath.triggerAttackRelease(length, time, velocity);
  };

  // Lira: a wheel keeps two strings sounding.
  const wheel = place(keep(new Tone.Filter(620, "lowpass", -24)), -.1, -25);
  const drone = keep(new Tone.PolySynth(Tone.Synth, { oscillator: { type: "fatsawtooth", count: 3, spread: 11 }, envelope: { attack: 1.1, decay: .2, sustain: .9, release: 1.6 } })).connect(wheel);
  voices.lira = ({ midi, length, velocity }, time) => drone.triggerAttackRelease(Tone.Frequency(midi, "midi"), Math.max(.3, length - .8), time, velocity);

  // Drymba: one low tone, and the mouth opens and closes over it.
  const jaw = place(keep(new Tone.MonoSynth({ oscillator: { type: "sawtooth" }, filter: { Q: 7, type: "bandpass", rolloff: -12 },
    envelope: { attack: .003, decay: .32, sustain: .08, release: .16 }, filterEnvelope: { attack: .05, decay: .2, sustain: .25, release: .2, baseFrequency: 420, octaves: 1.9 } })), -.05, -17, .5);
  voices.drymba = ({ midi, length, velocity }, time) => jaw.triggerAttackRelease(Tone.Frequency(midi, "midi"), length, time, velocity);

  // Bubon: a skin and small brass plates.
  const skin = place(keep(new Tone.MembraneSynth({ pitchDecay: .035, octaves: 2.6, envelope: { attack: .002, decay: .34, sustain: 0, release: .1 } })), 0, -13, .6);
  const edge = place(keep(new Tone.MembraneSynth({ pitchDecay: .012, octaves: 1.6, envelope: { attack: .001, decay: .12, sustain: 0, release: .05 } })), .1, -21, .8);
  const brass = place(keep(new Tone.Filter(6200, "bandpass")), .16, -27, .8);
  const plates = keep(new Tone.NoiseSynth({ noise: { type: "white" }, envelope: { attack: .001, decay: .07, sustain: 0, release: .03 } })).connect(brass);
  voices.drum = ({ velocity }, time) => skin.triggerAttackRelease(62, .2, time, velocity);
  voices.tap = ({ velocity }, time) => { edge.triggerAttackRelease(150, .08, time, velocity); plates.triggerAttackRelease(.03, time, velocity * .5); };
  voices.rattle = ({ velocity }, time) => plates.triggerAttackRelease(.05, time, velocity);

  await room.ready;
  const last = {};
  return {
    master, tone,
    play(note, time) {
      // A pipe, a jaw and a drum sound one tone at a time and need them in order.
      const { voice } = note;
      if (!strung[voice] && voice !== "lira") time = last[voice] = Math.max(time, (last[voice] || 0) + .012);
      voices[voice](note, time);
    },
    dispose() { for (const node of nodes) node.dispose(); }
  };
}

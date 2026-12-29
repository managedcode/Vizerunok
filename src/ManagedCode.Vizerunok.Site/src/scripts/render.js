// SVG clips on fractional pixels leave seams. At 2160 px every tile boundary
// lands on a whole pixel. Scale the finished surface, never the individual clips.
function surface(image, aspect, width) {
  const canvas = document.createElement("canvas");
  canvas.width = width;
  canvas.height = Math.max(1, Math.round(canvas.width / aspect));
  canvas.getContext("2d").drawImage(image, 0, 0, canvas.width, canvas.height);
  canvas.setAttribute("role", "img");
  canvas.setAttribute("aria-label", image.alt);
  return canvas;
}

export async function picture(src, alt) {
  const image = new Image();
  image.alt = alt;
  image.src = src;
  await image.decode();
  return image;
}

export function svgUrl(svg) {
  return URL.createObjectURL(new Blob([svg], { type: "image/svg+xml" }));
}

/** The same picture laid several times across and down. It stays one drawing, so the file hardly grows. */
export function repeated(svg, times) {
  if (times === 1) return svg;
  const [, width, height] = svg.match(/viewBox="0 0 ([\d.]+) ([\d.]+)"/).map(Number);
  const copies = Array.from({ length: times * times - 1 }, (_, i) => `<use href="#piece" x="${(i + 1) % times * width}" y="${Math.floor((i + 1) / times) * height}"/>`);
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${width * times} ${height * times}">${svg.replace("<svg ", `<svg id="piece" width="${width}" height="${height}" `)}${copies.join("")}</svg>\n`;
}

/** Lays a finished picture the same way, without drawing it anew. */
export function laid(unit, times) {
  if (times === 1) return unit;
  const canvas = Object.assign(document.createElement("canvas"), { width: unit.width * times, height: unit.height * times });
  const context = canvas.getContext("2d");
  for (let i = 0; i < times * times; i++) context.drawImage(unit, i % times * unit.width, Math.floor(i / times) * unit.height);
  canvas.setAttribute("aria-label", unit.getAttribute("aria-label"));
  return canvas;
}

/** A strip is eighteen times as long as it is high, so it always takes the longest canvas that every phone allows. */
export async function render(svg, title, across = 2160, times = 1) {
  const src = svgUrl(svg);
  try {
    const [, width, height] = svg.match(/viewBox="0 0 ([\d.]+) ([\d.]+)"/);
    return surface(await picture(src, title), width / height, Math.round((width / height > 6 ? 4096 : across) / times));
  } finally {
    URL.revokeObjectURL(src);
  }
}

const still = matchMedia("(prefers-reduced-motion: reduce)");
const fades = new WeakMap();
const sheet = ({ width, height }) => Object.assign(document.createElement("canvas"), { width, height });

/** Fades a canvas from what it shows to what `paint` draws. A new call goes on from the half-way picture. */
export function fade(canvas, paint, time = 300) {
  const context = canvas.getContext("2d");
  let state = fades.get(canvas);
  if (!state || state.to.width !== canvas.width || state.to.height !== canvas.height) {
    cancelAnimationFrame(state?.frame);
    fades.set(canvas, state = { from: sheet(canvas), to: sheet(canvas) });
  }
  const { from, to } = state;
  cancelAnimationFrame(state.frame);
  for (const page of [from, to]) page.getContext("2d").clearRect(0, 0, canvas.width, canvas.height);
  from.getContext("2d").drawImage(canvas, 0, 0);
  paint(to.getContext("2d"), canvas.width, canvas.height);
  const start = performance.now();
  function step(now) {
    const part = still.matches ? 1 : Math.min(1, Math.max(0, (now - start) / time));
    context.clearRect(0, 0, canvas.width, canvas.height);
    context.globalAlpha = 1 - part;
    context.drawImage(from, 0, 0);
    // The two pictures add up to a full one at every moment, so the cloth never shows through.
    context.globalCompositeOperation = "lighter";
    context.globalAlpha = part;
    context.drawImage(to, 0, 0);
    context.globalCompositeOperation = "source-over";
    context.globalAlpha = 1;
    if (part < 1) state.frame = requestAnimationFrame(step);
  }
  step(start);
  if (!still.matches) state.frame = requestAnimationFrame(step);
}

/** Lays a picture over a canvas, several times in a row if asked. */
export function preview(canvas, unit, cloth = false) {
  fade(canvas, (context, across, down) => {
    if (cloth) {
      // A square piece in the middle and its copies on all sides
      const size = across / 2;
      for (let y = -size / 2; y < down; y += size)
        for (let x = -size / 2; x < across; x += size) context.drawImage(unit, x, y, size, size);
      return;
    }
    const height = across * unit.height / unit.width;
    context.drawImage(unit, 0, (down - height) / 2, across, height);
  });
}

/** Runs one job at a time. Requests that come meanwhile replace one another, so the newest is never far behind. */
export function latest(job) {
  let running = false, waiting = null;
  return async function ask(...args) {
    if (running) { waiting = args; return; }
    running = true;
    try {
      await job(...args, () => !waiting);
    } finally {
      running = false;
      const next = waiting;
      waiting = null;
      if (next) ask(...next);
    }
  };
}

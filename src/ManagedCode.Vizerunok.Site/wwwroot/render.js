// SVG clips on fractional pixels leave seams. At 2160 px every tile boundary
// lands on a whole pixel. Scale the finished surface, never the individual clips.
export function surface(image, aspect = 1) {
  const canvas = document.createElement("canvas");
  canvas.width = 2160;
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

export async function render(svg, title) {
  const src = svgUrl(svg);
  try {
    const [, width, height] = svg.match(/viewBox="0 0 ([\d.]+) ([\d.]+)"/);
    return surface(await picture(src, title), width / height);
  } finally {
    URL.revokeObjectURL(src);
  }
}

export function preview(canvas, unit, repeat = 1) {
  const size = canvas.width / repeat;
  const height = size * unit.height / unit.width;
  const context = canvas.getContext("2d");
  context.clearRect(0, 0, canvas.width, canvas.height);
  const top = (canvas.height - repeat * height) / 2;
  for (let y = 0; y < repeat; y++) {
    for (let x = 0; x < repeat; x++) context.drawImage(unit, x * size, top + y * height, size, height);
  }
}

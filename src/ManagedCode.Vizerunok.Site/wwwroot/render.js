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

export function paint(host, image) {
  const previous = host.lastElementChild;
  if (!previous || matchMedia("(prefers-reduced-motion: reduce)").matches) {
    host.replaceChildren(image);
    return;
  }
  host.replaceChildren(previous, image);
  const fade = image.animate({ opacity: [0, 1] }, 280);
  fade.finished.then(() => previous.remove());
}

function rgb(hex) {
  return hex.slice(1).match(/../g).map(c => parseInt(c, 16));
}

function strength(hex) {
  const channels = rgb(hex);
  return Math.max(...channels) - Math.min(...channels);
}

function luminance(hex) {
  const [r, g, b] = rgb(hex).map(x => x / 255).map(v => v <= .04045 ? v / 12.92 : ((v + .055) / 1.055) ** 2.4);
  return .2126 * r + .7152 * g + .0722 * b;
}

export function shirt(panel, colors) {
  const color = colors.reduce((a, b) => strength(a) >= strength(b) ? a : b);
  const ink = "#17120f";
  const light = luminance(color) + .05;
  const whiteRatio = 1.05 / light;
  const inkRatio = light / (luminance(ink) + .05);
  panel.style.backgroundColor = color;
  panel.style.color = whiteRatio >= inkRatio ? "white" : ink;
  // A narrow range of midtones needs extra contrast directly behind the title.
  panel.classList.toggle("backed", Math.max(whiteRatio, inkRatio) < 4.5);
}

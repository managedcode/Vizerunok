const $ = id => document.getElementById(id);
const ink = "#17120f";
const sizes = { wide: [1200, 630], post: [1080, 1350], story: [1080, 1920] };

export function initial(name) {
  return new Intl.Segmenter().segment(name)[Symbol.iterator]().next().value.segment.toUpperCase();
}

export function shareCards() {
  const dialog = $("share");
  const save = $("save-card");
  const canvas = $("card");
  const ctx = canvas.getContext("2d");
  let card, file, version = 0;
  async function draw() {
    const id = ++version;
    save.disabled = true;
    const { name, title, tile, strip } = card;
    const format = dialog.querySelector(":checked").value;
    const [w, h] = sizes[format];
    const wide = w > h;
    canvas.width = w;
    canvas.height = h;
    await Promise.all([document.fonts.load("700 100px Arsenal"), document.fonts.load('500 40px "Fixel Text"')]);
    if (version !== id) return;
    ctx.fillStyle = "#fff";
    ctx.fillRect(0, 0, w, h);
    ctx.strokeStyle = ink;
    function frame(x, y, width, height, thickness) {
      ctx.lineWidth = thickness;
      ctx.strokeRect(x, y, width, height);
    }
    function text(value, x, y, width, size, small = false) {
      const face = small ? '500 SIZEpx "Fixel Text"' : "700 SIZEpx Arsenal";
      ctx.textAlign = "center";
      ctx.fillStyle = ink;
      ctx.font = face.replace("SIZE", size);
      ctx.font = face.replace("SIZE", Math.min(size, size * width / ctx.measureText(value).width));
      const m = ctx.measureText(value);
      ctx.fillText(value, x, y + (m.actualBoundingBoxAscent - m.actualBoundingBoxDescent) / 2);
    }
    const edge = wide ? 28 : 52;
    frame(edge, edge, w - edge * 2, h - edge * 2, 5);
    frame(edge + 10, edge + 10, w - edge * 2 - 20, h - edge * 2 - 20, 2);
    const size = wide ? 465 : 690;
    const left = wide ? 82 : (w - size) / 2;
    const top = wide ? 82 : (h - 1100) / 2;
    ctx.drawImage(tile, left, top, size, size);
    const panel = size * .6;
    const x = left + size * .2, y = top + size * .2;
    ctx.fillStyle = "white";
    ctx.fillRect(x, y, panel, panel);
    frame(x, y, panel, panel, 5);
    frame(x + 10, y + 10, panel - 20, panel - 20, 2);
    text(initial(name), x + panel / 2, y + panel / 2, panel * .78, size * .5);
    const mid = wide ? 850 : w / 2;
    const measure = wide ? 525 : 876;
    const center = wide ? 250 : top + size + 134;
    text(name, mid, center, measure, wide ? 108 : 150);
    const lines = title.split(" · ");
    lines.forEach((line, i) => text(line, mid, center + (wide ? 100 : 138) + i * (wide ? 36 : 52), measure, wide ? 30 : 44));
    const domainY = wide ? 519 : h - 132;
    text("vizerunok.managed-code.com", mid, domainY, measure, wide ? 22 : 36, true);
    if (!wide && h > 1350) {
      for (const pos of [155, h - 338]) {
        ctx.drawImage(strip, (w - 18 * 92) / 2, pos, 18 * 92, 92);
      }
    }
    const blob = await new Promise(resolve => canvas.toBlob(resolve));
    if (version !== id || !blob) return;
    file = new File([blob], "vizerunok-" + w + "x" + h + ".png", { type: blob.type });
    save.textContent = navigator.canShare?.({ files: [file] }) ? save.dataset.share : save.dataset.download;
    save.disabled = false;
  }
  save.dataset.download = save.textContent;
  save.onclick = async () => {
    if (navigator.canShare?.({ files: [file] })) {
      try { await navigator.share({ files: [file] }); return; }
      catch (error) { if (error.name === "AbortError") return; }
    }
    const a = document.createElement("a");
    a.href = URL.createObjectURL(file);
    a.download = file.name;
    a.click();
    setTimeout(() => URL.revokeObjectURL(a.href), 30000);
  };
  dialog.onchange = draw;
  return details => {
    card = details;
    dialog.showModal();
    draw();
  };
}

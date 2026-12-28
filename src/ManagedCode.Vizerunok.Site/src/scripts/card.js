const $ = id => document.getElementById(id);
const ink = "#15100e";
const sizes = { wide: [1200, 630], post: [1080, 1350], story: [1080, 1920] };

export function shareCards() {
  const dialog = $("share");
  const save = $("save-card");
  const canvas = $("card");
  const ctx = canvas.getContext("2d");
  let card, file, version = 0;
  async function draw() {
    const id = ++version;
    save.disabled = true;
    const { name, title, picture } = card;
    const [w, h] = sizes[dialog.querySelector(":checked").value];
    const wide = w > h;
    canvas.width = w;
    canvas.height = h;
    await Promise.all([document.fonts.load('900 100px "Fixel Display"'), document.fonts.load('600 40px "Fixel Text"')]);
    if (version !== id) return;
    ctx.fillStyle = "white";
    ctx.fillRect(0, 0, w, h);
    function text(value, x, y, width, size, small = false) {
      const face = small ? '600 SIZEpx "Fixel Text"' : '900 SIZEpx "Fixel Display"';
      ctx.fillStyle = ink;
      ctx.letterSpacing = "0px";
      ctx.font = face.replace("SIZE", size);
      const fitted = Math.min(size, size * width / ctx.measureText(value).width);
      ctx.font = face.replace("SIZE", fitted);
      if (!small) ctx.letterSpacing = -fitted * .045 + "px";
      ctx.fillText(value, x, y);
    }
    // The pattern takes a full side of the card. A low one, such as a strip, is laid in several rows.
    const side = Math.min(w, h), edge = wide ? 55 : 72;
    const left = 0, top = h > 1500 ? 233 : 0;
    const scale = side / Math.max(picture.width, picture.height);
    const width = picture.width * scale, height = picture.height * scale;
    const rows = Math.max(1, Math.floor(side / height)), gap = (side - rows * height) / (rows + 1);
    ctx.fillStyle = "#eff3f9";
    ctx.fillRect(left, top, side, side);
    for (let i = 0; i < rows; i++) ctx.drawImage(picture, left + (side - width) / 2, top + gap + i * (height + gap), width, height);
    const x = wide ? side + edge : edge, measure = w - x - edge;
    // The lines under the picture: a story has room, a portrait card only 270 pixels.
    const [big, base, step, small] = wide ? [144, 290, 74, 30] : h > 1500 ? [150, top + side + 155, 82, 38] : [112, side + 102, 65, 34];
    text(name, x - 4, base, measure, big);
    (wide ? title.split(" + ") : [title]).forEach((line, i) => text(line, x, base + step + i * 40, measure, small, true));
    text("vizerunok.managed-code.com", x, h - (h > 1500 || wide ? edge : 46), measure, h > 1500 ? 30 : 25, true);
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
    dialog.querySelector("h2").focus();
    draw();
  };
}

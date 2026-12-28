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
    ctx.fillStyle = "#ffb1cb";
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
      return fitted;
    }
    const edge = wide ? 54 : 84;
    const size = wide ? h - edge * 2 : w - edge * 2;
    // A white hem with pinked edges keeps a dark pattern apart from its dark shadow.
    const tooth = wide ? 13 : 20, hem = tooth + 4;
    const scale = (size - hem * 2) / Math.max(picture.width, picture.height);
    const width = picture.width * scale, height = picture.height * scale;
    const left = (wide ? w - edge - size : edge) + (size - width) / 2;
    const top = wide ? edge + (size - height) / 2 : (h - 1350) / 2 + edge + (size - height) / 2;
    function cloth(color, x, y) {
      const across = width + hem * 2, down = height + hem * 2;
      const teeth = Math.round(across / tooth / 2), step = across / teeth;
      ctx.beginPath();
      ctx.moveTo(x, y + tooth);
      for (let i = 0; i < teeth; i++) { ctx.lineTo(x + step * (i + .5), y); ctx.lineTo(x + step * (i + 1), y + tooth); }
      ctx.lineTo(x + across, y + down - tooth);
      for (let i = teeth; i > 0; i--) { ctx.lineTo(x + step * (i - .5), y + down); ctx.lineTo(x + step * (i - 1), y + down - tooth); }
      ctx.fillStyle = color;
      ctx.fill();
    }
    cloth(ink, left - hem - 16, top - hem + 18);
    cloth("white", left - hem, top - hem);
    ctx.drawImage(picture, left, top, width, height);
    const measure = wide ? w - size - edge * 3 : size;
    const base = wide ? 300 : (h - 1350) / 2 + edge + size + 170;
    text(name, edge - 4, base, measure, wide ? 170 : 160);
    (wide ? title.split(" + ") : [title]).forEach((line, i) => text(line, edge, base + (wide ? 58 : 64) + i * 38, measure, wide ? 32 : 40, true));
    text("vizerunok.managed-code.com", edge, wide ? h - edge : h - edge + 14, measure, wide ? 25 : 30, true);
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

const $ = id => document.getElementById(id);
const ink = "#15100e";
const star = new Path2D("M0 0V4.3L-4.3 10.2V4.3ZM0 0V-4.3L-4.3-10.2V-4.3ZM0 0V4.3L4.3 10.2V4.3ZM0 0V-4.3L4.3-10.2V-4.3ZM0 0L-4.3 4.3H-10.2L-4.3 0ZM0 0L-4.3-4.3H-10.2L-4.3 0ZM0 0L4.3 4.3H10.2L4.3 0ZM0 0L4.3-4.3H10.2L4.3 0Z");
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
    const { name, summary, picture } = card;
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
    // The pattern fills one side of a wide card and the upper part of a tall one. A low one, such as a strip, is laid in several rows.
    const boxWidth = wide ? h : w, boxHeight = wide ? h : Math.min(w, Math.round(h * .56)), edge = wide ? 55 : 72;
    const low = picture.height < picture.width * .6;
    const scale = low ? boxWidth / picture.width : Math.max(boxWidth / picture.width, boxHeight / picture.height);
    const width = picture.width * scale, height = picture.height * scale;
    const rows = low ? Math.max(1, Math.floor(boxHeight / height)) : 1, gap = (boxHeight - rows * height) / (rows + 1);
    ctx.save();
    ctx.beginPath();
    ctx.rect(0, 0, boxWidth, boxHeight);
    ctx.clip();
    ctx.fillStyle = "#eff3f9";
    ctx.fillRect(0, 0, boxWidth, boxHeight);
    for (let i = 0; i < rows; i++) ctx.drawImage(picture, (boxWidth - width) / 2, gap + i * (height + gap), width, height);
    ctx.restore();
    const x = wide ? boxWidth + edge : edge, measure = w - x - edge;
    // A name with a surname takes two lines, so both stay large.
    const words = name.trim().split(/\s+/), split = name.length > 9 && words.length > 1 ? [words[0], words.slice(1).join(" ")] : [name];
    const big = (wide ? 144 : h > 1500 ? 150 : 120) * (split.length > 1 ? .8 : 1);
    const start = (wide ? edge : boxHeight + edge) + big * .74, top = start + (split.length - 1) * big * .92 + (wide ? 62 : h > 1500 ? 96 : 74);
    split.forEach((line, i) => text(line, x - 4, start + i * big * .92, measure, big));
    // The name already stands above, so the line may begin with what it is made of.
    const own = summary.replace(name + (document.documentElement.lang === "uk" ? " — це " : " is "), ""), about = own[0].toUpperCase() + own.slice(1);
    // The text shrinks until it leaves the address in peace.
    const floor = h - edge - (wide ? 62 : 80);
    let small = wide ? 32 : h > 1500 ? 46 : 38, lines;
    do {
      small--;
      lines = [];
      ctx.letterSpacing = "0px";
      ctx.font = `600 ${small}px "Fixel Text"`;
      for (const word of about.split(" ")) {
        const longer = lines.length ? lines.at(-1) + " " + word : word;
        if (lines.length && ctx.measureText(longer).width <= measure) lines[lines.length - 1] = longer;
        else lines.push(word);
      }
    } while (small > 18 && top + (lines.length - 1) * small * 1.35 > floor);
    lines.forEach((line, i) => text(line, x, top + i * small * 1.35, measure, small, true));
    const foot = wide ? 25 : 32, size = foot * 1.5;
    ctx.save();
    ctx.translate(x + size / 2, h - edge - foot * .35);
    ctx.scale(size / 21, size / 21);
    ctx.fillStyle = "#e3001f";
    ctx.fill(star);
    ctx.restore();
    text("vizerunok.managed-code.com", x + size + foot * .45, h - edge, measure - size - foot * .45, foot, true);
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

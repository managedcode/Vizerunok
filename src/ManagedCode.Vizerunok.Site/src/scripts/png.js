// A ready seamless tile as PNG. Every tile is 24 units wide, so 2400 pixels keep its edges exact and the copies still meet.
const size = 2400;
// The search clones the buttons, so one listener serves them all.
document.addEventListener("click", async event => {
  const button = event.target.closest("[data-png]");
  if (!button) return;
  const svg = await (await fetch(button.dataset.png)).text(), picture = new Image();
  picture.src = URL.createObjectURL(new Blob([svg.replace("<svg ", `<svg width="${size}" height="${size}" `)], { type: "image/svg+xml" }));
  await picture.decode();
  const canvas = document.createElement("canvas");
  canvas.width = canvas.height = size;
  canvas.getContext("2d").drawImage(picture, 0, 0);
  URL.revokeObjectURL(picture.src);
  const link = document.createElement("a");
  link.href = URL.createObjectURL(await new Promise(resolve => canvas.toBlob(resolve)));
  link.download = button.dataset.png.split("/").at(-1).replace(".svg", ".png");
  link.click();
  setTimeout(() => URL.revokeObjectURL(link.href), 30000);
});

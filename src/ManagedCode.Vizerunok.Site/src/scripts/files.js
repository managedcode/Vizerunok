// A plain ZIP without compression: the pictures are compact already, and the browser needs no library.
const table = Uint32Array.from({ length: 256 }, (_, n) => {
  for (let i = 0; i < 8; i++) n = n & 1 ? n >>> 1 ^ 0xedb88320 : n >>> 1;
  return n;
});
const checksum = bytes => (bytes.reduce((sum, byte) => table[(sum ^ byte) & 255] ^ sum >>> 8, -1) ^ -1) >>> 0;

function record(size, ...fields) {
  const bytes = new Uint8Array(size), view = new DataView(bytes.buffer);
  for (const [at, width, value] of fields) view[width === 4 ? "setUint32" : "setUint16"](at, value, true);
  return bytes;
}

async function zip(files) {
  const body = [], index = [];
  let at = 0, listed = 0;
  for (const [title, blob] of files) {
    const name = new TextEncoder().encode(title), data = new Uint8Array(await blob.arrayBuffer()), sum = checksum(data), size = data.length;
    // 0x800: names are in UTF-8. 0x5a21: the first of January 2025, the same in every archive.
    const common = base => [[base, 2, 20], [base + 2, 2, 0x800], [base + 8, 2, 0x5a21], [base + 10, 4, sum], [base + 14, 4, size], [base + 18, 4, size], [base + 22, 2, name.length]];
    const local = record(30, [0, 4, 0x04034b50], ...common(4)), entry = record(46, [0, 4, 0x02014b50], [4, 2, 20], ...common(6), [42, 4, at]);
    body.push(local, name, data);
    index.push(entry, name);
    at += 30 + name.length + size;
    listed += 46 + name.length;
  }
  const end = record(22, [0, 4, 0x06054b50], [8, 2, files.length], [10, 2, files.length], [12, 4, listed], [16, 4, at]);
  return new Blob([...body, ...index, end], { type: "application/zip" });
}

/** Saves a pattern: "png" and "svg" alone, "zip" holds both and the explanation. */
export async function download({ options, svg, story, canvas }, kind) {
  const stem = Array.from(options.name.replace(/[^\p{L}\p{N}_-]+/gu, "-")).slice(0, 48).join("").replace(/^-|-$/g, "") + "-" + options.shape;
  const make = {
    png: () => new Promise(resolve => canvas.toBlob(resolve)),
    svg: () => new Blob([svg], { type: "image/svg+xml" }),
    txt: () => new Blob([story], { type: "text/plain;charset=utf-8" })
  };
  const file = kind === "zip"
    ? await zip(await Promise.all(Object.keys(make).map(async type => [stem + "." + type, await make[type]()])))
    : await make[kind]();
  const link = document.createElement("a");
  link.href = URL.createObjectURL(file);
  link.download = stem + "." + kind;
  link.click();
  setTimeout(() => URL.revokeObjectURL(link.href), 30000);
}

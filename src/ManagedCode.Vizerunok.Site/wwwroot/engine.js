export function engine(onReady, onFailure) {
  const worker = new Worker(new URL("./worker.js", import.meta.url), { type: "module" });
  const calls = new Map();
  let serial = 0;
  function failed() {
    worker.terminate();
    for (const task of calls.values()) task.reject(new Error("WebAssembly"));
    calls.clear();
    onFailure();
  }
  worker.onerror = failed;
  worker.onmessage = ({ data }) => {
    if (data === "ready") return onReady();
    if (data === "unavailable") return failed();
    const task = calls.get(data.id);
    calls.delete(data.id);
    if (data.error) task.reject(new Error(data.error));
    else task.resolve(data.result);
  };
  return (method, ...args) => new Promise((resolve, reject) => {
    const id = ++serial;
    calls.set(id, { resolve, reject });
    worker.postMessage({ id, method, args });
  });
}

export function command(o, lang) {
  const args = ["vizerunok", o.shape === "badge" ? "badge" : "generate"];
  if (o.shape !== "badge") args.push("--shape", o.shape);
  if (o.school) args.push("--school", o.school);
  args.push("--figure", o.figure, "--style", o.style, "--roundness", o.roundness, "--calm", o.calm);
  const themes = { managedcode: "managed-code", managedcodesoft: "managed-code-soft",
    kupalanight: "kupala-night", steppeandsky: "steppe-and-sky", carpathianforest: "carpathian-forest",
    cherryorchard: "cherry-orchard", blacksea: "black-sea", dniproreeds: "dnipro-reeds", firedclay: "fired-clay",
    kyivneon: "kyiv-neon", odesadawn: "odesa-dawn", autumnvines: "autumn-vines", saltlakes: "salt-lakes" };
  args.push("--theme", themes[o.theme] || o.theme);
  if (o.color) args.push("--color", "'" + o.color + "'");
  args.push("--language", lang === "uk" ? "ukrainian" : "english", "--", "'" + o.name.replaceAll("'", "'\\''") + "'");
  // Keep each option with its value, including the final quoted name.
  const parts = [];
  for (let i = 0; i < args.length; i += 2) parts.push(args[i] + " " + args[i + 1]);
  return parts;
}

export async function download(drawing, call, png) {
  const { options, svg, story, canvas } = drawing;
  const stem = Array.from(options.name.replace(/[^\p{L}\p{N}_-]/gu, "-")).slice(0, 48).join("") + "-" + options.shape;
  const file = png
    ? await new Promise(resolve => canvas.toBlob(resolve))
    : new Blob([await call("Bundle", stem, svg, story)], { type: "application/zip" });
  const link = document.createElement("a");
  link.href = URL.createObjectURL(file);
  link.download = stem + (png ? ".png" : ".zip");
  link.click();
  setTimeout(() => URL.revokeObjectURL(link.href), 30000);
}

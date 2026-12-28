const encoder = new TextEncoder();
const decoder = new TextDecoder("utf-8", { fatal: true, ignoreBOM: true });

async function load() {
  const { default: create, integrity } = await import("./vizerunok.js");
  const url = new URL("./vizerunok.wasm", import.meta.url);
  const response = await fetch(url);
  if (!response.ok) throw new Error("WebAssembly");
  // Compile as bytes arrive, but never instantiate unverified code.
  const copy = response.clone();
  const [compiled, digest] = await Promise.all([
    WebAssembly.compileStreaming(response),
    copy.arrayBuffer().then(bytes => crypto.subtle.digest("SHA-256", bytes))
  ]);
  if (integrity !== "sha256-" + btoa(String.fromCharCode(...new Uint8Array(digest)))) {
    throw new Error("WebAssembly integrity");
  }
  return create({
    instantiateWasm(imports, receive) {
      const instance = new WebAssembly.Instance(compiled, imports);
      receive(instance);
      return instance.exports;
    }
  });
}

// The module reuses a single buffer. Read HEAPU8 after each call that can grow memory.
function invoke(module, args) {
  const input = encoder.encode(args ? JSON.stringify(args) : "");
  const address = module._reserve(input.length);
  module.HEAPU8.set(input, address);
  let offset = module._invoke(input.length);
  const bytes = module.HEAPU8;
  const view = new DataView(bytes.buffer);
  function integer() {
    const value = view.getInt32(offset, true);
    offset += 4;
    return value;
  }
  const count = integer();
  const values = Array.from({ length: Math.abs(count) }, () => {
    const length = integer();
    const text = decoder.decode(bytes.subarray(offset, offset + length));
    offset += length;
    return text;
  });
  if (count < 0) throw new Error(values[0]);
  return values;
}

// Store both UTF-8 files without compression. This keeps ZipArchive out of the module.
function bundle(stem, svg, story) {
  const files = [[".svg", svg], [".txt", story]].map(([ext, text]) => {
    const name = encoder.encode(stem + ext);
    const data = encoder.encode(text);
    let crc = -1;
    for (const byte of data) {
      crc ^= byte;
      for (let bit = 0; bit < 8; bit++) crc = (crc >>> 1) ^ ((crc & 1) ? 0xedb88320 : 0);
    }
    return { name, data, crc: ~crc };
  });
  const size = files.reduce((total, f) => total + 30 + 46 + 2 * f.name.length + f.data.length, 22);
  const bytes = new Uint8Array(size);
  const view = new DataView(bytes.buffer);
  let offset = 0;
  function word(value) { view.setUint16(offset, value, true); offset += 2; }
  function dword(value) { view.setUint32(offset, value, true); offset += 4; }
  function write(data) { bytes.set(data, offset); offset += data.length; }
  function header(file) {
    word(20);
    word(0x800); // UTF-8
    word(0); // stored
    word(0);
    word(33); // 1980-01-01
    dword(file.crc);
    dword(file.data.length);
    dword(file.data.length);
    word(file.name.length);
    word(0);
  }
  for (const file of files) {
    file.offset = offset;
    dword(0x04034b50);
    header(file);
    write(file.name);
    write(file.data);
  }
  const directory = offset;
  for (const file of files) {
    dword(0x02014b50);
    word(20);
    header(file);
    offset += 10; // no comment, disk number or attributes
    dword(file.offset);
    write(file.name);
  }
  const length = offset - directory;
  dword(0x06054b50);
  dword(0);
  word(files.length);
  word(files.length);
  dword(length);
  dword(directory);
  word(0);
  return bytes;
}

try {
  const module = await load();
  self.onmessage = ({ data: { id, method, args } }) => {
    try {
      if (method === "Bundle") {
        const result = bundle(...args);
        self.postMessage({ id, result }, [result.buffer]);
      } else if (method === "Generate" || method === "Palettes" || method === "ListSchools") {
        self.postMessage({ id, result: invoke(module, { ListSchools: null, Palettes: args[0] }[method] ?? (method === "Generate" ? args : null)) });
      } else {
        throw new Error("Unknown method");
      }
    } catch (error) {
      self.postMessage({ id, error: error.message });
    }
  };
  self.postMessage("ready");
} catch {
  self.postMessage("unavailable");
  self.close();
}

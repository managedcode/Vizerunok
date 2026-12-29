import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { createInterface } from "node:readline";
import { pathToFileURL } from "node:url";

// Run the published worker, including its loader, in Node. Only file transport and
// the worker message port are supplied by the test.
const worker = pathToFileURL(process.argv[2] + "/worker.js");
let reply;
globalThis.self = { location: worker, postMessage(data) { reply = data; }, close() {} };
const binary = await readFile(new URL("vizerunok.wasm", worker));
let payload = binary;
globalThis.fetch = async url => {
  assert.equal(url.href, new URL("vizerunok.wasm", worker).href);
  return new Response(payload, { headers: { "Content-Type": "application/wasm" } });
};
await import(worker);
assert.equal(reply, "ready");

let count = 0;
function call(method, args) {
  self.onmessage({ data: { id: count, method, args } });
  assert.equal(reply.id, count);
  assert.ifError(reply.error);
  return reply.result;
}

const lines = createInterface({ input: process.stdin, crlfDelay: Infinity });
let catalog;
for await (const line of lines) {
  if (!catalog) {
    const schools = JSON.parse(line);
    const [json] = call("Generate", { schools: true });
    assert.deepEqual(JSON.parse(json), schools);
    catalog = schools.flatMap(({ key, en, uk }) => [key, en, uk]);
    assert.deepEqual(call("ListSchools", []), catalog);
    continue;
  }
  const { request, expected } = JSON.parse(line);
  const actual = call("Generate", request);
  assert.equal(actual.length, expected.length);
  for (const [i, value] of expected.entries()) {
    if (!Buffer.from(value).equals(Buffer.from(actual[i]))) {
      const field = i < 8 ? (["SVG", "school", "TXT"][i] ?? "color check")
        : (["scheme", "grid", "variety", "arrangement", "motifs", "seamless", "letters", "homeland"][i - 8] ?? (request[10]?.summary && i === 16 ? "summary" : "school keys"));
      assert.fail(`${field} differs from CoreCLR in case ${count}: ${JSON.stringify(request)}`);
    }
  }
  count++;
}
assert.ok(count >= 300);
assert.equal(count, (catalog.length / 3 + 5) * 5 * 2 * 2 * 2 + 3 * 5 * 2 + 14 * 2);

// An invalid request must leave the instance usable.
self.onmessage({ data: { id: count, method: "Generate", args: [] } });
assert.ok(reply.error);
assert.deepEqual(call("ListSchools", []), catalog);

// Append a valid custom section. Compilation alone cannot catch this change.
payload = Buffer.concat([binary, Buffer.from([0, 2, 1, 120])]);
assert.ok(WebAssembly.validate(payload));
await import(worker + "?tampered");
assert.equal(reply, "unavailable");
console.log(`${count} patterns match CoreCLR byte for byte.`);

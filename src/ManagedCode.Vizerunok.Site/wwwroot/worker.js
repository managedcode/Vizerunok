// End startup on the first failed download. The runtime can otherwise keep
// retrying dozens of assemblies after the page has fallen back to static art.
function unavailable() {
  self.postMessage("unavailable");
  self.close();
  return Response.error();
}

function loadResource(type, name, url, integrity) {
  if (!name.endsWith(".wasm")) return;
  return fetch(url, { integrity }).then(response => response.ok ? response : unavailable(), unavailable);
}

try {
  if (typeof WebAssembly === "undefined") throw new Error("WebAssembly");
  const { dotnet } = await import("./_framework/dotnet.js");
  const runtime = await dotnet.withResourceLoader(loadResource).create();
  const { Program } = await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName);
  self.onmessage = ({ data: { id, method, args } }) => {
    try {
      self.postMessage({ id, result: Program[method](...args) });
    } catch (error) {
      self.postMessage({ id, error: error.message });
    }
  };
  self.postMessage("ready");
} catch {
  unavailable();
}

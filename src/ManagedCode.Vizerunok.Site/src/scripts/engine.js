export function engine(onReady, onFailure) {
  const worker = new Worker(import.meta.env.BASE_URL + "worker.js", { type: "module" });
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


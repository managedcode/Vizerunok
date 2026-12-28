import {
  BufferAttribute, BufferGeometry, CanvasTexture, Color, DirectionalLight, DoubleSide, HemisphereLight, InterleavedBuffer,
  InterleavedBufferAttribute, Mesh, MeshDepthMaterial, MeshPhysicalMaterial, PCFSoftShadowMap, PerspectiveCamera, RepeatWrapping,
  RGBADepthPacking, Scene, SRGBColorSpace, WebGLRenderer
} from "./vendor/three/three.module.min.js";
import { automatic } from "./designer.js";
import { picture, svgUrl } from "./render.js";

// Where the embroidery lies in the 200 × 200 cm cutting sheet: left, top, width, height, tile (cm).
// Everything is mirrored left to right, as on a real shirt.
const CUTS = {
  women: {
    bands: [[142.5, 12.5, 45, 10, 7.5, 1], [154.5, 76.25, 21, 3, 3], [77.5, 146.35, 45, 1.5, 1.5], [71.5, 63.8, 57, 3, 3], [71.5, 133.8, 57, 3, 3]],
    columns: [[100.8, 15.3, 3, 12, 3]],
    fields: [[142.5, 23.5, 45, 25, 5]],
    cords: [97, 156, 6, 4],
    height: .667,
    width: .7
  },
  men: {
    bands: [[146, 73.25, 24, 3, 3], [79, 167.4, 42, 2, 2]],
    columns: [[102, 11, 7, 31.5, 7]],
    fields: [],
    buttons: [97, 176, 6, 4],
    height: .755,
    width: .76
  }
};
const SHEET = 200;
const luminance = color => [1, 3, 5].reduce((sum, at, i) => sum + parseInt(color.slice(at, at + 2), 16) / 255 * [.3, .59, .11][i], 0);
const chroma = color => {
  const c = [1, 3, 5].map(at => parseInt(color.slice(at, at + 2), 16));
  return Math.max(...c) - Math.min(...c);
};

async function model(name) {
  const response = await fetch(new URL("./shirt/" + name + ".glb", import.meta.url));
  if (!response.ok) throw new Error(name);
  const file = await response.arrayBuffer();
  const length = new DataView(file).getUint32(12, true);
  const json = JSON.parse(new TextDecoder().decode(new Uint8Array(file, 20, length)));
  const kinds = { 5120: Int8Array, 5122: Int16Array, 5123: Uint16Array };
  const geometry = new BufferGeometry();
  const { attributes, indices } = json.meshes[0].primitives[0];
  const read = index => {
    const accessor = json.accessors[index], view = json.bufferViews[accessor.bufferView];
    const Kind = kinds[accessor.componentType];
    return { accessor, view, data: new Kind(file, 28 + length + view.byteOffset, view.byteLength / Kind.BYTES_PER_ELEMENT) };
  };
  for (const [key, name] of [["POSITION", "position"], ["NORMAL", "normal"], ["TEXCOORD_0", "uv"]]) {
    const { accessor, view, data } = read(attributes[key]);
    const buffer = new InterleavedBuffer(data, view.byteStride / data.BYTES_PER_ELEMENT);
    geometry.setAttribute(name, new InterleavedBufferAttribute(buffer, name === "uv" ? 2 : 3, 0, accessor.normalized));
  }
  const { accessor, data } = read(indices);
  geometry.setIndex(new BufferAttribute(data.subarray(0, accessor.count), 1));
  return { geometry, scale: json.nodes[0].scale[0] };
}

/** Takes the ground off a strip, so that the motifs lie on the linen itself. */
async function thread(svg, linen) {
  const root = new DOMParser().parseFromString(svg, "image/svg+xml").documentElement;
  const cells = root.viewBox.baseVal.width / 24;
  const grounds = Array(cells);
  root.setAttribute("width", cells * 320);
  root.setAttribute("height", 320);
  for (const path of root.querySelectorAll(":scope > path")) {
    const start = path.hasAttribute("shape-rendering") ? Number(path.getAttribute("d").slice(1).split(" ")[0]) / 24 : -1;
    if (start < 0) grounds.fill(path.getAttribute("fill")); else grounds[start] = path.getAttribute("fill");
    path.remove();
  }
  const inks = new Set([...root.querySelectorAll("[fill^='#']")].map(node => node.getAttribute("fill")));
  const draw = async markup => {
    const url = svgUrl(markup);
    try { return await picture(url, ""); } finally { URL.revokeObjectURL(url); }
  };
  const whole = await draw(new XMLSerializer().serializeToString(root));
  // Without its ground, a motif keeps only the inks that show on this linen.
  const spare = [...inks, ...grounds].filter(c => c && Math.abs(luminance(c) - luminance(linen)) > .3).sort((a, b) => chroma(b) - chroma(a))[0] || "#d8102a";
  for (const node of root.querySelectorAll("[fill^='#']")) {
    if (Math.abs(luminance(node.getAttribute("fill")) - luminance(linen)) > .16) continue;
    node.setAttribute("fill", linen);
    if (node.hasAttribute("stroke")) node.setAttribute("stroke", linen);
  }
  const loose = await draw(new XMLSerializer().serializeToString(root));
  return { whole, loose, grounds, cells, spare };
}

function sheet(size) {
  const canvas = document.createElement("canvas");
  canvas.width = canvas.height = size;
  return canvas;
}

function embroider(canvas, cut, art, linen) {
  const layer = sheet(canvas.width), ctx = layer.getContext("2d");
  const k = canvas.width / SHEET;
  ctx.scale(k, k);
  const { whole, loose, grounds, cells, spare } = art;
  const cell = 320;
  const plain = ground => Math.abs(luminance(ground) - luminance(linen)) < .1 && chroma(ground) < 40;
  // The outer lines of a strip belong to the strip: a band here has an edge of its own.
  function tile(i, x, y, size, free = false, cropped = free) {
    const inset = cropped ? 34 : 0;
    const at = ((i % cells) + cells) % cells;
    if (!free && !plain(grounds[at])) { ctx.fillStyle = grounds[at]; ctx.fillRect(x, y, size + .02, size + .02); }
    ctx.drawImage(free || plain(grounds[at]) ? loose : whole, at * cell + (free ? inset : 0), inset, cell - (free ? inset * 2 : 0), cell - inset * 2, x, y, size, size);
  }
  function edge(x, y, width, height) { ctx.fillStyle = spare; ctx.fillRect(x, y, width, height); }
  function band([x, y, width, height, size, framed]) {
    ctx.save();
    ctx.beginPath();
    ctx.rect(x, y, width, height);
    ctx.clip();
    const top = y + (height - size) / 2, count = Math.ceil(width / size / 2) + 1, middle = x + width / 2;
    for (let i = -count; i < count; i++) tile(i, middle + i * size, top, size, false, framed);
    if (framed) {
      for (const [line, dots] of [[y, y + .5], [y + height - .3, y + height - 1]]) {
        edge(x, line, width, .3);
        for (let i = 0; i < width; i++) edge(x + i + .25, dots, .5, .5);
      }
    }
    ctx.restore();
  }
  function side() {
    for (const cutting of cut.bands) if (cutting[0] > 100) band(cutting);
    for (const [x, y, width, height, size] of cut.columns) {
      ctx.save();
      ctx.beginPath();
      ctx.rect(x, y, width, height);
      ctx.clip();
      for (let i = 0; i * size < height; i++) tile(i, x, y + i * size, size);
      ctx.restore();
      for (const at of [x - .35, x + width + .1]) edge(at, y, .25, height);
    }
    for (const [x, y, width, height, step] of cut.fields) {
      for (let row = 0; row * step < height; row++) {
        for (let i = -5; i < 5; i++) {
          if ((i + row) % 2) continue;
          tile(0, x + width / 2 + i * step + step * .14, y + row * step + step * .14, step * .72, true);
        }
      }
    }
  }
  side();
  ctx.save();
  ctx.translate(SHEET, 0);
  ctx.scale(-1, 1);
  side();
  ctx.restore();
  for (const cutting of cut.bands) if (cutting[0] < 100) band(cutting);
  if (cut.cords) edge(...cut.cords);

  // Threads: short slanted stitches that catch the light one by one.
  const stitch = document.createElement("canvas");
  stitch.width = stitch.height = 8;
  const pen = stitch.getContext("2d");
  pen.lineWidth = 2.2;
  for (const [ink, ...line] of [["#0003", 0, 0, 8, 8], ["#fff3", 8, 0, 0, 8], ["#0002", -1, 7.5, 9, 7.5]]) {
    pen.strokeStyle = ink;
    pen.beginPath();
    pen.moveTo(line[0], line[1]);
    pen.lineTo(line[2], line[3]);
    pen.stroke();
  }
  ctx.globalCompositeOperation = "source-atop";
  ctx.setTransform(1, 0, 0, 1, 0, 0);
  ctx.fillStyle = ctx.createPattern(stitch, "repeat");
  ctx.fillRect(0, 0, layer.width, layer.height);

  const page = canvas.getContext("2d");
  page.fillStyle = page.createPattern(flax(linen), "repeat");
  page.fillRect(0, 0, canvas.width, canvas.height);
  if (cut.buttons) {
    page.fillStyle = luminance(linen) > .5 ? "#ffffff" : spare;
    page.fillRect(...cut.buttons.map(v => v * k));
  }
  page.drawImage(layer, 0, 0);
}

// Hand-spun flax is uneven: some threads are thicker and darker than their neighbours.
const cloths = {};
function flax(linen) {
  if (cloths[linen]) return cloths[linen];
  const canvas = sheet(1024), ctx = canvas.getContext("2d");
  ctx.fillStyle = linen;
  ctx.fillRect(0, 0, 1024, 1024);
  const [dark, light] = luminance(linen) > .5 ? ["#7a6a4e", "#ffffff"] : ["#000000", "#8d8478"];
  let seed = 11;
  const random = () => (seed = seed * 16807 % 2147483647) / 2147483647;
  for (let i = 0; i < 5200; i++) {
    ctx.fillStyle = i % 3 ? dark : light;
    ctx.globalAlpha = .02 + random() * .075;
    const at = random() * 1024, from = random() * 1024, length = 40 + random() * 420, thick = random() > .93 ? 2 : 1;
    // A thread that leaves on one side comes back on the other, so the cloth has no joins.
    for (const start of [from, from - 1024]) {
      if (i % 2) ctx.fillRect(start, at, length, thick); else ctx.fillRect(at, start, thick, length);
    }
  }
  return cloths[linen] = canvas;
}

function weave(renderer) {
  const canvas = document.createElement("canvas");
  canvas.width = canvas.height = 64;
  const ctx = canvas.getContext("2d");
  let seed = 7;
  const random = () => (seed = seed * 16807 % 2147483647) / 2147483647;
  for (let y = 0; y < 16; y++) {
    for (let x = 0; x < 16; x++) {
      const over = (x + y) % 2, light = 120 + random() * 70 + over * 45;
      const shade = over ? ctx.createLinearGradient(x * 4, 0, x * 4 + 4, 0) : ctx.createLinearGradient(0, y * 4, 0, y * 4 + 4);
      shade.addColorStop(0, "#333");
      shade.addColorStop(.5, "rgb(" + [light, light, light] + ")");
      shade.addColorStop(1, "#333");
      ctx.fillStyle = shade;
      ctx.fillRect(x * 4, y * 4, 4, 4);
    }
  }
  const texture = new CanvasTexture(canvas);
  texture.wrapS = texture.wrapT = RepeatWrapping;
  texture.repeat.set(130, 130);
  texture.anisotropy = renderer.capabilities.getMaxAnisotropy();
  return texture;
}

// Loose cloth lags behind the turn, flares with speed and breathes a little when it hangs still.
function sway(material, uniforms) {
  material.onBeforeCompile = shader => {
    Object.assign(shader.uniforms, uniforms);
    shader.vertexShader = shader.vertexShader
      .replace("#include <common>", `#include <common>
        uniform vec3 swing; uniform float now, tall, height;
        float loose(vec3 p){ float d = 1. - smoothstep(0., .72, p.y / tall); return d * d; }
        vec3 hang(vec3 p){
          float w = loose(p), a = swing.x * w, u = height / tall;
          p.xz *= 1. + swing.y * w;
          p.xz = mat2(cos(a), sin(a), -sin(a), cos(a)) * p.xz;
          float ripple = sin(p.x * u * 16. + now * 1.1) * .5 + sin(p.x * u * 27. - now * 1.7 + p.y * 9.) * .3;
          p.z += w * ripple * swing.z / u;
          p.x += w * sin(now * .8 + p.y * 5.) * swing.z * .5 / u;
          return p;
        }`)
      .replace("#include <beginnormal_vertex>", `#include <beginnormal_vertex>
        { float w = loose(position), a = swing.x * w, u = height / tall;
          objectNormal.xz = mat2(cos(a), sin(a), -sin(a), cos(a)) * objectNormal.xz;
          objectNormal.x -= objectNormal.z * w * swing.z * (8. * cos(position.x * u * 16. + now * 1.1) + 8. * cos(position.x * u * 27. - now * 1.7 + position.y * 9.));
          objectNormal = normalize(objectNormal); }`)
      .replace("#include <begin_vertex>", "vec3 transformed = hang(position);");
  };
  return material;
}

export function mount(section, ui) {
  const canvas = section.querySelector("canvas");
  const renderer = new WebGLRenderer({ canvas, antialias: true, alpha: true });
  renderer.shadowMap.enabled = true;
  renderer.shadowMap.type = PCFSoftShadowMap;
  const small = matchMedia("(width < 760px)").matches;
  const texture = new CanvasTexture(sheet(Math.min(small ? 2048 : 4096, renderer.capabilities.maxTextureSize)));
  texture.flipY = false;
  texture.colorSpace = SRGBColorSpace;
  texture.anisotropy = renderer.capabilities.getMaxAnisotropy();

  const scene = new Scene();
  const camera = new PerspectiveCamera(24, 1, .1, 10);
  const key = new DirectionalLight("#fff8ee", 2.5);
  key.position.set(-1.3, 1.5, 1.7);
  key.castShadow = true;
  key.shadow.mapSize.set(2048, 2048);
  Object.assign(key.shadow.camera, { left: -.6, right: .6, top: .6, bottom: -.6, near: .5, far: 5 });
  key.shadow.bias = -.0006;
  key.shadow.normalBias = .004;
  key.shadow.radius = 5;
  const rim = new DirectionalLight("#ffffff", 1.1);
  rim.position.set(1.8, .7, -1.2);
  const fill = new DirectionalLight("#dfe8ff", .55);
  fill.position.set(1.6, .1, 1.5);
  scene.add(key, rim, fill, new HemisphereLight("#ffffff", "#ffe6a6", 1.15));

  const uniforms = { swing: { value: [0, 0, 0] }, now: { value: 0 }, tall: { value: 1 }, height: { value: 1 } };
  const material = sway(new MeshPhysicalMaterial({
    map: texture, bumpMap: weave(renderer), bumpScale: .9, roughness: .92, sheen: .35, sheenRoughness: .6, sheenColor: new Color("#ffffff"), side: DoubleSide
  }), uniforms);
  const shade = sway(new MeshDepthMaterial({ depthPacking: RGBADepthPacking, side: DoubleSide }), uniforms);
  const mesh = new Mesh(new BufferGeometry(), material);
  mesh.customDepthMaterial = shade;
  mesh.castShadow = mesh.receiveShadow = true;
  mesh.frustumCulled = false;
  scene.add(mesh);

  const models = {}, still = matchMedia("(prefers-reduced-motion: reduce)");
  let kind, linen, art, drawn, version = 0, visible = false, frame = 0, last = 0;
  let yaw = -2.4, tilt = 0, speed = 0, lag = 0, pull = 0, drag = null, touched = false, clock = 0;
  const chosen = name => section.querySelector("[name=" + name + "]:checked").value;

  async function sew() {
    const id = ++version, drawing = ui.drawing();
    if (!drawing) return;
    const wear = chosen("garment"), cloth = chosen("linen");
    models[wear] ??= model(wear);
    const [{ geometry, scale }, { svg }] = await Promise.all([models[wear],
      ui.repeat({ ...drawing.options, ...automatic, shape: "strip" })]);
    const next = await thread(svg, cloth);
    if (id !== version) return;
    art = next;
    linen = cloth;
    embroider(texture.image, CUTS[wear], art, linen);
    texture.needsUpdate = true;
    if (kind !== wear) {
      kind = wear;
      mesh.geometry = geometry;
      mesh.scale.setScalar(scale);
      mesh.position.y = -CUTS[wear].height / 2;
      uniforms.tall.value = CUTS[wear].height / scale;
      uniforms.height.value = CUTS[wear].height;
      fit();
    }
    drawn = true;
    section.dataset.ready = "";
    run();
  }

  function fit() {
    const { clientWidth: w, clientHeight: h } = canvas;
    if (!w || !h) return;
    renderer.setPixelRatio(Math.min(devicePixelRatio, 2));
    renderer.setSize(w, h, false);
    camera.aspect = w / h;
    const { height, width } = CUTS[kind || "women"];
    camera.position.z = Math.max(height * 1.1, width * 1.1 / camera.aspect) / 2 / Math.tan(camera.fov * Math.PI / 360) + .1;
    camera.updateProjectionMatrix();
    run();
  }

  function render(time) {
    frame = 0;
    const dt = Math.min(.05, last ? (time - last) / 1000 : .016);
    last = time;
    const quiet = still.matches;
    if (!drag) {
      if (!touched && !quiet) {
        // It turns to face the visitor, then sways slowly.
        clock += dt;
        const goal = .55 * Math.sin(clock * .5);
        speed += ((goal - yaw) * 5 - speed * 3.4) * dt;
      } else speed *= Math.exp(-2.4 * dt);
      if (quiet && !touched) yaw = -.35; else yaw += speed * dt;
    }
    if (!quiet) {
      // A damped spring carries the hem and the sleeves after the shoulders.
      pull += (-lag * 70 - pull * 7 - speed * 3.2) * dt;
      lag += pull * dt;
      uniforms.now.value += dt;
    }
    uniforms.swing.value = [Math.max(-.6, Math.min(.6, lag * 1.6)), Math.min(.16, Math.abs(speed) * .022), quiet ? 0 : .0035 + Math.min(.008, Math.abs(speed) * .0016)];
    mesh.rotation.set(tilt, yaw, 0);
    renderer.render(scene, camera);
    canvas.dataset.yaw = yaw.toFixed(3);
    if (visible && (!quiet || drag || Math.abs(speed) > .01)) run(); else last = 0;
  }
  function run() { if (visible && drawn && !frame) frame = requestAnimationFrame(render); }

  canvas.addEventListener("pointerdown", event => {
    if (!event.isPrimary || event.button) return;
    drag = { x: event.clientX, y: event.clientY, time: event.timeStamp };
    touched = true;
    speed = 0;
    canvas.setPointerCapture(event.pointerId);
    run();
  });
  canvas.addEventListener("pointermove", event => {
    if (!drag) return;
    const turn = (event.clientX - drag.x) / canvas.clientWidth * 5.2;
    yaw += turn;
    tilt = Math.max(-.3, Math.min(.45, tilt + (event.clientY - drag.y) / canvas.clientHeight * 1.2));
    speed = speed * .6 + turn / Math.max(.008, (event.timeStamp - drag.time) / 1000) * .4;
    speed = Math.max(-9, Math.min(9, speed));
    drag = { x: event.clientX, y: event.clientY, time: event.timeStamp };
  });
  for (const type of ["pointerup", "pointercancel", "lostpointercapture"]) {
    canvas.addEventListener(type, event => {
      if (drag && event.timeStamp - drag.time > 90) speed = 0;
      drag = null;
    });
  }
  canvas.addEventListener("keydown", event => {
    const step = { ArrowLeft: -1.6, ArrowRight: 1.6 }[event.key];
    if (!step) return;
    event.preventDefault();
    touched = true;
    if (still.matches) yaw += step / 6; else speed += step;
    run();
  });
  section.addEventListener("change", sew);
  document.addEventListener("pattern", sew);
  new ResizeObserver(fit).observe(canvas);
  new IntersectionObserver(([entry]) => { visible = entry.isIntersecting; run(); }).observe(canvas);
  return sew();
}

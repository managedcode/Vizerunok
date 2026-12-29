import {
  BufferAttribute, BufferGeometry, CanvasTexture, Color, DirectionalLight, DoubleSide, HemisphereLight, InterleavedBuffer,
  InterleavedBufferAttribute, Mesh, MeshDepthMaterial, MeshPhysicalMaterial, PCFSoftShadowMap, PerspectiveCamera,
  RepeatWrapping, RGBADepthPacking, Scene, SRGBColorSpace, TextureLoader, Vector2, WebGLRenderer
} from "three";
import { picture, svgUrl } from "./render.js";

// Where the embroidery lies in the 200 × 200 cm cutting sheet: left, top, width, height, size of one motif (cm), which motif.
// Everything is mirrored left to right, as on a real shirt.
// The shirt is tall metres high; the frame leaves a little air around it.
const CUTS = {
  women: {
    bands: [[142.5, 15.5, 45, 10, 7.4, 0], [154.5, 76.25, 21, 3, 3, 1], [77.5, 146.35, 45, 1.5, 1.5, 1], [71.5, 63.8, 57, 3, 3, 1], [71.5, 133.8, 57, 3, 3, 1]],
    columns: [[101.4, 12.3, 3, 12, 3, 1], [163.5, 26.5, 3, 25, 3, 2], [152.5, 26.5, 3, 25, 3, 2], [174.5, 26.5, 3, 25, 3, 2]],
    cords: [97, 156, 6, 4],
    tall: .644
  },
  men: {
    bands: [[146, 74, 24, 3, 3, 1], [75, 167.4, 50, 2, 2, 1]],
    columns: [[102, 11, 7, 31.5, 7, 0]],
    buttons: [97, 176, 6, 4],
    tall: .737
  }
};
const WIDE = .78, AIR = .07, CLOSEST = 5;
const SHEET = 200, TILE = 27, CELL = 480;
const WHITE = "#fbfaf6";
const luminance = color => [1, 3, 5].reduce((sum, at, i) => sum + parseInt(color.slice(at, at + 2), 16) / 255 * [.3, .59, .11][i], 0);
const chroma = color => {
  const c = [1, 3, 5].map(at => parseInt(color.slice(at, at + 2), 16));
  return Math.max(...c) - Math.min(...c);
};

async function model(name) {
  const response = await fetch(import.meta.env.BASE_URL + "shirt/" + name + ".glb");
  if (!response.ok) throw new Error(name);
  const file = await response.arrayBuffer();
  const length = new DataView(file).getUint32(12, true);
  const json = JSON.parse(new TextDecoder().decode(new Uint8Array(file, 20, length)));
  const kinds = { 5120: Int8Array, 5121: Uint8Array, 5122: Int16Array, 5123: Uint16Array };
  const read = index => {
    const accessor = json.accessors[index], view = json.bufferViews[accessor.bufferView];
    const Kind = kinds[accessor.componentType];
    return { accessor, view, data: new Kind(file, 28 + length + view.byteOffset, view.byteLength / Kind.BYTES_PER_ELEMENT) };
  };
  const geometry = new BufferGeometry(), { attributes, indices } = json.meshes[0].primitives[0];
  for (const [key, name, size] of [["POSITION", "position", 3], ["NORMAL", "normal", 3], ["TEXCOORD_0", "uv", 2], ["COLOR_0", "color", 3]]) {
    const { accessor, view, data } = read(attributes[key]);
    const buffer = new InterleavedBuffer(data, view.byteStride / data.BYTES_PER_ELEMENT);
    geometry.setAttribute(name, new InterleavedBufferAttribute(buffer, size, 0, accessor.normalized));
  }
  const { accessor, data } = read(indices);
  geometry.setIndex(new BufferAttribute(data.subarray(0, accessor.count), 1));
  return { geometry, scale: json.nodes[0].scale[0] };
}

const near = (color, other, much) => Math.abs(luminance(color) - luminance(other)) < much && chroma(color) < 40;

/** Takes the motifs out of a strip and changes their inks, so that the threads lie on the linen itself, as on a real shirt. */
async function thread(svg, linen) {
  const root = new DOMParser().parseFromString(svg, "image/svg+xml").documentElement;
  const paper = root.querySelector(":scope > path"), ground = paper.getAttribute("fill");
  // The motifs of the very pattern on the cloth, each once. A pattern of one motif has no list of them.
  const uses = new Map([...root.querySelectorAll("use")].map(use => [use.getAttribute("href"), use]).filter(([id]) => /m\d+$/.test(id)));
  const pieces = uses.size ? [...uses.keys()].sort().map(id => uses.get(id)) : [root.querySelector(":scope > g")];
  for (const node of [...root.children]) if (node.tagName !== "defs") node.remove();
  pieces.forEach((piece, i) => {
    piece.setAttribute("transform", "translate(" + (12 + 24 * i) + " 12)");
    root.append(piece);
  });
  root.setAttribute("viewBox", "0 0 " + 24 * pieces.length + " 24");
  root.setAttribute("width", CELL * pieces.length);
  root.setAttribute("height", CELL);
  const painted = [...root.querySelectorAll("[fill^='#'],[stroke^='#']")];
  const inks = [ground, ...painted.map(node => node.getAttribute("fill"))].filter(c => c?.startsWith("#"));
  const spare = [...new Set(inks)].filter(c => Math.abs(luminance(c) - luminance(linen)) > .3).sort((a, b) => chroma(b) - chroma(a))[0] || "#d8102a";
  // White flowers on a red ground become red flowers on white linen: the ground and the linen change places.
  const plain = near(ground, linen, .16), ink = Math.abs(luminance(ground) - luminance(linen)) < .16 ? spare : ground;
  for (const node of painted) {
    for (const name of ["fill", "stroke"]) {
      const color = node.getAttribute(name);
      if (!color?.startsWith("#")) continue;
      if (color === ground) node.setAttribute(name, linen);
      else if (near(color, linen, .16)) node.setAttribute(name, plain ? linen : ink);
    }
  }
  const url = svgUrl(new XMLSerializer().serializeToString(root));
  try {
    const image = await picture(url, "");
    return { image, motifs: rich(image, pieces.length, linen), spare };
  } finally { URL.revokeObjectURL(url); }
}

/** The motifs with enough thread in them. One of thin lines alone would look like a ladder on a sleeve. */
function rich(image, count, linen) {
  const size = 60, small = sheet(size), ctx = small.getContext("2d", { willReadFrequently: true });
  const bare = [1, 3, 5].map(at => parseInt(linen.slice(at, at + 2), 16));
  const thread = Array.from({ length: count }, (_, motif) => {
    ctx.clearRect(0, 0, size, size);
    ctx.drawImage(image, motif * CELL, 0, CELL, CELL, 0, 0, size, size);
    const { data } = ctx.getImageData(0, 0, size, size);
    let sewn = 0;
    for (let i = 0; i < data.length; i += 4) sewn += data[i + 3] > 128 && bare.some((c, j) => Math.abs(data[i + j] - c) > 40);
    return sewn / size / size;
  });
  const enough = Math.min(.22, Math.max(...thread) * .6);
  return thread.flatMap((share, motif) => share >= enough ? [motif] : []);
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
  const { image, motifs, spare } = art;
  const edge = (x, y, width, height) => { ctx.fillStyle = spare; ctx.fillRect(x, y, width, height); };
  const tile = (motif, x, y, size) => ctx.drawImage(image, motifs[motif % motifs.length] * CELL, 0, CELL, CELL, x, y, size, size);
  function inside(x, y, width, height, draw) {
    ctx.save();
    ctx.beginPath();
    ctx.rect(x, y, width, height);
    ctx.clip();
    draw();
    ctx.restore();
  }
  function band([x, y, width, height, size, motif]) {
    inside(x, y, width, height, () => {
      const top = y + (height - size) / 2, count = Math.ceil(width / size / 2) + 1, middle = x + width / 2;
      for (let i = -count; i < count; i++) tile(motif, middle + i * size, top, size);
      if (height - size < 1) return;
      // A wide band is closed by a line and a row of dots on both sides.
      for (const [line, dots] of [[y, y + .5], [y + height - .3, y + height - 1]]) {
        edge(x, line, width, .3);
        for (let i = 0; i < width; i++) edge(x + i + .25, dots, .5, .5);
      }
    });
  }
  function side() {
    for (const cutting of cut.bands) if (cutting[0] > 100) band(cutting);
    for (const [x, y, width, height, size, motif] of cut.columns) {
      inside(x, y, width, height, () => { for (let i = 0; i * size < height; i++) tile(motif, x, y + i * size, size); });
      for (const at of [x - .4, x + width + .15]) edge(at, y, .25, height);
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
  page.fillStyle = linen;
  page.fillRect(0, 0, canvas.width, canvas.height);
  if (cut.buttons) {
    page.fillStyle = luminance(linen) > .5 ? "#ffffff" : spare;
    page.fillRect(...cut.buttons.map(v => v * k));
  }
  page.drawImage(layer, 0, 0);
}

// The linen moves only below the chest; the shoulders and the gathered sleeves keep their shape.
const HANG = `
  uniform vec3 swing; uniform float now, tall, unit;
  float loose(vec3 p) {
    float down = 1. - smoothstep(0., .62, p.y * unit / tall);
    return down * down * (1. - smoothstep(.205, .245, abs(p.x) * unit));
  }
  float wave(vec3 p) { return .5 + .3 * sin(p.x * unit * 19. + now * 1.1) + .2 * sin(p.x * unit * 31. - now * 1.6 + p.y * unit * 11.); }
  vec3 hang(vec3 p) {
    float w = loose(p), a = swing.x * w;
    p.xz = mat2(cos(a), sin(a), -sin(a), cos(a)) * p.xz * (1. + w * (swing.y + swing.z * wave(p)));
    return p;
  }`;
function sway(material, uniforms) {
  material.onBeforeCompile = shader => {
    Object.assign(shader.uniforms, uniforms);
    shader.vertexShader = shader.vertexShader
      .replace("#include <common>", "#include <common>" + HANG)
      .replace("#include <beginnormal_vertex>", `#include <beginnormal_vertex>
        { float w = loose(position), a = swing.x * w;
          objectNormal.xz = mat2(cos(a), sin(a), -sin(a), cos(a)) * objectNormal.xz;
          objectNormal.x -= objectNormal.z * w * swing.z * (.8 * cos(position.x * unit * 19. + now * 1.1) + .9 * cos(position.x * unit * 31. - now * 1.6 + position.y * unit * 11.));
          objectNormal = normalize(objectNormal); }`)
      .replace("#include <begin_vertex>", "vec3 transformed = hang(position);");
    // Two sheets lie one over the other, so a new pattern grows through the old one.
    shader.fragmentShader = shader.fragmentShader
      .replace("#include <common>", "#include <common>\nuniform sampler2D other, flax; uniform float turn;")
      .replace("#include <map_fragment>", `
        diffuseColor *= mix(texture2D(map, vMapUv), texture2D(other, vMapUv), turn);
        diffuseColor.rgb *= mix(1., texture2D(flax, vMapUv * TILES).r * 2., .85);`.replace("TILES", (SHEET / TILE).toFixed(3)));
  };
  return material;
}

export function mount(section, ui) {
  const canvas = section.querySelector("canvas");
  const renderer = new WebGLRenderer({ canvas, antialias: true, alpha: true });
  renderer.shadowMap.enabled = true;
  renderer.shadowMap.type = PCFSoftShadowMap;
  const small = matchMedia("(width < 760px)").matches;
  const size = Math.min(small ? 3072 : 4096, renderer.capabilities.maxTextureSize), sharp = renderer.capabilities.getMaxAnisotropy();
  const sheets = [0, 1].map(() => {
    const texture = new CanvasTexture(sheet(size));
    texture.flipY = false;
    texture.colorSpace = SRGBColorSpace;
    texture.anisotropy = sharp;
    return texture;
  });
  const scan = async (name, times) => {
    const texture = await new TextureLoader().loadAsync(import.meta.env.BASE_URL + "shirt/" + name + ".webp");
    texture.flipY = false;
    texture.wrapS = texture.wrapT = RepeatWrapping;
    texture.repeat.setScalar(times);
    texture.anisotropy = sharp;
    return texture;
  };
  const scans = Promise.all([scan("linen", 1), scan("linen-relief", SHEET / TILE)]);

  const scene = new Scene();
  const camera = new PerspectiveCamera(24, 1, .1, 10);
  const key = new DirectionalLight("#fffaf3", 2.4);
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
  scene.add(key, rim, fill, new HemisphereLight("#ffffff", "#dfe3ee", 1.2));

  const uniforms = {
    swing: { value: [0, 0, 0] }, now: { value: 0 }, tall: { value: 1 }, unit: { value: 1 },
    other: { value: sheets[1] }, turn: { value: 0 }, flax: { value: null }
  };
  const cloth = sway(new MeshPhysicalMaterial({
    map: sheets[0], normalScale: new Vector2(.8, -.8), roughness: .92, sheen: .3, sheenRoughness: .6, sheenColor: new Color("#ffffff"),
    side: DoubleSide, vertexColors: true
  }), uniforms);
  const shade = sway(new MeshDepthMaterial({ depthPacking: RGBADepthPacking, side: DoubleSide }), uniforms);
  const shirt = new Mesh(new BufferGeometry(), cloth);
  shirt.castShadow = shirt.receiveShadow = true;
  shirt.frustumCulled = false;
  shirt.customDepthMaterial = shade;
  scene.add(shirt);

  const models = {}, still = matchMedia("(prefers-reduced-motion: reduce)");
  let kind, front = 0, drawn, version = 0, visible = false, frame = 0, last = 0;
  // A full turn when somebody changes the cut or the linen. The change itself happens on the way.
  let spin = null;
  let yaw = -2.4, speed = 0, lag = 0, pull = 0, drag = null, touched = false, clock = 0;
  // Where the eye is and where it goes: how near, and how far from the middle of the shirt.
  const eye = { zoom: 1, x: 0, y: 0 }, goal = { ...eye }, half = { w: 1, h: 1 };

  async function sew(event) {
    const id = ++version, drawing = ui.drawing();
    if (!drawing) return;
    const wear = section.querySelector("[name=garment]:checked").value, linen = section.querySelector("[name=linen]:checked")?.value ?? WHITE;
    models[wear] ??= model(wear);
    const [{ geometry, scale }, art, [flax, relief]] = await Promise.all([models[wear], thread(drawing.svg, linen), scans]);
    if (id !== version) return;
    if (!uniforms.flax.value) { uniforms.flax.value = flax; cloth.normalMap = relief; cloth.needsUpdate = true; }
    settle();
    const other = kind !== wear, back = drawn ? 1 - front : front;
    // The new embroidery goes on the sheet that is not seen at the moment.
    embroider(sheets[back].image, CUTS[wear], art, linen);
    sheets[back].needsUpdate = true;
    const change = () => {
      front = back;
      if (other || still.matches) uniforms.turn.value = front;
      if (!other) return;
      kind = wear;
      shirt.geometry = geometry;
      shirt.scale.setScalar(scale);
      uniforms.unit.value = scale;
      uniforms.tall.value = CUTS[wear].tall;
      fit();
    };
    if (drawn && visible && !still.matches && !drag && event?.type === "change") {
      // One shirt gives way to the other while it stands sideways and is at its narrowest. The linen changes on the back.
      const side = Math.PI / 2 + Math.PI * Math.ceil((yaw + 2.2 - Math.PI / 2) / Math.PI);
      spin = { from: yaw, part: 0, at: other ? side - yaw : 1.6, change };
    } else change();
    drawn = true;
    section.dataset.ready = "";
    run();
  }

  /** Whatever still waits for its place in the turn happens now. */
  function settle() {
    const change = spin?.change;
    spin = null;
    change?.();
  }

  function fit() {
    const { clientWidth: w, clientHeight: h } = canvas;
    if (!w || !h) return;
    renderer.setPixelRatio(Math.min(devicePixelRatio, 2));
    renderer.setSize(w, h, false);
    camera.aspect = w / h;
    const { tall } = CUTS[kind || "women"], high = Math.max(tall + 2 * AIR, WIDE / camera.aspect);
    half.h = high / 2;
    half.w = half.h * camera.aspect;
    camera.position.z = half.h / Math.tan(camera.fov * Math.PI / 360);
    look();
    run();
  }

  function look() {
    camera.zoom = eye.zoom;
    camera.position.x = eye.x;
    camera.position.y = CUTS[kind || "women"].tall / 2 + eye.y;
    camera.updateProjectionMatrix();
  }

  /** Comes nearer to a point of the picture (from -1 to 1 both ways), which stays under the finger. */
  function approach(zoom, [x, y] = [0, .3], [dx, dy] = [0, 0], at = false) {
    const next = Math.max(1, Math.min(CLOSEST, zoom)), step = 1 / goal.zoom - 1 / next, room = 1 - 1 / next;
    goal.zoom = next;
    for (const [axis, size, point, move] of [["x", half.w, x, dx], ["y", half.h, y, dy]]) {
      goal[axis] = Math.max(-size * room, Math.min(size * room, goal[axis] + size * (point * step - move / next)));
    }
    if (at || still.matches) Object.assign(eye, goal);
    touched = true;
    section.classList.toggle("near", next > 1);
    for (const button of buttons) button.disabled = Number(button.dataset.zoom) > 0 ? next === CLOSEST : next === 1;
    look();
    run();
  }

  function render(time) {
    frame = 0;
    const dt = Math.min(.05, last ? (time - last) / 1000 : .016);
    last = time;
    const quiet = still.matches;
    if (spin) {
      spin.part = Math.min(1, spin.part + dt / 1.15);
      // Slowly, quickly, slowly.
      const p = spin.part, done = 2 * Math.PI * (p < .5 ? 4 * p ** 3 : 1 - (2 - 2 * p) ** 3 / 2), next = spin.from + done;
      speed = Math.min(9, (next - yaw) / dt);
      yaw = next;
      if (done >= spin.at && spin.change) { spin.change(); spin.change = null; }
      if (p === 1) { yaw -= 2 * Math.PI; speed = .5; spin = null; }
    } else if (!drag) {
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
    uniforms.swing.value = [Math.max(-.07, Math.min(.07, lag * .22)), .002 + Math.min(.05, Math.abs(speed) * .009 + Math.abs(lag) * .03), quiet ? 0 : .008 + Math.min(.02, Math.abs(speed) * .004)];
    if (eye.zoom !== goal.zoom || eye.x !== goal.x || eye.y !== goal.y) {
      const part = 1 - Math.exp(-11 * dt);
      for (const key in goal) eye[key] = Math.abs(goal[key] - eye[key]) < .0005 ? goal[key] : eye[key] + (goal[key] - eye[key]) * part;
      look();
    }
    const step = front - uniforms.turn.value;
    if (step) uniforms.turn.value += Math.sign(step) * Math.min(Math.abs(step), dt / (spin ? .22 : .55));
    shirt.rotation.y = yaw;
    renderer.render(scene, camera);
    canvas.dataset.yaw = yaw.toFixed(3);
    if (visible && (!quiet || drag || spin || step || Math.abs(speed) > .01)) run(); else last = 0;
  }
  function run() { if (visible && drawn && !frame) frame = requestAnimationFrame(render); }

  const buttons = section.querySelectorAll("[data-zoom]"), fingers = new Map();
  const place = ({ clientX, clientY }) => {
    const box = canvas.getBoundingClientRect();
    return [(clientX - box.left) / box.width * 2 - 1, 1 - (clientY - box.top) / box.height * 2];
  };
  const grip = () => {
    const [a, b] = [...fingers.values()];
    return { clientX: (a.clientX + b.clientX) / 2, clientY: (a.clientY + b.clientY) / 2, gap: Math.hypot(a.clientX - b.clientX, a.clientY - b.clientY) };
  };
  let pinch = null, tap = null;
  const hold = ({ clientX, clientY, timeStamp }) => ({ x: clientX, y: clientY, time: timeStamp });

  // One finger turns the shirt, and moves along it when it is near. Two fingers bring it nearer.
  canvas.addEventListener("pointerdown", event => {
    if (event.button || fingers.size > 1) return;
    fingers.set(event.pointerId, event);
    canvas.setPointerCapture(event.pointerId);
    touched = true;
    settle();
    speed = 0;
    pinch = fingers.size > 1 ? grip() : null;
    drag = pinch ? null : hold(event);
    tap = pinch ? null : { ...hold(event), before: tap };
    run();
  });
  canvas.addEventListener("pointermove", event => {
    if (!fingers.has(event.pointerId)) return;
    fingers.set(event.pointerId, event);
    const { clientWidth: w, clientHeight: h } = canvas;
    if (pinch) {
      const now = grip();
      approach(goal.zoom * now.gap / Math.max(1, pinch.gap), place(now), [(now.clientX - pinch.clientX) / w * 2, (pinch.clientY - now.clientY) / h * 2], true);
      pinch = now;
    } else if (drag) {
      const turn = (event.clientX - drag.x) / w * 5.2 / goal.zoom;
      yaw += turn;
      speed = speed * .6 + turn / Math.max(.008, (event.timeStamp - drag.time) / 1000) * .4;
      speed = Math.max(-9, Math.min(9, speed));
      if (goal.zoom > 1) approach(goal.zoom, [0, 0], [0, (drag.y - event.clientY) / h * 2], true);
      drag = hold(event);
    }
  });
  for (const type of ["pointerup", "pointercancel", "lostpointercapture"]) {
    canvas.addEventListener(type, event => {
      if (!fingers.delete(event.pointerId)) return;
      if (drag && event.timeStamp - drag.time > 90) speed = 0;
      const [rest] = fingers.values();
      drag = rest ? hold(rest) : null;
      pinch = null;
      // Two quick taps in one place come near, two more go back.
      const same = other => other && Math.hypot(event.clientX - other.x, event.clientY - other.y) < 24;
      if (type !== "pointerup" || rest || !same(tap) || event.timeStamp - tap.time > 260) tap = null;
      else if (same(tap.before) && tap.time - tap.before.time < 420) {
        tap = null;
        approach(goal.zoom > 1 ? 1 : 2.6, place(event));
      } else delete tap.before;
    });
  }
  canvas.addEventListener("touchmove", event => { if (event.touches.length > 1 || goal.zoom > 1) event.preventDefault(); }, { passive: false });
  // A pinch on a touchpad always works. The wheel does after a click on the shirt, so the page still scrolls past it.
  canvas.addEventListener("wheel", event => {
    const away = event.deltaY * (event.deltaMode ? 16 : 1);
    if (!event.ctrlKey && (document.activeElement !== canvas || goal.zoom === 1 && away > 0)) return;
    event.preventDefault();
    approach(goal.zoom * Math.exp(-away * (event.ctrlKey ? .012 : .0022)), place(event));
  }, { passive: false });
  let begun = 1;
  canvas.addEventListener("gesturestart", event => { event.preventDefault(); begun = goal.zoom; });
  canvas.addEventListener("gesturechange", event => {
    event.preventDefault();
    if (!fingers.size) approach(begun * event.scale, place(event), [0, 0], true);
  });
  for (const button of buttons) button.onclick = () => approach(goal.zoom * 1.6 ** Number(button.dataset.zoom));
  canvas.addEventListener("keydown", event => {
    const nearer = { "+": 1.6, "=": 1.6, "-": 1 / 1.6, 0: 0 }[event.key];
    if (nearer !== undefined && !event.metaKey && !event.ctrlKey) { event.preventDefault(); return approach(goal.zoom * nearer); }
    const step = { ArrowLeft: -1.6, ArrowRight: 1.6 }[event.key];
    if (!step) return;
    event.preventDefault();
    touched = true;
    if (still.matches) yaw += step / 6; else speed += step;
    run();
  });
  section.addEventListener("change", sew);
  // Far from the shirt nothing is sewn: the newest pattern waits until somebody comes.
  let waiting = false;
  document.addEventListener("pattern", () => { if (drawn && !visible) waiting = true; else sew(); });
  new ResizeObserver(fit).observe(canvas);
  new IntersectionObserver(entries => {
    visible = entries.at(-1).isIntersecting;
    if (visible && waiting) { waiting = false; sew(); }
    // Out of sight the shirt steps back again.
    if (!visible && goal.zoom > 1) approach(1, [0, 0], [0, 0], true);
    run();
  }).observe(canvas);
  return sew();
}

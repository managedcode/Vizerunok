# lifts the gathered sleeve of the men's shirt out of the cuff, where the simulation let it sink; usage: in.glb out.glb
import json, struct, sys
import numpy as np

# sheet centimetres: sleeve left, right, seam row; cuff left, right, top row, bottom row
SLEEVES = [(18, 66, 64, 30, 54, 73, 78), (134, 182, 64, 146, 170, 73, 78)]
REACH = 14  # cm of sleeve above the seam that may move

src, dst = sys.argv[1:3]
raw = bytearray(open(src, "rb").read())
size = struct.unpack("<I", raw[12:16])[0]
doc, start = json.loads(raw[20:20 + size]), 28 + size
shirt = next(m for m in doc["meshes"] if m["name"] == "shirt")["primitives"][0]


def view(i):
    a = doc["accessors"][i]
    v = doc["bufferViews"][a["bufferView"]]
    width = {"SCALAR": 1, "VEC2": 2, "VEC3": 3, "VEC4": 4}[a["type"]]
    kind = {5121: "u1", 5123: "<u2", 5125: "<u4", 5126: "<f4"}[a["componentType"]]
    assert v.get("byteStride", 0) in (0, width * np.dtype(kind).itemsize)
    return np.frombuffer(raw, kind, a["count"] * width, start + v.get("byteOffset", 0) + a.get("byteOffset", 0)).reshape(-1, width)


position, normal, shade = (view(shirt["attributes"][k]) for k in ("POSITION", "NORMAL", "COLOR_0"))
sheet, faces = view(shirt["attributes"]["TEXCOORD_0"]).astype(float) * 200, view(shirt["indices"]).reshape(-1, 3).astype(int)
smooth = lambda x: (lambda t: t * t * (3 - 2 * t))(np.clip(x, 0, 1))


def crossings(p, tri):
    """Pairs of (edge, triangle) that cut through each other."""
    edges = np.unique(np.sort(np.concatenate([tri[:, [0, 1]], tri[:, [1, 2]], tri[:, [2, 0]]]), axis=1), axis=0)
    a, u, v = p[tri[:, 0]], p[tri[:, 1]] - p[tri[:, 0]], p[tri[:, 2]] - p[tri[:, 0]]
    found = []
    for k in range(0, len(edges), 256):
        e = edges[k:k + 256]
        o, d = p[e[:, 0]][:, None], (p[e[:, 1]] - p[e[:, 0]])[:, None]
        h = np.cross(d, v[None]); det = (u[None] * h).sum(-1); ok = abs(det) > 1e-14; inv = 1 / np.where(ok, det, 1)
        s = o - a[None]; x = (s * h).sum(-1) * inv; q = np.cross(s, u[None]); y = (d * q).sum(-1) * inv; t = (v[None] * q).sum(-1) * inv
        shared = (e[:, None, :, None] == tri[None, :, None, :]).any((-1, -2))
        i, j = np.nonzero(ok & ~shared & (x > 0) & (y > 0) & (x + y < 1) & (t > 0) & (t < 1))
        found += [(e[m], tri[n]) for m, n in zip(i, j)]
    return found


for left, right, seam, c0, c1, c2, c3 in SLEEVES:
    inside = lambda a, b, c, d: (sheet[:, 0] > a - .01) & (sheet[:, 0] < b + .01) & (sheet[:, 1] > c - .01) & (sheet[:, 1] < d + .01)
    sleeve, cuff = inside(left, right, seam - REACH, seam), inside(c0, c1, c2, c3)
    top, low = (position[cuff & (abs(sheet[:, 1] - y) < .02)].astype(float) for y in (c2, c3))
    middle = top.mean(0); axis = middle - low.mean(0); axis /= np.linalg.norm(axis)
    e = np.cross(axis, [0, 0, 1.]); e /= np.linalg.norm(e); f = np.cross(axis, e)

    # both edges of the underarm seam move as one
    ids = np.nonzero(sleeve)[0]
    _, first, weld = np.unique(np.round(position[ids], 5), axis=0, return_index=True, return_inverse=True); weld = weld.ravel()
    p = position[ids[first]].astype(float) * 100
    row = np.zeros(len(p)); np.maximum.at(row, weld, seam - sheet[ids, 1])
    index = np.full(len(position), -1); index[ids] = weld
    tri = index[faces]; tri = tri[(tri >= 0).all(1)]
    pairs = np.unique(np.concatenate([tri[:, [0, 1]], tri[:, [1, 2]], tri[:, [2, 0]], tri[:, [1, 0]], tri[:, [2, 1]], tri[:, [0, 2]]]), axis=0)
    count = np.bincount(pairs[:, 0], minlength=len(p))
    around = lambda x: np.bincount(pairs[:, 0], x[pairs[:, 1]], len(p)) / count

    q = p - middle * 100; angle, radius, height = np.arctan2(q @ f, q @ e), np.hypot(q @ e, q @ f), q @ axis
    out = (q - np.outer(height, axis)) / radius[:, None]
    ring = top * 100 - middle * 100; turn = np.arctan2(ring @ f, ring @ e); o = np.argsort(turn)
    edge = np.interp(angle, turn[o], np.hypot(ring @ e, ring @ f)[o], period=2 * np.pi)
    free = smooth(row / 1.2) * smooth((REACH - row) / 4)  # the seam and the upper sleeve stay

    # first layer hangs from the seam close to the cuff, the outer one folds back over it
    least = edge + .15 + .75 * smooth(row / 5) - .4 * np.maximum(height, 0)
    push = np.maximum(least - radius, 0) * free
    for _ in range(3): push = np.maximum(push, around(push) * free)
    before = len(crossings(p, tri)); left_over = before
    for _ in range(60):
        cut = crossings(p + out * push[:, None], tri); left_over = len(cut)
        if not cut: break
        step = np.zeros(len(p))
        for pair, face in cut:
            outer, inner = (pair, face) if row[pair].mean() > row[face].mean() else (face, pair)
            step[outer] = .06; step[inner] = np.where(radius[inner] + push[inner] > edge[inner] + .15, -.03, 0)
        push = np.clip(push + step * free, 0, None)
        push = np.maximum(.8 * push + .2 * around(push) * free, np.maximum(least - radius, 0) * free)
    p = p + out * push[:, None]
    print("sleeve", left, "moved", int((push > .02).sum()), "most cm", round(push.max(), 2), "crossings", before, "->", left_over)

    moved = push > .02
    n = np.zeros_like(p); flat = np.cross(p[tri[:, 1]] - p[tri[:, 0]], p[tri[:, 2]] - p[tri[:, 0]])
    for k in range(3): np.add.at(n, tri[:, k], flat)
    n /= np.linalg.norm(n, axis=1)[:, None]
    near = moved | (around(moved.astype(float)) > 0); near &= (row > .1) & (row < REACH - .5)
    light = shade[ids[first], 0].astype(float); light = np.where(moved, np.maximum(light, 150 + 75 * smooth(row / 5)), light)
    for _ in range(2): light = np.where(moved, (light + around(light)) / 2, light)
    position[ids] = np.where(moved[weld][:, None], p[weld] / 100, position[ids])
    normal[ids] = np.where(near[weld][:, None], n[weld], normal[ids])
    shade[ids, :3] = np.where(moved[weld][:, None], light[weld][:, None].round(), shade[ids, :3])

box = doc["accessors"][shirt["attributes"]["POSITION"]]
box["min"], box["max"] = position.min(0).tolist(), position.max(0).tolist()
head = json.dumps(doc, separators=(",", ":")).encode(); head += b" " * (-len(head) % 4)
body = bytes(raw[start - 8:])
open(dst, "wb").write(struct.pack("<4sII", b"glTF", 2, 20 + len(head) + len(body)) + struct.pack("<I4s", len(head), b"JSON") + head + body)

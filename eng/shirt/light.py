# leaves only the shirt and half of its triangles; the folds keep the light of the full model
# usage: Blender -b -P light.py -- in.glb out.glb share_of_triangles
import json, struct, sys
import bpy
import numpy as np
from mathutils.kdtree import KDTree

src, dst, share = sys.argv[sys.argv.index("--") + 1:]
raw = open(src, "rb").read()
size = struct.unpack("<I", raw[12:16])[0]
doc = json.loads(raw[20:20 + size])
shirt = next(m for m in doc["meshes"] if m["name"] == "shirt")["primitives"][0]


def view(i):
    a = doc["accessors"][i]
    v = doc["bufferViews"][a["bufferView"]]
    width = {"SCALAR": 1, "VEC2": 2, "VEC3": 3, "VEC4": 4}[a["type"]]
    kind = {5121: "u1", 5123: "<u2", 5125: "<u4", 5126: "<f4"}[a["componentType"]]
    return np.frombuffer(raw, kind, a["count"] * width, 28 + size + v.get("byteOffset", 0) + a.get("byteOffset", 0)).reshape(-1, width)


place, normal, sheet, shade = (view(shirt["attributes"][k]) for k in ("POSITION", "NORMAL", "TEXCOORD_0", "COLOR_0"))
faces = view(shirt["indices"]).reshape(-1, 3).astype(int)

# the panels are sewn into one surface again, so the seams stay closed
_, first, weld = np.unique(np.round(place, 5), axis=0, return_index=True, return_inverse=True)
weld = weld.ravel()
sewn = weld[faces]
good = (sewn[:, 0] != sewn[:, 1]) & (sewn[:, 1] != sewn[:, 2]) & (sewn[:, 0] != sewn[:, 2])
sewn, corners = sewn[good], faces[good].ravel()
mesh = bpy.data.meshes.new("shirt")
mesh.from_pydata(place[first].tolist(), [], sewn.tolist())
assert len(mesh.polygons) == len(sewn)
mesh.uv_layers.new(name="sheet").data.foreach_set("uv", sheet[corners].ravel())
mesh.polygons.foreach_set("use_smooth", np.ones(len(sewn), bool))

less = bpy.data.objects.new("less", mesh)
bpy.context.collection.objects.link(less)
step = less.modifiers.new("fewer", "DECIMATE"); step.ratio = float(share); step.use_collapse_triangulate = True
done = less.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
count = len(done.loops)


def pull(items, name, width, kind="f4"):
    out = np.empty(len(items) * width, kind)
    items.foreach_get(name, out)
    return out.reshape(-1, width)


where = pull(done.loops, "vertex_index", 1, "i4").ravel()
co, own, uv = pull(done.vertices, "co", 3)[where], pull(done.corner_normals, "vector", 3), pull(done.uv_layers["sheet"].data, "uv", 2)
# Every place of the cutting sheet belongs to one layer of cloth, so light and shade are looked up there and never on a neighbour layer.
tree = KDTree(len(sheet))
for i, (u, v) in enumerate(sheet): tree.insert((u, v, 0), i)
tree.balance()
light, tone = own.copy(), np.empty((count, 3), "f4")
for i, (u, v) in enumerate(uv):
    near = tree.find_n((u, v, 0), 3)
    ids = [n[1] for n in near]; weight = np.array([1 / (n[2] + 1e-5) for n in near]); weight /= weight.sum()
    tone[i] = weight @ shade[ids, :3] / 255
    from_sheet = weight @ normal[ids]
    if from_sheet @ own[i] > .8 * np.linalg.norm(from_sheet): light[i] = from_sheet
# buttons and cords share one point of the sheet; the front of the men's shirt is dark only where the placket hides it
x, y = uv[:, 0] * 200, uv[:, 1] * 200
small = (abs(x - 100) < .01) & (y > 150); light[small] = own[small]; tone[small] = .9
if place[:, 1].max() > .7:
    front = (abs(x - 100) < 4.5) & (y > 5) & (y < 52); tone[front] = np.maximum(tone[front], .9)
row = np.hstack([co, light, uv, tone])
key = np.hstack([where[:, None], np.round(row[:, 3:6] * 20), np.round(row[:, 6:8] * 1e4)])
_, one, index = np.unique(key, axis=0, return_index=True, return_inverse=True)
index = index.ravel(); seen = {}; order = []
for i in index:  # corners in the order of use pack better
    if i not in seen: seen[i] = len(order); order.append(one[i])
index = np.array([seen[i] for i in index], "<u2"); row = row[order]
assert len(row) < 65536 and count == len(index)
normals = row[:, 3:6] / np.linalg.norm(row[:, 3:6], axis=1)[:, None]
parts = [row[:, :3].astype("<f4"), normals.astype("<f4"), np.clip(row[:, 6:8], 0, 1).astype("<f4"),
         np.hstack([np.rint(np.clip(row[:, 8:], 0, 1) * 255), np.full((len(row), 1), 255)]).astype("u1"), index]
blob, views, accessors = b"", [], []
for data, kind, code in zip(parts, ("VEC3", "VEC3", "VEC2", "VEC4", "SCALAR"), (5126, 5126, 5126, 5121, 5123)):
    views.append({"buffer": 0, "byteOffset": len(blob), "byteLength": data.nbytes})
    accessors.append({"bufferView": len(views) - 1, "componentType": code, "count": len(data), "type": kind})
    blob += data.tobytes() + b"\0" * (-data.nbytes % 4)
out = {"asset": {"version": "2.0"}, "meshes": [{"name": "shirt", "primitives": [{"attributes": {"POSITION": 0, "NORMAL": 1, "TEXCOORD_0": 2, "COLOR_0": 3}, "indices": 4}]}],
       "accessors": accessors, "bufferViews": views, "buffers": [{"byteLength": len(blob)}]}
head = json.dumps(out).encode(); head += b" " * (-len(head) % 4)
open(dst, "wb").write(struct.pack("<4sII", b"glTF", 2, 28 + len(head) + len(blob)) + struct.pack("<I4s", len(head), b"JSON") + head + struct.pack("<I4s", len(blob), b"BIN\0") + blob)
print("LIGHT", dst, len(sewn), "->", len(index) // 3, "triangles,", len(row), "vertices")

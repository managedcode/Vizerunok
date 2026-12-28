# prep_body.py -- <men|women> : appends the CC0 realistic body (Blender human base meshes), bakes its
# multires level 1, recentres it, measures it and stores skin weights for raising the arms.
# Writes work/<g>_body.blend and work/<g>_body.json. The source file is only read.
import bpy, bmesh, sys, os, json, math, heapq
import numpy as np
from mathutils import Vector, Matrix
HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.environ["BODIES"]  # human_base_meshes_bundle.blend
which = sys.argv[sys.argv.index("--") + 1]
name = "GEO-body_male_realistic" if which == "men" else "GEO-body_female_realistic"
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
with bpy.data.libraries.load(SRC, link=False) as (df, dt):
    dt.objects = [name, name + ".eye.L", name + ".eye.R"]
src, eyeL, eyeR = dt.objects
for o in dt.objects:
    sc.collection.objects.link(o)
bpy.context.view_layer.update()
x0 = src.matrix_world.translation.x

def baked(o, level):
    for m in o.modifiers:
        if m.type == 'MULTIRES':
            m.levels = level
    dg = bpy.context.evaluated_depsgraph_get(); dg.update()
    me = bpy.data.meshes.new_from_object(o.evaluated_get(dg), preserve_all_data_layers=True, depsgraph=dg)
    me.transform(o.matrix_world); me.transform(__import__('mathutils').Matrix.Translation((-x0, 0, 0)))
    return me

full = bpy.data.objects.new("BodyFull", baked(src, 1)); sc.collection.objects.link(full)
base = bpy.data.objects.new("BodyBase", baked(src, 0)); sc.collection.objects.link(base)
eyes = []
for e, nm in ((eyeL, "EyeL"), (eyeR, "EyeR")):
    eo = bpy.data.objects.new(nm, baked(e, 0)); sc.collection.objects.link(eo); eyes.append(eo)
for o in (src, eyeL, eyeR):
    bpy.data.objects.remove(o)

ARM = set([20, 21, 11, 12, 9, 10]) | set(range(64, 104))
UPPER, FORE, HAND = {20, 21}, {11, 12}, set([9, 10]) | set(range(64, 104))


def arm_weights(ob, BL=0.11):
    """Vertex groups armL / armR: 0 on the torso, 1 on the arm, blended over BL metres (measured along the skin)."""
    me = ob.data; n = len(me.vertices)
    co = np.zeros(n * 3); me.vertices.foreach_get("co", co); co = co.reshape(-1, 3)
    fs = np.array([d.value for d in me.attributes['.sculpt_face_set'].data])
    vset = [set() for _ in range(n)]
    for p in me.polygons:
        for v in p.vertices:
            vset[v].add(int(fs[p.index]))
    is_arm = np.array([len(s_ & ARM) > 0 and len(s_ - ARM) == 0 for s_ in vset])
    on_border = np.array([len(s_ & ARM) > 0 and len(s_ - ARM) > 0 for s_ in vset])
    adj = [[] for _ in range(n)]
    for e in me.edges:
        a, b = e.vertices
        l = float(np.linalg.norm(co[a] - co[b]))
        adj[a].append((b, l)); adj[b].append((a, l))
    dist = np.full(n, 1e9); pq = []
    for i in np.where(on_border)[0]:
        dist[i] = 0.0; heapq.heappush(pq, (0.0, int(i)))
    while pq:
        d, i = heapq.heappop(pq)
        if d > dist[i] or d > 0.30:
            continue
        for j, l in adj[i]:
            if (is_arm[j] or on_border[j]) and d + l < dist[j]:
                dist[j] = d + l; heapq.heappush(pq, (d + l, j))
    u = np.clip(dist / BL, 0, 1); w = u * u * (3 - 2 * u)
    w[~(is_arm | on_border)] = 0.0
    for side, nm in ((1, "armL"), (-1, "armR")):
        vg = ob.vertex_groups.new(name=nm)
        for i in np.where((w > 0) & (co[:, 0] * side > 0))[0]:
            vg.add([int(i)], float(w[i]), 'REPLACE')
    return co, vset

arm_weights(base)
co, vset = arm_weights(full)
me = full.data
n = len(me.vertices)

# ---- measurements (wearer's left arm, +x)
def verts_of(sets, side=1):
    return np.array([i for i in range(n) if (vset[i] & sets) and co[i, 0] * side > 0])
def axis_line(idx, lo=0.15, hi=0.85):
    P = co[idx]; c = P.mean(axis=0)
    _, _, vt = np.linalg.svd(P - c); a = vt[0]
    if a[2] > 0: a = -a
    s = (P - c) @ a; smin, smax = s.min(), s.max()
    cs = []
    for k in np.linspace(smin + lo * (smax - smin), smin + hi * (smax - smin), 8):
        sel = np.abs(s - k) < 0.012
        if sel.sum() > 6:
            q = P[sel]; cc = q.mean(axis=0); cs.append((cc, float(np.linalg.norm(q - cc - np.outer((q - cc) @ a, a), axis=1).mean())))
    return a, cs
ua, ucs = axis_line(verts_of(UPPER), 0.45, 0.95)
fa, fcs = axis_line(verts_of(FORE), 0.08, 0.92)
hidx = verts_of(HAND)
# shoulder joint: upper-arm axis line extended up to the height of the armpit top + a bit
p0 = ucs[0][0]; 
top_z = co[verts_of(UPPER)][:, 2].max()
zj = top_z - 0.045
J = p0 + ua * ((zj - p0[2]) / ua[2])
elbow = ucs[-1][0] + ua * 0.0
wrist = fcs[-1][0]
# closer estimates of elbow and wrist: intersection region of the two axes / end of forearm set
fs_pts = co[verts_of(FORE)]
sproj = (fs_pts - fcs[0][0]) @ fa
wrist = fcs[0][0] + fa * sproj.max(); elbow = fcs[0][0] + fa * sproj.min()
hand_end = co[hidx][np.argmin(co[hidx][:, 2])]
def ring(center, axis, rad=0.09, slab=0.008, idx=None):
    P = co if idx is None else co[idx]
    d = (P - center) @ axis
    sel = (np.abs(d) < slab) & (np.linalg.norm(P - center, axis=1) < rad)
    q = P[sel] - center; q = q - np.outer(q @ axis, axis)
    if len(q) < 6: return 0.0, 0.0
    e1 = np.cross(axis, [0, 1, 0]); e1 /= np.linalg.norm(e1); e2 = np.cross(axis, e1)
    xy = np.c_[q @ e1, q @ e2]
    ang = np.arctan2(xy[:, 1], xy[:, 0]); o = np.argsort(ang); xy = xy[o]
    # convex hull perimeter
    pts = sorted(map(tuple, xy))
    def half(pts):
        h = []
        for p in pts:
            while len(h) >= 2 and (h[-1][0]-h[-2][0])*(p[1]-h[-2][1]) - (h[-1][1]-h[-2][1])*(p[0]-h[-2][0]) <= 0: h.pop()
            h.append(p)
        return h
    hull = half(pts)[:-1] + half(pts[::-1])[:-1]
    per = sum(math.dist(hull[i], hull[(i+1) % len(hull)]) for i in range(len(hull)))
    return per, float(np.linalg.norm(xy, axis=1).mean())
arm_r = []
for cset, a in ((ucs, ua), (fcs, fa)):
    for c, r in cset:
        per, rm = ring(c, a)
        arm_r.append((float(np.linalg.norm(c - J)), per, rm))
torso_idx = np.array([i for i in range(n) if not (vset[i] & ARM)])
def girth_z(z, ymin=-9, xmax=9):
    P = co[torso_idx]; sel = (np.abs(P[:, 2] - z) < 0.008) & (P[:, 1] > ymin) & (np.abs(P[:, 0]) < xmax)
    q = P[sel][:, :2]
    if len(q) < 8: return None
    pts = sorted(map(tuple, q))
    def half(pts):
        h = []
        for p in pts:
            while len(h) >= 2 and (h[-1][0]-h[-2][0])*(p[1]-h[-2][1]) - (h[-1][1]-h[-2][1])*(p[0]-h[-2][0]) <= 0: h.pop()
            h.append(p)
        return h
    hull = half(pts)[:-1] + half(pts[::-1])[:-1]
    per = sum(math.dist(hull[i], hull[(i+1) % len(hull)]) for i in range(len(hull)))
    return dict(z=round(z, 3), girth=round(per, 3), xmax=round(float(np.abs(q[:, 0]).max()), 3), yfront=round(float(q[:, 1].min()), 3), yback=round(float(q[:, 1].max()), 3))
M = dict(garment=which, height=float(co[:, 2].max()), J=[float(x) for x in J], upper_axis=[float(x) for x in ua], fore_axis=[float(x) for x in fa],
         elbow=[float(x) for x in elbow], wrist=[float(x) for x in wrist], hand_end=[float(x) for x in hand_end],
         abduction_deg=math.degrees(math.atan2(ua[0], -ua[2])), arm_sections=[(round(a, 3), round(b, 3), round(c, 3)) for a, b, c in arm_r],
         upper_len=float(np.linalg.norm(elbow - J)), fore_len=float(np.linalg.norm(wrist - elbow)),
         wrist_girth=ring(wrist - fa * 0.01, fa, 0.06)[0], hand_girth_max=max(ring(wrist + fa * k, fa, 0.09, 0.008, hidx)[0] for k in (0.03, 0.05, 0.07, 0.09)),
         slices=[girth_z(z) for z in np.arange(0.70, 1.44, 0.04)],
         neck=[girth_z(z, ymin=-0.085, xmax=0.09) for z in np.arange(1.36, 1.52, 0.02)],
         tris=dict(full=int(sum(len(p.vertices) - 2 for p in me.polygons)), base=int(sum(len(p.vertices) - 2 for p in base.data.polygons))))
json.dump(M, open(os.path.join(HERE, "work", which + "_body.json"), "w"), indent=1)
for k in ("height", "J", "abduction_deg", "upper_len", "fore_len", "elbow", "wrist", "hand_end", "wrist_girth", "hand_girth_max", "arm_sections", "tris"):
    print("MEAS", k, M[k] if not isinstance(M[k], float) else round(M[k], 3))
for s in M["slices"]: print("SLICE", s)
for s in M["neck"]: print("NECK", s)
# level 0 against level 1: how far is the base cage from the subdivided surface?
from mathutils.bvhtree import BVHTree
bm = bmesh.new(); bm.from_mesh(me); bvh = BVHTree.FromBMesh(bm)
dd = np.array([bvh.find_nearest(v.co)[3] for v in base.data.vertices])
print("MEAS base-vs-level1 distance mean %.4f p95 %.4f max %.4f" % (dd.mean(), np.percentile(dd, 95), dd.max()))
bm.free()
# plain clothes below the shirt: built now, because the shirt has to drape over them
sys.path.insert(0, HERE)
import person2
zc = float(co[(np.abs(co[:, 0]) < 0.012) & (co[:, 1] > -0.02) & (co[:, 2] > 0.6) & (co[:, 2] < 0.95)][:, 2].min())
M["crotch_z"] = zc
if which == "men":
    tr = person2.make_trousers_straight(full, 0.60, 0.97, zc)
else:
    tr = person2.make_skirt(full, 0.58, 0.95)
print("MEAS clothes tris", sum(len(p.vertices) - 2 for p in tr.data.polygons), "crotch z %.3f" % zc)
# invisible rests for the cuffs: a short disc round each wrist, just above the hand
for side, nm in ((1, "StopL"), (-1, "StopR")):
    bm_ = bmesh.new()
    axis = Vector(fa); c = Vector(wrist) + axis * 0.008
    Mx = Matrix.Translation(c) @ axis.to_track_quat('Z', 'Y').to_matrix().to_4x4()
    bmesh.ops.create_cone(bm_, cap_ends=True, cap_tris=False, segments=28, radius1=0.047, radius2=0.047, depth=0.008, matrix=Mx)
    if side < 0:
        for v in bm_.verts:
            v.co.x = -v.co.x
        bmesh.ops.reverse_faces(bm_, faces=bm_.faces)
    sm = bpy.data.meshes.new(nm); bm_.to_mesh(sm); bm_.free()
    so = bpy.data.objects.new(nm, sm); sc.collection.objects.link(so)
person2.close_lids(base, [np.array(e.data.vertices[0].co) * 0 + np.mean([v.co[:] for v in e.data.vertices], axis=0) for e in eyes], 0.0117)
json.dump(M, open(os.path.join(HERE, "work", which + "_body.json"), "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "work", which + "_body.blend"))

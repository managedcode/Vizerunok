# check2.py -- <men|women> : looks for cloth cutting through the visible person in out/<g>.blend
import bpy, bmesh, sys, os
import numpy as np
from mathutils.bvhtree import BVHTree
HERE = os.path.dirname(os.path.abspath(__file__))
g = sys.argv[sys.argv.index("--") + 1]
bpy.ops.wm.open_mainfile(filepath=os.path.join(HERE, "out", g + ".blend"))
ob = {n: bpy.data.objects[n] for n in ("shirt", "body", "clothes")}
def tree(o):
    bm = bmesh.new(); bm.from_mesh(o.data); bm.normal_update(); t = BVHTree.FromBMesh(bm); return t
for name in ("body", "clothes"):
    t = tree(ob[name]); inside = 0; close = 0; worst = 0.0
    for v in ob["shirt"].data.vertices:
        loc, nrm, idx, d = t.find_nearest(v.co, 0.02)
        if loc is None: continue
        s = (v.co - loc).dot(nrm)
        if s < -0.0005 and d < 0.015: inside += 1; worst = max(worst, -s)
        elif d < 0.0015: close += 1
    print("CHECK %s: shirt vertices inside the %s: %d (deepest %.1f mm), nearer than 1.5 mm: %d of %d" % (g, name, inside, worst * 1000, close, len(ob["shirt"].data.vertices)))
ts = tree(ob["shirt"]); poke = 0
for v in ob["body"].data.vertices:
    loc, nrm, idx, d = ts.find_nearest(v.co, 0.004)
    if loc is not None and d < 0.0012: poke += 1
print("CHECK %s: body vertices lying within 1.2 mm of the shirt surface: %d of %d" % (g, poke, len(ob["body"].data.vertices)))
for n, o in ob.items():
    me = o.data; co = np.array([v.co[:] for v in me.vertices])
    print("CHECK %s %-7s tris %6d  x[%.3f %.3f] height[%.3f %.3f] depth[%.3f %.3f]  colour attr %s  uv layers %d" % (
        g, n, sum(len(p.vertices) - 2 for p in me.polygons), co[:, 0].min(), co[:, 0].max(), co[:, 2].min(), co[:, 2].max(), co[:, 1].min(), co[:, 1].max(),
        [(a.name, a.data_type, a.domain) for a in me.color_attributes], len(me.uv_layers)))

# build2.py -- <men|women> : collision body (real body, arms lifted) + arranged panels -> work/<g>_s0.blend
import bpy, bmesh, sys, os, json, math
import numpy as np
from mathutils import Vector
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE); sys.path.insert(1, os.path.dirname(HERE))
import gl, patterns2, body2
from gl import Garment

which = sys.argv[sys.argv.index("--") + 1]
P = patterns2.PARAMS[which]
bpy.ops.wm.open_mainfile(filepath=os.path.join(HERE, "work", which + "_body.blend"))
sc = bpy.context.scene
M = body2.load_meas(which)
full = bpy.data.objects["BodyFull"]
body = full.copy(); body.data = full.data.copy(); body.name = "Body"; sc.collection.objects.link(body)
# collider: no shins / feet, no head above the jaw (the chin stays: the collar has to pass under it)
bm = bmesh.new(); bm.from_mesh(body.data)
fsl = bm.faces.layers.int.get('.sculpt_face_set')
HEAD = {17, 22, 2, 3, 4, 5, 7, 8}
def gone(f):
    c = f.calc_center_median()
    return c.z < 0.42 or (f[fsl] in HEAD and c.z > P.get('neck_top', 1.52))
kill = [f for f in bm.faces if gone(f)]
bmesh.ops.delete(bm, geom=kill, context='FACES')
bm.to_mesh(body.data); bm.free()
for p in body.data.polygons:
    p.use_smooth = True
# 1. the final arm angle (P['pose'] degrees from the body's own A-pose) becomes the collider's rest shape
skin = body2.Skin(body, M["J"])
skin.pose(P.get('pose', 0.0))
# 2. open the armpit of the collider only (this part of the body is never shown): where arm and ribcage
# face each other closer than GAP, both give way, so that cloth is not trapped in a closed crease
from mathutils.bvhtree import BVHTree
GAP = 0.036
bm = bmesh.new(); bm.from_mesh(body.data); bm.normal_update(); bm.faces.ensure_lookup_table()
fsl = bm.faces.layers.int.get('.sculpt_face_set')
ARMS = {20, 21, 11, 12}
def tree(pred):
    vs = [v.co.copy() for v in bm.verts]
    return BVHTree.FromPolygons(vs, [[v.index for v in f.verts] for f in bm.faces if pred(f)])
t_arm = tree(lambda f: f[fsl] in ARMS); t_tor = tree(lambda f: f[fsl] not in ARMS and f[fsl] not in (9, 10) and not (64 <= f[fsl] <= 103))
moves = {}
for v in bm.verts:
    if not (0.95 < v.co.z < 1.33) or abs(v.co.x) < 0.10:
        continue
    is_arm = all(f[fsl] in ARMS for f in v.link_faces)
    is_tor = all(f[fsl] not in ARMS for f in v.link_faces)
    if not (is_arm or is_tor):
        continue
    loc, nrm, idx, d = (t_tor if is_arm else t_arm).find_nearest(v.co, GAP)
    if loc is not None and d < GAP and (loc - v.co).dot(v.normal) > 0:
        moves[v] = v.normal * (-(GAP - d) / 2)
for v, m_ in moves.items():
    v.co += m_
for _ in range(3):      # relax the moved patch a little
    new = {v: sum((e.other_vert(v).co for e in v.link_edges), Vector()) / len(v.link_edges) for v in moves}
    for v, c in new.items():
        v.co = v.co * 0.5 + c * 0.5
print("armpit opened: %d collider vertices moved, largest %.1f mm" % (len(moves), 1000 * max((m_.length for m_ in moves.values()), default=0)))
bm.to_mesh(body.data); bm.free()
tr = bpy.data.objects.get("Trousers")
if tr is not None:
    tr.modifiers.new("Collision", 'COLLISION')
    tr.collision.thickness_outer = 0.002; tr.collision.thickness_inner = 0.02; tr.collision.cloth_friction = 8.0
body.modifiers.new("Collision", 'COLLISION')
body.collision.thickness_outer = 0.002; body.collision.thickness_inner = 0.02
body.collision.cloth_friction = 8.0; body.collision.damping = 0.3
if P.get('cuff_stops', False):          # optional rests under the cuffs (they tended to snag; sleeve length does the job)
    for nm in ("StopL", "StopR"):
        so = bpy.data.objects[nm]
        so.modifiers.new("Collision", 'COLLISION'); so.collision.thickness_outer = 0.002; so.collision.cloth_friction = 0.0
for o in bpy.data.objects:
    if o != body and o.name not in ("Trousers", "StopL", "StopR"):
        o.hide_render = True; o.hide_viewport = True
skin.rebase()                       # carved, final-pose collider = rest
skin.pose(P['lift'])                # lifted for sewing
body2.pose_stops(M["J"], P.get('pose', 0.0) + P['lift'])
arm = body2.ArmLine(M)
M_L = body2.raise_matrix(M["J"], P.get('pose', 0.0) + P['lift'], 1)
bmf = bmesh.new(); bmf.from_mesh(full.data); bmesh.ops.recalc_face_normals(bmf, faces=bmf.faces); bmf.normal_update()
P['_bvh'] = BVHTree.FromBMesh(bmf)          # the true body in its own pose: neck and collar do not move with the arms
g = Garment(which)
patterns2.BUILDERS[which](g, P, arm, M_L)
ob = g.build_object()
bmf.free(); del P['_bvh']
ob["garment"] = which
# cuffs are carried by the wrists: their place on the un-lifted arm is stored per vertex
n_ = len(ob.data.vertices)
prest = np.zeros((n_, 3)); pside = np.zeros(n_, np.int32)
for p_ in g.panels:
    rk = getattr(p_, 'rest_k', None)
    if rk is not None:
        for k_ in range(len(p_.v)):
            prest[p_.off + k_] = rk(k_)[:]; pside[p_.off + k_] = 1 if p_.name.endswith('_L') else -1
ob.data.attributes.new("pin_rest", 'FLOAT_VECTOR', 'POINT').data.foreach_set("vector", prest.ravel())
ob.data.attributes.new("pin_side", 'INT', 'POINT').data.foreach_set("value", pside)
me = ob.data
print("BUILD", which, "cloth verts", len(me.vertices), "tris", sum(len(p.vertices) - 2 for p in me.polygons),
      "seam edges", len(json.loads(ob["seams"])), "| collider tris", sum(len(p.vertices) - 2 for p in body.data.polygons))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "work", which + "_s0.blend"))

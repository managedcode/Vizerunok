# sim2.py -- <women|men> <state_in> <state_out> <stage> [key=value ...]   (v2: real bodies, arms lifted by skinning)
# Runs one cloth-simulation stage starting from work/<g>_<state_in>.blend and stores the
# resulting vertex positions (as the new start shape) in work/<g>_<state_out>.blend.
import bpy, sys, os, math, json, time
import numpy as np
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE); sys.path.insert(1, os.path.dirname(HERE))
import gl, patterns2 as patterns, body2

argv = sys.argv[sys.argv.index("--") + 1:]
which, s_in, s_out, stage = argv[:4]
P = patterns.PARAMS[which]
A0, A1 = P['lift'], 0.0      # degrees the arms are lifted above the body's own A-pose

BASE = dict(frames=40, arm=(A0, A0), gravity=(1.0, 1.0), sew_max=5.0, selfc=False,
            quality=10, mass=0.20, tension=30.0, compression=10.0, shear=3.0, bending=0.5,
            t_damp=8.0, b_damp=0.5, air=1.0, dist=0.003, self_dist=0.002, friction=6.0,
            body_friction=8.0, cq=3, time_scale=1.0, band_stiff=1.0)
AH = A0 / 2
STAGES = {
    # close the seams with the arms lifted and almost no gravity
    'sew':     dict(frames=30, gravity=(0.02, 0.15), sew_max=2.0, air=4.0, t_damp=15.0, body_friction=2.0),
    'sew2':    dict(frames=20, gravity=(0.15, 0.3), sew_max=15.0, air=4.0, t_damp=15.0, body_friction=2.0),
    'hang':    dict(frames=30, gravity=(0.3, 1.0), sew_max=40.0, air=2.0, body_friction=6.0),
    # arms come down to the final pose in two runs
    'lower1':  dict(frames=35, arm=(A0, AH), sew_max=80.0, selfc=True, air=1.5, body_friction=6.0),
    'lower2':  dict(frames=35, arm=(AH, A1), sew_max=80.0, selfc=True, air=1.5, body_friction=6.0),
    # a little extra weight draws the folds long, then it settles
    'comb':    dict(frames=30, arm=(A1, A1), gravity=(1.3, 1.0), sew_max=150.0, selfc=True, air=2.0, body_friction=5.0),
    'settle1': dict(frames=40, arm=(A1, A1), sew_max=150.0, selfc=True, air=1.0, body_friction=8.0),
    'settle2': dict(frames=40, arm=(A1, A1), sew_max=150.0, selfc=True, air=1.0, body_friction=8.0),
}
S = dict(BASE); S.update(STAGES.get(stage, {}))
S['band_stiff'] = float(P.get('band_stiff', 1.0))
S.update(P.get('cloth', {}))
TILT = P.get('tilt', (0.0, 0.0)) if stage == 'lower2' else (0.0, 0.0)
for kv in argv[4:]:
    k, v = kv.split("=")
    old = S[k]
    if isinstance(old, tuple):
        S[k] = tuple(float(x) for x in v.split(","))
    elif isinstance(old, bool):
        S[k] = v in ("1", "true", "True")
    elif isinstance(old, int):
        S[k] = int(v)
    else:
        S[k] = float(v)
print("STAGE", stage, json.dumps(S))

bpy.ops.wm.open_mainfile(filepath=os.path.join(HERE, "work", "%s_%s.blend" % (which, s_in)))
sc = bpy.context.scene
gar = next(o for o in bpy.data.objects if "garment" in o.keys())
for m in list(gar.modifiers):
    gar.modifiers.remove(m)
me = gar.data
seams = json.loads(gar["seams"])
panels = json.loads(gar["panels"])

# vertex groups: stiffer bands (neck band / collar / cuffs), and no self collision near gathers
def vgroup(name, weights):
    vg = gar.vertex_groups.get(name)
    if vg:
        gar.vertex_groups.remove(vg)
    vg = gar.vertex_groups.new(name=name)
    for i, w in weights.items():
        vg.add([i], w, 'REPLACE')
    return vg
byname = json.loads(gar["seams_by_name"])
panel_of = {}
for k, p in enumerate(panels):
    for i in range(p['off'], p['off'] + p['n']):
        panel_of[i] = p['name']
band = lambda i: panel_of[i].startswith(('cuff', 'neckband', 'collar'))
# structural-stiffness weights: 1 = interfaced bands (keep their length), 0.2 = ordinary cloth,
# 0 = the few rows that are gathered into a band (they give way in-plane, like tiny real gathers)
BT = float(P.get('band_tension', 8.0))       # bands are this many times 'tension' stiff, so that they keep their length
W_CLOTH = 1.44 / (BT - 0.8)                   # weight of ordinary cloth: gives it 2.24 x 'tension' and 'compression'
adj = {}
for e in me.edges:
    a, b = e.vertices
    adj.setdefault(a, []).append(b); adj.setdefault(b, []).append(a)
sew_set = set(tuple(sorted(s_)) for s_ in seams)
dist = {}
front = []
for nm in P.get('gathered', ()):
    for a, b in byname.get(nm, []):
        for i in (a, b):
            if not band(i) and i not in dist:
                dist[i] = 0; front.append(i)
while front:
    nxt = []
    for i in front:
        if dist[i] >= 5:
            continue
        for j in adj.get(i, []):
            if tuple(sorted((i, j))) in sew_set or j in dist or band(j):
                continue
            dist[j] = dist[i] + 1; nxt.append(j)
    front = nxt
stay = set()
for nm in ('neck',):
    for a_, b_ in byname.get(nm, []):
        stay.add(a_); stay.add(b_)
stiff = {}; noself = {}; bendw = {}
for i in range(len(me.vertices)):
    if i in stay and not band(i) and 'neck' not in P.get('gathered', ()):
        stiff[i] = 1.0; noself[i] = 1.0
    elif band(i):
        stiff[i] = 1.0; noself[i] = 1.0; bendw[i] = 1.0
    else:
        d = dist.get(i, 99)
        stiff[i] = W_CLOTH * min(1.0, max(0.0, (d - 2) / 3.0))
        if d <= 5:
            noself[i] = 1.0
seamverts = set()
for a, b in seams:
    seamverts.add(a); seamverts.add(b)
for i in seamverts:
    noself[i] = 1.0
vgroup("stiff", stiff); vgroup("noself", noself); vgroup("bendw", bendw)
JJ0 = body2.load_meas(which)["J"]
# bands are held in place (collar / neck band on the neck, cuffs on the wrists); cloth is sewn to them
PIN = bool(P.get('neck'))
pinw = {i: 1.0 for i in range(len(me.vertices)) if band(i)} if PIN else {}
vgroup("pin", pinw)
n_all = len(me.vertices)
pside = np.zeros(n_all, np.int32); prest = np.zeros(n_all * 3)
if PIN and "pin_side" in me.attributes:
    me.attributes["pin_side"].data.foreach_get("value", pside); me.attributes["pin_rest"].data.foreach_get("vector", prest)
prest = prest.reshape(-1, 3)
kbB = me.shape_keys.key_blocks["Basis"]
base_co = np.zeros(n_all * 3); kbB.data.foreach_get("co", base_co); base_co = base_co.reshape(-1, 3)

from mathutils import Matrix
HOOKS = {}
if PIN and pside.any():
    # the stored place of the cuffs is on the un-lifted arm; two hook objects carry them with the wrists.
    # (Editing the cloth mesh itself every frame would restart the simulation.)
    for side in (1, -1):
        sel = pside == side
        base_co[sel] = prest[sel]
    kbB.data.foreach_set("co", base_co.ravel()); me.vertices.foreach_set("co", base_co.ravel()); me.update()
    for side, nm in ((1, "HookL"), (-1, "HookR")):
        e = bpy.data.objects.get(nm) or bpy.data.objects.new(nm, None)
        if nm not in sc.collection.objects:
            sc.collection.objects.link(e)
        vgroup("g" + nm, {int(i): 1.0 for i in np.where(pside == side)[0]})
        hm = gar.modifiers.new(nm, 'HOOK'); hm.object = e; hm.vertex_group = "g" + nm
        hm.falloff_type = 'NONE'; hm.strength = 1.0; hm.matrix_inverse = Matrix.Identity(4)
        HOOKS[side] = e

def carry_cuffs(deg):
    """Move the pinned cuff vertices with the wrists (deg = arm angle above the body's own pose)."""
    for side, e in HOOKS.items():
        e.matrix_world = body2.raise_matrix(JJ0, deg, side)

body = bpy.data.objects["Body"]
body.collision.cloth_friction = S['body_friction']
tr_ = bpy.data.objects.get("Trousers")
if tr_ is not None and tr_.collision:
    tr_.collision.cloth_friction = min(3.0, S['body_friction'])       # the hem slides freely over the clothes below
JJ = body2.load_meas(which)["J"]
skin = body2.Skin(body, JJ)
POSE0 = P.get('pose', 0.0)

m = gar.modifiers.new("Cloth", 'CLOTH')
cs = m.settings; cc = m.collision_settings
cs.quality = S['quality']; cs.mass = S['mass']; cs.time_scale = S['time_scale']
cs.bending_model = 'ANGULAR'
cs.tension_stiffness = S['tension']; cs.compression_stiffness = S['compression']
cs.shear_stiffness = S['shear']; cs.bending_stiffness = S['bending']
cs.tension_damping = S['t_damp']; cs.compression_damping = S['t_damp']; cs.shear_damping = S['t_damp']
cs.bending_damping = S['b_damp']; cs.air_damping = S['air']
cs.use_sewing_springs = True; cs.sewing_force_max = S['sew_max']
if PIN:
    cs.vertex_group_mass = "pin"; cs.pin_stiffness = 1.0
cs.rest_shape_key = me.shape_keys.key_blocks["flat"]
if S['band_stiff'] > 1.0:
    cs.vertex_group_bending = "bendw"; cs.bending_stiffness_max = S['bending'] * S['band_stiff']
# stiffness = min + weight * (max - min): cloth (w 0.2) gets 'tension' / 'compression', bands (w 1) are
# far stiffer so they keep their length, gathered rows (w 0) compress freely
cs.vertex_group_structural_stiffness = "stiff"
cs.tension_stiffness = S['tension'] * 0.8
# bands must not stretch at all: far stiffer than the cloth; the cloth weight keeps cloth itself near 2 x 'tension'
cs.tension_stiffness_max = S['tension'] * BT
cs.compression_stiffness = 1.0
cs.compression_stiffness_max = 1.0 + (S['compression'] - 1.0) / W_CLOTH
cc.use_collision = True; cc.distance_min = S['dist']; cc.collision_quality = S['cq']
cc.friction = S['body_friction']; cs.collider_friction = 0.0      # one friction value for every collider: the cloth's own
cc.use_self_collision = S['selfc']; cc.self_distance_min = S['self_dist']; cc.self_friction = 2.0
cc.vertex_group_self_collisions = "noself"
N = S['frames']
m.point_cache.frame_start = 1; m.point_cache.frame_end = N + 10
sc.frame_start = 1; sc.frame_end = N + 10

def gaps():
    dg = bpy.context.evaluated_depsgraph_get()
    ev = gar.evaluated_get(dg).data
    co = np.zeros(len(ev.vertices) * 3); ev.vertices.foreach_get("co", co); co = co.reshape(-1, 3)
    a = np.array(seams)
    d = np.linalg.norm(co[a[:, 0]] - co[a[:, 1]], axis=1)
    return co, d

t0 = time.time()
skin.pose(S['arm'][0]); body2.pose_stops(JJ, POSE0 + S['arm'][0]); carry_cuffs(POSE0 + S['arm'][0])
sc.gravity = (0, 0, -9.81 * S['gravity'][0])
sc.frame_set(1)
for f in range(2, N + 2):
    u = (f - 1) / N
    us = u * u * (3 - 2 * u)
    lift_now = S['arm'][0] + (S['arm'][1] - S['arm'][0]) * us
    skin.pose(lift_now); body2.pose_stops(JJ, POSE0 + lift_now); carry_cuffs(POSE0 + lift_now)
    gk = 9.81 * (S['gravity'][0] + (S['gravity'][1] - S['gravity'][0]) * u)
    tl = math.sin(math.pi * u)        # sideways pull fades in and out: breaks the perfect symmetry
    sc.gravity = (gk * TILT[0] * tl, gk * TILT[1] * tl, -gk)
    sc.frame_set(f)
    if f % 10 == 1 or f == N + 1:
        co, d = gaps()
        print("  f%3d  %.1fs  seam gap mean %.4f max %.4f  z[%.3f %.3f] nan=%s" % (
            f, time.time() - t0, d.mean(), d.max(), co[:, 2].min(), co[:, 2].max(), bool(np.isnan(co).any())), flush=True)

co, d = gaps()
for nm, prs in byname.items():
    a = np.array(prs); dd = np.linalg.norm(co[a[:, 0]] - co[a[:, 1]], axis=1)
    if dd.max() > 0.004:
        print("  open seam %-12s mean %.4f max %.4f" % (nm, dd.mean(), dd.max()))
kb = me.shape_keys.key_blocks["Basis"]
kb.data.foreach_set("co", co.ravel())
gar.modifiers.remove(m)
me.vertices.foreach_set("co", co.ravel())
me.update()
gar["stage"] = stage
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "work", "%s_%s.blend" % (which, s_out)))
print("DONE %s -> %s  %.1fs  gap mean %.4f max %.4f" % (stage, s_out, time.time() - t0, d.mean(), d.max()))

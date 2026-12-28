# finish2.py -- <men|women> <state> [--preview]
# Shirt: weld seams, smooth, placket / buttons or cord. Person: visible skin only, plain clothes below the hem.
# Ambient occlusion of everything together into vertex colours. Writes work/<g>_fin.blend and, unless
# --preview, out/<g>.glb (meshes shirt, body, clothes), out/<g>.blend and out/<g>.zones.json.
import bpy, bmesh, sys, os, math, json, time
import numpy as np
from mathutils import Vector, Matrix
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE); sys.path.insert(1, os.path.dirname(HERE))
import gl, patterns2, body2, person2
import details as D1
ATLAS = gl.ATLAS

argv = sys.argv[sys.argv.index("--") + 1:]
which, state = argv[0], argv[1]
preview = "--preview" in argv
P = patterns2.PARAMS[which]
t00 = time.time()
bpy.ops.wm.open_mainfile(filepath=os.path.join(HERE, "work", "%s_%s.blend" % (which, state)))
sc = bpy.context.scene
gar = next(o for o in bpy.data.objects if "garment" in o.keys())
for m in list(gar.modifiers):
    gar.modifiers.remove(m)
me = gar.data
seams = json.loads(gar["seams"]); panels = json.loads(gar["panels"])
pidx = {p['name']: k for k, p in enumerate(panels)}; pan = {p['name']: p for p in panels}
n0 = len(me.vertices)
co = np.zeros(n0 * 3); me.shape_keys.key_blocks["Basis"].data.foreach_get("co", co)
gar.shape_key_clear(); me.vertices.foreach_set("co", co); me.update()

# ---------------------------------------------------------------- weld seams
parent = list(range(n0))
def find(i):
    while parent[i] != i:
        parent[i] = parent[parent[i]]; i = parent[i]
    return i
for a, b in seams:
    ra, rb = find(a), find(b)
    if ra != rb:
        parent[rb] = ra
bm = bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table()
vp = bm.verts.layers.int.new("panel_v")
for k, p in enumerate(panels):
    for i in range(p['off'], p['off'] + p['n']):
        bm.verts[i][vp] = k
fp = bm.faces.layers.int.new("panel_f")
for f in bm.faces:
    f[fp] = f.verts[0][vp]
members = {}
for i in range(n0):
    members.setdefault(find(i), []).append(i)
tmap = {}
for r, mem in members.items():
    if len(mem) > 1:
        bm.verts[r].co = sum((bm.verts[i].co for i in mem), Vector()) / len(mem)
        for i in mem:
            if i != r:
                tmap[bm.verts[i]] = bm.verts[r]
bmesh.ops.weld_verts(bm, targetmap=tmap)
for e in [e for e in bm.edges if not e.link_faces]:
    bm.edges.remove(e)
for v in [v for v in bm.verts if not v.link_faces]:
    bm.verts.remove(v)
bmesh.ops.recalc_face_normals(bm, faces=bm.faces)

def taubin(bm, iters, lam=0.5, mu=-0.53):
    bm.verts.ensure_lookup_table(); bm.verts.index_update()
    nb = [[e.other_vert(v).index for e in v.link_edges if (e.is_boundary or not v.is_boundary)] for v in bm.verts]
    X = np.array([v.co[:] for v in bm.verts])
    idx = np.concatenate([np.array(n, int) for n in nb]); cnt = np.array([len(n) for n in nb]); starts = np.r_[0, np.cumsum(cnt)[:-1]]
    for _ in range(iters):
        for f in (lam, mu):
            X = X + f * (np.add.reduceat(X[idx], starts, axis=0) / cnt[:, None] - X)
    for v, x in zip(bm.verts, X):
        v.co = x
taubin(bm, int(P.get('smooth_iters', 4)))
if sum(f.normal.y for f in bm.faces if f[fp] == pidx['front']) > 0:
    for f in bm.faces:
        f.normal_flip()
bm.normal_update()
uvl = bm.loops.layers.uv.active
bad = sum(1 for f in bm.faces if sum(l[uvl].uv.x * l.link_loop_next[uvl].uv.y - l.link_loop_next[uvl].uv.x * l[uvl].uv.y for l in f.loops) < 0)
print("UV mirrored faces: %d of %d" % (bad, len(bm.faces)))

def pfaces(name):
    return [f for f in bm.faces if f[fp] == pidx[name]]
def flat_of(l, panel):
    u = l[uvl].uv
    return u.x * ATLAS - panel['uv'][0], u.y * ATLAS - panel['uv'][1]
# ------------------------------------------------ women: fine gathers under the neck band
# The cloth is 1.5 times longer than the band there; at a 1 cm grid the simulation takes that up as in-plane
# compression, so the small pleats a real gathered neck shows are put in as a gentle ripple that dies out below.
if which == 'women' and P.get('pleat', 0.0) > 0:
    A = P['pleat']; D = P.get('pleat_reach', 0.06); lam = P.get('pleat_pitch', 0.024)
    Hh, nwp = P['H'], P['nw']
    bm.normal_update()
    for pname, depth in (('front', P['fd']), ('back', P['bd'])):
        vs = {}
        for f in pfaces(pname):
            for l in f.loops:
                vs[l.vert] = flat_of(l, pan[pname])
        seam = sorted([(xy[0], xy[1], v) for v, xy in vs.items()
                       if xy[1] <= Hh + 1e-6 and abs(math.hypot(xy[0] / nwp, (Hh - xy[1]) / depth) - 1.0) < 0.035])
        if len(seam) < 4:
            continue
        sx = np.array([[a_, b_] for a_, b_, _ in seam]); sarc = np.r_[0, np.cumsum(np.linalg.norm(np.diff(sx, axis=0), axis=1))]
        on_seam = set(v for _, _, v in seam)
        for v, xy in vs.items():
            if v in on_seam:
                continue
            dd = np.linalg.norm(sx - np.array(xy), axis=1); k = int(np.argmin(dd)); d = float(dd[k])
            if d < D:
                v.co += v.normal * (A * (1 - d / D) ** 2 * math.sin(2 * math.pi * sarc[k] / lam))
    bm.normal_update()

zones = patterns2.ZONES[which](P)
def swatch_uv(zid):
    x0, y0, x1, y1 = next(z for z in zones if z['id'] == zid)['atlas_rect']
    return Vector(((x0 + x1) / 2 / ATLAS, (y0 + y1) / 2 / ATLAS))

# ------------------------------------------------ men: raised placket + buttons (single layer, no linings)
if which == 'men':
    H, fd = P['H'], P['fd']
    ypb = math.floor((H - fd - P['placket'] - 0.015) * 100) / 100
    region = [f for f in pfaces('front') if all(abs(flat_of(l, pan['front'])[0]) <= 0.0155 and flat_of(l, pan['front'])[1] >= ypb - 1e-4 for l in f.loops)]
    bm.normal_update()
    key = lambda c: (round(c.x, 6), round(c.y, 6), round(c.z, 6))
    nrm = {key(v.co): v.normal.copy() for f in region for v in f.verts}
    ret = bmesh.ops.extrude_face_region(bm, geom=region)
    for g_ in ret['geom']:
        if isinstance(g_, bmesh.types.BMVert):
            g_.co = g_.co + nrm[key(g_.co)] * 0.0011
    bmesh.ops.delete(bm, geom=[f for f in region if f.is_valid], context='FACES')
    top = set(g_ for g_ in ret['geom'] if isinstance(g_, bmesh.types.BMFace))
    walls = set()
    for f in top:
        for e in f.edges:
            for lf in e.link_faces:
                if lf not in top:
                    walls.add(lf); e.smooth = False
    for wf in walls:
        for e in wf.edges:
            if any((lf not in top and lf not in walls) for lf in e.link_faces):
                e.smooth = False
    bm.faces.ensure_lookup_table(); bm.normal_update()
    sw = swatch_uv('buttons')
    cand = {}
    for f in pfaces('front'):
        for l in f.loops:
            x, y = flat_of(l, pan['front'])
            if abs(x) < 0.012:
                cand[l.vert] = (x, y)
    def surf(tx, ty):
        near = sorted(cand.items(), key=lambda kv: (kv[1][0] - tx) ** 2 + (kv[1][1] - ty) ** 2)[:3]
        v = min(near, key=lambda kv: kv[0].co.y)[0]
        return v.co.copy(), v.normal.copy()
    spots = []
    for i in range(4):
        ty = H - fd - 0.035 - i * 0.065
        (c1, n1), (c2, n2) = surf(-0.005, ty), surf(0.005, ty)
        spots.append(((c1 + c2) / 2, (n1 + n2).normalized()))
    pc = pan['collar']; half = P['band_len'] / 2
    cv = list(set(l.vert for f in pfaces('collar') for l in f.loops
                  if abs(abs(flat_of(l, pc)[0]) - half) < 0.012 and abs(flat_of(l, pc)[1] - P['band_h'] / 2) < 0.009))
    if cv:
        spots.append((sum((v.co for v in cv), Vector()) / len(cv), sum((v.normal for v in cv), Vector()).normalized()))
    for c, nz in spots:
        if nz.y > 0:
            nz = -nz
        Mx = Matrix.Translation(c + nz * 0.0012) @ nz.to_track_quat('Z', 'Y').to_matrix().to_4x4()
        r = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=True, segments=14, radius1=0.0058, radius2=0.0052, depth=0.0024, matrix=Mx)
        for bv in r['verts']:
            for f in bv.link_faces:
                f.smooth = True; f[fp] = -1
                for l in f.loops:
                    l[uvl].uv = sw
if which == 'women':
    import cord2
    cord2.add_cord(bm, fp, uvl, pidx, pan, P, swatch_uv('cord'))

for f in bm.faces:
    f.smooth = True
bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
bm.normal_update(); bm.to_mesh(me); bm.free(); me.update()
gar.name = "shirt"; me.name = "shirt"
shirt = gar

# hem: the lowest point of the body panels
pf = me.attributes["panel_f"].data
hem_z = min(me.vertices[v].co.z for p in me.polygons if pf[p.index].value in (pidx['front'], pidx['back']) for v in p.vertices)
print("hem z %.3f (body height coordinates)" % hem_z)

# ---------------------------------------------------------------- person
full = bpy.data.objects["BodyFull"]; base = bpy.data.objects["BodyBase"]
MB = body2.load_meas(which)
for o_ in (full, base):              # the visible person takes the same final arm angle as the collision body
    body2.Skin(o_, MB["J"]).pose(P.get('pose', 0.0))
wr = body2.raise_matrix(MB["J"], P.get('pose', 0.0), 1) @ Vector(MB["wrist"])
wrists = [wr, Vector((-wr.x, wr.y, wr.z))]
eyes = []                            # the lids are closed in the head mesh itself
tr = bpy.data.objects.get("Trousers")
if tr is None:
    tr = person2.make_trousers(full, P.get('legs_cut', 0.60), hem_z + 0.20, grow=0.004)
clothes = tr.copy(); clothes.data = tr.data.copy(); clothes.name = "clothes"; clothes.data.name = "clothes"; sc.collection.objects.link(clothes)
for m in list(clothes.modifiers):
    clothes.modifiers.remove(m)
# what the shirt hides is cut away (a band stays under the hem)
bmc = bmesh.new(); bmc.from_mesh(clothes.data)
geom = bmc.verts[:] + bmc.edges[:] + bmc.faces[:]
bmesh.ops.bisect_plane(bmc, geom=geom, plane_co=(0, 0, hem_z + 0.09), plane_no=(0, 0, -1), clear_inner=True)
bmc.to_mesh(clothes.data); bmc.free()
person2.simplify(clothes, int(P.get('clothes_tris', 3600)))
person2.flat_bottom(clothes, P.get('legs_cut', 0.60)); clothes["keep_shading"] = 1
body = person2.build_body(base, full, eyes, [shirt, clothes], P.get('legs_cut', 0.60) + 0.01, wrists=wrists)
moved = person2.push_out(shirt, [body, clothes])
tri = lambda o: sum(len(p.vertices) - 2 for p in o.data.polygons)
print("person: body %d tris, clothes %d tris, shirt %d tris; shirt vertices pushed out %d" % (tri(body), tri(clothes), tri(shirt), moved))

# ---------------------------------------------------------------- ambient occlusion -> vertex colours
t1 = time.time()
st = person2.bake_ao([shirt, body, clothes])
print("AO baked in %.1fs:" % (time.time() - t1), ", ".join("%s min %.2f mean %.2f" % s for s in st))

# ---------------------------------------------------------------- recentre: y(glTF)=0 at the lowest point of the hem
sh = np.array([v.co[:] for v in shirt.data.vertices])
shift = Vector((0.0, -(sh[:, 1].min() + sh[:, 1].max()) / 2, -hem_z))
for o in (shirt, body, clothes):
    o.data.transform(Matrix.Translation(shift)); o.data.update()
shirt["shift"] = list(shift)
for o in bpy.data.objects:
    if o.type == 'MESH' and o not in (shirt, body, clothes):
        o.location = o.location + shift; o.hide_render = True
# drop helper attributes that must not be exported
for o in (body, clothes):
    for uv in list(o.data.uv_layers):
        o.data.uv_layers.remove(uv)
for o in (shirt, body, clothes):
    for g_ in list(o.vertex_groups):
        o.vertex_groups.remove(g_)

# UV stretch + manifest
uvd = shirt.data.uv_layers.active.data
ratios = []
for poly in shirt.data.polygons:
    li = list(poly.loop_indices)
    for a, b in zip(li, li[1:] + li[:1]):
        du = (Vector(uvd[a].uv) - Vector(uvd[b].uv)).length * ATLAS
        if du > 1e-5:
            ratios.append((shirt.data.vertices[shirt.data.loops[a].vertex_index].co - shirt.data.vertices[shirt.data.loops[b].vertex_index].co).length / du)
ratios = np.array(ratios)
def to_uv(x, y):
    return [round(x / ATLAS, 6), round(1 - y / ATLAS, 6)]
mz = []
for z in zones:
    if z.get('panel'):
        p = pan[z['panel']]; x0, y0, x1, y1 = z['rect']
        ax0, ay0, ax1, ay1 = p['uv'][0] + x0, p['uv'][1] + y0, p['uv'][0] + x1, p['uv'][1] + y1
    else:
        ax0, ay0, ax1, ay1 = z['atlas_rect']
    w_cm = round((ax1 - ax0) * 100, 3); h_cm = round((ay1 - ay0) * 100, 3); cell = z['cell'] * 100
    e = dict(id=z['id'], panel=z.get('panel'), kind=z['kind'], mirror_group=z['group'], uv=to_uv(ax0, ay1) + to_uv(ax1, ay0),
             size_cm=[w_cm, h_cm], cell_cm=cell, cells=[max(1, round(w_cm / cell)), max(1, round(h_cm / cell))],
             up_uv=[0, -1], up_on_body=z['up'], note=z['note'])
    if 'safe_y1' in z:
        e['safe_uv'] = to_uv(ax0, p['uv'][1] + z['safe_y1']) + to_uv(ax1, ay0)
    mz.append(e)
for e in mz:
    u0, v0, u1, v1 = e['uv']
    for o_ in mz:
        if o_ is not e and o_['mirror_group'] == e['mirror_group'] and abs(o_['uv'][0] - (1 - u1)) < 1e-6 and abs(o_['uv'][2] - (1 - u0)) < 1e-6 and abs(o_['uv'][1] - v0) < 1e-6:
            e['mirror_of'] = o_['id']
    if 'mirror_of' not in e and abs(u0 - (1 - u1)) < 1e-6:
        e['mirror_of'] = 'self (symmetric about u = 0.5)'
mp = []
for p in panels:
    x0, y0, x1, y1 = p['bbox']
    mp.append(dict(name=p['name'], size_cm=[round((x1 - x0) * 100, 2), round((y1 - y0) * 100, 2)],
                   uv_bbox=to_uv(p['uv'][0] + x0, p['uv'][1] + y1) + to_uv(p['uv'][0] + x1, p['uv'][1] + y0),
                   outline_uv=[to_uv(p['uv'][0] + x, p['uv'][1] + y) for x, y in p['meta']['outline']]))
def box(o):
    c = np.array([v.co[:] for v in o.data.vertices]); lo, hi = c.min(axis=0), c.max(axis=0)
    return dict(x=[round(float(lo[0]), 4), round(float(hi[0]), 4)], y=[round(float(lo[2]), 4), round(float(hi[2]), 4)], z=[round(float(-hi[1]), 4), round(float(-lo[1]), 4)])
man = dict(
    garment=which, file=which + ".glb", version=2, units="metres",
    meshes=dict(shirt=dict(triangles=tri(shirt), attributes=["POSITION", "NORMAL", "TEXCOORD_0", "COLOR_0"]),
                body=dict(triangles=tri(body), attributes=["POSITION", "NORMAL", "COLOR_0"]),
                clothes=dict(triangles=tri(clothes), attributes=["POSITION", "NORMAL", "COLOR_0"])),
    axes="glTF: +Y up, the front faces +Z, the wearer's left is +X",
    origin="x = 0 on the wearer's centre line, z centred on the shirt, y = 0 at the lowest point of the shirt hem (cuffs and hands reach below it)",
    bbox_gltf=dict(shirt=box(shirt), body=box(body), clothes=box(clothes)),
    color_0="ambient occlusion of shirt + person together, 8 bit, linear, 1 = open; multiply it into the base colour",
    atlas_cm=ATLAS * 100,
    uv_convention="u to the right, v DOWN from the top-left image corner (glTF TEXCOORD_0; three.js: texture.flipY = false). "
                  "The 0..1 square is 200 x 200 cm, one scale for every panel. Islands are upright; the sheet is mirror-symmetric about u = 0.5.",
    zones=mz, panels=mp,
    uv_stretch=dict(median=round(float(np.median(ratios)), 4), p5=round(float(np.percentile(ratios, 5)), 4), p95=round(float(np.percentile(ratios, 95)), 4)),
)
os.makedirs(os.path.join(HERE, "out"), exist_ok=True)
json.dump(man, open(os.path.join(HERE, "work" if preview else "out", which + ".zones.json"), "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "work", which + "_fin.blend"))
print("FINISH %s shirt %d body %d clothes %d tris, %.1fs" % (which, tri(shirt), tri(body), tri(clothes), time.time() - t00))
if preview:
    sys.exit(0)

# ---------------------------------------------------------------- export
img = bpy.data.images.new(which + "_placeholder", 1, 1); img.pixels = [0.80, 0.77, 0.70, 1.0]; img.file_format = 'PNG'; img.pack()
def mat(name, rgba, image=None):
    m = bpy.data.materials.new(name); m.use_nodes = True
    b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = rgba
    b.inputs["Roughness"].default_value = 0.9; b.inputs["Metallic"].default_value = 0.0
    if image:
        tn = m.node_tree.nodes.new("ShaderNodeTexImage"); tn.image = image
        m.node_tree.links.new(tn.outputs["Color"], b.inputs["Base Color"])
    m.use_backface_culling = False
    return m
for o, m_ in ((shirt, mat("shirt", (0.8, 0.77, 0.7, 1), img)), (body, mat("body", (0.36, 0.36, 0.37, 1))), (clothes, mat("clothes", (0.05, 0.055, 0.065, 1)))):
    o.data.materials.clear(); o.data.materials.append(m_)
for o in (shirt, body, clothes):
    for m_ in bpy.data.meshes:
        if m_.name == o.name and m_ is not o.data:
            m_.name = "old_" + m_.name
    o.data.name = o.name
    if o.data.validate():
        print("note: mesh", o.name, "needed validate()")
    o.data.update()
for o in bpy.data.objects:
    o.select_set(o in (shirt, body, clothes))
bpy.context.view_layer.objects.active = shirt
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "out", which + ".blend"))
kw = dict(filepath=os.path.join(HERE, "out", which + ".glb"), export_format='GLB', use_selection=True, export_yup=True, export_apply=True,
          export_normals=True, export_texcoords=True, export_materials='EXPORT', export_animations=False, export_skins=False, export_morph=False)
props = bpy.ops.export_scene.gltf.get_rna_type().properties.keys()
if 'export_vertex_color' in props:
    kw['export_vertex_color'] = 'ACTIVE'
if 'export_all_vertex_colors' in props:
    kw['export_all_vertex_colors'] = False
if 'export_active_vertex_color_when_no_material' in props:
    kw['export_active_vertex_color_when_no_material'] = True
if 'export_colors' in props:
    kw['export_colors'] = True
print("vertex colour export options:", {k: v for k, v in kw.items() if 'color' in k})
bpy.ops.export_scene.gltf(**kw)
import subprocess
print(subprocess.run(["python3", os.path.join(HERE, "glb8.py"), kw['filepath']], capture_output=True, text=True).stdout.strip())
print("exported", kw['filepath'], os.path.getsize(kw['filepath']))

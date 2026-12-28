# person2.py - the visible person (head, neck, hands), plain clothes below the shirt, ambient occlusion.
import bpy, bmesh, math, random
import numpy as np
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

ARM = set([20, 21, 11, 12, 9, 10]) | set(range(64, 104))
FOOT = set([13, 14, 15, 16]) | set(range(25, 64))


def hemi_dirs(n):
    """Cosine-weighted directions on the +Z hemisphere (Fibonacci spiral)."""
    out = []
    for i in range(n):
        u = (i + 0.5) / n; ph = i * 2.399963229728653
        r = math.sqrt(u); out.append((r * math.cos(ph), r * math.sin(ph), math.sqrt(1 - u)))
    return np.array(out)


def frame_of(nrm):
    n = np.array(nrm); n /= (np.linalg.norm(n) or 1.0)
    a = np.array([1.0, 0, 0]) if abs(n[0]) < 0.8 else np.array([0, 1.0, 0])
    t = np.cross(n, a); t /= np.linalg.norm(t); b = np.cross(n, t)
    return t, b, n


def bvh_of(objs):
    V = []; Pl = []; off = 0
    for o in objs:
        me = o.data
        V += [o.matrix_world @ v.co for v in me.vertices]
        Pl += [[i + off for i in p.vertices] for p in me.polygons]
        off += len(me.vertices)
    return BVHTree.FromPolygons(V, Pl)


def visible_faces(me, occ_bvh, dirs, eps=0.004):
    """Indices of polygons from which at least one outward ray misses the occluders (shirt, clothes)."""
    keep = []
    for p in me.polygons:
        t, b, n = frame_of(p.normal)
        c = np.array(p.center) + n * eps
        cv = Vector(c)
        seen = False
        for d in dirs:
            w = t * d[0] + b * d[1] + n * d[2]
            if occ_bvh.ray_cast(cv, Vector(w), 3.0)[0] is None:
                seen = True; break
        if seen:
            keep.append(p.index)
    return keep


def extract(src, face_ok, name, rings=2):
    """New object from the faces of src for which face_ok[i] is true, grown by a few rings."""
    bm = bmesh.new(); bm.from_mesh(src.data); bm.faces.ensure_lookup_table()
    sel = set(i for i, k in enumerate(face_ok) if k)
    for _ in range(rings):
        grow = set()
        for i in sel:
            for v in bm.faces[i].verts:
                for f in v.link_faces:
                    grow.add(f.index)
        sel |= grow
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.index not in sel], context='FACES')
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob)
    return ob


def build_body(base, full, eyes, occluders, cut_z, wrists=None, neck_z=1.30, wrist_reach=0.11):
    """Visible skin: head / neck / upper chest from the level-0 mesh, hands and wrists from level 1.
    Only these regions can ever be shown; within them, what the shirt and the clothes hide is removed."""
    occ = bvh_of(occluders); dirs = hemi_dirs(40)
    HEAD = {17, 22, 2, 3, 4, 5, 7, 8}; HANDS = set([9, 10]) | set(range(64, 104)); FORE = {11, 12}
    parts = []
    for src, want_arm in ((base, False), (full, True)):
        me = src.data
        fs = np.array([d.value for d in me.attributes['.sculpt_face_set'].data])
        vis = set(visible_faces(me, occ, dirs))
        ok = []
        for p in me.polygons:
            k = int(fs[p.index]); c = p.center
            if want_arm:
                allowed = k in HANDS or (k in FORE and wrists is not None and min((c - Vector(w)).length for w in wrists) < wrist_reach)
            else:
                allowed = k in HEAD or (k == 1 and c.z > neck_z)
            ok.append(allowed and p.index in vis and c.z > cut_z)
        parts.append(extract(src, ok, "part", rings=2))
    for e in eyes:
        o = e.copy(); o.data = e.data.copy(); bpy.context.scene.collection.objects.link(o)
        d = o.modifiers.new("dec", 'DECIMATE'); d.ratio = 0.35
        dg = bpy.context.evaluated_depsgraph_get()
        o.data = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear()
        parts.append(o)
    bm = bmesh.new()
    for o in parts:
        tmp = bmesh.new(); tmp.from_mesh(o.data)
        for uv in list(tmp.loops.layers.uv):
            tmp.loops.layers.uv.remove(uv)
        m2 = bpy.data.meshes.new("t"); tmp.to_mesh(m2); tmp.free()
        bm.from_mesh(m2); bpy.data.meshes.remove(m2)
    # level cut through the thighs, a little above the bottom of the trousers
    geom = bm.verts[:] + bm.edges[:] + bm.faces[:]
    bmesh.ops.bisect_plane(bm, geom=geom, plane_co=(0, 0, cut_z + 0.012), plane_no=(0, 0, 1), clear_inner=True)
    me = bpy.data.meshes.new("body"); bm.to_mesh(me); bm.free()
    for o in parts:
        bpy.data.objects.remove(o)
    ob = bpy.data.objects.new("body", me); bpy.context.scene.collection.objects.link(ob)
    for at in [a.name for a in me.attributes if a.name.startswith('.sculpt') or a.name in ('custom_normal', 'rest')]:
        try:
            me.attributes.remove(me.attributes[at])
        except Exception:
            pass
    for p in me.polygons:
        p.use_smooth = True
    return ob


def make_trousers(full, z_bottom, z_top, grow=0.006, name="Trousers", voxel=0.008):
    """Plain trousers from the body's own hips and thighs: a slightly grown, smoothed copy, cut level at mid-thigh."""
    sc = bpy.context.scene
    bm = bmesh.new(); bm.from_mesh(full.data)
    fsl = bm.faces.layers.int.get('.sculpt_face_set')
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if f[fsl] in ARM], context='FACES')
    for z, sign in ((z_bottom - 0.08, 1), (z_top + 0.06, -1)):
        geom = bm.verts[:] + bm.edges[:] + bm.faces[:]
        bmesh.ops.bisect_plane(bm, geom=geom, plane_co=(0, 0, z), plane_no=(0, 0, sign), clear_inner=True)
    bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary], sides=0)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob)
    d = ob.modifiers.new("grow", 'DISPLACE'); d.strength = grow; d.mid_level = 0.0
    r = ob.modifiers.new("remesh", 'REMESH'); r.mode = 'VOXEL'; r.voxel_size = voxel
    s = ob.modifiers.new("smooth", 'SMOOTH'); s.factor = 0.5; s.iterations = 6
    dg = bpy.context.evaluated_depsgraph_get()
    new = bpy.data.meshes.new_from_object(ob.evaluated_get(dg)); ob.modifiers.clear(); ob.data = new
    bm = bmesh.new(); bm.from_mesh(new)
    for z, sign in ((z_bottom, 1), (z_top, -1)):
        geom = bm.verts[:] + bm.edges[:] + bm.faces[:]
        bmesh.ops.bisect_plane(bm, geom=geom, plane_co=(0, 0, z), plane_no=(0, 0, sign), clear_inner=True)
    low = [e for e in bm.edges if e.is_boundary and abs(e.verts[0].co.z - z_bottom) < 1e-4 and abs(e.verts[1].co.z - z_bottom) < 1e-4]
    for e in low:
        e.smooth = False
    bmesh.ops.holes_fill(bm, edges=low, sides=0)
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(new); bm.free()
    for p in new.polygons:
        p.use_smooth = True
    return ob


def simplify(ob, tris):
    n = sum(len(p.vertices) - 2 for p in ob.data.polygons)
    if n <= tris:
        return
    d = ob.modifiers.new("dec", 'DECIMATE'); d.ratio = tris / n
    dg = bpy.context.evaluated_depsgraph_get()
    new = bpy.data.meshes.new_from_object(ob.evaluated_get(dg)); ob.modifiers.clear(); ob.data = new
    for p in new.polygons:
        p.use_smooth = True


def push_out(shirt, others, gap=0.003):
    """Move shirt vertices that ended up inside or too close to the visible body / clothes back outside."""
    moved = 0
    for o in others:
        bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.normal_update()
        bvh = BVHTree.FromBMesh(bm)
        for v in shirt.data.vertices:
            loc, nrm, idx, dist = bvh.find_nearest(v.co, 0.03)
            if loc is None:
                continue
            side = (v.co - loc).dot(nrm)
            if side < gap and dist < 0.012:
                v.co = loc + nrm * gap; moved += 1
        bm.free()
    shirt.data.update()
    return moved


def bake_ao(objs, n_dirs=56, maxd=0.30, attr="Color", floor=0.0):
    """Ambient occlusion of all objs together, per vertex, into an 8-bit colour attribute (1 = open)."""
    bvh = bvh_of(objs); dirs = hemi_dirs(n_dirs); rnd = random.Random(3)
    stats = []
    for o in objs:
        me = o.data; n = len(me.vertices)
        ao = np.ones(n)
        for v in me.vertices:
            t, b, nn = frame_of(v.normal)
            a = rnd.random() * 6.2831853; ca, sa = math.cos(a), math.sin(a)
            t2 = t * ca + b * sa; b2 = b * ca - t * sa
            p = Vector(np.array(v.co) + nn * 0.0025)
            occ = 0.0
            for d in dirs:
                w = t2 * d[0] + b2 * d[1] + nn * d[2]
                hit = bvh.ray_cast(p, Vector(w), maxd)
                if hit[0] is not None:
                    occ += 1.0 - (hit[3] / maxd) ** 2
            ao[v.index] = 1.0 - occ / n_dirs
        # two smoothing passes over the mesh edges take out the sampling noise
        ed = np.array([e.vertices[:] for e in me.edges])
        for _ in range(2):
            acc = np.zeros(n); cnt = np.zeros(n)
            np.add.at(acc, ed[:, 0], ao[ed[:, 1]]); np.add.at(acc, ed[:, 1], ao[ed[:, 0]])
            np.add.at(cnt, ed[:, 0], 1); np.add.at(cnt, ed[:, 1], 1)
            ao = 0.5 * ao + 0.5 * acc / np.maximum(cnt, 1)
        ao = np.clip(floor + (1 - floor) * ao, 0, 1)
        for nm in [a.name for a in me.color_attributes]:
            me.color_attributes.remove(me.color_attributes[nm])
        ca_ = me.color_attributes.new(attr, 'BYTE_COLOR', 'POINT')
        col = np.ones((n, 4)); col[:, 0] = col[:, 1] = col[:, 2] = ao
        ca_.data.foreach_set("color", col.ravel())
        me.color_attributes.active_color = ca_
        try:
            me.color_attributes.render_color_index = 0
        except Exception:
            pass
        stats.append((o.name, float(ao.min()), float(ao.mean())))
    return stats


def _hull2(pts):
    pts = sorted(set(map(tuple, pts)))
    def half(ps):
        h = []
        for p in ps:
            while len(h) >= 2 and (h[-1][0] - h[-2][0]) * (p[1] - h[-2][1]) - (h[-1][1] - h[-2][1]) * (p[0] - h[-2][0]) <= 0:
                h.pop()
            h.append(p)
        return h
    return half(pts)[:-1] + half(pts[::-1])[:-1]


def make_trousers_straight(full, z_bottom, z_top, z_crotch, grow=0.008, leg_grow=0.011, name="Trousers", voxel=0.007, tris=6000):
    """Plain trousers: the body's own hips, slightly grown, and two straight legs that keep the outline the
    thigh has a hand's width below the crotch. Level, flat lower edge at z_bottom."""
    sc = bpy.context.scene
    co = np.array([v.co[:] for v in full.data.vertices])
    bm = bmesh.new(); bm.from_mesh(full.data)
    fsl = bm.faces.layers.int.get('.sculpt_face_set')
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if f[fsl] in ARM], context='FACES')
    for z, sign in ((z_crotch - 0.09, 1), (z_top + 0.06, -1)):
        geom = bm.verts[:] + bm.edges[:] + bm.faces[:]
        bmesh.ops.bisect_plane(bm, geom=geom, plane_co=(0, 0, z), plane_no=(0, 0, sign), clear_inner=True)
    bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary], sides=0)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.normal_update()
    for v in bm.verts:
        v.co += v.normal * grow
    # straight legs
    z_ref = z_crotch - 0.10
    slab = co[(np.abs(co[:, 2] - z_ref) < 0.008) & (co[:, 0] > 0.004) & (co[:, 0] < 0.26)]
    hull = np.array(_hull2(slab[:, :2])); c = hull.mean(axis=0)
    ring = [c + (p - c) * (1 + leg_grow / max(1e-6, np.linalg.norm(p - c))) for p in hull]
    for sx in (1, -1):
        top = [bm.verts.new((sx * p[0], p[1], z_crotch + 0.015)) for p in ring]
        bot = [bm.verts.new((sx * p[0], p[1], z_bottom - 0.08)) for p in ring]
        k = len(ring)
        for i in range(k):
            bm.faces.new((top[i], top[(i + 1) % k], bot[(i + 1) % k], bot[i]))
        bm.faces.new(top); bm.faces.new(bot)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob)
    r = ob.modifiers.new("remesh", 'REMESH'); r.mode = 'VOXEL'; r.voxel_size = voxel
    s = ob.modifiers.new("smooth", 'SMOOTH'); s.factor = 0.5; s.iterations = 16
    dg = bpy.context.evaluated_depsgraph_get()
    new = bpy.data.meshes.new_from_object(ob.evaluated_get(dg)); ob.modifiers.clear(); ob.data = new
    bm = bmesh.new(); bm.from_mesh(new)
    for z, sign in ((z_bottom, 1), (z_top, -1)):
        geom = bm.verts[:] + bm.edges[:] + bm.faces[:]
        bmesh.ops.bisect_plane(bm, geom=geom, plane_co=(0, 0, z), plane_no=(0, 0, sign), clear_inner=True)
    low = [e for e in bm.edges if e.is_boundary and abs(e.verts[0].co.z - z_bottom) < 1e-4 and abs(e.verts[1].co.z - z_bottom) < 1e-4]
    bmesh.ops.holes_fill(bm, edges=low, sides=0)
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(new); bm.free()
    ob["z_bottom"] = z_bottom
    simplify(ob, tris)
    flat_bottom(ob, z_bottom)
    return ob


def flat_bottom(ob, z_bottom):
    """Faces lying in the cut plane are shaded flat, so that the lower edge stays crisp."""
    me = ob.data
    for p in me.polygons:
        p.use_smooth = not all(abs(me.vertices[v].co.z - z_bottom) < 2e-4 for v in p.vertices)
    me.update()


def close_lids(ob, centres, r, lid=0.0012, reach=0.016):
    """Close the eyes of the head mesh: the upper lid margin is drawn down over the eyeball onto the lower one,
    the skin above follows, the socket behind is removed."""
    bm = bmesh.new(); bm.from_mesh(ob.data)
    fsl = bm.faces.layers.int.get('.sculpt_face_set')
    R = r + lid
    for C in centres:
        C = Vector(C); eset = 2 if C.x > 0 else 3
        socket = set(f for f in bm.faces if f[fsl] == eset)
        if not socket:
            continue
        sv = set(v for f in socket for v in f.verts)
        margin = [v for v in sv if any(f not in socket for f in v.link_faces)]
        mset = set(margin)
        inner = min(margin, key=lambda v: abs(v.co.x)); outer = max(margin, key=lambda v: abs(v.co.x))
        # walk the margin loop both ways from the inner to the outer corner
        nb = {v: [e.other_vert(v) for e in v.link_edges if e.other_vert(v) in mset and
                  any(f in socket for f in e.link_faces) and any(f not in socket for f in e.link_faces)] for v in margin}
        arcs = []
        for start in nb[inner][:2]:
            arc = [inner, start]; guard = 0
            while arc[-1] is not outer and guard < 500:
                nxt = [w for w in nb[arc[-1]] if w is not arc[-2]]
                if not nxt:
                    break
                arc.append(nxt[0]); guard += 1
            arcs.append(arc)
        if len(arcs) < 2:
            continue
        arcs.sort(key=lambda a: -sum(v.co.z for v in a) / len(a))
        upper, lower = arcs[0], arcs[1]
        lx = np.array([abs(v.co.x) for v in lower]); o = np.argsort(lx)
        lxs = lx[o]; lys = np.array([v.co.y for v in lower])[o]; lzs = np.array([v.co.z for v in lower])[o]
        delta = {}
        for v in upper[1:-1]:
            ax = abs(v.co.x)
            t = Vector((v.co.x, float(np.interp(ax, lxs, lys)), float(np.interp(ax, lxs, lzs)) + 0.0002))
            delta[v] = t - v.co
        ux = np.array([abs(v.co.x) for v in upper]); uo = np.argsort(ux)
        uxs = ux[uo]; ud = np.array([list(delta.get(v, Vector())) for v in upper])[uo]
        # skin above the upper margin follows, fading out over 'reach'
        dist = {v: 0.0 for v in upper[1:-1]}
        front = list(dist)
        while front:
            nxt = []
            for v in front:
                for e in v.link_edges:
                    w = e.other_vert(v)
                    if w in sv or w in dist and dist[w] <= dist[v] + e.calc_length():
                        continue
                    d = dist[v] + e.calc_length()
                    if d < reach:
                        dist[w] = d; nxt.append(w)
            front = nxt
        for v, d in dist.items():
            wgt = (1 - d / reach) ** 2
            ax = abs(v.co.x)
            dv = Vector([float(np.interp(ax, uxs, ud[:, k])) for k in range(3)])
            v.co += dv * wgt
        for v in list(dist) + lower:
            q = v.co - C
            if q.length < R and q.y < 0.004:
                v.co = C + q.normalized() * R
        bmesh.ops.delete(bm, geom=list(socket), context='FACES')
        keep = [v for v in set(upper + lower) if v.is_valid]
        bmesh.ops.remove_doubles(bm, verts=keep, dist=0.0007)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(ob.data); bm.free(); ob.data.update()


def make_skirt(full, z_bottom, z_top, grow=0.009, flare=0.02, name="Trousers", nseg=72, step=0.012):
    """Plain straight skirt: a tube round hips and thighs that never narrows on the way down
    (name stays 'Trousers': it plays the same part as the men's trousers)."""
    sc = bpy.context.scene
    me = full.data
    fs = np.array([d.value for d in me.attributes['.sculpt_face_set'].data])
    keep = np.zeros(len(me.vertices), bool)
    for p in me.polygons:
        if int(fs[p.index]) not in ARM:
            for v in p.vertices:
                keep[v] = True
    co = np.array([v.co[:] for v in me.vertices])[keep]
    ang = np.linspace(0, 2 * math.pi, nseg, endpoint=False)
    zs = np.arange(z_top + 0.06, z_bottom - 1e-6, -step); zs = np.r_[zs, z_bottom]
    c0 = np.array([0.0, float(co[(np.abs(co[:, 2] - (z_top + z_bottom) / 2) < 0.05)][:, 1].mean())])
    rad = None; rings = []
    for z in zs:
        slab = co[np.abs(co[:, 2] - z) < 0.01][:, :2] - c0
        r = np.zeros(nseg)
        for k, a in enumerate(ang):           # support function of the slab = its convex outline
            r[k] = (slab @ np.array([math.cos(a), math.sin(a)])).max()
        # from support function to a radius: use the support value directly (close for round outlines)
        r = r + grow
        rad = r if rad is None else np.maximum(rad, r)
        rings.append((z, rad.copy()))
    zt = rings[0][0]
    bm = bmesh.new(); vr = []
    for z, r in rings:
        rr = r * (1 + flare * (zt - z) / max(1e-6, zt - z_bottom))
        for _ in range(3):                    # round the outline a little
            rr = 0.5 * rr + 0.25 * (np.roll(rr, 1) + np.roll(rr, -1))
        vr.append([bm.verts.new((c0[0] + rr[k] * math.cos(a), c0[1] + rr[k] * math.sin(a), z)) for k, a in enumerate(ang)])
    for a, b in zip(vr[:-1], vr[1:]):
        for k in range(nseg):
            bm.faces.new((a[k], a[(k + 1) % nseg], b[(k + 1) % nseg], b[k]))
    bm.faces.new(vr[-1][::-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    new = bpy.data.meshes.new(name); bm.to_mesh(new); bm.free()
    ob = bpy.data.objects.new(name, new); sc.collection.objects.link(ob)
    ob["z_bottom"] = z_bottom
    for p in new.polygons:
        p.use_smooth = True
    flat_bottom(ob, z_bottom)
    return ob

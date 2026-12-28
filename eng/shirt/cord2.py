# cord2.py - the women's tie: knot, bow, two hanging cords with tassels (placed on the draped shirt, not simulated)
import bmesh, math, os, sys
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
sys.path.insert(1, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
import gl
from details import tube
ATLAS = gl.ATLAS


def add_cord(bm, fp, uvl, pidx, pan, P, sw):
    bm.normal_update()
    bvh = BVHTree.FromBMesh(bm)
    p = pan['neckband']; half = P['band_len'] / 2
    ends = []
    for f in bm.faces:
        if f[fp] != pidx['neckband']:
            continue
        for l in f.loops:
            x = l[uvl].uv.x * ATLAS - p['uv'][0]
            if abs(abs(x) - half) < 1e-4:
                ends.append(l.vert.co.copy())
    A = sum(ends, Vector()) / len(ends)
    A.y = min(e.y for e in ends) - 0.0035

    def front_y(x, z):
        hit = bvh.ray_cast(Vector((x, A.y - 0.6, z)), Vector((0, 1, 0)))
        return hit[0].y if hit[0] is not None else None

    def mark(faces):
        for f in faces:
            f[fp] = -1
    r = bmesh.ops.create_icosphere(bm, subdivisions=2, radius=0.0042, matrix=Matrix.Translation(A) @ Matrix.Diagonal((1.25, 0.8, 0.9, 1)))
    for f in set(f for v in r['verts'] for f in v.link_faces):
        f.smooth = True; f[fp] = -1
        for l in f.loops:
            l[uvl].uv = sw
    for side, Lc, sway in ((1, 0.165, 0.9), (-1, 0.200, 1.3)):
        n = 30; pts = []
        for i in range(n + 1):
            s = Lc * i / n
            spread = 0.003 + 0.017 * math.sin(min(1.0, s / 0.07) * math.pi / 2)
            x = A.x + side * spread + 0.0025 * math.sin(s * 28 * sway + side)
            z = A.z - 0.001 - s * 0.985
            fy = front_y(x, z); y = A.y - 0.001
            if fy is not None and fy < A.y + 0.03:
                y = min(y, fy - 0.0032)
            pts.append(Vector((x, y, z)))
        for _ in range(4):
            for i in range(1, n):
                pts[i].y = min(pts[i].y, (pts[i - 1].y + pts[i].y * 2 + pts[i + 1].y) / 4 + 0.0004)
        mark(tube(bm, pts, 0.0014, 6, sw, uvl))
        e = pts[-1]; d = Vector((side * 0.06, -0.02, -1)).normalized()
        prof = [(0.000, 0.0016), (0.003, 0.0038), (0.007, 0.0042), (0.0095, 0.0026), (0.012, 0.0036),
                (0.022, 0.0044), (0.034, 0.0050), (0.046, 0.0056), (0.050, 0.0052)]
        tp = [e + d * a for a, _ in prof]
        mark(tube(bm, tp, lambda i: prof[i][1], 16, sw, uvl, rmod=lambda i, k: 1.0 if i < 4 else (1.13 if k % 2 == 0 else 0.87)))
    for side in (1, -1):
        n = 18; pts = []
        for i in range(n + 1):
            t = i / n
            x = A.x + side * (0.002 + 0.026 * math.sin(math.pi * t))
            z = A.z + 0.0085 * math.sin(2 * math.pi * t) - 0.007 * math.sin(math.pi * t)
            fy = front_y(x, z); y = A.y + 0.001
            if fy is not None and fy < A.y + 0.03:
                y = min(y, fy - 0.003)
            pts.append(Vector((x, y, z)))
        for _ in range(3):
            for i in range(1, n):
                pts[i].y = min(pts[i].y, (pts[i - 1].y + pts[i].y * 2 + pts[i + 1].y) / 4 + 0.0003)
        mark(tube(bm, pts, 0.0014, 6, sw, uvl))

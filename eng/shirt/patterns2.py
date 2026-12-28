# patterns2.py - cutting patterns for the shirts draped on the real bodies (metres).
# Layout rule is unchanged: 200 x 200 cm sheet, UV = flat pattern, mirrored about u = 0.5.
import math, os, sys
from mathutils import Vector, Matrix
sys.path.insert(1, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
import gl
from gl import *
import patterns as P1          # zone definitions are shared with the first version
import body2

PI = math.pi
PARAMS = {}

PARAMS['men'] = dict(
    pose=-8.0,                       # shoulder-to-wrist line of the body's own pose is 22.5 deg; it ends at about 14.5 deg
    lift=40.0,                       # arms are lifted this much above the final pose while sewing
    # body 1.68 m: neck 38-40 cm, chest 106, waist 80, hips 98, shoulder point at x = 20 cm, shoulder point to wrist 55 cm
    W=0.615, H=0.75, slope=0.056, ah=0.255, sh_w=0.205, nw=0.090, fd=0.095, bd=0.025,
    slit=0.0, slit_gap=0.0, slit_open=0.0, placket=0.27,
    N_ARM=30,
    sl_top=0.48, sl_hem=0.38, sl_len=0.55, sl_cap=0.13,
    cuff_w=0.24, cuff_h=0.05, cuff_rows=5,
    band_len=0.50, band_h=0.032, band_rows=4,
    band_stiff=15.0, band_tension=8.0, cloth=dict(bending=2.5), tilt=(0.008, 0.0), gathered=('cuff',),
    z_top=1.480, Rc=0.50, d0f=0.20, d0b=0.17, t_head=-0.01,
    # collar and cuffs are placed where they belong and held there; the cloth is sewn to them and hangs from them
    neck=dict(a=0.080, b=0.059, cy=-0.017, z_side=1.439, dip=0.046, lean=(0.0, -0.25, 1.0)),
    neck_top=1.52, legs_cut=0.60, smooth_iters=8,
)


PARAMS['women'] = dict(
    pose=-8.0,                       # shoulder-to-wrist line of the body's own pose is 23 deg; it ends at about 15 deg
    lift=40.0,
    # body 1.64 m: neck 35-41 cm, bust 89, waist 66, hips 96, shoulder point at x = 19 cm, shoulder point to wrist 53 cm
    W=0.58, H=0.68, slope=0.035, ah=0.23, nw=0.130, fd=0.118, bd=0.040, slit=0.11, slit_gap=0.003, slit_bulge=0.009,
    N_ARM=32,
    sl_top=0.58, sl_hem=0.60, sl_len=0.47, sl_cap=0.04,
    cuff_w=0.21, cuff_h=0.045, cuff_rows=5,
    band_len=0.45, band_h=0.018, band_rows=2,
    band_stiff=3.0, band_tension=8.0, cloth=dict(bending=1.5), tilt=(0.008, 0.0),
    gathered=('cuff', 'neck', 'armhole_L', 'armhole_R'),
    z_top=1.430, Rc=0.50, d0f=0.21, d0b=0.17, t_head=0.06,
    neck=dict(a=0.072, b=0.060, cy=-0.022, z_side=1.392, dip=0.045, lean=(0.0, -0.15, 1.0), sit=True, inward=0.45),
    neck_top=1.47, legs_cut=0.58, smooth_iters=6, pleat=0.0012,
)


# ================================================================ arrangement
def arr_body2(front, z_hem, Rc, d0):
    def f(x, y):
        a = x / Rc
        return Vector((Rc * math.sin(a) * (1 if front else -1), (-1 if front else 1) * (d0 - Rc * (1 - math.cos(a))), z_hem + y))
    return f


def arr_tube2(panel, arm, M, t0, length, mirror=False, clear=0.012):
    """Wrap a structured panel round the (lifted) arm: snug on the inner side so that it clears the
    body, standing off on the outer side so that the tube is about as long round as the panel is wide."""
    nx = panel.meta['nx']
    def f(k):
        x, y = panel.v[k]
        j = k // (nx + 1)
        w = abs(panel.v[j * (nx + 1) + nx][0] - panel.v[j * (nx + 1)][0])
        if mirror:
            x = -x
        t = t0 + (length - y)
        c, ex, ey, tg = arm.frame(t)
        r_in = arm.radius(t) + clear
        r_out = max(r_in, 2 * w / (2 * PI) - r_in)
        al = x / (w / 2) * PI * 0.985
        r = r_in + (r_out - r_in) * (1 + math.cos(al)) / 2
        p = M @ (c + ex * (r * math.cos(al)) + ey * (r * math.sin(al)))
        if mirror:
            p.x = -p.x
        return p
    return f


def arr_ring2(length, ring):
    """Neck band / collar on a tilted ellipse round the neck: x = 0 is the centre back, x > 0 the wearer's right."""
    cx, cy = ring['c']
    def f(x, y):
        ph = x / (length / 2) * PI * 0.97
        py = cy + ring['ry'] * math.cos(ph)
        return Vector((-ring['rx'] * math.sin(ph), py, ring['z0'] + ring['tilt'] * (py - cy) + y))
    return f


def fit_neck_ring(bvh, length, spec, clear=0.006, K=240):
    """Closed curve round the base of the neck for a band of the given length: a saddle (low at the front,
    level from the sides to the back), pushed clear of the body, raised until it is no longer than the band,
    then eased out to the exact length. Returns K points starting at the centre back and running towards
    the wearer's right (-x), and the height offset that was needed."""
    import numpy as np
    cy = spec['cy']
    best = None
    sit = spec.get('sit', False)     # sit: come down from above until the ring, lying on the body, is as long as the band
    for dz in (np.arange(0.03, -0.0601, -0.003) if sit else np.arange(0.0, 0.0601, 0.003)):
        pts = []
        for k in range(K):
            ph = 2 * PI * k / K                      # 0 = centre back, runs to the wearer's right
            x = -spec['a'] * math.sin(ph); y = cy + spec['b'] * math.cos(ph)
            front = max(0.0, -math.cos(ph))
            pts.append(Vector((x, y, spec['z_side'] + dz - spec['dip'] * front ** 1.5)))
        for _ in range(3):
            for i, p in enumerate(pts):
                loc, nrm, idx, dist = bvh.find_nearest(p, 0.08)
                if loc is not None and (p - loc).dot(nrm) < clear:
                    q = loc + nrm * clear
                    pts[i] = Vector((q.x, q.y, p.z))          # move sideways only: the height is the design
            pts = [(pts[i - 1] + pts[i] * 2 + pts[(i + 1) % K]) / 4 for i in range(K)]
        L = sum((pts[i] - pts[(i + 1) % K]).length for i in range(K))
        if sit:
            best = (L, dz, pts)
            if L >= length:
                break
            continue
        if best is None or L < best[0]:
            best = (L, dz, pts)
        if L <= length:
            break
    L, dz, pts = best
    c = sum(pts, Vector()) / K
    for _ in range(4):                               # ease out (or in) horizontally to the exact length
        L = sum((pts[i] - pts[(i + 1) % K]).length for i in range(K))
        f = length / L
        pts = [Vector((c.x + (p.x - c.x) * f, c.y + (p.y - c.y) * f, p.z)) for p in pts]
    return pts, dz, best[0]


def arr_fixed_band(length, height, ring, lean, inward=0.0):
    """Band standing on a fitted ring: x = 0 is the centre back, x > 0 the wearer's right; y runs up the neck.
    inward = tangent of the angle by which the band leans towards the neck (0 = straight up the lean direction)."""
    import numpy as np
    K = len(ring)
    cen = sum(ring, Vector()) / K
    seg = [(ring[(i + 1) % K] - ring[i]).length for i in range(K)]
    cum = np.r_[0, np.cumsum(seg)]
    up = Vector(lean).normalized()
    def f(x, y):
        s = (x % length)                              # arc length from the centre back towards the wearer's right
        i = int(min(K - 1, np.searchsorted(cum, s, side='right') - 1))
        t = (s - cum[i]) / max(1e-9, seg[i])
        p = ring[i].lerp(ring[(i + 1) % K], t)
        out = Vector((p.x - cen.x, p.y - cen.y, 0.0))
        out = out.normalized() if out.length > 1e-6 else out
        return p + up * y - out * (inward * y)
    return f


def arr_cuff(panel, arm, M, mirror=False, drop=0.002):
    """Cuff as a clean round band on the forearm, its lower edge just above the wrist crease."""
    nx = panel.meta['nx']
    xs = [v[0] for v in panel.v]; w = max(xs) - min(xs); h = max(v[1] for v in panel.v)
    R = w / (2 * PI)
    def f(k):
        x, y = panel.v[k]
        if mirror:
            x = -x
        t = arm.t_wrist - drop - y
        c, ex, ey, tg = arm.frame(t)
        al = x / (w / 2) * PI
        p = M @ (c + ex * (R * math.cos(al)) + ey * (R * math.sin(al)))
        if mirror:
            p.x = -p.x
        return p
    return f


# ====================================================================== men
def build_men(g, P, arm, M_L):
    W, H, slope, ah = P['W'], P['H'], P['slope'], P['ah']
    nw, fd, bd = P['nw'], P['fd'], P['bd']
    hw = W / 2; NA = P['N_ARM']; shw = P['sh_w']
    z_hem = P['z_top'] - H
    armb = H - slope - ah
    aP = curve(lambda t: (shw + (hw - shw) * (1 - t) ** 2.4, armb + ah * t), NA)
    aN = [(-x, y) for x, y in aP][::-1]
    nfP = curve(lambda t: (nw * math.cos(t * PI / 2), H - fd * math.sin(t * PI / 2)))
    nfN = [(-x, y) for x, y in nfP][::-1]
    front = cdt_panel("front", [
        ('hem', line((-hw, 0), (hw, 0))), ('side_P', line((hw, 0), (hw, armb))), ('arm_P', aP),
        ('sh_P', line((shw, H - slope), (nw, H))), ('neck_P', nfP), ('neck_N', nfN),
        ('sh_N', line((-nw, H), (-shw, H - slope))), ('arm_N', aN), ('side_N', line((-hw, armb), (-hw, 0)))], x_off=0.005)
    nb = curve(lambda t: (nw * math.cos(t * PI), H - bd * math.sin(t * PI)))
    back = cdt_panel("back", [
        ('hem', line((-hw, 0), (hw, 0))), ('side_P', line((hw, 0), (hw, armb))), ('arm_P', aP),
        ('sh_P', line((shw, H - slope), (nw, H))), ('neck', nb),
        ('sh_N', line((-nw, H), (-shw, H - slope))), ('arm_N', aN), ('side_N', line((-hw, armb), (-hw, 0)))])
    front.arr = arr_body2(True, z_hem, P['Rc'], P['d0f'])
    back.arr = arr_body2(False, z_hem, P['Rc'], P['d0b'])

    nx = 2 * NA; L = P['sl_len']; ny = round(L / CELL)
    wt, wh, cap = P['sl_top'], P['sl_hem'], P['sl_cap']
    bot = [((i / nx - 0.5) * wh, 0.0) for i in range(nx + 1)]
    top = [((i / nx - 0.5) * wt, L - cap * (1 - math.cos(PI * (2 * i / nx - 1))) / 2) for i in range(nx + 1)]
    slL = grid_panel("sleeve_L", nx, ny, bot, top); slR = slL.mirrored("sleeve_R")
    slL.arr_k = arr_tube2(slL, arm, M_L, P['t_head'], L)
    slR.arr_k = arr_tube2(slR, arm, M_L, P['t_head'], L, mirror=True)
    cw, ch, cr = P['cuff_w'], P['cuff_h'], P['cuff_rows']
    cuL = grid_panel("cuff_L", nx, cr, [((i / nx - 0.5) * cw, 0.0) for i in range(nx + 1)], [((i / nx - 0.5) * cw, ch) for i in range(nx + 1)])
    cuR = cuL.mirrored("cuff_R")
    cuL.arr_k = arr_cuff(cuL, arm, M_L); cuR.arr_k = arr_cuff(cuR, arm, M_L, mirror=True)
    cuL.rest_k = arr_cuff(cuL, arm, Matrix.Identity(4)); cuR.rest_k = arr_cuff(cuR, arm, Matrix.Identity(4), mirror=True)
    nbd = 2 * (len(nfP) - 1) + len(nb) - 1
    bl, bh = P['band_len'], P['band_h']
    band = grid_panel("collar", nbd, P['band_rows'], [((i / nbd - 0.5) * bl, 0.0) for i in range(nbd + 1)],
                      [((i / nbd - 0.5) * bl, bh) for i in range(nbd + 1)])
    ring, dz, raw = fit_neck_ring(P['_bvh'], bl, P['neck'])
    print("collar ring: raised %.1f mm, %.1f cm round before easing to %.1f cm" % (dz * 1000, raw * 100, bl * 100))
    band.arr = arr_fixed_band(bl, bh, ring, P['neck']['lean'])

    front.uv = (1.00, 1.20); back.uv = (1.00, 0.40)
    slL.uv = (1.58, 1.36); slR.uv = (0.42, 1.36)
    cuL.uv = (1.58, 1.22); cuR.uv = (0.42, 1.22)
    band.uv = (1.00, 0.30)
    for p in (front, back, slL, slR, cuL, cuR, band):
        g.add(p)
    g.finalize_offsets()
    ch_ = g.chain
    g.sew(ch_([(front, 'sh_P')])[0], ch_([(back, 'sh_N')])[0], 'shoulder_L')
    g.sew(ch_([(front, 'sh_N')])[0], ch_([(back, 'sh_P')])[0], 'shoulder_R')
    g.sew(ch_([(front, 'side_P')])[0], ch_([(back, 'side_N')])[0], 'side_L')
    g.sew(ch_([(front, 'side_N')])[0], ch_([(back, 'side_P')])[0], 'side_R')
    g.sew_chain(ch_([(slL, 'top')])[0], [ch_([(front, 'arm_P')])[0], ch_([(back, 'arm_N')])[0]], 'armhole_L')
    g.sew_chain(ch_([(slR, 'top')])[0], [ch_([(front, 'arm_N')])[0][::-1], ch_([(back, 'arm_P')])[0][::-1]], 'armhole_R')
    for s, c in ((slL, cuL), (slR, cuR)):
        g.sew(ch_([(s, 'left')])[0], ch_([(s, 'right')])[0], 'underarm')
        g.sew(ch_([(s, 'bottom')])[0], ch_([(c, 'top')])[0], 'cuff')
        g.sew(ch_([(c, 'left')])[0], ch_([(c, 'right')])[0], 'cuffside')
    n1 = ch_([(front, 'neck_P')])[0][::-1]; n2 = ch_([(back, 'neck')])[0][::-1]; n3 = ch_([(front, 'neck_N')])[0][::-1]
    g.sew_chain(ch_([(band, 'bottom')])[0], [n1, n2, n3], 'neck')
    g.sew(ch_([(band, 'left')])[0], ch_([(band, 'right')])[0], 'collar_front')


# ==================================================================== women
def build_women(g, P, arm, M_L):
    W, H, slope, ah = P['W'], P['H'], P['slope'], P['ah']
    nw, fd, bd, slit, gap = P['nw'], P['fd'], P['bd'], P['slit'], P['slit_gap']
    hw = W / 2; NA = P['N_ARM']
    z_hem = P['z_top'] - H
    armb = H - slope - ah
    nfP = curve(lambda t: (gap + (nw - gap) * math.cos(t * PI / 2), H - fd * math.sin(t * PI / 2)))
    nfN = [(-x, y) for x, y in nfP][::-1]
    NSL = round(slit / CELL)
    bulge = P.get('slit_bulge', 0.0)       # the slit is cut as a narrow leaf, so that it shows as a keyhole when tied at the top
    slP = curve(lambda t: (gap * (1 - t) + bulge * math.sin(PI * t), H - fd - slit * t), NSL)
    slN = [(-x, y) for x, y in slP][::-1]
    front = cdt_panel("front", [
        ('hem', line((-hw, 0), (hw, 0))), ('side_P', line((hw, 0), (hw, armb))),
        ('arm_P', line((hw, armb), (hw, H - slope), NA)), ('sh_P', line((hw, H - slope), (nw, H))),
        ('neck_P', nfP), ('slit_P', slP),
        ('slit_N', slN), ('neck_N', nfN),
        ('sh_N', line((-nw, H), (-hw, H - slope))), ('arm_N', line((-hw, H - slope), (-hw, armb), NA)),
        ('side_N', line((-hw, armb), (-hw, 0)))])
    nb = curve(lambda t: (nw * math.cos(t * PI), H - bd * math.sin(t * PI)))
    back = cdt_panel("back", [
        ('hem', line((-hw, 0), (hw, 0))), ('side_P', line((hw, 0), (hw, armb))),
        ('arm_P', line((hw, armb), (hw, H - slope), NA)), ('sh_P', line((hw, H - slope), (nw, H))), ('neck', nb),
        ('sh_N', line((-nw, H), (-hw, H - slope))), ('arm_N', line((-hw, H - slope), (-hw, armb), NA)),
        ('side_N', line((-hw, armb), (-hw, 0)))])
    front.arr = arr_body2(True, z_hem, P['Rc'], P['d0f'])
    back.arr = arr_body2(False, z_hem, P['Rc'], P['d0b'])

    nx = 2 * NA; L = P['sl_len']; ny = round(L / CELL)
    wt, wh, cap = P['sl_top'], P['sl_hem'], P['sl_cap']
    bot = [((i / nx - 0.5) * wh, 0.0) for i in range(nx + 1)]
    top = [((i / nx - 0.5) * wt, L - cap * (1 - math.cos(PI * (2 * i / nx - 1))) / 2) for i in range(nx + 1)]
    slL = grid_panel("sleeve_L", nx, ny, bot, top); slR = slL.mirrored("sleeve_R")
    slL.arr_k = arr_tube2(slL, arm, M_L, P['t_head'], L)
    slR.arr_k = arr_tube2(slR, arm, M_L, P['t_head'], L, mirror=True)
    cw, ch, cr = P['cuff_w'], P['cuff_h'], P['cuff_rows']
    cuL = grid_panel("cuff_L", nx, cr, [((i / nx - 0.5) * cw, 0.0) for i in range(nx + 1)], [((i / nx - 0.5) * cw, ch) for i in range(nx + 1)])
    cuR = cuL.mirrored("cuff_R")
    cuL.arr_k = arr_cuff(cuL, arm, M_L); cuR.arr_k = arr_cuff(cuR, arm, M_L, mirror=True)
    cuL.rest_k = arr_cuff(cuL, arm, Matrix.Identity(4)); cuR.rest_k = arr_cuff(cuR, arm, Matrix.Identity(4), mirror=True)
    nbd = 2 * (len(nfP) - 1) + len(nb) - 1
    bl, bh = P['band_len'], P['band_h']
    band = grid_panel("neckband", nbd, P['band_rows'], [((i / nbd - 0.5) * bl, 0.0) for i in range(nbd + 1)],
                      [((i / nbd - 0.5) * bl, bh) for i in range(nbd + 1)])
    ring, dz, raw = fit_neck_ring(P['_bvh'], bl, P['neck'])
    print("neck band ring: raised %.1f mm, %.1f cm round before easing to %.1f cm" % (dz * 1000, raw * 100, bl * 100))
    band.arr = arr_fixed_band(bl, bh, ring, P['neck']['lean'], P['neck'].get('inward', 0.0))

    front.uv = (1.00, 1.32); back.uv = (1.00, 0.62)
    slL.uv = (1.65, 1.42); slR.uv = (0.35, 1.42)
    cuL.uv = (1.65, 1.20); cuR.uv = (0.35, 1.20)
    band.uv = (1.00, 0.52)
    for p in (front, back, slL, slR, cuL, cuR, band):
        g.add(p)
    g.finalize_offsets()
    ch_ = g.chain
    g.sew(ch_([(front, 'sh_P')])[0], ch_([(back, 'sh_N')])[0], 'shoulder_L')
    g.sew(ch_([(front, 'sh_N')])[0], ch_([(back, 'sh_P')])[0], 'shoulder_R')
    g.sew(ch_([(front, 'side_P')])[0], ch_([(back, 'side_N')])[0], 'side_L')
    g.sew(ch_([(front, 'side_N')])[0], ch_([(back, 'side_P')])[0], 'side_R')
    g.sew_chain(ch_([(slL, 'top')])[0], [ch_([(front, 'arm_P')])[0], ch_([(back, 'arm_N')])[0]], 'armhole_L')
    g.sew_chain(ch_([(slR, 'top')])[0], [ch_([(front, 'arm_N')])[0][::-1], ch_([(back, 'arm_P')])[0][::-1]], 'armhole_R')
    for s, c in ((slL, cuL), (slR, cuR)):
        g.sew(ch_([(s, 'left')])[0], ch_([(s, 'right')])[0], 'underarm')
        g.sew(ch_([(s, 'bottom')])[0], ch_([(c, 'top')])[0], 'cuff')
        g.sew(ch_([(c, 'left')])[0], ch_([(c, 'right')])[0], 'cuffside')
    n1 = ch_([(front, 'neck_P')])[0][::-1]; n2 = ch_([(back, 'neck')])[0][::-1]; n3 = ch_([(front, 'neck_N')])[0][::-1]
    g.sew_chain(ch_([(band, 'bottom')])[0], [n1, n2, n3], 'neck')
    g.sew(ch_([(band, 'left')])[0], ch_([(band, 'right')])[0], 'bandtie')


BUILDERS = dict(men=build_men, women=build_women)
def zones_men(P):
    Z = P1.zones_men(P)
    for z in Z:                      # the cuff band sits in the middle of the cuff, whatever its height
        if z['id'].startswith('cuff_'):
            y0 = (P['cuff_h'] - 0.03) / 2
            z['rect'] = (-P['cuff_w'] / 2, y0, P['cuff_w'] / 2, y0 + 0.03)
    return Z


def zones_women(P):
    Z = P1.zones_women(P)
    H, fd = P['H'], P['fd']
    for z in Z:                      # the bands beside the slit stand clear of the keyhole
        if z['id'] in ('slit_L', 'slit_R'):
            x0, x1 = 0.014, 0.044
            y0, y1 = H - fd - 0.125, H - fd - 0.005
            z['rect'] = (x0, y0, x1, y1) if z['id'] == 'slit_L' else (-x1, y0, -x0, y1)
    return Z


ZONES = dict(men=zones_men, women=zones_women)

# body2.py - helpers for the real (scanned-style) bodies: arm centre line, arm raising by skinning.
import bpy, json, math, os
import numpy as np
from mathutils import Vector, Matrix

HERE = os.path.dirname(os.path.abspath(__file__))


def load_meas(which):
    return json.load(open(os.path.join(HERE, "work", which + "_body.json")))


class ArmLine:
    """Centre line of the wearer's left arm in the body's own (rest) pose: shoulder joint J ->
    elbow -> wrist -> end of the hand. t is the distance along it from J (negative = above J)."""
    def __init__(self, M):
        self.J = np.array(M["J"]); self.E = np.array(M["elbow"]); self.Wr = np.array(M["wrist"]); self.H = np.array(M["hand_end"])
        self.pts = [self.J, self.E, self.Wr, self.H]
        self.ts = [0.0]
        for a, b in zip(self.pts[:-1], self.pts[1:]):
            self.ts.append(self.ts[-1] + float(np.linalg.norm(b - a)))
        self.t_elbow, self.t_wrist, self.tmax = self.ts[1], self.ts[2], self.ts[3]
        sec = sorted(M["arm_sections"])
        self.rt = [0.0] + [s[0] for s in sec] + [self.t_wrist, self.t_wrist + 0.05, self.tmax]
        self.rr = [0.058] + [s[2] for s in sec] + [M["wrist_girth"] / (2 * math.pi), 0.040, 0.030]

    def point(self, t):
        if t <= 0:
            d = (self.E - self.J) / np.linalg.norm(self.E - self.J)
            return self.J + d * t, d
        for k in range(3):
            if t <= self.ts[k + 1] or k == 2:
                a, b = self.pts[k], self.pts[k + 1]
                d = (b - a) / np.linalg.norm(b - a)
                return a + d * (t - self.ts[k]), d
    def tangent(self, t):
        # blend the direction over 6 cm round the elbow and the wrist so that tubes do not kink
        _, d0 = self.point(t - 0.03); _, d1 = self.point(t + 0.03)
        d = d0 + d1
        return d / np.linalg.norm(d)

    def frame(self, t):
        c, _ = self.point(t); tg = self.tangent(t)
        ex = np.array([1.0, 0.0, 0.0]); ex = ex - tg * (ex @ tg); ex /= np.linalg.norm(ex)      # outer side of the arm
        ey = np.cross(ex, tg)                                                                    # towards the back
        return Vector(c), Vector(ex), Vector(ey), Vector(tg)

    def radius(self, t):
        return float(np.interp(t, self.rt, self.rr))


def raise_matrix(J, deg, side=1):
    """Rotation about the front-back axis through the shoulder joint that lifts the arm by deg."""
    a = math.radians(deg) * (-1 if side > 0 else 1)
    Jv = Vector((side * J[0], J[1], J[2]))
    return Matrix.Translation(Jv) @ Matrix.Rotation(a, 4, 'Y') @ Matrix.Translation(-Jv)


class Skin:
    """Linear blend between the rest body and the body with rigidly lifted arms (weights armL / armR)."""
    def __init__(self, ob, J):
        self.ob = ob; me = ob.data; n = len(me.vertices)
        at = me.attributes.get("rest")
        if at is None:
            at = me.attributes.new("rest", 'FLOAT_VECTOR', 'POINT')
            co = np.zeros(n * 3); me.vertices.foreach_get("co", co); at.data.foreach_set("vector", co)
        self.rest = np.zeros(n * 3); at.data.foreach_get("vector", self.rest); self.rest = self.rest.reshape(-1, 3)
        self.w = {}
        for nm in ("armL", "armR"):
            w = np.zeros(n); gi = ob.vertex_groups[nm].index
            for v in me.vertices:
                for g in v.groups:
                    if g.group == gi:
                        w[v.index] = g.weight
            self.w[nm] = w
        self.J = J

    def rebase(self):
        """Make the present shape the new rest shape (used after posing to the final arm angle and carving)."""
        me = self.ob.data; n = len(me.vertices)
        co = np.zeros(n * 3); me.vertices.foreach_get("co", co)
        me.attributes["rest"].data.foreach_set("vector", co); self.rest = co.reshape(-1, 3).copy()

    def pose(self, deg):
        co = self.rest.copy()
        for nm, side in (("armL", 1), ("armR", -1)):
            M = np.array(raise_matrix(self.J, deg, side))
            moved = self.rest @ M[:3, :3].T + M[:3, 3]
            co += self.w[nm][:, None] * (moved - self.rest)
        self.ob.data.vertices.foreach_set("co", co.ravel())
        self.ob.data.update()


def pose_stops(J, deg):
    """The cuff rests are rigid parts of the arms: lifted by deg from the body's original pose."""
    for nm, side in (("StopL", 1), ("StopR", -1)):
        o = bpy.data.objects.get(nm)
        if o is not None:
            o.matrix_world = raise_matrix(J, deg, side)

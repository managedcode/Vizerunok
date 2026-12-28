# render2.py -- <file.blend> <out_prefix> [options]      (v2: shirt on a person, scanned linen)
#   --views front,q_left,side,back,q_right,neck,shoulder,armpit,sleeve     (default: front)
#   --linen white|black|none   scanned linen (27 cm per tile) tinted, or a plain colour
#   --emb <rgba png>           embroidery layer laid over the linen with the shirt UVs
#   --shirt <name>             shirt object (default: object with a "garment" property, else "shirt")
#   --show a,b,c               other objects to render (e.g. Body  or  body,clothes)
#   --ao                       multiply the colours with the baked vertex colours (attribute "Color")
#   --res <height> --samples <n> --focus shirt|all
import bpy, sys, os, math
from mathutils import Vector

argv = sys.argv[sys.argv.index("--") + 1:]
blend, outp = argv[0], argv[1]
def opt(name, default=None, flag=False):
    if name in argv:
        return True if flag else argv[argv.index(name) + 1]
    return default
views = opt("--views", "front").split(",")
linen = opt("--linen", "white"); emb = opt("--emb")
show = [s for s in opt("--show", "").split(",") if s]
use_ao = opt("--ao", False, True)
H = int(opt("--res", 1400)); Wd = int(H * 3 / 4)
samples = int(opt("--samples", 32))
focus = opt("--focus", "all")
LIN = os.path.join(os.environ["LINEN"], "")  # folder with the three rough_linen files
ATLAS_M, TILE_M = 2.0, 0.27

bpy.ops.wm.open_mainfile(filepath=blend)
sc = bpy.context.scene
sname = opt("--shirt")
shirt = bpy.data.objects.get(sname) if sname else (next((o for o in bpy.data.objects if "garment" in o.keys()), None) or bpy.data.objects.get("shirt"))
others = [bpy.data.objects[n] for n in show if n in bpy.data.objects]
vis = [shirt] + others
for o in bpy.data.objects:
    o.hide_render = o not in vis
    o.hide_viewport = False
    if o.type == 'MESH':
        for m in o.modifiers:
            if m.type == 'CLOTH':
                m.show_render = False; m.show_viewport = False


def ao_factor(nt):
    a = nt.nodes.new("ShaderNodeAttribute"); a.attribute_name = "Color"
    return a.outputs["Color"]


def linen_mat(kind):
    mat = bpy.data.materials.new("Linen_" + kind); mat.use_nodes = True
    nt = mat.node_tree; nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial"); bsdf = nt.nodes.new("ShaderNodeBsdfPrincipled")
    nt.links.new(bsdf.outputs[0], out.inputs[0])
    for nm, val in (("Sheen Weight", 0.3), ("Sheen Roughness", 0.5), ("Specular IOR Level", 0.2)):
        if nm in bsdf.inputs:
            bsdf.inputs[nm].default_value = val
    tint = {"white": (0.70, 0.68, 0.62, 1), "black": (0.030, 0.030, 0.034, 1), "none": (0.80, 0.77, 0.70, 1)}[kind]
    uv = nt.nodes.new("ShaderNodeTexCoord")
    col = None
    if kind in ("white", "black"):
        mp = nt.nodes.new("ShaderNodeMapping"); s = ATLAS_M / TILE_M; mp.inputs["Scale"].default_value = (s, s, 1)
        nt.links.new(uv.outputs["UV"], mp.inputs[0])
        def tex(fn, cs):
            t = nt.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(LIN + fn); t.image.colorspace_settings.name = cs
            nt.links.new(mp.outputs[0], t.inputs[0]); return t
        td = tex("rough_linen_diff_2k.jpg", "sRGB"); tn = tex("rough_linen_nor_gl_2k.jpg", "Non-Color"); tr = tex("rough_linen_rough_2k.jpg", "Non-Color")
        bw = nt.nodes.new("ShaderNodeRGBToBW"); nt.links.new(td.outputs["Color"], bw.inputs[0])
        mul = nt.nodes.new("ShaderNodeMath"); mul.operation = 'MULTIPLY'; mul.inputs[1].default_value = 1.0 / 0.40   # scan's mean luminance (linear)
        nt.links.new(bw.outputs[0], mul.inputs[0])
        mx = nt.nodes.new("ShaderNodeMix"); mx.data_type = 'RGBA'; mx.blend_type = 'MULTIPLY'; mx.inputs[0].default_value = 1.0
        mx.inputs[6].default_value = tint; nt.links.new(mul.outputs[0], mx.inputs[7])
        col = mx.outputs[2]
        nm_ = nt.nodes.new("ShaderNodeNormalMap"); nm_.inputs["Strength"].default_value = 1.0
        nt.links.new(tn.outputs["Color"], nm_.inputs["Color"]); nt.links.new(nm_.outputs[0], bsdf.inputs["Normal"])
        nt.links.new(tr.outputs["Color"], bsdf.inputs["Roughness"])
    else:
        rgb = nt.nodes.new("ShaderNodeRGB"); rgb.outputs[0].default_value = tint; col = rgb.outputs[0]
        bsdf.inputs["Roughness"].default_value = 0.9
    if emb:
        te = nt.nodes.new("ShaderNodeTexImage"); te.image = bpy.data.images.load(emb); te.interpolation = 'Cubic'
        nt.links.new(uv.outputs["UV"], te.inputs[0])
        geo = nt.nodes.new("ShaderNodeNewGeometry")
        inv = nt.nodes.new("ShaderNodeMath"); inv.operation = 'SUBTRACT'; inv.inputs[0].default_value = 1.0
        nt.links.new(geo.outputs["Backfacing"], inv.inputs[1])
        fac = nt.nodes.new("ShaderNodeMath"); fac.operation = 'MULTIPLY'
        nt.links.new(te.outputs["Alpha"], fac.inputs[0]); nt.links.new(inv.outputs[0], fac.inputs[1])
        m2 = nt.nodes.new("ShaderNodeMix"); m2.data_type = 'RGBA'
        nt.links.new(fac.outputs[0], m2.inputs[0]); nt.links.new(col, m2.inputs[6]); nt.links.new(te.outputs["Color"], m2.inputs[7])
        col = m2.outputs[2]
    if use_ao:
        m3 = nt.nodes.new("ShaderNodeMix"); m3.data_type = 'RGBA'; m3.blend_type = 'MULTIPLY'; m3.inputs[0].default_value = 1.0
        nt.links.new(col, m3.inputs[6]); nt.links.new(ao_factor(nt), m3.inputs[7]); col = m3.outputs[2]
    nt.links.new(col, bsdf.inputs["Base Color"])
    return mat


def plain_mat(name, rgba, rough=0.92):
    mat = bpy.data.materials.new(name); mat.use_nodes = True
    nt = mat.node_tree; b = nt.nodes["Principled BSDF"]
    b.inputs["Roughness"].default_value = rough
    if use_ao:
        rgb = nt.nodes.new("ShaderNodeRGB"); rgb.outputs[0].default_value = rgba
        m3 = nt.nodes.new("ShaderNodeMix"); m3.data_type = 'RGBA'; m3.blend_type = 'MULTIPLY'; m3.inputs[0].default_value = 1.0
        nt.links.new(rgb.outputs[0], m3.inputs[6]); nt.links.new(ao_factor(nt), m3.inputs[7]); nt.links.new(m3.outputs[2], b.inputs["Base Color"])
    else:
        b.inputs["Base Color"].default_value = rgba
    return mat

shirt.data.materials.clear(); shirt.data.materials.append(linen_mat(linen))
COL = {"Body": (0.25, 0.45, 0.8, 1), "Trousers": (0.2, 0.2, 0.25, 1), "StopL": (0.9, 0.3, 0.2, 1), "StopR": (0.9, 0.3, 0.2, 1),
       "body": (0.36, 0.36, 0.37, 1), "clothes": (0.05, 0.055, 0.065, 1)}
for o in others:
    o.data.materials.clear(); o.data.materials.append(plain_mat("M_" + o.name, COL.get(o.name, (0.6, 0.6, 0.6, 1))))
for o in vis:
    if not o.get("keep_shading"):
        for p in o.data.polygons:
            p.use_smooth = True

dg = bpy.context.evaluated_depsgraph_get()
def bbox(obs):
    pts = []
    for o in obs:
        ev = o.evaluated_get(dg)
        pts += [o.matrix_world @ v.co for v in ev.data.vertices]
    lo = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
    hi = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
    return lo, hi
slo, shi = bbox([shirt])
lo, hi = bbox(vis if focus == "all" else [shirt])
if focus == "all":       # the person is framed from mid-thigh up
    lo.z = max(lo.z, slo.z - 0.22)
cen = (lo + hi) / 2; size = hi - lo

world = bpy.data.worlds.new("W"); sc.world = world; world.use_nodes = True
wn = world.node_tree; bg = wn.nodes["Background"]
bg.inputs[0].default_value = (1, 1, 1, 1); bg.inputs[1].default_value = 0.16
bg2 = wn.nodes.new("ShaderNodeBackground"); bg2.inputs[0].default_value = (0.80, 0.80, 0.80, 1)
lp = wn.nodes.new("ShaderNodeLightPath"); mx = wn.nodes.new("ShaderNodeMixShader")
wn.links.new(lp.outputs["Is Camera Ray"], mx.inputs[0]); wn.links.new(bg.outputs[0], mx.inputs[1]); wn.links.new(bg2.outputs[0], mx.inputs[2])
wn.links.new(mx.outputs[0], wn.nodes["World Output"].inputs[0])
rig = bpy.data.objects.new("Rig", None); sc.collection.objects.link(rig); rig.location = cen
def area(name, loc, power, size_):
    l = bpy.data.lights.new(name, 'AREA'); l.energy = power; l.size = size_
    o = bpy.data.objects.new(name, l); sc.collection.objects.link(o); o.parent = rig; o.location = loc
    o.rotation_euler = (-Vector(loc)).to_track_quat('-Z', 'Y').to_euler()
k = 1.6 if linen == "black" else 1.0
area("Key", (-2.3, -1.9, 1.9), 230 * k, 1.6); area("Fill", (2.4, -1.8, 0.2), 24 * k, 2.5)
area("Rim", (0.5, 2.6, 1.6), 44 * k, 2.0); area("Under", (0.0, -1.5, -1.6), 7 * k, 2.0)
cam_d = bpy.data.cameras.new("Cam"); cam = bpy.data.objects.new("Cam", cam_d); sc.collection.objects.link(cam); sc.camera = cam
cam_d.lens = 90; cam_d.sensor_width = 36; cam_d.clip_start = 0.05; cam_d.clip_end = 50
sc.render.engine = 'BLENDER_EEVEE'
sc.render.resolution_x = Wd; sc.render.resolution_y = H; sc.render.resolution_percentage = 100
sc.render.image_settings.file_format = 'PNG'; sc.render.film_transparent = False
sc.view_settings.view_transform = 'Standard'; sc.view_settings.look = 'None'
ee = sc.eevee; ee.taa_render_samples = samples; ee.use_shadows = True; ee.use_raytracing = True
try:
    ee.ray_tracing_options.resolution_scale = '1'; ee.fast_gi_method = 'GLOBAL_ILLUMINATION'; ee.fast_gi_distance = 0.4; ee.use_fast_gi = True
except Exception as e:
    print("eevee opts:", e)
for l in bpy.data.lights:
    try:
        l.use_shadow_jitter = True; l.shadow_jitter_overblur = 10
    except Exception:
        pass


def frame(target, width, height, az_deg, elev_deg=4.0):
    fov_v = 2 * math.atan(18.0 / cam_d.lens)
    d = (max(height, width * H / Wd) / 2) / math.tan(fov_v / 2)
    az = math.radians(az_deg); el = math.radians(elev_deg)
    pos = target + Vector((math.sin(az) * math.cos(el), -math.cos(az) * math.cos(el), math.sin(el))) * d
    cam.location = pos; cam.rotation_euler = (target - pos).to_track_quat('-Z', 'Y').to_euler(); rig.rotation_euler = (0, 0, az)

AZ = {'front': 0, 'q_left': -38, 'side': -90, 'back': 180, 'q_right': 38, 'side_r': 90, 'q_back': 142}
for v in views:
    if v in AZ:
        frame(cen, max(size.x, size.y) * 1.10, size.z * 1.10, AZ[v])
    elif v == 'neck':
        frame(Vector((0, cen.y, shi.z - 0.10)), 0.42, 0.46, 0, 6.0)
    elif v == 'shoulder':        # wearer's left shoulder from the front-left
        frame(Vector((0.17, cen.y, shi.z - 0.12)), 0.42, 0.46, 30, 6.0)
    elif v == 'shoulder_back':
        frame(Vector((0.17, cen.y, shi.z - 0.12)), 0.42, 0.46, 150, 6.0)
    elif v == 'neck_back':
        frame(Vector((0, cen.y, shi.z - 0.10)), 0.42, 0.46, 180, 12.0)
    elif v == 'neck_side':
        frame(Vector((0, cen.y, shi.z - 0.10)), 0.42, 0.46, -90, 6.0)
    elif v == 'cuff':
        frame(Vector((shi.x - 0.06, cen.y - 0.03, slo.z + 0.10)), 0.30, 0.34, 20, 8.0)
    elif v == 'armpit':
        frame(Vector((0.20, cen.y, shi.z - 0.30)), 0.40, 0.46, 12, -4.0)
    elif v == 'sleeve':
        frame(Vector((shi.x - 0.14, cen.y, slo.z + (shi.z - slo.z) * 0.42)), 0.44, 0.78, 32, 3.0)
    elif v == 'top':
        frame(cen, max(size.x, size.y) * 1.10, size.z * 1.10, 0, 55.0)
    else:
        continue
    sc.render.filepath = outp + "_" + v + ".png"
    bpy.ops.render.render(write_still=True)
    print("RENDERED", sc.render.filepath)

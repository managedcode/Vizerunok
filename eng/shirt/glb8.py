#!/usr/bin/env python3
# glb8.py <in.glb> [out.glb] - rewrites every COLOR_0 accessor as 8-bit normalised VEC4 (Blender's exporter writes 16 bit)
import sys, json, struct
import numpy as np
src = sys.argv[1]; dst = sys.argv[2] if len(sys.argv) > 2 else src
d = open(src, 'rb').read()
jl = struct.unpack_from('<I', d, 12)[0]; g = json.loads(d[20:20 + jl])
b0 = 20 + jl + 8; bl = struct.unpack_from('<I', d, 20 + jl)[0]; binc = d[b0:b0 + bl]
col_acc = set(p['attributes']['COLOR_0'] for m in g['meshes'] for p in m['primitives'] if 'COLOR_0' in p['attributes'])
col_view = {g['accessors'][a]['bufferView']: a for a in col_acc}
DT = {5121: np.uint8, 5123: np.uint16, 5126: np.float32}
out = bytearray()
for vi, bv in enumerate(g['bufferViews']):
    raw = binc[bv.get('byteOffset', 0): bv.get('byteOffset', 0) + bv['byteLength']]
    if vi in col_view:
        ac = g['accessors'][col_view[vi]]
        ncomp = 4 if ac['type'] == 'VEC4' else 3
        a = np.frombuffer(raw, dtype=DT[ac['componentType']], count=ac['count'] * ncomp).reshape(-1, ncomp).astype(np.float64)
        if ac['componentType'] == 5123: a /= 65535.0
        elif ac['componentType'] == 5121: a /= 255.0
        if ncomp == 3: a = np.c_[a, np.ones(len(a))]
        raw = np.clip(np.round(a * 255), 0, 255).astype(np.uint8).tobytes()
        ac['componentType'] = 5121; ac['normalized'] = True; ac['type'] = 'VEC4'; ac.pop('byteOffset', None)
        bv.pop('byteStride', None)
    while len(out) % 4:
        out.append(0)
    bv['byteOffset'] = len(out); bv['byteLength'] = len(raw)
    out += raw
while len(out) % 4:
    out.append(0)
g['buffers'][0]['byteLength'] = len(out)
js = json.dumps(g, separators=(',', ':')).encode()
while len(js) % 4:
    js += b' '
total = 12 + 8 + len(js) + 8 + len(out)
open(dst, 'wb').write(struct.pack('<4sII', b'glTF', 2, total) + struct.pack('<I4s', len(js), b'JSON') + js + struct.pack('<I4s', len(out), b'BIN\x00') + bytes(out))
print("glb8:", dst, total, "bytes,", len(col_acc), "colour accessors now 8 bit")

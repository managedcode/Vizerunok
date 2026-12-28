#!/usr/bin/env python3
# glbinfo.py <file.glb> - what is inside: meshes, attributes with component types, triangle counts, bounds
import sys, json, struct
d = open(sys.argv[1], 'rb').read()
jl = struct.unpack_from('<I', d, 12)[0]; g = json.loads(d[20:20 + jl])
CT = {5120: 'i8', 5121: 'u8', 5122: 'i16', 5123: 'u16', 5125: 'u32', 5126: 'f32'}
print(sys.argv[1].split('/')[-1], len(d), "bytes; nodes:", [(n.get('name'), n.get('translation'), n.get('rotation')) for n in g['nodes']])
for m in g['meshes']:
    for p in m['primitives']:
        at = {}
        for k, a in p['attributes'].items():
            ac = g['accessors'][a]
            at[k] = "%s %s%s n=%d" % (ac['type'], CT[ac['componentType']], ' norm' if ac.get('normalized') else '', ac['count'])
        ia = g['accessors'][p['indices']]
        pos = g['accessors'][p['attributes']['POSITION']]
        print("  mesh %-8s tris %6d  material %s" % (m['name'], ia['count'] // 3, g['materials'][p['material']]['name'] if 'material' in p else None))
        for k, v in at.items():
            print("      %-11s %s" % (k, v))
        print("      bounds min %s max %s" % ([round(x, 3) for x in pos['min']], [round(x, 3) for x in pos['max']]))
print("  images:", [(i.get('name'), i.get('mimeType')) for i in g.get('images', [])], "textures:", len(g.get('textures', [])))

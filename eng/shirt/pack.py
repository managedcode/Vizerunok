# out/<name>.glb with floats -> small GLB with KHR_mesh_quantization; usage: in out
import json,struct,sys
import numpy as np
src,dst=sys.argv[1:3]; b=open(src,'rb').read(); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); data=b[28+n:]
T={5126:'<f4',5121:'u1',5123:'<u2'}; W={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4}
def read(i):
    a=j['accessors'][i]; v=j['bufferViews'][a['bufferView']]; o=v.get('byteOffset',0)+a.get('byteOffset',0); w=W[a['type']]
    return np.frombuffer(data,T[a['componentType']],a['count']*w,o).reshape(-1,w)
meshes={m['name']:{**{k:read(i) for k,i in m['primitives'][0]['attributes'].items()},'index':read(m['primitives'][0]['indices'])} for m in j['meshes']}
scale=float(max(abs(m['POSITION']).max() for m in meshes.values())); blob=bytearray(); views=[]; accs=[]
def put(a,target,kind,ctype,norm=False,stride=None,**k):
    while len(blob)%4: blob.append(0)
    v={'buffer':0,'byteOffset':len(blob),'byteLength':a.nbytes,'target':target}; 
    if stride: v['byteStride']=stride
    blob.extend(a.tobytes()); views.append(v); accs.append({'bufferView':len(views)-1,'componentType':ctype,'count':len(a) if stride else a.size,'type':kind,**({'normalized':True} if norm else {}),**k}); return len(accs)-1
pad=lambda a,t: np.hstack([a,np.zeros((len(a),4-a.shape[1]),a.dtype)]).astype(t)
out=[]
for name in('shirt','body','clothes'):
    m=meshes[name]; p=np.rint(m['POSITION']/scale*32767).astype('<i2'); q={}
    q['POSITION']=put(pad(p,'<i2'),34962,'VEC3',5122,True,8,min=(p.min(0)/32767).tolist(),max=(p.max(0)/32767).tolist())
    q['NORMAL']=put(pad(np.rint(m['NORMAL']*127),'i1'),34962,'VEC3',5120,True,4)
    if 'TEXCOORD_0' in m: assert 0<=m['TEXCOORD_0'].min() and m['TEXCOORD_0'].max()<=1; q['TEXCOORD_0']=put(np.rint(m['TEXCOORD_0']*65535).astype('<u2'),34962,'VEC2',5123,True,4)
    q['COLOR_0']=put(np.maximum(m['COLOR_0'],110 if name=='shirt' else 40).astype('u1'),34962,'VEC4',5121,True,4)
    out.append({'name':name,'primitives':[{'attributes':q,'indices':put(m['index'].astype('<u2').ravel(),34963,'SCALAR',5123)}]})
    print(name,len(p),'vertices',m['index'].size//3,'triangles y',m['POSITION'][:,1].min().round(3),m['POSITION'][:,1].max().round(3),'color a',m['COLOR_0'][:,3].min())
while len(blob)%4: blob.append(0)
doc={'asset':{'version':'2.0','generator':'Vizerunok'},'extensionsUsed':['KHR_mesh_quantization'],'extensionsRequired':['KHR_mesh_quantization'],'scene':0,'scenes':[{'nodes':[0,1,2]}],'nodes':[{'mesh':i,'name':m['name'],'scale':[scale]*3} for i,m in enumerate(out)],'meshes':out,'accessors':accs,'bufferViews':views,'buffers':[{'byteLength':len(blob)}]}
s=json.dumps(doc,separators=(',',':')).encode(); s+=b' '*(-len(s)%4)
open(dst,'wb').write(struct.pack('<4sII',b'glTF',2,28+len(s)+len(blob))+struct.pack('<I4s',len(s),b'JSON')+s+struct.pack('<I4s',len(blob),b'BIN\0')+blob)

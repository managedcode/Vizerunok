"""Art-direction prototype: every school is an alphabet of full-bleed 24x24 tiles on one shared grid."""
import hashlib, math
R=math.radians
def f(x): 
    s=f'{x:.2f}'.rstrip('0').rstrip('.'); return '0' if s in('-0','') else s
def rot(x,y,a): c,s=math.cos(R(a)),math.sin(R(a)); return x*c-y*s,x*s+y*c
class O: round=0.0; calm=0.0   # generator options: 0 = sharp/busy, 1 = round/calm
def softpath(pts):
    """Round the corners of a polygon. Edges on the tile border are cuts, not outlines: a corner
    there continues in the mirrored neighbour, so half of the rounded corner is drawn."""
    P=[]
    for p in pts:
        if not P or math.hypot(p[0]-P[-1][0],p[1]-P[-1][1])>.02: P.append(p)
    if len(P)>1 and math.hypot(P[0][0]-P[-1][0],P[0][1]-P[-1][1])<=.02: P.pop()
    n=len(P); q=O.round
    if q<=0 or n<3: return 'M'+'L'.join(f'{f(x)} {f(y)}' for x,y in P)+'z'
    E=11.99; side=lambda a,b:next((i for i,t in enumerate((a[0]>=E and b[0]>=E,a[0]<=-E and b[0]<=-E,a[1]>=E and b[1]>=E,a[1]<=-E and b[1]<=-E)) if t),None)
    cut=lambda v,w,share:(lambda L:(lambda d:(v[0]+(w[0]-v[0])*d,v[1]+(w[1]-v[1])*d))(min(q*5.2,L*share)/L))(math.hypot(w[0]-v[0],w[1]-v[1]) or 1)
    out=[]
    for i,v in enumerate(P):
        a,b=P[i-1],P[(i+1)%n]; sa,sb=side(a,v),side(v,b)
        if sa is not None and sb is not None: out.append(('L',v)); continue
        if sa is None and sb is None:
            A,B=cut(v,a,.5*q if q<1 else .5),cut(v,b,.5*q if q<1 else .5); out.append(('L',A)); out.append(('Q',v,B)); continue
        e=sb if sa is None else sa; w=a if sa is None else b; W=cut(v,w,.5*q if q<1 else .5)
        R=(2*v[0]-W[0],W[1]) if e<2 else (W[0],2*v[1]-W[1])
        M=tuple(.25*W[j]+.5*v[j]+.25*R[j] for j in(0,1)); C=((W[0]+v[0])/2,(W[1]+v[1])/2)
        if sa is None: out+= [('L',W),('Q',C,M)]
        else: out+= [('L',M),('Q',C,W)]
    d=''
    for i,c in enumerate(out):
        k='M' if i==0 else c[0]
        d+=k+' '.join(f'{f(x)} {f(y)}' for x,y in c[1:])
    return d+'z'
class T:
    def __init__(s): s.o=[]; s.k=None; s.w=0; s.ox=s.oy=0
    def soft(s,col,d,r):   # same colour stroke with round joins = rounded tips
        if s.k: s.o.append(f'<path fill="{col}" d="{d}" stroke="{s.k}" stroke-width="{f(2*r+2*s.w*.5)}" stroke-linejoin="round"/>'); s.o.append(f'<path fill="{col}" d="{d}" stroke="{col}" stroke-width="{f(max(2*r-s.w,.1))}" stroke-linejoin="round"/>')
        else: s.o.append(f'<path fill="{col}" d="{d}" stroke="{col}" stroke-width="{f(2*r)}" stroke-linejoin="round"/>')
    def raw(s,col,d): s.o.append(f'<path fill="{col}" d="{d}"'+(f' stroke="{s.k}" stroke-width="{s.w}" stroke-linejoin="round"' if s.k else f' stroke="{col}" stroke-width=".1"')+'/>')
    def pt(s,x,y,a=0): x,y=rot(x,y,a); return f'{f(x+s.ox)} {f(y+s.oy)}'
    def lens(s,col,a,r0,r1,w):
        e=O.round*min(w*.62,1.9,(r1-r0)*.2) if w>.3 else 0
        if O.calm and w<O.calm*1.5: return
        if e: r0+=e*.8; r1-=e; w-=e*.75
        h=r1-r0; w/=.75; p=lambda x,y:s.pt(x,-y,a)
        (s.raw if not e else lambda c,d:s.soft(c,d,e))(col,f'M{p(0,r0)}C{p(w,r0+h*.3)} {p(w,r0+h*.7)} {p(0,r1)}C{p(-w,r0+h*.7)} {p(-w,r0+h*.3)} {p(0,r0)}z')
    def drop(s,col,a,r0,r1,w):
        p=lambda x,y:s.pt(x,-y,a); t=r1-w
        s.raw(col,f'M{p(0,r0)}C{p(w*.35,r0+(t-r0)*.3)} {p(w,t-w*.9)} {p(w,t)}A{f(w)} {f(w)} 0 0 0 {p(-w,t)}C{p(-w,t-w*.9)} {p(-w*.35,r0+(t-r0)*.3)} {p(0,r0)}z')
    def dot(s,col,r,x=0,y=0): s.raw(col,f'M{f(x-r+s.ox)} {f(y+s.oy)}a{f(r)} {f(r)} 0 1 0 {f(2*r)} 0a{f(r)} {f(r)} 0 1 0 {f(-2*r)} 0z')
    def poly(s,col,*p):
        p=[(x+s.ox,y+s.oy) for x,y in p]
        if O.calm:
            if abs(sum(p[i-1][0]*p[i][1]-p[i][0]*p[i-1][1] for i in range(len(p))))/2<12*O.calm**2: return
        s.raw(col,softpath(p))
    def rh(s,col,r,x=0,y=0): s.poly(col,(x,y-r),(x+r,y),(x,y+r),(x-r,y))
    def sq(s,col,r,x=0,y=0): s.poly(col,(x-r,y-r),(x+r,y-r),(x+r,y+r),(x-r,y+r))
    def corners(s,col,n):
        for u in(-1,1):
            for v in(-1,1): s.poly(col,(12*u,12*v),((12-n)*u,12*v),(12*u,(12-n)*v))
    def arcs(s,col,r):   # quarter discs in the corners
        for u in(-1,1):
            for v in(-1,1): s.dot(col,r,12*u,12*v)
    def fold(s,col,*p):  # mirror in both axes
        for u in(-1,1):
            for v in(-1,1): s.poly(col,*[(x*u,y*v) for x,y in p])
    def fold8(s,col,*p): s.fold(col,*p); s.fold(col,*[(y,x) for x,y in p])
    def mirror(s,col,*p): s.poly(col,*p); s.poly(col,*[(-x,y) for x,y in p])
    def half(s,col,r,a,x=0,y=0,hole=0):
        p=lambda u,v:(lambda q:f'{f(q[0]+x)} {f(q[1]+y)}')(rot(u,v,a))
        d=f'M{p(-r,0)}A{f(r)} {f(r)} 0 0 1 {p(r,0)}'
        d+=f'L{p(hole,0)}A{f(hole)} {f(hole)} 0 0 0 {p(-hole,0)}z' if hole else 'z'
        s.raw(col,d)
    def cells(s,n,fn):   # stepped weaving, four-way mirrored, n cells to a side
        u=24/n; by={}
        for j in range(n):
            i=0
            while i<n:
                q=lambda i:fn(int(abs(i-(n-1)/2)),int(abs(j-(n-1)/2)))
                col=q(i); e=i
                while e<n and q(e)==col: e+=1
                if col: by.setdefault(col,[]).append(f'M{f(-12+i*u)} {f(-12+j*u)}h{f((e-i)*u)}v{f(u)}h{f(-(e-i)*u)}z')
                i=e
        if O.round:
            grid=[[fn(int(abs(i-(n-1)/2)),int(abs(j-(n-1)/2))) for i in range(n)] for j in range(n)]
            for c in by:
                nx={}
                g=lambda i,j:0<=i<n and 0<=j<n and grid[j][i]==c
                for j in range(n):
                    for i in range(n):
                        if not g(i,j): continue
                        for ok,p0,p1 in((g(i,j-1),(i,j),(i+1,j)),(g(i+1,j),(i+1,j),(i+1,j+1)),(g(i,j+1),(i+1,j+1),(i,j+1)),(g(i-1,j),(i,j+1),(i,j))):
                            if not ok: nx.setdefault(p0,[]).append(p1)
                d=''
                while nx:
                    st=next(iter(nx)); path=[st]; cur=st; pv=None
                    while True:
                        opts=nx[cur]; b=opts[0]
                        if len(opts)>1 and pv: b=max(opts,key=lambda o:(cur[0]-pv[0])*(o[1]-cur[1])-(cur[1]-pv[1])*(o[0]-cur[0]))
                        opts.remove(b); 
                        if not opts: del nx[cur]
                        pv=cur; cur=b
                        if cur==st: break
                        path.append(cur)
                    q=[p for k,p in enumerate(path) if (path[k-1][0]-p[0])*(path[(k+1)%len(path)][1]-p[1])!=(path[k-1][1]-p[1])*(path[(k+1)%len(path)][0]-p[0])]
                    d+=softpath([(-12+x*u,-12+y*u) for x,y in q])
                s.o.append(f'<path fill="{c}" stroke="{c}" stroke-width=".12" fill-rule="evenodd" d="{d}"/>')
            return
        for c,d in by.items(): s.o.append(f'<path fill="{c}" shape-rendering="crispEdges" d="{"".join(d)}"/>')
    def bar(s,col,x,y,w,h): s.o.append(f'<path fill="{col}" d="M{f(x)} {f(y)}h{f(w)}v{f(h)}h{f(-w)}z"/>')
    def outline(s,k,w=1.1): s.k,s.w=k,w
def star(t,cs,r=12,w=5):  # eight-petal rozha of 45-degree parallelograms; cs alternates
    q=r-w; 
    for n,pts in enumerate([((0,0),(0,-w*1.0),(w,-r),(w,-w)),((0,0),(w,-w),(r,-w),(w,0))]):
        t.fold(cs[n%len(cs)],*pts)
# ---------------------------------------------------------------- schools
def petr_flower(t,g,a,b,c,k):
    for x in(45,135,225,315): t.lens(k,x,5,16.4,3.4); 
    for i in range(8): t.drop(a,i*45+22.5,2,12,3.35)
    for i in range(8): t.drop(b,i*45+22.5,3,9.6,1.35)
    t.dot(k,3.5); t.dot(c,2)
def petr_onion(t,g,a,b,c,k):
    t.oy=12
    for x in(-78,78): t.drop(k,x,0,13,3)
    for x in(-52,52,-26,26,0): t.drop(a,x,0,21.5-abs(x)*.06,4.4)
    for x in(-39,39,-13,13): t.drop(b,x,0,15.6,2.4)
    for x in(-26,26,0): t.drop(c,x,0,10,2.2)
    t.oy=0; t.half(k,4.6,0,0,12)
def petr_leaf(t,g,a,b,c,k):
    for y,l in((12,13),(6,13.6),(0,12.6),(-6,9.4)):
        t.oy=y
        for u in(-1,1): t.lens(k if u>0 else a,u*52,0,l,2.7)
    t.oy=0; t.lens(b,0,3.5,12,2.6)
def petr_berry(t,g,a,b,c,k):
    for x in range(0,360,90): t.lens(k,x,0,12,3)
    for u in(-1,1):
        for v in(-1,1): t.dot(a,5,6.6*u,6.6*v); t.dot(b,1.5,6.6*u+1.3,6.6*v-1.3)
    t.dot(c,2.3)
def krol_bird(t,g,a,b,c,k):
    t.bar(a,-12,10,24,2)
    for i in range(3): x=-.2-4.2*i; t.poly(b,(x,2),(x-2.9,2),(x-14.9,-10),(x-12,-10))
    t.poly(a,(-12,1.2),(-1,1.2),(2.6,-2.4),(2.6,-6),(6,-9.4),(9.4,-6),(12,-6),(9.4,-3.4),(9.4,1.2),(3.4,7.2),(-6,7.2))
    t.poly(c,(6,-9.4),(3.2,-12),(3.2,-8.4),(4.3,-7.7)); t.poly(c,(6,-9.4),(6.6,-12),(9.2,-9.4),(7.6,-7.8))
    t.rh(g,1.25,6,-5.6); t.rh(g,2.7,1.6,2.4); t.rh(c,1.1,1.6,2.4)
    for x in(-2,2.4): t.bar(a,x,7,1.7,3)
def krol_tulip(t,g,a,b,c,k):
    t.bar(a,-1.3,2,2.6,10); 
    t.poly(a,(-7,-10),(-3.6,-6.6),(0,-12),(3.6,-6.6),(7,-10),(7,-2.6),(0,4.4),(-7,-2.6)); t.rh(g,2.8,0,-2.4); t.rh(a,1.2,0,-2.4)
    t.mirror(a,(1.3,12),(12,1.3),(12,5.6),(5.6,12)); t.mirror(a,(12,-12),(12,-4),(8.6,-7.4),(8.6,-12))
def krol_rhomb(t,g,a,b,c,k):
    t.rh(a,12); t.rh(g,8.4); t.rh(a,5.4); t.rh(g,2.2); t.corners(a,8); t.corners(g,4.4)
def krol_chev(t,g,a,b,c,k):
    for y in(-12,-4,4,12): t.poly(a,(-12,y),(-6,y-6),(0,y),(6,y-6),(12,y),(12,y+4),(6,y-2),(0,y+4),(-6,y-2),(-12,y+4))
def hut_rhomb(t,g,a,b,c,k):
    t.corners(k,12); t.corners(a,8); t.corners(c,4)
    for col,r in((g,12),(b,10),(k,7.4),(a,5.4),(c,2.7)): t.rh(col,r)
def hut_quad(t,g,a,b,c,k):
    for i,(u,v) in enumerate(((-1,-1),(1,1),(1,-1),(-1,1))):
        x=[a,a,b,b][i]
        for col,r in((x,6),(k,4),(c,2.4)): t.rh(col,r,6*u,6*v)
    t.rh(c,6); t.rh(k,4); t.rh(a,2.4)
    for x,y in((0,-12),(0,12),(-12,0),(12,0)): t.rh(c,6,x,y); t.rh(k,4,x,y); t.rh(b,2.4,x,y)
def hut_fold(t,g,a,b,c,k):
    for i,col in enumerate((a,c,b,k)):
        r=12-i*3; e=r-3
        t.fold8(col,(0,-12+0+i*0-0+ (12-r)),(r,-12+(12-r)+0-0) if 0 else (0,-r),(r,-12),(e,-12),(0,-e)) if i<3 else None
    t.rh(k,2.6)
def hut_x(t,g,a,b,c,k):
    for i,col in enumerate((a,b,c)): 
        r=4+i*4
        t.fold8(col,(0,-r),(12-r,-12),(12-r+2.6,-12),(0,-r+2.6)) 
    t.rh(c,1.6)
def boik(n,seq):
    def m(t,g,a,b,c,k):
        cols=[{'a':a,'b':b,'c':c,'k':k,'g':g}[x] for x in seq]; h=24/len(cols); amp=24/n/2
        for i in range(-len(cols),2*len(cols)):
            y=-12+i*h; p=[]; q=[]
            for j in range(2*n+1): x=-12+j*amp; d=0 if j%2 else amp; p.append((x,y+d-amp)); q.append((x,y+d-amp+h+.05))
            t.poly(cols[i%len(cols)],*(p+q[::-1]))
    return m
def vol_star(t,g,a,b,c,k): t.corners(b,7); star(t,(a,a),12,5); t.rh(g,1.9)
def vol_star2(t,g,a,b,c,k):
    star(t,(a,b),12,5.6); t.rh(c,2.6)
def vol_ring(t,g,a,b,c,k):
    t.rh(a,12); t.rh(g,9.6); star(t,(b,a),7.2,3); t.corners(b,9); t.corners(g,5)
def vol_oct(t,g,a,b,c,k):
    t.poly(a,(-5,-12),(5,-12),(12,-5),(12,5),(5,12),(-5,12),(-12,5),(-12,-5)); star(t,(g,g),10,4.2); t.rh(b,2.6); t.corners(b,7)
def bor_dots(t,g,a,b,c,k):
    for i,(u,v) in enumerate(((-1,-1),(1,1),(1,-1),(-1,1))):
        x=[a,a,b,b][i]; t.dot(x,5.5,6*u,6*v); t.rh(g,3,6*u,6*v); t.rh(c,1.6,6*u,6*v)
    t.rh(c,2.1); [t.rh(c,2.1,x,y) for x,y in((0,-12),(0,12),(12,0),(-12,0),(12,12),(-12,12),(12,-12),(-12,-12))]
def bor_big(t,g,a,b,c,k):
    t.dot(a,11.6); star(t,(g,g),10.6,4.4); t.rh(c,3); t.corners(c,5.2)
def bor_col(t,g,a,b,c,k):
    for x,col in((-8,a),(0,b),(8,a)):
        for y in(-12,-4,4,12): t.rh(col,4,x,y+(4 if x==0 else 0)); t.rh(g,1.5,x,y+(4 if x==0 else 0))
def pod_horn(t,g,a,b,c,k):
    t.rh(a,8.4); t.rh(g,5.4); t.rh(b,3)
    for rr in(0,90,180,270):
        P=[(-1.3,-7),(1.3,-7),(1.3,-9.4),(6.8,-9.4),(6.8,-4.8),(4.4,-4.8),(4.4,-7),(3.6,-7),(3.6,-7),(3.6,-12)]
        t.poly(a,*[rot(x,y,rr) for x,y in((-1.3,-7),(-1.3,-12),(-6.6,-12),(-6.6,-6.4),(-4.2,-6.4),(-4.2,-9.6),(4.2,-9.6),(4.2,-6.4),(6.6,-6.4),(6.6,-12),(1.3,-12),(1.3,-7))])
    t.corners(c,4.6)
def pod_teeth(t,g,a,b,c,k):
    t.sq(a,12)
    for i in range(-3,3):
        for rr in(0,90,180,270): t.poly(g,*[rot(x,y,rr) for x,y in((i*4,-12),(i*4+4,-12),(i*4+2,-8.4))])
    t.rh(g,8.6); star(t,(b,b),6.4,2.7); t.rh(c,1.6)
def pod_star(t,g,a,b,c,k): star(t,(a,b),12,5); t.rh(c,2.6); t.corners(c,6)
def pol_step(t,g,a,b,c,k): t.cells(12,lambda x,y:[a,a,g,b,a,a,g,b,a,a,a][min(10,x+y)])
def pol_step2(t,g,a,b,c,k): t.cells(8,lambda x,y:a if x+y<=1 or x+y==6 else (b if x+y==3 else g)) if O.calm else t.cells(8,lambda x,y:a if y==3 else (a if x+y<=1 else (g if x+y==2 else (b if x+y==3 else g))))
def pol_step3(t,g,a,b,c,k): t.cells(8,lambda x,y:[a,g,a,b,g,a,a][x+y] if x+y!=3 else (g if x in(0,3) else b))
def che_rh(t,g,a,b,c,k):
    t.rh(a,12); t.rh(g,10); t.rh(b,8.2)
    for x in range(-2,3):
        for y in range(-2,3):
            if abs(x)+abs(y)<=2 and (x+y)%2==0: t.rh(a,1.75,x*2,y*2)
    t.corners(b,9); t.corners(a,6.6); t.corners(g,4.4)
def che_star(t,g,a,b,c,k): t.corners(b,7); star(t,(a,b),12,5); t.rh(g,2.4); t.rh(a,1.1)
def che_wave(t,g,a,b,c,k):
    for y,col in((-12,b),(-4,a),(4,b),(12,a)): t.poly(col,(-12,y),(0,y-8),(12,y),(12,y+4),(0,y-4),(-12,y+4)); 
def plt_branch(t,g,a,b,c,k):
    t.poly(a,(-4,-12),(1.6,-12),(7.6,-6),(1.6,0),(7.6,6),(1.6,12),(-4,12),(2,6),(-4,0),(2,-6))
    for y in(-12,0,12): t.rh(b,5.2,-12,y) if 0 else t.rh(b if y==0 else c,4.6,-8.4,y+(6 if y<12 else 6)); 
    for y in(-12,0,12): t.rh(c if y==0 else b,4.4,10.6,y); t.rh(g,1.8,10.6,y)
    for y in(-6,6): t.rh(g,1.9,-8.4,y)
def plt_flower(t,g,a,b,c,k):
    for i in range(4): t.lens(b,45+i*90,2,16.5,3.6); t.lens(a,i*90,0,12,4.2); t.lens(g,i*90,3.4,9.6,1.5)
    t.rh(c,2)
def plt_star(t,g,a,b,c,k): t.corners(c,8); star(t,(a,a),12,5); star(t,(b,b),7,2.9); t.rh(g,1.2)
def kyl_med(t,g,a,b,c,k): t.cells(12,lambda x,y:[k,c,a,a,k,b,b,g,g,g][int(round(math.hypot(x+.5,y+.5)*1.05-.4))])
def kyl_flower(t,g,a,b,c,k):
    def q(x,y):
        m,n=max(x,y),min(x,y)
        if m==0: return c
        if m==1: return k
        if m<=3: return a if m-n>=2 else b
        if m==4: return k if n<=2 else (c if n==3 else g)
        return g if n<4 else c
    t.cells(12,q)
def kyl_rh(t,g,a,b,c,k): t.cells(12,lambda x,y:[c,k,a,a,k,b,b,g,c,a,k][x+y])
def liz(seq,sl=1):
    def m(t,g,a,b,c,k):
        d=dict(g=g,a=a,b=b,c=c,k=k); t.cells(8,lambda x,y:d[seq[min(len(seq)-1,x+y//sl)]])
    return m
def hor_moon(t,g,a,b,c,k):
    for rr in range(0,360,90): x,y=rot(0,-6,rr); t.half(a if rr%180==0 else b,6,rr,x,y)
    t.rh(c,2.6); t.arcs(c,3.2)
def hor_scale(t,g,a,b,c,k):
    for j,y in enumerate((-4,4,12)):
        for x in((-8,0,8) if j%2==0 else(-12,-4,4,12)): t.half(a if j%2==0 else b,4,0,x,y); t.half(c,1.8,0,x,y)
    for x in(-12,-4,4,12): t.half(b,4,0,x,-4-8+0) if 0 else None
def hor_ring(t,g,a,b,c,k):
    for rr in range(0,360,90):
        x,y=rot(0,-12,rr); t.half(a if rr%180==0 else b,9,rr+180,x,y,4.6); 
    t.rh(c,3)
def hor_zig(t,g,a,b,c,k):
    t.poly(a,(-12,-3),(-6,3),(0,-3),(6,3),(12,-3),(12,1.4),(6,7.4),(0,1.4),(-6,7.4),(-12,1.4)) 
    for x in(-6,6): t.half(b,5.6,0,x,-2.6) if 0 else t.half(b,5.4,180,x,-12)
    for x in(-12,0,12): t.half(b,5.4,0,x,12); t.half(c,2.2,0,x,12)
    for x in(-6,6): t.half(c,2.2,180,x,-12)
def kos_sun(t,g,a,b,c,k):
    t.dot(k,11.8); t.dot(b,10.7)
    t.outline(k,.9)
    for i in range(12): t.lens(a if i%2 else c,i*30,3,10.4,2)
    t.dot(b,3.4); t.k=None; t.dot(k,1.4); t.corners(a,4.6)
def kos_tulip(t,g,a,b,c,k):
    t.outline(k,1.1); t.oy=12
    for x in(-68,68): t.lens(a,x,0,16.5,3.8)
    for x in(-34,34): t.lens(b,x,0,22.5,4.6)
    t.lens(a,0,0,23.4,5); t.lens(c,0,3,16.5,2.2); t.oy=0
def kos_wave(t,g,a,b,c,k):
    for i,(r,col) in enumerate(((12,k),(10.8,a),(7.8,k),(6.7,c),(3.8,k),(2.8,b))):
        t.dot(col,r,-12,12); t.dot(col,r,12,-12)
    for r,col in((5,k),(4,b)): t.dot(col,r,-5.6,-5.6); t.dot(col,r,5.6,5.6)
def sam_eye(t,g,a,b,c,k):
    for i in range(16): t.lens(k,i*22.5+11.25,5,12 if i%4 in(0,3) else 14.6,1.8)
    for i in range(8): t.drop(a,i*45,1.5,10.4,3.4)
    for i in range(8): t.drop(c,i*45,1.5,8.2,2); t.lens(b,i*45,3,6.8,.9)
    t.dot(k,2.9); t.dot(c,1.7)
def sam_cone(t,g,a,b,c,k):
    t.oy=12
    for x in(-82,82,-62,62,-42,42): t.lens(k,x,0,17.4 if abs(x)<80 else 13,2.2)
    t.lens(k,0,0,24,9.6); t.lens(a,0,1.6,22.6,7.8)
    for x in(-22,22,0): t.lens(c,x,1.5,15.6-abs(x)*.1,2.5); 
    t.lens(b,0,3,12.4,1.4); t.oy=0; t.corners(b,5)
def sam_leaf(t,g,a,b,c,k):
    for i in range(4): 
        t.lens(k,45+i*90,0,16.8,4.6); t.lens(a if i%2 else b,45+i*90,2.4,14.6,2.5)
        t.lens(k,i*90,0,12,2.6)
    t.dot(k,3.4); t.dot(c,2)
def try_arcs(t,g,a,b,c,k):
    for r,col in((21,a),(17.4,g),(13.8,b),(10.2,g),(6.6,a),(3,c)): t.dot(col,r,-12,12)
def try_sun(t,g,a,b,c,k):
    for i in range(12): t.lens(a,i*30,7,12 if i%3==0 else 14,1.7)
    t.dot(a,8); t.dot(g,6.2); t.dot(b,4.6); t.dot(c,2)
def try_spiral(t,g,a,b,c,k):
    d='M'; n=120
    def pr(o): 
        return [(r*math.cos(th),r*math.sin(th)) for i in range(n+1) for th in[i/n*math.pi*5.5] for r in[max(0,1+th*.59+o)]]
    pts=pr(1.05)+pr(-1.05)[::-1]; t.poly(a,*pts); t.arcs(b,3.4)
def try_eye(t,g,a,b,c,k):
    for u in(-1,1):
        for r,col in((12,a),(9,g),(6,b),(3,c)): t.half(col,r,90*u,0,0) if u>0 else t.half({a:b,b:a}.get(col,col),r,-90,0,0)
def orn_tulip(t,g,a,b,c,k):
    t.oy=12; 
    for x in(-74,74): t.lens(k,x,0,14,3)
    for x in(-30,30): t.lens(a,x,0,23,5)
    t.lens(b,0,0,22.6,5.4); t.lens(c,0,2,16,2.4); t.oy=0
def orn_rose(t,g,a,b,c,k):
    for i in range(8): t.drop(a,i*45,2,12,3.9); t.drop(b,i*45,4,10,2)
    t.dot(k,5); 
    for x in(-34,34): t.lens(c,x,-3.6,4,1.4)
    t.lens(g,0,-3.6,4.4,1.3); t.arcs(k,3.4)
def orn_badam(t,g,a,b,c,k):
    for u in(-1,1):
        P=lambda x,y:f'{f(x*u)} {f(y)}'
        t.raw(a if u>0 else b,f'M{P(.5,12)}C{P(-.5,3)} {P(1,-12)} {P(7.4,-11.6)}C{P(12.6,-11.2)} {P(12.6,-4)} {P(9,-3.4)}C{P(12.8,2)} {P(10,10)} {P(.5,12)}z')
        t.raw(c,f'M{P(2.8,8.6)}C{P(2.2,2)} {P(3,-6)} {P(6.6,-7.4)}C{P(6.4,-2)} {P(9.4,4)} {P(2.8,8.6)}z')
    t.lens(k,0,-11.6,-1,.01); t.rh(k,2.4,0,-8.4)
def yav_wheel(t,g,a,b,c,k):
    t.dot(k,12); t.dot(g,10.4)
    for i in range(6): t.lens(a,i*60,0,10.2,2.55); t.lens(b,i*60+30,4.6,10,1.5)
    t.dot(c,1.8); t.arcs(a,3.6)
def yav_ray(t,g,a,b,c,k):
    for i in range(16): t.drop((k,a,b,a)[i%4],i*22.5,2.4,12 if i%4==0 else (12.6 if i%2 else 15.4),1.75)
    t.dot(k,3.6); t.dot(c,2.2)
def yav_branch(t,g,a,b,c,k):
    for y in(12,7.2,2.4,-2.4): 
        t.oy=y
        for u in(-1,1): t.drop(a if u>0 else k,u*48,0,13.4-(12-y)*.16,1.9)
    t.oy=0; t.drop(b,0,-1,12,2.3)
def sor_a(t,g,a,b,c,k):
    if O.round:   # whole wedges instead of halves, so that rounding does not split them
        t.sq(g,12); t.fold(b,(12,-12),(4.2,-12),(4.2,-4.2),(12,-4.2))
        for x in(0,90,180,270): t.poly(a,*[rot(u,v,x) for u,v in((-4,-3.4),(0,-12.4),(4,-3.4))])
        t.rh(c,5.4); t.rh(k,2.6); return
    t.fold(b,(12,-12),(4,-4),(4,-12)); t.fold(b,(12,-12),(12,-4),(4,-4))
    t.fold8(c,(0,-12),(4,-12),(4,-4)); t.fold8(a,(0,-12),(4,-4),(0,-4)); t.sq(c,4); t.rh(k,4)
def sor_b(t,g,a,b,c,k):
    s=[a,b,c,k]
    for i in range(4):
        for j in range(4):
            x,y=-12+i*6,-12+j*6; m,n=min(i,3-i),min(j,3-j); u=1 if i<2 else -1; v=1 if j<2 else -1
            q=[(x,y),(x+6,y),(x+6,y+6),(x,y+6)]; o=0 if (u>0)==(v>0) else 1
            t.poly(s[(m+n)%4],q[o],q[o+1],q[(o+2)%4]); t.poly(s[(m+n+2)%4],q[(o+2)%4],q[(o+3)%4],q[o])
def sor_c(t,g,a,b,c,k):
    t.fold8(a,(0,-12),(12,-12),(6,-6)); t.fold8(b,(0,-12),(6,-6),(0,-6)); t.fold8(c,(0,-6),(6,-6),(0,0)); t.rh(k,3.2)
def ruz(n,w):
    def m(t,g,a,b,c,k):
        for i in range(n):
            A=i*360/n; r1=12 if (A%90==0) else 13.6 if n==8 else 12; p=rot(0,-r1,A); l=rot(0,-w,A-180/n); r=rot(0,-w,A+180/n)
            t.poly(a,(0,0),l,p); t.poly(b,(0,0),r,p)
        t.dot(c,2.6 if n==8 else 0.01); 
        if n!=8: t.dot(k,2.2)
    return m
def ruz_ring(t,g,a,b,c,k): 
    t.dot(c,12); t.dot(k if k!=a else g,10.2)
    for i in range(8):
        A=i*45; p=rot(0,-10,A); t.poly(a,(0,0),rot(0,-4.6,A-22.5),p); t.poly(b,(0,0),rot(0,-4.6,A+22.5),p)
    t.arcs(b,3)
def opi_flower(t,g,a,b,c,k):
    t.outline(k,1.1)
    for i in range(8): t.drop(a if i%2 else b,i*45,2,11.4 if i%2==0 else 14,3.5)
    t.dot(c,4); t.k=None; t.dot(k,1.7)
def opi_grape(t,g,a,b,c,k):
    t.outline(k,1.1)
    for x,y in((-8,-7.6),(0,-7.6),(8,-7.6),(-4,-.8),(4,-.8),(0,6)): t.dot(a if y<-5 else (b if y<3 else c),3.9,x,y)
    t.oy=12
    for x in(-62,62): t.lens(b,x,1,13,3)
    t.oy=0
def opi_curl(t,g,a,b,c,k):
    for r,col in((11.6,k),(10.4,a),(7.6,k),(6.4,c),(3.4,k),(2.2,g)): t.dot(col,r)
    for i in range(4): t.outline(k,1); t.lens(b,45+i*90,11,17,2.4); t.k=None
def bub_flower(t,g,a,b,c,k):
    t.outline(k,1.2)
    for i in range(6): x,y=rot(0,-7,i*60); t.dot(a,4.4,x,y)
    t.k=None
    for i in range(6): x,y=rot(0,-7.6,i*60); t.dot(c,2.2,x,y)
    t.outline(k,1.2); t.dot(b,4.6); t.k=None; t.dot(k,1.8); t.arcs(b,3.6)
def bub_fan(t,g,a,b,c,k):
    t.outline(k,1.2); t.oy=12
    for x,col in((-72,a),(72,a),(-48,b),(48,b),(-24,a),(24,a),(0,c)): t.drop(col,x,0,22 if abs(x)<40 else (17.6 if abs(x)<60 else 13),3.9)
    t.oy=0; t.half(k,5,0,0,12)
def bub_leaf(t,g,a,b,c,k):
    t.outline(k,1.2)
    for i in range(4): t.lens(b,45+i*90,1,16.4,4.4); t.lens(a,i*90,1,11.6,3.2)
    t.dot(c,3)
def lem_a(n1,n2):
    def m(t,g,a,b,c,k):
        for i in range(n1): t.drop(a,i*360/n1,4,12 if n1<=8 or i%2==0 else 12,2.1 if n1<=8 else 1.6)
        for i in range(n1): t.drop(b,(i+.5)*360/n1,3,9 if n1>8 else 12.4,1.4 if n1>8 else 1.7)
        t.dot(c,2.6); t.arcs(c,2.6)
    return m
def lem_pine(t,g,a,b,c,k):
    for i in range(4):
        A=i*90; t.drop(a,A,2,12,1.7)
        for u in(-1,1): t.drop(b,A+u*45,1.5,15.6,1.9) if u>0 else None; t.drop(a,A+u*22,5,12.8,1.35)
    t.dot(c,2.6)
def vyt_tree(t,g,a,b,c,k):
    t.bar(a,-1.4,-4,2.8,16); t.poly(a,(-7,12),(-4,8),(4,8),(7,12)); t.lens(a,0,2,12,3.4); t.lens(g,0,5,10,1.1)
    for u in(-1,1):
        t.raw(a,f'M{f(0)} 9C{f(u*9)} 9 {f(u*9.4)} 3 {f(u*9.4)} -1h{f(-u*2.4)}C{f(u*7)} 2 {f(u*6)} 6 0 6z'); 
        t.ox,t.oy=u*8.2,0; t.lens(a,u*6,0,11.6,3.3); t.lens(g,u*6,3,9.6,1.1)
        t.ox,t.oy=u*1,4; t.lens(a,u*42,0,8.6,2) ; t.ox=t.oy=0
def vyt_bird(t,g,a,b,c,k):
    t.raw(a,'M-12 -9C-8 -9 -5 -6 -3 -1C0 -2 2 -4 3 -7A4.4 4.4 0 0 1 9 -9.4L12 -7.4L9.6 -6C10 2 6 8 -1 8C-6 8 -9 5 -12 1L-7 1.4C-9 -1 -11 -3 -12 -3.4L-7.6 -3.4C-9 -6 -11 -7 -12 -7z')
    t.dot(g,1,7,-6.6); t.lens(g,0,0,0.01,.01); t.raw(g,'M-4 2.6C-1 5.4 4 4 6 -1C3 1 -1 2.6 -4 2.6z')
    t.bar(a,-1.6,7.4,1.4,4.6); t.bar(a,1.8,7,1.4,5)
def vyt_rose(t,g,a,b,c,k):
    for i in range(8): t.drop(a,i*45+22.5,0,12.6,4.4)
    for i in range(8): t.lens(g,i*45+22.5,3.6,10.6,1.4); t.lens(g,i*45,2.4,7.4,.8)
    t.dot(c,2)
S={ # key: (Ukrainian title, place, paints (ground, a, b, c, dark), motifs)
'petrykivka':('Петриківський розпис','Дніпропетровщина',[('#fff4d6','#d9102b','#ffb600','#ffd84d','#0a7a43'),('#ffc72e','#d9102b','#fff4d6','#fff4d6','#0a5c38'),('#d9102b','#ffc72e','#fff4d6','#d9102b','#0a4f30'),('#0f4bd6','#fff4d6','#8ec5ff','#ffc72e','#0fae5e')],[petr_flower,petr_onion,petr_leaf,petr_berry]),
'krolevets':('Кролевецьке ткацтво','Сумщина',[('#ffffff','#e0102a','#e0102a','#e0102a','#e0102a'),('#e0102a','#ffffff','#ffffff','#ffffff','#ffffff')],[krol_bird,krol_tulip,krol_rhomb,krol_chev]),
'kosiv':('Косівська кераміка','Гуцульщина',[('#fff3d1','#0b7d3c','#ffc02e','#ffffff','#3b1a0c'),('#ffc02e','#0b7d3c','#fff3d1','#ffffff','#3b1a0c'),('#0b7d3c','#ffc02e','#fff3d1','#ffffff','#2b1207')],[kos_sun,kos_tulip,kos_wave]),
'hutsul':('Гуцульська вишивка','Космач',[('#ffb01f','#c40d24','#0b8a4b','#ffe9c2','#15100f'),('#c40d24','#ffb01f','#0b8a4b','#ffe9c2','#15100f'),('#15100f','#ffb01f','#c40d24','#ffe9c2','#0b8a4b')],[hut_rhomb,hut_quad,hut_x]),
'samchykivka':('Самчиківський розпис','Хмельниччина',[('#ffcf24','#d9102b','#1a56db','#fff6df','#0c3b24'),('#fff6df','#1a56db','#d9102b','#ffcf24','#0c3b24'),('#d9102b','#fff6df','#1a56db','#ffcf24','#0c2f1e')],[sam_eye,sam_cone,sam_leaf]),
'trypillia':('Трипільська кераміка','Наддніпрянщина',[('#f58a4b','#2a0f0a','#a3230f','#ffe6c7','#2a0f0a'),('#ffe6c7','#a3230f','#2a0f0a','#f58a4b','#2a0f0a'),('#a3230f','#ffe6c7','#f58a4b','#ffe6c7','#2a0f0a')],[try_spiral,try_arcs,try_sun,try_eye]),
'podillia':('Подільська вишивка','Вінниччина',[('#fff8ea','#15100f','#d8102a','#ffb81c','#15100f'),('#d8102a','#fff8ea','#15100f','#ffb81c','#15100f'),('#15100f','#fff8ea','#d8102a','#ffb81c','#fff8ea')],[pod_horn,pod_teeth,pod_star]),
'ornek':('Орнек','Крим',[('#ffffff','#0a6fd0','#d9102b','#ffb81c','#0b7d57'),('#0a4fb0','#ffffff','#5cc8f2','#ffb81c','#37c99a'),('#ffd9a8','#d8102a','#0a4fb0','#ffffff','#0b6b4b')],[orn_tulip,orn_rose,orn_badam]),
'boiko':('Бойківська вишивка','Карпати',[('#fff8ea','#d8102a','#1546b8','#ffb81c','#15100f'),('#fff8ea','#1546b8','#d8102a','#ffb81c','#15100f')],[boik(1,'agbk'),boik(2,'akgcb'),boik(2,'agbg'),boik(1,'kcagb')]),
'yavoriv':('Яворівська іграшка','Львівщина',[('#fff6df','#d9102b','#0b8a4b','#ffc72e','#0c3b24'),('#ffc72e','#d9102b','#fff6df','#fff6df','#0c4a2b'),('#d9102b','#ffc72e','#fff6df','#fff6df','#2b0710')],[yav_wheel,yav_ray,yav_branch]),
'volyn':('Волинська вишивка','Волинь',[('#ffffff','#d8102a','#15100f','#ffb81c','#15100f'),('#d8102a','#ffffff','#15100f','#ffffff','#15100f'),('#15100f','#ffffff','#d8102a','#ffb81c','#ffffff')],[vol_star,vol_star2,vol_ring,vol_oct]),
'sorokoklyn':('Писанка «сороокклин»'.replace('соро ','соро'),'Карпати',[('#fff3da','#15100f','#ff9d00','#d9102b','#fff3da'),('#15100f','#ff9d00','#d9102b','#fff3da','#0b8a4b')],[sor_a,sor_b,sor_c]),
'borshchiv':('Борщівська вишивка','Тернопільщина',[('#15100f','#d9102b','#fff0d9','#ffb000','#fff0d9'),('#15100f','#ffb000','#d9102b','#fff0d9','#fff0d9'),('#d9102b','#15100f','#15100f','#ffb000','#fff0d9')],[bor_dots,bor_big,bor_col]),
'opishnia':('Опішнянська кераміка','Полтавщина',[('#fff0d2','#d9601a','#0f7a3c','#ffbf24','#4a1f0d'),('#ffbf24','#fff0d2','#d9481c','#0f7a3c','#4a1f0d'),('#0f7a3c','#ffbf24','#fff0d2','#d9601a','#3a1608')],[opi_flower,opi_grape,opi_curl]),
'polissia':('Поліське ткацтво','Полісся',[('#ffffff','#d8102a','#ff8fa3','#d8102a','#d8102a'),('#d8102a','#ffffff','#ffb3c0','#ffffff','#ffffff'),('#fff3da','#a80f22','#15100f','#a80f22','#15100f')],[pol_step,pol_step2,pol_step3]),
'vytynanka':('Витинанка','Поділля',[('#ffffff','#15100f','#15100f','#d9102b','#15100f'),('#d9102b','#ffffff','#ffffff','#ffc72e','#ffffff'),('#1546d8','#ffffff','#ffffff','#ffc72e','#ffffff'),('#ffc72e','#15100f','#15100f','#d9102b','#15100f')],[vyt_bird,vyt_tree,vyt_rose]),
'chernihiv':('Чернігівська вишивка','Чернігівщина',[('#2f66bd','#ffffff','#a9c7f2','#ffffff','#ffffff'),('#eef4fd','#2f66bd','#a9c7f2','#2f66bd','#2f66bd'),('#c43a52','#ffffff','#ffc7cf','#ffffff','#ffffff')],[che_rh,che_star,che_wave]),
'ruzha':('Писанка «ружа»','Поділля',[('#d9102b','#fff3da','#ffb81c','#15100f','#15100f'),('#15100f','#ffb81c','#fff3da','#d9102b','#d9102b'),('#ffb81c','#15100f','#d9102b','#fff3da','#fff3da')],[ruz(8,5.4),ruz(16,6.6),ruz_ring]),
'poltava':('Полтавська вишивка','Полтавщина',[('#c3dccf','#2a665c','#ffffff','#f0b95a','#2a665c'),('#3a776c','#ffffff','#c3dccf','#f0b95a','#ffffff'),('#fff7e6','#3a776c','#eab54f','#c3dccf','#3a776c')],[plt_flower,plt_branch,plt_star]),
'bubnivka':('Бубнівська кераміка','Вінниччина',[('#fff0d2','#d9481c','#7fb24a','#ffc02e','#4a160a'),('#ffb13b','#8a2312','#fff0d2','#fff0d2','#3a0f06'),('#d9481c','#fff0d2','#ffc02e','#7fb24a','#3a0f06')],[bub_flower,bub_fan,bub_leaf]),
'kylym':('Килимарство','Полтавщина, Поділля',[('#1b1f52','#ff5a7a','#ffc02e','#fff0d2','#3fae6b'),('#ff8fa0','#b30d2c','#fff0d2','#ffc02e','#1b1f52'),('#136b45','#ffc02e','#ff8fa0','#fff0d2','#1b1f52')],[kyl_med,kyl_flower,kyl_rh]),
'lemko':('Лемківська писанка','Лемківщина',[('#1a2a8a','#ffffff','#ffc72e','#ff5a6e','#ffffff'),('#d8102a','#ffffff','#ffc72e','#ffffff','#ffffff'),('#ffc72e','#15100f','#d8102a','#d8102a','#15100f')],[lem_a(8,8),lem_a(12,12),lem_pine]),
'horodok':('Городоцький стіб','Львівщина',[('#ffffff','#d9102b','#15100f','#ffb81c','#15100f'),('#d9102b','#ffffff','#15100f','#ffb81c','#15100f'),('#ffc6d0','#d8102a','#ffffff','#15100f','#15100f')],[hor_moon,hor_scale,hor_ring,hor_zig]),
'lizhnyk':('Ліжник','Гуцульщина',[('#f6eedf','#1c1614','#d9102b','#ff9d00','#1c1614'),('#1c1614','#f6eedf','#9b8f82','#d9102b','#f6eedf')],[liz('caaggbb'),liz('ccaagbb'),liz('gaaccaa')]),
}
S['sorokoklyn']=('Писанка «сорок клинів»',)+S['sorokoklyn'][1:]
WOVEN={'chernihiv','polissia','kylym','lizhnyk','sorokoklyn','volyn','podillia','krolevets'}
class V:
    def __init__(s,k): s.k=k; s.n=0
    def __call__(s,m): s.n+=1; return int(hashlib.sha256(f'{s.k}#{s.n}'.encode()).hexdigest()[:8],16)%m
RADIAL={'trypillia':[1],'lemko':[0],'horodok':[0,2],'poltava':[0],'bubnivka':[0,2],'opishnia':[2],'borshchiv':[1],'petrykivka':[3]}
def tile(key,m,p,x,y,s,flip=False,theme=None):
    P=(theme or S)[key][2]; mo=S[key][3]; pt=P[p%len(P)]; t=T(); mo[m%len(mo)](t,*pt)
    body=''.join(t.o); 
    if flip: body=f'<g transform="scale(-1 1)">{body}</g>'
    return f'<svg x="{f(x)}" y="{f(y)}" width="{f(s)}" height="{f(s)}" viewBox="-12 -12 24 24"><path fill="{pt[0]}" d="M-13-13h26v26h-26z"/>{body}</svg>'
def quarter(key,m,p,x,y,s,u,v,theme=None):
    pt=(theme or S)[key][2]; pt=pt[p%len(pt)]; mo=S[key][3]; t=T(); mo[m%len(mo)](t,*pt)
    return f'<svg x="{f(x)}" y="{f(y)}" width="{f(s)}" height="{f(s)}" viewBox="{-12 if u<0 else 0} {-12 if v<0 else 0} 12 12"><path fill="{pt[0]}" d="M-13-13h26v26h-26z"/>{"".join(t.o)}</svg>'
def crops(key,v,W,H,s=1,theme=None):
    nm=len(S[key][3]); np=len((theme or S)[key][2]); o=[]
    for j in range(H):
        for i in range(W): o.append(quarter(key,v(nm),v(np),i*s,j*s,s,v(2)*2-1,v(2)*2-1,theme))
    return ''.join(o)
def art(key,name,shape='cover',theme=None,layout=None):
    v=V(f'{key}/{name}'); nm=len(S[key][3]); np=len((theme or S)[key][2])
    A=v(nm); B=(A+1+v(nm-1))%nm; C=(B+1+v(nm-1))%nm; p=v(np); q=(p+1+v(np-1))%np; r=(q+1)%np if np>2 else p
    L=layout if layout is not None else v(5); o=[]; tl=lambda *a,**k:o.append(tile(key,*a,**k,theme=theme))
    if O.calm>=.5:
        cs=CALM[key]; A=cs[v(len(cs))]; B=cs[(cs.index(A)+1+v(max(1,len(cs)-1)))%len(cs)]; L=layout if layout is not None else v(4)
        Q=lambda m,p,x,y,s,u,w:o.append(quarter(key,m,p,x,y,s,u,w,theme))
        if shape=='tile': W,H=1,1; tl(A,p,0,0,1)
        elif shape=='card':
            W,H=6,2
            if L==3 and A in RADIAL.get(key,[]) : B=A; h=v(2)*2-1; [Q((A,B,A)[i],(p,q,p)[i],i*2,0,2,(-1,1,-1)[i],h) for i in range(3)]
            else: [tl(((A,B,A),(A,A,A),(B,A,B))[L%3][i],(p,q,p)[i],i*2,0,2,flip=i==2) for i in range(3)]
        elif shape=='strip': W,H=18,1; [tl((A,B)[i%2],(p,q,r)[i%3],i,0,1) for i in range(18)]
        else:
            W=H=4
            if L==0:
                for i in range(3):
                    for j in range(3): c=(i==1)+(j==1); tl(A if c!=1 else B,(p,q,p)[c],i*2-1,j*2-1,2,flip=i==2)
            elif L==1: [tl(A if (i+j)%2==0 else B,p if (i+j)%2==0 else q,i*2,j*2,2,flip=i==1) for i in(0,1) for j in(0,1)]
            elif L==2:
                W=H=3; tl(A,p,0,0,2)
                for n,(i,j) in enumerate(((2,0),(2,1),(2,2),(1,2),(0,2))): tl(B,(q,r)[n%2],i,j,1)
            elif A not in RADIAL.get(key,[]): [tl(A,(p,q)[(i+j)%2],i*2,j*2,2,flip=i==1) for i in(0,1) for j in(0,1)]
            else: B=A; w=1 if v(2) else -1; [Q(A if (i+j)%2==0 else B,(p,q,r)[(i+j)%2+(i*j)],i*2,j*2,2,(1 if i else -1)*-w,(1 if j else -1)*-w) for i in(0,1) for j in(0,1)]
    elif shape=='tile': W,H=1,1; tl(A,p,0,0,1)
    elif shape=='card':
        W,H=6,2
        if L>2 and key not in WOVEN: o=[crops(key,v,6,2,1,theme)]
        elif L%2==0: [tl((A,B,A)[i],(p,q,p)[i],i*2,0,2,flip=i==2) for i in range(3)]
        else:
            tl(A,p,0,0,2); tl(A,p,4,0,2,flip=True)
            for i in range(2): 
                for j in range(2): tl(B if (i+j)%2 else C,q if (i+j)%2 else r,2+i,j,1,flip=i==1)
    elif shape=='strip':
        W,H=18,1; [tl((A,B,A,C)[i%4],(p,q,r,q)[i%4],i,0,1,flip=i%4==2) for i in range(18)]
    else:
        if L==4 and key in WOVEN: L=0
        if L==4: W=H=4; o=[crops(key,v,4,4,1,theme)]
        elif L==0:  # lattice crop
            W=H=4
            for i in range(3):
                for j in range(3): c=(i==1)+(j==1); tl((C,B,A)[c],(r,q,p)[c],i*2-1,j*2-1,2,flip=i==2)
        elif L==1: # quilt
            W=H=4
            for i in range(4):
                for j in range(4):
                    e=(i+j)%2; m,n=min(i,3-i),min(j,3-j); tl((A,B,C)[(m+n)%3],(p,q,r)[(m+n)%3],i,j,1,flip=i>1)
        elif L==2: # one big, five small
            W=H=3; tl(A,p,0,0,2)
            for n,(i,j) in enumerate(((2,0),(2,1),(2,2),(1,2),(0,2))): tl((B,C)[n%2],(q,r)[n%2],i,j,1,flip=n<3)
        else:     # rushnyk: narrow bands around a mirrored pair
            W=H=6
            for j in(0,5): [tl(B,q,i,j,1,flip=i>2) for i in range(6)]
            for j in(1,4): [tl(C,r,i*.5,j+(.5 if j==4 else 0),.5) for i in range(12)]; 
            tl(A,p,0,1.5,3); tl(A,p,3,1.5,3,flip=True)
    return f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {W} {H}">{"".join(o)}</svg>'

def gamma(sets): return {k:(S[k][0],S[k][1],sets) for k in S}
G={
'dotnet':('Managed Code / .NET',gamma([('#512bd4','#ffd93b','#ff9ede','#ffffff','#1d0a5c'),('#ffb3e6','#512bd4','#c4127f','#ffffff','#1d0a5c'),('#ffe04a','#512bd4','#d1118a','#ffffff','#1d0a5c'),('#93d5ff','#1d0a5c','#512bd4','#ffe04a','#1d0a5c'),('#d1118a','#ffffff','#ffd93b','#ffb3e6','#3a0a4c')])),
'kupala':('Купальська ніч',gamma([('#0d1147','#ff3d8b','#ffd52e','#2de0c8','#ffd52e'),('#ffd52e','#0d1147','#e0126b','#ffffff','#0d1147'),('#e0126b','#ffe9f2','#ffd52e','#2de0c8','#0d1147'),('#2de0c8','#0d1147','#c20f5c','#ffffff','#0d1147')])),
'steppe':('Степ і небо',gamma([('#ffd000','#0057b7','#ffffff','#d9102b','#00286b'),('#0057b7','#ffd000','#ffffff','#7cc7ff','#ffffff'),('#bfe4ff','#0057b7','#d8102a','#ffd000','#00286b'),('#ffffff','#0057b7','#ffd000','#d9102b','#00286b')])),
'poppy':('Маки',gamma([('#ff5a36','#4a0420','#ffe9d6','#ffc2d6','#4a0420'),('#ffc2d6','#d00f3a','#8a0f3f','#ffffff','#4a0420'),('#8a0f3f','#ffc2d6','#ff7a4d','#ffe9d6','#ffe9d6'),('#ffe9d6','#d00f3a','#ff8a3d','#8a0f3f','#4a0420')])),
'carpathian':('Карпатський ліс',gamma([('#0a5c46','#c9f26b','#ffffff','#ff8fb8','#c9f26b'),('#c9f26b','#0a5c46','#1f3fd6','#ffffff','#06382b'),('#ffb0cb','#0a5c46','#1f3fd6','#ffffff','#06382b'),('#1f3fd6','#c9f26b','#ffb0cb','#ffffff','#ffffff')])),
}
CALM={'petrykivka':[1,2,3],'krolevets':[0,1,2,3],'kosiv':[1,2],'hutsul':[0],'samchykivka':[1,2],'trypillia':[1,3],'podillia':[2],'ornek':[0,2],'boiko':[0,2,3],'yavoriv':[1,2],'volyn':[0,1,3],'sorokoklyn':[0],'borshchiv':[0,1],'opishnia':[2],'polissia':[1],'vytynanka':[0,1],'chernihiv':[1,2],'ruzha':[2],'poltava':[0,1],'bubnivka':[0,1,2],'kylym':[0],'lemko':[0],'horodok':[0,1,2],'lizhnyk':[0,1,2]}
SOFT=[('#e6deff','#512bd4','#a48bfb','#ffffff','#512bd4'),('#ffd0eb','#c8107f','#ff8acf','#ffffff','#c8107f'),('#ffe583','#512bd4','#ff97d6','#ffffff','#512bd4'),('#c2e5ff','#512bd4','#56b1f2','#ffffff','#512bd4'),('#512bd4','#ffffff','#a48bfb','#ffd93b','#ffffff')]
G['dotnet-soft']=('.NET, спокійна',gamma(SOFT))

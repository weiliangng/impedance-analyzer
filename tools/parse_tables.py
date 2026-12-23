import struct, sys
d=open(sys.argv[1],'rb').read(); pe=struct.unpack_from('<I',d,0x3c)[0]; opt=pe+24; nsec=struct.unpack_from('<H',d,pe+6)[0]; optsz=struct.unpack_from('<H',d,pe+20)[0]
secs=[]; so=opt+optsz
for i in range(nsec):
    name,vsz,va,rsz,ro,_,_,_,_,sch=struct.unpack_from('<8sIIIIIIHHI',d,so+i*40); secs.append((name.rstrip(b'\0').decode('latin1'),va,vsz,ro,rsz,sch))
def r2o(r):
    for n,va,vsz,ro,rsz,_ in secs:
        if va<=r<va+max(vsz,rsz): return ro+r-va
mo=r2o(0x3c92c); vlen=struct.unpack_from('<I',d,mo+12)[0]; off=mo+16+vlen; fl,n=struct.unpack_from('<HH',d,off); p=off+4; st=[]
for _ in range(n):
    a,b=struct.unpack_from('<II',d,p); p+=8; e=d.index(0,p); nm=d[p:e].decode(); p=(e+4)&~3; st.append((nm,a,b))
m=mo+st[0][1]; res,maj,minr,heaps,res2,valid,sorted_=struct.unpack_from('<IBBBBQQ',d,m)
tables=[i for i in range(64) if valid>>i&1]; o=m+24; rc={}
for t in tables: rc[t]=struct.unpack_from('<I',d,o)[0]; o+=4
o+=4 # extra
# normalized file: no tables 30/31. Sizes (heaps 0x41)
sidx=4; bidx=2
def ridx(t): return 2
def cidx(tags): return 2
G={'TDOR':[2,1,27],'HasConst':[4,8,23],'HasCA':[6,4,1,2,8,9,10,0,14,23,20,17,26,27,32,35,38,39,40,42,44,43],'HasFM':[4,8],'HasDS':[2,6,32],'MRP':[2,1,26,6,27],'HasSem':[20,23],'MDOR':[6,10],'MF':[4,6],'Impl':[38,35,39],'CAT':[6,10],'ResScope':[0,26,35,1],'TMDef':[2,6]}
L={0:['u2','s','g','g','g'],1:['c:ResScope','s','s'],2:['u4','s','s','c:TDOR','r:4','r:6'],4:['u2','s','b'],6:['u4','u2','u2','s','b','r:8'],8:['u2','u2','s'],9:['r:2','c:TDOR'],10:['c:MRP','s','b'],11:['u2','c:HasConst','b'],12:['c:HasCA','c:CAT','b'],13:['r:4','b'],14:['u2','c:HasDS','b'],15:['u2','u4','r:4'],17:['b'],18:['r:2','r:20'],20:['u2','s','c:TDOR'],21:['r:2','r:23'],23:['u2','s','b'],24:['u2','r:6','c:HasSem'],25:['r:2','c:MDOR','c:MDOR'],26:['s'],27:['b'],28:['u2','c:MF','s','r:26'],29:['u4','r:4'],32:['u4','u2','u2','u2','u2','u4','b','s','s'],35:['u2','u2','u2','u2','u4','b','s','s','b'],40:['u4','u4','s','c:Impl'],41:['r:2','r:2'],42:['u2','u2','c:TMDef','s'],43:['c:MDOR','b'],44:['r:42','c:TDOR']}
def rowsz(t):
    z=0
    for f in L[t]:
        if f=='s': z+=4
        elif f in ('g','b'): z+=2
        elif f=='u4': z+=4
        elif f=='u2': z+=2
        else: z+=2
    return z
offs={}; cur=o
for t in tables:
    offs[t]=cur; cur+=rowsz(t)*rc[t]
def readrow(t,i):
    p=offs[t]+rowsz(t)*(i-1); out=[]
    for f in L[t]:
        if f=='s': out.append(struct.unpack_from('<I',d,p)[0]); p+=4
        elif f in ('g','b'): out.append(struct.unpack_from('<H',d,p)[0]); p+=2
        elif f=='u4': out.append(struct.unpack_from('<I',d,p)[0]); p+=4
        elif f=='u2': out.append(struct.unpack_from('<H',d,p)[0]); p+=2
        else: out.append(struct.unpack_from('<H',d,p)[0]); p+=2
    return out
# strings heap
sm=mo+st[1][1]
def getstr(i):
    if i==0: return ''
    e=d.index(0,sm+i); return d[sm+i:e].decode('utf-8','replace')
# TypeDef rows: flags, name, ns, extends, fieldlist, methodlist
print('TypeDef count',rc[2],'MethodDef count',rc[6])
entry=0x215
for ti in range(1,rc[2]+1):
    flags,name,ns,ext,fl,ml=readrow(2,ti)
    nxt=readrow(2,ti+1)[4] if ti<rc[2] else rc[4]+1
    nxtm=readrow(2,ti+1)[5] if ti<rc[2] else rc[6]+1
    if ml<=entry<nxtm:
        print('ENTRY TYPE T%d %s.%s method range %d..%d'%(ti,getstr(ns),getstr(name),ml,nxtm-1))
    if ti<=20: print('T%d %s.%s methods %d..%d'%(ti,getstr(ns),getstr(name),ml,nxtm-1))
for mi in range(525,540):
    rva,impl,flags,name,sig,pl=readrow(6,mi); print('M%d RVA=%#x flags=%#x name=%r'%(mi,rva,flags,getstr(name)[:40]))
# Assembly row
print('Assembly:',[getstr(x) if i in (7,8) else x for i,x in enumerate(readrow(32,1))])
# AssemblyRef
for i in range(1,rc[35]+1):
    r=readrow(35,i); print('AsmRef',getstr(r[6]), getstr(r[7]), r[:4], r[4])

import re, os, sys
b=sys.argv[1]
evs=set()
for fn in os.listdir(b):
    if fn.endswith('.cs'):
        tt=open(os.path.join(b,fn),encoding='utf-8-sig').read()
        evs.update(re.findall(r'^\s*public event\s+[^\n]+\s+(\w+)\s*$', tt, re.M))
print('events', sorted(evs))
for fn in os.listdir(b):
    if not fn.endswith('.cs'): continue
    p=os.path.join(b,fn); tt=open(p,encoding='utf-8-sig').read(); o=tt
    for ev in evs: tt=tt.replace('this.'+ev, 'this.m_'+ev)
    tt=re.sub(r'^(\s*)static ', r'\1internal static ', tt, flags=re.M)
    if tt!=o: open(p,'w',encoding='utf-8').write(tt)
# rename entrypoint to Main
p=os.path.join(b,'yaFVCbxjsiXTtPxCDVTklkyJRQru.cs'); tt=open(p,encoding='utf-8-sig').read(); tt=tt.replace('NdrzmJgIBBgtPtjAZFBOujnSxdKb','Main'); open(p,'w',encoding='utf-8').write(tt)

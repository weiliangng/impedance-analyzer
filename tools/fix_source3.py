import re, os, sys
b=sys.argv[1]
for fn in os.listdir(b):
    if not fn.endswith('.cs'): continue
    p=os.path.join(b,fn); tt=open(p,encoding='utf-8-sig').read(); o=tt
    tt=re.sub(r'^(\s*)internal static (\w+)\(\)\s*$', r'\1static \2()', tt, flags=re.M)
    if tt!=o: open(p,'w',encoding='utf-8').write(tt)

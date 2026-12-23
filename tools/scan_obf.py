import re,os,sys,glob
d=sys.argv[1]
for p in sorted(glob.glob(os.path.join(d,'*.cs'))):
    t=open(p,encoding='utf-8-sig').read().splitlines()
    fn=os.path.basename(p)
    hits=[]
    for i,l in enumerate(t,1):
        s=l.strip()
        if re.match(r'^(public|internal|protected|private)?\s*(static\s+|sealed\s+|abstract\s+|partial\s+)*(class|struct|enum|interface)\s+\w+', s):
            nm=re.search(r'(class|struct|enum|interface)\s+(\w+)', s).group(2)
            if re.search(r'[a-z][A-Z][a-z]', nm) and len(nm)>=14: hits.append((i,'TYPE',nm))
        m=re.match(r'^(public|internal|protected|private)\s+(?:static\s+|virtual\s+|override\s+|const\s+|readonly\s+|event\s+|delegate\s+)*[\w<>\[\],\.\?]+\s+(\w+)\s*(\(|=>|=|;|\{|$)', s)
        if m:
            nm=m.group(2)
            if re.search(r'[a-z][A-Z][a-z]', nm) and len(nm)>=14: hits.append((i,'MEM',nm))
    if hits:
        print(fn)
        seen=set()
        for i,k,nm in hits:
            if (k,nm) in seen: continue
            seen.add((k,nm)); print(f'   L{i} {k} {nm}')

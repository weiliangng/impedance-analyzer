import re,os,sys
d=sys.argv[1]
for name in sys.argv[2:]:
    p=os.path.join(d,name+'.cs'); t=open(p,encoding='utf-8-sig').read().splitlines()
    print('=====',name,'=====')
    for i,l in enumerate(t,1):
        s=l.strip()
        if re.match(r'^(public|internal|protected|private)?\s*(static\s+)?(sealed\s+|abstract\s+)?(class|struct|enum|interface)\s+', s) or re.match(r'^(public|internal|protected|private)\s+(static\s+)?(event\s+|class\s+|struct\s+|enum\s+)?[^=;]*\([^;]*\)\s*$', s) or re.match(r'^(public|internal|protected|private)\s+(static\s+)?[^=;]*\([^;]*\)\s*$', s):
            if len(s)<220: print(f'  L{i}: {s}')

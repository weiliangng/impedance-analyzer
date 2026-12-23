import re,os,sys,glob
d=sys.argv[1]
for p in sorted(glob.glob(os.path.join(d,'*.cs'))):
    fn=os.path.basename(p); t=open(p,encoding='utf-8-sig').read()
    m=re.search(r'^(?:public |internal )?(?:static )?(?:sealed )?(?:abstract )?class (\w+)(?:\s*:\s*([^\n{]+))?', t, re.M)
    if not m: continue
    cls=m.group(1); base=(m.group(2) or '').strip()
    strs=[s for s in re.findall(r'"((?:[^"\\]|\\.){3,60})"', t)]
    # unique meaningful strings, skip common small ones
    seen=[]; 
    for s in strs:
        if s not in seen and not s.startswith('\\u') and s not in ('label1','System.Windows.Forms','System.Drawing'): seen.append(s)
    print(f'{fn[:-3]:42s} {cls:42s} : {base[:40]:40s} | ' + ' / '.join(seen[:6])[:170])

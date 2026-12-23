import os,re,sys,glob
d=sys.argv[1]
m={'uYZkQQnBFTpiJGhyhErgmibcSXls':'UnitSymbols','JKwcIhpFptCUYGQTRlLZfQdWHLrbb':'Symbols','JOiPywWdSphBKRfPunHdHiyRWZOB':'GetRelatedIdentities'}
pat=re.compile(r'(?<![A-Za-z0-9_])('+'|'.join(sorted(m,key=len,reverse=True))+r')(?![A-Za-z0-9_])')
for p in glob.glob(os.path.join(d,'**','*.cs'),recursive=True):
    if os.sep+'obj'+os.sep in p or os.sep+'bin'+os.sep in p: continue
    t=open(p,encoding='utf-8-sig').read(); o=t
    t=pat.sub(lambda x:m[x.group(1)],t)
    if t!=o: open(p,'w',encoding='utf-8').write(t)
old=os.path.join(d,'uYZkQQnBFTpiJGhyhErgmibcSXls.cs'); new=os.path.join(d,'UnitSymbols.cs')
if os.path.exists(old): os.replace(old,new)
print('done')

import re,struct,json,sys
p=sys.argv[1]; t=open(p,encoding='utf-8-sig').read()
fields={}
for m in re.finditer(r'(\w+)/\* Not supported: data\(([0-9A-Fa-f ]+)\) \*/;', t):
    name=m.group(1); b=bytes.fromhex(m.group(2)); fields[name]=b
    vals=struct.unpack('<%dd'%(len(b)//8), b)
    print(name, 'bytes', len(b), 'doubles', len(vals), 'first8', [round(x,8) for x in vals[:8]], 'last4', [round(x,8) for x in vals[-4:]])
json.dump({k:list(v) for k,v in fields.items()}, open(sys.argv[2],'w'))

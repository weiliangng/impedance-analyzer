import re,sys,os
for name in sys.argv[1:]:
    p=os.path.join(r'C:\Users\ngwei\AppData\Local\Temp\opencode\ilspy\decomp-deobf-decrypted',name+'.cs')
    t=open(p,encoding='utf-8-sig').read()
    print('=====',name)
    for m in re.finditer(r'\[yQZJyRBBJHRYhftgYEeeofpKChkK\(WlkrIynYqseivanDFZcTzlzDLsSd\s*=\s*"([^"]+)"\)\]\s*(?:\[[^\]]+\]\s*)*public\s+([^\n]+?)\s+(\w+)\s*\n', t):
        print(f'  {m.group(2):28s} {m.group(3):35s} <- {m.group(1)}')

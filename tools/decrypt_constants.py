import re, os, sys, json, shutil, lzma, struct
src_dir, const_lzma_path, out_dir = sys.argv[1], sys.argv[2], sys.argv[3]
# 1. Decrypt constants blob (already XOR-decrypted LZMA stream)
raw = open(const_lzma_path, 'rb').read()
dec = lzma.LZMADecompressor(format=lzma.FORMAT_ALONE)
blob = dec.decompress(raw)
assert len(blob) == 8340, len(blob)
# 2. Constant getter transforms
KEY = {
 '32': ((1835221113, 0xE4CE152E), 1),
 '33': (((-1308270307) & 0xffffffff, 0x6A4D7E9E), 0),
 '34': (((-2119443583) & 0xffffffff, 0x179C7C48), 3),
 '35': ((909239723, 0x19F14AAF), 2),
 '36': ((1068836241, 0xFEC5750F), 0),
}
def get_str(smethod, uid):
    (mul, xor), str_type = KEY[smethod]
    v = (((uid * mul) & 0xffffffff) ^ xor) & 0xffffffff
    t = v >> 30
    off = (v & 0x3fffffff) << 2
    if t == str_type:
        n = struct.unpack_from('<I', blob, off)[0]; off += 4
        return blob[off:off+n].decode('utf-8')
    if t in (0,1,2,3) and t != str_type:
        # scalar / array types are not used in this app's decompiled calls
        raise ValueError(f'non-string constant: smethod_{smethod} id={uid} type={t} off={off}')
    raise ValueError(f'unknown type {t}')
pat = re.compile(r'(?:global::)?_003CModule_003E\.smethod_(3[2-6])<string>\((\d+)u\)')
count = 0; cache = {}; mapping = {}
if os.path.exists(out_dir): shutil.rmtree(out_dir)
os.makedirs(out_dir)
for root, dirs, files in os.walk(src_dir):
    rel = os.path.relpath(root, src_dir)
    os.makedirs(os.path.join(out_dir, rel), exist_ok=True)
    for fn in files:
        sp = os.path.join(root, fn); dp = os.path.join(out_dir, rel, fn)
        if not fn.lower().endswith('.cs'):
            shutil.copyfile(sp, dp); continue
        text = open(sp, encoding='utf-8-sig').read()
        def repl(m):
            global count
            key = (m.group(1), int(m.group(2)))
            if key not in cache: cache[key] = get_str(*key)
            mapping[f'{key[0]}:{key[1]}'] = cache[key]
            count += 1
            return json.dumps(cache[key], ensure_ascii=True)
        new = pat.sub(repl, text)
        open(dp, 'w', encoding='utf-8').write(new)
print('replaced calls:', count, 'unique constants:', len(cache), 'blob bytes:', len(blob))
json.dump(mapping, open(os.path.join(out_dir, '..', 'constants.json'), 'w', encoding='utf-8'), indent=1, sort_keys=True)
# print a sample
for k in list(cache)[:10]: print(k, '=>', repr(cache[k]))

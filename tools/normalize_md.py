import struct, sys, shutil
src, dst = sys.argv[1], sys.argv[2]
shutil.copyfile(src, dst)
d = bytearray(open(dst, 'rb').read())
pe = struct.unpack_from('<I', d, 0x3c)[0]; opt = pe + 24; nsec = struct.unpack_from('<H', d, pe + 6)[0]; optsz = struct.unpack_from('<H', d, pe + 20)[0]
secs = []; so = opt + optsz
for i in range(nsec):
    name, vsz, va, rsz, ro, _, _, _, _, sch = struct.unpack_from('<8sIIIIIIHHI', d, so + i * 40); secs.append((name.rstrip(b'\0'), va, vsz, ro, rsz, sch))
def r2o(r):
    for n, va, vsz, ro, rsz, _ in secs:
        if va <= r < va + max(vsz, rsz): return ro + r - va
mo = r2o(0x3c92c)
vlen = struct.unpack_from('<I', d, mo + 12)[0]
off = mo + 16 + vlen
flags2, nstreams = struct.unpack_from('<HH', d, off)
streams = []; p = off + 4
for _ in range(nstreams):
    soff, ssz = struct.unpack_from('<II', d, p); p += 8
    end = d.index(0, p); name = d[p:end].decode(); p = (end + 4) & ~3
    streams.append((name, soff, ssz))
struct.pack_into('<H', d, off + 2, 4)
m = mo + streams[0][1]; sz = streams[0][2]
res, maj, minr, heaps, res2, valid, sorted_ = struct.unpack_from('<IBBBBQQ', d, m)
tables = [i for i in range(64) if (valid >> i) & 1]
o = m + 24; rc = {}
for t in tables:
    rc[t] = struct.unpack_from('<I', d, o)[0]; o += 4
extra = bytes(d[o:o+4]); old_data_start = o + 4
assert heaps & 0x40
sidx = 4 if heaps & 1 else 2; gidx = 4 if heaps & 2 else 2; bidx = 4 if heaps & 4 else 2
def ridx(t): return 2 if rc.get(t, 0) < 0x10000 else 4
def cidx(tags):
    bits = max(1, (len(tags) - 1).bit_length()); mx = max(rc.get(t, 0) for t in tags)
    return 2 if mx < (1 << (16 - bits)) else 4
G = {'TDOR': [2,1,27], 'HasConst': [4,8,23], 'HasCA': [6,4,1,2,8,9,10,0,14,23,20,17,26,27,32,35,38,39,40,42,44,43],
     'HasFM': [4,8], 'HasDS': [2,6,32], 'MRP': [2,1,26,6,27], 'HasSem': [20,23], 'MDOR': [6,10], 'MF': [4,6],
     'Impl': [38,35,39], 'CAT': [6,10], 'ResScope': [0,26,35,1], 'TMDef': [2,6]}
csz = {k: cidx(v) for k, v in G.items()}
L = {
 0: ['u2','s','g','g','g'], 1: ['c:ResScope','s','s'], 2: ['u4','s','s','c:TDOR','r:4','r:6'],
 4: ['u2','s','b'], 6: ['u4','u2','u2','s','b','r:8'], 8: ['u2','u2','s'], 9: ['r:2','c:TDOR'],
 10: ['c:MRP','s','b'], 11: ['u2','c:HasConst','b'], 12: ['c:HasCA','c:CAT','b'], 13: ['r:4','b'], 14: ['u2','c:HasDS','b'],
 15: ['u2','u4','r:4'], 17: ['b'], 18: ['r:2','r:20'], 20: ['u2','s','c:TDOR'], 21: ['r:2','r:23'], 23: ['u2','s','b'],
 24: ['u2','r:6','c:HasSem'], 25: ['r:2','c:MDOR','c:MDOR'], 26: ['s'], 27: ['b'], 28: ['u2','c:MF','s','r:26'],
 29: ['u4','r:4'], 30: ['u4','u4'], 31: ['u4'], 32: ['u4','u2','u2','u2','u2','u4','b','s','s'], 35: ['u2','u2','u2','u2','u4','b','s','s','b'],
 40: ['u4','u4','s','c:Impl'], 41: ['r:2','r:2'], 42: ['u2','u2','c:TMDef','s'], 43: ['c:MDOR','b'], 44: ['r:42','c:TDOR']}
def rowsz(t):
    z = 0
    for f in L[t]:
        if f == 's': z += sidx
        elif f == 'g': z += gidx
        elif f == 'b': z += bidx
        elif f == 'u4': z += 4
        elif f == 'u2': z += 2
        elif f.startswith('r:'): z += ridx(int(f[2:]))
        elif f.startswith('c:'): z += csz[f[2:]]
    return z
sizes = {t: rowsz(t) * rc[t] for t in tables}
assert sum(sizes.values()) == m + sz - old_data_start
start30 = old_data_start + sum(sizes[t] for t in tables if t < 30)
len30 = sizes[30] + sizes[31]
data_before = bytes(d[old_data_start:start30])
data_after = bytes(d[start30 + len30:old_data_start + sum(sizes.values())])
new_tables = [t for t in tables if t not in (30, 31)]
new_valid = 0; new_sorted = 0
for t in new_tables:
    new_valid |= 1 << t
    if (sorted_ >> t) & 1: new_sorted |= 1 << t
assert not (new_valid & ((1 << 30) | (1 << 31)))
hdr = bytearray(struct.pack('<IBBBBQQ', res, maj, minr, heaps, res2, new_valid, new_sorted))
for t in new_tables: hdr += struct.pack('<I', rc[t])
hdr += extra + data_before + data_after
assert len(hdr) <= sz
hdr += b'\0' * (sz - len(hdr))
d[m:m + sz] = hdr
open(dst, 'wb').write(d)
print('wrote', dst, 'new header+data len', len(hdr), 'stream size', sz, 'removed', len30)

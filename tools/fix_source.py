import re, struct, json, sys, os
b = sys.argv[1]
rw = os.path.join(b, 'rwscEaGCMmgyWONuFghyipxdwaaT.cs')
t = open(rw, encoding='utf-8-sig').read()
fields = {}
for m in re.finditer(r'(\w+)/\* Not supported: data\(([0-9A-Fa-f ]+)\) \*/;', t):
    fields[m.group(1)] = bytes.fromhex(m.group(2))
def dbls(name):
    raw = fields[name]; vals = struct.unpack('<%dd' % (len(raw)//8), raw)
    return ',\n\t\t'.join(', '.join(repr(v) for v in vals[i:i+5]) for i in range(0, len(vals), 5))
pz = '''using System;

public static class PzUlrMPPZyNNtkCwwXCsNvbKyauK
{
	// 200-point logarithmic frequency table, 10 kHz .. 10 MHz
	public static double[] FFgONVYzPLCkDYHAtXTszhnvNJGe = new double[200]
	{
		%s
	};

	// 200-point correction table (dB), 0 .. -12.5055
	public static double[] IIvQfNYNoYGXRgSjVlQqyyMmmLkiA = new double[200]
	{
		%s
	};
}
''' % (dbls('A1A157EF1428B472A55CD736FB61E47308416AEF'), dbls('tvbaqbPebVzjieNEWwFKRquvbAyC_0'))
open(os.path.join(b, 'PzUlrMPPZyNNtkCwwXCsNvbKyauK.cs'), 'w', encoding='utf-8').write(pz)
# keep only the FNV hash helper (used by the UI for string switches)
hashsrc = '''using System;

internal static class rwscEaGCMmgyWONuFghyipxdwaaT
{
	internal static uint puBDSNCztWWWeLiXaiuwQJyAnNoab(string string_0)
	{
		uint num = default(uint);
		if (string_0 != null)
		{
			num = 2166136261u;
			for (int i = 0; i < string_0.Length; i++)
			{
				num = (string_0[i] ^ num) * 16777619;
			}
		}
		return num;
	}
}
'''
open(rw, 'w', encoding='utf-8').write(hashsrc)
# tnKEr static ctor: replace InitializeArray calls with literal tables
tk = os.path.join(b, 'tnKErEgKbcCkWVFzdXgpeGFppfuh.cs')
s = open(tk, encoding='utf-8-sig').read()
old = '''		double[] array_ = new double[4];
		smethod_0((Array)array_, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
		jDpsdMawTWOgDxPZbHJkxuaBbwtE = array_;
		double[] array_2 = new double[4];
		smethod_0((Array)array_2, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
		fgwIxyhWTrJnaRjuakMRGvOPrSwv = array_2;'''
new = '''		jDpsdMawTWOgDxPZbHJkxuaBbwtE = new double[4] { 0.0, 1.0, 3.5, 100.0 };
		fgwIxyhWTrJnaRjuakMRGvOPrSwv = new double[4] { 0.0, 0.2, 0.4, 0.5 };'''
assert old in s, 'tnKEr static ctor pattern not found'
s = s.replace(old, new)
# remove unused InitializeArray helper smethod_0 in tnKEr
s2 = re.sub(r'\n\tstatic void smethod_0\(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0\)\n\t\{\n\t\tRuntimeHelpers\.InitializeArray\(array_0, runtimeFieldHandle_0\);\n\t\}\n', '\n', s)
assert s2 != s, 'tnKEr helper removal failed'
open(tk, 'w', encoding='utf-8').write(s2)
# AssemblyInfo remove ConfusedBy
ai = os.path.join(b, 'Properties', 'AssemblyInfo.cs')
s = open(ai, encoding='utf-8-sig').read(); s = '\n'.join(l for l in s.splitlines() if 'ConfusedBy' not in l) + '\n'; open(ai, 'w', encoding='utf-8').write(s)
# Event accesses -> backing fields
event_names = set()
for fn in os.listdir(b):
    if fn.endswith('.cs'):
        tt = open(os.path.join(b, fn), encoding='utf-8-sig').read()
        event_names.update(re.findall(r'public event\s+[^\n]+\s+(\w+);', tt))
for fn in os.listdir(b):
    if not fn.endswith('.cs'): continue
    p = os.path.join(b, fn); tt = open(p, encoding='utf-8-sig').read(); orig = tt
    for ev in event_names:
        tt = tt.replace('this.' + ev, 'this.m_' + ev)
    if tt != orig: open(p, 'w', encoding='utf-8').write(tt)
# accessibility: private static -> internal static (IL-level access was looser than C#)
for fn in os.listdir(b):
    if not fn.endswith('.cs'): continue
    p = os.path.join(b, fn); tt = open(p, encoding='utf-8-sig').read(); orig = tt
    tt = re.sub(r'\bprivate static\b', 'internal static', tt)
    if tt != orig: open(p, 'w', encoding='utf-8').write(tt)
print('fixes applied; events:', sorted(event_names))

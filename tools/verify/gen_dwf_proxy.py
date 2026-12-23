"""Generate a logging proxy DLL for Digilent DWF (x86, cdecl) from dwf.h.

Builds dwf_proxy.cpp + dwf_proxy.def in tools/verify/proxy_build/.
The proxy loads the real DWF DLL (expected as dwf_real.dll next to the proxy or in
C:\\Windows\\SysWOW64\\dwf.dll via env override), logs every exported call used by
ImpedanceAnalyzer to a trace file (DWF_TRACE_LOG env var), and forwards to real DWF.
"""
import glob
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.join(ROOT, "src", "ImpedanceAnalyzer")
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "proxy_build")
HEADER = r"C:\Program Files\Digilent\WaveFormsSDK\inc\dwf.h"

# 1) Native functions imported by the app (Dwf*.cs)
used = set()
for p in glob.glob(os.path.join(SRC, "Dwf*.cs")):
    t = open(p, encoding="utf-8-sig").read()
    pat = r'\[DllImport\("dwf\.dll"[^\]]*\]\s*public static extern\s+[\w<>\[\]]+\s+(\w+)\s*\('
    for m in re.finditer(pat, t, re.S):
        decl = m.group(0)
        ep = re.search(r'EntryPoint\s*=\s*"(\w+)"', decl)
        used.add(ep.group(1) if ep else m.group(1))

# 2) Prototypes from dwf.h
h = open(HEADER, encoding="utf-8", errors="ignore").read()
protos = {}
for ret, name, args in re.findall(r"DWFAPI\s+([^;]+?)\s+(FDwf\w+)\s*\(([^;]*?)\)\s*;", h, re.S):
    protos[name] = (ret.strip(), re.sub(r"\s+", " ", args.strip()))

missing = sorted(used - set(protos))
if missing:
    raise SystemExit("missing in dwf.h: %r" % missing)
print("used DWF exports:", len(used))


def split_params(args):
    if args in ("", "void"):
        return []
    parts, depth, cur = [], 0, ""
    for ch in args:
        if ch in "([":
            depth += 1
        elif ch in ")]":
            depth -= 1
        if ch == "," and depth == 0:
            parts.append(cur)
            cur = ""
        else:
            cur += ch
    if cur.strip():
        parts.append(cur)
    return [p.strip() for p in parts]


def parse_param(p):
    m = re.match(r"^(.*?)([A-Za-z_]\w*)\s*(\[[^\]]*\])?$", p)
    if not m or not m.group(1).strip():
        raise ValueError("bad param: " + p)
    return re.sub(r"\s+", " ", m.group(1).strip()), m.group(2), bool(m.group(3))


def classify(ptype, is_array):
    t = ptype.replace("const ", "").strip()
    if "char" in t and ("*" in t or is_array):
        return "str"
    if "*" in t or is_array:
        return "ptr"
    if t == "double":
        return "dbl"
    return "int"


def ctype_text(ptype, name, is_array):
    # keep exact C type; for array params use pointer to avoid array-size mismatch issues
    if is_array:
        base = ptype.replace("const ", "").strip()
        return "%s *%s" % (base, name)
    return "%s %s" % (ptype, name)


lines = []
lines.append("// Auto-generated DWF logging proxy (see gen_dwf_proxy.py)")
lines.append("#define WIN32 1")
lines.append("#define DWFAPI extern \"C\"")
lines.append("#include <windows.h>")
lines.append("#include <stdio.h>")
lines.append("#include <stdlib.h>")
lines.append("#include <string.h>")
lines.append("#include \"dwf.h\"")
lines.append("")
lines.append("static HMODULE g_real = NULL;")
lines.append("static void* resolve_real(const char* name) {")
lines.append("    if (!g_real) {")
lines.append("        const char* p = getenv(\"DWF_REAL_DLL\");")
lines.append("        if (!p) p = \"dwf_real.dll\";")
lines.append("        g_real = LoadLibraryA(p);")
lines.append("        if (!g_real) {")
lines.append("            g_real = LoadLibraryA(\"C:\\\\Windows\\\\SysWOW64\\\\dwf.dll\");")
lines.append("        }")
lines.append("    }")
lines.append("    if (!g_real) return NULL;")
lines.append("    return (void*)GetProcAddress(g_real, name);")
lines.append("}")
lines.append("static void logline(const char* s) {")
lines.append("    const char* p = getenv(\"DWF_TRACE_LOG\");")
lines.append("    if (!p) p = \"dwf_trace.log\";")
lines.append("    FILE* f = fopen(p, \"a\");")
lines.append("    if (f) { fputs(s, f); fputc('\\n', f); fclose(f); }")
lines.append("}")
lines.append("static void append_str(char* buf, size_t cap, const char* s) {")
lines.append("    size_t n = strlen(buf);")
lines.append("    if (n < cap - 1) strncat(buf, s, cap - 1 - n);")
lines.append("}")
lines.append("")
lines.append("typedef int (__cdecl *PFN_%s)(%s);" % ("Dummy", "void"))
lines.append("")

defs = []
for name in sorted(used):
    ret, args = protos[name]
    params = split_params(args)
    parsed = [parse_param(p) for p in params]
    sig_params = ", ".join(ctype_text(t, n, arr) for t, n, arr in parsed) if parsed else "void"
    lines.append("extern \"C\" int __cdecl %s(%s) {" % (name, sig_params))
    lines.append("    typedef int (__cdecl *PFN)(%s);" % (sig_params if parsed else "void"))
    lines.append("    static PFN fp = NULL;")
    lines.append("    if (!fp) fp = (PFN)resolve_real(\"%s\");" % name)
    lines.append("    char msg[2048]; msg[0] = 0;")
    lines.append("    sprintf(msg, \"> %s(\");" % name)
    for t, n, arr in parsed:
        cat = classify(t, arr)
        one = " %s=" % n if name else ""
        if cat == "dbl":
            lines.append("    { char b[64]; sprintf(b, \" %s=%%.17g\", (double)%s); append_str(msg, sizeof(msg), b); }" % (n, n))
        elif cat == "int":
            lines.append("    { char b[64]; sprintf(b, \" %s=%%lld\", (long long)%s); append_str(msg, sizeof(msg), b); }" % (n, n))
        elif cat == "str":
            lines.append("    append_str(msg, sizeof(msg), \" %s=str\");" % n)
        else:
            lines.append("    append_str(msg, sizeof(msg), %s ? \" %s=ptr\" : \" %s=null\");" % (n, n, n))
    lines.append("    append_str(msg, sizeof(msg), \" )\");")
    lines.append("    logline(msg);")
    call_args = ", ".join(n for _, n, _ in parsed)
    if call_args:
        lines.append("    int r = fp ? fp(%s) : 0;" % call_args)
    else:
        lines.append("    int r = fp ? fp() : 0;")
    lines.append("    sprintf(msg, \"< %s => %%d\", r);" % name)
    for t, n, arr in parsed:
        cat = classify(t, arr)
        if cat == "str":
            lines.append("    { char b[600]; const char* s = %s ? %s : \"\"; char q[512]; size_t i, j = 0; for (i = 0; s[i] && j < 500 && i < 400; i++) { unsigned char c = (unsigned char)s[i]; if (c == '\\\\') { q[j++]='\\\\'; q[j++]='\\\\'; } else if (c >= 32 && c < 127) { q[j++]=c; } else { q[j++]='?'; } } q[j]=0; sprintf(b, \" %s=\\\"%%s\\\"\", q); append_str(msg, sizeof(msg), b); }" % (n, n, n))
    lines.append("    logline(msg);")
    lines.append("    return r;")
    lines.append("}")
    lines.append("")
    defs.append(name)

os.makedirs(OUT, exist_ok=True)
with open(os.path.join(OUT, "dwf_proxy.cpp"), "w", encoding="utf-8") as f:
    f.write("\n".join(lines))
with open(os.path.join(OUT, "dwf_proxy.def"), "w", encoding="utf-8") as f:
    f.write("LIBRARY dwf\nEXPORTS\n")
    for d in defs:
        f.write("    %s\n" % d)
print("wrote", os.path.join(OUT, "dwf_proxy.cpp"), "exports:", len(defs))

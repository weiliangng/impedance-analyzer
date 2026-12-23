"""Runtime DWF P/Invoke call tracer using Frida (works for protected original and rebuilt exe).

Spawns the target exe, waits for dwf.dll to load, hooks all DWF functions the app imports, and
writes a call trace (call args + return value + string outputs) to the log file.

Usage: python frida_trace.py <exe> <workdir> <trace_log> <seconds>
"""
import glob
import json
import os
import re
import sys
import time

import frida

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.join(ROOT, "src", "ImpedanceAnalyzer")
HEADER = r"C:\Program Files\Digilent\WaveFormsSDK\inc\dwf.h"

exe, workdir, trace_path, duration = sys.argv[1], sys.argv[2], sys.argv[3], float(sys.argv[4])

used = set()
for p in glob.glob(os.path.join(SRC, "Dwf*.cs")):
    t = open(p, encoding="utf-8-sig").read()
    pat = r'\[DllImport\("dwf\.dll"[^\]]*\]\s*public static extern\s+[\w<>\[\]]+\s+(\w+)\s*\('
    for m in re.finditer(pat, t, re.S):
        decl = m.group(0)
        ep = re.search(r'EntryPoint\s*=\s*"(\w+)"', decl)
        used.add(ep.group(1) if ep else m.group(1))

h = open(HEADER, encoding="utf-8", errors="ignore").read()
protos = {}
for ret, name, args in re.findall(r"DWFAPI\s+([^;]+?)\s+(FDwf\w+)\s*\(([^;]*?)\)\s*;", h, re.S):
    protos[name] = re.sub(r"\s+", " ", args.strip())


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
    if not m:
        raise ValueError(p)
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


meta = {}
for name in used:
    off = 4  # return address at [esp]
    args = []
    for p in split_params(protos[name]):
        t, pname, arr = parse_param(p)
        cat = classify(t, arr)
        args.append({"name": pname, "cat": cat, "off": off})
        off += 8 if cat == "dbl" else 4
    meta[name] = {"args": args, "ret": "int"}

js = r"""
const META = %s;
const hooked = {};
let hookedModule = null;
function tryHook() {
    if (hookedModule) return;
    const m = Process.findModuleByName('dwf.dll');
    if (!m) return;
    hookedModule = m;
    send({line: '# module ' + m.path});
    const exps = m.enumerateExports();
    for (const e of exps) {
        const meta = META[e.name];
        if (!meta || hooked[e.name]) continue;
        hooked[e.name] = true;
        const name = e.name;
        Interceptor.attach(e.address, {
            onEnter: function () {
                try {
                    let msg = '> ' + name + '(';
                    for (const a of meta.args) {
                        if (a.cat === 'dbl') {
                            const d = this.context.esp.add(a.off).readDouble();
                            msg += ' ' + a.name + '=' + d;
                        } else if (a.cat === 'int') {
                            const v = this.context.esp.add(a.off).readInt();
                            msg += ' ' + a.name + '=' + v;
                        } else if (a.cat === 'str') {
                            msg += ' ' + a.name + '=str';
                        } else {
                            const v = this.context.esp.add(a.off).readPointer();
                            msg += ' ' + a.name + (v.isNull() ? '=null' : '=ptr');
                        }
                    }
                    msg += ' )';
                    send({line: msg});
                    this.fnName = name;
                    this.meta = meta;
                    this.strs = [];
                    for (const a of meta.args) {
                        if (a.cat === 'str') {
                            this.strs.push({name: a.name, ptr: this.context.esp.add(a.off).readPointer()});
                        }
                    }
                } catch (err) {
                    send({line: '! onEnter ' + name + ' ' + err});
                }
            },
            onLeave: function (retval) {
                try {
                    let msg = '< ' + this.fnName + ' => ' + retval.toInt32();
                    for (const sp of this.strs) {
                        try {
                            let s = '';
                            if (!sp.ptr.isNull()) {
                                const cs = sp.ptr.readCString();
                                if (cs !== null) s = cs.replace(/\\/g, '\\\\').replace(/"/g, '\\"').substr(0, 400);
                            }
                            msg += ' ' + sp.name + '="' + s + '"';
                        } catch (e2) { msg += ' ' + sp.name + '="<err>"'; }
                    }
                    send({line: msg});
                } catch (err) {
                    send({line: '! onLeave ' + err});
                }
            }
        });
    }
}
setInterval(tryHook, 100);
tryHook();
""" % (json.dumps(meta),)

logf = open(trace_path, "w", encoding="utf-8")

device = frida.get_local_device()
pid = device.spawn([exe], cwd=workdir)
session = device.attach(pid)


def on_message(message, data):
    if message.get("type") == "send":
        logf.write(message["payload"]["line"] + "\n")
        logf.flush()
    elif message.get("type") == "error":
        logf.write("! script error: %s\n" % message.get("description"))
        logf.flush()


script = session.create_script(js)
script.on("message", on_message)
script.load()
device.resume(pid)
start = time.time()
try:
    while time.time() - start < duration:
        time.sleep(0.25)
finally:
    try:
        device.kill(pid)
    except Exception:
        pass
    logf.close()

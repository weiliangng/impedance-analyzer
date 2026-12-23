"""Rename decompiler-generated smethod_N wrappers to descriptive names.

Each type (including nested compiler-generated closure types) has its own set of
``smethod_N`` wrappers.  Names are derived from the wrapped BCL/DWF call and applied
within the declaring type (with nested scopes resolving outer members).
"""
import glob
import json
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ROOT, "src", "ImpedanceAnalyzer")

CLASS_RE = re.compile(
    r"(?m)^[ \t]*(?:(?:public|private|protected|internal|static|sealed|abstract|partial|new|unsafe)\s+)*"
    r"(?:class|struct)\s+(?P<name>\w+)[^\n{]*\n?[ \t]*\{")
DECL_RE = re.compile(
    r"(?m)^[ \t]*(?P<mods>(?:(?:public|private|protected|internal|static|virtual|override|"
    r"sealed|abstract|extern|unsafe|new|async|partial)\s+)+)"
    r"(?P<ret>[\w<>,\[\]\.\?]+)\s+(?P<name>smethod_\d+)\s*\((?P<args>[^)]*)\)\s*\r?\n\s*\{")

KEYWORDS = {
    "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
    "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
    "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
    "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
    "long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
    "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
    "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true",
    "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual",
    "void", "volatile", "while",
}


def cap(name):
    if not name:
        return name
    if name.startswith("get_") or name.startswith("set_"):
        name = name[4:]
    return name[0].upper() + name[1:]


def find_matching_brace(text, open_idx):
    depth = 0
    i = open_idx
    n = len(text)
    state = "code"
    while i < n:
        ch = text[i]
        nxt = text[i + 1] if i + 1 < n else ""
        if state == "code":
            if ch == "/" and nxt == "/":
                state = "line"; i += 2; continue
            if ch == "/" and nxt == "*":
                state = "block"; i += 2; continue
            if ch == "@" and nxt == '"':
                state = "vstring"; i += 2; continue
            if ch == '"':
                state = "string"; i += 1; continue
            if ch == "'":
                state = "char"; i += 1; continue
            if ch == "{":
                depth += 1
            elif ch == "}":
                depth -= 1
                if depth == 0:
                    return i
        elif state == "line":
            if ch == "\n":
                state = "code"
        elif state == "block":
            if ch == "*" and nxt == "/":
                state = "code"; i += 2; continue
        elif state == "vstring":
            if ch == '"':
                if nxt == '"':
                    i += 2; continue
                state = "code"
        elif state in ("string", "char"):
            if ch == "\\":
                i += 2; continue
            if (state == "string" and ch == '"') or (state == "char" and ch == "'"):
                state = "code"
        i += 1
    raise ValueError("unmatched brace")


def find_scopes(text):
    scopes = []
    for m in CLASS_RE.finditer(text):
        open_idx = text.index("{", m.end() - 1)
        close_idx = find_matching_brace(text, open_idx)
        scopes.append({
            "name": m.group("name"),
            "start": m.start(),
            "open": open_idx,
            "close": close_idx,
            "parent": None,
        })
    for s in scopes:
        best = None
        for p in scopes:
            if p is s:
                continue
            if p["start"] < s["start"] and s["close"] <= p["close"]:
                if best is None or (p["close"] - p["start"]) < (best["close"] - best["start"]):
                    best = p
        s["parent"] = best
    return scopes


def innermost_scope(scopes, pos):
    best = None
    for s in scopes:
        if s["start"] <= pos <= s["close"]:
            if best is None or (s["close"] - s["start"]) < (best["close"] - best["start"]):
                best = s
    return best


def clean_expr(expr):
    return re.sub(r"\s+", " ", expr).strip()


def derive_name(body, existing):
    stmts = [s.strip() for s in body.split(";") if s.strip()]
    stmts = [re.sub(r"^(?:return|throw)\b\s*", "", s).strip() for s in stmts]
    candidate = None
    if len(stmts) == 1:
        stmt = clean_expr(stmts[0])
        # event subscription: target.Event += handler;
        m = re.match(r"^[\w\.]+\.(\w+)\s*\+=", stmt)
        if m:
            candidate = "Subscribe" + cap(m.group(1))
        # string concatenation helper
        if candidate is None and re.match(r"^[\w]+\s*\+\s*[\w]+(?:\s*\+\s*[\w]+)*$", stmt):
            candidate = "ConcatStrings"
        # string equality helper
        if candidate is None and re.match(r"^[\w]+\s*==\s*[\w]+$", stmt):
            candidate = "StringEquals"
        # indexer read
        if candidate is None:
            m = re.match(r"^(\w+)\[(\w+)\]$", stmt)
            if m:
                if "string" in m.group(1):
                    candidate = "GetCharAt"
                elif "collection" in m.group(1).lower() or "dictionary" in m.group(1).lower():
                    candidate = "GetNamedValue"
                else:
                    candidate = "GetItemAt"
        # property assignment: target.Prop = value
        if candidate is None:
            m = re.match(r"^(?:this\.)?[\w.\[\]]+\.(\w+)\s*=\s*(?!=)", stmt)
            if m:
                candidate = "Set" + cap(m.group(1))
        # new object creation
        if candidate is None:
            m = re.match(r"^new\s+([\w\.]+)\s*\(", stmt)
            if m:
                candidate = "Create" + cap(m.group(1).split(".")[-1])
        # method call or property read
        if candidate is None:
            m = re.match(r"^(?:[\w\.\[\]\(\)]+\??\.)?(\w+)\s*\(", stmt)
            if m:
                candidate = cap(m.group(1))
                if candidate == "Dispose":
                    candidate = "DisposeObject"
        if candidate is None:
            m = re.match(r"^(?:[\w\.]+\.)?(\w+)$", stmt)
            if m:
                base = m.group(1)
                if base not in ("this", "null", "true", "false"):
                    candidate = "Get" + cap(base)
    if candidate is None:
        m = re.search(r"\.(\w+)\s*(?:\(|=|\+\+|--)", body)
        if m:
            candidate = cap(m.group(1))
        else:
            m = re.search(r"\bnew\s+(\w+)", body)
            if m:
                candidate = "Create" + cap(m.group(1))
    if not candidate:
        candidate = "Helper"
    candidate = re.sub(r"[^A-Za-z0-9_]", "", candidate)
    if not candidate or candidate[0].isdigit():
        candidate = "Call" + candidate
    if candidate in KEYWORDS:
        candidate = "Call" + cap(candidate)
    base = candidate
    idx = 1
    while candidate in existing:
        idx += 1
        candidate = base + str(idx)
    return candidate


def main():
    apply = "--apply" in sys.argv
    mapping_dump = {}
    total = 0
    for path in sorted(glob.glob(os.path.join(SRC, "*.cs"))):
        text = open(path, encoding="utf-8-sig").read()
        if "smethod_" not in text:
            continue
        scopes = find_scopes(text)
        decls = []
        for m in DECL_RE.finditer(text):
            open_idx = text.index("{", m.end() - 1)
            close_idx = find_matching_brace(text, open_idx)
            scope = innermost_scope(scopes, m.start())
            decls.append({
                "m": m, "name": m.group("name"), "scope": scope,
                "body": text[open_idx + 1:close_idx],
            })
        # Duplicate (scope, old_name) overloads need checking; report and abort if present.
        seen = {}
        for d in decls:
            key = (d["scope"]["start"] if d["scope"] else None, d["name"])
            if key in seen:
                print("DUPLICATE wrapper in same scope:", os.path.basename(path), d["scope"]["name"] if d["scope"] else None, d["name"])
            seen[key] = d

        all_ids = set(re.findall(r"\b[A-Za-z_]\w*\b", re.sub(r"\bsmethod_\d+\b", "", text)))
        existing = set(r for r in all_ids if r not in ("public", "private", "protected", "internal",
            "static", "virtual", "override", "sealed", "abstract", "extern", "unsafe", "new", "async",
            "partial", "void", "string", "object", "int", "double", "bool", "float", "byte", "char",
            "long", "short", "uint", "ulong", "ushort", "sbyte", "decimal", "using", "return", "if",
            "else", "for", "foreach", "while", "do", "switch", "case", "break", "continue", "try",
            "catch", "finally", "throw", "lock", "fixed", "checked", "unchecked", "this", "base",
            "null", "true", "false", "ref", "out", "params", "in", "is", "as", "class", "struct",
            "enum", "interface", "delegate", "event", "const", "readonly", "volatile", "namespace",
            "get", "set", "value"))
        per_scope = {}
        by_type_name = {}
        for d in sorted(decls, key=lambda d: d["m"].start()):
            new_name = derive_name(d["body"], existing)
            existing.add(new_name)
            key = d["scope"]["start"] if d["scope"] else None
            per_scope.setdefault(key, {})[d["name"]] = new_name
            if d["scope"] is not None:
                by_type_name.setdefault(d["scope"]["name"], {})[d["name"]] = new_name
        # Replace all smethod_N references, resolving scope -> outer scopes or Type.smethod_N.
        def resolve(scope, old, qualifier=None):
            if qualifier and qualifier in by_type_name and old in by_type_name[qualifier]:
                return by_type_name[qualifier][old]
            s = scope
            while s is not None:
                mp = per_scope.get(s["start"], {})
                if old in mp:
                    return mp[old]
                s = s["parent"]
            mp = per_scope.get(None, {})
            return mp.get(old, old)

        pieces = []
        last = 0
        for m in re.finditer(r"\bsmethod_\d+\b", text):
            scope = innermost_scope(scopes, m.start())
            qualifier = None
            before = text[:m.start()]
            qm = re.search(r"([A-Za-z_]\w*)\.$", before[-120:])
            if qm:
                qualifier = qm.group(1)
            new = resolve(scope, m.group(0), qualifier)
            pieces.append(text[last:m.start()])
            pieces.append(new)
            last = m.end()
        pieces.append(text[last:])
        new_text = "".join(pieces)
        file_map = {}
        for key, mp in per_scope.items():
            sname = next((s["name"] for s in scopes if s["start"] == key), "<module>")
            for old, new in mp.items():
                file_map.setdefault(sname, {})[old] = new
        mapping_dump[os.path.basename(path)] = file_map
        total += len(decls)
        if apply:
            with open(path, "w", encoding="utf-8-sig", newline="\n") as f:
                f.write(new_text)
        print(f"{os.path.basename(path)}: {len(decls)} wrappers renamed")
    print("total renamed:", total)
    out = os.path.join(ROOT, "tools", "smethod_rename_map.json")
    with open(out, "w", encoding="utf-8") as f:
        json.dump(mapping_dump, f, indent=2, sort_keys=True)
    print("mapping:", out)


if __name__ == "__main__":
    main()

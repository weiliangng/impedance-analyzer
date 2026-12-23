"""Apply the semantic method-name map to the recovered source."""
import glob
import json
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ROOT, "src", "ImpedanceAnalyzer")
MAP_PATH = os.path.join(ROOT, "tools", "method_rename_map.json")


def main():
    data = json.load(open(MAP_PATH, encoding="utf-8"))
    glob_map = {k: v for k, v in data.get("global", {}).items() if k != v}
    per_file = data.get("per_file", {})
    total = 0
    for path in sorted(glob.glob(os.path.join(SRC, "*.cs"))):
        base = os.path.basename(path)
        text = open(path, encoding="utf-8-sig").read()
        mapping = dict(glob_map)
        mapping.update({k: v for k, v in per_file.get(base, {}).items() if k != v})
        changed = 0
        for old, new in sorted(mapping.items(), key=lambda kv: -len(kv[0])):
            if old not in text:
                continue
            new_text, n = re.subn(r"\b" + re.escape(old) + r"\b", new, text)
            if n:
                text = new_text
                changed += n
        if changed:
            with open(path, "w", encoding="utf-8-sig", newline="\n") as f:
                f.write(text)
            total += changed
            print(f"{base}: {changed} occurrences renamed")
    print("total occurrences renamed:", total)


if __name__ == "__main__":
    main()

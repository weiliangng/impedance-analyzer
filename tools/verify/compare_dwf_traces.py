import sys
from collections import Counter

def load_pairs(path):
    lines = [l.rstrip('\n') for l in open(path, encoding='utf-8')]
    pairs = []
    i = 0
    while i < len(lines):
        if lines[i].startswith('> ') and i + 1 < len(lines) and lines[i + 1].startswith('< '):
            pairs.append((lines[i], lines[i + 1]))
            i += 2
        else:
            i += 1
    return pairs

def collapse_status_polls(pairs):
    out = []
    for x in pairs:
        if out and out[-1] == x and x[0].startswith('> FDwfAnalogInStatus('):
            continue
        out.append(x)
    return out

def main():
    if len(sys.argv) != 3:
        print('usage: compare_dwf_traces.py <orig_trace> <rebuilt_trace>')
        return 2
    a = load_pairs(sys.argv[1])
    b = load_pairs(sys.argv[2])
    ca = collapse_status_polls(a)
    cb = collapse_status_polls(b)
    print('raw pairs: orig=%d rebuilt=%d' % (len(a), len(b)))
    print('collapsed pairs: orig=%d rebuilt=%d' % (len(ca), len(cb)))
    if ca == cb:
        print('MATCH: collapsed DWF call/return traces are identical')
        return 0
    n = min(len(ca), len(cb))
    first = next((i for i in range(n) if ca[i] != cb[i]), n)
    print('DIFF at collapsed pair %d' % first)
    for tag, arr in (('orig', ca), ('reb', cb)):
        for j in range(max(0, first - 2), min(len(arr), first + 5)):
            print('  %s[%d] %s || %s' % (tag, j, arr[j][0], arr[j][1]))
    return 1

if __name__ == '__main__':
    sys.exit(main())

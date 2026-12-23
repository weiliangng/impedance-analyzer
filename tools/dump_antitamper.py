import ctypes, ctypes.wintypes as wt, subprocess, time, struct, sys, shutil, os
exe, out_exe, out_sec = sys.argv[1], sys.argv[2], sys.argv[3]
orig = sys.argv[4]
k32 = ctypes.WinDLL('kernel32', use_last_error=True)
TH32CS_SNAPMODULE = 0x8; TH32CS_SNAPMODULE32 = 0x10
PROCESS_VM_READ = 0x10; PROCESS_QUERY_INFORMATION = 0x400
class MODULEENTRY32W(ctypes.Structure):
    _fields_ = [('dwSize', wt.DWORD), ('th32ModuleID', wt.DWORD), ('th32ProcessID', wt.DWORD), ('GlblcntUsage', wt.DWORD), ('ProccntUsage', wt.DWORD), ('modBaseAddr', ctypes.c_void_p), ('modBaseSize', wt.DWORD), ('hModule', wt.HMODULE), ('szModule', wt.WCHAR * 256), ('szExePath', wt.WCHAR * 260)]
k32.CreateToolhelp32Snapshot.argtypes = [wt.DWORD, wt.DWORD]; k32.CreateToolhelp32Snapshot.restype = wt.HANDLE
k32.Module32FirstW.argtypes = [wt.HANDLE, ctypes.POINTER(MODULEENTRY32W)]; k32.Module32FirstW.restype = wt.BOOL
k32.Module32NextW.argtypes = [wt.HANDLE, ctypes.POINTER(MODULEENTRY32W)]; k32.Module32NextW.restype = wt.BOOL
k32.OpenProcess.argtypes = [wt.DWORD, wt.BOOL, wt.DWORD]; k32.OpenProcess.restype = wt.HANDLE
k32.ReadProcessMemory.argtypes = [wt.HANDLE, ctypes.c_void_p, ctypes.c_void_p, ctypes.c_size_t, ctypes.POINTER(ctypes.c_size_t)]; k32.ReadProcessMemory.restype = wt.BOOL
k32.TerminateProcess.argtypes = [wt.HANDLE, wt.UINT]; k32.TerminateProcess.restype = wt.BOOL
k32.CloseHandle.argtypes = [wt.HANDLE]; k32.CloseHandle.restype = wt.BOOL

def find_module(pid, name):
    snap = k32.CreateToolhelp32Snapshot(TH32CS_SNAPMODULE | TH32CS_SNAPMODULE32, pid)
    if snap == wt.HANDLE(-1).value or not snap: return None
    try:
        me = MODULEENTRY32W(); me.dwSize = ctypes.sizeof(me)
        ok = k32.Module32FirstW(snap, ctypes.byref(me))
        while ok:
            if me.szModule.lower() == name.lower(): return me.modBaseAddr, me.modBaseSize, me.szExePath
            ok = k32.Module32NextW(snap, ctypes.byref(me))
    finally: k32.CloseHandle(snap)
    return None

def read_mem(h, addr, size):
    buf = ctypes.create_string_buffer(size); got = ctypes.c_size_t(0)
    ok = k32.ReadProcessMemory(h, ctypes.c_void_p(addr), buf, size, ctypes.byref(got))
    if not ok: raise ctypes.WinError(ctypes.get_last_error())
    return buf.raw[:got.value]

p = subprocess.Popen([exe], cwd=os.path.dirname(exe))
try:
    base = None
    for i in range(50):
        time.sleep(0.2)
        if p.poll() is not None: raise RuntimeError(f'process exited {p.returncode}')
        info = find_module(p.pid, 'ImpedanceAnalyzer.exe')
        if info: base, msize, mpath = info; break
    print('pid', p.pid, 'base', hex(base), 'modsize', hex(msize), 'path', mpath)
    time.sleep(4)
    h = k32.OpenProcess(PROCESS_VM_READ | PROCESS_QUERY_INFORMATION, False, p.pid)
    if not h: raise ctypes.WinError(ctypes.get_last_error())
    # Read PE header from memory and sections
    hdr = read_mem(h, base, 0x400)
    pe_off = struct.unpack_from('<I', hdr, 0x3c)[0]
    nsec = struct.unpack_from('<H', hdr, pe_off+6)[0]; optsz = struct.unpack_from('<H', hdr, pe_off+20)[0]
    print('mem PE off', hex(pe_off), 'nsec', nsec)
    secs=[]; o=pe_off+24+optsz
    for i in range(nsec):
        name = hdr[o:o+8]; vsz, va, rsz, ro = struct.unpack_from('<IIII', hdr, o+8); secs.append((name, vsz, va, rsz, ro)); print('memsec', name, hex(vsz), hex(va), hex(rsz), hex(ro)); o += 40
    # target is first section VA 0x2000 size 0x3858c
    va, vsz = secs[0][2], secs[0][1]
    data = read_mem(h, base + va, vsz)
    k32.CloseHandle(h)
    print('read', len(data), 'bytes; first64', data[:64].hex())
    open(out_sec, 'wb').write(data)
    # method 533 RVA 0x20240
    m533 = 0x20240 - va
    print('method533 at dumped-section offset', hex(m533), 'first32', data[m533:m533+32].hex())
finally:
    try: p.terminate(); p.wait(timeout=5)
    except Exception:
        try: p.kill()
        except Exception: pass
# rebuild exe with dumped section
d = bytearray(open(orig, 'rb').read())
pe_off = struct.unpack_from('<I', d, 0x3c)[0]; nsec = struct.unpack_from('<H', d, pe_off+6)[0]; optsz = struct.unpack_from('<H', d, pe_off+20)[0]
o = pe_off+24+optsz; name = d[o:o+8]; vsz, va, rsz, ro = struct.unpack_from('<IIII', d, o+8)
print('file section0', name, hex(vsz), hex(va), hex(rsz), hex(ro))
assert len(data) <= rsz
d[ro:ro+len(data)] = data
open(out_exe, 'wb').write(d)
print('wrote', out_exe, 'and', out_sec)

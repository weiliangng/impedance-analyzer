# Reconstructed binary (`dist/`)

`ImpedanceAnalyzer.exe` here is the **reconstructed, unprotected rebuild** compiled from
`src/ImpedanceAnalyzer` (same file as
`src/ImpedanceAnalyzer/bin/Release/net48/ImpedanceAnalyzer.exe`, copied here so there is one
canonical release artifact).

- Size: 765,952 bytes
- SHA-256: `64551F1CB9DE09905B2FA7DC61E301B9586CC7029B1CB47E4408CDFC497481FD`
- Requires only .NET Framework 4.8 (BCL-only deployment; no bundled support DLLs)
- `ImpedanceAnalyzer.exe.config` is the generated config (same text as the original config)

Do **not** confuse this with the intermediate recovery binaries in `artifacts/`:

- `artifacts/ImpedanceAnalyzer.unpacked.exe` — memory dump of the protected original after the
  anti-tamper section was decrypted (still protected original code, 562,688 bytes)
- `artifacts/ImpedanceAnalyzer.clean.exe` — metadata-normalized dump of the original
  (still protected original content, 562,688 bytes; not the rebuilt source)
- `artifacts/ImpedanceAnalyzer.deobf.exe` — de4dot-deobfuscated original (769,536 bytes; not our
  rebuild)
- `original/.../ImpedanceAnalyzer.exe` — pristine protected original release binary
  (562,688 bytes, SHA-256 `a7406df9...`)

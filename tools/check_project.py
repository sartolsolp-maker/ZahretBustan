"""فحص ساكن: ملفات meta و GUID ومراجع المشاهد."""
import json, pathlib, re, sys
root = pathlib.Path(__file__).resolve().parent.parent
guids, errors = {}, []
for f in (root / "Assets").rglob("*"):
    if f.suffix == ".meta":
        continue
    meta = f.parent / (f.name + ".meta")
    if not meta.exists():
        continue  # تنشئه Unity
    g = re.search(r"guid: ([0-9a-f]{32})", meta.read_text()).group(1)
    if g in guids:
        errors.append("duplicate guid: %s" % f)
    guids[g] = f
for f in list((root / "Assets").rglob("*.cs")):
    if not f.with_name(f.name + ".meta").exists():
        errors.append("missing meta: %s" % f)
for f in list((root / "Assets").rglob("*.unity")) + list((root / "Assets").rglob("*.asset")):
    refs = re.findall(r"m_Script: \{fileID: 11500000, guid: (\w+)", f.read_text())
    if not refs or any(r not in guids for r in refs):
        errors.append("broken script reference: %s" % f)
for f in [root / "Packages/manifest.json", *root.rglob("*.asmdef")]:
    json.loads(f.read_text())
print("\n".join(errors) or "Project structure OK (%d assets with GUIDs)" % len(guids))
sys.exit(1 if errors else 0)

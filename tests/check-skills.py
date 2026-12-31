"""Validate the restored NuGet payload, including every local reference and compiled example."""
import json
import re
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

root, target, version = sys.argv[1:]
skills = Path(root) / "skills"
repo = Path(__file__).resolve().parents[1]
assets = json.loads(Path("obj/project.assets.json").read_text())
package = "Vela.Blazor/" + version
files = set(assets["libraries"][package]["files"])
resolved = assets["targets"][target][package]
expected = f"lib/{target}/Vela.Blazor.dll"
for kind in ("compile", "runtime"):
    if expected not in resolved[kind]:
        sys.exit(f"{kind} resolved a different framework than {expected}")
# FrameworkReference consumers may prune Blazor packages from the resolved graph.
spec = ET.parse(Path(root) / "vela.blazor.nuspec")
web = spec.find(f".//{{*}}group[@targetFramework='{target}']/{{*}}dependency[@id='Microsoft.AspNetCore.Components.Web']")
if web is None or not web.get("version", "").startswith(target.removeprefix("net") + "."):
    sys.exit(f"Unexpected Blazor dependency for {target}")

names = {"vela-" + name for name in ("blazor", "forms", "data", "navigation", "admin", "ai")}
if {entry.name for entry in skills.iterdir()} != names:
    sys.exit("Unexpected set of Vela skills")
examples = repo / "samples" / "Vela.Docs"
canonical = {p.name + ".txt": p for p in (examples / "Blocks").glob("*.razor")}
for css in ("blocks.css", "examples.css"):
    canonical[css + ".txt"] = examples / "wwwroot" / css

index = (skills / "vela-blazor/references/components.md").read_text()
listed = set(re.findall(r"\b[\w.-]+\.razor\.txt", index))
samples = {file for file in canonical if file.endswith(".razor.txt")}
if listed != samples:
    sys.exit(f"Example index mismatch: {listed ^ samples}")

for name in sorted(names):
    folder = skills / name
    doc = folder / "SKILL.md"
    if f"skills/{name}/SKILL.md" not in files:
        sys.exit(f"{name} missing from project.assets.json")
    body = doc.read_text()
    if not re.match(rf"\A---\nname: {name}\ndescription: \S[^\n]+\n---\n", body):
        sys.exit(f"Invalid name or description in {doc}")
    for md in folder.rglob("*.md"):
        for link in re.findall(r"\]\(([^)#\s]+)", md.read_text()):
            if link.startswith("https://"):
                continue
            path = (md.parent / link).resolve()
            if folder.resolve() not in path.parents or not path.is_file():
                sys.exit(f"Missing or out-of-scope link in {md}: {link}")
    refs = {p.name: p for p in (folder / "references").glob("*.txt")}
    if name == "vela-blazor":
        if refs.keys() != canonical.keys():
            sys.exit(f"Example set mismatch: {refs.keys() ^ canonical.keys()}")
    elif not refs or any(f"(references/{file})" not in body for file in refs):
        sys.exit(f"Missing or unlinked example in {name}")
    for file, path in refs.items():
        if file not in canonical or path.read_bytes() != canonical[file].read_bytes():
            sys.exit(f"Unrecognized or outdated example: {path}")
print(f"{target}: {len(names)} skills and {len(canonical)} example files verified")

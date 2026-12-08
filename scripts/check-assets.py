import base64
import hashlib
import json
import sys
from pathlib import Path
from urllib.parse import quote
from urllib.request import urlopen


def integrity(data):
    return "sha256-" + base64.b64encode(hashlib.sha256(data).digest()).decode()


base = sys.argv[1].rstrip("/") + "/"
manifest = json.loads(Path(sys.argv[2]).read_text())
assets = {
    entry["Route"]: next(p["Value"] for p in entry["EndpointProperties"] if p["Name"] == "integrity")
    for entry in manifest["Endpoints"] if not entry["Selectors"]
}

# Check source assets too: an omitted file would not appear in the publish manifest.
webroot = Path(__file__).resolve().parents[1] / "src/wwwroot"
for path in webroot.rglob("*"):
    if path.is_file() and assets.get(path.relative_to(webroot).as_posix()) != integrity(path.read_bytes()):
        sys.exit(f"Source asset missing or changed in publish: {path}")

with urlopen(base.rstrip("/"), timeout=10) as response:
    if response.url != base or integrity(response.read()) != assets["index.html"]:
        sys.exit(f"Game entry point did not resolve to {base}")

for route, expected in assets.items():
    with urlopen(base + quote(route), timeout=10) as response:
        if integrity(response.read()) != expected:
            sys.exit(f"Served bytes differ from publish manifest: {route}")

print(f"Verified {len(assets)} published asset routes at {base}")

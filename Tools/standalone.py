"""Pack a published .NET 8 web build into one offline HTML game."""
import argparse
from base64 import b64encode
import hashlib
import json
from pathlib import Path
import re


def encode(data):
    return b64encode(data).decode("ascii")


def replace_once(text, old, new):
    if text.count(old) != 1:
        raise ValueError("Unexpected Web build. Missing unique marker: " + old)
    return text.replace(old, new)


def bundle(wwwroot):
    framework = wwwroot / "_framework"
    loader = (framework / "dotnet.js").read_text()
    config = json.loads((framework / "blazor.boot.json").read_text())
    files = {}
    for group, hashes in config["resources"].items():
        if group == "hash":
            continue
        for name, digest in hashes.items():
            content = (framework / name).read_bytes()
            if "sha256-" + encode(hashlib.sha256(content).digest()) != digest:
                raise ValueError("Stale or corrupted .NET resource " + name)
            files[name] = encode(content)
    for pattern in ["sound/*.wav", "art/*.png", "art/*.ttf"]:
        for file in wwwroot.glob(pattern):
            files[file.name] = encode(file.read_bytes())

    # Inline the original loader as a module. Its import.meta.url must resolve
    # relative paths, which fails for a data: or blob: module on some browsers.
    symbol = re.search(r"\b(\w+) as dotnet\b", loader)
    if not symbol:
        raise ValueError("Expected the .NET 8 JavaScript loader")
    boot = """
const media = {
    wasm: "application/wasm", js: "text/javascript", png: "image/png", wav: "audio/wav", ttf: "font/ttf"
};
const files = JSON.parse(document.getElementById("files").textContent);
const urls = new Map();
function asset(name) {
    if (!urls.has(name)) {
        const type = media[name.split(".").pop()];
        const raw = atob(files[name]);
        const bytes = new Uint8Array(raw.length);
        for (let j = 0; j < raw.length; j++) bytes[j] = raw.charCodeAt(j);
        urls.set(name, URL.createObjectURL(new Blob([bytes], { type })));
        delete files[name];
    }
    return urls.get(name);
}
"""
    program = (wwwroot / "main.js").read_text()
    configure = ("const dotnet = " + symbol.group(1) + ".withConfig(" + json.dumps(config)
                 + ").withModuleConfig({locateFile:asset}).withResourceLoader((type, name) => asset(name));")
    program = replace_once(program, 'const { dotnet } = await import("./_framework/dotnet.js");', configure)
    program = replace_once(program, '"./art/" + name + ".png"', 'asset(name + ".png")')
    program = replace_once(program, '"./sound/" + name + ".wav"', 'asset(name + ".wav")')
    program = replace_once(program, 'location.protocol === "file:"', 'false')
    program = replace_once(program, '"url(./art/PatrickHand.ttf)"', '"url(" + asset("PatrickHand.ttf") + ")"')
    data = '<script type="application/json" id="files">' + json.dumps(files) + '</script>'
    code = loader + "\n{\n" + boot + program + "\n}"
    if "</script" in code.lower():
        raise ValueError("Cannot embed JavaScript with a script closing tag")
    module = '<script type="module">' + code + '</script>'
    html = (wwwroot / "index.html").read_text()
    notice = (wwwroot / "art/PatrickHand-OFL.txt").read_text()
    html = replace_once(html, "</head>", '<script type="text/plain" id="font-license">' + notice + '</script>\n</head>')
    licenses = [wwwroot / "licenses" / file for file in ("LICENSE.TXT", "THIRD-PARTY-NOTICES.TXT")]
    notices = "\n".join(path.read_text() for path in licenses)
    html = replace_once(html, "</head>", '<script type="text/plain" id="runtime-notices">' + notices + '</script>\n</head>')
    for name in ["Icon0.png", "Logo.png"]:
        html = replace_once(html, "./art/" + name, "data:image/png;base64," + files[name])
    return replace_once(html, '<script type="module" src="./main.js"></script>', data + module)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    parser.add_argument("--wwwroot", type=Path,
                        default=Path(__file__).resolve().parents[1] / "Web/bin/Release/net8.0/publish/wwwroot")
    args = parser.parse_args()
    args.output.write_text(bundle(args.wwwroot), encoding="utf-8")

"""Builds the single-file interactive guide (index.html) from content_<lang>.py + img/*.webp.

Usage: python build.py <img_dir> <out.html>
Languages present as content_xx.py are included; missing step texts fall back to Catalan.
"""
import base64, importlib.util, json, os, sys

HERE = os.path.dirname(os.path.abspath(__file__))
LANGS = ["ca", "es", "en", "fr", "ru"]


def load(lang):
    path = os.path.join(HERE, f"content_{lang}.py")
    if not os.path.exists(path):
        return None
    spec = importlib.util.spec_from_file_location(f"content_{lang}", path)
    mod = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(mod)
    return mod


def main(img_dir, out):
    base = load("ca")
    data = {}
    for lang in LANGS:
        mod = load(lang)
        if mod is None:
            continue
        data[lang] = {"ui": mod.UI, "sections": mod.SECTIONS}

    used = set()
    for s in base.SECTIONS:
        for st in s["steps"]:
            if st.get("img"):
                used.add(st["img"])
    images = {}
    for name in sorted(used):
        f = os.path.join(img_dir, name + ".webp")
        if not os.path.exists(f):
            print("MISSING image", name)
            continue
        images[name] = "data:image/webp;base64," + base64.b64encode(open(f, "rb").read()).decode()

    html = open(os.path.join(HERE, "template.html"), encoding="utf-8").read()
    html = html.replace("/*__DATA__*/", "const DATA=" + json.dumps(data, ensure_ascii=False) + ";")
    html = html.replace("/*__IMAGES__*/", "const IMAGES=" + json.dumps(images) + ";")
    open(out, "w", encoding="utf-8").write(html)
    print("wrote", out, f"{os.path.getsize(out)/1e6:.1f} MB", "langs:", list(data), "images:", len(images))


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])

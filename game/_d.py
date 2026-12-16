import json, struct, glob, os
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), "web", "gorsel", "render"))
m = json.load(open("manifest.json"))


def dim(f):
    d = open(f, "rb").read(40)
    t = d[12:16]
    if t == b"VP8X":
        return (int.from_bytes(d[24:27], "little") + 1, int.from_bytes(d[27:30], "little") + 1)
    if t == b"VP8L":
        b = struct.unpack("<I", d[21:25])[0]
        return ((b & 0x3FFF) + 1, ((b >> 14) & 0x3FFF) + 1)
    return struct.unpack("<HH", d[26:30])


for f in ["agil-duglumu-s1@1x.webp", "agil-duglumu-s1@2x.webp", "agil-duglumu-s1-64.webp", "ev-yamali-s3@1x.webp", "ev-yamali-s3@2x.webp", "depo-yamali-s2@1x.webp", "depo-yamali-s2@2x.webp"] + sorted(glob.glob("isci*@*")) + sorted(glob.glob("zemin*")):
    print(f, dim(f))
print([k for k in m if not k.endswith(("s1", "s2", "s3"))])
for k in m:
    if k.startswith(("isci", "zemin", "ev-yamali", "depo-yamali", "tarla-yamali")):
        print(k, m[k].get("boyut_1x"), m[k].get("boyut_3x"), m[k].get("taban_px"))

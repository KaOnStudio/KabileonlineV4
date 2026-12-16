# KAON, özgün betik (KAON-0036, düzeltme A1-A3). Köy ekranı varlıkları: gövdeye sıkı kırpılmış bina render'ları
# (192 ve 384 px genişlik), opak köy zemini (geniş ve dar), ev-depo-ambar gri karşılaştırma, doğrulama.
# Ortak kod kaon_render.py'den gelir; burada yalnızca kırpma, yerleşim ve çıktı var.
# Kullanım (hepsi: blender.exe --background --factory-startup --python-exit-code 1 --python kaon_koy.py -- --root <kaon klasörü> ...):
#   --samples 64 --bina [--tur ev depo] [--halk duglumu] [--k 1 2 3]      bina/<tur>-<halk>-s<k>-192|384.webp + manifest "bina"
#   --samples 64 --zemin genis dar                                        zemin/koy-genis.webp, koy-dar.webp (opak)
#   --gri                                                                 game/art/tmp/ev-depo-ambar-gri.png
#   --dogrula                                                             boyut, alfa ve manifest denetimi (yazdırır)
import sys, os, math, random, json, time
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
import bpy
import kaon_render as K

HALKLAR = ('duglumu', 'yamali')
TURLER = ('ev', 'depo', 'ambar', 'ocak', 'tarla', 'orman', 'agil', 'demirhane', 'sarachane')
OUT_BINA = os.path.join(K.OUT, 'bina')
OUT_ZEMIN = os.path.join(K.OUT, 'zemin')
os.makedirs(OUT_BINA, exist_ok=True)
os.makedirs(OUT_ZEMIN, exist_ok=True)
LIM = {384: 80000, 192: 30000}      # bayt hedefi (kalite düşürülerek)

def arg(key, default=None, n=0):
    a = sys.argv[sys.argv.index('--') + 1:]
    if '--' + key not in a:
        return default
    i = a.index('--' + key) + 1
    out = []
    while i < len(a) and not a[i].startswith('--'):
        out.append(a[i]); i += 1
    return out if n == 0 else (out[0] if out else default)

def has(key):
    return '--' + key in sys.argv[sys.argv.index('--') + 1:]

def encode(sc, a, path, limit, alpha=True):
    q = 86
    while True:
        size = K.save_arr(sc, a, path, 'WEBP', q, alpha=alpha)
        if size <= limit or q <= 46:
            return size, q
        q -= 4

# ----------------------------------------------------------------- A1: bina
def kenar_sonumle(a):
    """Kırpılan kenarda gölgenin sert kesilmesini önle (yalnız yarı saydam piksel)."""
    h, w, _ = a.shape
    xs = np.minimum(np.arange(w), w - 1 - np.arange(w)) / (0.05 * w)
    ys = np.arange(h) / (0.05 * h)                      # satır 0 görüntünün altıdır
    f = np.clip(np.minimum(xs[None, :], ys[:, None]), 0, 1)
    al = a[..., 3]
    a[..., 3] = np.where(al < 0.9, al * f, al)
    return a

def bina_render(tur, halk, level):
    W1, H1 = 1152, 1440                  # geçiş 1 kadrajı: eski 768x960 kadrajın 1,5 katı (geniş binalar taşmaz)
    ORT1 = K.ORTHO * 1.5
    sc, co = K.setup(K.OPT['samples'], (W1, H1))
    M = K.make_mats(halk)
    K.shadow_catcher(M)
    K.build_any(M, halk, level, tur)
    K.aim(co, ORT1, (0, 0, (K.TABAN_Y3 - 480) / (math.sin(math.radians(60)) * 768 / K.ORTHO)))
    tx1, ty1 = K.taban_px(sc, co, (W1, H1))
    # geçiş 1: düşük örnekle kadrajı bul
    sc.cycles.samples = 4
    png = os.path.join(K.TMP, 'koy-kadraj.png')
    K.render_png(sc, png)
    al = K.load_arr(png)[::-1, :, 3]                    # üstten alta
    ys, xs = np.nonzero(al > 0.9)
    oy0, oy1, ox0, ox1 = ys.min(), ys.max(), xs.min(), xs.max()
    ys, xs = np.nonzero(al > 0.15)
    sy0, sy1, sx0, sx1 = ys.min(), ys.max(), xs.min(), xs.max()
    if oy0 < 3 or ox0 < 3 or ox1 > W1 - 4 or oy1 > H1 - 4:
        print('UYARI kadraj kenara değiyor', tur, halk, level, (ox0, oy0, ox1, oy1))
    ow, oh = ox1 - ox0 + 1, oy1 - oy0 + 1
    x0 = max(sx0, ox0 - int(0.07 * ow)); x1 = min(sx1, ox1 + int(0.07 * ow)) + 1
    y0 = max(0, min(sy0, oy0) - 4); y1 = min(sy1, oy1 + int(0.06 * oh)) + 1
    cw, ch = x1 - x0, y1 - y0
    s = 768.0 / cw
    H2 = int(math.ceil(ch * s / 4.0) * 4)
    cx, cy = (x0 + x1) / 2.0, (y0 + y1) / 2.0
    # geçiş 2: kırpılmış kadrajı 768 px genişlikte tam örnekle
    co.data.ortho_scale = ORT1 * cw / W1
    co.data.shift_x = (cx - W1 / 2.0) / cw
    co.data.shift_y = -(cy - H1 / 2.0) / cw
    sc.render.resolution_x, sc.render.resolution_y = 768, H2
    sc.cycles.samples = K.OPT['samples']
    secs = K.render_png(sc, png)
    a = K.cool_shadow(K.load_arr(png))
    a = kenar_sonumle(a)
    tab = ((tx1 - cx) * s + 384.0, (ty1 - cy) * s + H2 / 2.0)    # 768 px genişlikte taban noktası
    oz = a[::-1, :, 3] > 0.9
    cols = np.nonzero(oz.any(axis=0))[0]
    oran = (cols.max() - cols.min() + 1) / 768.0
    key = '%s-%s-s%d' % (tur, halk, level)
    sizes = {}
    for en, f in ((384, 2), (192, 4)):
        sizes[en], _ = encode(sc, K.down(a, f), os.path.join(OUT_BINA, '%s-%d.webp' % (key, en)), LIM[en])
    info = {'en': 192, 'boy': H2 // 4, 'taban': int(round(tab[1] / 4.0))}
    olc = {'boy_384': H2 // 2, 'taban_384': int(round(tab[1] / 2.0)), 'opak_oran': round(float(oran), 3),
           'bayt_192': sizes[192], 'bayt_384': sizes[384], 'render_suresi_sn': round(secs, 1), 'ornek': K.OPT['samples'],
           'betik': 'game/art/blender/kaon_koy.py', 'tarih': time.strftime('%Y-%m-%d')}
    yaz_manifest('bina', key, info, olc)
    print('BINA OK', key, info, olc)

def yaz_manifest(kok, key, info, olcum=None):
    p = os.path.join(K.OUT, 'manifest.json')
    with open(p, 'r', encoding='utf-8') as f:
        d = json.load(f)
    d.setdefault(kok, {})[key] = info
    if olcum is not None:
        d.setdefault(kok + '_olcum', {})[key] = olcum
    with open(p, 'w', encoding='utf-8') as f:
        json.dump(d, f, ensure_ascii=False, indent=1, sort_keys=True)

# ----------------------------------------------------------------- A2: zemin
# u: ekran sağı, v: derinlik (ekranda yarım boy). acik: bina kümesine açık kalan eşkenar dörtgen (yarı eksenler).
ZEMIN = {
    'genis': dict(res=(2732, 1208), ortho=66.0, acik=(25.0, 26.0), agac=46, tutam=900, kaya=16),
    'dar': dict(res=(1170, 1260), ortho=33.0, acik=(15.0, 26.0), agac=34, tutam=520, kaya=12),
}

def zemin_render(kd):
    f = ZEMIN[kd]
    W, H = f['res']
    uh, vh = f['ortho'] / 2.0, f['ortho'] * H / W          # derinlik yarı aralığı (yükseklik 0,5 ile kısalır)
    au, av = f['acik']
    rng = random.Random(23 if kd == 'genis' else 29)
    sc, co = K.setup(K.OPT['samples'], f['res'])
    sc.render.film_transparent = False
    M = K.make_mats('duglumu')
    K.A('zemin', K.bm_box(400, 400, 0.2), K.cim_mat(), (0, 0, -0.1))
    # yol: bina kümesinin içinden ekranı boydan boya geçer
    if kd == 'genis':
        uv = [(u, 0.28 * u + 2.5 * math.sin(0.16 * u)) for u in np.arange(-uh - 6, uh + 6.1, 5.0)]
    else:
        uv = [(0.3 * v + 1.8 * math.sin(0.14 * v), v) for v in np.arange(-vh - 6, vh + 6.1, 5.0)]
    dense = []
    for (u0, v0), (u1, v1) in zip(uv, uv[1:]):
        for t in np.arange(0, 1, 0.1):
            dense.append((u0 + (u1 - u0) * t, v0 + (v1 - v0) * t))
    def yol_uzak(u, v):
        return min(math.hypot(u - a, v - b) for a, b in dense)
    K.yol(M, [K.uv2xy(u, v) for u, v in uv], rng, w=2.0)
    def acik(u, v):
        return abs(u) / au + abs(v) / av < 1.0
    # ağaçlar: kenar kuşağında, açık alana ve yola girmez
    placed = []
    tries = 0
    while len(placed) < f['agac'] and tries < 6000:
        tries += 1
        u, v = rng.uniform(-uh - 2, uh + 2), rng.uniform(-vh - 2, vh + 2)
        if acik(u, v) or yol_uzak(u, v) < 2.6 or any(math.hypot(u - a, v - b) < 2.3 for a, b in placed):
            continue
        placed.append((u, v))
        x, y = K.uv2xy(u, v)
        K.tree(M, 'duglumu' if rng.random() < 0.65 else 'yamali', (x, y, 0), rng.uniform(1.25, 1.75), rng.uniform(0, 6))
    # taşlar: ağaç diplerinde ve kenar boyunca
    n = 0
    while n < f['kaya'] and tries < 12000:
        tries += 1
        u, v = rng.uniform(-uh, uh), rng.uniform(-vh, vh)
        if abs(u) / (au * 0.95) + abs(v) / (av * 0.95) < 1.0 or yol_uzak(u, v) < 2.0:
            continue
        x, y = K.uv2xy(u, v)
        K.kaya(M, x, y, rng.uniform(0.6, 1.3), rng.uniform(0, 6))
        n += 1
    for (u, v) in ((-uh * 0.82, -vh * 0.55), (uh * 0.78, vh * 0.5)):
        if yol_uzak(u, v) > 3.0:
            x, y = K.uv2xy(u, v)
            K.log_pile(M, (x, y, 0), rng.uniform(0, 3))
    # çim tutamı ve çiçek: açık alanda seyrek
    def ok(x, y):
        u, v = (x + y) / math.sqrt(2), (y - x) / math.sqrt(2)
        if abs(u) > uh + 3 or abs(v) > vh + 3 or yol_uzak(u, v) < 1.2:
            return None
        if acik(u, v):
            return False if rng.random() < 0.35 else None
        return True
    def sampler():
        return K.uv2xy(rng.uniform(-uh - 3, uh + 3), rng.uniform(-vh - 3, vh + 3))
    K.tutamlar(M, rng, f['tutam'], sampler, ok)
    K.aim(co, f['ortho'], (0, 0, 0))
    png = os.path.join(K.TMP, 'koy-%s.png' % kd)
    secs = K.render_png(sc, png)
    a = K.load_arr(png)
    a[..., 3] = 1.0
    size, q = encode(sc, a, os.path.join(OUT_ZEMIN, 'koy-%s.webp' % kd), 420000, alpha=False)
    yaz_manifest('zemin', 'koy-' + kd, {'en': W, 'boy': H}, {
        'dosya_bayt': size, 'webp_kalite': q, 'render_suresi_sn': round(secs, 1), 'ornek': K.OPT['samples'],
        'ortho_birim': f['ortho'], 'betik': 'game/art/blender/kaon_koy.py', 'tarih': time.strftime('%Y-%m-%d')})
    print('ZEMIN OK', kd, 'sn=%.1f' % secs, 'bayt', size, 'q', q)

# ----------------------------------------------------------------- A3: gri karşılaştırma
def gri_levha():
    sc, _ = K.setup(8, (64, 64))
    bg = np.array([0.80, 0.78, 0.66], dtype=np.float32)
    rows = []
    for halk in HALKLAR:
        tiles = [K.load_arr(os.path.join(OUT_BINA, '%s-%s-s2-384.webp' % (t, halk))) for t in ('ev', 'depo', 'ambar')]
        hh = max(t.shape[0] for t in tiles)
        cells = []
        for t in tiles:
            cv = np.ones((hh, 400, 4), dtype=np.float32)
            cv[..., :3] = bg
            h = t.shape[0]
            al = t[..., 3:4]
            cv[hh - h:, 8:392, :3] = t[..., :3] * al + bg * (1 - al)
            cells.append(cv)
        rows.append(np.concatenate(cells, axis=1))
    wmax = max(r.shape[1] for r in rows)
    img = np.concatenate(rows, axis=0)
    path = os.path.join(K.TMP, 'ev-depo-ambar-gri.png')
    K.save_arr(sc, K.gray(img), path, 'PNG')
    print('GRI OK', path, img.shape[1], img.shape[0])

# ----------------------------------------------------------------- doğrulama
def dogrula():
    p = os.path.join(K.OUT, 'manifest.json')
    with open(p, 'r', encoding='utf-8') as f:
        man = json.load(f)
    eksik, hata, n_ok = [], [], 0
    for tur in TURLER:
        for halk in HALKLAR:
            for k in (1, 2, 3):
                key = '%s-%s-s%d' % (tur, halk, k)
                d = {}
                for en in (192, 384):
                    path = os.path.join(OUT_BINA, '%s-%d.webp' % (key, en))
                    if not os.path.exists(path):
                        eksik.append('%s-%d' % (key, en)); continue
                    img = bpy.data.images.load(path)
                    w, h = img.size
                    d[en] = (w, h)
                    if w != en:
                        hata.append('%s-%d genişlik %d' % (key, en, w))
                    if en == 192:
                        a = K.load_arr(path)
                        cols = np.nonzero((a[..., 3] > 0.9).any(axis=0))[0]
                        oran = (cols.max() - cols.min() + 1) / 192.0
                        if oran < 0.8:
                            hata.append('%s opak oran %.2f' % (key, oran))
                        m = man.get('bina', {}).get(key)
                        if not m or m['boy'] != h or m['en'] != 192 or not (0 < m['taban'] <= h):
                            hata.append('%s manifest %s boy %d' % (key, m, h))
                    bpy.data.images.remove(img)
                if len(d) == 2:
                    n_ok += 1
    for ad, (W, H) in (('koy-genis', (2732, 1208)), ('koy-dar', (1170, 1260))):
        path = os.path.join(OUT_ZEMIN, ad + '.webp')
        if not os.path.exists(path):
            eksik.append(ad); continue
        img = bpy.data.images.load(path)
        with open(path, 'rb') as f:
            kafa = f.read(32)
        # VP8X kapsayıcısında alfa bayrağı bayt 20'nin 0x10 bitidir; kapsayıcı tek başına alfa demek değil.
        alfa = kafa[12:16] == b'VP8L' or (kafa[12:16] == b'VP8X' and bool(kafa[20] & 0x10))
        print('ZEMIN', ad, tuple(img.size), 'bayt', os.path.getsize(path), 'RIFF/%s' % kafa[12:16], 'alfa_var=%s' % alfa)
        if tuple(img.size) != (W, H) or alfa:
            hata.append('%s boyut/alfa' % ad)
    print('DOGRULA bina tam çift: %d/54, eksik: %s, hata: %s' % (n_ok, eksik, hata))

def main():
    if has('bina'):
        for halk in (arg('halk') or HALKLAR):
            for tur in (arg('tur') or TURLER):
                for k in (arg('k') or ('1', '2', '3')):
                    bina_render(tur, halk, int(k))
    for kd in (arg('zemin') or []):
        zemin_render(kd)
    if has('gri'):
        gri_levha()
    if has('dogrula'):
        dogrula()

main()

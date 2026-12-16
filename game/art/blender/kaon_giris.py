# KAON, özgün betik (KAON-0036). Giriş ekranı köy sahnesi: tek halk (Düğümlü), güneşli, işçili.
# Ortak kod kaon_render.py'den gelir (malzeme, parça, bina, ışık, kamera); burada yalnızca yerleşim ve çıktı var.
# Kullanım:
#   blender.exe --background --factory-startup --python-exit-code 1 --python kaon_giris.py -- \
#       --root <kaon klasörü> --samples 64 --kadraj genis dar [--olcek 0.25  (yalnız deneme: küçük PNG, WebP yazmaz)]
# Çıktı: game/web/gorsel/render/giris/giris-genis.webp (2732x1536), giris-dar.webp (780x1100).
import sys, os, math, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
import bpy
import kaon_render as K          # modül düzeyi: yalnızca probe çalışır, iş verilmedi

HALK = 'duglumu'
SQ2 = math.sqrt(2)
S = 9.0                          # yuva aralığı (birim); kaide ve ek parçalar buna göre sığar
RNG = random.Random(11)

def arg(key, default=None, n=1):
    a = sys.argv[sys.argv.index('--') + 1:]
    if '--' + key not in a:
        return default
    i = a.index('--' + key) + 1
    out = []
    while i < len(a) and not a[i].startswith('--'):
        out.append(a[i]); i += 1
    return out if n == 0 else (out[0] if out else default)

OLCEK = float(arg('olcek', '1'))
KADRAJ = arg('kadraj', None, 0) or ['genis', 'dar']
FRAMES = {   # res, ortho (birim), kadraj merkezi (u sağ, v uzak; ekran ekseni), yalnız sakin alan maskesi
    'genis': dict(res=(2732, 1536), ortho=50.0, uc=2.0, vc=0.5),
    'dar': dict(res=(780, 1100), ortho=30.0, uc=15.5, vc=14.8),
}
OUT = os.path.join(K.OUT, 'giris')
os.makedirs(OUT, exist_ok=True)

# ----------------------------------------------------------------- yerleşim yardımcıları
def roots():
    return {o.name for o in bpy.data.objects}

def shift_new(before, d):
    for o in bpy.data.objects:
        if o.name not in before and o.parent is None:
            o.location = (o.location.x + d[0], o.location.y + d[1], o.location.z + d[2])

def place(fn, x, y):
    b = roots()
    fn()
    shift_new(b, (x, y, 0.0))

def slot(i, j):
    return S * i, S * j

def demirhane(M):
    b = roots()
    K.build_demirhane(M, HALK, 2)
    shift_new(b, (1.0, -1.0, K.KZ))     # kaon_render.py'deki recenter ile aynı kaydırma
    K.kaide(M, 7.4, 7.0, (1.8, -0.8))

def yol(M):
    # x = 4.5 boyunca hafif dalgalı toprak yol; kapıya ve sol alt köşeye uzanır
    for k, y in enumerate(np.arange(-22.0, 25.0, 1.9)):
        x = 4.5 + 0.35 * math.sin(k * 0.8)
        K.A('yol', K.bm_rrect(1.6 + 0.25 * math.sin(k * 1.7), 2.6, 0.04, 0.3), M['dirt'], (x, y, 0.015 + 0.002 * k),
            (0, 0, 0.12 * math.sin(k * 0.8)), bevel=0.01)
    for k in range(34):
        y = RNG.uniform(-21, 24); x = 4.5 + RNG.uniform(-0.75, 0.75)
        s = RNG.uniform(0.05, 0.1)
        K.A('çakıl', K.bm_sphere(s * 1.4, s, s * 0.6, u=8, v=6), M['stone'], (x, y, 0.04), (0, 0, RNG.uniform(0, 3)), smooth=True)

def kaya(M, x, y, s, rot=0.0):
    K.A('kaya', K.bm_sphere(s * 1.1, s * 0.95, s * 0.75, u=18, v=12), M['stone'], (x, y, s * 0.4), (0, 0, rot), smooth=True)

def meadow(M):
    """Çayır: iki ton yama, tutam ve çiçek. Sol yarı seyrek (sakin alan), köy çevresi dolu."""
    pa = K.proc('çayır_a', K.hexc('#729158'), 'plain', 0.45, var=0.10, rough=0.95, bump=0.0)
    pb = K.proc('çayır_b', K.hexc('#67864d'), 'plain', 0.45, var=0.10, rough=0.95, bump=0.0)
    for i in range(40):
        x, y = RNG.uniform(-30, 42), RNG.uniform(-30, 42)
        r = RNG.uniform(1.2, 3.2)
        if (x + y) / SQ2 < 6.0:        # sol yarı: yama yok, sakin zemin
            continue
        K.A('yama', K.bm_sphere(r * 1.3, r, 0.07, u=16, v=6), pa if i % 2 else pb, (x, y, 0.0), (0, 0, RNG.uniform(0, 3)), smooth=True)
    busy = [slot(i, j) for i, j in USED]
    def free(x, y):
        if abs(x - 4.5) < 1.5:
            return False
        return all(abs(x - bx) > 4.3 or abs(y - by) > 4.3 for bx, by in busy)
    n = 0
    while n < 420:
        x, y = RNG.uniform(-28, 44), RNG.uniform(-28, 44)
        u, v = (x + y) / SQ2, (y - x) / SQ2
        if u < -23 or u > 31 or abs(v) > 20 or not free(x, y):
            continue
        if u < 4.0 and RNG.random() > 0.22:      # sol yarı sakin
            continue
        h = RNG.uniform(0.22, 0.42)
        K.A('tutam', K.bm_cyl(0.07, h, 5, r2=0.0), M['leaf'], (x, y, h / 2), (RNG.uniform(-.25, .25), RNG.uniform(-.25, .25), 0), smooth=True)
        if RNG.random() < 0.18 and u > 4.0:
            c = (M['vurgu'], M['blush'], M['white'])[RNG.randrange(3)]
            K.A('çiçek', K.bm_sphere(0.07, 0.07, 0.06, u=8, v=6), c, (x + 0.12, y, h + 0.04), smooth=True)
        n += 1

# yuvalar: (i, j) -> x = 9i, y = 9j. Yüksek yapılar iç yuvalarda, düz alanlar kenarda.
USED = [(0, 0), (1, 0), (0, 1), (1, 1), (2, 1), (1, 2), (2, 0), (0, 2), (2, 2)]
BINALAR = {
    'demirhane': (1, 1), 'depo': (1, 0), 'ev': (0, 1), 'ambar': (2, 1), 'sarachane': (1, 2),
}

def kur():
    sc, co = K.setup(K.OPT['samples'], (64, 64))
    M = K.make_mats(HALK)
    gm = K.proc('çayır', K.hexc('#6d8a4e'), 'plain', 3.0, var=0.2, rough=0.95, bump=0.55)
    K.A('zemin', K.bm_box(170, 170, 0.2), gm, (0, 0, -0.1))
    yol(M)
    X = slot
    place(lambda: demirhane(M), X(1, 1)[0] - 1.8, X(1, 1)[1] + 0.8)
    place(lambda: K.build_bina(M, HALK, 2, 'depo'), *X(1, 0))
    place(lambda: K.build_bina(M, HALK, 2, 'ev'), *X(0, 1))
    place(lambda: K.build_bina(M, HALK, 3, 'ambar'), *X(2, 1))
    place(lambda: K.build_bina(M, HALK, 2, 'sarachane'), *X(1, 2))
    place(lambda: K.build_tarla(M, HALK, 3), *X(2, 0))
    place(lambda: K.build_agil(M, HALK, 2), *X(0, 0))
    place(lambda: K.build_ocak(M, HALK, 2), *X(0, 2))
    place(lambda: K.build_orman(M, HALK, 2), *X(2, 2))
    # işçiler (demirhanedeki işçi sayılmaz): yolda, ambar, tarla, ağıl yanında
    for (x, y, rz) in ((4.5, -6.5, 0.9), (22.4, 5.5, 0.2), (13.4, 2.4, -0.4), (13.6, 13.6, 0.8),
                       (17.4, 4.5, 1.2), (2.3, -4.6, 0.5)):
        K.worker(M, HALK, (x, y, 0.02), rz)
    # ortam parçaları
    K.log_pile(M, (13.5, -4.7, 0), 0.4)
    K.barrel(M, (5.9, -3.2, 0))
    K.crate(M, (3.3, -10.2, 0), 0.62, 0.3)
    K.crate(M, (3.7, -10.9, 0), 0.5, 0.9)
    K.sack(M, (5.8, 6.6, 0), 0.4, 1.1)
    for (x, y, s, r) in ((-6.5, 4.0, 0.9, 0.3), (7.0, -10.5, 0.7, 1.0), (21.0, -3.6, 0.8, 2.0), (-2.5, 13.5, 0.6, 0.4)):
        kaya(M, x, y, s, r)
    for i, (x, y, s) in enumerate(((19, 24, 1.2), (12, 24.5, 1.1), (25, 16, 1.15), (-5, 22, 1.15), (6, 13.5, 0.95), (23.8, 2.4, 1.05),
                                   (14, 31, 1.2), (24.5, 23.5, 1.25), (31, 9, 1.1))):
        K.tree(M, HALK, (x, y, 0), s, 0.7 * i)
    meadow(M)
    return sc, co, M

# ----------------------------------------------------------------- sakin alan (yazı için)
def box_blur(a, r):
    out = a.copy()
    for ax in (0, 1):
        c = np.cumsum(np.pad(out, [(r + 1, r) if k == ax else (0, 0) for k in range(3)], mode='edge'), axis=ax)
        n = out.shape[ax]
        hi = np.take(c, np.arange(2 * r + 1, 2 * r + 1 + n), axis=ax)
        lo = np.take(c, np.arange(0, n), axis=ax)
        out = (hi - lo) / (2 * r + 1)
    return out

def smooth(t):
    t = np.clip(t, 0, 1)
    return t * t * (3 - 2 * t)

def sakinlas(a, kadraj):
    """Yazı alanında dokuyu bulanıklaştırıp renge doğru sadeleştir (satır 0 görüntünün altıdır)."""
    h, w, _ = a.shape
    rgb = a[..., :3].astype(np.float32)
    bl = box_blur(box_blur(rgb, max(6, w // 110)), max(6, w // 110))
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    if kadraj == 'genis':
        m = smooth((0.50 - xx / w) / 0.22)                    # sol yarı: x 0.28'e kadar tam, 0.50'de sıfır
        m = np.maximum(m, 0.0)
    else:
        top = 1.0 - yy / h                                    # üstten uzaklık
        m = smooth((0.43 - top) / 0.12)
    m = (0.80 * m)[..., None]
    a = a.copy()
    a[..., :3] = rgb * (1 - m) + bl * m
    return a

# ----------------------------------------------------------------- çıktı
def encode(sc, a, name):
    path = os.path.join(OUT, name + '.webp')
    q = 84
    while True:
        size = K.save_arr(sc, a, path, 'WEBP', q)
        if size <= 440000 or q <= 40:
            return size, q
        q -= 4

def main():
    sc, co, M = kur()
    ground = [
        ('demirhane', 2), ('depo', 2), ('ev', 2), ('ambar', 3), ('sarachane', 2)]
    for kd in KADRAJ:
        f = FRAMES[kd]
        res = (max(64, int(f['res'][0] * OLCEK)), max(64, int(f['res'][1] * OLCEK)))
        sc.render.resolution_x, sc.render.resolution_y = res
        u, v = f['uc'], f['vc']
        K.aim(co, f['ortho'], ((u - v) / SQ2, (u + v) / SQ2, 0.0))
        png = os.path.join(K.TMP, 'giris-%s.png' % kd)
        secs = K.render_png(sc, png)
        a = K.load_arr(png)
        a[..., 3] = 1.0
        a = sakinlas(a, kd)
        K.save_arr(sc, a, os.path.join(K.TMP, 'giris-%s-son.png' % kd), 'PNG')
        if OLCEK >= 1.0:
            size, q = encode(sc, a, 'giris-' + kd)
            K.update_manifest('giris-' + kd, {
                'halk': HALK, 'binalar': ['%s-s%d' % b for b in ground],
                'ek_alanlar': ['tarla-s3', 'agil-s2', 'ocak-s2', 'orman-s2'],
                'isci_sayisi': 7, 'blender': bpy.app.version_string, 'motor': 'CYCLES', 'cihaz': 'CPU',
                'ornek': K.OPT['samples'], 'gurultu_giderici': 'OPENIMAGEDENOISE', 'tohum': K.SEED,
                'betik': 'game/art/blender/kaon_giris.py', 'render_suresi_sn': round(secs, 1),
                'boyut': list(f['res']), 'dosya_bayt': size, 'webp_kalite': q,
                'sakin_alan': 'sol yarı' if kd == 'genis' else 'üst %40',
            })
            print('GIRIS OK', kd, 'sn=%.1f' % secs, 'bayt', size, 'q', q)
        else:
            print('GIRIS DENEME', kd, 'sn=%.1f' % secs, res)

main()

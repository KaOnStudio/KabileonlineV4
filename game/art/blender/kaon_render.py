# KAON, özgün betik (KAON-0027, kalem 8). Blender (Cycles CPU) izometrik render şablonu,
# parça ve prosedürel malzeme kütüphanesi, Demirhane + işçi + ortam parçaları.
# Kullanım:
#   blender.exe --background --factory-startup --python-exit-code 1 --python kaon_render.py -- \
#       --root <kaon klasörü> --samples 64 --jobs bina:duglumu:1 isci:yamali ortam:odun
#   ... -- --root <kaon klasörü> --sheet demirhane-duglumu-s1 ...   (kontrol levhası, yalnız tmp)
# Ağ yok, dışarıdan doku/model yok. Geçici dizin: game/art/tmp (C: kullanılmaz).
import bpy, bmesh, sys, os, math, json, time
import numpy as np
from mathutils import Vector

# ----------------------------------------------------------------- argümanlar
def parse():
    a = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
    o = {'root': None, 'samples': 64, 'jobs': [], 'sheet': [], 'ortho': None}
    key = None
    for t in a:
        if t.startswith('--'):
            key = t[2:]
            continue
        if key in ('jobs', 'sheet'):
            o[key].append(t)
        elif key == 'samples':
            o['samples'] = int(t)
        elif key == 'ortho':
            o['ortho'] = float(t)
        elif key == 'root':
            o['root'] = t
    return o

OPT = parse()
ROOT = OPT['root']
TMP = os.path.join(ROOT, 'game', 'art', 'tmp')
OUT = os.path.join(ROOT, 'game', 'web', 'gorsel', 'render')
os.makedirs(TMP, exist_ok=True)
os.makedirs(OUT, exist_ok=True)
bpy.context.preferences.filepaths.temporary_directory = TMP

SCRIPT_NAME = 'game/art/blender/kaon_render.py'
DOOR_H, DOOR_W = 2.0, 1.1          # kapı yüksekliği her binada aynı birim
SEED = 7
RIGHT_DARK = 0.16                  # sağ yüz albedo koyulaştırma oranı
KZ = 0.18                          # kaide üst yüzü
ORTHO = 768 / (480 / (6 * math.sqrt(2)))   # 3x: bir hücre (6 birim) tam 480 px genişlik
CELL = 6.0
TABAN_Y3 = 798                     # tüm binalarda taban noktasının 3x görüntüdeki satırı

HALK = {
    'duglumu': dict(ad='Düğümlü', ana='#2f5d62', acik='#cfe3e0', cati='#1d4347', vurgu='#e3b341'),
    'yamali': dict(ad='Yamalı', ana='#8a3b12', acik='#f1d3b0', cati='#6b2a0c', vurgu='#e8a04a'),
}

# ----------------------------------------------------------------- renk ve malzeme
def hexc(h, k=1.0):
    h = h.lstrip('#')
    v = [int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    f = lambda c: (c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4) * k
    return (f(v[0]), f(v[1]), f(v[2]), 1.0)

def _mix(N, blend='MIX', fac=1.0):
    n = N.new('ShaderNodeMix')
    n.data_type = 'RGBA'
    n.blend_type = blend
    n.inputs[0].default_value = fac
    return n

def proc(name, base, kind='plain', scale=3.0, stretch=(1, 1, 1), var=0.2, rough=0.85,
         bump=0.3, metal=0.0, edge=0.08, emit=None, emit_s=0.0, ring=None):
    """Prosedürel malzeme. kind: cells (taş, kiremit, tuğla), plain (sıva, boya, metal),
    wood (damarlı ahşap), rings (kütük kesiti)."""
    m = bpy.data.materials.new(name)
    try:
        m.use_nodes = True
    except Exception:
        pass
    nt = m.node_tree
    N = nt.nodes
    L = nt.links.new
    N.clear()
    out = N.new('ShaderNodeOutputMaterial')
    bs = N.new('ShaderNodeBsdfPrincipled')
    L(bs.outputs['BSDF'], out.inputs['Surface'])
    tc = N.new('ShaderNodeTexCoord')
    mp = N.new('ShaderNodeMapping')
    mp.inputs['Scale'].default_value = stretch
    L(tc.outputs['Object'], mp.inputs['Vector'])
    dark = tuple(c * (1 - var) for c in base[:3]) + (1.0,)
    light = tuple(min(1.0, c * (1 + var * 0.8)) for c in base[:3]) + (1.0,)
    bs.inputs['Roughness'].default_value = rough
    bs.inputs['Metallic'].default_value = metal
    colout = None
    heightout = None
    if kind == 'cells':
        v1 = N.new('ShaderNodeTexVoronoi'); v1.voronoi_dimensions = '3D'; v1.feature = 'F1'
        v2 = N.new('ShaderNodeTexVoronoi'); v2.voronoi_dimensions = '3D'; v2.feature = 'DISTANCE_TO_EDGE'
        for v in (v1, v2):
            v.inputs['Scale'].default_value = scale
            L(mp.outputs['Vector'], v.inputs['Vector'])
        sep = N.new('ShaderNodeSeparateColor')
        L(v1.outputs['Color'], sep.inputs['Color'])
        mx = _mix(N)
        mx.inputs[6].default_value = dark
        mx.inputs[7].default_value = light
        L(sep.outputs['Red'], mx.inputs[0])
        rp = N.new('ShaderNodeValToRGB')
        rp.color_ramp.elements[0].position = 0.0
        rp.color_ramp.elements[0].color = (0.28, 0.27, 0.27, 1)
        rp.color_ramp.elements[1].position = edge
        rp.color_ramp.elements[1].color = (1, 1, 1, 1)
        L(v2.outputs['Distance'], rp.inputs['Fac'])
        mu = _mix(N, 'MULTIPLY')
        L(mx.outputs[2], mu.inputs[6])
        L(rp.outputs['Color'], mu.inputs[7])
        colout = mu.outputs[2]
        heightout = rp.outputs['Color']
    elif kind == 'wood':
        nz = N.new('ShaderNodeTexNoise'); nz.inputs['Scale'].default_value = scale
        nz.inputs['Detail'].default_value = 6.0
        L(mp.outputs['Vector'], nz.inputs['Vector'])
        rp = N.new('ShaderNodeValToRGB')
        rp.color_ramp.elements[0].position = 0.35
        rp.color_ramp.elements[1].position = 0.65
        L(nz.outputs['Fac'], rp.inputs['Fac'])
        mx = _mix(N)
        mx.inputs[6].default_value = dark
        mx.inputs[7].default_value = light
        L(rp.outputs['Color'], mx.inputs[0])
        colout = mx.outputs[2]
        heightout = nz.outputs['Fac']
    elif kind == 'rings':
        wv = N.new('ShaderNodeTexWave'); wv.wave_type = 'RINGS'; wv.rings_direction = 'Z'
        wv.inputs['Scale'].default_value = scale
        wv.inputs['Distortion'].default_value = 2.5
        L(mp.outputs['Vector'], wv.inputs['Vector'])
        mx = _mix(N)
        mx.inputs[6].default_value = ring if ring else dark
        mx.inputs[7].default_value = light
        L(wv.outputs['Fac'], mx.inputs[0])
        colout = mx.outputs[2]
        heightout = wv.outputs['Fac']
    elif kind == 'rows':    # sıralı kiremit: açı (yay) x yükseklik üzerinde kaydırmalı tuğla deseni
        sp = N.new('ShaderNodeSeparateXYZ')
        L(tc.outputs['Object'], sp.inputs['Vector'])
        at = N.new('ShaderNodeMath'); at.operation = 'ARCTAN2'
        L(sp.outputs['Y'], at.inputs[0]); L(sp.outputs['X'], at.inputs[1])
        au = N.new('ShaderNodeMath'); au.operation = 'MULTIPLY'; au.inputs[1].default_value = scale
        L(at.outputs[0], au.inputs[0])
        zz = N.new('ShaderNodeMath'); zz.operation = 'MULTIPLY'; zz.inputs[1].default_value = stretch[2]
        L(sp.outputs['Z'], zz.inputs[0])
        cb = N.new('ShaderNodeCombineXYZ')
        L(au.outputs[0], cb.inputs['X']); L(zz.outputs[0], cb.inputs['Y'])
        br = N.new('ShaderNodeTexBrick')
        br.inputs['Color1'].default_value = dark
        br.inputs['Color2'].default_value = light
        br.inputs['Mortar'].default_value = tuple(c * 0.3 for c in base[:3]) + (1.0,)
        br.inputs['Scale'].default_value = 1.0
        br.inputs['Mortar Size'].default_value = 0.05
        br.inputs['Mortar Smooth'].default_value = 0.1
        br.inputs['Brick Width'].default_value = 0.6
        br.inputs['Row Height'].default_value = 0.25
        L(cb.outputs['Vector'], br.inputs['Vector'])
        colout = br.outputs['Color']
        heightout = br.outputs['Fac']
    else:  # plain: büyük ölçekli leke + ince gürültü
        nz = N.new('ShaderNodeTexNoise'); nz.inputs['Scale'].default_value = scale
        nz.inputs['Detail'].default_value = 8.0
        L(mp.outputs['Vector'], nz.inputs['Vector'])
        mx = _mix(N)
        mx.inputs[6].default_value = dark
        mx.inputs[7].default_value = light
        L(nz.outputs['Fac'], mx.inputs[0])
        colout = mx.outputs[2]
        n2 = N.new('ShaderNodeTexNoise'); n2.inputs['Scale'].default_value = scale * 6
        L(mp.outputs['Vector'], n2.inputs['Vector'])
        heightout = n2.outputs['Fac']
    # kir: iri ölçekli koyulaşma, her malzemede
    gr = N.new('ShaderNodeTexNoise'); gr.inputs['Scale'].default_value = 1.3
    L(tc.outputs['Object'], gr.inputs['Vector'])
    gm = _mix(N, 'MULTIPLY', 0.35)
    L(colout, gm.inputs[6])
    L(gr.outputs['Color'], gm.inputs[7])
    # yüz tonu: +x (sağ) yüz albedosu RIGHT_DARK oranında koyulaşır (§8 madde 1)
    geo = N.new('ShaderNodeNewGeometry')
    gsp = N.new('ShaderNodeSeparateXYZ'); L(geo.outputs['Normal'], gsp.inputs['Vector'])
    m0 = N.new('ShaderNodeMath'); m0.operation = 'MAXIMUM'; m0.inputs[1].default_value = 0.0
    L(gsp.outputs['X'], m0.inputs[0])
    m1 = N.new('ShaderNodeMath'); m1.operation = 'MULTIPLY'; m1.inputs[1].default_value = RIGHT_DARK
    L(m0.outputs[0], m1.inputs[0])
    tone = _mix(N); tone.inputs[7].default_value = (0, 0, 0, 1)
    L(m1.outputs[0], tone.inputs[0]); L(gm.outputs[2], tone.inputs[6])
    L(tone.outputs[2], bs.inputs['Base Color'])
    if bump > 0 and heightout is not None:
        bp = N.new('ShaderNodeBump')
        bp.inputs['Strength'].default_value = bump
        bp.inputs['Distance'].default_value = 0.08
        L(heightout, bp.inputs['Height'])
        L(bp.outputs['Normal'], bs.inputs['Normal'])
    if emit is not None:
        bs.inputs['Emission Color'].default_value = emit
        bs.inputs['Emission Strength'].default_value = emit_s
    return m

def make_mats(halk):
    P = HALK[halk]
    M = {}
    M['plaster'] = proc('sıva', hexc('#d3c3a0'), 'plain', 4, var=0.10, rough=0.92, bump=0.35)
    M['wood_z'] = proc('ahşap_z', hexc('#6a4a31'), 'wood', 5, (1, 1, 0.15), 0.25, 0.8, 0.5)
    M['wood_x'] = proc('ahşap_x', hexc('#6a4a31'), 'wood', 5, (0.15, 1, 1), 0.25, 0.8, 0.5)
    M['wood_y'] = proc('ahşap_y', hexc('#6a4a31'), 'wood', 5, (1, 0.15, 1), 0.25, 0.8, 0.5)
    M['door'] = proc('kapı', hexc('#7b5434'), 'wood', 7, (1, 1, 0.12), 0.3, 0.75, 0.7)
    M['stone'] = proc('taş', hexc('#8c8474'), 'cells', 2.2, (1, 1, 1.4), 0.22, 0.95, 0.9, edge=0.09)
    M['brick'] = proc('tuğla', hexc('#a4694c'), 'cells', 3.2, (1, 1, 2.4), 0.18, 0.9, 0.8, edge=0.07)
    M['roof'] = proc('çatı', hexc(P['cati'], 1.3), 'rows', 2.4, (1, 1, 1.0), 0.28, 0.7, 0.9)
    M['grass'] = proc('çimen', hexc('#6d8a4e'), 'plain', 3, var=0.18, rough=0.95, bump=0.5)
    M['dirt'] = proc('toprak', hexc('#7d6446'), 'plain', 4, var=0.2, rough=0.98, bump=0.6)
    M['leaf'] = proc('yaprak', hexc('#587f3f'), 'plain', 7, var=0.25, rough=0.9, bump=0.8)
    M['leaf2'] = proc('çam', hexc('#3f6a45'), 'plain', 9, var=0.22, rough=0.9, bump=0.8)
    M['crop'] = proc('ekin', hexc('#7f9d3f'), 'plain', 9, var=0.2, rough=0.8, bump=0.6)
    M['wheat'] = proc('buğday', hexc('#cfa84c'), 'plain', 9, var=0.2, rough=0.8, bump=0.6)
    M['wool'] = proc('yün', hexc('#efe9d8'), 'plain', 16, var=0.08, rough=0.95, bump=0.9)
    M['sack'] = proc('çuval', hexc('#c9b48a'), 'plain', 12, var=0.12, rough=0.95, bump=0.6)
    M['hide'] = proc('post', hexc('#a2764c'), 'plain', 5, var=0.15, rough=0.8, bump=0.3)
    M['metal'] = proc('metal', hexc('#4a4642'), 'plain', 6, var=0.2, rough=0.45, bump=0.2, metal=0.5)
    M['anvil'] = proc('örs', hexc('#3a3a3e'), 'plain', 8, var=0.2, rough=0.4, bump=0.15, metal=0.6)
    M['glass'] = proc('cam', hexc('#26333d'), 'plain', 3, var=0.1, rough=0.08, bump=0)
    M['ana'] = proc('ana', hexc(P['ana']), 'plain', 5, var=0.08, rough=0.6, bump=0.15)
    M['acik'] = proc('açık', hexc(P['acik']), 'plain', 5, var=0.06, rough=0.7, bump=0.1)
    M['cati_c'] = proc('çatı_rengi', hexc(P['cati']), 'plain', 5, var=0.08, rough=0.6, bump=0.1)
    M['vurgu'] = proc('vurgu', hexc(P['vurgu']), 'plain', 5, var=0.06, rough=0.45, bump=0.1)
    M['spark'] = proc('kıvılcım', hexc(P['vurgu']), 'plain', 3, bump=0, emit=hexc(P['vurgu']), emit_s=9.0)
    M['hot'] = proc('kor', hexc('#e8783a'), 'plain', 3, bump=0, emit=hexc('#f0803a'), emit_s=6.0)
    M['skin'] = proc('ten', hexc('#d8a67f'), 'plain', 6, var=0.05, rough=0.55, bump=0.05)
    M['blush'] = proc('yanak', hexc('#d98a78'), 'plain', 6, var=0.03, rough=0.6, bump=0)
    M['cloth'] = proc('kumaş', hexc('#b6a07a'), 'plain', 14, var=0.1, rough=0.95, bump=0.4)
    M['trouser'] = proc('pantolon', hexc('#5d5042'), 'plain', 14, var=0.1, rough=0.95, bump=0.4)
    M['leather'] = proc('deri', hexc('#5c4333'), 'plain', 9, var=0.12, rough=0.6, bump=0.25)
    M['hat'] = proc('başlık', hexc('#86704f'), 'plain', 12, var=0.1, rough=0.95, bump=0.4)
    M['dark'] = proc('koyu', hexc('#1d1612'), 'plain', 3, bump=0, rough=0.35)
    M['white'] = proc('beyaz', hexc('#f3efe6'), 'plain', 3, bump=0, rough=0.3)
    M['mouth'] = proc('ağız', hexc('#5a2a22'), 'plain', 3, bump=0, rough=0.5)
    M['bark'] = proc('kabuk', hexc('#5d4632'), 'wood', 8, (1, 1, 0.3), 0.3, 0.95, 0.9)
    M['logend'] = proc('kütük_kesit', hexc('#c9a574'), 'rings', 14, (1, 1, 1), 0.15, 0.8, 0.2, ring=hexc('#9a7446'))
    M['water'] = proc('su', hexc('#6f97a3'), 'plain', 3, bump=0, rough=0.03)
    M['hair'] = proc('kaş', hexc('#4a3626'), 'plain', 3, bump=0, rough=0.8)
    return M

# ----------------------------------------------------------------- geometri (bmesh)
def bm_box(sx, sy, sz):
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts:
        v.co.x *= sx; v.co.y *= sy; v.co.z *= sz
    return bm

def bm_cyl(r, h, seg=28, r2=None):
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=seg,
                          radius1=r, radius2=(r if r2 is None else r2), depth=h)
    return bm

def bm_sphere(rx, ry, rz, hemi=False, u=28, v=16):
    bm = bmesh.new()
    bmesh.ops.create_uvsphere(bm, u_segments=u, v_segments=v, radius=1.0)
    for vt in bm.verts:
        vt.co.x *= rx; vt.co.y *= ry; vt.co.z *= rz
    if hemi:
        geom = list(bm.verts) + list(bm.edges) + list(bm.faces)
        bmesh.ops.bisect_plane(bm, geom=geom, plane_co=(0, 0, 0), plane_no=(0, 0, 1), clear_inner=True)
    return bm

def bm_pyramid(a, b, h, top=0.0):
    """4 kenarlı kesik/sivri piramit, yarım genişlikler a (x) ve b (y); merkez ortada."""
    bm = bmesh.new()
    s2 = math.sqrt(2)
    bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=4,
                          radius1=s2, radius2=top * s2, depth=h)
    bmesh.ops.rotate(bm, verts=bm.verts, cent=(0, 0, 0), matrix=__import__('mathutils').Matrix.Rotation(math.pi / 4, 3, 'Z'))
    for v in bm.verts:
        v.co.x *= a; v.co.y *= b
    return bm

def bm_rrect(sx, sy, h, r=0.0, seg=6):
    bm = bmesh.new()
    hx, hy = sx / 2, sy / 2
    if r <= 0.001:
        pts = [(-hx, -hy), (hx, -hy), (hx, hy), (-hx, hy)]
    else:
        pts = []
        for cx, cy, a0 in [(hx - r, hy - r, 0), (-hx + r, hy - r, 90), (-hx + r, -hy + r, 180), (hx - r, -hy + r, 270)]:
            for i in range(seg + 1):
                a = math.radians(a0 + 90 * i / seg)
                pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    vs = [bm.verts.new((x, y, -h / 2)) for x, y in pts]
    f = bm.faces.new(vs)
    ret = bmesh.ops.extrude_face_region(bm, geom=[f])
    nv = [g for g in ret['geom'] if isinstance(g, bmesh.types.BMVert)]
    bmesh.ops.translate(bm, vec=(0, 0, h), verts=nv)
    bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
    return bm

def bm_torus(R, r, sa=40, sb=10, sy=1.0):
    bm = bmesh.new()
    rings = []
    for i in range(sa):
        a = 2 * math.pi * i / sa
        ring = []
        for j in range(sb):
            b = 2 * math.pi * j / sb
            x = (R + r * math.cos(b)) * math.cos(a)
            y = (R + r * math.cos(b)) * math.sin(a) * sy
            ring.append(bm.verts.new((x, y, r * math.sin(b))))
        rings.append(ring)
    for i in range(sa):
        for j in range(sb):
            bm.faces.new((rings[i][j], rings[(i + 1) % sa][j], rings[(i + 1) % sa][(j + 1) % sb], rings[i][(j + 1) % sb]))
    bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
    return bm

def A(name, bm, mat, loc=(0, 0, 0), rot=(0, 0, 0), smooth=False, bevel=0.0, parent=None, endmat=None):
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    mats = mat if isinstance(mat, (list, tuple)) else [mat]
    for m in mats:
        me.materials.append(m)
    if endmat is not None:
        me.materials.append(endmat)
        for p in me.polygons:
            if abs(p.normal.z) > 0.9:
                p.material_index = 1
    if smooth:
        for p in me.polygons:
            p.use_smooth = len(p.vertices) <= 4     # silindir kapakları (çokgen) düz kalır
    ob =bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(ob)
    if parent is not None:
        ob.parent = parent
    ob.location = loc
    ob.rotation_euler = rot
    if bevel > 0:
        md = ob.modifiers.new('pah', 'BEVEL')
        md.width = bevel
        md.segments = 2
        md.limit_method = 'ANGLE'
        md.angle_limit = math.radians(35)
    return ob

def empty(name, loc=(0, 0, 0), rot=(0, 0, 0), parent=None, scale=1.0):
    e = bpy.data.objects.new(name, None)
    bpy.context.scene.collection.objects.link(e)
    if parent is not None:
        e.parent = parent
    e.location = loc
    e.rotation_euler = rot
    e.scale = (scale, scale, scale)
    return e

def limb(name, p1, p2, r, mat, parent=None, grow=1.12):
    p1 = Vector(p1); p2 = Vector(p2)
    d = p2 - p1
    q = d.to_track_quat('Z', 'Y')
    return A(name, bm_sphere(r, r, d.length / 2 * grow, u=16, v=10), mat, (p1 + p2) / 2,
             q.to_euler(), smooth=True, parent=parent)

# ----------------------------------------------------------------- sahne şablonu
def clean():
    for coll in (bpy.data.objects, bpy.data.meshes, bpy.data.materials, bpy.data.lights,
                 bpy.data.cameras, bpy.data.curves, bpy.data.worlds, bpy.data.images):
        for it in list(coll):
            try:
                coll.remove(it)
            except Exception:
                pass

LIGHT_DIR = Vector((-0.62, -0.38, 0.68)).normalized()   # güneşe doğru; sol üst

def setup(samples, res):
    clean()
    sc = bpy.context.scene
    sc.render.engine = 'CYCLES'
    cy = sc.cycles
    cy.device = 'CPU'
    cy.samples = samples
    cy.use_adaptive_sampling = False
    cy.use_denoising = True
    try:
        cy.denoiser = 'OPENIMAGEDENOISE'
    except Exception as e:
        print('denoiser ayarı:', e)
    cy.seed = SEED
    cy.use_animated_seed = False
    cy.max_bounces = 5
    cy.sample_clamp_indirect = 8.0
    sc.render.film_transparent = True
    sc.render.resolution_x, sc.render.resolution_y = res
    sc.render.resolution_percentage = 100
    sc.view_settings.view_transform = 'Standard'
    sc.view_settings.look = 'None'
    sc.view_settings.exposure = 0.0
    # gökyüzü dolgusu: hafif soğuk
    w = bpy.data.worlds.new('gok')
    sc.world = w
    try:
        w.use_nodes = True
    except Exception:
        pass
    bg = [n for n in w.node_tree.nodes if n.type == 'BACKGROUND'][0]
    bg.inputs['Color'].default_value = (0.40, 0.60, 1.0, 1)
    bg.inputs['Strength'].default_value = 1.2
    # tek anahtar ışık: sıcak, sol üst
    sun = bpy.data.lights.new('günes', 'SUN')
    sun.energy = 4.2
    sun.color = (1.0, 0.88, 0.70)
    sun.angle = math.radians(7)
    so = bpy.data.objects.new('günes', sun)
    sc.collection.objects.link(so)
    so.rotation_euler = (-LIGHT_DIR).to_track_quat('-Z', 'Y').to_euler()
    # ortografik kamera, X 60, Z 45
    cam = bpy.data.cameras.new('kamera')
    cam.type = 'ORTHO'
    cam.sensor_fit = 'HORIZONTAL'
    cam.clip_end = 200
    co = bpy.data.objects.new('kamera', cam)
    sc.collection.objects.link(co)
    co.rotation_euler = (math.radians(60), 0, math.radians(45))
    sc.camera = co
    return sc, co

def aim(co, ortho, target):
    co.data.ortho_scale = ortho
    R = co.rotation_euler.to_matrix()
    co.location = Vector(target) + R @ Vector((0, 0, 60))

def shadow_catcher(M):
    me = bpy.data.meshes.new('zemin')
    bm = bm_box(60, 60, 0.02)
    bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new('zemin', me)
    bpy.context.scene.collection.objects.link(ob)
    ob.location = (0, 0, -0.01)
    ob.is_shadow_catcher = True
    return ob

# ----------------------------------------------------------------- parçalar
def anvil(M, loc, rotz=0.0):
    r = empty('örs', loc, (0, 0, rotz))
    A('kütük', bm_cyl(0.32, 0.4, 20), M['wood_z'], (0, 0, 0.2), smooth=True, bevel=0.025, parent=r)
    A('ayak', bm_box(0.48, 0.3, 0.1), M['anvil'], (0, 0, 0.45), bevel=0.02, parent=r)
    A('bel', bm_box(0.26, 0.2, 0.16), M['anvil'], (0, 0, 0.58), bevel=0.02, parent=r)
    A('tabla', bm_box(0.84, 0.3, 0.12), M['anvil'], (0, 0, 0.72), bevel=0.025, parent=r)
    A('boynuz', bm_cyl(0.15, 0.3, 12, r2=0.03), M['anvil'], (0.55, 0, 0.72), (0, math.pi / 2, 0), smooth=True, parent=r)
    A('kor', bm_box(0.36, 0.07, 0.05), M['hot'], (-0.05, 0.02, 0.8), (0, 0, 0.2), parent=r)
    return r

def log(name, loc, r=0.17, length=1.3, rot=(math.pi / 2, 0, 0), M=None):
    return A(name, bm_cyl(r, length, 20, r2=r * 0.94), M['bark'], loc, rot, smooth=True, bevel=0.015, endmat=M['logend'])

def log_pile(M, loc, rotz=0.0):
    r = empty('odun_yığını', loc, (0, 0, rotz))
    rr = 0.17
    for i, x in enumerate((-0.36, 0.0, 0.36)):
        log('k1_%d' % i, (x, 0, rr), rr, 1.3, M=M).parent = r
    for i, x in enumerate((-0.18, 0.18)):
        log('k2_%d' % i, (x, 0.02, rr + 0.31), rr, 1.25, M=M).parent = r
    log('k3', (0.03, -0.04, rr + 0.62), rr, 1.2, M=M).parent = r
    # kasıtlı küçük düzensizlik: yamuk duran kütük
    k = log('yamuk', (0.55, 0.1, rr + 0.12), 0.15, 1.1, rot=(math.pi / 2, 0.0, 0.32), M=M)
    k.parent = r
    return r

def trough(M, loc, rotz=0.0):
    r = empty('tekne', loc, (0, 0, rotz))
    A('dip', bm_box(1.6, 0.56, 0.08), M['wood_x'], (0, 0, 0.24), bevel=0.02, parent=r)
    for sy in (-0.25, 0.25):
        A('yan', bm_box(1.6, 0.07, 0.36), M['wood_x'], (0, sy, 0.44), bevel=0.02, parent=r)
    for sx in (-0.765, 0.765):
        A('uç', bm_box(0.07, 0.56, 0.36), M['wood_y'], (sx, 0, 0.44), bevel=0.02, parent=r)
    for sx in (-0.6, 0.6):
        for sy in (-0.2, 0.2):
            A('ayak', bm_box(0.1, 0.1, 0.22), M['wood_z'], (sx, sy, 0.11), bevel=0.015, parent=r)
    A('su', bm_box(1.46, 0.42, 0.02), M['water'], (0, 0, 0.5), parent=r)
    return r

def worker(M, halk, loc, rotz=0.0, scale=1.0):
    rd = (halk == 'duglumu')
    R = empty('işçi', loc, (0, 0, rotz), scale=scale)
    # ayaklar ve bacaklar: ağırlık sol bacakta, sağ ayak açık (hafif oynak)
    A('ayakkabı_s', bm_sphere(0.11, 0.17, 0.075, u=14, v=8), M['leather'], (-0.13, -0.05, 0.075), smooth=True, parent=R)
    A('ayakkabı_r', bm_sphere(0.11, 0.17, 0.075, u=14, v=8), M['leather'], (0.25, -0.1, 0.075), (0, 0, -0.35), smooth=True, parent=R)
    limb('bacak_s', (-0.12, 0, 0.5), (-0.13, -0.02, 0.1), 0.095, M['trouser'], R)
    limb('bacak_r', (0.11, 0, 0.5), (0.24, -0.08, 0.11), 0.095, M['trouser'], R)
    # gövde
    A('göğüs', bm_sphere(0.26, 0.2, 0.23), M['cloth'], (0, 0, 0.87), smooth=True, parent=R)
    A('karın', bm_sphere(0.23, 0.18, 0.2), M['cloth'], (0, 0, 0.66), smooth=True, parent=R)
    A('kemer', bm_torus(0.215, 0.035, 32, 8, 0.82), M['vurgu'], (0, 0, 0.6), smooth=True, parent=R)
    A('önlük', bm_box(0.3, 0.03, 0.38), M['leather'], (0, -0.172, 0.7), bevel=0.01, parent=R)
    A('yaka', bm_torus(0.15, 0.045, 28, 8, 0.85), M['ana'], (0, 0, 1.03), smooth=True, parent=R)
    # kollar: sağ kol çekiçle havada, sol kol belde
    limb('kol_r1', (0.25, 0, 0.95), (0.47, -0.02, 0.98), 0.075, M['cloth'], R)
    limb('kol_r2', (0.47, -0.02, 0.98), (0.58, -0.14, 1.27), 0.058, M['skin'], R)
    A('el_r', bm_sphere(0.068, 0.068, 0.068, u=12, v=8), M['skin'], (0.58, -0.14, 1.3), smooth=True, parent=R)
    limb('sap', (0.58, -0.14, 1.12), (0.58, -0.14, 1.66), 0.022, M['wood_z'], R, 1.0)
    A('çekiç', bm_box(0.22, 0.09, 0.09), M['metal'], (0.58, -0.14, 1.68), bevel=0.012, parent=R)
    limb('kol_s1', (-0.25, 0, 0.95), (-0.41, 0.0, 0.79), 0.075, M['cloth'], R)
    limb('kol_s2', (-0.41, 0.0, 0.79), (-0.30, -0.1, 0.64), 0.058, M['skin'], R)
    A('el_s', bm_sphere(0.068, 0.068, 0.068, u=12, v=8), M['skin'], (-0.3, -0.1, 0.63), smooth=True, parent=R)
    # baş: çene hafif yukarıda
    H = empty('baş', (0, 0, 1.1), (math.radians(-9), 0, 0), parent=R, scale=1.05)   # baş küçüldü, boy 3 baş
    A('kafa', bm_sphere(0.26, 0.245, 0.26), M['skin'], (0, 0, 0.22), smooth=True, parent=H)
    for sx in (-1, 1):
        A('kulak', bm_sphere(0.045, 0.03, 0.06, u=10, v=8), M['skin'], (sx * 0.255, 0, 0.2), smooth=True, parent=H)
        A('göz', bm_sphere(0.034, 0.028, 0.042, u=12, v=8), M['dark'], (sx * 0.095, -0.212, 0.27), smooth=True, parent=H)
        A('ışık', bm_sphere(0.012, 0.01, 0.012, u=8, v=6), M['white'], (sx * 0.095 + 0.012, -0.238, 0.285), smooth=True, parent=H)
        A('kaş', bm_box(0.075, 0.018, 0.018), M['hair'], (sx * 0.1, -0.205, 0.335), (0, sx * 0.28, 0), bevel=0.005, parent=H)
        A('yanak', bm_sphere(0.055, 0.02, 0.04, u=10, v=8), M['blush'], (sx * 0.15, -0.19, 0.16), (0, 0, sx * -0.3), smooth=True, parent=H)
    A('burun', bm_sphere(0.042, 0.045, 0.042, u=12, v=8), M['skin'], (0, -0.245, 0.2), smooth=True, parent=H)
    # gülümseme eğrisi
    cu = bpy.data.curves.new('gülümseme', 'CURVE')
    cu.dimensions = '3D'
    cu.bevel_depth = 0.014
    cu.bevel_resolution = 3
    sp = cu.splines.new('BEZIER')
    sp.bezier_points.add(2)
    pts = [(-0.1, -0.205, 0.125), (0.0, -0.232, 0.062), (0.1, -0.205, 0.125)]
    for bp, p in zip(sp.bezier_points, pts):
        bp.co = p
        bp.handle_left_type = bp.handle_right_type = 'AUTO'
    cu.materials.append(M['mouth'])
    mo = bpy.data.objects.new('gülümseme', cu)
    bpy.context.scene.collection.objects.link(mo)
    mo.parent = H
    # başlık: Düğümlü yuvarlak, Yamalı sivri; bant vurgu rengi
    if rd:
        A('başlık', bm_sphere(0.29, 0.28, 0.21, hemi=True), M['hat'], (0, 0, 0.40), smooth=True, parent=H)
        A('bant', bm_torus(0.275, 0.03, 32, 8, 0.97), M['vurgu'], (0, 0, 0.41), smooth=True, parent=H)
    else:
        A('başlık', bm_pyramid(0.30, 0.285, 0.4), M['hat'], (0, 0, 0.60), bevel=0.01, parent=H)
        A('bant', bm_pyramid(0.31, 0.295, 0.07, top=0.97), M['vurgu'], (0, 0, 0.435), bevel=0.006, parent=H)
    return R

# ----------------------------------------------------------------- bina
def wall(face, u, off, z, w, t, h, fx, fy):
    """Duvara oturan kutu için konum ve boyut. face 'x': +x yüzü (u = y), 'y': -y yüzü (u = x)."""
    if face == 'x':
        return (fx + off, u, z), (t, w, h)
    return (u, fy - off, z), (w, t, h)

def build_demirhane(M, halk, level):
    rd = (halk == 'duglumu')
    bx, by, bs, H = -1.0, 1.0, 4.0, 4.0
    fx, fy = bx + bs / 2, by - bs / 2          # +x yüzü x=1.0, -y yüzü y=-1.0
    z0 = 0.85 if level == 3 else 0.0           # S3: yüksek taş temel (§8 madde 6)
    rc = 0.7 if rd else 0.0
    wallmat = M['plaster']
    rot_ax = {'x': (0, math.pi / 2, 0), 'y': (math.pi / 2, 0, 0)}
    # temel (S3), gövde, kuşaklar
    if level == 3:
        A('temel', bm_rrect(bs + 0.45, bs + 0.45, z0, rc + 0.1 if rd else 0), M['stone'], (bx, by, z0 / 2), bevel=0.05)
    A('gövde', bm_rrect(bs, bs, H, rc), wallmat, (bx, by, z0 + H / 2), bevel=0.05)
    A('kuşak', bm_rrect(bs + 0.14, bs + 0.14, 0.22, rc + 0.07 if rd else 0), M['wood_x'], (bx, by, z0 + 2.0), bevel=0.03)
    A('korniş', bm_rrect(bs + 0.22, bs + 0.22, 0.24, rc + 0.11 if rd else 0), M['wood_x'], (bx, by, z0 + H - 0.1), bevel=0.03)
    if not rd:
        for cx in (bx - bs / 2, bx + bs / 2):
            for cy in (by - bs / 2, by + bs / 2):
                A('köşe_direği', bm_box(0.24, 0.24, H), M['wood_z'], (cx, cy, z0 + H / 2), bevel=0.03)
    # çatı
    ztop = z0 + H
    if rd:
        A('kubbe', bm_sphere(2.72, 2.72, 1.75, hemi=True, u=40, v=20), M['roof'], (bx, by, ztop), smooth=True)
        A('saçak', bm_torus(2.7, 0.13, 48, 10), M['cati_c'], (bx, by, ztop + 0.04), smooth=True)
        A('alem', bm_sphere(0.2, 0.2, 0.2, u=16, v=10), M['vurgu'], (bx, by, ztop + 1.85), smooth=True)
    else:
        A('piramit', bm_pyramid(2.55, 2.55, 2.7), M['roof'], (bx, by, ztop + 1.35), bevel=0.04)
        A('saçak', bm_box(5.15, 5.15, 0.16), M['cati_c'], (bx, by, ztop + 0.0), bevel=0.03)
        A('alem', bm_pyramid(0.17, 0.17, 0.45), M['vurgu'], (bx, by, ztop + 2.9), bevel=0.01)
    # kapı (+x yüzü); yüksekliği her binada DOOR_H
    dy = -0.25
    if rd:
        hb = DOOR_H - DOOR_W / 2
        A('kapı_kasa', bm_box(0.18, DOOR_W + 0.34, hb), M['wood_z'], (fx + 0.04, dy, z0 + hb / 2), bevel=0.03)
        A('kapı_kasa_kemer', bm_cyl((DOOR_W + 0.34) / 2, 0.18, 28), M['wood_z'], (fx + 0.04, dy, z0 + hb), rot_ax['x'], smooth=True)
        A('kapı', bm_box(0.12, DOOR_W, hb), M['door'], (fx + 0.1, dy, z0 + hb / 2), bevel=0.02)
        A('kapı_kemer', bm_cyl(DOOR_W / 2, 0.14, 28), M['door'], (fx + 0.11, dy, z0 + hb), rot_ax['x'], smooth=True)
    else:
        A('kapı_kasa', bm_box(0.18, DOOR_W + 0.34, DOOR_H + 0.17), M['wood_z'], (fx + 0.04, dy, z0 + (DOOR_H + 0.17) / 2), bevel=0.03)
        A('kapı', bm_box(0.12, DOOR_W, DOOR_H), M['door'], (fx + 0.1, dy, z0 + DOOR_H / 2), bevel=0.02)
    for zz in (0.45, 1.0):
        A('kapı_kuşak', bm_box(0.04, DOOR_W, 0.09), M['metal'], (fx + 0.18, dy, z0 + zz), bevel=0.01)
    A('kapı_kol', bm_sphere(0.05, 0.05, 0.05, u=10, v=8), M['metal'], (fx + 0.2, dy + 0.33, z0 + 1.0), smooth=True)
    A('eşik', bm_box(0.5, DOOR_W + 0.2, 0.08), M['stone'], (fx + 0.22, dy, z0 + 0.04), bevel=0.02)
    # pencereler
    def window(face, u, z):
        loc, sz = wall(face, u, 0.05, z, 1.2, 0.14, 1.3, fx, fy)
        if rd:
            A('pencere_halka', bm_torus(0.55, 0.07), M['ana'], wall(face, u, 0.08, z, 0, 0, 0, fx, fy)[0], rot_ax[face], smooth=True)
            A('cam', bm_cyl(0.52, 0.06, 24), M['glass'], wall(face, u, 0.03, z, 0, 0, 0, fx, fy)[0], rot_ax[face], smooth=True)
            lc, s2 = wall(face, u, 0.09, z, 1.0, 0.04, 0.05, fx, fy)
            A('çıta_y', bm_box(*s2), M['wood_x'], lc, bevel=0.01)
            lc, s2 = wall(face, u, 0.09, z, 0.05, 0.04, 1.0, fx, fy)
            A('çıta_d', bm_box(*s2), M['wood_x'], lc, bevel=0.01)
        else:
            A('pencere_kasa', bm_box(*sz), M['wood_z'], loc, bevel=0.025)
            lc, s2 = wall(face, u, 0.1, z, 0.9, 0.06, 1.0, fx, fy)
            A('cam', bm_box(*s2), M['glass'], lc)
            lc, s2 = wall(face, u, 0.15, z, 0.9, 0.05, 0.05, fx, fy)
            A('çıta_y', bm_box(*s2), M['wood_x'], lc, bevel=0.01)
            lc, s2 = wall(face, u, 0.15, z, 0.05, 0.05, 1.0, fx, fy)
            A('çıta_d', bm_box(*s2), M['wood_x'], lc, bevel=0.01)
            for sgn in (-1, 1):
                lc, s2 = wall(face, u + sgn * 0.78, 0.11, z, 0.36, 0.06, 1.3, fx, fy)
                A('kepenk', bm_box(*s2), M['ana'], lc, bevel=0.015)
    window('x', -0.25, z0 + 3.1)
    window('y', -2.0, z0 + 2.9)
    window('y', 0.0, z0 + 2.9)
    # halk motifi levhası (+x yüzü, sağ yarı)
    mu, mz = 1.15, z0 + 2.65
    if rd:
        loc, _ = wall('x', mu, 0.06, mz, 0, 0, 0, fx, fy)
        A('levha', bm_cyl(0.5, 0.08, 28), M['ana'], loc, rot_ax['x'], smooth=True, bevel=0.015)
        for s in (-1, 1):
            loc, _ = wall('x', mu + s * 0.13, 0.13, mz, 0, 0, 0, fx, fy)
            A('halka', bm_torus(0.21, 0.04, 36, 8), M['vurgu'], loc, rot_ax['x'], smooth=True)
    else:
        loc, sz = wall('x', mu, 0.06, mz, 0.95, 0.07, 0.95, fx, fy)
        A('yama', bm_box(*sz), M['vurgu'], loc, bevel=0.02)
        for k in range(5):
            o = -0.34 + k * 0.17
            for (a, b, ww, hh) in ((o, 0.37, 0.09, 0.03), (o, -0.37, 0.09, 0.03), (0.37, o, 0.03, 0.09), (-0.37, o, 0.03, 0.09)):
                loc, sz = wall('x', mu + a, 0.115, mz + b, ww, 0.025, hh, fx, fy)
                A('dikiş', bm_box(*sz), M['cati_c'], loc)
    # baca: dışarıda, +x duvarına yaslı. S3'te taş ve daha yüksek
    cx, cy = fx + 0.4, 2.5
    ch = 4.8 if level < 3 else 9.4
    cmat = M['brick'] if level < 3 else M['stone']
    k3 = 0.2 if level == 3 else 0.0
    if rd:
        A('baca', bm_cyl(0.5 + k3, ch, 28), cmat, (cx, cy, ch / 2), smooth=True, bevel=0.03)
        A('baca_bant', bm_cyl(0.53 + k3, 0.28, 28), M['ana'], (cx, cy, ch - 0.7), smooth=True, bevel=0.02)
        A('baca_ağız', bm_cyl(0.6 + k3, 0.16, 28), M['metal'], (cx, cy, ch + 0.05), smooth=True, bevel=0.02)
    else:
        A('baca', bm_box(0.95 + 2 * k3, 0.95 + 2 * k3, ch), cmat, (cx, cy, ch / 2), bevel=0.04)
        A('baca_bant', bm_box(1.0 + 2 * k3, 1.0 + 2 * k3, 0.28), M['ana'], (cx, cy, ch - 0.7), bevel=0.02)
        A('baca_ağız', bm_box(1.15 + 2 * k3, 1.15 + 2 * k3, 0.16), M['metal'], (cx, cy, ch + 0.05), bevel=0.02)
    if level == 3:      # kapı önü taş basamak
        A('basamak', bm_box(0.9, 1.7, 0.42), M['stone'], (fx + 0.6, dy, 0.21), bevel=0.03)
    if level == 3:
        for i, (dx, dy2, dz) in enumerate(((0.0, 0.0, 0.7), (0.35, 0.15, 1.2), (-0.3, -0.1, 1.5))):
            A('kıvılcım', bm_box(0.13, 0.13, 0.13), M['spark'], (cx + dx, cy + dy2, ch + dz), (0.6, 0.6, 0.78))
    # yan oda (S2, S3): sol karo, genişlik artar
    if level >= 2:
        sx_, sy_, sz_ = 2.6, 1.9, 2.3
        scx, scy = -1.6, fy - sy_ / 2
        smat = M['plaster'] if level == 2 else M['stone']
        A('yanoda', bm_rrect(sx_, sy_, sz_, 0.4 if rd else 0), smat, (scx, scy, sz_ / 2), bevel=0.05)
        A('yanoda_kuşak', bm_rrect(sx_ + 0.2, sy_ + 0.2, 0.2, 0.45 if rd else 0), M['wood_x'], (scx, scy, sz_ - 0.05), bevel=0.03)
        if rd:
            A('yanoda_kubbe', bm_sphere(1.55, 1.2, 1.0, hemi=True, u=32, v=14), M['roof'], (scx, scy, sz_), smooth=True)
        else:
            A('yanoda_çatı', bm_pyramid(1.45, 1.1, 1.1), M['roof'], (scx, scy, sz_ + 0.55), bevel=0.03)
        loc, sz = wall('y', scx, 0.0, 1.35, 0.8, 0.1, 0.8, fx, fy - sy_)
        A('yanoda_cam', bm_box(*sz), M['glass'], loc)
        loc, sz = wall('y', scx, 0.03, 1.35, 1.0, 0.1, 1.0, fx, fy - sy_)
        A('yanoda_kasa', bm_box(*sz), M['wood_z'], (loc[0], loc[1] + 0.04, loc[2]), bevel=0.02)
    # çevre: örs (kapıdan küçük), işçi, odun yığını, tekne
    anvil(M, (2.55, -0.25, 0.0), math.pi / 2)
    wk = worker(M, halk, (2.75, 1.35, 0.0), 0.0)
    log_pile(M, (2.3, 4.2, 0.0), 0.0)
    trough(M, (1.2, -3.6, 0.0), 0.0)
    fence(M, (1.2, -2.5), (4.3, -2.5), z=KZ - 0.18)          # çit (§8 madde 5)
    rack(M, (4.3, 0.6, 0.0), math.pi / 2)                    # alet askısı
    return measure_worker(wk)

def measure_worker(R):
    """İşçi boyunu sınırlayıcı kutudan hesapla: boy = baş tepesi - ayak tabanı."""
    bpy.context.view_layer.update()
    def zr(prefix):
        zs = [(o.matrix_world @ v.co).z for o in R.children_recursive if o.name.startswith(prefix)
              and o.type == 'MESH' for v in o.data.vertices]
        return min(zs), max(zs)
    k0, k1 = zr('kafa')
    a0, _ = zr('ayakkabı')
    boy, bas = k1 - a0, k1 - k0
    return {'isci_boy': round(boy, 3), 'kapi_h': DOOR_H, 'isci_kapi_orani': round(boy / DOOR_H, 3),
            'bas_h': round(bas, 3), 'isci_bas_sayisi': round(boy / bas, 2)}

def fence(M, p0, p1, h=0.62, step=0.75, z=KZ):
    a, b = Vector((p0[0], p0[1], 0)), Vector((p1[0], p1[1], 0))
    d = b - a
    ang = math.atan2(d.y, d.x)
    n = max(1, int(round(d.length / step)))
    for i in range(n + 1):
        p = a + d * (i / n)
        A('çit_direk', bm_box(0.12, 0.12, h), M['wood_z'], (p.x, p.y, z + h / 2), (0, 0, ang), bevel=0.02)
    mid = (a + b) / 2
    for zf in (0.78, 0.4):
        A('çit_ray', bm_box(d.length, 0.07, 0.09), M['wood_x'], (mid.x, mid.y, z + h * zf), (0, 0, ang), bevel=0.015)

def rack(M, loc, rotz=0.0):
    r = empty('alet_askısı', loc, (0, 0, rotz))
    for sx in (-0.5, 0.5):
        A('askı_direk', bm_box(0.1, 0.1, 1.5), M['wood_z'], (sx, 0, 0.75), bevel=0.02, parent=r)
    A('askı_çubuk', bm_box(1.2, 0.08, 0.08), M['wood_x'], (0, 0, 1.4), bevel=0.015, parent=r)
    A('askı_çekiç_sap', bm_box(0.05, 0.05, 0.4), M['wood_z'], (-0.25, 0, 1.15), parent=r)
    A('askı_çekiç', bm_box(0.2, 0.09, 0.09), M['metal'], (-0.25, 0, 1.38), bevel=0.01, parent=r)
    A('askı_kıskaç', bm_box(0.05, 0.03, 0.5), M['metal'], (0.1, 0, 1.12), (0, 0.12, 0), parent=r)
    A('askı_kıskaç2', bm_box(0.05, 0.03, 0.5), M['metal'], (0.2, 0, 1.12), (0, -0.12, 0), parent=r)
    A('askı_kova', bm_cyl(0.13, 0.2, 14, r2=0.17), M['leather'], (0.42, 0, 1.0), smooth=True, parent=r)
    return r

# ----------------------------------------------------------------- ortak gövde ve yeni binalar
def kaide(M, w, d, loc=(0, 0)):
    A('kaide_toprak', bm_rrect(w, d, 0.14, 0.5), M['dirt'], (loc[0], loc[1], 0.07), bevel=0.04)
    A('kaide_ot', bm_rrect(w - 0.45, d - 0.45, 0.06, 0.4), M['grass'], (loc[0], loc[1], 0.15), bevel=0.02)

def recenter(offset):
    for o in list(bpy.context.scene.objects):
        if o.parent is None and o.type in ('MESH', 'EMPTY') and o.name != 'zemin':
            o.location = (o.location.x + offset[0], o.location.y + offset[1], o.location.z + offset[2])

def crate(M, loc, s=0.7, rotz=0.0):
    r = empty('sandık', loc, (0, 0, rotz))
    A('sandık_kutu', bm_box(s, s, s), M['wood_y'], (0, 0, s / 2), bevel=0.03, parent=r)
    for sg in (-1, 1):
        A('sandık_çıta', bm_box(s + 0.04, 0.06, 0.08), M['wood_x'], (0, sg * (s / 2 - 0.02), s * 0.72), (0, 0, 0), parent=r)
        A('sandık_çıta', bm_box(0.06, s + 0.04, 0.08), M['wood_z'], (sg * (s / 2 - 0.02), 0, s * 0.28), parent=r)
    return r

def sack(M, loc, rotz=0.0, s=1.0):
    r = empty('çuval', loc, (0, 0, rotz), scale=s)
    A('çuval_göv', bm_sphere(0.27, 0.22, 0.32, u=18, v=12), M['sack'], (0, 0, 0.3), smooth=True, parent=r)
    A('çuval_ağız', bm_sphere(0.14, 0.12, 0.1, u=12, v=8), M['sack'], (0, 0, 0.62), smooth=True, parent=r)
    A('çuval_bağ', bm_torus(0.1, 0.025, 16, 6), M['vurgu'], (0, 0, 0.55), smooth=True, parent=r)
    return r

def barrel(M, loc, s=1.0):
    r = empty('fıçı', loc, scale=s)
    A('fıçı_göv', bm_cyl(0.3, 0.7, 20, r2=0.3), M['wood_z'], (0, 0, 0.35), smooth=True, bevel=0.02, parent=r)
    for zz in (0.15, 0.55):
        A('fıçı_bant', bm_cyl(0.315, 0.05, 20), M['metal'], (0, 0, zz), smooth=True, parent=r)
    return r

def roof(M, halk, w, d, ztop, rh, wide=0.56):
    if halk == 'duglumu':
        A('kubbe', bm_sphere(w * wide, d * wide, rh, hemi=True, u=36, v=18), M['roof'], (0, 0, ztop), smooth=True)
        A('saçak', bm_torus(w * wide - 0.02, 0.12, 44, 10, d / w), M['cati_c'], (0, 0, ztop + 0.04), smooth=True)
        A('alem', bm_sphere(0.17, 0.17, 0.17, u=14, v=10), M['vurgu'], (0, 0, ztop + rh + 0.1), smooth=True)
    else:
        A('piramit', bm_pyramid(w * (wide - 0.02), d * (wide - 0.02), rh * 1.5), M['roof'], (0, 0, ztop + rh * 0.75), bevel=0.04)
        A('saçak', bm_box(w + 0.6, d + 0.6, 0.15), M['cati_c'], (0, 0, ztop), bevel=0.03)
        A('alem', bm_pyramid(0.15, 0.15, 0.4), M['vurgu'], (0, 0, ztop + rh * 1.5 + 0.15), bevel=0.01)

def window(M, face, u, z, w, d, off=0.0):
    def P(o, dz=0.0, du=0.0):
        if face == 'x':
            return (w / 2 + o, u + du, z + dz)
        return (u + du, -d / 2 - o, z + dz)
    sz = lambda t, ww, hh: (t, ww, hh) if face == 'x' else (ww, t, hh)
    A('pencere_kasa', bm_box(*sz(0.14, 1.0, 1.1)), M['wood_z'], P(0.05), bevel=0.025)
    A('cam', bm_box(*sz(0.06, 0.78, 0.88)), M['glass'], P(0.1))
    A('çıta', bm_box(*sz(0.05, 0.8, 0.05)), M['wood_x'], P(0.14), bevel=0.01)
    A('çıta', bm_box(*sz(0.05, 0.05, 0.9)), M['wood_x'], P(0.14), bevel=0.01)
    for sg in (-1, 1):
        A('kepenk', bm_box(*sz(0.07, 0.3, 1.1)), M['ana'], P(0.09, 0, sg * 0.65), bevel=0.015)

def door_x(M, rd, fx, dy, zb):
    """+x yüzünde kapı; yüksekliği her binada DOOR_H. Düğümlü kemerli, Yamalı dikdörtgen."""
    if rd:
        hb = DOOR_H - DOOR_W / 2
        A('kapı_kasa', bm_box(0.18, DOOR_W + 0.3, hb), M['wood_z'], (fx + 0.04, dy, zb + hb / 2), bevel=0.03)
        A('kapı_kasa_kemer', bm_cyl((DOOR_W + 0.3) / 2, 0.18, 28), M['wood_z'], (fx + 0.04, dy, zb + hb), (0, math.pi / 2, 0), smooth=True)
        A('kapı', bm_box(0.12, DOOR_W, hb), M['door'], (fx + 0.1, dy, zb + hb / 2), bevel=0.02)
        A('kapı_kemer', bm_cyl(DOOR_W / 2, 0.14, 28), M['door'], (fx + 0.11, dy, zb + hb), (0, math.pi / 2, 0), smooth=True)
    else:
        A('kapı_kasa', bm_box(0.18, DOOR_W + 0.3, DOOR_H + 0.15), M['wood_z'], (fx + 0.04, dy, zb + (DOOR_H + 0.15) / 2), bevel=0.03)
        A('kapı', bm_box(0.12, DOOR_W, DOOR_H), M['door'], (fx + 0.1, dy, zb + DOOR_H / 2), bevel=0.02)
    A('kapı_kol', bm_sphere(0.05, 0.05, 0.05, u=10, v=8), M['metal'], (fx + 0.2, dy + 0.33, zb + 1.0), smooth=True)
    A('eşik', bm_box(0.5, DOOR_W + 0.2, 0.1), M['stone'], (fx + 0.22, dy, zb + 0.04), bevel=0.02)

def std_body(M, halk, level, w, d, H):
    rd = (halk == 'duglumu')
    rc = 0.6 if rd else 0.0
    zb = KZ
    if level == 3:
        A('temel', bm_rrect(w + 0.4, d + 0.4, 0.7, rc + 0.1 if rd else 0), M['stone'], (0, 0, KZ + 0.35), bevel=0.05)
        zb = KZ + 0.7
    A('gövde', bm_rrect(w, d, H, rc), M['plaster'], (0, 0, zb + H / 2), bevel=0.05)
    A('korniş', bm_rrect(w + 0.2, d + 0.2, 0.22, rc + 0.1 if rd else 0), M['wood_x'], (0, 0, zb + H - 0.1), bevel=0.03)
    if level >= 2:
        A('kuşak', bm_rrect(w + 0.12, d + 0.12, 0.18, rc + 0.06 if rd else 0), M['wood_x'], (0, 0, zb + H * 0.5), bevel=0.03)
        if not rd:
            for cx in (-w / 2, w / 2):
                for cy in (-d / 2, d / 2):
                    A('köşe_direği', bm_box(0.22, 0.22, H), M['wood_z'], (cx, cy, zb + H / 2), bevel=0.03)
    # kapı (+x yüzü), yüksekliği her binada DOOR_H
    dy = -d * 0.15
    fx = w / 2
    door_x(M, rd, fx, dy, zb)
    ztop = zb + H
    window(M, 'y', -w * 0.22, zb + H * 0.6, w, d)
    window(M, 'y', w * 0.2, zb + H * 0.6, w, d)
    window(M, 'x', d * 0.3, zb + H * 0.6, w, d)
    # halk vurgusu: kapı üstü levha (kubbe: yuvarlak, piramit: kare), motif yok
    if rd:
        A('levha', bm_cyl(0.2, 0.08, 24), M['ana'], (fx + 0.06, dy, zb + DOOR_H + 0.4), (0, math.pi / 2, 0), smooth=True)
    else:
        A('levha', bm_box(0.08, 0.38, 0.38), M['vurgu'], (fx + 0.06, dy, zb + DOOR_H + 0.4), bevel=0.02)
    return zb, ztop, dy

def build_depo(M, halk, level):
    """Depo: geniş alçak kutu (gorsel-dil.md). Koyu tahta duvar, alçak çatı, -y yüzünde çift kanatlı büyük kapı."""
    rd = (halk == 'duglumu')
    k = (1.0, 1.1, 1.2)[level - 1]
    w, d, H = 6.0 * k, 3.4 * k, 2.4
    rc = 0.5 if rd else 0.0
    wing = 1.8 if level >= 2 else 0.0          # S2+: yan kanat
    kaide(M, w + wing + 1.8, d + 1.8, (wing / 2, 0))
    zb = KZ
    if level == 3:
        A('temel', bm_rrect(w + 0.4, d + 0.4, 0.5, rc + 0.1 if rd else 0), M['stone'], (0, 0, KZ + 0.25), bevel=0.05)
        zb = KZ + 0.5
    else:
        A('etek', bm_rrect(w + 0.1, d + 0.1, 0.4, rc + 0.05 if rd else 0), M['stone'], (0, 0, KZ + 0.2), bevel=0.03)
    A('gövde', bm_rrect(w, d, H, rc), M['wood_x'], (0, 0, zb + H / 2), bevel=0.05)
    A('korniş', bm_rrect(w + 0.2, d + 0.2, 0.25, rc + 0.1 if rd else 0), M['ana'], (0, 0, zb + H - 0.1), bevel=0.03)
    ztop = zb + H
    if rd:
        A('kubbe', bm_sphere(w * 0.545, d * 0.56, 0.95, hemi=True, u=36, v=14), M['roof'], (0, 0, ztop), smooth=True)
        A('saçak', bm_torus(w * 0.545 - 0.02, 0.12, 44, 10, d * 0.56 / (w * 0.545)), M['cati_c'], (0, 0, ztop + 0.04), smooth=True)
        rh = 0.95
    else:
        A('piramit', bm_pyramid(w * 0.54, d * 0.56, 1.5), M['roof'], (0, 0, ztop + 0.75), bevel=0.04)
        A('saçak', bm_box(w + 0.6, d + 0.6, 0.15), M['cati_c'], (0, 0, ztop), bevel=0.03)
        rh = 1.5
    if level == 3:       # bayrak
        A('bayrak_direk', bm_box(0.07, 0.07, 1.9), M['wood_z'], (0, 0, ztop + rh + 0.8), bevel=0.01)
        A('bayrak', bm_box(0.9, 0.03, 0.5), M['vurgu'], (0.45, 0, ztop + rh + 1.45))
    elif rd:
        A('alem', bm_sphere(0.15, 0.15, 0.15, u=14, v=10), M['vurgu'], (0, 0, ztop + rh + 0.08), smooth=True)
    else:
        A('alem', bm_pyramid(0.15, 0.15, 0.4), M['vurgu'], (0, 0, ztop + rh + 0.2), bevel=0.01)
    # çift kanatlı büyük kapı (-y yüzü, sol yüz), her kanat DOOR_H yüksekliğinde
    fy, du = -d / 2, w * 0.1
    A('kapı_kasa', bm_box(2 * DOOR_W + 0.45, 0.18, DOOR_H + 0.2), M['ana'], (du, fy - 0.04, zb + (DOOR_H + 0.2) / 2), bevel=0.03)
    for sg in (-1, 1):
        cx = du + sg * (DOOR_W / 2 + 0.01)
        A('kapı', bm_box(DOOR_W, 0.12, DOOR_H), M['door'], (cx, fy - 0.1, zb + DOOR_H / 2), bevel=0.02)
        for zz in (0.5, 1.5):
            A('kapı_kuşak', bm_box(DOOR_W, 0.04, 0.1), M['metal'], (cx, fy - 0.17, zb + zz), bevel=0.01)
        A('kapı_kol', bm_sphere(0.05, 0.05, 0.05, u=10, v=8), M['metal'], (du + sg * 0.14, fy - 0.2, zb + 1.0), smooth=True)
    A('eşik', bm_box(DOOR_W * 2 + 0.3, 0.5, 0.1), M['stone'], (du, fy - 0.22, zb + 0.04), bevel=0.02)
    window(M, 'y', -w * 0.31, zb + 1.5, w, d)
    # yan kanat (S2+) ve halk levhası (+x yüzü)
    px = w / 2 + 0.04
    if level >= 2:
        wx, wh = w / 2 + wing / 2 - 0.05, 1.7
        A('kanat', bm_rrect(wing, d * 0.78, wh, 0.3 if rd else 0), M['wood_x'], (wx, 0, zb + wh / 2), bevel=0.04)
        if rd:
            A('kanat_çatı', bm_sphere(wing * 0.62, d * 0.45, 0.7, hemi=True, u=24, v=10), M['roof'], (wx, 0, zb + wh), smooth=True)
        else:
            A('kanat_çatı', bm_pyramid(wing * 0.6, d * 0.45, 1.0), M['roof'], (wx, 0, zb + wh + 0.5), bevel=0.03)
        px = w / 2 + wing - 0.05 + 0.04
    pz = zb + 1.2
    if rd:
        A('levha', bm_cyl(0.42, 0.08, 28), M['ana'], (px, 0, pz), (0, math.pi / 2, 0), smooth=True, bevel=0.015)
        for s_ in (-1, 1):
            A('halka', bm_torus(0.17, 0.035, 32, 8), M['vurgu'], (px + 0.08, s_ * 0.11, pz), (0, math.pi / 2, 0), smooth=True)
    else:
        A('levha', bm_box(0.08, 0.8, 0.8), M['vurgu'], (px, 0, pz), bevel=0.02)
    # sandık yığını sağ uçta (kademe: sandık sayısı), fıçı sol uçta
    xr = w / 2 - 0.55
    pos = [(0, 0.5, 0), (-0.25, 1.25, 0), (0, 0.5, 0.66), (0.45, 1.15, 0), (0, 0.5, 1.32), (0.1, 1.2, 0.68)]
    for i in range(2 * level):
        p = pos[i]
        crate(M, (xr + p[0], fy - p[1], KZ + p[2]), 0.62 + 0.04 * (i % 2), 0.12 * i)
    barrel(M, (-w / 2 + 0.45, fy - 0.45, KZ))

def build_ambar(M, halk, level):
    """Ambar: bacaklı yuvarlak kule (gorsel-dil.md; Yamalı köşeli). Merdivenli kapı, dik çatı, çıkrık kirişi."""
    rd = (halk == 'duglumu')
    kk = (1.0, 1.07, 1.14)[level - 1]
    r = 1.5 * kk                      # yarıçap (Yamalı: yarı kenar)
    LH, H = 1.0, 3.0
    ex = 1.8 if level == 3 else 0.0   # S3: ikinci küçük silo
    kaide(M, 2 * r + 3.6, 2 * r + 2.4 + ex, (0.7, -ex / 2))
    zf = KZ + LH + 0.3                # gövde tabanı
    lx = r * 0.62
    for sx in (-1, 1):
        for sy in (-1, 1):
            A('bacak_taş', bm_box(0.55, 0.55, 0.16), M['stone'], (sx * lx, sy * lx, KZ + 0.08), bevel=0.03)
            A('bacak', bm_box(0.3, 0.3, LH - 0.06), M['wood_z'], (sx * lx, sy * lx, KZ + 0.16 + (LH - 0.06) / 2), bevel=0.03)
    A('bacak_germe', bm_box(2 * lx, 0.1, 0.1), M['wood_x'], (0, -lx, KZ + 0.55), bevel=0.015)
    A('bacak_germe', bm_box(0.1, 2 * lx, 0.1), M['wood_y'], (lx, 0, KZ + 0.55), bevel=0.015)
    if rd:
        A('taban_levha', bm_cyl(r + 0.14, 0.2, 40), M['wood_x'], (0, 0, KZ + LH + 0.2), smooth=True, bevel=0.02)
        A('gövde', bm_cyl(r, H, 40), M['plaster'], (0, 0, zf + H / 2), smooth=True, bevel=0.03)
        if level == 3:
            A('gövde_taş', bm_cyl(r + 0.07, 1.0, 40), M['stone'], (0, 0, zf + 0.5), smooth=True, bevel=0.03)
        for z in ((0.25, 0.78) if level >= 2 else (0.25,)):
            A('kuşak', bm_cyl(r + 0.07, 0.2, 40), M['wood_x'], (0, 0, zf + H * z), smooth=True, bevel=0.02)
    else:
        A('taban_levha', bm_box(2 * r + 0.28, 2 * r + 0.28, 0.2), M['wood_x'], (0, 0, KZ + LH + 0.2), bevel=0.02)
        A('gövde', bm_box(2 * r, 2 * r, H), M['plaster'], (0, 0, zf + H / 2), bevel=0.05)
        if level == 3:
            A('gövde_taş', bm_box(2 * r + 0.14, 2 * r + 0.14, 1.0), M['stone'], (0, 0, zf + 0.5), bevel=0.03)
        for z in ((0.25, 0.78) if level >= 2 else (0.25,)):
            A('kuşak', bm_box(2 * r + 0.14, 2 * r + 0.14, 0.2), M['wood_x'], (0, 0, zf + H * z), bevel=0.02)
        for sx in (-1, 1):
            for sy in (-1, 1):
                A('köşe_direği', bm_box(0.2, 0.2, H), M['wood_z'], (sx * r, sy * r, zf + H / 2), bevel=0.03)
    zt = zf + H
    if rd:
        A('kubbe', bm_sphere(r * 1.12, r * 1.12, 2.1, hemi=True, u=40, v=20), M['roof'], (0, 0, zt), smooth=True)
        A('saçak', bm_torus(r * 1.12 - 0.02, 0.13, 48, 10), M['cati_c'], (0, 0, zt + 0.04), smooth=True)
        A('alem', bm_sphere(0.18, 0.18, 0.18, u=14, v=10), M['vurgu'], (0, 0, zt + 2.2), smooth=True)
    else:
        A('piramit', bm_pyramid(r * 1.15, r * 1.15, 3.2), M['roof'], (0, 0, zt + 1.6), bevel=0.04)
        A('saçak', bm_box(2 * r + 0.7, 2 * r + 0.7, 0.15), M['cati_c'], (0, 0, zt), bevel=0.03)
        A('alem', bm_pyramid(0.15, 0.15, 0.4), M['vurgu'], (0, 0, zt + 3.4), bevel=0.01)
    # kapı (+x), sahanlık ve merdiven
    door_x(M, rd, r, 0.0, zf)
    A('sahanlık', bm_box(1.1, 1.5, 0.12), M['wood_x'], (r + 0.5, 0, zf - 0.06), bevel=0.02)
    xt, xb, zt_, zb_ = r + 1.0, r + 2.3, zf - 0.1, KZ
    ln = math.hypot(xb - xt, zt_ - zb_) + 0.2
    ang = math.atan2(-(xb - xt), zt_ - zb_)
    for sy in (-0.45, 0.45):
        A('merdiven_yan', bm_box(0.08, 0.08, ln), M['wood_z'], ((xt + xb) / 2, sy, (zt_ + zb_) / 2), (0, ang, 0), bevel=0.01)
    for i in range(1, 5):
        t = i / 5
        A('merdiven_çıta', bm_box(0.07, 0.9, 0.07), M['wood_x'], (xt + (xb - xt) * t, 0, zt_ + (zb_ - zt_) * t), bevel=0.01)
    window(M, 'y', 0.0, zf + H * 0.5, 2 * r, 2 * r)
    # çıkrık kirişi, ip ve asılı çuval
    xe = r + 1.2
    A('çıkrık_kiriş', bm_box(1.5, 0.1, 0.1), M['wood_z'], (r + 0.45, 0.85, zt - 0.3), bevel=0.015)
    A('çıkrık_ip', bm_cyl(0.025, 1.0, 8), M['leather'], (xe - 0.1, 0.85, zt - 0.8), smooth=True)
    sack(M, (xe - 0.1, 0.85, zt - 1.95), 0.3, 1.0)
    sp = [(0.9, -1.25, 0), (1.6, -1.25, 0), (1.25, -1.25, 0.45), (0.9, -1.9, 0), (1.6, -1.9, 0), (1.25, -1.9, 0.45), (2.3, -1.25, 0)]
    for i in range(1 + 2 * level):
        p = sp[i]
        sack(M, (r + p[0], p[1], KZ + p[2]), 0.3 * i, 1.1)
    if level == 3:       # ikinci küçük silo
        sx_, sy_ = -1.0, -(r + 1.5)
        A('silo_taban', bm_cyl(0.95, 0.3, 28), M['stone'], (sx_, sy_, KZ + 0.15), smooth=True, bevel=0.02)
        if rd:
            A('silo', bm_cyl(0.8, 1.9, 28), M['plaster'], (sx_, sy_, KZ + 1.25), smooth=True, bevel=0.02)
            A('silo_çatı', bm_sphere(0.92, 0.92, 1.1, hemi=True, u=24, v=12), M['roof'], (sx_, sy_, KZ + 2.2), smooth=True)
        else:
            A('silo', bm_box(1.5, 1.5, 1.9), M['plaster'], (sx_, sy_, KZ + 1.25), bevel=0.04)
            A('silo_çatı', bm_pyramid(0.95, 0.95, 1.3), M['roof'], (sx_, sy_, KZ + 2.2 + 0.65), bevel=0.03)

def build_bina(M, halk, level, tur):
    if tur == 'depo':
        return build_depo(M, halk, level)
    if tur == 'ambar':
        return build_ambar(M, halk, level)
    k = (1.0, 1.12, 1.25)[level - 1]
    H0 = (2.9, 3.2, 3.5)[level - 1]
    base = {'ev': (3.2, 3.0), 'sarachane': (3.8, 3.2)}[tur]
    w, d = base[0] * k, base[1] * k
    kaide(M, w + 1.8, d + 1.8)
    zb, ztop, dy = std_body(M, halk, level, w, d, H0)
    rh = 1.2 + 0.1 * level
    roof(M, halk, w, d, ztop, rh)
    fx, fy = w / 2, -d / 2
    if tur == 'ev':          # çiçek sandığı + fener direği + tuğla baca
        A('baca', bm_box(0.55, 0.55, rh + 0.2), M['brick'], (-w * 0.15, d * 0.15, ztop + 0.3 + (rh + 0.2) / 2), bevel=0.03)
        A('baca_bant', bm_box(0.62, 0.62, 0.14), M['ana'], (-w * 0.15, d * 0.15, ztop + rh + 0.2), bevel=0.02)
        A('baca_ağız', bm_box(0.7, 0.7, 0.1), M['metal'], (-w * 0.15, d * 0.15, ztop + rh + 0.55), bevel=0.01)
        for u in (-w * 0.22, w * 0.2):
            A('çiçeklik', bm_box(1.1, 0.22, 0.2), M['wood_z'], (u, fy - 0.1, zb + H0 * 0.6 - 0.65), bevel=0.02)
            for j in range(5):
                A('çiçek', bm_sphere(0.07, 0.07, 0.07, u=8, v=6), M['vurgu'] if j % 2 else M['blush'],
                  (u - 0.4 + j * 0.2, fy - 0.1, zb + H0 * 0.6 - 0.5), smooth=True)
        A('fener_direk', bm_box(0.08, 0.08, 1.9), M['wood_z'], (fx + 0.7, dy + 1.0, KZ + 0.95), bevel=0.015)
        A('fener', bm_sphere(0.14, 0.14, 0.18, u=10, v=8), M['spark'], (fx + 0.7, dy + 1.0, KZ + 1.95), smooth=True)
        if level >= 2:
            crate(M, (fx + 0.6, fy + 0.5, KZ), 0.55, 0.2)
        if level == 3:
            barrel(M, (fx + 0.6, d / 2 - 0.4, KZ))
    elif tur == 'sarachane':  # post kurutma çerçevesi + fıçı
        px, py = fx + 0.65, fy + 0.2
        for sy in (0, 1.7):
            A('kurutma_direk', bm_box(0.1, 0.1, 1.8), M['wood_z'], (px, py + sy, KZ + 0.9), bevel=0.02)
        A('kurutma_çubuk', bm_box(0.08, 1.9, 0.09), M['wood_y'], (px, py + 0.85, KZ + 1.7), bevel=0.015)
        for j in range(level + 1):
            A('post', bm_box(0.05, 0.55, 0.95 - 0.1 * (j % 2)), M['hide'], (px, py + 0.35 + j * 0.55, KZ + 1.15 - 0.05 * (j % 2)), (0.05 * j, 0, 0), bevel=0.012)
        barrel(M, (fx + 0.5, d / 2 - 0.35, KZ))
        # semer: tezgâh üstünde
        A('semer_tezgâh', bm_box(0.9, 0.35, 0.5), M['wood_x'], (fx + 0.55, dy + 1.25, KZ + 0.25), bevel=0.02)
        A('semer', bm_sphere(0.3, 0.17, 0.12, u=14, v=8), M['leather'], (fx + 0.55, dy + 1.25, KZ + 0.6), smooth=True)

def build_tarla(M, halk, level):
    rows = (3, 5, 7)[level - 1]
    L_, D_ = 4.6, rows * 0.58 + 0.4
    kaide(M, L_ + 0.9, D_ + 0.9)
    A('tarla_toprak', bm_rrect(L_, D_, 0.1, 0.25), M['dirt'], (0, 0, KZ + 0.02), bevel=0.03)
    cm = (M['crop'], M['crop'], M['wheat'])[level - 1]
    sz = (0.6, 0.85, 1.05)[level - 1]
    for j in range(rows):
        y = -D_ / 2 + 0.4 + j * 0.58
        A('sıra', bm_box(L_ - 0.4, 0.3, 0.1), M['dirt'], (0, y, KZ + 0.1), bevel=0.04, smooth=False)
        for i in range(int((L_ - 0.5) / 0.5)):
            x = -L_ / 2 + 0.4 + i * 0.5 + (0.12 if j % 2 else 0)
            A('ekin', bm_sphere(0.17, 0.14, 0.32 * sz, u=10, v=8), cm, (x, y, KZ + 0.2 + 0.2 * sz), (0, 0.15 * (i % 3 - 1), 0), smooth=True)
            if level == 3:
                A('başak', bm_sphere(0.06, 0.06, 0.16, u=8, v=6), M['vurgu'], (x, y, KZ + 0.2 + 0.55 * sz), smooth=True)
    fence(M, (-L_ / 2 - 0.2, -D_ / 2 - 0.25), (L_ / 2 + 0.2, -D_ / 2 - 0.25), h=0.5)
    fence(M, (L_ / 2 + 0.2, -D_ / 2 - 0.25), (L_ / 2 + 0.2, D_ / 2 + 0.25), h=0.5)
    # korkuluk: gülümseyen
    sx, sy = -L_ / 2 + 0.2, D_ / 2 - 0.1
    A('korkuluk_direk', bm_box(0.08, 0.08, 1.5), M['wood_z'], (sx, sy, KZ + 0.75), bevel=0.015)
    A('korkuluk_kol', bm_box(0.08, 1.0, 0.07), M['wood_x'], (sx, sy, KZ + 1.15), bevel=0.015)
    A('korkuluk_gövde', bm_sphere(0.17, 0.3, 0.3, u=12, v=8), M['cloth'], (sx, sy, KZ + 0.95), smooth=True)
    A('korkuluk_baş', bm_sphere(0.19, 0.19, 0.19, u=14, v=10), M['sack'], (sx, sy, KZ + 1.6), smooth=True)
    for sg in (-1, 1):
        A('korkuluk_göz', bm_sphere(0.025, 0.025, 0.03, u=8, v=6), M['dark'], (sx + 0.17, sy + sg * 0.07, KZ + 1.65), smooth=True)
    if halk == 'duglumu':
        A('korkuluk_şapka', bm_sphere(0.26, 0.26, 0.16, hemi=True, u=16, v=8), M['hat'], (sx, sy, KZ + 1.72), smooth=True)
    else:
        A('korkuluk_şapka', bm_pyramid(0.22, 0.22, 0.4), M['hat'], (sx, sy, KZ + 1.92), bevel=0.01)
    if level >= 2:
        sack(M, (L_ / 2 - 0.3, D_ / 2 + 0.55, KZ), 0.3, 1.0)
        sack(M, (L_ / 2 - 0.9, D_ / 2 + 0.55, KZ), 1.0, 1.0)

def tree(M, halk, loc, s, rotz=0.0):
    r = empty('ağaç', loc, (0, 0, rotz), scale=s)
    A('ağaç_gövde', bm_cyl(0.2, 1.3, 14, r2=0.13), M['bark'], (0, 0, 0.65), smooth=True, parent=r)
    if halk == 'duglumu':     # yuvarlak taçlı
        A('taç', bm_sphere(0.95, 0.9, 0.85, u=20, v=12), M['leaf'], (0, 0, 1.9), smooth=True, parent=r)
        for dx, dy, dz, rr in ((0.55, 0.2, 1.6, 0.6), (-0.5, -0.3, 1.7, 0.62), (0.1, 0.5, 2.35, 0.55)):
            A('taç_küme', bm_sphere(rr, rr, rr * 0.9, u=16, v=10), M['leaf'], (dx, dy, dz), smooth=True, parent=r)
    else:                     # kat kat çam
        for i, (rr, hh, zz) in enumerate(((1.05, 1.1, 1.45), (0.82, 1.0, 2.1), (0.58, 0.95, 2.75))):
            A('çam_kat', bm_cyl(rr, hh, 16, r2=0.04), M['leaf2'], (0, 0, zz), smooth=True, parent=r)
    return r

def build_orman(M, halk, level):
    n = (3, 5, 7)[level - 1]
    pts = [(-0.4, 0.9, 1.1), (1.0, -0.6, 0.95), (-1.5, -0.9, 0.9), (0.4, 1.9, 0.85), (-1.9, 0.6, 0.8), (1.9, 1.2, 0.8), (0.3, -1.9, 0.75)]
    kaide(M, 5.6, 5.6)
    for i in range(n):
        x, y, s = pts[i]
        tree(M, halk, (x, y, KZ), s, 0.7 * i)
    # kütük: tek kök, yatan kütükler (kademe arttıkça yığın)
    A('kök', bm_cyl(0.3, 0.3, 18), M['bark'], (1.4, -1.3, KZ + 0.15), smooth=True, endmat=M['logend'])
    for i in range(level):
        log('yatan%d' % i, (2.0 - 0.0 * i, -0.2 + 0.0, KZ + 0.17 + (0.3 * (i // 2))), 0.16, 1.1, rot=(math.pi / 2, 0, 0.5 + 0.1 * i), M=M).location.y += 0.35 * (i % 2)

def rock(M, loc, s, rd, rot=0.0):
    if rd:
        A('kaya', bm_sphere(s * 1.1, s * 0.95, s * 0.75, u=18, v=12), M['stone'], (loc[0], loc[1], KZ + s * 0.45), (0, 0, rot), smooth=True)
    else:
        A('kaya', bm_pyramid(s * 1.0, s * 0.85, s * 1.2, top=0.5), M['stone'], (loc[0], loc[1], KZ + s * 0.6), (0, 0, rot), bevel=0.08)

def build_ocak(M, halk, level):
    rd = (halk == 'duglumu')
    kaide(M, 5.6, 5.6)
    A('çukur', bm_rrect(2.6, 2.2, 0.05, 0.5), M['dark'], (-0.4, 0.4, KZ + 0.02))
    rocks = [(-0.6, 0.4, 1.0), (0.9, 0.9, 0.7), (-1.6, -0.8, 0.65), (1.2, -0.9, 0.55), (-0.3, -1.6, 0.5), (1.9, 0.0, 0.5),
             (-1.9, 1.1, 0.6), (0.2, 1.8, 0.45), (-1.0, 1.6, 0.4)]
    n = (4, 6, 9)[level - 1]
    for i in range(n):
        x, y, s = rocks[i]
        rock(M, (x, y), s, rd, 0.6 * i)
    if level == 3:   # üst üste dizilmiş taş
        rock(M, (-0.6, 0.4), 0.6, rd, 0.5)
        A('kaya_üst', bm_box(0.5, 0.5, 0.5), M['stone'], (-0.6, 0.4, KZ + 1.35), (0.3, 0.2, 0.5), bevel=0.06)
    # kazma kayaya saplı
    A('kazma_sap', bm_box(0.06, 0.06, 1.2), M['wood_z'], (1.2, -0.9, KZ + 1.0), (0, 0.5, 0.3), bevel=0.01)
    A('kazma_baş', bm_box(0.7, 0.08, 0.1), M['metal'], (1.0, -0.88, KZ + 1.55), (0, 0.5, 0.3), bevel=0.012)
    if level >= 2:   # el arabası
        r = empty('araba', (1.6, -2.0, KZ), (0, 0, 0.5))
        A('araba_kasa', bm_box(0.9, 0.6, 0.3), M['wood_x'], (0, 0, 0.5), bevel=0.03, parent=r)
        A('araba_tekerlek', bm_cyl(0.28, 0.08, 18), M['wood_z'], (0.05, 0, 0.28), (math.pi / 2, 0, 0), smooth=True, parent=r)
        A('araba_sap', bm_box(0.8, 0.05, 0.05), M['wood_x'], (-0.8, 0.2, 0.5), parent=r)
        A('araba_sap', bm_box(0.8, 0.05, 0.05), M['wood_x'], (-0.8, -0.2, 0.5), parent=r)
        for i in range(3):
            A('araba_taş', bm_sphere(0.13, 0.12, 0.1, u=10, v=8), M['stone'], (-0.2 + 0.2 * i, 0.0, 0.7), smooth=True, parent=r)

def sheep(M, loc, rotz=0.0, s=1.0):
    r = empty('koyun', loc, (0, 0, rotz), scale=s)
    A('yün', bm_sphere(0.42, 0.32, 0.3, u=16, v=10), M['wool'], (0, 0, 0.46), smooth=True, parent=r)
    for dx, dz in ((0.2, 0.62), (-0.2, 0.6), (0, 0.66)):
        A('yün_küme', bm_sphere(0.26, 0.24, 0.22, u=12, v=8), M['wool'], (dx, 0, dz), smooth=True, parent=r)
    A('koyun_baş', bm_sphere(0.15, 0.13, 0.15, u=12, v=8), M['leather'], (0.5, 0, 0.5), smooth=True, parent=r)
    for sg in (-1, 1):
        A('koyun_kulak', bm_sphere(0.09, 0.03, 0.05, u=8, v=6), M['leather'], (0.46, sg * 0.15, 0.56), smooth=True, parent=r)
        A('koyun_göz', bm_sphere(0.025, 0.025, 0.03, u=8, v=6), M['white'], (0.63, sg * 0.06, 0.55), smooth=True, parent=r)
        for sx in (-0.2, 0.2):
            A('koyun_bacak', bm_cyl(0.045, 0.28, 8), M['dark'], (sx, sg * 0.13, 0.14), smooth=True, parent=r)
    return r

def build_agil(M, halk, level):
    w, d = (3.8, 3.2)[0] + 0.7 * (level - 1), 3.2 + 0.6 * (level - 1)
    kaide(M, w + 1.0, d + 1.0)
    A('ağıl_toprak', bm_rrect(w, d, 0.05, 0.3), M['dirt'], (0, 0, KZ + 0.01))
    h = 0.62
    fence(M, (-w / 2, -d / 2), (w / 2, -d / 2), h)
    fence(M, (w / 2, -d / 2), (w / 2, d / 2 - 1.1), h)
    fence(M, (-w / 2, d / 2), (-w / 2, -d / 2), h)
    # barınak: arka köşe, taşıyıcı dört direk + çatı (halk biçimi)
    bw = 1.9 + 0.3 * (level - 1)
    bx, by = -w / 2 + bw / 2 + 0.1, d / 2 - 0.85
    mat = M['plaster'] if level < 3 else M['stone']
    A('gövde_barınak', bm_rrect(bw, 1.5, 1.5, 0.3 if halk == 'duglumu' else 0), mat, (bx, by, KZ + 0.75), bevel=0.04)
    A('barınak_kapı', bm_box(0.08, 0.7, 0.95), M['dark'], (bx + bw / 2, by, KZ + 0.5))
    ztop = KZ + 1.5
    if halk == 'duglumu':
        A('kubbe_barınak', bm_sphere(bw * 0.58, 0.9, 0.8, hemi=True, u=24, v=12), M['roof'], (bx, by, ztop), smooth=True)
    else:
        A('piramit_barınak', bm_pyramid(bw * 0.58, 0.9, 1.4), M['roof'], (bx, by, ztop + 0.7), bevel=0.03)
    # koyunlar, saman, su teknesi
    ps = [(0.3, -0.3, 0.2), (1.1, 0.2, 2.6), (-0.4, 0.4, 4.0), (1.3, -0.8, 1.0), (-0.3, -0.8, 5.5)]
    for i in range(1 + 2 * (level - 1)):
        x, y, a = ps[i]
        sheep(M, (x, y, KZ), a, 1.0)
    t = trough(M, (w / 2 - 1.0, d / 2 - 0.5, KZ), 0.0)
    t.scale = (0.55, 0.55, 0.55)
    for i in range(level + 1):
        A('saman', bm_sphere(0.28, 0.25, 0.2, u=10, v=8), M['hide'] if False else M['wheat'], (-0.2 + 0.4 * i, d / 2 - 0.25, KZ + 0.15), smooth=True)

# ----------------------------------------------------------------- köy zemini ve çevresi (giriş ve köy zemini ortak)
def uv2xy(u, v):
    """Ekran ekseni (u sağ, v uzak) -> dünya x, y."""
    return (u - v) / math.sqrt(2), (u + v) / math.sqrt(2)

def cim_mat(name='çayır'):
    """Çim: büyük ölçekli yumuşak ton değişimi (yama yok) + orta ölçek leke + ince kabartı."""
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    N = m.node_tree.nodes
    L = m.node_tree.links.new
    N.clear()
    out = N.new('ShaderNodeOutputMaterial'); bs = N.new('ShaderNodeBsdfPrincipled')
    L(bs.outputs['BSDF'], out.inputs['Surface'])
    bs.inputs['Roughness'].default_value = 0.95
    tc = N.new('ShaderNodeTexCoord')
    def noise(scale, detail):
        n = N.new('ShaderNodeTexNoise'); n.inputs['Scale'].default_value = scale; n.inputs['Detail'].default_value = detail
        L(tc.outputs['Object'], n.inputs['Vector']); return n.outputs['Fac']
    def ramp(f, a, b):
        r = N.new('ShaderNodeValToRGB')
        r.color_ramp.elements[0].position = a; r.color_ramp.elements[1].position = b
        L(f, r.inputs['Fac']); return r.outputs['Color']
    def mix(f, a, b):
        n = _mix(N); L(f, n.inputs[0])
        for i, v in ((6, a), (7, b)):
            if isinstance(v, tuple):
                n.inputs[i].default_value = v
            else:
                L(v, n.inputs[i])
        return n.outputs[2]
    c = mix(ramp(noise(0.06, 2), 0.30, 0.70), hexc('#5b7a43'), hexc('#7c9b59'))
    c = mix(ramp(noise(0.35, 4), 0.38, 0.62), c, hexc('#6c8c49'))
    c = mix(ramp(noise(2.5, 6), 0.35, 0.65), c, hexc('#587a3f'))
    L(c, bs.inputs['Base Color'])
    bp = N.new('ShaderNodeBump'); bp.inputs['Strength'].default_value = 0.5; bp.inputs['Distance'].default_value = 0.05
    L(noise(30, 4), bp.inputs['Height']); L(bp.outputs['Normal'], bs.inputs['Normal'])
    return m

def yol(M, pts, rng, w=1.6, step=1.9):
    """Toprak yol: (x, y) noktalarından geçen, hafif dalgalı parçalar ve çakıl. Parça yönü yol yönündedir."""
    seg = []
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        n = max(1, int(math.hypot(x1 - x0, y1 - y0) / step))
        ang = math.atan2(y1 - y0, x1 - x0) - math.pi / 2
        for i in range(n):
            seg.append((x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n, ang))
    for k, (x, y, ang) in enumerate(seg):
        A('yol', bm_rrect(w + 0.25 * math.sin(k * 1.7), step * 2.1 + 0.6, 0.04, 0.3), M['dirt'], (x, y, 0.015 + 0.0006 * k),
          (0, 0, ang + 0.1 * math.sin(k * 0.8)), bevel=0.01)
        if rng.random() < 0.75:
            s = rng.uniform(0.05, 0.1)
            o = rng.uniform(-0.75, 0.75) * w / 1.6
            A('çakıl', bm_sphere(s * 1.4, s, s * 0.6, u=8, v=6), M['stone'],
              (x + o * math.cos(ang), y + o * math.sin(ang), 0.04 + 0.002 * k), (0, 0, rng.uniform(0, 3)), smooth=True)

def kaya(M, x, y, s, rot=0.0):
    A('kaya', bm_sphere(s * 1.1, s * 0.95, s * 0.75, u=18, v=12), M['stone'], (x, y, s * 0.4), (0, 0, rot), smooth=True)

def tutamlar(M, rng, n, sampler, ok):
    """Çim tutamı ve çiçek. sampler() -> (x, y); ok(x, y) -> None (reddet) ya da çiçeğe izin (bool)."""
    k = 0
    while k < n:
        x, y = sampler()
        fl = ok(x, y)
        if fl is None:
            continue
        h = rng.uniform(0.22, 0.42)
        A('tutam', bm_cyl(0.07, h, 5, r2=0.0), M['leaf'], (x, y, h / 2), (rng.uniform(-.25, .25), rng.uniform(-.25, .25), 0), smooth=True)
        if fl and rng.random() < 0.18:
            c = (M['vurgu'], M['blush'], M['white'])[rng.randrange(3)]
            A('çiçek', bm_sphere(0.07, 0.07, 0.06, u=8, v=6), c, (x + 0.12, y, h + 0.04), smooth=True)
        k += 1

# ----------------------------------------------------------------- zemin karosu
def ground_mat(road):
    m = bpy.data.materials.new('zemin_karo')
    m.use_nodes = True
    nt = m.node_tree; N = nt.nodes; L = nt.links.new
    N.clear()
    out = N.new('ShaderNodeOutputMaterial'); bs = N.new('ShaderNodeBsdfPrincipled')
    L(bs.outputs['BSDF'], out.inputs['Surface'])
    bs.inputs['Roughness'].default_value = 0.95
    tc = N.new('ShaderNodeTexCoord')
    sp = N.new('ShaderNodeSeparateXYZ'); L(tc.outputs['Object'], sp.inputs['Vector'])
    def mth(op, a=None, b=None, clamp=False):
        n = N.new('ShaderNodeMath'); n.operation = op; n.use_clamp = clamp
        for i, v in enumerate((a, b)):
            if v is None:
                continue
            if isinstance(v, (int, float)):
                n.inputs[i].default_value = v
            else:
                L(v, n.inputs[i])
        return n.outputs[0]
    ax, ay = mth('ABSOLUTE', sp.outputs['X']), mth('ABSOLUTE', sp.outputs['Y'])
    edge = mth('MULTIPLY', mth('MAXIMUM', ax, ay), 1 / 3.0)
    fade = mth('MULTIPLY', mth('SUBTRACT', 1.0, edge), 6.0, clamp=True)   # kenarda 0: komşu karo ile dikişsiz
    def noise(scale, detail=6.0):
        n = N.new('ShaderNodeTexNoise'); n.inputs['Scale'].default_value = scale; n.inputs['Detail'].default_value = detail
        L(tc.outputs['Object'], n.inputs['Vector']); return n.outputs['Fac']
    def mix(f, a, b):
        n = _mix(N); L(f, n.inputs[0])
        for i, v in ((6, a), (7, b)):
            if isinstance(v, tuple):
                n.inputs[i].default_value = v
            else:
                L(v, n.inputs[i])
        return n.outputs[2]
    gd, gl = hexc('#5d7a42'), hexc('#7d9a58')
    g = mix(noise(1.1), gd, gl)
    g = mix(mth('MULTIPLY', noise(14, 4), 0.5), g, hexc('#4c6a38'))
    gmean = hexc('#6b8a4d')
    col = mix(fade, gmean, g)
    if road:
        dn = noise(5)
        v = mth('ADD', ay, mth('MULTIPLY', mth('SUBTRACT', dn, 0.5), mth('MULTIPLY', fade, 0.7)))
        rp = N.new('ShaderNodeValToRGB')
        rp.color_ramp.elements[0].position = 0.65; rp.color_ramp.elements[0].color = (1, 1, 1, 1)
        rp.color_ramp.elements[1].position = 0.95; rp.color_ramp.elements[1].color = (0, 0, 0, 1)
        L(v, rp.inputs['Fac'])
        vo = N.new('ShaderNodeTexVoronoi'); vo.inputs['Scale'].default_value = 7.0
        L(tc.outputs['Object'], vo.inputs['Vector'])
        dirt = mix(mth('MULTIPLY', vo.outputs['Distance'], 0.9), hexc('#8a7050'), hexc('#a58a68'))
        dirt = mix(mth('MULTIPLY', noise(3), 0.8), dirt, hexc('#74603f'))
        dirt = mix(fade, hexc('#82694a'), dirt)
        col = mix(rp.outputs['Color'], col, dirt)
    L(col, bs.inputs['Base Color'])
    hh = mth('ADD', mth('MULTIPLY', noise(30, 3), fade), mth('MULTIPLY', mth('SUBTRACT', 1.0, fade), 0.5))
    bp = N.new('ShaderNodeBump'); bp.inputs['Strength'].default_value = 0.5; bp.inputs['Distance'].default_value = 0.05
    L(hh, bp.inputs['Height']); L(bp.outputs['Normal'], bs.inputs['Normal'])
    return m

def build_zemin(road):
    me = bpy.data.meshes.new('karo')
    bm = bm_box(CELL + 0.1, CELL + 0.1, 0.02)     # hafif taşma: komşu karoyla aralık kalmaz
    bm.to_mesh(me); bm.free()
    me.materials.append(ground_mat(road))
    ob = bpy.data.objects.new('karo', me)
    bpy.context.scene.collection.objects.link(ob)
    ob.location = (0, 0, -0.01)

# ----------------------------------------------------------------- dışa aktarım
def render_png(sc, png):
    sc.render.image_settings.file_format = 'PNG'
    sc.render.image_settings.color_mode = 'RGBA'
    sc.render.image_settings.color_depth = '8'
    sc.render.filepath = png
    t = time.time()
    bpy.ops.render.render(write_still=True)
    return time.time() - t

def load_arr(png):
    img = bpy.data.images.load(png)
    img.alpha_mode = 'CHANNEL_PACKED'
    w, h = img.size
    a = np.empty(w * h * 4, dtype=np.float32)
    img.pixels.foreach_get(a)
    bpy.data.images.remove(img)
    return a.reshape(h, w, 4)

def down(a, f):
    h, w, _ = a.shape
    b = a.reshape(h // f, f, w // f, f, 4)
    al = b[..., 3:4]
    s = al.sum(axis=(1, 3))
    rgb = (b[..., :3] * al).sum(axis=(1, 3)) / np.maximum(s, 1e-6)
    alo = al.mean(axis=(1, 3))
    return np.concatenate([rgb, alo], axis=2)

def gray(a):
    c = a[..., :3]
    lin = np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
    y = lin[..., 0] * 0.2126 + lin[..., 1] * 0.7152 + lin[..., 2] * 0.0722
    g = np.where(y <= 0.0031308, y * 12.92, 1.055 * np.power(np.maximum(y, 0), 1 / 2.4) - 0.055)
    o = a.copy()
    o[..., 0] = o[..., 1] = o[..., 2] = g
    return o

def save_arr(sc, a, path, fmt='WEBP', q=82, alpha=True):
    h, w, _ = a.shape
    img = bpy.data.images.new('cikti', w, h, alpha=True)
    img.alpha_mode = 'CHANNEL_PACKED'
    img.colorspace_settings.name = 'sRGB'
    img.pixels.foreach_set(np.ascontiguousarray(a, dtype=np.float32).ravel())
    s = sc.render.image_settings
    s.file_format = fmt
    s.color_mode = 'RGBA'
    if fmt == 'WEBP':
        s.quality = q
    if not alpha:
        s.color_mode = 'RGB'
    img.save_render(path, scene=sc)
    bpy.data.images.remove(img)
    return os.path.getsize(path)

COOL = (0.20, 0.26, 0.42)    # gölge rengi (sRGB): soğuk mavi-mor

def cool_shadow(a):
    """Gölge yakalayıcının siyah gölgesini soğuk tona çevir (alfa korunur)."""
    m = (a[..., 3] < 0.985) & (a[..., 3] > 0.02) & (a[..., :3].max(axis=2) < 0.05)
    a[m, 0], a[m, 1], a[m, 2] = COOL
    return a

def measure_faces(sc, co, a, res):
    """Sol yüz (-y), sağ yüz (+x), çatı: ışın izleyerek piksel sınıfla, görüntüden ortalama gri ve renk al."""
    bpy.context.view_layer.update()
    dg = bpy.context.evaluated_depsgraph_get()
    Rm = co.matrix_world.to_3x3()
    right, up, fwd = Rm @ Vector((1, 0, 0)), Rm @ Vector((0, 1, 0)), Rm @ Vector((0, 0, -1))
    W, H = res
    sel = {'sol': [], 'sag': [], 'cati': []}
    for py in range(0, H, 6):
        for px in range(0, W, 6):
            u = (px + 0.5) / W - 0.5
            v = 0.5 - (py + 0.5) / H
            o = co.location + right * (u * co.data.ortho_scale) + up * (v * co.data.ortho_scale * H / W)
            hit, loc, nor, idx, ob, mw = sc.ray_cast(dg, o, fwd, distance=300)
            if not hit:
                continue
            n = ob.name
            if n.startswith('gövde') and not n.startswith('gövde_'):
                if nor.y < -0.9:
                    sel['sol'].append((px, py))
                elif nor.x > 0.9:
                    sel['sag'].append((px, py))
            elif n.startswith(('kubbe', 'piramit')) and 'barınak' not in n:
                sel['cati'].append((px, py))
    out = {}
    for k, pts in sel.items():
        if len(pts) < 20:
            continue
        px = np.array([p[0] for p in pts]); py = np.array([p[1] for p in pts])
        rgb = a[H - 1 - py, px, :]
        g = gray(rgb.reshape(-1, 1, 4))[..., 0].mean()
        m = rgb[:, :3].mean(axis=0)
        out[k] = {'gri': round(float(g), 3), 'rgb': [round(float(x), 3) for x in m], 'piksel': len(pts)}
    if 'sol' in out and 'sag' in out and 'cati' in out:
        g = sorted([out['sol']['gri'], out['sag']['gri'], out['cati']['gri']])
        out['en_az_fark'] = round(min(g[1] - g[0], g[2] - g[1]), 3)
    if 'sol' in out and 'sag' in out:
        r, b = out['sag']['rgb'][0], out['sag']['rgb'][2]
        rl, bl = out['sol']['rgb'][0], out['sol']['rgb'][2]
        out['golge_mavi_oran'] = round(b / max(r, 1e-6), 3)       # gölgeli (sağ) yüz b/r
        out['isikli_mavi_oran'] = round(bl / max(rl, 1e-6), 3)    # ışıklı (sol) yüz b/r
    out['golge_zemin_rgb'] = [round(c, 3) for c in COOL]
    return out

def taban_px(sc, co, res):
    from bpy_extras.object_utils import world_to_camera_view
    bpy.context.view_layer.update()
    p = world_to_camera_view(sc, co, Vector((0, 0, 0)))
    return p.x * res[0], (1 - p.y) * res[1]

def export_tile(sc, name, a):
    res = {}
    for suf, f in (('@2x', 3), ('@1x', 6)):
        res[suf] = save_arr(sc, down(a, f), os.path.join(OUT, name + suf + '.webp'))
    return res

def export(sc, name, a):
    res = {}
    for suf, f in (('@2x', 3), ('@1x', 6), ('-64', 12)):
        d = down(a, f)
        res[suf] = save_arr(sc, d, os.path.join(OUT, name + suf + '.webp'))
        if suf == '-64':
            res['-64-gri'] = save_arr(sc, gray(d), os.path.join(OUT, name + '-64-gri.webp'))
    return res

def update_manifest(name, info):
    p = os.path.join(OUT, 'manifest.json')
    d = {}
    if os.path.exists(p):
        with open(p, 'r', encoding='utf-8') as f:
            d = json.load(f)
    d[name] = info
    with open(p, 'w', encoding='utf-8') as f:
        json.dump(d, f, ensure_ascii=False, indent=1, sort_keys=True)

def probe():
    print('PROBE blender', bpy.app.version_string)
    en = [e.identifier for e in bpy.types.ImageFormatSettings.bl_rna.properties['file_format'].enum_items]
    print('PROBE formatlar', en)
    sc = bpy.context.scene
    print('PROBE freestyle', hasattr(sc.render, 'use_freestyle'),
          'compositor_node_group', hasattr(sc, 'compositing_node_group'), 'use_nodes', hasattr(sc, 'use_nodes'))

# ----------------------------------------------------------------- işler
def build_any(M, halk, level, tur):
    """Bina türüne göre sahneyi kurar (tek kapı: run_job ve kaon_koy.py kullanır)."""
    extra = {}
    if tur == 'demirhane':
        extra.update(build_demirhane(M, halk, level))
        recenter((1.0, -1.0, KZ))
        kaide(M, 7.4, 7.0, (1.8, -0.8))
    else:
        {'tarla': build_tarla, 'orman': build_orman, 'ocak': build_ocak, 'agil': build_agil}.get(
            tur, lambda M_, h_, l_: build_bina(M_, h_, l_, tur))(M, halk, level)
    return extra

def run_job(job):
    parts = job.split(':')
    kind, halk = parts[0], parts[1] if len(parts) > 1 else 'duglumu'
    tur = parts[3] if len(parts) > 3 else 'demirhane'
    extra = {}
    if kind == 'bina':
        level = int(parts[2])
        name = '%s-%s-s%d' % (tur, halk, level)
        res = (768, 960)
    elif kind == 'zemin':
        name = 'zemin-%s' % halk          # cimen, yol
        res = (480, 240)
    elif kind == 'isci':
        name = 'isci-%s' % halk
        res = (768, 768)
    else:
        name = 'ortam-%s' % halk       # halk alanı ortam adı: odun, tekne
        res = (768, 768)
    sc, co = setup(OPT['samples'], res)
    M = make_mats(halk if kind in ('bina', 'isci') else 'duglumu')
    if kind != 'zemin':
        shadow_catcher(M)
    if kind == 'bina':
        extra.update(build_any(M, halk, level, tur))
        aim(co, ORTHO, (0, 0, (TABAN_Y3 - res[1] / 2) / (math.sin(math.radians(60)) * res[0] / ORTHO)))
    elif kind == 'zemin':
        build_zemin(halk == 'yol')
        aim(co, CELL * math.sqrt(2), (0, 0, 0))
    elif kind == 'isci':
        extra.update(measure_worker(worker(M, halk, (0, 0, 0), 0.0)))
        aim(co, OPT['ortho'] or 3.4, (0, 0, 0.95))
    else:
        if halk == 'odun':
            log_pile(M, (0, 0, 0), 0.0)
        else:
            trough(M, (0, 0, 0), 0.0)
        aim(co, OPT['ortho'] or 3.6, (0, 0, 0.35))
    tp = taban_px(sc, co, res)
    png = os.path.join(TMP, name + '.png')
    secs = render_png(sc, png)
    a = load_arr(png)
    if kind != 'zemin':
        a = cool_shadow(a)
    if kind == 'bina':
        m = measure_faces(sc, co, a, res)
        if len(m) > 1:
            extra['yuz_olcum'] = m
    sizes = export_tile(sc, name, a) if kind == 'zemin' else export(sc, name, a)
    f = 3 if kind != 'zemin' else 3
    info = {
        'blender': bpy.app.version_string, 'motor': 'CYCLES', 'cihaz': 'CPU',
        'ornek': OPT['samples'], 'gurultu_giderici': 'OPENIMAGEDENOISE', 'tohum': SEED,
        'betik': SCRIPT_NAME, 'render_suresi_sn': round(secs, 1),
        'boyut_3x': list(res), 'dosya_bayt': sizes,
        'tarih': time.strftime('%Y-%m-%d'),
        'taban_px': [round(tp[0] / 6), round(tp[1] / 6)],          # @1x piksel
        'taban_px_2x': [round(tp[0] / 3), round(tp[1] / 3)],
    }
    if kind == 'zemin':
        info['hucre_birim'] = CELL
        info['boyut_1x'] = [res[0] // 6, res[1] // 6]
    if extra:
        info['olcum'] = extra
    update_manifest(name, info)
    print('JOB OK', name, 'sn=%.1f' % secs, sizes, 'taban3x=%.1f,%.1f' % tp, json.dumps(extra, ensure_ascii=False))

def sheet(names):
    sc, co = setup(8, (64, 64))
    bg = np.array([0.80, 0.78, 0.66, 1.0], dtype=np.float32)
    cells = []
    for n in names:
        a = load_arr(os.path.join(TMP, n + '.png'))
        cells.append(a)
    h3, w3, _ = cells[0].shape
    def over(a):
        al = a[..., 3:4]
        return np.concatenate([a[..., :3] * al + bg[:3] * (1 - al), np.ones_like(al)], axis=2)
    big = [over(down(a, 3)) for a in cells]
    small = [over(down(a, 12)) for a in cells]
    smallg = [over(gray(down(a, 12))) for a in cells]
    W = len(big) * 256
    top = np.concatenate(big, axis=1)
    pad = np.tile(bg, (80, 256, 1)).astype(np.float32)
    def row(cs):
        r = []
        for c in cs:
            canvas = np.tile(bg, (80, 256, 1)).astype(np.float32)
            canvas[:, 96:96 + 64] = c
            r.append(canvas)
        return np.concatenate(r, axis=1)
    img = np.concatenate([top, row(small), row(smallg)], axis=0)
    save_arr(sc, img, os.path.join(TMP, 'levha.png'), 'PNG')
    print('SHEET OK')

probe()
if OPT['sheet']:
    sheet(OPT['sheet'])
for j in OPT['jobs']:
    run_job(j)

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
    L(gm.outputs[2], bs.inputs['Base Color'])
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
    M['roof'] = proc('çatı', hexc(P['cati'], 1.25), 'cells', 2.6, (1, 1, 1.7), 0.2, 0.7, 0.7, edge=0.10)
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
    bg.inputs['Color'].default_value = (0.60, 0.72, 0.95, 1)
    bg.inputs['Strength'].default_value = 0.95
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
    H = empty('baş', (0, 0, 1.0), (math.radians(-9), 0, 0), parent=R, scale=1.3)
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
    z0 = 0.5 if level == 3 else 0.0            # S3: taş temel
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
    ch = 5.3 if level < 3 else 7.9
    cmat = M['brick'] if level < 3 else M['stone']
    if rd:
        A('baca', bm_cyl(0.5, ch, 28), cmat, (cx, cy, ch / 2), smooth=True, bevel=0.03)
        A('baca_bant', bm_cyl(0.53, 0.28, 28), M['ana'], (cx, cy, ch - 0.7), smooth=True, bevel=0.02)
        A('baca_ağız', bm_cyl(0.6, 0.16, 28), M['metal'], (cx, cy, ch + 0.05), smooth=True, bevel=0.02)
    else:
        A('baca', bm_box(0.95, 0.95, ch), cmat, (cx, cy, ch / 2), bevel=0.04)
        A('baca_bant', bm_box(1.0, 1.0, 0.28), M['ana'], (cx, cy, ch - 0.7), bevel=0.02)
        A('baca_ağız', bm_box(1.15, 1.15, 0.16), M['metal'], (cx, cy, ch + 0.05), bevel=0.02)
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
    worker(M, halk, (2.75, 1.35, 0.0), 0.0)
    log_pile(M, (2.3, 4.2, 0.0), 0.0)
    trough(M, (1.2, -3.6, 0.0), 0.0)
    # kapıya göre boyut sınaması (ölçek bozuk eşya yakalamak için)
    print('OLCEK kapi=%.2f ors_toplam_yukseklik=%.2f isci_boy~%.2f' % (DOOR_H, 0.8, 1.68))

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

def save_arr(sc, a, path, fmt='WEBP', q=82):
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
    img.save_render(path, scene=sc)
    bpy.data.images.remove(img)
    return os.path.getsize(path)

def export(sc, name, png):
    a = load_arr(png)
    h3, w3, _ = a.shape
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
def run_job(job):
    parts = job.split(':')
    kind, halk = parts[0], parts[1] if len(parts) > 1 else 'duglumu'
    if kind == 'bina':
        level = int(parts[2])
        name = 'demirhane-%s-s%d' % (halk, level)
        res = (768, 960)
    elif kind == 'isci':
        name = 'isci-%s' % halk
        res = (768, 768)
    else:
        name = 'ortam-%s' % halk       # halk alanı ortam adı: odun, tekne
        res = (768, 768)
    sc, co = setup(OPT['samples'], res)
    M = make_mats(halk if kind != 'ortam' else 'duglumu')
    shadow_catcher(M)
    if kind == 'bina':
        build_demirhane(M, halk, level)
        aim(co, OPT['ortho'] or 12.5, (0.6, 0.24, 2.5 + (1.2 if level == 3 else 0.0)))
    elif kind == 'isci':
        worker(M, halk, (0, 0, 0), 0.0)
        aim(co, OPT['ortho'] or 3.4, (0, 0, 0.95))
    else:
        if halk == 'odun':
            log_pile(M, (0, 0, 0), 0.0)
        else:
            trough(M, (0, 0, 0), 0.0)
        aim(co, OPT['ortho'] or 3.6, (0, 0, 0.35))
    png = os.path.join(TMP, name + '.png')
    secs = render_png(sc, png)
    sizes = export(sc, name, png)
    update_manifest(name, {
        'blender': bpy.app.version_string, 'motor': 'CYCLES', 'cihaz': 'CPU',
        'ornek': OPT['samples'], 'gurultu_giderici': 'OPENIMAGEDENOISE', 'tohum': SEED,
        'betik': SCRIPT_NAME, 'render_suresi_sn': round(secs, 1),
        'boyut_3x': list(res), 'dosya_bayt': sizes,
        'tarih': time.strftime('%Y-%m-%d'),
    })
    print('JOB OK', name, 'sn=%.1f' % secs, sizes)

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

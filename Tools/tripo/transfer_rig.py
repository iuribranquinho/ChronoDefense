"""blender -b --factory-startup -P xfer.py -- rig_denso.glb leve.glb saida.glb
Passa esqueleto e pesos da malha densa com rig para a malha leve."""
import bpy, sys
from mathutils import Vector
rig, low, dst = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=rig)
arm = next(o for o in bpy.data.objects if o.type == 'ARMATURE')
hi = max((o for o in bpy.data.objects if o.type == 'MESH' and o.vertex_groups), key=lambda o: len(o.data.vertices))
print('OSSOS', len(arm.data.bones), 'VERTS', len(hi.data.vertices), 'GRUPOS', len(hi.vertex_groups))
before = set(bpy.data.objects)
bpy.ops.import_scene.gltf(filepath=low)
lo = next(o for o in set(bpy.data.objects) - before if o.type == 'MESH')


def wbox(o):
    ps = [o.matrix_world @ v.co for v in o.data.vertices]
    return [Vector([f(p[i] for p in ps) for i in range(3)]) for f in (min, max)]


h, l = wbox(hi), wbox(lo)
print('BBOX hi', h, 'lo', l)
s = (h[1] - h[0]).z / (l[1] - l[0]).z
off = (h[0] + h[1]) / 2 - (l[0] + l[1]) / 2 * s
print('ESCALA', s, 'OFFSET', off, 'dims', h[1] - h[0], (l[1] - l[0]) * s)
W = lo.matrix_world.copy()
hi_inv = hi.matrix_world.inverted()
for v in lo.data.vertices:
    v.co = hi_inv @ ((W @ v.co) * s + off)
lo.parent = None
lo.matrix_world = hi.matrix_world.copy()
bpy.context.view_layer.update()
print('BBOX lo alinhada', wbox(lo))
for g in hi.vertex_groups:
    lo.vertex_groups.new(name=g.name)
bpy.ops.object.select_all(action='DESELECT')
lo.select_set(True)
bpy.context.view_layer.objects.active = lo
m = lo.modifiers.new('dt', 'DATA_TRANSFER')
m.object = hi
m.use_vert_data = True
m.data_types_verts = {'VGROUP_WEIGHTS'}
m.vert_mapping = 'POLYINTERP_NEAREST'
m.layers_vgroup_select_src = 'ALL'
m.layers_vgroup_select_dst = 'NAME'
bpy.ops.object.modifier_apply(modifier='dt')
bpy.ops.object.vertex_group_limit_total(group_select_mode='ALL', limit=4)
bpy.ops.object.vertex_group_normalize_all(group_select_mode='ALL', lock_active=False)
sem = [v.index for v in lo.data.vertices if sum(g.weight for g in v.groups) < 0.99]
print('SEM PESO', len(sem))
mw = lo.matrix_world.copy()
lo.parent = arm
lo.matrix_world = mw
lo.modifiers.new('Armature', 'ARMATURE').object = arm
lo.name = lo.data.name = 'HER_01_Krog'
bpy.data.objects.remove(hi)
bpy.ops.object.select_all(action='DESELECT')
lo.select_set(True)
arm.select_set(True)
o = arm
while o.parent:
    o = o.parent
    o.select_set(True)
bpy.ops.export_scene.gltf(filepath=dst, export_format='GLB', use_selection=True, export_image_format='AUTO', export_animations=False, export_skins=True, export_influence_nb=4)
print('SALVO')

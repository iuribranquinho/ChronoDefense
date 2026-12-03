# Converte um .glb do Tripo em FBX pronto para subir no Mixamo (com a textura embutida).
#   python glb_para_mixamo.py <entrada.glb> <saida.fbx>        (precisa de: pip install bpy)
# Funciona com modelo com esqueleto (rig Mixamo do Tripo: o Mixamo reaproveita) ou sem (o Mixamo põe o dele;
# nesse caso o modelo tem de estar em T-pose, de frente). Usado para HER_01_Krog e HER_02_Gara (30/11).
import sys
import bpy

src, dst = sys.argv[-2], sys.argv[-1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=src)
objs = list(bpy.data.objects)

# malhas soltas sem pesos num modelo com esqueleto (sobras do Tripo) atrapalham o Mixamo
has_arm = any(o.type == 'ARMATURE' for o in objs)
if has_arm:
    for o in [o for o in objs if o.type == 'MESH' and not o.vertex_groups]:
        bpy.data.objects.remove(o, do_unlink=True)

# aplica escala e rotação do nó raiz em tudo (o glTF vem com Y para cima e a raiz girada)
bpy.ops.object.select_all(action='SELECT')
for o in bpy.data.objects:
    if o.parent is None:
        bpy.context.view_layer.objects.active = o
bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)

bpy.ops.file.pack_all()
meshes = [o for o in bpy.data.objects if o.type == 'MESH']
print('malhas', [(o.name, tuple(round(v, 3) for v in o.dimensions)) for o in meshes], 'esqueleto', has_arm)
bpy.ops.export_scene.fbx(filepath=dst, use_selection=False, apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL',
                         add_leaf_bones=False, path_mode='COPY', embed_textures=True, bake_anim=False,
                         axis_forward='-Z', axis_up='Y')
print('ok', dst)

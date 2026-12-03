"""blender -b --factory-startup -P reduce_bake.py -- src.glb dst.glb faces size
Decima uma malha sem skin e assa base color + normal + ORM da malha densa."""
import bpy,sys
src,dst,faces,size=sys.argv[sys.argv.index('--')+1:];faces=int(faces);size=int(size)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=src)
ms=[o for o in bpy.data.objects if o.type=='MESH']
bpy.ops.object.select_all(action='DESELECT')
for o in ms:o.select_set(True)
bpy.context.view_layer.objects.active=ms[0]
if len(ms)>1:bpy.ops.object.join()
hi=bpy.context.view_layer.objects.active;hi.name='hi'
bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.mesh.remove_doubles(threshold=1e-5);bpy.ops.object.mode_set(mode='OBJECT')
lo=hi.copy();lo.data=hi.data.copy();lo.name='Krog';bpy.context.collection.objects.link(lo)
bpy.ops.object.select_all(action='DESELECT');lo.select_set(True);bpy.context.view_layer.objects.active=lo
m=lo.modifiers.new('d','DECIMATE');m.ratio=faces/len(lo.data.polygons);m.use_collapse_triangulate=True
bpy.ops.object.modifier_apply(modifier='d')
# solta pedacinhos? so informa
print('LO faces',len(lo.data.polygons),'verts',len(lo.data.vertices))
while lo.data.uv_layers:lo.data.uv_layers.remove(lo.data.uv_layers[0])
lo.data.uv_layers.new(name='UVMap')
bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.mesh.normals_make_consistent(inside=False)
bpy.ops.uv.smart_project(angle_limit=1.15,island_margin=0.004);bpy.ops.object.mode_set(mode='OBJECT')
bpy.ops.object.shade_smooth()
try:bpy.ops.object.shade_smooth_by_angle(angle=0.9)
except Exception as e:print(e)
# material alvo
mat=bpy.data.materials.new('Krog_Mat');mat.use_nodes=True;nt=mat.node_tree
lo.data.materials.clear();lo.data.materials.append(mat)
imgs={}
for n,cs in(('Albedo','sRGB'),('Normal','Non-Color'),('ORM','Non-Color')):
    im=bpy.data.images.new('Krog_'+n,size,size);im.colorspace_settings.name=cs;nd=nt.nodes.new('ShaderNodeTexImage');nd.image=im;imgs[n]=nd
sc=bpy.context.scene;sc.render.engine='CYCLES';sc.cycles.device='CPU';sc.cycles.samples=4
b=sc.render.bake;b.use_selected_to_active=True;b.cage_extrusion=0.02;b.max_ray_distance=0.05;b.margin=8
hm=hi.data.materials[0];hn=hm.node_tree;bs=next(n for n in hn.nodes if n.type=='BSDF_PRINCIPLED');out=next(n for n in hn.nodes if n.type=='OUTPUT_MATERIAL')
em=hn.nodes.new('ShaderNodeEmission')
def find(sock):
    while sock.is_linked:
        n=sock.links[0].from_node
        if n.type=='TEX_IMAGE':return n
        sock=n.inputs[0] if n.type!='NORMAL_MAP' else n.inputs['Color']
bc=find(bs.inputs['Base Color']);mr=find(bs.inputs['Roughness']);print('tex',bc and bc.image.name,mr and mr.image.name)
bpy.ops.object.select_all(action='DESELECT');hi.select_set(True);lo.select_set(True);bpy.context.view_layer.objects.active=lo
def bake(n,t):
    nt.nodes.active=imgs[n];bpy.ops.object.bake(type=t)
bake('Normal','NORMAL')
hn.links.new(em.outputs[0],out.inputs['Surface'])
hn.links.new(bc.outputs[0],em.inputs[0]);bake('Albedo','EMIT')
if mr:hn.links.new(mr.outputs[0],em.inputs[0]);bake('ORM','EMIT')
t=next(n for n in nt.nodes if n.type=='BSDF_PRINCIPLED');L=nt.links.new
L(imgs['Albedo'].outputs[0],t.inputs['Base Color'])
nm=nt.nodes.new('ShaderNodeNormalMap');L(imgs['Normal'].outputs[0],nm.inputs['Color']);L(nm.outputs[0],t.inputs['Normal'])
if mr:
    sp=nt.nodes.new('ShaderNodeSeparateColor');L(imgs['ORM'].outputs[0],sp.inputs[0]);L(sp.outputs[1],t.inputs['Roughness']);L(sp.outputs[2],t.inputs['Metallic'])
for n in imgs.values():n.image.pack()
bpy.ops.object.select_all(action='DESELECT');lo.select_set(True)
bpy.ops.export_scene.gltf(filepath=dst,export_format='GLB',use_selection=True,export_image_format='JPEG',export_jpeg_quality=92,export_tangents=False)
print('SALVO')

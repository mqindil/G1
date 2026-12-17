"""Offline customer view of the packed Market and the StreetDetails counter.
Run from GrowingStreetUnity with blender -b --python-exit-code 1 -P ArtSource/Checks/MarketReview.py.
No Unity materials, actors or camera are simulated.
"""
import bpy, gzip, struct
from pathlib import Path
from mathutils import Vector
from math import radians
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.render.engine='CYCLES'
scene.cycles.samples=16
scene.cycles.use_denoising=False
scene.render.resolution_x=960
scene.render.resolution_y=840
scene.world=bpy.data.worlds.new('Studio')
scene.world.color=(.48,.54,.59)
with gzip.open('Assets/Resources/Maadi/Boulevard.bytes') as stream:
    magic,count=struct.unpack('<4sH',stream.read(6))
    assert magic==b'MAD1'
    for _ in range(count):
        name=stream.read(stream.read(1)[0])
        n,t=struct.unpack('<HI',stream.read(6))
        points=stream.read(12*n)
        faces=stream.read(2*t)
        if name==b'Market':break
    else:raise ValueError('Missing Market')
v=list(struct.iter_unpack('<3h3b3B',points))
tri=list(struct.iter_unpack('<3H',faces))
assert len(v)==n and len(tri)*3==t and max(map(max,tri))<n
mesh=bpy.data.meshes.new('Market')
mesh.from_pydata([(-x/4000,-z/4000,y/4000) for x,y,z,*_ in v],[],[f[::-1] for f in tri])
mesh.update()
assert min(f.area for f in mesh.polygons)>0
scene.collection.objects.link(bpy.data.objects.new('Market',mesh))
def tint(rgb):return (*[(x/255)**2.2 for x in rgb],1)
colors=mesh.color_attributes.new('Color','FLOAT_COLOR','POINT')
for i,p in enumerate(v):colors.data[i].color=tint(p[-3:])
mat=bpy.data.materials.new('Market')
mat.use_nodes=True
mesh.materials.append(mat)
nodes=mat.node_tree.nodes
mat.node_tree.links.new(nodes.new('ShaderNodeVertexColor').outputs[0],nodes.get('Principled BSDF').inputs['Base Color'])
def block(x,y,z,w,h,d,c,angle=0):
    bpy.ops.mesh.primitive_cube_add(size=1,location=(-x,-z,y))
    ob=bpy.context.object
    ob.scale=(w,d,h)
    ob.rotation_euler.x=radians(angle)
    m=bpy.data.materials.get(c) or bpy.data.materials.new(c)
    m.diffuse_color=tint(bytes.fromhex(c))
    ob.data.materials.append(m)
block(0,.408,0,2.76,.816,.92,'A36943')
block(0,2.432,-.31,2.76,.083,.115,'855236')
for j in range(5):block(0,.106+.15*j,.465,2.69,.128,.034,'AE7245' if j%2 else 'BC8150')
for side in (-1,1):block(side*1.29,1.23,-.31,.092,2.46,.092,'855236')
for j in range(-5,6):
    c='FFF2D4' if j%2 else 'E6AE52'
    block(.266*j,2.34,.27,.266,.044,1.78,c,12)
    block(.266*j,2.061,1.13,.266,.198,.043,c)
block(0,-.05,0,60,.1,60,'EAD8BB')
def aim(ob):ob.rotation_euler=(Vector((0,0,1.47))-ob.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.light_add(type='AREA',location=(-3,-4,5))
key=bpy.context.object
key.data.energy=520
key.data.size=3
aim(key)
bpy.ops.object.camera_add(location=(.6,-6.6,1.1))
scene.camera=bpy.context.object
scene.camera.data.lens=52
aim(scene.camera)
scene.render.image_settings.file_format='JPEG'
scene.render.image_settings.quality=92
scene.render.filepath=str(Path('../docs/validation/market-blender.jpg').resolve())
bpy.ops.render.render(write_still=True)

"""Offline Blender review. Read deployed sections on simplified villa shells, no Unity lighting."""
sections={}
def tint(rgb):return (*[(x/255)**2.2 for x in rgb],1)
import bpy, gzip, struct
from pathlib import Path
from mathutils import Vector
from math import radians
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.render.engine='CYCLES'
scene.cycles.samples=16
scene.cycles.use_denoising=False
scene.render.resolution_x=1200
scene.render.resolution_y=650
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
        name=name.decode()
        if name not in {'Shutters','Sunshade','Loggia','Veranda','Fanlight','Porch','Kilim'}:continue
        v=list(struct.iter_unpack('<3h3b3B',points))
        tri=list(struct.iter_unpack('<3H',faces))
        assert len(v)==n and len(tri)*3==t and max(map(max,tri))<n
        mesh=bpy.data.meshes.new(name)
        mesh.from_pydata([(-x/4000,-z/4000,y/4000) for x,y,z,*_ in v],[],[f[::-1] for f in tri])
        mesh.update()
        assert min(f.area for f in mesh.polygons)>0
        sections[name]=mesh
        colors=mesh.color_attributes.new('Color','FLOAT_COLOR','POINT')
        for i,p in enumerate(v):colors.data[i].color=tint(p[-3:])
        mat=bpy.data.materials.new(name)
        mat.use_nodes=True
        mesh.materials.append(mat)
        nodes=mat.node_tree.nodes
        mat.node_tree.links.new(nodes.new('ShaderNodeVertexColor').outputs[0],nodes.get('Principled BSDF').inputs['Base Color'])
def block(x,y,z,w,h,d,c,angle=0):
    bpy.ops.mesh.primitive_cube_add(size=1,location=(offset-x*1.13,-z*1.09,y*1.18))
    ob=bpy.context.object
    ob.scale=(w*1.13,d*1.09,h*1.18)
    ob.rotation_euler.x=radians(angle)
    m=bpy.data.materials.get(c) or bpy.data.materials.new(c)
    m.diffuse_color=tint(bytes.fromhex(c))
    ob.data.materials.append(m)
def place(name,h=0):
    ob=bpy.data.objects.new(name,sections[name])
    scene.collection.objects.link(ob)
    ob.location=(offset,0,h*1.18)
    ob.scale=(1.13,1.09,1.18)

offset=0
block(0,-.05,0,60,.1,60,'EAD8BB')
for offset in (-3.4,3.4):
    block(0,2.45,0,5.3,4.9,4,'E0C59E' if offset<0 else 'EBD6B9')
    block(0,4.9,0,5.56,.22,4.26,'EEDDCA')
    block(0,5.11,1.92,5.15,.34,.14,'EFDFC3')
    block(0,5.31,1.92,5.25,.07,.21,'D7C29E')
    for side in (-1,1):
        block(side*2.48,2.45,2.048,.245,4.9,.125,'EFDFC3')
        block(side*.58,1.05,2.085,.112,2.1,.14,'EFDFC3')
        block(side*.225,1.05,2.106,.35,1.42,.045,'275952')
        block(side*1.615,.18,2.04,1.97,.36,.13,'C0A384')
    block(0,.99,2.04,1.02,1.98,.09,'367066')
    block(0,.09,2.3,1.42,.18,.65,'D0BB9D')
    block(0,2.45,2.03,5.35,.13,.16,'EEDDCA')
    place('Fanlight')
    place('Shutters' if offset<0 else 'Sunshade')
    place('Shutters',2.45)
    place('Loggia' if offset<0 else 'Veranda',2.45)
def aim(ob):ob.rotation_euler=(Vector((0,0,3.12))-ob.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.light_add(type='AREA',location=(-5,-7,10))
key=bpy.context.object
key.data.energy=1800
key.data.size=1
aim(key)
bpy.ops.object.camera_add(location=(3,-19.3,3.1))
scene.camera=bpy.context.object
scene.camera.data.lens=44
aim(scene.camera)
scene.render.image_settings.file_format='JPEG'
scene.render.image_settings.quality=92
scene.render.filepath=str(Path('../docs/validation/maadi-facades.jpg').resolve())
bpy.ops.render.render(write_still=True)

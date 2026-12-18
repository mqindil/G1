"""From the Unity root run blender -b --python-exit-code 1 -P ArtSource/Checks/CharacterReview.py. Bind mesh review, approximate materials."""
import bpy,gzip,struct,os
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True)
s=bpy.context.scene
s.render.engine="CYCLES"
s.world=bpy.data.worlds.new("Studio")
s.cycles.samples=32
s.cycles.use_denoising=False
def actor(name,x,height,row):
 base="Assets/Resources/Maadi/" if row==0 or name in ("Walker","Neighbour") else "ArtSource/SheetModels/"
 resource="Walker" if name=="Neighbour" else name
 raw=gzip.decompress(open(base+resource+'.bytes','rb').read())
 if name=="Neighbour":
  _,j,n,t=struct.unpack_from('<4sHHI',raw)
  raw=raw[12+12*j+20*n+2*t:]
 _,j,n,t=struct.unpack_from('<4sHHI',raw)
 v=list(struct.iter_unpack('<3h3bHH7B',raw[12+12*j:12+12*j+20*n]))
 fs=list(struct.iter_unpack('<3H',raw[12+12*j+20*n:12+12*j+20*n+2*t]))
 m=bpy.data.meshes.new(name);m.from_pydata([(a[0]/16000,-a[2]/16000,a[1]/16000) for a in v],[],[f[::-1] for f in fs]);m.update()
 ob=bpy.data.objects.new(name,m);s.collection.objects.link(ob)
 col=m.color_attributes.new('dye','FLOAT_COLOR','POINT')
 for i,a in enumerate(v):col.data[i].color=(*[(x/255)**2.2 for x in a[8:11]],max(0,a[11]-2)/255)
 uv=m.uv_layers.new()
 for l in m.loops:uv.data[l.index].uv=[u/65535 for u in v[l.vertex_index][6:8]]
 for k,name in enumerate(['base','Textiles','Faces']):
  mat=bpy.data.materials.new(name);mat.use_nodes=True;m.materials.append(mat)
  N=mat.node_tree.nodes;N.get('Principled BSDF').inputs['Roughness'].default_value=.85;L=mat.node_tree.links
  C=N.new('ShaderNodeVertexColor');C.layer_name='dye';out=C.outputs[0]
  if k:
   I=N.new('ShaderNodeTexImage');I.image=bpy.data.images.load(os.path.abspath('Assets/Resources/Maadi/'+name+'.jpg'))
   X=N.new('ShaderNodeMixRGB');L.new(out,X.inputs[1]);L.new(I.outputs[0],X.inputs[2])
   if k==2:L.new(C.outputs[1],X.inputs[0])
   else:X.inputs[0].default_value=1;X.blend_type='MULTIPLY'
   out=X.outputs[0]
  L.new(out,N.get('Principled BSDF').inputs['Base Color'])
 for f in m.polygons:f.use_smooth=True;f.material_index=min(2,v[f.vertices[0]][11])
 ob.location.x=x
 ob.location.z=-1.9*row
 # Unconfirmed figures are displayed at native rig size, with no height assignment.
 if height is not None:
  ob.scale=(height/max(p.co.z for p in m.vertices),)*3
 ob.scale.x*=-1
 ob.rotation_euler.z=3.14159265

# Pass -- --portraits to review just the four faces at the same crown line.
import sys
portraits="--portraits" in sys.argv
if portraits:
 for i,(name,h) in enumerate([('Hamza',1.25),('Omar',1.45),('Grandma',1.60),('Walker',1.460625*1.11)]):
  actor(name,(1.5-i)*.435,h,0)
  obj=bpy.data.objects[name]
  obj.location.z=1.4-h
  obj.rotation_euler.z+=(-.39,.35,-.27,.24)[i]
else:
 for row,items in enumerate([[("Hamza",1.25),("Omar",1.45),("Grandpa",1.7),("Grandma",1.6),("Vendor",1.68)],
                            [("Walker",1.460625*1.11),("Neighbour",1.66),("Schoolgirl",None),("Schoolboy",None),("OlderGirl",1.45)]]):
  for i,(name,h) in enumerate(items):
   actor(name,(2-i)*.96,h,row)
for pos,w in [((-3,4,4),210),((3,3,1),85),((0,-2,4),190)]:
 bpy.ops.object.light_add(type='AREA',location=pos);a=bpy.context.object;a.data.energy=w;a.data.size=4;a.rotation_euler=(Vector((0,0,0))-a.location).to_track_quat('-Z','Y').to_euler()
s.world.color=(.42,.37,.30)
s.view_settings.view_transform="Standard"
s.render.resolution_x=1336
s.render.resolution_y=1030
bpy.ops.object.camera_add(location=(0,9,-.1));s.camera=bpy.context.object;s.camera.data.type='ORTHO';s.camera.data.ortho_scale=4.92;s.camera.rotation_euler=(Vector((0,0,-.1))-s.camera.location).to_track_quat('-Z','Y').to_euler()
# Front of the game mesh is Blender -Y. Keep the viewer on +Y and rotate each model.
s.render.image_settings.file_format='JPEG';s.render.image_settings.quality=95
if portraits:
 s.camera.location=(0,6,1.20)
 s.camera.rotation_euler=Vector((0,-1,0)).to_track_quat('-Z','Y').to_euler()
 s.camera.data.ortho_scale=1.74
 s.render.resolution_x=1376
 s.render.resolution_y=460
 s.render.filepath=os.path.abspath('../docs/validation/character-faces.jpg')
 bpy.ops.render.render(write_still=True)
else:
 s.render.filepath=os.path.abspath('../docs/validation/character-lineup.jpg')
 bpy.ops.render.render(write_still=True)

 # Same exported geometry in profile and from behind.
 for obj in s.objects:
  if obj.type=="MESH":
   obj.rotation_euler.z+=1.57079633 if obj.location.z==0 else 3.14159265
 s.render.filepath=os.path.abspath('../docs/validation/character-profile.jpg')
 bpy.ops.render.render(write_still=True)

 # Turn the family to show the pack, rear fastenings, scarf and apron ties.
 for obj in s.objects:
  if obj.type=="MESH":
   obj.rotation_euler.z+=1.57079633 if obj.location.z==0 else 3.14159265
 s.render.filepath=os.path.abspath('../docs/validation/character-back.jpg')
 bpy.ops.render.render(write_still=True)

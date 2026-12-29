import bpy
from pathlib import Path
s=bpy.context.scene
s.render.engine='CYCLES'
s.cycles.device='CPU'
s.cycles.samples=12
s.cycles.use_denoising=False
s.render.resolution_x=800
s.render.resolution_y=450
s.render.resolution_percentage=100
s.render.image_settings.file_format='PNG'
cube=bpy.data.objects['Cube']
mat=bpy.data.materials.new('Leaf')
mat.diffuse_color=(.07,.47,.25,1)
cube.data.materials.clear()
cube.data.materials.append(mat)
mod=cube.modifiers.new('Edges','BEVEL')
mod.width=.06
mod.segments=4
bpy.ops.mesh.primitive_plane_add(size=200,location=(0,0,-1))
s.camera.data.lens=62
s.render.filepath=str(Path('blender-proof/cube.png').resolve())
bpy.ops.render.render(write_still=True)

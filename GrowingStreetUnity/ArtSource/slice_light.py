"""Bake S1 irradiance from architectural proxies in world metres.
One RGBA light field (one channel per hour), with two walkable-floor maps
and the intervening probes. Unity samples them in linear colour space.
"""
import gzip
from pathlib import Path
import numpy as np
from scipy.ndimage import gaussian_filter
from math import radians, sin, cos, tan

# Proxies follow Bedroom.Shell / Hall, StreetDetails and Canopy.PatioTrees.
boxes=[
 (-6.2,-9.16,4.24,2.85,2.835,2.914),(-6.2,-6.05,4.24,1.49,2.835,2.914),
 (-6.2,-8.31,4.38,3.82,5.72,6.1),(-6.2,-12.07,4.24,.1,0,5.78),
 (-6.2,-10.4,1.78,.06,0,1.2),(-6.2,-7.81,.058,2.08,2.9,5.67),
 (-8.11,-7.69,.82,.28,0,.86),(-4.72,-8.63,.39,.54,0,.74),
 (-9.34,-7.655,.46,.99,2.91,3.5),(-7.02,-7.655,.46,.99,2.91,3.5),
 (-3.27,-6.68,.99,.75,2.91,3.5),(6.68,-9.16,3,2.81,0,6.1),
 (5.5,5,1.56,.6,2.44,2.57)]
for side in (-1,1):
    boxes.extend([(-6.2+side*4.096,-9.57,.144,2.398,0,5.78),
                  (-6.2+side*4.096,-5.86,.144,1.32,2.77,5.78),
                  (-6.2+side*2.55,-7.078,1.69,.10,0,2.8),
                  (-6.2+side*3.58,-4.83,.16,.12,0,2.75),
                  (side*6.55,-1,.58,3.7,.01,.41)])
trees=[(-4.52,-.36,1.13),(5.5,-4.2,1.2),(-7.62,3.18,1.31),(7.81,-.8,1.02),(-8.44,1.12,1.15),(2.36,9.42,1.07)]
def bake(n=160):
    u=(np.arange(n)+.5)*26/n
    x,z=np.meshgrid(u-13,u-14)
    result=[]
    for height in [.04,1.46,2.925,4.36,5.83]:
        def rays(dx,dz):
            lit=np.ones_like(x)
            for cx,cz,rx,rz,y0,y1 in boxes:
                if y1<=height: continue
                # Slab intersection measured in vertical metres along the ray.
                xa,xb=sorted(((cx-rx)/dx,(cx+rx)/dx))
                za,zb=sorted(((cz-rz)/dz,(cz+rz)/dz))
                enter=np.maximum(np.maximum(xa-x/dx,za-z/dz),max(.035,y0-height))
                leave=np.minimum(np.minimum(xb-x/dx,zb-z/dz),y1-height)
                lit[enter<leave]=0
            for cx,cz,s in trees:
                d=3.04*s-height
                if d<=0: continue
                r=((x+dx*d-cx)**2+(z+dz*d-cz)**2)/(1.84*s)**2
                lit*=.18+.82*np.clip(1.6*r-.76,0,1)
            return lit
        sky=sum(rays(.95*sin(.21+i*.7854),.95*cos(.21+i*.7854)) for i in range(8))/8
        hours=[]
        for pitch,yaw,power in [(32,-42,1.05),(62,-18,1.15),(38,28,1),(16,55,.85)]:
            scale=-1/tan(radians(pitch))
            direct=rays(scale*sin(radians(yaw)),scale*cos(radians(yaw)))
            # Warm plaster bounce, sky visibility, then penumbra.
            irradiance=.39+.28*sky+.31*power*direct
            hours.append(np.round(gaussian_filter(irradiance,.78)*120)*2)
        result.append(np.stack(hours,axis=-1))
    path=Path("Assets/Resources/Maadi/SliceLight.bytes")
    with gzip.GzipFile(str(path),'wb',mtime=0) as f:
        f.write(np.array(result,dtype=np.uint8).tobytes())
if __name__=='__main__': bake()

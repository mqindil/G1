"""Pack a periodic sky field. R density, G sunlight on cloud tops, B star field."""
from pathlib import Path
import numpy as np
from scipy.ndimage import gaussian_filter

rng=np.random.default_rng(7153)
def field(size):
    a=gaussian_filter(rng.normal(size=(256,256)),size,mode="wrap")
    return (a-a.mean())/a.std()
density=sum(field(size)*weight for size,weight in [(19,.46),(9,.29),(4.5,.22),(2,.14),(.94,.10),(.43,.06)])
relief=np.roll(density,(3,-4),axis=(0,1))
stars=np.zeros_like(density)
stars[rng.integers(0,256,175),rng.integers(0,256,175)]=rng.uniform(.6,1,175)
out=np.stack([.47+.26*density,.58+.64*(density-relief),stars,np.ones_like(stars)],axis=2)
packed=np.rint(np.clip(out,0,1)*255).astype('uint8')
assert packed.nbytes==262144
Path('Assets/Resources/Maadi/Weather.bytes').write_bytes(packed.tobytes())

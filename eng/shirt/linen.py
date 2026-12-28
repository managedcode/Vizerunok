# rough_linen_diff_2k.jpg -> grey 1024 px weave without its large stains; usage: in.jpg out.png
import sys
from PIL import Image,ImageFilter
import numpy as np
source,target=sys.argv[1:3]
g=np.asarray(Image.open(source).convert('L').resize((1024,1024))).astype(float); low=np.asarray(Image.fromarray(np.tile(g,(3,3)).astype('u1')).filter(ImageFilter.GaussianBlur(60))).astype(float)[1024:2048,1024:2048]
x=np.clip(g/low*128,0,255); print('mean',x.mean(),'std',x.std()); Image.fromarray(x.astype('u1')).save(target)

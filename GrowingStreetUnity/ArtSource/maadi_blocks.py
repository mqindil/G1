"""Local, metre-based sections for boulevard.py. +Z faces the pedestrian."""
from math import pi, sin, cos

def build(start,box,pole,ring,face,rosette):
    ivory='F2E2C6'
    stone='DABF99'
    shadow='B18A64'
    cedar='825135'
    walnut='603C2D'
    green='386C60'
    iron='203D3B'

    def moulding(x,y,z,w,d):
        for dy,h,extra,tone in [(-.056,.044,-.045,shadow),(-.012,.044,0,stone),(.026,.032,.046,ivory)]:
            box(x,y+dy,z,w+extra,h,d+extra,tone)

    # Combined casement, shutters, projecting corbels and graduated glazing.
    # The backing ends at the face of the wall. Side pockets carry the hinges.
    for variant in range(2):
        start(('Shutters','Sunshade')[variant])
        shade=('35695F','356B70')[variant]
        for sign in (-1,1):
            x=sign*1.6
            box(x,1.38,2.019,.89,1.19,.04,'273E40')
            for side in (-1,1):
                cx=x+side*.215
                box(cx,1.195,2.049,.39,.726,.021,'34585D')
                box(cx,1.752,2.049,.39,.305,.021,'668487')
                box(x+side*.455,1.38,2.062,.074,1.25,.124,ivory)
                sx=x+side*.664
                box(sx,1.38,2.042,.318,1.223,.069,iron)
                for k in (-1,1):
                    box(sx+k*.14,1.38,2.089,.037,1.22,.044,shade)
                    box(sx,1.38+k*.579,2.093,.245,.062,.045,shade)
                    box(sx-side*.163,1.38+k*.403,2.103,.022,.092,.029,walnut)
                for i in range(13):
                    y=.846+.082*i
                    # A tilted face and thin shaded underside rather than an opaque block.
                    face([(sx-.122,y,2.118),(sx+.122,y,2.118),(sx+.122,y+.075,2.083),(sx-.122,y+.075,2.083)],shade if i%2 else green)
                    face([(sx-.122,y,2.086),(sx+.122,y,2.086),(sx+.122,y,2.118),(sx-.122,y,2.118)],iron)
                box(x+side*.321,.653,2.066,.104,.144,.144,stone)
            box(x,1.38,2.078,.036,1.172,.045,ivory)
            box(x,1.575,2.08,.842,.044,.046,ivory)
            moulding(x,.762,2.099,1.046,.233)
            moulding(x,2.045,2.083,1.04,.194)
            if variant:
                for i in range(-4,5):
                    box(x+.132*i,2.163,2.239,.129,.052,.491,cedar)
                for k in (-1,1):
                    pole((x+.407*k,2.052,2.131),(x+.407*k,2.149,2.39),.022,walnut,n=5)

    # Upper floors use real door-height openings instead of a sill across
    # the balcony threshold. Keep the planting ledge used by Canopy.Balcony.
    for deep in (False,True):
        start('Loggia' if deep else 'Veranda')
        box(0,.154,2.437,2.18,.174,.91,stone)
        moulding(0,.239,2.459,2.212,.963)
        for sign in (-1,1):
            x=sign*.23
            box(x,1.177,2.039,.449,1.792,.085,green)
            box(x,.596,2.09,.368,.49,.036,'28564D')
            box(x,1.421,2.091,.366,1.03,.032,'375858')
            for i in range(2):
                box(x,1.218+.356*i,2.115,.372,.028,.022,stone)
            box(sign*.49,1.186,2.08,.064,1.84,.145,ivory)
            pole((sign*.054,1.169,2.079),(sign*.054,1.169,2.146),.017,'D4A455')
            # Braced underside and rail return anchored to the elevation.
            x=sign*.879
            pole((x,-.455,2.017),(x,.067,2.642),.058,cedar,n=6)
            box(x,-.194,2.051,.117,.522,.102,walnut)
            x=sign*1.015
            box(x,1.243,2.823,.093,1.929,.095,walnut)
            box(x,1.063,2.419,.073,.077,.788,cedar)
            for j in range(4):
                box(x,.65,2.132+j*.173,.03,.754,.035,cedar)
            box(x,2.217,2.436,.109,.133,.912,walnut)
        box(0,2.116,2.081,1.099,.106,.154,ivory)
        box(0,1.065,2.823,2.19,.085,.099,cedar)
        if deep:
            box(0,.502,2.822,1.936,.438,.109,stone)
            box(0,.722,2.822,1.94,.051,.131,ivory)
            for i in range(-3,4):
                box(i*.269,.504,2.88,.242,.258,.019,shadow)
                rosette(i*.269,.504,2.891,.106)
        for i in range(-6,7):
            box(i*.151,.886 if deep else .65,2.822,.031,.279 if deep else .755,.036,cedar)
        box(0,2.208,2.842,1.934,.11,.103,cedar)
        for i in range(-5,6):
            box(i*.203,2.319,2.521,.079,.071,1.09,cedar)
        box(.52,.368,2.608,.735,.174,.25,'AD6046')
        box(.52,.458,2.608,.774,.048,.27,'C07953')

    start('Porch')
    # Three arches tied directly to the existing veranda piers and porch slab.
    for x in (-1.492,0,1.492):
        ring(x,1.703,3.974,.617,.433,.102,.177,13,[ivory,'DCC29B','E8D1AE'])
        ring(x,1.703,3.974,.717,.531,.036,.198,15,[ivory])
        box(x,2.289,3.974,1.492,.112,.204,stone)
    for s in (-1,1):
        for x in (s*.746,s*2.24):
            # Inner springs share a suspended timber tie. No posts in the path.
            box(x,2.026,3.974,.236,.56,.178,stone)
            moulding(x,1.763,3.974,.285,.252)
            box(x,2.011,4.07,.174,.337,.016,shadow)
            rosette(x,2.025,4.082,.074)
        # Slatted side screen on the outside of the covered porch.
        for i in range(5):
            box(s*2.24,1.73+i*.115,3.06,.065,.064,1.647,green)
        box(s*2.24,1.99,2.242,.087,.64,.079,cedar)

    # One-piece wall hanging in the brothers' room.
    start('Kilim')
    pole((-.333,.435,.036),(.333,.435,.036),.014,walnut)
    box(0,.033,.029,.536,.802,.019,'B66A45')
    for s in (-1,1):
        box(s*.239,.033,.041,.021,.802,.006,ivory)
        for k in range(3):
            box(0,.033+s*(.31+k*.032),.041,.449,.013,.006,ivory)
    for i in range(-5,6):
        for j in range(-7,8):
            d=abs(i)+abs(j)
            if d<=7:
                box(.038*i,.033+.04*j,.043,.037,.039,.006,[walnut,ivory,green,ivory,walnut,'944331',ivory,walnut][d])
    for i in range(-11,12):
        box(i*.023,-.39,.029,.006,.044,.008,stone)

    # World metres, so the widened house does not stretch the circular tanks.
    start('VillaRoof')
    for x in (-2.31,-1.09):
        box(x,.068,-.48,1.13,.136,1.13,'B89B79')
        pole((x,.136,-.48),(x,1.14,-.48),.487,'70878A',n=24)
        pole((x,1.14,-.48),(x,1.26,-.48),.487,'93A5A2',.32,24)
        pole((x,1.26,-.48),(x,1.32,-.48),.22,iron,n=20)
        for i in range(5):
            y=.21+.214*i
            pole((x,y,-.48),(x,y+.036,-.48),.502,'526766',n=24)
        pole((x,.28,-.025),(x,.28,.27),.037,iron)
        pole((x,.28,.27),(x,.04,.27),.037,iron)
    pole((-2.31,.05,.27),(-1.09,.05,.27),.039,iron)

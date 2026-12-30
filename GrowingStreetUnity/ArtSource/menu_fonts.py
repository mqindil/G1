"""Build named OFL instances for TMP from the repository fonts using fontTools.
See ThirdParty/Zar3a/{BalooBhaijaan2,ReadexPro}-OFL.txt. No network access.
"""
from pathlib import Path
from unicodedata import decomposition
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont
from fontTools import subset

def instance(folder, original, weight, family):
    font=TTFont(folder/(original+".ttf"), recalcTimestamp=False)
    axes={a.axisTag:a.defaultValue for a in font["fvar"].axes}
    axes["wght"]=weight
    instantiateVariableFont(font,axes,inplace=True)
    # RTLTMPro emits Unicode presentation forms. Map those codepoints onto
    # the original font's own OpenType initial, medial and final glyphs.
    g=font["GSUB"].table
    forms={"isol":{}}
    ligatures={}
    for record in g.FeatureList.FeatureRecord:
        tag=record.FeatureTag
        if tag not in ("isol","init","medi","fina","rlig"): continue
        for index in record.Feature.LookupListIndex:
            for t in g.LookupList.Lookup[index].SubTable:
                forms.setdefault(tag,{}).update(getattr(t,"mapping",{}))
                for base,rows in getattr(t,"ligatures",{}).items():
                    for row in rows:
                        ligatures[(base,*row.Component)]=row.LigGlyph
    cmap=font.getBestCmap()
    aliases={}
    for cp in range(0xfe80,0xfefd):
        spec=decomposition(chr(cp)).split()
        if not spec: continue
        form=spec[0][1:5]
        glyphs=[cmap[int(code,16)] for code in spec[1:]]
        if len(glyphs)==1:
            aliases[cp]=forms[form].get(glyphs[0],glyphs[0])
        else:
            left= forms["init" if form=="isol" else "medi"][glyphs[0]]
            aliases[cp]=ligatures[(left,forms["fina"][glyphs[1]])]
    assert len(aliases)==125
    for table in font["cmap"].tables:
        if table.isUnicode(): table.cmap.update(aliases)
    options=subset.Options()
    options.name_IDs=["*"]
    options.layout_features=[]
    pick=subset.Subsetter(options)
    pick.populate(unicodes=[cp for cp in cmap if cp<=255 or 0x600<=cp<=0x6ff or
                            0x2000<=cp<0x2070 or 0xfe70<=cp<=0xfefc])
    pick.subset(font)
    names=font["name"]
    for record in list(names.names):
        if record.nameID in (1,2,3,4,6,16,17,21,22,25):
            names.names.remove(record)
    for n,value in {1:family,2:"Regular",3:family+" 1.0",4:family,6:family.replace(" ","")}.items():
        names.setName(value,n,3,1,0x409)
    font.save(folder/(family.replace(" ","")+".ttf"))

if __name__=="__main__":
    root=Path(__file__).resolve().parents[1]/"Assets/Resources"
    instance(root,"BalooBhaijaan2",800,"Zar3a Display")
    instance(root,"ReadexPro",500,"Zar3a Reading")

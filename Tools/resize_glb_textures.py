"""Reduz as texturas embutidas de um .glb para no máximo N px (padrão 1024), sem tocar na geometria.
Uso: python resize_glb_textures.py entrada.glb saida.glb [--max 1024]
Cada bufferView é recopiado em ordem (alinhado a 4 bytes) com o mesmo conteúdo, exceto as imagens reduzidas;
accessors continuam apontando para os mesmos índices de bufferView. Recusa .glb com EXT_meshopt_compression
(os offsets do buffer de fallback precisariam ser remapeados)."""
import argparse, io, json, struct, sys
from PIL import Image

def read(path):
    b = open(path, 'rb').read()
    magic, ver, total = struct.unpack('<III', b[:12])
    assert magic == 0x46546C67, 'não é GLB'
    o, j, binc = 12, None, b''
    while o < len(b):
        l, t = struct.unpack('<II', b[o:o + 8])
        if t == 0x4E4F534A: j = json.loads(b[o + 8:o + 8 + l])
        elif t == 0x004E4942: binc = b[o + 8:o + 8 + l]
        o += 8 + l
    return j, binc

def main():
    ap = argparse.ArgumentParser(); ap.add_argument('src'); ap.add_argument('dst'); ap.add_argument('--max', type=int, default=1024)
    a = ap.parse_args()
    j, binc = read(a.src)
    if 'EXT_meshopt_compression' in (j.get('extensionsUsed') or []): sys.exit('meshopt: pulei ' + a.src)
    if len(j.get('buffers', [])) != 1 or 'uri' in j['buffers'][0]: sys.exit('buffer externo: pulei ' + a.src)
    img_views = {im['bufferView']: im for im in j.get('images', []) if 'bufferView' in im}
    out = bytearray(); changed = 0
    for i, bv in enumerate(j['bufferViews']):
        data = binc[bv.get('byteOffset', 0):bv.get('byteOffset', 0) + bv['byteLength']]
        if i in img_views:
            im = Image.open(io.BytesIO(data)); im.load()
            if max(im.size) > a.max:
                k = a.max / max(im.size)
                im = im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS)
                buf = io.BytesIO()
                if img_views[i].get('mimeType') == 'image/jpeg': im.convert('RGB').save(buf, 'JPEG', quality=92)
                else: im.save(buf, 'PNG', optimize=True)
                data = buf.getvalue(); changed += 1
        while len(out) % 4: out.append(0)
        bv['byteOffset'] = len(out); bv['byteLength'] = len(data)
        out += data
    while len(out) % 4: out.append(0)
    j['buffers'][0]['byteLength'] = len(out)
    js = json.dumps(j, separators=(',', ':')).encode()
    while len(js) % 4: js += b' '
    total = 12 + 8 + len(js) + 8 + len(out)
    with open(a.dst, 'wb') as f:
        f.write(struct.pack('<III', 0x46546C67, 2, total))
        f.write(struct.pack('<II', len(js), 0x4E4F534A)); f.write(js)
        f.write(struct.pack('<II', len(out), 0x004E4942)); f.write(out)
    print(f'{a.src}: {changed} textura(s) reduzidas')

if __name__ == '__main__': main()

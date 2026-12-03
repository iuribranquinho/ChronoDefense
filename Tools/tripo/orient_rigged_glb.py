"""Ajusta frente e altura de um .glb COM RIG num nó raiz, sem tocar em malha, ossos ou texturas.
(normalize_glb.py junta tudo em malha única e perderia o esqueleto.)

    python Tools/tripo/orient_rigged_glb.py entrada.glb saida.glb --height 1.8 [--yaw -90]

Entrada: saída do decode_meshopt.py, com a pose de bind igual à malha (POSITION em metros do Tripo).
"""
import argparse
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from decode_meshopt import read_glb, write_glb

p = argparse.ArgumentParser()
p.add_argument("src")
p.add_argument("dst")
p.add_argument("--height", type=float, required=True)
p.add_argument("--yaw", type=float, default=-90.0)
a = p.parse_args()

j, b = read_glb(a.src)
if not j.get("skins"):
    sys.exit("sem skin: use normalize_glb.py")
acc = j["accessors"][j["meshes"][0]["primitives"][0]["attributes"]["POSITION"]]
lo, hi = acc["min"], acc["max"]
s = a.height / (hi[1] - lo[1])
r = math.radians(a.yaw)
cx, cz = (lo[0] + hi[0]) / 2 * s, (lo[2] + hi[2]) / 2 * s
roots = j["scenes"][0]["nodes"]
j["nodes"].append({
    "name": "Root", "children": roots, "scale": [s, s, s],
    "rotation": [0, math.sin(r / 2), 0, math.cos(r / 2)],
    "translation": [-(cx * math.cos(r) + cz * math.sin(r)), -lo[1] * s, cx * math.sin(r) - cz * math.cos(r)],
})
j["scenes"][0]["nodes"] = [len(j["nodes"]) - 1]
write_glb(a.dst, j, b)

# Prompts 3D — Era 2 (Antiguidade, fases 101–200)

Mesmas regras da Era 1 (`PROMPTS_3D_Era1.md`): Tripo, qualidade **detailed**, `.glb` com texturas de 2048 px, um personagem por geração, armas como props separados, **com esqueleto** (rig) e orientado pelo `Tools/tripo/orient_rigged_glb.py`. Paleta da era (Bíblia §4.2): arenito `#E3B878`, ouro `#F2C14E`, lápis-lazúli `#2E4A9E`, púrpura `#6B2D6B`, bronze `#A8692E`, mármore `#F3EFE6`.

**Antes de pagar o esqueleto:** confira a prévia de lado e de trás (patas e braços contados certo, boca fechada, nada solto no chão).

## Regra de pose (para o esqueleto)
- **Humanoides (heróis, lanceiro, hoplita, legionário, gaulês, múmia, sombra):** T-pose — braços retos para os lados, mãos abertas e vazias, pernas levemente afastadas. Rig **biped/Mixamo**.
- **Quadrúpedes (elefante, Esfinge, Hidra, Lamassu no chão):** em pé, as 4 patas retas e afastadas, cabeça para a frente, cauda reta para trás, boca fechada. Rig **quadruped**.
- **Voadores (harpia, Lamassu voando, revoada):** asas totalmente abertas para os lados, pernas retas para baixo.
- **Carro de guerra e testudo:** sem esqueleto (malha estática). O cavalo do carro pode vir junto, parado, de patas retas.

Final comum de todos os prompts:
`…, full body, front view, hand-painted texture, flat even lighting, no baked shadows, simple clean shapes, mobile game asset, low poly`

## Heróis (Bíblia §5.2)
| arquivo | altura | prompt |
| --- | --- | --- |
| `HER_03_Hammurabi` | 1,8 m | stylized chibi 3D game character, ancient Babylonian king, long cone-shaped robe with gold trim, blocky braided beard, tall crown, lapis lazuli jewelry, 2.8 heads tall, big head, oversized hands, **T-pose, arms straight out to the sides, open empty hands**, legs slightly apart |
| `HER_03_Hammurabi_Stele` (prop) | — | large basalt stele tablet with cuneiform carvings, glowing runes |
| `HER_04_TrinoSocratico` | 1,7 m | three stylized chibi ancient Greek philosophers standing together on one round marble base in a triangle formation: a short bald bearded man, a tall broad man, a thin man holding nothing, white and blue togas, all three in **T-pose, arms straight out, open empty hands** (2.500 tris no total) |
| `HER_04_Trino_Scroll` (prop) | — | glowing geometric scroll, glowing dodecahedron |
| `HER_05_Alexandros` | 2,2 m | stylized chibi young Macedonian king riding a black chibi horse, bronze armor, flowing purple cape, rider in **T-pose with arms straight out, open empty hands**, horse standing on four straight legs spread apart, head forward, tail straight back |
| `HER_05_Alexandros_Sarissa` (prop) | — | long golden sarissa spear, short Greek sword |
| `HER_06_Julius` | 1,8 m | stylized chibi 3D game character, Roman general, wide segmented armor, long red cape, laurel wreath, 2.8 heads tall, big head, oversized hands, **T-pose, arms straight out to the sides, open empty hands**, legs slightly apart |
| `HER_06_Julius_Gladius` (prop) | — | Roman gladius sword, commander baton with eagle tip |
| `HER_07_Yeshua` | 1,8 m | stylized chibi 3D game character, serene man in a simple linen tunic and blue mantle, long hair, calm kind face, no weapon, 2.8 heads tall, big head, **T-pose, arms straight out to the sides, open empty hands**, legs slightly apart. **Revisão cultural obrigatória (Bíblia §8): sereno e protetor, sem armas, sem humor, sem gestos de luta. A aura é só VFX, sem malha.** |

## Inimigos (creeps)
| id | arquivo | altura | prompt |
| --- | --- | --- | --- |
| 201 | `CRP_E2_Spearman` | 1,6 m | stylized chibi 3D game character, ancient Sumerian spearman, linen kilt, bronze helmet, wicker shield on the back, corrupted purple glowing eyes, T-pose, arms straight out, open empty hands |
| 202 | `CRP_E2_Chariot` | 1,6 m | stylized chibi 3D game vehicle, Assyrian war chariot with two wheels pulled by one chibi horse standing still on four straight legs, bronze decorations, no rider |
| 203 | `CRP_E2_Scorpion` | 0,8 m | stylized chibi 3D game creature, giant desert scorpion, sandy brown armored shell, tail curled up, eight straight legs spread apart, pincers open forward |
| 204 | `CRP_E2_Mummy` | 1,6 m | stylized chibi 3D game character, Egyptian temple mummy, loose linen bandages, glowing purple eyes, gold amulet, T-pose, arms straight out |
| 205 | `CRP_E2_Hoplite` | 1,7 m | stylized chibi 3D game character, Greek hoplite, bronze Corinthian helmet with crest, bronze armor, round shield on the back, T-pose, arms straight out, open empty hands |
| 206 | `CRP_E2_Harpy` | 1,4 m | stylized chibi 3D game creature, Greek harpy, bird body with a fierce face, dark purple feathers, wings fully spread out to the sides, legs straight down with talons |
| 207 | `CRP_E2_Gaul` | 1,7 m | stylized chibi 3D game character, Gaulish warrior, long braided hair and moustache, green checkered trousers, bare chest with torc necklace, T-pose, arms straight out, open empty hands |
| 208 | `CRP_E2_Legionary` | 1,7 m | stylized chibi 3D game character, Roman legionary, segmented iron armor, red tunic, galea helmet, T-pose, arms straight out, open empty hands |
| 209 | `CRP_E2_Testudo` | 1,5 m (largura 2,4 m) | stylized chibi 3D game object, Roman testudo formation, a compact box of overlapping red rectangular shields with small legs underneath, no visible faces |
| 210 | `CRP_E2_WarElephant` | 2,6 m | stylized chibi 3D game creature, armored war elephant with a small wooden tower on its back, bronze head plate, standing on four straight legs spread apart, trunk hanging straight down, tail straight back |
| 211 | `CRP_E2_Shade` | 1,7 m | stylized chibi 3D game character, shadow legionary made of dark smoke, faint purple glowing cracks, tattered cape, T-pose, arms straight out |

## Chefes (Bíblia §6.2)
| fase | arquivo | altura | prompt |
| --- | --- | --- | --- |
| 110 | `BOS_110_Lamassu` | 2,6 m | stylized chibi 3D game boss creature, corrupted lamassu, winged bull with a bearded human head and tall crown, purple glowing cracks, wings fully spread out to the sides, standing on four straight legs |
| 120 | `BOS_120_ScorpionKing` | 2,4 m | stylized chibi 3D game boss creature, giant scorpion king with a golden pharaoh headdress on its head, black shell with gold inlays, eight straight legs spread apart, tail curled up |
| 130 | `BOS_130_Hydra` | 2,8 m | stylized chibi 3D game boss creature, Lernaean hydra, five snake heads on long necks all facing forward, green scales, standing on four straight short legs spread apart, mouths closed |
| 140 | `BOS_140_Sphinx` | 2,6 m | stylized chibi 3D game boss creature, Egyptian sphinx, lion body with a pharaoh human head and nemes headdress, sandstone and gold, standing on four straight legs spread apart, head forward |
| 150 | `BOS_150_DariusIII` | 2,8 m | stylized chibi Persian king Darius III riding a huge armored war elephant, purple and gold robes, rider in T-pose with arms straight out, elephant on four straight legs spread apart |
| 160 | `BOS_160_HannibalElephants` | 3,0 m | stylized chibi 3D game boss creature, colossal Carthaginian war elephant with heavy bronze armor and a tall war tower, standing on four straight legs spread apart, trunk straight down |
| 170 | `BOS_170_GaulHordes` | 2,6 m | stylized chibi 3D game boss character, giant Gaulish chieftain, winged helmet, huge moustache, bear fur cape, T-pose, arms straight out, open empty hands |
| 180 | `BOS_180_HarpyFlock` | 2,4 m | stylized chibi 3D game boss creature, queen harpy, huge, crown of bones, dark purple and gold feathers, wings fully spread out to the sides, legs straight down |
| 190 | `BOS_190_ShadowLegion` | 2,6 m | stylized chibi 3D game boss character, shadow centurion made of dark smoke with a crested helmet, glowing purple cracks, big tower shield on the back, T-pose, arms straight out |
| 200 | `BOS_200_ColossusRhodes` | 4,0 m | stylized chibi 3D game boss character, corrupted Colossus of Rhodes, giant bronze statue with a radiant crown, green patina, purple glowing cracks, T-pose, arms straight out, open empty hands |

## Onde salvar
- Heróis: `Assets/_ChronoDefense/Art/Heroes/HER_0X_Nome/HER_0X_Nome.glb`
- Inimigos: `Assets/_ChronoDefense/Art/Creeps/E2/`
- Chefes: `Assets/_ChronoDefense/Art/Bosses/`

O importador (**Tools ▸ Chrono ▸ Importar modelos 3D (Era 1)**) já conhece todos esses nomes e alturas: ao encontrar o `.glb`, liga ao inimigo, chefe ou herói. Os que ainda não existem ficam como fichas coloridas no jogo.

## Ordem sugerida (créditos)
1. Lanceiro, carro de guerra, múmia, legionário (aparecem em quase todas as fases)
2. Elefante de guerra e testudo (os "dirigíveis" da era)
3. Chefes 110, 140 e 200
4. Heróis 3–7 (depois as animações no Mixamo)
5. O resto

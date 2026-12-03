# Prompts 3D — Era 3 (Idade Média, fases 201–300)

Mesmas regras das eras anteriores (`PROMPTS_3D_Era1.md`): Tripo **detailed**, `.glb` com texturas de 2048 px, um personagem por geração, armas como props separados, **com esqueleto** e orientado pelo `Tools/tripo/orient_rigged_glb.py`. Paleta da era (Bíblia §4.3): floresta `#2F5A34`, esmeralda `#1F8A5B`, carmesim `#A3202F`, prata `#B8C0C8`, pedra gótica `#5B5F66`, carvalho `#4A3222`.

**Antes de pagar o esqueleto:** confira a prévia de lado e de trás.

## Regra de pose
- **Humanoides:** T-pose, braços retos para os lados, mãos abertas e vazias, pernas levemente afastadas. Rig **biped/Mixamo**.
- **Montados (Temüjin, arqueiro montado, cavaleiro):** cavaleiro em T-pose em cima do cavalo; cavalo parado, 4 patas retas e afastadas. Se o Tripo juntar mal, gerar cavaleiro e cavalo separados.
- **Voadores (corvo):** asas totalmente abertas, pernas retas para baixo.
- **Máquinas (aríete, torre de cerco, Drakkar, trabuco, bombarda):** sem esqueleto (malha estática).

Final comum de todos os prompts:
`…, full body, front view, hand-painted texture, flat even lighting, no baked shadows, simple clean shapes, mobile game asset, low poly`

## Heróis (Bíblia §5.3)
| arquivo | altura | prompt |
| --- | --- | --- |
| `HER_08_AlMuallim` | 1,8 m | ⚠ **Bíblia §8.1 — representação anicônica obrigatória, revisão cultural antes de gerar.** stylized 3D game character silhouette of a desert leader in flowing green and gold robes and a turban, **the face is completely covered by a plain white veil and soft light, no facial features at all**, carved wooden staff as a separate prop, T-pose, arms straight out, open empty hands. *Sem rosto, sem humor, sem animação de luta. A Bíblia (Ponto em Aberto nº 2) ainda avalia substituí-lo por uma figura histórica não profética: confirme antes de gastar créditos.* |
| `HER_08_AlMuallim_Staff` (prop) | — | ancient carved wooden staff |
| `HER_09_Karolus` | 1,9 m | stylized chibi 3D game character, Frankish emperor in heavy wide plate armor, imperial crown over the helmet, long white beard, royal blue cape, 2.8 heads tall, big head, oversized hands, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| `HER_09_Karolus_Joyeuse` (prop) | — | ornate longsword with golden hilt, round shield with eagle emblem |
| `HER_10_Temujin` | 2,2 m | stylized chibi Mongol khan riding a short sturdy steppe horse, fur hat with ear flaps, dark leather and crimson armor, rider in T-pose with arms straight out, open empty hands, horse standing on four straight legs spread apart, head forward, tail straight back |
| `HER_10_Temujin_Bow` (prop) | — | heavy composite recurve bow, quiver with arrows |
| `HER_11_Jehanne` | 1,9 m | stylized chibi 3D game character, young French heroine in fitted silver plate armor, short hair, white surcoat, 2.8 heads tall, big head, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| `HER_11_Jehanne_Banner` (prop) | — | tall white war banner on a pole with a stylized golden emblem (no real coat of arms), longsword |

## Inimigos (creeps)
| id | arquivo | altura | prompt |
| --- | --- | --- | --- |
| 301 | `CRP_E3_Raider` | 1,7 m | stylized chibi Viking raider, horned-free iron helmet, fur vest, round wooden shield on the back, corrupted purple glowing eyes, T-pose, arms straight out, open empty hands |
| 302 | `CRP_E3_Berserker` | 1,8 m | stylized chibi Viking berserker, bear pelt over the head and shoulders, bare arms with blue war paint, T-pose, arms straight out, open empty hands |
| 303 | `CRP_E3_DuneRaider` | 1,7 m | stylized chibi desert raider, sand-colored robes and face wrap showing only the eyes, curved dagger on the belt, T-pose, arms straight out |
| 304 | `CRP_E3_ManAtArms` | 1,7 m | stylized chibi Frankish man-at-arms, chainmail, kite shield on the back, nasal helmet, T-pose, arms straight out, open empty hands |
| 305 | `CRP_E3_Knight` | 2,2 m | stylized chibi armored knight on a barded horse, great helm, rider in T-pose, horse on four straight legs spread apart |
| 306 | `CRP_E3_HorseArcher` | 2,2 m | stylized chibi steppe horse archer, fur hat, leather armor, rider in T-pose, small horse on four straight legs spread apart |
| 307 | `CRP_E3_PlagueRat` | 0,6 m | stylized chibi giant plague rat, mangy grey fur, red eyes, standing on four straight legs spread apart, tail straight back |
| 308 | `CRP_E3_Archer` | 1,7 m | stylized chibi longbowman, green hood, padded jacket, quiver on the back, T-pose, arms straight out, open empty hands |
| 309 | `CRP_E3_SiegeRam` | 1,6 m | stylized 3D game object, medieval covered battering ram on wooden wheels, iron ram head, hide roof, no visible crew |
| 310 | `CRP_E3_Shinobi` | 1,6 m | stylized chibi shinobi, dark blue outfit and hood, cloth mask, T-pose, arms straight out, open empty hands |
| 311 | `CRP_E3_SiegeTower` | 3,2 m | stylized 3D game object, tall wooden siege tower on wheels with a drawbridge on top, hide panels, iron bands |
| 312 | `CRP_E3_Crow` | 0,9 m | stylized chibi giant war crow, black feathers with purple sheen, wings fully spread out to the sides, legs straight down |

## Chefes (Bíblia §6.2)
| fase | arquivo | altura | prompt |
| --- | --- | --- | --- |
| 210 | `BOS_210_Drakkar` | 2,8 m | stylized 3D game boss object, Viking longship drakkar on wooden rollers with a dragon head prow, striped sail, shields along the sides, purple glowing cracks |
| 220 | `BOS_220_DuneRaiders` | 2,4 m | stylized chibi desert raider chieftain riding a camel, sand robes, face wrap, rider in T-pose, camel on four straight legs |
| 230 | `BOS_230_BlackKnights` | 2,8 m | stylized chibi black knight on a black barded warhorse, spiked black plate armor, red glowing visor, rider in T-pose, horse on four straight legs |
| 240 | `BOS_240_SaxonShieldWall` | 2,6 m | stylized 3D game boss object, a wall of five round painted Saxon shields held by stocky warriors fused together, only helmets visible above the shields |
| 250 | `BOS_250_ShinobiClan` | 2,4 m | stylized chibi shinobi master, dark purple outfit, hooded, glowing eyes, T-pose, arms straight out, open empty hands |
| 260 | `BOS_260_JinFortress` | 3,4 m | stylized 3D game boss object, mobile wooden fortress gate with a tiled pagoda roof, pulled on huge wheels, war drums on top |
| 270 | `BOS_270_PlagueRats` | 2,2 m | stylized chibi rat king, huge plague rat with a crown of bones, mangy fur, green glowing sores, four straight legs spread apart |
| 280 | `BOS_280_Longbowmen` | 2,4 m | stylized chibi giant longbowman captain, green hood, huge longbow on the back, T-pose, arms straight out |
| 290 | `BOS_290_Trebuchet` | 3,6 m | stylized 3D game boss object, colossal wooden trebuchet on wheels with a counterweight box, purple glowing ropes |
| 300 | `BOS_300_GreatBombard` | 3,8 m | stylized 3D game boss object, gigantic bronze bombard cannon on a heavy wooden carriage with iron wheels, purple glowing cracks along the barrel |

## Onde salvar
- Heróis: `Assets/_ChronoDefense/Art/Heroes/HER_XX_Nome/HER_XX_Nome.glb`
- Inimigos: `Assets/_ChronoDefense/Art/Creeps/E3/`
- Chefes: `Assets/_ChronoDefense/Art/Bosses/`

O importador já conhece todos esses nomes e alturas.

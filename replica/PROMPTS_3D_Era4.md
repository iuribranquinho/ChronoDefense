# Prompts 3D — Era 4 (Idade Moderna, fases 301–400)

Paleta (Bíblia §4.4, "Renascimento mecânico"): tijolo `#A4472F`, cobre `#C26A3A`, latão `#C9A646`, pergaminho `#E6D3A3`, azul-marinho `#1F2F55`, vapor `#D9DDE0`, violeta-prisma `#7A4FD0`.

Mesmas regras das eras anteriores (`PROMPTS_3D_Era1.md`): Tripo **detailed**, `.glb` com texturas de 2048 px, um personagem por geração, armas como props separados, **com esqueleto** (humanoides em T-pose, braços retos, mãos abertas e vazias; quadrúpedes e montarias com as 4 patas retas e afastadas; voadores de asas abertas) e orientado pelo `Tools/tripo/orient_rigged_glb.py`. Máquinas e veículos: sem esqueleto. **Confira a prévia de lado e de trás antes de pagar o esqueleto.**

Final comum de todos os prompts:
`…, full body, front view, hand-painted texture, flat even lighting, no baked shadows, simple clean shapes, mobile game asset, low poly`

## Heróis
| arquivo | altura | prompt |
| --- | --- | --- |
| `HER_12_Gutenberg` | 1,8 m | stylized chibi Renaissance printer craftsman, wide leather apron, full beard, artisan cap, holding nothing, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| `HER_12_Gutenberg_TypeTray` (prop) | — | wooden tray of lead metal type letters |
| `HER_13_Colombo` | 1,8 m | stylized chibi 15th century admiral, long naval coat, wide brimmed hat, T-pose, arms straight out to the sides, open empty hands, legs slightly apart (brasão genérico, Bíblia §8.2) |
| `HER_13_Colombo_Spyglass` (prop) | — | brass extended spyglass |
| `HER_14_Leonardo` | 1,8 m | stylized chibi Renaissance polymath, velvet tunic, long wavy beard, soft hat, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| `HER_14_Leonardo_Scroll` (prop) | — | rolled blueprint scroll, small wooden flying machine model |
| `HER_15_Lutero` | 1,8 m | stylized chibi 16th century scholar monk, dark academic robe, broad face, T-pose, arms straight out to the sides, open empty hands, legs slightly apart (heroico, sem caricatura, Bíblia §8.1) |
| `HER_15_Lutero_Hammer` (prop) | — | heavy wooden mallet hammer, parchment scroll |
| `HER_16_Newton` | 1,8 m | stylized chibi baroque scientist, long coat, voluminous curly wig, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| `HER_16_Newton_Prism` (prop) | — | crystal prism, glowing red apple |

## Inimigos (creeps)
| id | arquivo | altura | prompt |
| --- | --- | --- | --- |
| 401 | `CRP_E4_Pikeman` | 1,7 m | stylized chibi pikeman soldier, morion helmet, padded doublet, corrupted purple glowing eyes, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 402 | `CRP_E4_Pirate` | 1,7 m | stylized chibi pirate, bandana, striped shirt, eyepatch, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 403 | `CRP_E4_Censor` | 1,7 m | stylized chibi hooded censor of a fictional order, dark grey robe and deep hood hiding the face, wax seal on the chest, no religious symbols, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 404 | `CRP_E4_Musketeer` | 1,7 m | stylized chibi musketeer, wide feathered hat, tabard, large pavise shield on the back, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 405 | `CRP_E4_ClockworkSoldier` | 1,8 m | stylized chibi clockwork automaton soldier, brass plates, visible gears in the chest, wind-up key on the back, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 406 | `CRP_E4_Homunculus` | 0,9 m | stylized chibi alchemical homunculus, small grey creature with big head and glowing violet eyes, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 407 | `CRP_E4_Ornithopter` | 1,4 m | stylized wooden ornithopter flying machine with canvas wings fully spread out to the sides, no pilot |
| 408 | `CRP_E4_SteamCrawler` | 1,6 m | stylized steam-powered crawler machine on six short mechanical legs spread apart, copper boiler, chimney |
| 409 | `CRP_E4_CannonCart` | 1,5 m | stylized bronze cannon on a wooden cart with iron wheels, no crew |
| 410 | `CRP_E4_Galleon` | 3,0 m | stylized galleon ship on wooden rollers, three masts with sails, cannons along the side, purple glowing cracks |
| 411 | `CRP_E4_BronzeGolem` | 2,2 m | stylized chibi bronze golem, riveted plates, green patina, glowing rune on the chest, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |

## Chefes (Bíblia §6.2)
| fase | arquivo | altura | prompt |
| --- | --- | --- | --- |
| 310 | `BOS_310_Censors` | 2,4 m | stylized chibi grand censor of a fictional order, huge dark hooded robe, face hidden, giant wax seal staff carried on the back, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 320 | `BOS_320_HarborKraken` | 3,0 m | stylized kraken head rising from a pier, six tentacles spread around on the ground, purple glowing eyes |
| 330 | `BOS_330_StormSerpent` | 2,8 m | stylized flying sea serpent with fins like wings spread out, stormy blue scales, lightning glow |
| 340 | `BOS_340_PirateGalleons` | 3,2 m | stylized huge pirate flagship galleon on wooden rollers, black sails with a fictional skull-free emblem |
| 350 | `BOS_350_SiegeEngines` | 3,2 m | stylized corrupted siege engine, armored wooden war wagon with iron plates and a ram, purple glowing seams |
| 360 | `BOS_360_MusketeerFormation` | 2,4 m | stylized chibi musketeer captain, huge feathered hat, wide pavise shield on the back, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 370 | `BOS_370_DogmaticGolem` | 3,2 m | stylized stone and bronze golem covered in chained books and wax seals, fictional order, no religious symbols, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 380 | `BOS_380_CorruptAlchemist` | 2,4 m | stylized chibi corrupted alchemist, leather mask, robe with flasks, violet fumes, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 390 | `BOS_390_AstroAutomaton` | 3,2 m | stylized giant astronomical automaton, brass armillary rings orbiting the body, clockwork face, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 400 | `BOS_400_SteamDreadnought` | 4,0 m | stylized flying steam dreadnought airship, iron hull, huge propellers, smokestacks, purple glowing cracks |

## Onde salvar
- Heróis: `Assets/_ChronoDefense/Art/Heroes/HER_XX_Nome/HER_XX_Nome.glb`
- Inimigos: `Assets/_ChronoDefense/Art/Creeps/E4/`
- Chefes: `Assets/_ChronoDefense/Art/Bosses/`

O importador já conhece todos esses nomes e alturas.

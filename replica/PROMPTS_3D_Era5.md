# Prompts 3D — Era 5 (Contemporânea & Futuro, fases 401–500)

Paleta (Bíblia §4.5): aço `#8E979F`, grafite `#2A2E33`, neon ciano `#22E3F2`, verde-matriz `#3BFF7A`, branco lunar `#F2F4F7`, ouro atômico `#FFB627`. **Sem magenta** (reservado à Entropia). Bíblia §8.2: nenhuma suástica, águia nazista, logo da NASA, emblema da Apollo 11 ou bandeira nacional — emblemas fictícios. §8.4: Einstein, Gandhi, Turing e Armstrong têm direitos de imagem administrados por espólios — verificação jurídica antes do uso comercial.

Mesmas regras das eras anteriores (`PROMPTS_3D_Era1.md`): Tripo **detailed**, `.glb` com texturas de 2048 px, um personagem por geração, armas como props separados, **com esqueleto** (humanoides em T-pose, braços retos, mãos abertas e vazias; quadrúpedes e montarias com as 4 patas retas e afastadas; voadores de asas abertas) e orientado pelo `Tools/tripo/orient_rigged_glb.py`. Máquinas e veículos: sem esqueleto. **Confira a prévia de lado e de trás antes de pagar o esqueleto.**

Final comum de todos os prompts:
`…, full body, front view, hand-painted texture, flat even lighting, no baked shadows, simple clean shapes, mobile game asset, low poly`

## Heróis
| arquivo | altura | prompt |
| --- | --- | --- |
| `HER_17_Napoleon` | 1,7 m | stylized chibi French emperor general, enormous bicorne hat, imperial blue coat, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| `HER_17_Napoleon_Cannon` (prop) | — | small brass field cannon |
| `HER_18_Marx` | 1,8 m | stylized chibi 19th century philosopher, enormous voluminous beard, dark Victorian suit, T-pose, arms straight out to the sides, open empty hands, legs slightly apart (livro + engrenagem; NUNCA foice e martelo, Bíblia §8.2) |
| `HER_18_Marx_Book` (prop) | — | thick leather book with a gear emblem |
| `HER_19_Einstein` | 1,8 m | stylized chibi physicist, wild white hair, sweater and tweed coat, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| `HER_19_Einstein_Chalk` (prop) | — | glowing chalk |
| `HER_20_Bapu` | 1,7 m | stylized chibi thin elderly man, white dhoti and shawl, round glasses, serene, T-pose, arms straight out to the sides, open empty hands, legs slightly apart (sem arma, sem humor, Bíblia §8) |
| `HER_20_Bapu_Staff` (prop) | — | simple wooden walking staff |
| `HER_21_Turing` | 1,8 m | stylized chibi 1940s mathematician, tweed sports jacket, side-parted hair, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| `HER_22_Neil` | 1,9 m | stylized chibi astronaut in a bulky white spacesuit, gold reflective visor, life support backpack, fictional mission patch, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |

## Inimigos (creeps)
| id | arquivo | altura | prompt |
| --- | --- | --- | --- |
| 501 | `CRP_E5_Rifleman` | 1,7 m | stylized chibi early 20th century rifleman, grey greatcoat, helmet, fictional insignia, corrupted glowing eyes, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 502 | `CRP_E5_Grenadier` | 1,7 m | stylized chibi grenadier, gas mask, bandolier, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 503 | `CRP_E5_Agent` | 1,7 m | stylized chibi secret agent, dark trench coat, fedora, sunglasses, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 504 | `CRP_E5_Drone` | 1,0 m | stylized quadcopter combat drone, graphite body, cyan lights, propellers spread out |
| 505 | `CRP_E5_Worker` | 1,4 m | stylized chibi factory worker automaton, yellow hazard stripes, boxy metal body, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 506 | `CRP_E5_Mutant` | 2,0 m | stylized chibi radioactive mutant, hulking, green glowing veins, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 507 | `CRP_E5_CyberSoldier` | 1,9 m | stylized chibi cyber soldier, graphite armor, cyan energy shield generator on the back, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 508 | `CRP_E5_Tank` | 1,8 m | stylized chibi armored tank, rounded hull, short cannon, fictional emblem |
| 509 | `CRP_E5_Zeppelin` | 3,0 m | stylized war zeppelin airship, grey envelope, gondola underneath, fictional emblem |
| 510 | `CRP_E5_MechWalker` | 3,4 m | stylized bipedal mech walker, heavy armor plates, cockpit, standing straight, arms straight out |
| 511 | `CRP_E5_DataWraith` | 1,6 m | stylized ghostly data wraith made of floating green binary code, hooded shape, arms spread out |

## Chefes (Bíblia §6.2)
| fase | arquivo | altura | prompt |
| --- | --- | --- | --- |
| 410 | `BOS_410_WinterGiant` | 3,6 m | stylized chibi frost giant in a fur greatcoat, ice beard, frozen breath, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 420 | `BOS_420_TankMkI` | 2,6 m | stylized rhomboid early tank with tracks around the hull, riveted steel, fictional emblem |
| 430 | `BOS_430_FactoryGolem` | 3,4 m | stylized giant factory golem made of brick and pipes, furnace chest glowing, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 440 | `BOS_440_WarZeppelin` | 3,6 m | stylized giant war zeppelin with gondola and bomb bay, fictional emblem |
| 450 | `BOS_450_AtomicElemental` | 3,0 m | stylized atomic elemental, humanoid of glowing golden energy with orbiting electrons, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 460 | `BOS_460_DiscordArmies` | 2,6 m | stylized chibi warlord made of mixed uniforms of many eras stitched together, fictional insignia, T-pose, arms straight out to the sides, open empty hands, legs slightly apart |
| 470 | `BOS_470_StealthSub` | 2,6 m | stylized stealth submarine on land rollers, matte black hull, periscope |
| 480 | `BOS_480_CipherMachine` | 3,0 m | stylized colossal cipher machine, giant rotor wheels and keyboard, cables, cyan lights |
| 490 | `BOS_490_SentinelMainframe` | 3,2 m | stylized sentinel mainframe server tower with a single red eye, cables like tentacles spread on the ground |
| 500 | `BOS_500_Entropy` | 4,5 m | stylized cosmic entropy devourer, dark violet and magenta body with clock fragments and pieces of every era (mammoth tusk, column, castle tower, gear, antenna) fused together, arms spread out |

## Onde salvar
- Heróis: `Assets/_ChronoDefense/Art/Heroes/HER_XX_Nome/HER_XX_Nome.glb`
- Inimigos: `Assets/_ChronoDefense/Art/Creeps/E5/`
- Chefes: `Assets/_ChronoDefense/Art/Bosses/`

O importador já conhece todos esses nomes e alturas.

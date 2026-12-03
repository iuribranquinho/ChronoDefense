# Prompts 3D — Era 1 (rodada 6: Gara, Krog com esqueleto, inimigos e chefes novos)

Tripo, qualidade **detailed**, exportar **.glb com texturas de 2048 px**. Um personagem por geração; armas são props separados (Bíblia §7.2).

## Regra de pose (para o esqueleto)
- **Humanoides (Gara, Krog):** **T-pose** — braços retos para os lados, mãos abertas e vazias, pernas levemente afastadas. Rig **biped** (ou Mixamo).
- **Quadrúpedes (tigre, hiena, gliptodonte, mamute, rinoceronte, lobo, urso, leão, megatério):** em pé, as 4 patas retas e afastadas, cabeça para a frente, cauda reta para trás, boca fechada. É o equivalente da T-pose para bichos. Rig **quadruped** (o Mixamo não faz quadrúpedes).
- **Voadores (ave do terror, gafanhoto, nuvem):** asas totalmente abertas para os lados, pernas retas para baixo. Rig próprio.

Final comum de todos os prompts:
`…, full body, front view, hand-painted texture, flat even lighting, no baked shadows, simple clean shapes, mobile game asset, low poly`

## Herói
| arquivo | prompt |
| --- | --- |
| `HER_02_Gara` | stylized chibi 3D game character, neolithic farmer woman, rustic woven flax tunic, flint jewelry, braided hair with wheat ornaments, leather sandals, 2.8 heads tall, big head, oversized hands, **T-pose, arms straight out to the sides, open empty hands**, legs slightly apart |
| `HER_02_Gara_Staff` (prop) | wooden staff with wheat bundle top, hand-painted, low poly |
| `HER_02_Gara_Sickle` (prop) | flint sickle, hand-painted, low poly |
| `HER_01_Krog_Rigged` | stylized chibi 3D game character, prehistoric hunter-gatherer man, compact and broad, thick brown fur pelts covering the shoulders, leather wraps, bone necklace, glowing orange tribal body paint, wild hair, 2.8 heads tall, big head, oversized hands, **T-pose, arms straight out to the sides, open empty hands**, legs slightly apart |
| `HER_01_Krog_Spear` (prop) | bone spear with flint tip, oversized, hand-painted, low poly |
| `HER_01_Krog_Torch` (prop) | burning wooden torch, hand-painted, low poly |

**Krog com esqueleto:** salvar como `Art/Heroes/HER_01_Krog/HER_01_Krog_Rigged.glb` (rig **biped/Mixamo**, altura 1,7 m, frente +Z via `orient_rigged_glb.py`). **Não apagar** o `HER_01_Krog.glb` nem as 5 poses: o jogo continua usando as poses até as animações do Mixamo entrarem. Paleta (Bíblia §5.1): pele `#8A5A3B`, fogo `#F26B1D`, osso `#EDE3CF`. Lança e tocha vão sem a mão, como props separados.

## Inimigos (creeps)
| id | arquivo | prompt |
| --- | --- | --- |
| 105 | `CRP_E1_AlphaWolf` | stylized chibi 3D game creature, huge prehistoric alpha wolf, dark grey fur, scarred muzzle, bone trinkets on the neck, standing on four straight legs spread apart, head forward, tail straight back, mouth closed |
| 106 | `CRP_E1_WoollyMammoth` | stylized chibi 3D game creature, giant woolly mammoth, long brown shaggy fur, huge curved tusks, standing on four straight legs spread apart, trunk hanging straight down, tail straight back |
| 107 | `CRP_E1_ArmoredRhino` | stylized chibi 3D game creature, woolly rhinoceros wearing crude armor of stone plates tied with leather straps, two horns, standing on four straight legs spread apart, head forward |
| 108 | `CRP_E1_Locust` | stylized chibi 3D game creature, giant prehistoric locust, green and brown, big eyes, wings fully spread out to the sides, legs straight down |
| 109 | `CRP_E1_SnowTiger` | stylized chibi 3D game creature, white snow sabre-toothed tiger, pale blue stripes, long fangs, standing on four straight legs spread apart, head forward, tail straight back, mouth closed |
| 110 | `CRP_E1_TerrorBird` | stylized chibi 3D game creature, prehistoric terror bird, large hooked beak, dark feathers with red crest, wings fully spread out to the sides, two straight legs |
| 111 | `CRP_E1_Glyptodon` | stylized chibi 3D game creature, glyptodon, giant armadillo with a domed bony shell of hexagon plates, spiked tail club, standing on four straight short legs spread apart |
| 112 | `CRP_E1_CaveHyena` | stylized chibi 3D game creature, prehistoric cave hyena, spotted sandy fur, hunched back, standing on four straight legs spread apart, head forward, tail straight back, mouth closed |

## Chefes
| fase | arquivo | prompt |
| --- | --- | --- |
| 20 | `BOS_020_SabreToothPack` | stylized chibi 3D game boss creature, massive alpha sabre-toothed tiger leader of a pack, white fur with frost, huge fangs, war paint, standing on four straight legs spread apart, head forward |
| 30 | `BOS_030_CaveBear` | stylized chibi 3D game boss creature, enormous cave bear, thick dark brown fur, glowing amber eyes, moss on the back, standing on four straight legs spread apart, head forward |
| 40 | `BOS_040_WoollyRhino` | stylized chibi 3D game boss creature, colossal woolly rhinoceros, giant front horn, shaggy fur, frost on the shoulders, standing on four straight legs spread apart, head lowered forward |
| 50 | `BOS_050_TerrorBird` | stylized chibi 3D game boss creature, giant terror bird, enormous hooked beak, black and crimson feathers, bone ornaments, wings fully spread out to the sides, two straight legs |
| 60 | `BOS_060_LocustCloud` | stylized chibi 3D game boss creature, queen locust of the drought, huge, sandy yellow, glowing eyes, dust swirling around, wings fully spread out to the sides, legs straight down |
| 70 | `BOS_070_Glyptodon` | stylized chibi 3D game boss creature, colossal glyptodon, huge domed shell with glowing cracks, massive spiked tail club, standing on four straight legs spread apart |
| 80 | `BOS_080_Megatherium` | stylized chibi 3D game boss creature, giant ground sloth megatherium, standing on four straight legs spread apart, long claws, thick shaggy fur, sleepy heavy face |
| 90 | `BOS_090_CaveLion` | stylized chibi 3D game boss creature, majestic cave lion, pale golden fur, faint stripes, scars, standing on four straight legs spread apart, head forward, tail straight back |
| 100 | `BOS_100_PrimordialBeast` | stylized chibi 3D game boss creature, primordial beast of entropy, chimera of mammoth tusks, sabre-tooth fangs and glyptodon shell, dark fur with glowing purple cracks, standing on four straight legs spread apart, head forward |

## Onde salvar
`Assets/_ChronoDefense/Art/Heroes/HER_02_Gara/`, `Art/Creeps/E1/`, `Art/Bosses/` (convenção do Claude.md).

## Fila (30/11) — o que falta gerar
1. `HER_01_Krog_Rigged` + lança + tocha (novo)
2. Refazer os reprovados: `CRP_E1_Locust`, `CRP_E1_SnowTiger`, `CRP_E1_ArmoredRhino`, `BOS_040_WoollyRhino`
3. Props da Gara: `HER_02_Gara_Staff`, `HER_02_Gara_Sickle`
4. Chefes ainda não gerados: `BOS_050` a `BOS_100`
Dica do relatório: conferir a prévia de lado e de trás **antes** de pagar o rig (o BOS_040 perdeu as patas traseiras).

## Campeões animados (02/12) — Hunyuan 3D, um modelo por geração

Mesmo caminho do Caçador: personagem em **T-pose com as mãos vazias** (o Mixamo põe o esqueleto) e cada item gerado **sozinho**, em outra geração. O jogo prende o item na mão e usa o mesmo item como projétil 3D. Conferir a prévia de lado e de trás antes de baixar.

| arquivo | prompt |
| --- | --- |
| `TWR_E1_Hunter` (feito) | caçador com capuz de lobo, lança separada (`TWR_E1_Hunter_Spear`) |
| `TWR_E1_Thrower` (Catapulta de Pedra) | stylized chibi 3D game character, huge muscular prehistoric stone thrower, broad shoulders, thick arms, mammoth fur vest, leather wraps on forearms, braided beard, red ochre war paint, 2.8 heads tall, big head, oversized hands, T-pose, arms straight out to the sides, open empty hands, legs slightly apart, full body, front view, hand-painted texture, flat even lighting, no baked shadows, simple clean shapes, mobile game asset, low poly |
| `TWR_E1_Thrower_Boulder` (projétil) | single round grey boulder, rough stone with moss patches and a few cracks, chunky stylized shape, centered, hand-painted texture, flat even lighting, no baked shadows, mobile game asset, low poly |
| `TWR_E1_Shaman` (Xamã) | stylized chibi 3D game character, old prehistoric shaman, hunched, deer antler headdress, cloak of feathers and fur, bone and tooth necklaces, glowing blue spiral body paint, long white beard, 2.8 heads tall, big head, oversized hands, T-pose, arms straight out to the sides, open empty hands, legs slightly apart, full body, front view, hand-painted texture, flat even lighting, no baked shadows, simple clean shapes, mobile game asset, low poly |
| `TWR_E1_Shaman_Staff` (fica na mão) | gnarled wooden shaman staff, straight and vertical, top shaped like an open claw cradle, feathers and small bones tied with leather near the top, hand-painted texture, flat even lighting, no baked shadows, mobile game asset, low poly |
| `TWR_E1_Shaman_Orb` (projétil) | single glowing magic orb, swirling bright cyan and blue energy inside a translucent sphere, small runes floating around it, centered, hand-painted texture, flat even lighting, no baked shadows, mobile game asset, low poly |
| `TWR_E1_Guardian` (Guardião, inteiro com os itens) | stylized chibi 3D game character, prehistoric tribal guardian warrior chief, sturdy and stocky, bone and wood plate armor on the chest and shoulders, sabre-tooth skull helmet, fur cape, leather boots, round wooden hide shield strapped flat on the left forearm, short heavy wooden club with flint shards gripped in the right hand pointing straight down, 2.8 heads tall, big head, oversized hands, T-pose, arms straight out to the sides, legs slightly apart, full body, front view, hand-painted texture, flat even lighting, no baked shadows, simple clean shapes, mobile game asset, low poly |

Observações:
- O Guardião não arremessa (ele chama os 3 soldados): sai inteiro, com clava e escudo no mesmo modelo. Se o Mixamo não conseguir montar o esqueleto por causa do escudo, gerar os itens separados.
- Na Catapulta de Pedra, o personagem arremessa a pedra com as duas mãos por cima da cabeça (animação "Throw" de duas mãos do Mixamo).
- No Xamã, o cajado fica na mão e o orbe sai da ponta dele.

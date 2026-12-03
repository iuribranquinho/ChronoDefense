# Fila de modelos 3D — o que gerar primeiro (30/11)

Ordem pensada para gastar os créditos do Tripo onde o jogador mais olha. Os números de aparição vêm do robô de balanceamento (`COUNT=1 mono bot.exe`), somando as 500 fases.

Os prompts de cada modelo estão em `PROMPTS_3D_Era1.md` … `PROMPTS_3D_Era5.md`. Esta lista só diz **a ordem**.

**Já existem:** Krog (com esqueleto, lança, tocha e 5 animações), Gara (com esqueleto e 5 animações), 8 inimigos da Era 1, chefes 010, 020 e 030, 4 torres da Era 1 e o cenário da tundra.

**Regra que vale para todos:** humanoide em T-pose, braços retos e mãos vazias; animal em pé nas quatro patas afastadas, boca fechada. Confira a prévia de lado e de trás antes de pagar o esqueleto.

## Prioridade 1 — o inimigo básico de cada era (4 modelos cobrem 400 fases)

Aparecem em **todas as 100 fases** da sua era e são, de longe, o que mais se vê na tela. Todos são humanos, então dá para animar no Mixamo (ver "Inimigos animados" no fim).

| # | arquivo | aparições | fases | primeira |
| --- | --- | --- | --- | --- |
| 1 | `CRP_E2_Spearman` | 15.716 | 100 | 101 |
| 2 | `CRP_E3_Raider` | 11.870 | 100 | 201 |
| 3 | `CRP_E4_Pikeman` | 7.473 | 100 | 301 |
| 4 | `CRP_E5_Rifleman` | 5.335 | 100 | 401 |

## Prioridade 2 — o primeiro herói de cada era

O herói fica na tela a fase inteira. Ordem de desbloqueio:

| # | arquivo | era |
| --- | --- | --- |
| 5 | `HER_03_Hammurabi` + `_Stele` | 2 |
| 6 | `HER_08_AlMuallim` ⚠ revisão cultural antes (Bíblia §8.1) — se ainda em aberto, pule para `HER_09_Karolus` | 3 |
| 7 | `HER_12_Gutenberg` + `_TypeTray` | 4 |
| 8 | `HER_17_Napoleon` + `_Cannon` | 5 |

## Prioridade 3 — refazer os reprovados da Era 1

A Era 1 é a que todo jogador vê. O gafanhoto aparece pouco em fases, mas em enxame (5.705 vezes).

| # | arquivo | aparições | fases |
| --- | --- | --- | --- |
| 9 | `CRP_E1_Locust` | 5.705 | 20 |
| 10 | `CRP_E1_ArmoredRhino` | 214 | 28 |
| 11 | `CRP_E1_SnowTiger` | 285 | 20 |
| 12 | `HER_02_Gara_Staff`, `HER_02_Gara_Sickle` (adereços) | — | — |

## Prioridade 4 — inimigos frequentes (30 fases ou mais)

| arquivo | aparições | fases | humano? |
| --- | --- | --- | --- |
| `CRP_E4_Musketeer` | 1.223 | 90 | sim |
| `CRP_E3_ManAtArms` | 1.505 | 70 | sim |
| `CRP_E5_CyberSoldier` | 657 | 70 | sim |
| `CRP_E2_Hoplite` | 1.325 | 60 | sim |
| `CRP_E2_Gaul` | 2.398 | 40 | sim |
| `CRP_E2_Chariot` | 531 | 40 | não |
| `CRP_E4_Censor` | 392 | 40 | sim |
| `CRP_E5_Agent` | 273 | 40 | sim |
| `CRP_E4_Homunculus` | 1.548 | 30 | sim |
| `CRP_E3_Crow` | 1.231 | 30 | não |
| `CRP_E2_Harpy` | 935 | 30 | não |
| `CRP_E5_Worker` | 709 | 30 | sim |
| `CRP_E3_Archer` | 564 | 30 | sim |
| `CRP_E4_Ornithopter` | 534 | 30 | não |
| `CRP_E3_Berserker` | 475 | 30 | sim |
| `CRP_E4_Pirate` | 429 | 30 | sim |
| `CRP_E5_Drone` | 388 | 30 | não |
| `CRP_E2_Scorpion` | 343 | 30 | não |
| `CRP_E5_Grenadier` | 256 | 30 | sim |
| `CRP_E3_Knight` | 253 | 30 | não (cavalo) |

## Prioridade 5 — chefes da Era 1 que faltam

`BOS_040_WoollyRhino` (refazer: perdeu as patas traseiras), `BOS_050` … `BOS_100`. Cada chefe aparece em uma fase só, por isso ficam depois dos inimigos comuns. Os da Era 1 vêm antes porque todo jogador passa por eles.

## Prioridade 6 — o resto

- Inimigos de 10 a 20 fases: PlagueRat (2.565 aparições), HorseArcher, Mummy, DuneRaider, DataWraith, Mutant, ClockworkSoldier, BronzeGolem, SteamCrawler, Shade, Legionary, Shinobi.
- Os outros heróis das Eras 2 a 5, na ordem do número.
- Chefes 110 a 500.
- Por último, os que aparecem só como convocação de chefe (1 a 5 vezes no jogo todo): WarElephant, Testudo, Zeppelin, Tank, MechWalker, Galleon, CannonCart, SiegeTower, SiegeRam. Enquanto não existirem, o jogo usa a figura 2D.

## Inimigos animados (Mixamo)

Os inimigos são desenhados em lote, sem GameObject (regra de desempenho do GDD §3.5), então não usam Animator como os heróis. Para eles, o editor grava alguns quadros da caminhada do Mixamo como malhas prontas, e o jogo troca de quadro conforme o inimigo anda. Funciona com qualquer humano da lista acima:

1. Gere o modelo no Tripo em T-pose, sem esqueleto (o Mixamo põe o dele).
2. Suba o `.glb` convertido no Mixamo (eu converto para FBX, como fiz com a Gara).
3. Baixe uma caminhada **In Place, With Skin** e salve como `Art/Creeps/E<n>/Anim/<arquivo>@Walk.fbx`.
4. Rode **Tools ▸ Chrono ▸ Importar modelos 3D**: os quadros saem sozinhos.

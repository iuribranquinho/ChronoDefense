# Áudio — o que existe e o que vale trocar por áudio profissional

Todos os sons atuais são **sintetizados por código** (`Tools/gen_audio.py`, numpy) e ficam em
`Assets/_ChronoDefense/Resources/Audio/`. Servem para o teste fechado. Para trocar um som, basta pôr um arquivo
com **o mesmo nome** (WAV ou OGG) na mesma pasta — o código (`UI/GameAudio.cs`) carrega pelo nome. As regras de
importação (`Editor/AudioImportRules.cs`) já deixam música em streaming Vorbis e efeitos em ADPCM, tudo mono.

Para gerar de novo (ex.: depois de mexer no script): `python Tools/gen_audio.py`.

## Lista (prioridade de troca: 1 = trocar primeiro)
| Arquivo | Quando toca | Duração | Prioridade | Pedido para quem for produzir |
|---|---|---|---|---|
| MUS_Menu | menu, saga, hub (loop) | 34 s | **1** | Loop calmo pré-histórico: flauta de osso, tambor de pele grave, tapete suave; 80–90 BPM; sem voz; emendar sem clique no fim. 60–90 s. |
| MUS_Match | partida (loop) | 34 s | **1** | Loop de tambores tribais com tensão crescente; 110–120 BPM; marimba/corda dedilhada no baixo; 60–90 s; uma versão "chefe" (mais intensa) seria um bônus. |
| SFX_Victory | vitória | 2,0 s | **1** | Fanfarra curta de sopros/flauta + tambor, alegre. |
| SFX_Defeat | derrota | 2,4 s | 2 | Frase descendente triste em trompa/chifre, sem exagero. |
| SFX_ImpactStone | pedra da Catapulta no chão | 0,55 s | **1** | Baque pesado de pedra + terra e cascalho espalhando. Toca muito: 3–4 variações. |
| SFX_ThrowSpear | Caçador arremessa | 0,22 s | 2 | Zunido curto de lança no ar. 3 variações. |
| SFX_ThrowStone | Catapulta dispara | 0,32 s | 2 | Rangido de madeira + zunido grave. 2–3 variações. |
| SFX_ImpactOrb | orbe do Xamã acerta | 0,45 s | 2 | Sino/brilho mágico curto. |
| SFX_EnemyDeath | inimigo derrotado | 0,22 s | **1** | "Puf" curto e suave (toca dezenas de vezes por onda: nada irritante). 3 variações. |
| SFX_Boss | chefe aparece | 1,5 s | 2 | Rugido de mamute/fera grande com tambor grave. |
| SFX_WaveStart | onda começa | 1,2 s | 3 | Chifre de chamada + dois tambores. |
| SFX_Build | campeão colocado | 0,5 s | 3 | Baque de madeira + brilho curto. |
| SFX_Upgrade | melhoria comprada | 0,8 s | 3 | Arpejo ascendente brilhante. |
| SFX_Sell | venda | 0,55 s | 3 | Moedas descendo. |
| SFX_Coin | fim de onda (bônus de ouro) | 0,4 s | 3 | Duas moedas/sininho. |
| SFX_Leak | inimigo passou | 0,4 s | 2 | Baque grave de "dano na base". |
| SFX_Skill | habilidade do herói | 0,9 s | 2 | Sopro de fogo + estalos. (Ideal: um por herói.) |
| SFX_LevelUp | herói sobe de nível | 1,0 s | 3 | Arpejo de sinos. |
| SFX_Power | poder usado | 0,8 s | 3 | Explosão mágica grave. |
| SFX_Click | qualquer botão | 0,07 s | 3 | "Toc" de madeira bem curto. |

## Onde buscar (Iuri decide; nada foi baixado)
- Encomendar a um músico/sound designer (ex.: freelancers) pedindo **licença comercial** por escrito.
- Bibliotecas com licença comercial clara (conferir a licença de cada arquivo antes de usar).
- Evitar qualquer música/efeito de outros jogos ou de vídeos.

## Observações técnicas
- Cada som tem intervalo mínimo entre repetições e variação de tom (`GameAudio.MinInterval/PitchJitter`): com
  variações de arquivo dá para soar ainda mais natural — se vierem `SFX_ImpactStone_2`, `_3`… o código precisa de
  um ajuste pequeno para sortear (não feito).
- Volumes base por som em `GameAudio.BaseVolume`; música a 60% do volume escolhido.

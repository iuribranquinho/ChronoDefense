# Balanceamento — robô jogando as 500 fases (30/11)

Ferramenta: `Tools/balance_bot` (simulação real do jogo, fora do Unity). O robô é um jogador **mediano**: sem poderes, sem Continuar, estratégia simples. Meta: vencer as fases comuns perdendo algumas vidas, e achar os picos de dificuldade e os bugs.

## Bugs que o robô achou (corrigidos)
1. **Voadores voavam por fora da tela.** No mapa *Pedras Erguidas* a entrada e a saída ficam do mesmo lado; em linha reta, as Aves do Terror e os Gafanhotos passavam a 36 m do centro, onde nenhuma torre alcança. Fases 43, 44, 51, 52, 83, 84, 91 e 92 eram impossíveis. Agora **voadores seguem a pista** (como os balões do BTD6); só não são segurados pelos soldados do Guardião.
2. **Empurrão longo era descartado nas curvas.** O empurrão (Falange do Alexandros, 8 m) recuava em linha reta e, se caísse fora da pista, não acontecia. Agora recua pela pista em passos de 0,5 m.

## Ajustes de balanceamento
- **Ameaça de cada inimigo** (orçamento das ondas) agora pesa velocidade (rápido vale mais), voo (+30%) e camuflagem (+80%). Antes, carros de guerra rápidos e sombras camufladas vinham em quantidade demais.
- **Era 2 recomeça a rampa** de dificuldade (o ouro inicial volta a 300 na fase 101): capítulo 11 = 1, capítulo 20 = 6,4.
- **Inimigo de base da Era 2:** lanceiro (cap. 11–15), hoplita (16–19), legionário (20).
- **Chefes dos capítulos 2+:** vida ×0,65; os da Era 2 mais −25%; Fera Primordial, Elefantes de Aníbal e Colosso mais um pouco.
- **Capítulo 19:** tropas leves de apoio (gauleses e lanceiros) — é a vez do Julius; Sombra mais fraca (110 de vida, 1,7 m/s).
- Velocidades dos voadores revistas depois que passaram a seguir a pista.

## Resultado final (vidas que sobraram, de 20)
```
cap 1: 10/10  20 20 20 20 20 19 19 16 20 20
cap 2: 10/10  16 16 13 18 17 17 17 16  9 18
cap 3: 10/10  16 15 10 12 15 13 10  5 11 11
cap 4: 10/10  15 15 20 20 20 20 20 20 20 20
cap 5: 10/10  20 20 20 20 20 20 20 20 20 20
cap 6: 10/10  20 20 20 20 20 20 20 20 20 20
cap 7: 10/10  20 20 20 20 20 20 20 20 20 20
cap 8: 10/10  20 20 20 20 20 20 20 20 20 20
cap 9:  8/10  20 20 20 20 16 15  0  0 20 18
cap10:  9/10  20 20 20 20 20 20 20 20 20  0
cap11: 10/10  19 19 17 19 19 19 18 18 15 18
cap12: 10/10  14 13 16 18 18 18 17 17 14 15
cap13: 10/10  12 12  9 17 17 17 14  8 15 16
cap14: 10/10  17 17 16 16 15 10 14 10  4  5
cap15: 10/10  13 14 15 18 18 17 17 16  3 17
cap16: 10/10  20 20 20 20 19 18  8  6 10 19
cap17: 10/10  20 20 20 20 20 20 16 14  9 16
cap18: 10/10  20 20 19 16 17 15 10 10  7 17
cap19:  7/10  20 20 19 11 15  6  0  0  4  0
cap20:  9/10  14 14 14 16 17 16 16 16 16  0
total: 193/200
```
Antes dos ajustes: 117/200.


## Era 3 — Idade Média (fases 201–300)
Ajustes: rampa mais suave (cap. 30 = 4,15; a pressão da era já é ×1,5), pico das fases 7–8 menor (33% do orçamento para o inimigo novo), base = saqueador (cap. 21–24) e soldado franco (25–30), soldado franco mais leve (240 de vida, armadura 35), chefes −40%.
```
cap21: 10/10  20 20 18 16 16 16 13  9 12 17
cap22: 10/10  15 14 14 13  6  5  3  5  5 10
cap23: 10/10  11 10  6  7  7  5  3  1  7  9
cap24: 10/10  12 16 17 16 16 20 20 19 14 19
cap25:  9/10  20 20 20 19 19 19 16 13 18  0
cap26: 10/10  20 20 20 20 20 20 20 20 20 15
cap27:  9/10  20 20 20 20 20 20 20 20 20  0
cap28: 10/10  20 20 20 20 20 20 19 19 20 19
cap29:  8/10  20 20 20 19 11  8  0  0 12  9
cap30:  8/10  20 20 19 17 12 10  4  0  9  0
total da Era 3: 94/100 · as três eras: 287/300
```
Difíceis: chefes 250 (Clã Shinobi, salta e é camuflado), 270 (Ratos da Peste, 60 ratos que regeneram) e 300 (Grande Bombarda); picos 287–288 e 297–298. Capítulos 22–23 (camuflados e corvos) deixam poucas vidas.

## O que continua difícil (de propósito ou a decidir jogando)
- **Fases 87–88** (pico do capítulo 9: Lobos Alfa que soltam lobos).
- **Fases 187–188 e o chefe 190** (sombras camufladas): pedem 3–4 campeões com detecção de camuflagem.
- **Chefes 100 e 200** (fim de era): o robô perde sem poderes. Com Poderes/herói bem usado devem ser vencíveis — confirme jogando.
- **Capítulos 5–8 ficaram fáceis** para o robô (20 vidas). Se no celular também parecerem fáceis, dá para subir a rampa da Era 1 nesses capítulos.


## Rodada da tarde (30/11): as 500 fases de uma vez
Antes destes ajustes, com as 5 eras prontas: **463/500**. Depois: **491/500**.

Ajustes:
- **Fases 7–8 da Era 1:** no máximo +2 tigres e menos lobos (o robô terminava com 2 e 7 vidas; agora 19 e 17).
- **Fases-pico (7–8 de cada capítulo):** as ondas 13–16 quase não crescem mais (+25% por onda em vez de +100%) e, depois da fase 80, o inimigo novo ocupa 30% do orçamento (antes 40%). O robô perdia as 20 vidas por **quantidade** de tropa leve no fim, não por falta de torre certa.
- **Fim da Era 4 (cap. 38–40) e toda a Era 5:** ondas 10% mais enxutas.
- **Sombra do Vale (cap. 19):** 120 de vida e 1,45 m/s (vazava inteira com 150 e 1,6).
- **Fases de chefe depois da Era 1:** as ondas 1–9 têm a intensidade da fase 6, não da 8 (as fases 200, 300 e 400 eram perdidas antes de o chefe aparecer).
- **Chefes:** Alquimista Corrompido (380) e Exércitos da Discórdia (460) perderam o traço *Regenera* (com a fase de regeneração por cima, eram invencíveis). Clã Shinobi (250) salta 3 m a cada 8 s (antes 5 m a cada 6 s: cruzava o mapa em 90 s). Vida ajustada em `MvpDataGenerator.BossTune`: Fera Primordial (100) ×0,65, Shinobi ×0,55, Mainframe Sentinela (490) ×0,4, Submarino (470) e Entropia (500) ×0,6, Ratos da Peste (270) e Elemental Atômico (450) ×0,8.

Resultado (vidas que sobraram, de 20; Era 5 pode passar de 20 por causa do escudo do Núcleo):
```
cap 1: vitórias 10/10  vidas 20 20 20 20 20 20 19 17 20 19
cap 2: vitórias 10/10  vidas 16 16 13 18 17 17 17 16  9 18
cap 3: vitórias 10/10  vidas 16 15 10 13 15 14 10  6 11 11
cap 4: vitórias 10/10  vidas 15 15 16 20 19 20 20 20 20 20
cap 5: vitórias 10/10  vidas 20 20 20 20 20 20 20 20 20 20
cap 6: vitórias 10/10  vidas 20 20 20 20 20 20 20 20 20 20
cap 7: vitórias 10/10  vidas 20 20 20 20 20 20 20 20 20 20
cap 8: vitórias 10/10  vidas 20 20 20 20 20 20 20 20 20 20
cap 9: vitórias 10/10  vidas 20 20 20 20 20 18  6 10 20 20
cap10: vitórias 10/10  vidas 20 20 20 20 20 20 20 20 20 20
cap11: vitórias 10/10  vidas 19 19 17 19 19 19 18 18 15 19
cap12: vitórias 10/10  vidas 14 14 16 18 18 18 18 17 11 17
cap13: vitórias 10/10  vidas 13 12 11 18 18 17 17 16 15 17
cap14: vitórias 10/10  vidas 18 17 17 17 15 14 13 10 12 14
cap15: vitórias 10/10  vidas 17 16 19 20 19 17 15 20 16 18
cap16: vitórias 10/10  vidas 20 20 20 20 20 20 17 16 19 20
cap17: vitórias 10/10  vidas 20 20 20 20 20 20 20 20 20 20
cap18: vitórias 10/10  vidas 20 20 20 20 20 20 20 20 20 20
cap19: vitórias 10/10  vidas 20 20  8  2 11  4 15  1  7 20
cap20: vitórias  8/10  vidas 20 20 17 20 20 20  4  0 19  0
cap21: vitórias 10/10  vidas 16 14 12 15 14 13 11  9  9 11
cap22: vitórias 10/10  vidas 14 14 15 15 14 13 11 11 12 17
cap23: vitórias 10/10  vidas 11 10  6  8  8  5  2  3  7 10
cap24: vitórias 10/10  vidas 12 16 17 16 16 20 20 19 14 20
cap25: vitórias 10/10  vidas 20 19 19 19 19 18 17 17 16 18
cap26: vitórias 10/10  vidas 18 18 20 20 20 20 20 20 20 17
cap27: vitórias 10/10  vidas 20 20 20 20 20 20 20 20 20 20
cap28: vitórias 10/10  vidas 20 20 20 20 20 20 20 20 20 20
cap29: vitórias 10/10  vidas 20 20 20 20 20 20 19 20 20 10
cap30: vitórias  8/10  vidas 20 18 20 10 10  2  0  1 12  0
cap31: vitórias 10/10  vidas 12 10  8 10  9  8 12 10  6  7
cap32: vitórias 10/10  vidas 14 13 13 13 14 12 10 10  6  9
cap33: vitórias 10/10  vidas 12 12 10 16 15 15 15 14 14 15
cap34: vitórias 10/10  vidas 15 17 15 17 15 15 19 19 19 13
cap35: vitórias 10/10  vidas 20 20 20 20 20 19 19 18 18 17
cap36: vitórias 10/10  vidas 19 19 19 18 18 18 17 16 20 19
cap37: vitórias 10/10  vidas 20 20 20 20 20 20 20 20 20 20
cap38: vitórias 10/10  vidas 20 20 20 20 20 20 20 20 20 20
cap39: vitórias 10/10  vidas 20 20 20 20 20 20 18 16 17 17
cap40: vitórias  7/10  vidas 20 20 20 15 17  9  0  0  1  0
cap41: vitórias 10/10  vidas 20 20 19 16 14 15 11  2  4  7
cap42: vitórias 10/10  vidas 16 16 15 12 11 12 15 14 12 16
cap43: vitórias 10/10  vidas 14 14 12 12 14 10  9  9 10  5
cap44: vitórias 10/10  vidas 25 25 25 25 25 25 25 25 25 21
cap45: vitórias 10/10  vidas 24 24 25 25 25 25 24 24 24 25
cap46: vitórias 10/10  vidas 20 20 19 19 18 20  9  1  7  4
cap47: vitórias  9/10  vidas 20 20 20 20 10  4  3  8  5  0
cap48: vitórias 10/10  vidas 20 20 20 20 20 20 20 20 20 19
cap49: vitórias 10/10  vidas 20 20 20 19 18 18 17 13 20 16
cap50: vitórias  9/10  vidas 20 20 20 20 20 20 18 18 19  0
total vitórias 491 / 500
```

O que o robô ainda perde (de propósito — são os finais de era; com Poderes e herói bem usado devem passar):
- **Fases 198, 297, 397–398:** pico do último capítulo das eras 2, 3 e 4.
- **Chefes 200, 300, 400 e 500** (finais de era) e **470** (Submarino Furtivo, camuflado e saltando).
Confirme jogando: se no celular também forem impossíveis, o próximo passo é baixar a escolta desses chefes.

### Ajuste final da tarde: finais de era
- **Capítulos 20, 30, 40 e 50:** nas fases-pico o inimigo novo ocupa 24% do orçamento, e a escolta do chefe vem pela metade.
- **Chefes de fim de era:** Colosso de Rodes ×0,45 (e solta 1 testudo + 4 legionários, antes 2 + 6), Grande Bombarda e Dreadnought ×0,6 (o Dreadnought solta 4 + 5 ornitópteros, antes 6 + 8).
- **Capítulo 40:** ondas 20% mais enxutas que o resto da Era 4.

Resultado: **496/500** na rodada completa (nenhuma fase piorou) e, com o ajuste do capítulo 40, as fases 397 e 400 também passam.
Ainda perde: **398** (pico final da Era 4, sobra pouco), **470** (Submarino Furtivo) e **500** (a Entropia, chefe final). Ficam como os desafios que pedem Poderes.

## Madrugada de 01/12 — 499/500

| Fase | Antes | Agora | O que mudou |
| --- | --- | --- | --- |
| 397–398 (pico do cap. 40) | perdia nas ondas 12–16 | 13 e 10 vidas | fases-pico 7–8 do capítulo 40 com orçamento 0,60 (o resto do capítulo segue 0,68) |
| 470 (Submarino Furtivo) | perdia: 10 vidas nas ondas 5–9 e 10 no chefe | 13 vidas | chefe camuflado: ondas antes dele com intensidade da fase 5 (não 6) e escolta pela metade; vida do submarino ×0,38 (antes ×0,6) |

A regra do chefe camuflado vale também para a 490 (Sentinela), que passou de 16 para 18 vidas. Nenhuma outra fase piorou (rodada completa comparada com a da tarde, `v20_all.txt` → `bot_v16.txt`).

Ainda perde: **500** (a Entropia), de propósito: é o desafio final, pede Poderes.

Novidades do robô:
- `WAVES=1 mono bot.exe L L` mostra em que onda cada inimigo vazou (`CRP_E5_Mutant@8:1`).
- `COUNT=1 mono bot.exe` lista quantas vezes cada inimigo aparece nas 500 fases (usado na `FILA_3D.md`).


---

## Rodada de 03/12 (sessão autônoma, Bloco 6): Era 1 nas três dificuldades
O robô (`Tools/balance_bot`) agora aceita a dificuldade: `DIFF=0` Fácil, `DIFF=1` Médio, `DIFF=2` Difícil
(ex.: `DIFF=2 ./build_and_run.sh 1 100`). Mesmo jogador mediano de antes, sem poderes e sem Continuar.

### Resultado (vidas que sobraram; Fácil começa com 30, Médio 20, Difícil 10)
```
== Fácil: 100/100
cap  1: 10/10  30 30 30 30 30 30 30 30 30 30   (de 30)
cap  2: 10/10  30 30 29 29 29 29 29 29 27 29   (de 30)
cap  3: 10/10  30 30 30 30 30 30 28 29 30 29   (de 30)
cap  4: 10/10  30 30 30 30 30 30 30 30 30 30   (de 30)
cap  5: 10/10  30 30 30 30 30 30 30 30 30 30   (de 30)
cap  6: 10/10  30 30 30 30 30 30 30 30 30 30   (de 30)
cap  7: 10/10  30 30 30 30 30 30 30 30 30 30   (de 30)
cap  8: 10/10  30 30 30 30 30 30 30 30 30 30   (de 30)
cap  9: 10/10  30 30 30 30 30 30 30 30 30 30   (de 30)
cap 10: 10/10  30 30 30 30 30 30 30 30 30 30   (de 30)
== Médio: 100/100
cap  1: 10/10  20 20 20 20 20 20 19 17 20 19   (de 20)
cap  2: 10/10  16 16 13 18 17 17 17 16  9 18   (de 20)
cap  3: 10/10  16 15 10 13 15 14 10  6 11 11   (de 20)
cap  4: 10/10  15 15 16 20 19 20 20 20 20 20   (de 20)
cap  5: 10/10  20 20 20 20 20 20 20 20 20 20   (de 20)
cap  6: 10/10  20 20 20 20 20 20 20 20 20 20   (de 20)
cap  7: 10/10  20 20 20 20 20 20 20 20 20 20   (de 20)
cap  8: 10/10  20 20 20 20 20 20 20 20 20 20   (de 20)
cap  9: 10/10  20 20 20 20 20 18  6 10 20 20   (de 20)
cap 10: 10/10  20 20 20 20 20 20 20 20 20 20   (de 20)
== Difícil (regras novas): 74/100
cap  1:  7/10  10  0  3  3  7  2  0  0  9  6   (de 10)
cap  2:  9/10   6  6  1  7  6  3  0  1  7  6   (de 10)
cap  3:  2/10   3  1  0  0  0  0  0  0  0  0   (de 10)
cap  4: 10/10   6  5 10 10 10 10  9  7 10 10   (de 10)
cap  5: 10/10  10 10 10 10 10 10 10  8 10 10   (de 10)
cap  6:  9/10  10 10 10  6  1  0  9  8 10 10   (de 10)
cap  7:  7/10  10 10  6  2  3  2  0  0  5  0   (de 10)
cap  8:  8/10  10 10 10 10 10  9  0  0  8 10   (de 10)
cap  9:  3/10   3  3  0  0  0  0  0  0  0  4   (de 10)
cap 10:  9/10  10 10 10  9 10  8 10 10 10  0   (de 10)
== Difícil (regras antigas): 53/100
```

### Ajuste feito: regras do Difícil (`Data/MatchRules.cs`)
Com as regras antigas (inimigos ×1,10 de velocidade, ouro inicial normal) o Difícil dava **53/100** e 12 das derrotas
aconteciam nas **ondas 1–3**: o ouro só pagava dois campeões e a primeira matilha de lobos, mais rápida, passava.
Duas variantes testadas na Era 1 inteira: (A) velocidade ×1,05 + ouro inicial +10% e (B) ×1,10 + ouro +20% —
as duas deram 74/100. Ficou a **A**: nenhuma derrota nas 3 primeiras ondas; as derrotas restantes estão nos picos
(fases 7–8 dos capítulos), no capítulo 3 (tigres-das-neves) e no capítulo 9 (lobos alfa) — onde o jogo quer ser difícil.
Não precisa regerar dados (é regra de partida). Testes EditMode continuam verdes (160).

### Leitura
- **Nenhuma fase da Era 1 trava** nas três dificuldades: todas chegam ao fim (vitória ou derrota), nenhuma passa do
  limite de 3 h de jogo do robô. Os **10 chefes aparecem** (fases 10, 20…100; teste `Era1ChaptersTests`).
- **Fácil**: 100/100 quase sem perder vida — como deve ser para quem está começando.
- **Médio**: 100/100. Os mais apertados: 28 (6 vidas), 87 (6), 29/38/89 (~10). **Capítulos 5–8 e 10 ficam em
  20/20** para o robô: fáceis para quem já entendeu o jogo. **Decisão: não mexer antes do teste fechado** (mudar a
  rampa exige regerar as 500 fases e reequilibrar o Difícil de novo); perguntar aos testadores. Se confirmarem,
  o ponto é `MvpDataGenerator.ChapterRamp` (Era 1 = capítulo; um fator ~1,2 nos capítulos 5–8 é o primeiro teste).
- **Difícil**: 74/100 — o robô não usa poderes nem herói com esperteza; um jogador bom deve passar mais.

### Economia (Ouro do Tempo, Médio, primeira vitória)
- Era 1 inteira com 3 estrelas: **~21.000 de ouro** (2 estrelas: ~17.600) + ~1.200 dos níveis da conta; a conta
  chega por volta do **nível 50**.
- **Saber Ancestral** (14 nós, 25 pontos, 1 ponto por nível) fecha no nível 26 — mais ou menos na metade da Era 1. Ok.
- **Onde gastar o ouro hoje**: poderes (40–60 cada; ~240 para um de cada), a Moldura de Âmbar (600) e o Continuar.
  Sobra muito ouro no fim da Era 1 → para a versão de produção vale criar mais coisas compráveis com ouro
  (cosméticos, heróis antecipados, baú de poderes). Para o teste fechado não atrapalha.

## Escopo do teste fechado (decidido em 03/12)
- **Só a Era 1 liberada** (fases 1–100, 10 chefes). Eras 2–5 continuam nos dados, mas o mapa da saga mostra
  "Em breve! A próxima era chega numa atualização." ao tentar passar do capítulo 10
  (`Core/ReleaseScope.cs`, `MaxPlayableEra = 1`; teste `ReleaseScopeTests`). Para testar as outras eras no Editor,
  pôr 5 e voltar a 1 antes do AAB de loja.
- Missões, Desafio do Dia e Odisseia já usam só fases da Era 1.

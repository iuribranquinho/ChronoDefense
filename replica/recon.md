# Mapa de reconhecimento: Bloons TD 6 (Android)

Escopo: visão geral do jogo inteiro (partida, menus, progressão, eventos e monetização), com mais detalhe no loop da partida
Para: Chrono Defense, o tower defense histórico (Unity 6 / URP, Android). O BTD6 é referência de design, não algo para copiar
Data: 2026-11-29
Método: só fontes públicas (wikis, lojas de apps, imprensa). O APK enviado **não** foi aberto nem descompilado.

## Fontes

| # | fonte | URL | o que deu |
| --- | --- | --- | --- |
| 1 | App Store (página oficial) | https://apps.apple.com/app/id1118115766 | lista oficial de recursos: 26 torres, 18 heróis, paragons, co-op, loja de troféus |
| 2 | App Store (CA) | https://apps.apple.com/ca/app/bloons-td-6/id1118115766 | 70+ mapas, 100+ melhorias de Conhecimento, poderes e Insta Monkeys, offline |
| 3 | Play Store (dados do app) | https://mixrank.com/playstore/apps/com.ninjakiwi.bloonstd6 | nota 4,8, ~380 mil avaliações, classificação Livre |
| 4 | Wikipedia | https://en.wikipedia.org/wiki/Bloons_TD_6 | visão 2,5D, heróis, linha de visão, moedas |
| 5 | Blooncyclopedia: BTD6 | https://www.bloonswiki.com/BTD6 | nível/XP, desbloqueio de torres, propriedades dos balões |
| 6 | Blooncyclopedia: Dificuldade | https://www.bloonswiki.com/Difficulty | o que a dificuldade altera |
| 7 | Blooncyclopedia: modos | https://www.bloonswiki.com/Template:BTD6_mode_nav | lista de modos por dificuldade |
| 8 | Guia de modos (Kosgames) | https://kosgames.com/bloons-td-6-every-difficulty-and-game-mode-15977/ | regras de cada modo |
| 9 | Bloons Wiki: rodadas | https://bloons.fandom.com/wiki/Rounds_(BTD6) | rodada inicial por modo |
| 10 | Blooncyclopedia: Upgrade | https://www.bloonswiki.com/Upgrade | 3 caminhos, tiers, notação 5-2-0 |
| 11 | Bloons Wiki: Crosspathing | https://bloons.fandom.com/wiki/File:302DartMonkeyCrosspathImage.jpg | regra de travar caminhos |
| 12 | Blooncyclopedia: Conhecimento | https://www.bloonswiki.com/Monkey_Knowledge_(BTD6) | 6 árvores, a partir do nível 30 |
| 13 | Bloons Wiki: Monkey Money | https://bloons.fandom.com/wiki/Monkey_Money_(BTD6) | onde a moeda principal é gasta |
| 14 | Giant Bomb | https://giantbomb.com/bloons-td-6/3030-68981/ | recompensa por dificuldade, 80% menos em repetição |
| 15 | Blooncyclopedia: eventos | https://www.bloonswiki.com/Template:BTD6_event_nav | lista de eventos |
| 16 | Blooncyclopedia: Odyssey | https://www.bloonswiki.com/Odyssey_(BTD6) | regras e recompensas da Odyssey |
| 17 | Blooncyclopedia: Contested Territory | https://www.bloonswiki.com/Contested_Territory_(BTD6) | evento de equipes em grade hexagonal |
| 18 | Blooncyclopedia: Fortified | https://www.bloonswiki.com/Fortified_Bloon_(BTD6) | balões reforçados |
| 19 | Bloons Wiki: classe MOAB | https://bloons.fandom.com/wiki/MOAB-class | dirigíveis e chefes |

Fontes que ainda faltam (fazer com você): vídeos de gameplay do menu principal e da partida, e capturas de tela da sua própria conta (se tiver o jogo comprado), para registrar estados que as wikis não mostram.

## Loop central

Colocar torres ao redor de um caminho, estourar ondas de inimigos para ganhar dinheiro, gastar esse dinheiro em mais torres e upgrades e sobreviver até a última rodada. Depois da partida, a moeda e o XP ganhos desbloqueiam heróis, torres e melhorias permanentes, e isso puxa a próxima partida.

No Chrono Defense: campeões e heróis históricos no lugar dos macacos, e inimigos de cada Era no lugar dos balões.

## Telas

| ID | tela | como chegar | função | componentes principais | estados |
| --- | --- | --- | --- | --- | --- |
| S01 | Carregamento / splash | abrir o jogo | logo, carregamento, termos na 1ª vez | barra de progresso | carregando, primeira vez (termos), sem internet |
| S02 | Menu principal | depois do splash | hub: Jogar, Heróis, Torres, Conhecimento, Loja, Eventos, Co-op, Conquistas | botões grandes, moeda e nível no topo, banner de evento | normal, evento ativo, recompensa para coletar |
| S03 | Seleção de mapa | Jogar | escolher mapa por categoria (Iniciante, Intermediário, Avançado, Expert) | grade de mapas paginada, abas, busca, medalhas | bloqueado, sem medalha, com medalhas, borda dourada/preta |
| S04 | Dificuldade | toque no mapa | Fácil, Médio, Difícil, Impoppable | 4 cartões com recompensa | modos bloqueados até vencer o anterior |
| S05 | Modo | toque na dificuldade | Standard e modos com regras (ex.: só primárias, Deflation, CHIMPS) | lista de modos com medalha | bloqueado, concluído |
| S06 | Seleção de herói | no menu ou antes da partida | escolher o herói da partida | modelo 3D grande, nível, habilidades, skins | bloqueado (custa moeda), selecionado |
| S07 | Partida (HUD) | iniciar mapa | jogar | mapa 2,5D, painel de torres na lateral, vidas, dinheiro, rodada, Play / acelerar | colocando torre, posição inválida, rodada em andamento, entre rodadas |
| S08 | Painel de upgrade | toque numa torre colocada | 3 caminhos de upgrade, prioridade de alvo, vender | 3 colunas de tiers, botão de vender com valor, estatísticas | sem dinheiro, caminho travado, nível máximo |
| S09 | Pausa / configurações da partida | botão de engrenagem | retomar, reiniciar, sair, opções | modal | — |
| S10 | Vitória | vencer a última rodada | recompensas (moeda, XP, medalha), modo livre | modal com animação | primeira vitória, repetição (recompensa menor) |
| S11 | Derrota | vidas chegam a 0 | continuar (custa moeda), reiniciar, sair | modal | continue disponível ou não |
| S12 | Torres (coleção) | Torres no menu | ver todas as torres, upgrades, XP por torre | grade por categoria | torre bloqueada, upgrades bloqueados por XP |
| S13 | Conhecimento | menu, a partir do nível 30 | árvore de melhorias permanentes | 6 abas, nós ligados | bloqueado, disponível, comprado, reset |
| S14 | Loja | menu | compras com dinheiro real: moedas, pacotes, heróis | cartões de oferta | oferta por tempo limitado |
| S15 | Loja de troféus | menu | cosméticos comprados com troféus | grade de itens por tipo | comprado, sem troféus |
| S16 | Eventos | menu / banner | eventos semanais: corrida, chefe, Odyssey, Contested Territory | cartões com contagem regressiva | ativo, encerrado, sem internet |
| S17 | Conquistas / missões | menu | conquistas e missões que contam histórias | lista com progresso | em andamento, coletar, concluída |
| S18 | Configurações | menu | som, gráficos, conta, idioma | toggles, sliders | — |
| S19 | Co-op | menu | lobby para 4 jogadores | lista de salas, código de sala | sem internet, sala cheia |
| S20 | Poderes e Insta Monkeys | menu / dentro da partida | itens de uso único | inventário | vazio, com itens |

## Fluxos

```
F01 Jogar uma partida padrão
    S02 -> S03 -> S04 -> S05 -> S07 -> S10 ou S11
    toques até a 1ª rodada começar: ~5 (Jogar, mapa, dificuldade, Standard, Play)
    casos-limite: posição inválida no caminho, dinheiro insuficiente,
                  sair no meio (o jogo salva a partida), vencer de novo (recompensa reduzida)

F02 Colocar e evoluir uma torre
    S07 (arrastar do painel) -> soltar no mapa -> tocar na torre -> S08 -> comprar tier
    casos-limite: terceiro caminho trava ao usar dois; passar do tier 2 num caminho
                  limita o outro a 2; sem dinheiro o botão fica cinza

F03 Desbloquear e equipar um herói
    S02 -> S06 -> comprar com moeda -> selecionar -> F01
    casos-limite: moeda insuficiente (leva à Loja)

F04 Subir de nível e desbloquear torre
    S10 (XP) -> subir de nível -> escolher a torre a desbloquear
    casos-limite: a partir do nível 30 libera o Conhecimento (S13)

F05 Comprar melhoria permanente
    S02 -> S13 -> escolher nó -> gastar ponto
    casos-limite: nó anterior obrigatório, reset devolve os pontos

F06 Jogar um evento semanal
    S02 -> S16 -> evento -> regras próprias -> recompensa em troféus
    casos-limite: evento acabou no meio, exige internet

F07 Continuar depois de perder
    S11 -> pagar moeda -> volta à rodada
```

## Componentes

| componente | variantes | estados | usado em |
| --- | --- | --- | --- |
| Botão grande do menu | primário (Jogar), secundário | normal, pressionado, com aviso (badge) | S02 |
| Cartão de mapa | por categoria | bloqueado, medalhas, borda | S03 |
| Cartão de dificuldade / modo | 4 dificuldades, N modos | bloqueado, concluído | S04, S05 |
| Contador de moeda | moeda comum, troféus, pontos de Conhecimento | animação ao ganhar | S02, S10, S13, S15 |
| Painel de torres | lateral em partida | arrastável, sem dinheiro (cinza) | S07 |
| Fantasma de posicionamento | válido, inválido | raio de alcance visível | S07 |
| Painel de upgrade | 3 caminhos x 5 tiers | comprado, disponível, sem dinheiro, travado | S08 |
| HUD da partida | vidas, dinheiro, rodada X/Y | alerta de vida baixa | S07 |
| Botão Play / acelerar | parado, normal, rápido | — | S07 |
| Modal | vitória, derrota, pausa, confirmação | animação de entrada | S09, S10, S11 |
| Cartão de herói | bloqueado, disponível, selecionado | com skin | S06 |
| Árvore de nós | 6 árvores | bloqueado, disponível, comprado | S13 |
| Cartão de evento | por tipo de evento | ativo, contagem regressiva, encerrado | S16 |
| Barra de progresso | XP, conquista | — | S10, S17 |
| Notificação (toast) | recompensa, conquista | — | geral |

## Modelo de dados inferido

```
Jogador     nível, xp, moeda, troféus, pontos_conhecimento, torres_desbloqueadas,
            herois_desbloqueados, heroi_selecionado, cosmeticos
            evidência: S02, S10, fontes 5 e 13 | confiança: alta

Torre       id, nome, categoria (primária, militar, mágica, suporte), custo,
            alcance, cadência, dano, pode_ver_camuflado, caminhos[3][5], xp_da_torre
            evidência: S08, S12, fonte 10 | confiança: alta

Upgrade     torre_id, caminho (1-3), tier (1-5), custo, efeito
            regra: no máx. 2 caminhos; só 1 deles passa do tier 2
            evidência: fontes 10 e 11 | confiança: alta

Heroi       id, nome, nível na partida (1-20), habilidades[2], custo_desbloqueio, skins
            evidência: S06, fonte 1 | confiança: alta

Mapa        id, nome, categoria, caminho(s), obstáculos (bloqueiam linha de visão),
            água (só torres aquáticas)
            evidência: S03, fonte 4 | confiança: média

Dificuldade nome, multiplicador_custo, multiplicador_velocidade, vidas,
            rodada_inicial, rodada_final, recompensa
            evidência: fontes 6, 8, 9, 14 | confiança: alta

Rodada      número, grupos de inimigos (tipo, quantidade, espaçamento, propriedades),
            dinheiro ao fim da rodada
            evidência: fontes 18 e 19 | confiança: alta

Inimigo     tipo, vida, velocidade, filhos ao ser destruído,
            propriedades (camuflado, regenera, reforçado), classe (comum, dirigível, chefe)
            evidência: fontes 5, 18, 19 | confiança: alta

Progresso   mapa_id, dificuldade, modo, medalha, partida_salva
            evidência: S03, S05 | confiança: média

Evento      tipo, início, fim, regras, recompensas
            evidência: fontes 15, 16, 17 | confiança: média
```

Relações: Jogador 1-n Progresso; Torre 1-n Upgrade; Mapa x Dificuldade x Modo = Progresso; Dificuldade 1-n Rodada; Rodada n-n Inimigo.

## Números que valem como referência

- Fácil: 200 vidas, preços com 15% de desconto, inimigos mais lentos, rodadas 1–40.
- Difícil: 100 vidas, preços maiores, inimigos mais rápidos, começa na rodada 3.
- Impoppable/CHIMPS começam na rodada 6; dinheiro inicial padrão de $650.
- Recompensa: 75 (Fácil), 125 (Médio), 200 (Difícil), 300 (Impoppable/CHIMPS); repetir rende só 20%.

## Matriz de recursos

Veja `features.csv`. Must: 21, should: 15, could: 13, skip: 5.

## Fora do escopo (não pode ou não deve ser clonado)

- Os personagens, nomes (Bloons, macacos, MOAB, Quincy etc.), modelos 3D, sons, músicas e textos da Ninja Kiwi
- A combinação "macaco estourando balão" e o visual exato do jogo (identidade da marca)
- A base de jogadores, os mapas criados pela comunidade e o co-op com servidores deles
- Conteúdo de parcerias (versões Netflix e Apple Arcade)

O que dá para usar livremente como referência: as mecânicas de gênero (caminhos de upgrade, dificuldade, rodadas, propriedades de inimigos, heróis que sobem de nível), o fluxo dos menus e a sensação de ritmo.

## Tamanho

Telas 20, fluxos 7, entidades 10.
Partes difíceis: balanceamento de rodadas e economia (o BTD6 tem anos de ajuste), sistema de upgrades em 3 caminhos com efeitos combinados, eventos e co-op (exigem servidor).
Tamanho: **XL** para o jogo inteiro. Recomendo o recorte em fases:
1. Loop da partida + menus básicos (S01–S11): **L**
2. Progressão (S12, S13, S17): **M**
3. Loja e eventos offline: **M**
4. Co-op e eventos online: deixar para depois do lançamento

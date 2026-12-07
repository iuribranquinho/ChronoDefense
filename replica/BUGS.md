# Chrono Defense — Varredura de bugs (QA) · 03/12/2026

Feita sem o Unity: revisão de código fluxo a fluxo (dois revisores independentes, um para a partida e outro para os
menus) + testes automáticos na simulação real fora do Unity (`Tools/balance_bot/editmode_tests.sh`: **166 passam**;
as 2 falhas restantes são do ambiente mono, ver Bloco 2 no diário). Severidade:
**S1** perda de dados/fluxo principal travado · **S2** recurso quebrado sem contorno · **S3** quebrado com contorno
ou visivelmente errado · **S4** cosmético.

Status: **Corrigido** = mudado no código (ver arquivo); **Teste** = há teste automático que falhava antes e passa agora
(`Tests/EditMode/QaRegressionTests.cs`); **Aberto** = anotado para depois.

## Resumo
| Severidade | Achados | Corrigidos | Abertos |
|---|---|---|---|
| S1 | 1 | 1 | 0 |
| S2 | 2 | 2 | 0 |
| S3 | 16 | 15 | 1 |
| S4 | 6 | 2 | 4 |

## Bugs
| ID | Sev. | Fluxo | Bug | Status | Onde |
|---|---|---|---|---|---|
| M01 | S1 | Configurações | "Apagar progresso" deixava o estoque de poderes vazio: janela Poderes quebrava e **qualquer partida ficava congelada** até reiniciar o app | Corrigido + Teste | `Core/PlayerProfile.cs` (`ResetAll` chama `Normalize`) |
| P01 | S2 | Fim de partida | Perder → Pausa → Menu (ou matar o app na tela de derrota) não gravava a derrota e mantinha a partida salva antiga: dava para "voltar no tempo", inclusive no Desafio Puro | Corrigido | `UI/HudController.cs` (`PauseToMenu/PauseRestart`), `Core/GameBootstrap.cs` (`SaveMatch` apaga save de partida acabada) |
| M02 | S2 | Loja | Cobrava gemas/ouro por itens que ainda não têm efeito (skin, moldura, vitória, side story) | Corrigido | `Core/ShopCatalog.cs` (`CosmeticsReady = false`), `UI/MenuHub.cs` (tudo "em breve") |
| P02 | S3 | Ondas/salvar | Ouro infinito: adiantar onda → sair → continuar → adiantar de novo (o bônus entrava na foto da onda) | Corrigido + Teste | `Systems/CombatSimulation.cs` (`StartNextWave`) |
| P03 | S3 | Pausa | ▶▶ com o jogo pausado tirava a pausa mas o painel PAUSA ficava na tela | Corrigido | `UI/HudController.cs` (`OnPlayButton`) |
| P04 | S3 | Salvar | Terminar Odisseia/missão apagava a partida salva normal da mesma fase | Corrigido | `UI/HudController.cs` (`ClearSaveOfThisLevel`) |
| P05 | S3 | Fim de partida | Tempo e "RECORDE!" errados numa partida continuada (o tempo zerava) | Corrigido + Teste | `Systems/CombatSimulation.cs`, `Core/MatchSave.cs` (`Ticks`) |
| P06 | S3 | Modo Livre | Chefe repetido no Modo Livre não usava mais as fases dele (invocar, escudo) | Corrigido | `Systems/CombatSimulation.cs` (`Spawn` do chefe) |
| P07/M08 | S3 | Desafio do Dia | Desafio salvo e continuado não pagava o bônus | Corrigido | `Core/MatchSave.cs` (`DailyKey`), `Core/GameBootstrap.cs`, `UI/DifficultyPicker.cs` |
| P08 | S3 | Tutorial | Gravava o perfil (JSON) no meio da onda → travada | Corrigido | `UI/FirstMatchTutorial.cs` (grava no fim/pausa) |
| M03 | S3 | Janelas do hub | Tocar em área vazia DENTRO da janela fechava a janela (até no 2º toque do "Apagar progresso") | Corrigido | `UI/MenuHub.cs` (`OpenModal`) |
| M04 | S3 | Desafio do Dia | Partida que atravessa 00:00 UTC (21h de Brasília) não pagava | Corrigido | `UI/HudController.cs` (`ClaimDailyIfThisIsIt` usa o dia da chave) |
| M05 | S3 | Odisseia | Semana mudava em 01/01/2027 (sexta) e pagava o prêmio de novo (próxima ocorrência daqui a 4 semanas!) | Corrigido + Teste | `Data/Odyssey.cs` (semana ISO) |
| M06 | S3 | Configurações | "Apagar progresso" não apagava a partida salva | Corrigido | `Core/PlayerProfile.cs` |
| M07 | S3 | Saga | Depois de "Apagar progresso" o capítulo aberto continuava liberado até fechar o app | Corrigido | `UI/MainMenuController.cs` |
| M09 | S3 | Configurações | Botão "Política de privacidade" não fazia nada (URL vazia) | Corrigido (some sem URL) — **preencher a URL antes do AAB** | `UI/MenuHub.cs`, `UI/GameLinks.cs` |
| M12 | S3→S4 | Baú | Relógio adiantado e depois corrigido trancava o baú até a data "do futuro" | Corrigido + Teste | `Core/PlayerProfile.cs` (`CanOpenChest`) |
| A05 | S3 | Áudio/tremor | Qualquer impacto com área (não só a pedra) tocava som de pedra e tremia a câmera | Corrigido | `UI/GameAudio.cs` |
| A02 | S3 | Desafio do Dia | Chave do dia dependia do calendário do aparelho (ex.: tailandês) → desafio diferente | Corrigido | `Core/DailyChallenge.cs` (cultura invariante) |
| P11 | S4 | Tutorial | Balão do 1º passo cobria os cartões da loja | Corrigido | `UI/FirstMatchTutorial.cs` |
| M11 | S4 | Saber Ancestral | 6º nó da Tribo saía 44 px para fora do painel | Corrigido | `UI/MenuHub.cs` |
| M10 | S4 | Inglês | Textos montados saem meio traduzidos ("Difícil · Padrão", "Dia 3 of 7", nome do mapa); "Resgatar" virava "Rescue" | Parcial ("Claim"/"Claimed" corrigidos) — **Aberto** | `UI/Loc.Table.cs`, `UI/MenuHub.cs` |
| P10 | S4 | HUD do herói | "Krog é resgatado na fase 10" e a dica "Caça de Fogo" aparecem para qualquer herói; habilidades globais pedem 2 toques | **Aberto** | `UI/HudController.cs`, `UI/TowerPlacer.cs` |
| P09 | S4 | Salvar | Trocar de herói entre salvar e continuar dá o XP do antigo ao novo | **Aberto** | `Core/MatchSave.cs` |
| — | S3 | Menu | Botão voltar do Android não fecha janelas nem o seletor (comum em revisão de loja) | **Aberto** (a conferir no aparelho) | `UI/MenuHub.cs`, `UI/DifficultyPicker.cs` |

## A conferir no aparelho (dependem do Unity em execução)
1. Perfil antigo sem os campos novos: `Vibration` deve vir **ligado** (JsonUtility respeita o valor inicial?).
2. Fila de eventos (512) em 3× depois de uma travada: avisos de "onda vencida"/"nível do herói" podem sumir.
3. Seta "→" do tutorial existe na fonte padrão do TMP (senão aparece □).
4. Voltar do segundo plano não pausa o jogo (segue rodando, até em 3×).
5. Canvas do tutorial (ordem 30000) por cima dos painéis de pausa/fim.
6. `CultureInfo.GetCultureInfo("pt-BR")` no IL2CPP (formatação do ouro no hub) não lança exceção.
7. ~~"Fase de teste: Prado" no menu da versão de loja~~ — corrigido: só aparece em build de teste/Editor.
8. Inglês longo cortado: "R$ 29,90 · coming soon", regras da Odisseia, botões de 150 px ("Português", "Desligado").
9. Só existe uma partida salva: salvar outra fase apaga a anterior sem aviso (decidir se é de propósito).
10. `Continue()` usa o intervalo entre ondas sem o fator do modo (Avalanche).

## Plano de testes por fluxo (roteiro manual no celular)
Use o APK de teste (Tools ▸ Chrono ▸ Build Android ▸ APK de teste). Casos: H = caminho feliz, E = borda, N = negativo.

**F01 Primeira vez** — H1 perfil novo → Fase 1 → tutorial completo (loja visível, seta aparece) · E1 "Pular tutorial" ·
E2 minimizar no meio do tutorial e voltar · H2 baú: +30 e "Dia 1 de 7"; tocar de novo: "Volte em…".
**F02 Colocar campeão** — H1 arrastar da loja ao chão (azul pode / vermelho no caminho) · E1 soltar sobre a loja cancela ·
E2 tocar cartão + tocar chão duas vezes · N1 sem ouro: cartão apagado.
**F03 Evoluir/vender/alvo** — H1 caminho 2 e 3 → trava 5-2-0 · E1 limite de nível nas fases 1–3 · H2 vender (70%) · H3 trocar alvo.
**F04 Herói** — H1 chamar, habilidade (2 toques), nível sobe · E1 herói de habilidade global (P10 aberto).
**F05 Ondas** — H1 adiantar onda (+bônus) · H2 1×/3× · E1 pausar e tocar ▶▶ (P03) · E2 minimizar em 3× e voltar.
**F06 Poderes** — H1 os 5 poderes; intervalo de 3 s; estoque cai e é gravado no menu.
**F07 Salvar/continuar** — H1 Pausa → Menu → "Continuar salva" volta no começo da onda · N1 adiantar → sair → continuar → adiantar: ouro não acumula (P02) · H2 continuar até vencer: tempo/recorde certos (P05) · N2 perder → Pausa → Menu: "Continuar salva" NÃO aparece (P01).
**F08 Fim** — H1 vencer Fase 10: estrelas, prêmio, resgate · H2 Modo Livre até o chefe repetir (P06) · N1 perder → Continuar (30, depois 60) · N2 chefe vazou: "não dá para continuar".
**F09 Odisseia/missões/desafio** — H1 ilha 1 → próxima ilha (vidas seguem) · N1 perder volta à ilha 1 · E1 deixar partida normal salva na mesma fase antes (P04) · H2 missão: 1ª vez paga, de novo não · H3 Desafio do Dia: vencer paga; salvar e continuar também paga (P07) · E3 começar 20h55 e vencer depois das 21h (M04) · E4 data 31/12/2026 → 01/01/2027 (M05).
**F10 Menus** — H1 cada janela: tocar no fundo do painel não fecha (M03); tocar fora fecha · E1 botão voltar do Android · H2 loja: tudo "em breve", nada é cobrado (M02) · H3 Saber Ancestral: comprar/devolver; último nó visível (M11) · H4 Conquistas: resgatar.
**F11 Configurações/idioma** — H1 Música e Efeitos separados, persistem · H2 qualidade Baixa → 30 FPS (contador no APK release de medição) · H3 Vibração liga/desliga · H4 Números de ouro · H5 English: percorrer todas as telas; voltar para Português · N1 Apagar progresso com save na Fase 8 e no Capítulo 2: Poderes abre, partida carrega, mapa no Capítulo 1, sem "Continuar salva" (M01/M06/M07); idioma mantido.
**F12 Saga e escopo** — H1 capítulo 10 → ">" mostra "Em breve!" (só Era 1) · E1 Difícil nas fases 1–3: dá para montar defesa.

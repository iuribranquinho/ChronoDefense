# Como testar o clone do BTD6 (29/11)

Três rodadas de código ainda não compiladas no Unity. Faça nesta ordem e anote qualquer erro vermelho do Console.

## 1. Compilar e gerar dados
1. Abra o projeto no Unity e espere compilar. Erros vermelhos no Console: copie e mande para o Claude.
2. **Tools ▸ Chrono ▸ Gerar dados do MVP** (cria o Lobo Alfa e o Mamute-Lanudo e liga as camadas).
3. **Window ▸ General ▸ Test Runner ▸ EditMode ▸ Run All**. Novos: `MatchRulesTests`, `Btd6SystemsTests`, `Btd6MetaTests`.
4. PlayMode: `StressWave_AllocatesZero` precisa continuar com 0 bytes.

## 2. Roteiro de jogo (cena MainMenu ▸ Play)
- [ ] Tocar numa fase abre a tela de **dificuldade e modo**; Impossível e os modos aparecem trancados.
- [ ] Médio · Padrão joga igual a antes (20 vidas, mesmos preços).
- [ ] Difícil: 10 vidas e preços +8% na loja e nas melhorias.
- [ ] Vencer: painel com **Modo Livre**; a onda passa de 10/10 para "Onda 11 · Livre".
- [ ] Perder: **Continuar** custa 30 Ouro do Tempo e devolve as vidas.
- [ ] Voltar à fase: a medalha da dificuldade fica dourada e os modos dela abrem.
- [ ] Krog em campo sobe de nível no fim das ondas (aviso + "Nível N" no cartão).
- [ ] Fase 2+: Lobo Alfa solta 3 lobos ao morrer. Fases 8–9: Mamute-Lanudo solta 2 rinocerontes.
- [ ] Pausa ▸ Menu e voltar à fase: botão **Continuar salva** recoloca tudo no começo da onda.
- [ ] Menu ▸ **Saber Ancestral**: comprar um nó (precisa de nível 2+) e ver o efeito (ex.: Coleta = +60 de ouro).
- [ ] Menu ▸ **Desafio do Dia**: joga a fase sorteada; vencer paga o bônus uma vez.

## Rodada 4 (poderes, reforçados, recorde)
- [ ] **Gerar dados do MVP** de novo (cria o Rinoceronte Couraçado).
- [ ] Partida: 5 botões de poder no canto de baixo, com "×1" cada; usar Fogueira dá ouro, Paliçada dá +10 vidas.
- [ ] Depois de usar um, os outros esperam 3 s; no Desafio Puro os botões somem.
- [ ] Menu ▸ **Poderes**: comprar com Ouro do Tempo e o "×N" sobe.
- [ ] Fase 6+ (últimas ondas): Rinoceronte Couraçado com anel de ferro girando no chão; aguenta o dobro.
- [ ] Vitória: "Tempo mm:ss · RECORDE!" no painel; vencer mais devagar mostra o recorde antigo.

## Rodada 5 (missões e odisseia)
- [ ] Menu ▸ **Missões** (botão à direita, no alto): só a 1ª aberta; "Ver história" mostra o texto e as regras.
- [ ] O Primeiro Fogo: só o Xamã na loja, cartão do herói diz "Sem herói"; no topo, "Missão: O Primeiro Fogo".
- [ ] Vencer: o fim da história aparece no painel, prêmio na primeira vez, e a missão 2 abre.
- [ ] Dois Caçadores: depois de 2 campeões, a loja fica cinza.
- [ ] Missão vencida **não** dá medalha da dificuldade.
- [ ] Menu ▸ **Odisseia**: 3 fases e a tripulação; "Zarpar" abre a ilha 1 com 25 vidas.
- [ ] Na ilha, cada campeão some da loja quando a tripulação dele acaba.
- [ ] Vencer a ilha: botão "Próxima ilha"; as vidas que sobraram aparecem na ilha 2.
- [ ] Perder: sem continuar; "Jogar de novo" volta para a ilha 1. Vencer as 3: prêmio uma vez por semana.

## Rodada 6 (Era 1 completa: fases 11–100)
- [ ] **Gerar dados do MVP** de novo: agora cria as 100 fases e os 10 chefes (demora um pouco mais; ~1.300 ondas).
- [ ] Mapa da saga: barra "Capítulo 1 · Estrada da Saga" no alto com setas; a seta ">" só abre depois de vencer a fase 10.
- [ ] Capítulo 2: tigres das neves camuflados (precisa Caçador no caminho Batedor nível 2 ou Xamã Transmutação nível 3).
- [ ] Fase 30 (Urso): ele recupera vida quando está abaixo da metade. Fase 40 (Rinoceronte): congela campeões perto dele.
- [ ] Fases 50/60: chefes voadores — só Caçador, Xamã e Krog acertam.
- [ ] Melhorias: Xamã e Guardião agora têm efeito em todos os níveis; níveis 3–5 abrem com os capítulos (3 no cap. 2–3, 4 no 4–6, 5 no 7+).
- [ ] Ondas das fases 11–100 são provisórias: anote fases fáceis ou impossíveis demais para calibrar.

## Rodada 7 — modelos do Tripo (com esqueleto) e Gara jogável
Ordem: abrir o Unity e esperar importar os .glb novos → **Tools ▸ Chrono ▸ Gerar dados do MVP** → **Tools ▸ Chrono ▸ Importar modelos 3D (Era 1)** → ver o log no Console.
- [ ] O log lista os novos sem "ERRO": Gara, Lobo Alfa, Hiena, Gliptodonte, Ave do Terror, Mamute-Lanudo, Matilha Dente-de-Sabre, Urso-das-Cavernas.
- [ ] Os "_Prov" também aparecem: Tigre das Neves (usa o tigre), Rinoceronte Couraçado e chefe Rinoceronte (usam o rinoceronte), chefes 50/70/80/90/100 (usam ave, gliptodonte, urso, matilha e mamute em tamanho de chefe). Somem quando o modelo próprio existir.
- [ ] Na partida, os bichos estão de pé, olhando para onde andam e do tamanho certo (se algum vier deitado ou de costas, me diga o nome).
- [ ] Gara: vencer a fase 60 → aviso "Gara se libertou…". No Salão dos Heróis, escolher Gara → na partida o cartão da loja e o título dizem "Gara".
- [ ] Habilidade da Gara (Raízes do Sedentarismo): toque num ponto do caminho → atordoa 3 s quem está a 2,5 m e deixa um campo de dano verdadeiro por 6 s. Recarga 32 s.
- [ ] Gara aparece com os braços abaixados (o .glb continua em T-pose com esqueleto para as animações).
- [ ] Testes EditMode: ModelImportTests deve passar para todos os modelos acima.

## Rodada 8 — as 5 eras (500 fases), 22 heróis e o robô de balanceamento (30/11, madrugada)
Ordem: abrir o Unity → **Tools ▸ Chrono ▸ Gerar dados do MVP** (agora gera ~7.000 assets das 500 fases: pode levar alguns minutos) → **Importar modelos 3D** → rodar os testes EditMode.
- [ ] Compila sem erros. Testes novos: `Era2AntiquityTests`, `Era3MiddleAgesTests`, `Era4And5Tests` (e os antigos continuam verdes).
- [ ] Mapa da saga: vencer a fase 100 abre o **capítulo 11** (seta ">"); o título muda para "Era 2 · Antiguidade" e o sub-bioma aparece na barra (Mesopotâmia, Egito, Grécia, Roma, Rodes). Idem nas fases 200, 300 e 400.
- [ ] **Voadores agora seguem a pista** (antes, no mapa Pedras Erguidas, voavam por fora da tela). Conferir fases 43, 51 e 83.
- [ ] Inimigos das eras 2–5 aparecem como **fichas coloridas** (ainda sem modelo 3D); chefes com o título certo na barra de vida.
- [ ] Heróis: vencer os chefes 110, 130, 150, 170, 190 (Era 2), 220, 240, 260, 280 (Era 3), 310…390 (Era 4) e 410…500 (Era 5) liberta cada herói; escolher no Salão dos Heróis e ver o nome na loja e o aviso da habilidade ao lançar.
- [ ] Habilidades para conferir (todas passaram no simulador): Gara (atordoa só os 5 da frente), Hammur-Abi, Trino (confusão), Alexandros (empurra 8 m pela pista), Julius (some com tropa leve), Yeshua (+5 vidas), Al-Mu'allim (tempestade no mapa todo), Karolus, Temüjin (6 da frente sangram), Jehanne (campeões +100% de velocidade), Gutenberg, Colombo, Leonardo, Lutero (tira escudo e armadura), Newton (puxa), Napoléon, Marx (+5 vidas além do máximo), Einstein, Bapu (sem dano), Turing (crítico garantido), Neil.
- [ ] Chefes com mecânica nova: **Clã Shinobi (250)** salta para a frente; **Drakkar (210)** desembarca vikings no meio da rota; **Kraken (320)** prende um campeão com o tentáculo.
- [ ] Anote fases fáceis/impossíveis: o relatório do robô está em `replica/BALANCEAMENTO.md`.
- [ ] Sensibilidade (Bíblia §8): Al-Mu'allim ainda depende do **Ponto em Aberto nº 2** (consultoria / substituição) antes de gerar arte; Marx sem foice e martelo; Einstein, Gandhi, Turing e Armstrong pedem verificação jurídica antes do lançamento.

## Rodada 9 — visual provisório das eras 2–5 e balanceamento final (30/11, tarde)
Ordem: **Gerar dados do MVP** de novo (as ondas e chefes mudaram) → jogar.
- [ ] **Heróis sem modelo 3D** aparecem cada um com sua figura (cores, chapéu e adereço da Bíblia) no mapa, na foto da HUD e no Salão dos Heróis — não mais o desenho do Krog. Al-Mu'allim aparece como um emblema geométrico (sem figura humana).
- [ ] **Barra do chefe** (eras 2–5) mostra a ficha do próprio chefe em vez do rosto do Krog.
- [ ] **Marcos da era** na moldura do mapa: obeliscos e colunas (Era 2), torres de castelo e estandartes (Era 3), moinhos e torres de relógio (Era 4), chaminés e antenas (Era 5).
- [ ] **Nome dos campeões muda com a era** na loja e no painel: Arqueiro/Catapulta/Sacerdote/Hoplitas (Era 2), Besteiro/Trabuco/Sacerdote/Cavaleiros (Era 3), Mosqueteiro/Canhão/Alquimista/Soldados (Era 4), Atirador de Elite/Artilharia/Torre Tesla/Esquadrão (Era 5).
- [ ] **Projéteis da era:** flecha (eras 2–3) e bala (4–5) no Atirador, bala de canhão (4–5) no Lançador, orbe com a cor da era no Alquimista.
- [ ] **Mapa da saga nas eras 2–5:** usa a arte da Era 1 com o tom da era e a placa com o nome certo ("Era 2 · Antiguidade"…). A arte própria de cada era tem prompts em `replica/PROMPTS_ARTE_MENU.md`.
- [ ] **Soldados do Guardião** vestem a roupa da era: hoplita, cavaleiro, casaca azul, uniforme moderno.
- [ ] Fases 7–8 voltaram a ser tranquilas; fases-pico (7–8 de cada capítulo) e fases de chefe ficaram mais justas. Detalhes e números em `replica/BALANCEAMENTO.md`.

## Rodada 10 — Krog novo, ANIMADO com o Mixamo (30/11, noite)
Arquivos: `Art/Heroes/HER_01_Krog/Anim/HER_01_Krog@Idle.fbx` (modelo + parado), `@Walk` (andar bruto), `@Attack` (estocada com a lança), `@Skill` (tocha) e `@Victory` (comemoração).
Ordem: abrir o Unity (importa os FBX; o `MixamoAnimImporter` já configura rig Generic e os laços) → **Tools ▸ Chrono ▸ Importar modelos 3D (Era 1)** → no Console, a linha do `HER_01_Krog_Rigged` deve dizer "ANIMADO (Mixamo, 5 animações) … lança, tocha … OK". O controlador fica em `Anim/AC_HER_01_Krog.controller`.
- [ ] Na partida o Krog **respira** parado, **anda** com o passo pesado quando vai até um ponto, dá a **estocada** ao atacar, **balança a tocha** (mão esquerda) na Caça Coordenada de Fogo e **comemora** na vitória. As trocas são suaves.
- [ ] A **lança** fica na mão direita. Se aparecer torta ou longe da mão, me mande um print: o ajuste é um número no `HeroAnimDriver` (pega e direção).
- [ ] Se o Krog aparecer deitado, de costas ou com a pele esticada, me avise com print (o Blender daqui mostra a pele errada nesses FBX, mas o Unity e o Mixamo leem certo).
- A Gara continua com as poses pelo esqueleto (`HeroRigPoser`) até ganhar as animações dela. O `Tools/mixamo/HER_02_Gara_Mixamo.fbx` já está pronto para subir no Mixamo.
- O Krog antigo (`HER_01_Krog.glb` e as 5 poses) não é mais usado. Pode apagar quando aprovar o novo.

## Onde está cada coisa
| sistema | arquivo |
| --- | --- |
| Dificuldades e modos | `Scripts/Data/MatchRules.cs`, `Scripts/UI/DifficultyPicker.cs` |
| Medalhas, Continuar, Saber, Desafio (conta) | `Scripts/Core/PlayerProfile.cs` |
| Modo Livre, Continuar, camadas, níveis, save (partida) | `Scripts/Systems/CombatSimulation.cs` |
| Níveis do herói | `Scripts/Data/HeroLeveling.cs` |
| Camadas de inimigos | `Scripts/Data/EnemyCatalog.cs`, `EnemyDataSO.Child` |
| Partida salva | `Scripts/Core/MatchSave.cs` |
| Saber Ancestral | `Scripts/Data/KnowledgeTree.cs`, `MenuHub.OpenKnowledge` |
| Desafio do Dia | `Scripts/Core/DailyChallenge.cs`, `MenuHub.OpenDaily` |
| Poderes | `Scripts/Data/Powers.cs`, `CombatSimulation.UsePower`, `HudController.BuildPowerBar`, `MenuHub.OpenPowers` |
| Missões | `Scripts/Data/Quests.cs`, `MenuHub.OpenQuests`, `HudController.ClaimQuestIfActive` |
| Odisseia | `Scripts/Data/Odyssey.cs`, `GameSession.Odyssey`, `MenuHub.OpenOdyssey`, `HudController.OdysseyVictory` |
| Capítulos 2–10, chefes, ondas | `MvpDataGenerator` (Chapters, BuildChapterBosses, BuildChapterWaves) |
| Melhorias T1–T5 | `MvpDataGenerator.Fill*Tiers` |
| Regen / atordoar do chefe | `CombatSimulation.UpdateBoss`, `StunTowersNear` |
| Reforçado | `EnemyTraits.Fortified`, `UnitRenderer` (anel), `ArtLibrary.FortifiedRingPixel` |
| Modelos com esqueleto → malha do jogo | `ModelPrefabBuilder.BakeStatic`, `RelaxArms` (pasta Art, MESH_*.asset) |
| Gara | `MvpDataGenerator.BuildGaraHero`, `GameBootstrap` (herói escolhido) |
| Eras 2–5 (inimigos, chefes, heróis, fases) | `Editor/MvpDataGenerator.Era2.cs` … `Era5.cs` |
| Efeitos novos de habilidade | `CombatSimulation.ApplyEffectTo` (Confuse, Execute, Pull, MassDamage, HpDrain, Knockup, DoT no corpo), `CastHeroSkill` (HealCore, CoreShield, AttackSpeedBuff, CritBuff) |
| Chefes: salto e desembarque | `BossAction.Dash`, `BossAction.SummonHere` em `CombatSimulation.UpdateBoss` |
| Robô de balanceamento | `Tools/balance_bot` (`./build_and_run.sh 1 500`) |
| Figuras e retratos dos heróis, ficha do chefe | `Scripts/UI/ArtLibrary.Heroes.cs` |
| Marcos e projéteis das eras 2–5 | `Scripts/UI/ArtLibrary.Landmarks.cs`, `LevelRenderer.BuildDecor` |
| Nome dos campeões por era | `HudController.ChampionNamesByEra` |
| Ajuste fino dos chefes | `MvpDataGenerator.BossTune` |
| Animações do Mixamo (Krog e Gara) / poses pelo esqueleto (reserva) | `HeroAnimDriver`, `MixamoAnimImporter`, `HeroRigPoser`, `ModelPrefabBuilder.BuildLiveRig` |

## Rodada 11 — Gara animada (Mixamo)

Arquivos novos em `Art/Heroes/HER_02_Gara/Anim/`:

| Pose | Animação do Mixamo |
| --- | --- |
| Idle | Breathing Idle (com o modelo) |
| Walk | Female Tough Walk (In Place) |
| Attack | Standing 1H Magic Attack 01 |
| Skill | Standing 2H Magic Area Attack 01 (conjura em direção ao chão, para as Raízes) |
| Victory | Excited |

1. Abra o Unity e espere a importação (o importador do Mixamo configura os clipes sozinho).
2. Rode **Tools ▸ Chrono ▸ Importar modelos 3D (Era 1)** de novo. A Gara passa a usar o `@Idle.fbx` com Animator, igual ao Krog.
3. Na Fase 1, coloque a Gara: ela deve respirar parada, gesticular ao atacar, abaixar as mãos para o chão ao usar a habilidade e comemorar na vitória.
4. Se ela aparecer sem textura, me avise: o construtor puxa a textura do `.glb` nesse caso, mas vale conferir.

## Rodada 12 — efeitos de habilidade, inimigos animados, balanceamento (madrugada de 01/12)

**Efeitos de habilidade** (`UI/SkillVfx.cs`, `UI/ArtLibrary.Vfx.cs`):
1. Fase 1 com a **Gara**, use a habilidade num grupo: um círculo de terra revolvida abre no chão, raízes brotam em anel e no meio, tremem uns 2,6 s e voltam para a terra. Ela não deve mais atirar a lança em chamas do Krog.
2. Com o **Krog**: continua igual (lança em chamas e chão pegando fogo).
3. Com qualquer herói das Eras 2 a 5: uma onda clara se abre no chão na cor da era.
4. Se as raízes aparecerem deitadas ou de costas, me diga de que ângulo da câmera: elas giram para ficar de frente para ela.

**Inimigos e chefes com caminhada do Mixamo** (`UnitRenderer`, `ModelPrefabBuilder.BakeWalk`):
- Ainda não há inimigo humano com modelo, então nada muda na tela por enquanto. Quando houver: `Tools/mixamo/glb_para_mixamo.py` converte o `.glb` do Tripo, você sobe no Mixamo, baixa uma caminhada **In Place, With Skin** como `Art/Creeps/E<n>/Anim/<nome>@Walk.fbx` e roda **Tools ▸ Chrono ▸ Importar modelos 3D**. O log deve dizer "caminhada do Mixamo em 12 quadros".
- A ordem do que gerar está em `replica/FILA_3D.md`.

**Balanceamento:** rode **Tools ▸ Chrono ▸ Gerar dados do MVP** e, em seguida, **Importar modelos 3D** (o gerador refaz os dados e os modelos precisam ser religados). Fases 397, 398 e 470 ficaram vencíveis (robô: 499/500). Detalhes em `BALANCEAMENTO.md`.

## Rodada 13 — Krog no centro, mão, clique no modelo e nova seleção de fase (01/12, tarde)

Já conferido no Unity por mim (importação, menu, seleção, colocar o Krog e clicar nele). O que mudou:

- **Krog girava em volta do pé esquerdo:** o importador media o tamanho pela caixa errada do FBX do Mixamo. Agora mede a pose de verdade (Idle), e o jogo ainda centraliza o quadril no pivô ao iniciar (`HeroAnimDriver.CenterOnHips`).
- **Mão amassada:** a mão do Tripo é uma "luva" sem dedos, mas o esqueleto tem ossos de dedo com peso em pedaços grandes dela. O importador agora tira o movimento dos dedos das animações (`MixamoAnimImporter`, versão 3 — o Unity reimporta sozinho).
- **Clicar no modelo 3D seleciona:** tocar no corpo (até a cabeça) de um herói ou campeão seleciona, não só o chão em volta.
- **Seleção de fase nova** (`MainMenuController.Trail.cs`): a mesma aldeia do menu inicial ao fundo, trilha de terra com 10 medalhões de aro dourado (verde = vencida, vermelho = chefe), painel azul-aço com miniatura, estrelas e o botão verde redondo de jogar. A janela de dificuldade também ficou azul-aço com borda dourada. O menu inicial não mudou. A pintura antiga continua no projeto só como reserva.

Para testar: abra o Unity, rode **Tools ▸ Chrono ▸ Importar modelos 3D (Era 1)** (já rodei uma vez), dê Play, JOGAR, escolha uma fase e ponha o Krog.

## Rodada 14 — Caçador animado com lança 3D (01/12)

O Caçador (campeão atirador da Era 1) agora é um personagem com esqueleto do Mixamo, como o Krog, e arremessa a lança de verdade.

1. Tools ▸ Chrono ▸ Importar modelos 3D (Era 1). No Console: `TWR_E1_Hunter: 15000 tris, ANIMADO (Mixamo, 3 animações), textura sim, lança … — OK`.
2. Play ▸ JOGAR ▸ uma fase. Coloque o **Caçador** (primeiro campeão da loja).
3. Confira:
   - ele respira parado, com a lança na mão direita;
   - gira para o inimigo e faz o arremesso por cima do ombro a cada ataque;
   - a lança some da mão e a mesma lança 3D voa até o alvo (não é mais o desenho 2D);
   - ao vencer a fase, ele comemora.
4. A torre de presas antiga (`TWR_E1_Marksman.glb`) continua no projeto como reserva; as Eras 2–5 que a usavam emprestada passam a usar o Caçador.

Arquivos: `Art/Towers/E1/TWR_E1_Hunter.glb`, `TWR_E1_Hunter_Spear.glb`, `Anim/TWR_E1_Hunter@Idle/Attack/Victory.fbx`.

## Rodada 15 — Catapulta de Pedra e Xamã animados (02/12)

1. Tools ▸ Chrono ▸ Importar modelos 3D (Era 1). No Console: `TWR_E1_Thrower` e `TWR_E1_Shaman` com `ANIMADO (Mixamo, 3 animações), textura sim — OK`.
2. Play ▸ fase de teste (todos os campeões liberados). Coloque a **Catapulta de Pedra** e o **Xamã** perto do caminho.
3. Confira:
   - Catapulta: gigante respirando parado com a pedra na mão; gira para o inimigo e arremessa; a mesma pedra 3D voa;
   - Xamã: velho curvado com o cajado; no ataque faz o gesto de magia, o cajado fica na mão e o orbe azul voa até o alvo;
   - os dois comemoram ao vencer a fase.
4. As torres paradas antigas (`TWR_E1_Launcher`, `TWR_E1_Alchemist`) ficam no projeto como reserva. O Guardião continua parado até o modelo novo.

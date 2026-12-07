# Diário das sessões autônomas (viagem 03–05/12/2026)

Cada sessão acrescenta uma entrada no fim: data/hora · bloco · feito · arquivos · pendente · riscos.

## 03/12 00:30 · Preparação (sessão com o Iuri)
- Backup no GitHub: branch `backup-2026-12-02` (commit 5ad7090), feito pelo Iuri.
- Prontos antes da viagem: Caçador, Catapulta de Pedra e Xamã animados (Mixamo) com projétil 3D;
  impacto no chão da pedra/orbe (`UI/ImpactVfx.cs`) — **ainda não compilado/testado no Unity**.
- Falta do Iuri: modelo do Guardião (Hunyuan), Lanceiro E2 e demais inimigos 3D.

## 03/12 ~08:50 · Bloco 1 — Build de loja (Android / Google Play) + Reserva 3
**Feito**
- `Editor/AndroidBuild.cs` reorganizado (Prepare/BuildAddressables/RunBuild comuns) e novo comando
  **Tools ▸ Chrono ▸ Build Android ▸ AAB de loja (release)** (+ `BuildStoreFromCommandLine` para o unity_batch):
  AAB, IL2CPP Release, ARM64+ARMv7, min API 29, **target API 36** (exigência da Play desde 31/08/2026),
  versionName 0.1.0, versionCode +1 a cada AAB (desfaz se falhar), ID/nome/paisagem, assinatura com
  `Keystore/*.keystore|*.jks` + senhas por env (`CHRONO_KEYSTORE_PASS/ALIAS/KEY_PASS`) ou `Keystore/keystore.properties`;
  sem keystore gera `..._DEBUG-ASSINADO.aab` e avisa. Limpa senhas e volta `useCustomKeystore/buildAppBundle` no fim.
- Ícone adaptável gerado da arte do botão Campeões (torre + engrenagens) em `Art/Icon/` (fundo 432, frente 432,
  ficha da loja 512) + comando **Aplicar ícone do app** (também roda em todo build).
- FPS: a build de loja nunca mostra. Continua no APK de teste (Development) e agora também no
  "APK release (medir desempenho real)" via define `CHRONO_FPS` (`extraScriptingDefines`).
- `replica/PLAY_STORE_CHECKLIST.md`: keystore passo a passo, keystore.properties, Play Console, teste fechado
  (12 testadores × 14 dias em conta pessoal nova), ficha da loja, riscos de compilação.
- `.gitignore`: ignora `Keystore/`, `*.keystore`, `*.jks`, `keystore.properties`.
- Reserva 3 (Low a 30 FPS): achei bug — `GameBootstrap` usava só o campo do Inspector (Medium) para
  targetFrameRate e sombras; "Baixa" nas Configurações continuava em 60 FPS. Agora, fora do Editor, o tier vem do
  QualitySettings atual (Low→30 FPS sem sombra; High→sombra suave). No Editor/testes nada muda.
  URP_Low conferido por leitura: MSAA 1, render scale 0,85, HDR off, sombra distância 0, SRP Batcher on — ok.

**Arquivos**: `Scripts/Editor/AndroidBuild.cs`, `Scripts/UI/FpsOverlay.cs`, `Scripts/Core/GameBootstrap.cs`,
`.gitignore`, `Art/Icon/ICON_Adaptive_Background.png`, `ICON_Adaptive_Foreground.png`, `ICON_PlayStore_512.png` (novos),
`replica/PLAY_STORE_CHECKLIST.md` (novo).

**Pendente (Iuri)**: NÃO COMPILADO — conferir na volta. Criar keystore + keystore.properties; instalar SDK Platform 36
se o Unity pedir; rodar "Aplicar ícone" e conferir em Player Settings; gerar o AAB. Ícone vem de arte de 308 px
(fica suave no 512) — pintar versão 1024 px antes da produção. Reserva 1 e 2 (habilidades ativas, linha de visão)
não iniciadas: mexem no CombatSimulation e são arriscadas sem compilar.

**Riscos**: sobrecargas com `NamedBuildTarget` em Get/SetPlatformIcons, GetSupportedIconKinds e
SetIl2CppCompilerConfiguration (se faltar, trocar por `BuildTargetGroup.Android`); target 36 traz edge-to-edge
obrigatório — conferir HUD com notch; ARMv7 aumenta o tamanho/tempo do build de loja.

## 03/12 (continuação, a pedido do Iuri: "siga com os outros blocos") · Bloco 2 — Testes e desempenho
**Novidade importante**: dá para compilar e rodar o código do jogo fora do Unity na nuvem (mono + stubs do
`Tools/balance_bot`). Agora existe `Tools/balance_bot/editmode_tests.sh`, que roda os testes EditMode com um NUnit
mínimo (`nunitshim.cs`): **155 passam**, 2 falhas só do ambiente (contagem de bytes do mono; tupla trocada pelo
script do robô), 1 ignorado. CameraRig/ModelImport e PlayMode continuam só no Unity.
**Feito**
- Stub `rtcore.cs` atualizado (`float4`, `Random.NextFloat2`) — o robô não compilava desde os projéteis 3D.
- Teste desatualizado corrigido: `FlowFieldTests.IntegrationDecreasesTowardCore` usava coordenadas do mapa antigo
  (fora da pista → 65535); agora amostra pontos da própria rota.
- Testes novos `ChampionImpactTests` (3): pedra da Catapulta gera `ProjectileImpact` com raio > 0 e arquétipo
  certo; Caçador (alvo único) não marca o chão; `GameEventBuffer` mapeia (x, y) → (x, 0, z). Passam.
- Revisão por leitura: ImpactVfx (zero-GC ok; tudo pré-criado, só MPB), FireAndResolveJob (IJob único, sem corrida
  no contador de impactos; Dispose ok), HeroAnimDriver (zero-GC ok), StressWaveTests (todas as APIs ainda existem).
- `ShowTowerStage` com campeões animados: L2/L3 só escalam o mesmo modelo (1,15×/1,30×), sem modelo próprio de
  evolução — ok. Bug pequeno corrigido: modelo reaproveitado depois de vender guardava a pose antiga
  (`HeroAnimDriver.OnEnable` volta para Idle).
**Arquivos**: `Tests/EditMode/SystemsTests.cs`, `Tests/EditMode/ChampionImpactTests.cs` (novo),
`Scripts/UI/HeroAnimDriver.cs`, `Tools/balance_bot/rtcore.cs`, `nunitshim.cs` (novo), `editmode_tests.sh` (novo).
**Pendente**: rodar no Unity EditMode + PlayMode (StressWave_AllocatesZero em player Android de teste).
**Riscos**: baixos (testes e uma linha em HeroAnimDriver).

## 03/12 · Bloco 3 — Primeira experiência e políticas
**Atenção — correção de gravação:** a correção de qualidade do Bloco 1 em `GameBootstrap.cs` e a entrada do Bloco 2
neste diário não tinham chegado ao PC (a ponte gravou uma cópia antiga). Regravados agora e conferidos byte a byte.
**Feito**
- **Idiomas PT/EN** com tabela simples (`UI/Loc.cs` + `UI/Loc.Table.cs`, ~570 textos: menus, HUD, modos,
  missões, poderes, conquistas, Saber Ancestral, cartões de melhoria, eras e biografias dos heróis).
  `Loc.Tr` (texto inteiro, zero-GC, usado no HUD de combate) e `Loc.TrAll` (troca pedaços; só na montagem de telas).
  Ligado nos pontos de saída: `Label/PlateText` (MenuHub), `AddText` (MainMenu/Saga/Dificuldade/HUD), 54 `SetText`
  do HUD, toasts e textos montados no Init. Escolha em **Configurações ▸ Idioma** (Português/English), salva em
  PlayerPrefs, recarrega a cena. Português continua o padrão. Tabela testada fora do Unity (troca exata e por pedaços).
- **Tutorial** `UI/FirstMatchTutorial.cs`: só na Fase 1, conta sem vitórias e sem `ProfileData.TutorialSeen`
  (campo novo). Passos: loja → colocar campeão → botão verde → melhorar → "agora é com você". Avança sozinho
  pelo estado da simulação; botão "Pular tutorial"; marca visto e salva. Chamado no `GameBootstrap` depois do HUD.
- **Política de privacidade**: `replica/POLITICA_PRIVACIDADE.md` + `.html` (PT+EN, pronta para hospedar);
  botão em Configurações abre `GameLinks.PrivacyPolicyUrl` (vazio até hospedar).
- `PLAY_STORE_CHECKLIST.md`: respostas de **Segurança de dados**, declarações (anúncios, ID de publicidade, público),
  questionário **IARC** e aviso sobre os pacotes `com.unity.analytics`/`com.unity.purchasing` (instalados e sem
  uso; tirar antes do AAB, senão o "não coleta dados" deixa de valer).
**Arquivos**: novos `UI/Loc.cs`, `UI/Loc.Table.cs`, `UI/FirstMatchTutorial.cs`, `UI/GameLinks.cs`,
`replica/POLITICA_PRIVACIDADE.md/.html`; alterados `UI/MenuHub.cs` (Configurações 860 px de altura, Idioma,
Política), `UI/MainMenuController.cs`, `UI/DifficultyPicker.cs`, `UI/HudController.cs`, `Core/PlayerProfile.cs`,
`Core/GameBootstrap.cs`, `replica/PLAY_STORE_CHECKLIST.md`.
**Pendente (Iuri)**: NÃO COMPILADO no Unity (sintaxe conferida com o mcs; `PlayerProfile` compilou com o robô).
Abrir, ver o tutorial na Fase 1 com perfil novo, trocar para English e passear por todas as telas (textos longos
em inglês podem cortar em botões pequenos). Hospedar a política e pôr a URL e o e-mail de contato.
**Riscos**: textos que não estão na tabela ficam em português (ex.: nomes de fases, alguns textos montados); o
pacote Localization continua instalado e sem uso. Heróis com figuras religiosas (Jesus, Maomé) — ver checklist.

## 03/12 · Bloco 4 — Áudio e "suco" de jogo
**Feito**
- **20 áudios sintetizados por código** (`Tools/gen_audio.py`, numpy; nada baixado): 18 efeitos (clique, arremesso
  de lança e de pedra, impacto da pedra e do orbe, morte, moeda, construir, melhorar, vender, onda, chefe,
  vazamento, vitória, derrota, habilidade, nível do herói, poder) + 2 músicas em loop (menu 84 BPM com flauta;
  partida 112 BPM com tambores e baixo dedilhado), ~34 s cada. Em `Resources/Audio/` (3,6 MB em WAV; o Unity
  comprime). Níveis conferidos (sem estouro).
- `UI/GameAudio.cs`: 12 fontes em anel + 2 de música com troca suave; intervalo mínimo e variação de tom por som;
  garante exatamente um AudioListener; abaixa a música na vitória/derrota. Zero-GC no combate.
  Ligado em: eventos da simulação (`GameBootstrap.ConsumeEvents`), arremesso dos campeões (`TowerPlacer`), clique
  de todos os botões criados pelos construtores (MenuHub, Menu/Saga, Dificuldade, HUD), música do menu
  (`MainMenuController.Start`) e da partida (`GameBootstrap`, fim do carregamento).
- Volumes: Música e Efeitos agora são separados (antes Efeitos mexia no AudioListener inteiro).
- `UI/CameraShake.cs`: tremor leve e curto no impacto da pedra (e maior no chefe), sem brigar com o CameraRig.
- Configurações (janela 1000 px): **Vibração** (vazamento, chefe, derrota; `Handheld.Vibrate`, máx. 1 a cada 0,8 s)
  e **Números de ouro** (liga o FloatyText que já existia). Campos novos `ProfileData.Vibration` (padrão ligado) e
  `GoldNumbers` (padrão desligado, como o BTD6).
- `Editor/AudioImportRules.cs`: música em streaming Vorbis, efeitos ADPCM, tudo mono.
- `replica/AUDIO_PEDIDOS.md`: lista do que trocar por áudio profissional, com prioridade e o pedido de cada som.
**Arquivos**: novos `UI/GameAudio.cs`, `UI/CameraShake.cs`, `Editor/AudioImportRules.cs`, `Resources/Audio/*.wav`
(20), `Tools/gen_audio.py`, `replica/AUDIO_PEDIDOS.md`; alterados `UI/MenuHub.cs`, `UI/MainMenuController.cs`,
`UI/MainMenuController.Trail.cs`, `UI/DifficultyPicker.cs`, `UI/HudController.cs`, `UI/TowerPlacer.cs`,
`UI/Loc.Table.cs`, `Core/GameBootstrap.cs`, `Core/PlayerProfile.cs`.
**Pendente (Iuri)**: NÃO COMPILADO no Unity (sintaxe conferida; PlayerProfile compilou no robô). Ouvir tudo no
celular — os sons são provisórios e podem precisar de ajuste de volume (`GameAudio.BaseVolume`). `Handheld.Vibrate`
acrescenta a permissão VIBRATE no Android (não afeta a Segurança de dados).
**Riscos**: se a cena de menu já tiver um AudioListener desativado, o GameAudio cria o próprio (ok). O tremor é
pequeno de propósito (0,18 m no máximo); aumentar em `CameraShake.MaxOffset` se não for perceptível.

## 03/12 · Bloco 5 — Captura de gameplay e imagens da loja
**Feito**
- `Packages/manifest.json`: **com.unity.recorder 5.1.5** (versão que o manual do Unity 6.6 lista para 6000.6).
- `UI/MarketingDirector.cs` (só no Editor, `#if UNITY_EDITOR`): roteiro automático, sem jogador. Modo capturas:
  menu, saga, heróis, partida cheia, chefe, evolução, 2 mapas (1920×1080) + **destaque 1024×500** sem HUD,
  recorte central e escala na CPU. Modo vídeo: fases 4, 10 (chefe, acelera até a última onda), 25, 42, 77; tomada
  com HUD e tomada "cinema" sem HUD (para 9:16). Vidas infinitas, tutorial desligado, sai do Play no fim.
- `Core/DemoBuilder.cs`: monta a defesa pelo caminho normal do jogo (AcquireSpot → BuildTower → Upgrade →
  SummonHero). **Testado na simulação real** (`DemoBuilderTests`, 5 fases: ≥4 campeões + herói, segura 3 ondas).
- Comandos: **Tools ▸ Chrono ▸ Marketing ▸ Capturas da loja** (`Editor/MarketingMenu.cs`, sem dependência) e
  **▸ Gravar cenas** (`Editor/Marketing/MarketingRecorder.cs`, assembly próprio que só compila com o Recorder
  instalado; MP4 1080p 60 fps pela API RecorderController/MovieRecorderSettings/GameViewInputSettings).
- `Marketing/COMO_GRAVAR.md`: passo a passo, lista das cenas, comando ffmpeg para o vertical, problemas comuns.
- `.gitignore`: `Marketing/Gravacoes/` fora do Git. Robô: `build_and_run.sh` compila também o DemoBuilder.
**Arquivos**: novos `Core/DemoBuilder.cs`, `UI/MarketingDirector.cs`, `Editor/MarketingMenu.cs`,
`Editor/Marketing/MarketingRecorder.cs`, `Editor/Marketing/ChronoDefense.Editor.Marketing.asmdef`,
`Tests/EditMode/DemoBuilderTests.cs`, `Marketing/COMO_GRAVAR.md`; alterados `Packages/manifest.json`, `.gitignore`,
`Tools/balance_bot/build_and_run.sh`.
**Pendente (Iuri)**: NÃO COMPILADO no Unity. Abrir (o Recorder baixa), pôr a janela Game em 1920×1080, rodar os dois
comandos e escolher as melhores imagens.
**Riscos**: o nome do assembly do Recorder foi conferido na doc ("Unity.Recorder.Editor.dll"), mas se a 5.1.5 dividir
os tipos em outro assembly, o `Editor/Marketing` não compila → apagar a pasta e gravar pela janela do Recorder
(as capturas não dependem dele). Os pontos sugeridos de cada mapa (`Layout.Pedestals`) decidem onde os campeões
aparecem; se alguma cena ficar feia, trocar a fase em `VideoShots`.

## 03/12 · Bloco 6 — Revisão de conteúdo e balanceamento
**Feito**
- Robô com dificuldade (`DIFF=0/1/2` no `bot.cs`) e as 100 fases da Era 1 em Fácil/Médio/Difícil (simulação real):
  **Fácil 100/100 · Médio 100/100 · Difícil 74/100** (era 53/100). Nenhuma fase trava; os 10 chefes aparecem.
- Ajuste no **Difícil** (`Data/MatchRules.cs`): inimigos ×1,05 de velocidade (era ×1,10) e ouro inicial +10%.
  Antes, 12 derrotas eram nas ondas 1–3 (não dava para montar a defesa); agora nenhuma. Não precisa regerar dados.
- Médio: capítulos 5–8 e 10 fáceis para o robô (20/20). **Decidido não mexer antes do teste fechado** (exigiria
  regerar as 500 fases); perguntar aos testadores. Ponto de ajuste anotado.
- Economia: Era 1 rende ~21 mil de Ouro do Tempo e a conta chega ~nível 50; Saber Ancestral fecha no nível 26.
  Poucos lugares para gastar ouro → recomendação para a produção (não muda o teste).
- **Escopo do teste fechado: só a Era 1.** `Core/ReleaseScope.cs` (`MaxPlayableEra = 1`) tranca os capítulos 11+
  com o aviso "Em breve! A próxima era chega numa atualização." (`MainMenuController`: `IsChapterUnlocked` e
  `GoToChapter`; texto em inglês na tabela). Teste `ReleaseScopeTests`.
- `replica/BALANCEAMENTO.md`: nova seção com as tabelas, o ajuste, a leitura, a economia e o escopo.
**Arquivos**: `Data/MatchRules.cs`, `UI/MainMenuController.cs`, `UI/Loc.Table.cs`, novos `Core/ReleaseScope.cs` e
`Tests/EditMode/ReleaseScopeTests.cs`; `Tools/balance_bot/bot.cs`, `build_and_run.sh`; `replica/BALANCEAMENTO.md`.
**Pendente (Iuri)**: jogar 2–3 fases em Difícil no celular para sentir o começo; confirmar a trava no mapa da saga.
**Riscos**: baixos (regra de partida e uma checagem no menu). `MaxPlayableEra` precisa ficar 1 no AAB de loja.

## 03/12 · Blocos 7, 8 e 9 — QA, revisão final, notas da versão e relatório
**Feito**
- **Bloco 7 (QA)**: revisão de código fluxo a fluxo por dois revisores independentes (partida e menus) + testes na
  simulação. 25 achados; **corrigidos 1 S1, 2 S2, 15 S3 e 2 S4** (lista, status e roteiro F01–F12 em
  `replica/BUGS.md`). Destaques: "Apagar progresso" congelava qualquer partida (S1); pausa→menu depois de perder
  "desfazia" a derrota; ouro infinito com adiantar+continuar; loja cobrava por itens sem efeito (agora "em breve");
  semana da Odisseia virava errado em 01/01/2027; Desafio do Dia na meia-noite UTC e ao continuar; janelas do hub
  fechavam ao tocar dentro; chefe do Modo Livre sem fases; tempo/recorde de partida continuada; tutorial gravando no
  meio da onda; fase de teste visível na versão de loja (agora só em build de teste).
  Testes de regressão `QaRegressionTests` (5) — falhavam antes, passam agora. `Btd6SystemsTests.Save_RoundTrips`
  ajustado (codificava o bug do bônus). Total: **166 testes EditMode verdes** fora do Unity.
- **Bloco 8**: revisão final das mudanças da viagem (lista do que conferir ao abrir o Unity no relatório, seção 2) e
  `replica/NOTAS_DA_VERSAO.md` (PT/EN no formato da Play Console, 396/389 caracteres).
- **Bloco 9**: `replica/RELATORIO_VIAGEM.md` — o que ficou pronto, o que conferir no Unity, o que falta por ordem e o
  passo a passo da volta.
**Arquivos**: `Core/PlayerProfile.cs`, `Core/MatchSave.cs`, `Core/DailyChallenge.cs`, `Core/ShopCatalog.cs`,
`Core/GameBootstrap.cs`, `Data/Odyssey.cs`, `Systems/CombatSimulation.cs`, `UI/MenuHub.cs`, `UI/MainMenuController.cs`,
`UI/MainMenuController.Trail.cs`, `UI/DifficultyPicker.cs`, `UI/HudController.cs`, `UI/FirstMatchTutorial.cs`,
`UI/GameAudio.cs`, `UI/Loc.Table.cs`; testes `QaRegressionTests.cs` (novo) e `Btd6SystemsTests.cs`;
`Tools/balance_bot/editmode_tests.sh`; `replica/BUGS.md`, `NOTAS_DA_VERSAO.md`, `RELATORIO_VIAGEM.md` (novos).
**Pendente**: abertos 4 S4 e 1 S3 (botão voltar do Android) — ver BUGS.md; itens "a conferir no aparelho".
**Para as sessões agendadas seguintes**: os blocos 1–9 já foram feitos hoje. Ao rodar um bloco já feito, conferir o
trabalho (o diário diz o que mudou) e adiantar a **Reserva** do plano (1: habilidades ativas nos upgrades altos;
2: obstáculos de linha de visão; 4: revisar textos). Não refazer o que está pronto.

## 06/12 21:25 UTC · Bloco 9 — Relatório de volta (sessão agendada, revisão final)
**Conferido**: nenhum bloco incompleto. Nenhum arquivo de código, teste ou documento mudou depois de 03/12 (datas de
modificação); as sessões agendadas de 04 e 05/12 não deixaram entrada nem mudanças. `Keystore/` ainda não existe (esperado).
**Feito**
- Achados nos Claude Docs: **Pesquisa de mercado** (partes 1 e 2) e **Kit de vídeos com IA**; links e ideias principais no relatório.
- `replica/RELATORIO_VIAGEM.md` reescrito como versão final: lista exata dos arquivos a conferir na compilação,
  pendências por prioridade (incluindo a decisão conta pessoal × organização e o conflito "não coleta dados" × medir
  retenção, ambos vindos da pesquisa), passo a passo da volta em 14 itens e a fila de modelos 3D.
**Arquivos**: `replica/RELATORIO_VIAGEM.md`, `replica/DIARIO_VIAGEM.md`. Nenhum código mexido.
**Pendente (Iuri)**: tudo da seção 4 do relatório. **Riscos**: nenhum novo.

## 06/12 19:10 · Volta do Iuri — primeira compilação no Unity
- Erro: o Unity Recorder 5.1.5 não compila no Unity 6000.6 (usa `GetInstanceID`, que virou erro desde o 6.5).
  Tirado `com.unity.recorder` do `Packages/manifest.json`; a pasta `Editor/Marketing` fica sem compilar sozinha
  (versionDefines). O comando "Capturas da loja" continua; os vídeos: gravar com o Xbox Game Bar (Win+Alt+R) ou OBS
  rodando "Gravar cenas" quando houver um Recorder compatível.
- Aviso em `UI/GameAudio.cs`: `FindObjectsByType<AudioListener>()` sem `FindObjectsSortMode`.
- Rodado **Gerar dados do MVP** e **Importar modelos 3D**. Teste `Fortified_DoublesHp` procura a primeira fase com
  o Rinoceronte Couraçado (o balanceamento mudou a fase de entrada).
- Resultado: Console sem erros nem avisos; EditMode 208 passando, 0 falhas (105 de importação de modelos ignorados
  de propósito); PlayMode 2 passando, `StressWave_AllocatesZero` inconclusivo no editor (só mede em player),
  com 0 frames de combate acima da base. Tutorial da Fase 1, Catapulta, impacto no chão: ok no Play.

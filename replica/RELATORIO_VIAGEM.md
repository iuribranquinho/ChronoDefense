# Relatório da viagem — Chrono Defense (versão final, 06/12/2026)

Os blocos 1 a 9 do `PLANO_VIAGEM.md` foram feitos na quinta, 03/12, numa sessão contínua (você pediu "siga com os
outros blocos"). As sessões agendadas de 04 e 05/12 não mudaram nenhum arquivo do projeto (conferido pela data de
modificação: nada depois de 03/12). As três sessões na nuvem escreveram a **pesquisa de mercado** e o **kit de vídeos**
(links na seção 5). Esta versão do relatório (06/12) acrescenta esses links, o que eles mudam no plano e o passo a passo
completo da volta. Detalhe de cada bloco em `replica/DIARIO_VIAGEM.md`.

**Nada foi compilado no Unity.** Boa parte foi compilada e testada fora dele: a simulação, os dados e 166 testes
EditMode rodam na nuvem com `Tools/balance_bot/editmode_tests.sh` (mono). As telas (UI) foram conferidas só por
leitura e sintaxe.

## 1. O que ficou pronto
| Área | Pronto | Onde |
|---|---|---|
| Build de loja | Comando **AAB de loja (release)**: IL2CPP Release, ARM64+ARMv7, min API 29, **alvo API 36**, versão 0.1.0, versionCode automático, assinatura pela `Keystore/` | `Editor/AndroidBuild.cs`, `replica/PLAY_STORE_CHECKLIST.md` |
| Ícone | Adaptável (fundo + frente) e 512 px da ficha, da arte do botão Campeões | `Art/Icon/` |
| Testes | 166 EditMode passando fora do Unity; testes novos (impacto dos projéteis, DemoBuilder, escopo, regressões de QA) | `Tests/EditMode/`, `Tools/balance_bot/editmode_tests.sh` |
| Primeira experiência | Tutorial na Fase 1 (pular disponível) | `UI/FirstMatchTutorial.cs` |
| Idiomas | Português (padrão) e Inglês, ~575 textos, escolha nas Configurações | `UI/Loc.cs`, `UI/Loc.Table.cs` |
| Políticas | Política de privacidade PT+EN (md + html), respostas de Segurança de dados e IARC | `replica/POLITICA_PRIVACIDADE.*`, checklist |
| Áudio e suco | 18 efeitos + 2 músicas sintetizados, volumes separados, vibração, números de ouro, tremor leve | `UI/GameAudio.cs`, `Resources/Audio/`, `Tools/gen_audio.py` |
| Marketing | Comandos **Capturas da loja** (8 telas + destaque 1024×500) e **Gravar cenas** (MP4 1080p com e sem HUD) | `UI/MarketingDirector.cs`, `Marketing/COMO_GRAVAR.md` |
| Balanceamento | Era 1 nas 3 dificuldades pelo robô: Fácil 100/100, Médio 100/100, Difícil 74/100 (era 53) | `replica/BALANCEAMENTO.md` |
| Escopo | Só a Era 1 jogável; Eras 2–5 "Em breve"; loja só "em breve"; fase de teste escondida | `Core/ReleaseScope.cs` |
| QA | 25 bugs achados por revisão; 1 S1, 2 S2 e 15 S3 corrigidos; roteiro de teste manual por fluxo | `replica/BUGS.md` |
| Notas da versão | PT e EN, prontas para colar (≤500 caracteres) | `replica/NOTAS_DA_VERSAO.md` |
| Pesquisa de mercado | Mercado, concorrentes, tema histórico, regras da Play para conta nova, ASO, textos da loja PT/EN, modelo de negócio, plano de lançamento, orçamento, métricas | Claude Docs (seção 5) |
| Kit de vídeos | Trailer 30 s e 60 s, 5 Shorts de 15 s, devlog, storyboards, prompts de IA, voz/música, legendas PT/EN, calendário de 4 semanas | Claude Docs (seção 5) |

## 2. Ao abrir o Unity — conferir a compilação nesta ordem
Arquivos mudados ou criados na viagem (todos "não compilado — conferir na volta"):
- **Core**: `GameBootstrap`, `PlayerProfile`, `MatchSave`, `DailyChallenge`, `ShopCatalog`, `DemoBuilder` (novo), `ReleaseScope` (novo)
- **Data**: `MatchRules`, `Odyssey` · **Systems**: `CombatSimulation`
- **UI**: `MenuHub`, `MainMenuController` (+ `.Trail`), `DifficultyPicker`, `HudController`, `TowerPlacer`, `HeroAnimDriver`,
  `FpsOverlay`; novos `Loc`, `Loc.Table`, `FirstMatchTutorial`, `GameLinks`, `GameAudio`, `CameraShake`, `MarketingDirector`
- **Editor**: `AndroidBuild`; novos `AudioImportRules`, `MarketingMenu`, `Marketing/MarketingRecorder` + asmdef
- **Testes**: `SystemsTests`, `Btd6SystemsTests`; novos `ChampionImpactTests`, `DemoBuilderTests`, `ReleaseScopeTests`, `QaRegressionTests`
- **Outros**: `Packages/manifest.json` (Recorder 5.1.5), `.gitignore`, `Resources/Audio/*.wav` (20), `Art/Icon/*.png` (3)

Passos:
1. **Deixar compilar.** O Package Manager baixa o **Unity Recorder 5.1.5**. O Unity cria os `.meta` dos arquivos
   novos — eles entram no commit.
2. Se houver erro de compilação, os pontos mais prováveis:
   - `Editor/AndroidBuild.cs`: sobrecargas com `NamedBuildTarget` de `GetSupportedIconKinds/GetPlatformIcons/
     SetPlatformIcons` e `SetIl2CppCompilerConfiguration` → trocar por `BuildTargetGroup.Android`.
   - `Editor/Marketing/` (assembly do Recorder): se não achar `UnityEditor.Recorder`, **mover a pasta para
     `_to_delete/`** (só os vídeos dependem dela; as capturas não).
   - `UI/GameAudio.cs`: `FindObjectsByType`, `Handheld.Vibrate` (este só no Android/iOS).
   - `UI/MarketingDirector.cs` usa `UnityEditor` dentro de `#if UNITY_EDITOR` — não vai para o celular.
3. **Window ▸ General ▸ Test Runner**: EditMode (esperado tudo verde; os 2 que falham fora do Unity devem passar
   dentro) e PlayMode, incluindo `StressWave_AllocatesZero` (0 bytes em 1800 frames).
4. **Tools ▸ Chrono ▸ Gerar dados do MVP NÃO é necessário** (nada mudou nos geradores de fase).
5. Dar Play no menu com perfil novo: tutorial na Fase 1, música, sons, trocar para English e voltar.
6. **Tools ▸ Chrono ▸ Build Android ▸ APK de teste** no celular e seguir o roteiro F01–F12 de `replica/BUGS.md`.

## 3. O que falta — por ordem de prioridade
1. **Conferir compilação e testes** (seção 2) e fazer o commit — sem isso nada mais anda.
2. **Decidir o tipo de conta da Play** (pesquisa, parte 2): com CNPJ (MEI serve), conta de **organização** não precisa
   do teste de 12 testadores × 14 dias, mas pede D-U-N-S (demora). Sem CNPJ, **conta pessoal** (US$ 25) e o teste
   fechado obrigatório. Decidir logo, porque os 14 dias só começam a contar depois.
3. **Keystore de upload** (checklist, seção 2) — sem ela a Play recusa o AAB.
4. **Tirar `com.unity.analytics` e `com.unity.purchasing`** do manifest (checklist, seção 6) — senão a declaração
   "não coleta dados" deixa de valer. ⚠ A pesquisa recomenda medir retenção (D1/D7) e o funil da Era 1 no teste;
   se você quiser isso, a Segurança de dados e a política precisam declarar a coleta. Decidir antes do AAB.
5. **Hospedar a política de privacidade** (o `.html` já está pronto; GitHub Pages serve), pôr a URL em
   `UI/GameLinks.cs` e o e-mail de contato nos dois arquivos.
6. Jogar no celular pelo roteiro F01–F12 e anotar em `BUGS.md`.
7. Gerar o **AAB de loja** e conferir permissões no App bundle explorer.
8. **Play Console**: criar o app, teste fechado, convidar **20–30 testadores** (para sobrar 12+ ativos por 14 dias).
9. **Ficha da loja**: textos prontos na pesquisa (troque "5 Eras, 500 fases" por "próximas Eras em atualizações"),
   capturas, destaque 1024×500, ícone 512, notas da versão; Segurança de dados, IARC e público-alvo (13+ na pesquisa)
   com as respostas do checklist.
10. **Gravar os vídeos** (`Marketing/COMO_GRAVAR.md`) e montar os do kit.
11. **Modelos 3D que faltam** (`replica/FILA_3D.md`): Guardião (Hunyuan), Lanceiro E2 (`CRP_E2_Spearman`) e os
    inimigos básicos das Eras 3–5 primeiro; refazer Gafanhoto, Rinoceronte, Tigre e o chefe 040 da Era 1; chefes
    050–100. Para o teste fechado só a Era 1 importa: os refeitos da Era 1 e o Guardião vêm antes das outras eras.
12. Depois do teste: bugs abertos (4 S4 + botão voltar do Android, S3) de `BUGS.md`, rampa dos capítulos 5–8 do
    Médio se os testadores acharem fácil, cosméticos de verdade na loja (`ShopCatalog.CosmeticsReady`), áudio
    profissional (`AUDIO_PEDIDOS.md`), ícone pintado em 1024 px, decisão sobre heróis com figuras religiosas
    (checklist, IARC), Reserva do plano (habilidades ativas, linha de visão).

## 4. Seu passo a passo na volta
1. **Abrir o Unity** → esperar compilar (baixa o Recorder) → corrigir o que der erro com a lista da seção 2.
2. **Test Runner**: EditMode e PlayMode verdes.
3. **Commit na branch `backup-2026-12-02`** com tudo desta viagem + os `.meta` novos (não no `main`). Conferir que
   `Keystore/` e `Marketing/Gravacoes/` ficaram fora (já estão no `.gitignore`).
4. **Keystore**: criar `Keystore/upload.keystore` e `Keystore/keystore.properties` (checklist, seção 2). Guardar a
   keystore e as senhas fora do PC também — perder a chave de upload dá trabalho para recuperar.
5. **Manifest**: remover Analytics e Purchasing (ou decidir medir e declarar — item 4 da seção 3).
6. **Política**: hospedar o `.html`, colar a URL em `UI/GameLinks.cs`, pôr o e-mail.
7. **APK de teste** no celular → roteiro F01–F12 → anotar em `BUGS.md`. Conferir `ReleaseScope.MaxPlayableEra = 1`.
8. **Conta Play Console**: você mesmo cria (US$ 25, cartão de crédito, verificação de identidade e de um aparelho
   Android pelo app Play Console). Pessoal ou organização: ver seção 3, item 2.
9. **Testadores**: abrir um Grupo do Google (ou lista de e-mails) e o Discord; recrutar 20–30 pessoas que topem
   ficar 14 dias.
10. **AAB**: **Tools ▸ Chrono ▸ Build Android ▸ AAB de loja (release)** → subir no teste fechado → notas da versão
    de `NOTAS_DA_VERSAO.md`.
11. **Vídeos e imagens**: **Tools ▸ Chrono ▸ Marketing ▸ Capturas da loja** e **▸ Gravar cenas** (janela Game em
    1920×1080) → escolher as melhores → montar os vídeos do kit (CapCut ou DaVinci).
12. **Ficha da loja**: título, descrições curta e longa (PT/EN) da pesquisa, capturas, destaque, ícone, vídeo do
    YouTube (opcional), Segurança de dados, IARC, público-alvo.
13. **Modelos 3D**: seguir `FILA_3D.md` (prompts em `PROMPTS_3D_Era*.md`), depois **Tools ▸ Chrono ▸ Importar
    modelos 3D**.
14. Depois de 14 dias com 12+ testadores (conta pessoal): **Solicitar acesso à produção** (análise de até 7 dias).

## 5. Pesquisa de mercado e kit de vídeos (Claude Docs)
- **Chrono Defense — Pesquisa de mercado**: https://claude.ai/artifact/YBFnQpxq96Ng3Zr3QK92tL
  - Parte 1: mercado de TD mobile, concorrentes (BTD6, Kingdom Rush, Rush Royale, PvZ, Arknights, Defense Zone,
    Element TD, Random Dice, lançamentos 2025–26), tema histórico, lacunas e riscos.
  - Parte 2: regras da Play para conta nova (conferidas em 05/12), ASO e textos da loja PT/EN, modelo de negócio,
    plano de lançamento, comunidade, influenciadores, orçamento mínimo (~R$ 3.000–7.000), métricas e recomendações.
  - Ideias principais: posição livre para um TD **grátis, profundo e justo, com história real**; nada que vença fases
    à venda, só anúncios recompensados, "Remover anúncios + bônus" como 1ª compra; lançar no Brasil primeiro e tratar
    cada Era como um evento; títulos sugeridos "Chrono Defense: Heróis TD" / "Chrono Defense: History TD".
- **Chrono Defense — Kit de vídeos com IA**: https://claude.ai/artifact/EiTXgkZHoXGKGFGAdDxGx1
  - 8 vídeos (trailer 30 s, trailer 60 s, 5 Shorts de 15 s, devlog) com a jogada real sempre na maior parte da tela;
    IA só em vinhetas, voz e música. Prompts prontos, legendas PT/EN, hashtags, calendário de 4 semanas e checklist
    contra propaganda enganosa (protege a conta da Play).
  - Feito sem ver as gravações: ajuste os tempos de cada cena ao material de `Marketing/Gravacoes/`.
  - Contraponto: Kingdom Rush 6: Genesis (set/2026) também usa viagem no tempo, em fantasia — nos vídeos, sempre
    "história real".

## 6. Avisos importantes
- **`ReleaseScope.MaxPlayableEra` precisa ficar em 1** no AAB do teste fechado.
- Conta, senhas, termos e pagamentos foram deixados para você, como no plano: nenhuma conta foi criada e nada foi
  aceito ou comprado.
- A ponte de arquivos gravou uma vez uma versão antiga de dois arquivos (03/12; corrigido e conferido byte a byte).
  Todos os arquivos desta viagem foram conferidos depois de gravados.

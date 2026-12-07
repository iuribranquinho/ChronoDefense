# Chrono Defense — Plano de trabalho autônomo (03 a 05/12/2026)

Objetivo do Iuri: deixar o projeto **completo e apto para o teste fechado da Google Play**, e preparar uma
**pesquisa de mercado grande** e o **material para vídeos de divulgação com IA**. Tudo que depende dele
(gerar modelos no Hunyuan, Mixamo, logins, chave de assinatura, conta da Play Console) fica preparado e
listado para a volta.

Cada sessão agendada começa do zero: ler este arquivo, ler `replica/DIARIO_VIAGEM.md` (o que as sessões
anteriores fizeram) e executar **só o bloco do horário**. No fim, registrar no diário.

## Regras para todas as sessões
1. Seguir `CLAUDE.md` / `Claude.md` (zero-GC, shaders URP, pastas, namespaces).
2. Trabalhar nos arquivos do PC pela ponte (device_list_dir / device_stage_files / device_commit_files),
   sempre com `expectedMtimeMs`. Arquivo novo: commit sem mtime.
3. Nada de Git (não há terminal no PC). O Iuri faz o commit na volta, na branch `backup-2026-12-02`.
4. **Ninguém vai estar no PC para aprovar o controle da tela: NÃO usar computer use nem pedir acesso a apps.**
   Trabalhar só com código, dados e documentos pela ponte de arquivos. Como não dá para compilar, cada
   mudança tem que ser pequena, revisada linha a linha (tipos, usings, nomes que existem no projeto) e
   anotada no diário como "não compilado — conferir na volta". Preferir arquivos novos e isolados a
   reescrever sistemas grandes.
6. Não digitar senhas, não criar contas, não aceitar termos, não comprar nada. Isso é do Iuri.
7. Não mexer no `main`. Não apagar arquivos (mover para `_to_delete/` se precisar).
8. Fim de cada sessão: escrever no `replica/DIARIO_VIAGEM.md`: data/hora, bloco, o que foi feito,
   arquivos mudados, o que ficou pendente, riscos. Curto e objetivo.
9. Se um bloco terminar cedo, adiantar o próximo item da lista "Reserva" no fim deste arquivo.
10. Se o limite de uso acabar no meio: registrar no diário onde parou; a próxima sessão retoma.

---

## Quinta 03/12

### Bloco 1 — 08:47 · Build de loja (Android / Google Play)
- Auditar `Editor/AndroidBuild.cs` e Player Settings e deixar pronto para a Play:
  - **AAB** (App Bundle) com `EditorUserBuildSettings.buildAppBundle = true` num comando novo
    "Tools ▸ Chrono ▸ Build Android ▸ AAB de loja (release)";
  - IL2CPP, **ARM64 + ARMv7**, Target API = a mínima exigida pela Play hoje (pesquisar na web:
    "Google Play target API level requirement 2026"), Min API 29 (Android 10);
  - `bundleVersionCode` automático (sobe a cada build de loja) e `bundleVersion` 0.1.0;
  - ID `com.chronodefense.game`, nome "Chrono Defense", orientação paisagem, ícone adaptável
    (gerar ícone 512 px e camadas foreground/background a partir da arte existente, sem copiar marca de ninguém);
  - assinatura: o comando lê keystore de `Keystore/` **se existir**; se não, gera AAB de depuração e avisa.
    Escrever `replica/PLAY_STORE_CHECKLIST.md` com o passo a passo para o Iuri criar a keystore na volta.
- Tirar o FPS do canto na build release (só nas de teste).
- Deixar o comando pronto; o Iuri gera o AAB na volta.

### Bloco 2 — 14:23 · Testes e desempenho
- Revisar os testes EditMode/PlayMode existentes contra o código atual e corrigir o que estiver desatualizado; escrever testes novos para os sistemas recentes.
- Garantir o teste `StressWave_AllocatesZero` (0 bytes de GC em 1800 frames de combate); revisar as
  mudanças recentes (ImpactVfx, projéteis 3D dos campeões, HeroAnimDriver) quanto a alocação.
- Revisar por leitura o código dos 3 campeões animados (Caçador, Catapulta, Xamã) e do ImpactVfx: compilação, zero-GC, casos de borda.
- Revisar `ShowTowerStage` para os campeões animados nos estágios de evolução (L2/L3).

### Bloco 3 — 19:31 · Primeira experiência e políticas
- **Tutorial curto** na Fase 1 (primeira vez): balões apontando loja → colocar campeão → Play → evoluir.
  Salvar em PlayerProfile que já viu. Pular disponível.
- **Idiomas**: Português (padrão) e Inglês para todos os textos de menu e HUD (usar o pacote
  `localization` que já está no projeto, ou uma tabela simples se for mais seguro). Escolha nas Configurações.
- **Política de privacidade** (o jogo não coleta dados pessoais; tudo salvo no aparelho): escrever
  `replica/POLITICA_PRIVACIDADE.md` + versão HTML pronta para hospedar; botão em Configurações que abre o link.
- Respostas prontas para o formulário **Segurança de dados** e o questionário de **classificação indicativa**
  (IARC) em `replica/PLAY_STORE_CHECKLIST.md`.

---

## Sexta 04/12

### Bloco 4 — 08:47 · Áudio e "suco" de jogo
- Sistema de áudio com pool (`AudioCueSO` já existe): música de menu e de partida, sons de arremesso,
  impacto, morte de inimigo, moeda, evolução, vitória/derrota, clique de botão. Volume ligado às Configurações.
- Sem baixar arquivos de sites: gerar efeitos sintetizados por código (procedural, como a arte já é) e
  deixar `replica/AUDIO_PEDIDOS.md` com a lista do que vale substituir por áudio profissional depois.
- Pequenos toques: tremor de câmera leve no impacto da pedra, número de dano/ouro, vibração no celular
  (opcional nas Configurações).

### Bloco 5 — 14:23 · Captura de gameplay e imagens da loja
- Instalar o pacote **Unity Recorder** (com.unity.recorder) pelo Package Manager via manifest.
- Comando "Tools ▸ Chrono ▸ Marketing ▸ Gravar cenas": abre fases escolhidas, coloca campeões
  automaticamente (script de demonstração, sem jogador), roda ondas e grava vídeos 1080p (paisagem 16:9 e
  retrato 9:16 para Shorts/Reels/TikTok) em `Marketing/Gravacoes/`.
- Comando "Capturas da loja": 8 screenshots 1920×1080 dos melhores momentos (menu da saga, partida cheia,
  chefe, evolução, heróis) em `Marketing/Loja/`, e a **imagem de destaque 1024×500**.
- Não dá para gravar sem o Unity aberto: deixar os comandos prontos e um roteiro de gravação em `Marketing/COMO_GRAVAR.md` para o Iuri rodar na volta.

### Bloco 6 — 19:31 · Revisão de conteúdo e balanceamento
- Rodar o `Tools/balance_bot` (ou criar um simulador de partida automático) nas 100 fases da Era 1 nas
  dificuldades Fácil/Médio/Difícil; ajustar as fases impossíveis ou fáceis demais; registrar em
  `replica/BALANCEAMENTO.md`.
- Conferir que nenhuma fase da Era 1 trava, que chefes aparecem e que as recompensas fecham a economia.
- Decidir (e documentar) o escopo do teste fechado: **só a Era 1 liberada** (100 fases); Eras 2–5 travadas
  com "em breve" até os modelos 3D ficarem prontos.

---

## Sábado 05/12 (PC ligado às 13h)

### Bloco 7 — 13:17 · Varredura de bugs (QA completo)
- Usar o skill `replica-test`: plano de testes por fluxo (menu, saga, partida, evolução, venda, pausa,
  salvar/continuar, vitória/derrota, loja, missões, odisseia, poderes, configurações, idioma, tutorial).
- Revisão de código fluxo por fluxo (sem Unity); corrigir bugs encontrados; lista em `replica/BUGS.md` com severidade e o roteiro de teste manual para a volta.

### Bloco 8 — 17:47 · Revisão final e notas da versão
- Revisão final de tudo que as sessões mudaram (compilação por leitura, usings, nomes); lista exata do que conferir ao abrir o Unity.
- `replica/NOTAS_DA_VERSAO.md` (PT e EN, também serve para a Play Console).

### Bloco 9 — 21:47 · Relatório de volta
- `replica/RELATORIO_VIAGEM.md`: o que ficou pronto, o que falta (por ordem), passo a passo do Iuri na volta
  (keystore, conta Play Console, 12 testadores por 14 dias se a conta for pessoal nova, upload do AAB,
  ficha da loja, gerar Guardião/Lanceiro/inimigos 3D), links para a pesquisa e para o kit de vídeos.

---

## Sessões na nuvem (não precisam do PC)
Rodam de madrugada. Escrevem em documentos (Claude Docs), não nos arquivos do PC.

- **Sexta 00:37 (madrugada de quinta) · Pesquisa de mercado — parte 1**: concorrentes (Bloons TD 6, Kingdom Rush, Rush Royale,
  Arknights, Plants vs. Zombies, Defense Zone, Element TD, novos de 2025–26), preços, monetização, notas e
  reclamações nas lojas, tamanho do mercado de tower defense mobile, Brasil e mundo, tendências 2026.
- **Sábado 00:37 (madrugada de sexta) · Pesquisa de mercado — parte 2 + estratégia**: palavras-chave da loja (ASO) PT/EN,
  ficha da loja (título, descrição curta e longa), posicionamento, preço e modelo (pago vs. grátis com
  anúncios/compras), plano de lançamento (teste fechado → aberto → produção), comunidade (Discord,
  TikTok, Reddit), orçamento.
- **Domingo 00:37 (madrugada de sábado) · Kit de vídeos com IA**: roteiros (trailer 30 s, 60 s, Shorts 15 s ×5), storyboards
  cena a cena usando as gravações reais do jogo, prompts para ferramentas de vídeo com IA (Veo, Kling,
  Runway, Sora, Hailuo) e de voz/música, legendas PT/EN, calendário de postagens de 4 semanas.

## Reserva (se sobrar tempo em qualquer bloco)
1. Habilidades ativas nos upgrades altos dos campeões (features.csv "partial").
2. Obstáculos de linha de visão nos mapas (features.csv "no").
3. Desempenho no aparelho Low: conferir URP_Low a 30 FPS.
4. Revisar textos de todas as telas (português correto, sem cortes).

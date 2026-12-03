# ⏳ Chrono Defense

**Tower defense histórico para celular**, feito em **Unity 6 (URP)**. O jogador defende o caminho com campeões e heróis de cada época da humanidade, da Pré-História em diante, numa campanha estilo mapa da saga.

> 🚧 **Em desenvolvimento.** A Era 1 (Pré-História) está completa: 100 fases em 10 capítulos, 10 chefes, 4 campeões com 3 caminhos de 5 níveis, herói Krog, e os sistemas do Bloons TD 6 (dificuldades, modos, missões, odisseia, poderes, saber ancestral).

---

## 🎮 O jogo

| | |
| :-- | :-- |
| **Gênero** | Tower defense (visual e leitura inspirados no Bloons TD 6) |
| **Plataformas** | Android 10+ · iOS 15+ |
| **Desempenho alvo** | 60 FPS (aparelhos médios e bons) · 30 FPS (modo Low) |
| **Escopo final** | 5 Eras × 10 capítulos × 10 fases = **500 fases**, 50 chefes, 22 heróis históricos |

### O que já funciona
- **Menu da saga pintado:** toque nas pedras das fases, estrelas por progresso e painel com nome, miniatura e estrelas da fase.
- **Progresso da conta** (GDD §1.4): Ouro do Tempo, Gemas, XP e nível salvos no aparelho, com barra fixa no menu.
- **Telas do menu:** Salão dos 22 heróis (liberados por resgate), Conquistas, Loja (só cosméticos, compras reais "em breve"), Baú diário e Configurações (volume, qualidade gráfica, apagar progresso).
- **10 fases da Era 1** com 5 traçados e biomas que seguem a estrada do mapa da saga:
  - fases 1–4: Mata;
  - fases 5–7: Savana;
  - fase 8: Deserto;
  - fase 9: Planalto;
  - fase 10: Tundra, com o covil do chefe.
- **Posicionamento livre:** o campeão vai em qualquer lugar fora do caminho, sem plataformas. Os inimigos entram e saem pela borda da tela.
- **Campeões da Era 1:**
  - **Caçador:** arremessa lanças.
  - **Catapulta de Pedra**
  - **Xamã:** ataca com fogo.
  - **Guardião:** invoca soldados que seguram e enfrentam os inimigos.
- **Herói Krog:** tem a habilidade *Caça Coordenada de Fogo*, que é lançada à mão e deixa o chão queimando.
- **Animações procedurais:** pulo e rolamento dos inimigos, respiração e mira dos campeões, projéteis que saem da mão e recarregam.
- **Colocar torres no celular:** arrastar o cartão da loja até o mapa, segurar no chão para ver o alcance e soltar para colocar, ou tocar duas vezes.
- **Dificuldades e modos (estilo BTD6):** ao escolher a fase, Fácil · Médio · Difícil · Impossível (vidas, preços, velocidade e prêmio) e modos como Só Primitivos, Deflação, Avalanche, Meia Bolsa, Feras Dobradas e Desafio Puro. Uma **medalha** por fase, dificuldade e modo; os modos abrem ao vencer o Padrão. Médio · Padrão = regras do GDD sem mudança (`Data/MatchRules.cs`).
- **Modo Livre e Continuar:** depois da vitória, as ondas seguem em ciclo e cada vez mais fortes; depois da derrota, dá para continuar pagando Ouro do Tempo (30, 60, 90…), exceto no Desafio Puro ou se o chefe passou.
- **Herói que sobe de nível:** o herói em campo ganha XP no fim de cada onda e vai do nível 1 ao 20, ficando mais forte (dano, cadência, alcance e habilidade). O nível aparece no cartão e no painel.
- **Inimigos com camadas:** o Lobo Alfa solta 3 lobos ao morrer; o Mamute-Lanudo (o "dirigível" da Era 1, lento e enorme) solta 2 rinocerontes. Vazar um deles custa as vidas de todas as camadas.
- **Partida salva:** ao ir ao menu pela pausa ou fechar o app, a partida é guardada; na tela da fase aparece **Continuar salva**, que volta no começo da onda em que você parou.
- **Saber Ancestral (melhorias permanentes):** cada nível da conta dá 1 ponto para comprar bônus pequenos em 3 ramos (Caça, Fogo e Tribo): dano e alcance de campeões, ouro inicial, vidas, desconto, XP do herói. Botão na coluna esquerda do menu; não vale no Desafio Puro.
- **Desafio do Dia:** uma fase, dificuldade e modo sorteados pela data, iguais para todos no mesmo dia; vencer dá Ouro do Tempo e Gemas uma vez por dia.
- **Poderes de uso único:** Chuva de Pedras, Era do Gelo, Fogueira do Clã, Tambores de Guerra e Paliçada, comprados com Ouro do Tempo (menu ▸ Poderes) e usados pelos botões no canto de baixo da partida. Conta nova ganha 1 de cada.
- **Inimigos reforçados:** vida dobrada e um anel de placas de ferro girando no chão (Rinoceronte Couraçado, fim das fases 6+).
- **Recorde de tempo:** a vitória mostra o tempo da partida e o recorde da fase.
- **Missões da Tribo:** 5 histórias curtas da Pré-História (O Primeiro Fogo, Dois Caçadores, A Paliçada, A Grande Migração, O Rugido do Mamute), cada uma com regras próprias (só um tipo de campeão, no máximo 2 campeões, sem herói, ouro fixo) e prêmio na primeira vitória. Abrem em sequência (menu ▸ Missões).
- **Odisseia da Semana:** 3 fases seguidas com uma tripulação limitada de cada campeão; as vidas que sobram passam para a próxima ilha; perder recomeça. Muda toda segunda-feira (menu ▸ Odisseia).
- **Era 1 completa (fases 1–100):** 10 capítulos, cada um com um inimigo novo da Bíblia (tigre das neves camuflado, hiena, rinoceronte, ave do terror voadora, enxame de gafanhotos, gliptodonte com escudo, mamute, matilha alfa) e os chefes da Bíblia §6.2: Matilha Dente-de-Sabre (camuflada), Urso-das-Cavernas (regenera), Rinoceronte-Lanudo (atordoa campeões), Terror Alado (voa), Nuvem de Gafanhotos (enxames; resgata a Gara), Gliptodonte (escudos), Megatério, Leão-das-Cavernas (filhotes) e a Fera Primordial da Entropia. O mapa da saga troca de capítulo pelas setas no alto; cada capítulo abre ao vencer o chefe do anterior.
- **Melhorias completas:** os 4 campeões têm os 3 caminhos com 5 níveis (GDD §7.2): Sniper de Elite, Chuva de Flechas, Morteiro Pesado, Catapulta de Fogo, Bombarda Sísmica, Raio Arcano, Ácido Alquímico, Polimorfia, Paladinos, Berserkers e Muralha Viva.
- **HUD estilo BTD6:** loja com ícones pintados e preço dinâmico, botão de habilidade com recarga, painel de evolução com 3 caminhos, pausa e velocidade ×1/×3.

---

## 🛠️ Tecnologia

- **Unity 6000.6.10f1** com **URP 17** (Render Graph).
- **Simulação híbrida em C# Jobs + Burst**: `NativeArray` + `IJobParallelFor`, sem o pacote Entities.
- **Caminho por flow field** de 128×128 células (BFS reverso), calculado ao carregar a fase.
- **Spatial hash grid** de 64×64 (células de 2 m) para as torres encontrarem alvos rapidamente.
- **Física desligada**: toques resolvidos por raio × plano Y=0.
- **Dados em ScriptableObjects**: `LevelDataSO`, `LevelLayoutSO`, `TowerDataSO`, `HeroDataSO`, `EnemyDataSO`, `CampaignSO`.
- **UI em código**: uGUI + TextMeshPro, com arte pintada carregada de `Resources/Sprites/UI`.
- **Pacotes principais**:
  - `render-pipelines.universal`
  - `burst`
  - `collections`
  - `mathematics`
  - `addressables`
  - `cloud.gltfast` (modelos .glb)
  - `inputsystem`
  - `localization`
  - `test-framework`

### Regras de código (obrigatórias)
- **Zero alocação no laço de jogo:** nada de `new`, LINQ, concatenação de strings ou lambdas com captura em `Update`, no tick da simulação (30 Hz) ou nos callbacks da UI de combate.
- **Pools:** `StructPool<T>` para inimigos e projéteis da simulação; `ComponentPool<T>` para views, números de dano e partículas.
- **Texto e materiais sem alocar:** `TMP_Text.SetText("{0}", valor)` e `MaterialPropertyBlock`.
- **Shaders do URP:** só `Universal Render Pipeline/Lit` e `Unlit`, ou `2D/Sprite-Lit-Default` e `Sprite-Unlit-Default`. Os shaders `Sprites/Default` e `Standard` são proibidos.

---

## 🚀 Como abrir e jogar

1. Instale o **Unity 6000.6.10f1** pelo Unity Hub, com os módulos Android e/ou iOS.
2. Clone o repositório e abra a pasta no Unity Hub (**Add project from disk**).
3. Espere a primeira importação; ela demora porque gera a pasta `Library/`.
4. No menu **Tools ▸ Chrono**, rode nesta ordem:

   | Comando | O que faz |
   | :-- | :-- |
   | **Configurar projeto (URP + TMP + cena)** | Só na primeira vez: liga o URP, importa o TextMeshPro e cria a cena de jogo |
   | **Gerar dados do MVP (Era 1 · Cap. 1)** | Cria as fases, os traçados, os biomas, campeões, inimigos e o chefe da Era 1 |
   | **Criar menu inicial** | Monta a cena `MainMenu` e ajusta a ordem das cenas no build |
   | **Reimportar arte da interface** | Reaplica as configurações de importação da arte de UI e de cenário |

5. Abra `Assets/_ChronoDefense/Scenes/MainMenu` e aperte **Play**.

**Celular (Android):** **Tools ▸ Chrono ▸ Build Android** gera o APK em `Builds/Android/` (ID `com.chronodefense.game`). As builds de teste mostram o FPS no canto da tela.

> Atalhos de teste: **Tools ▸ Chrono ▸ Fase de teste visual (estilo BTD6)** abre o *Prado*, e **Voltar para a Fase 10 (chefe)** abre a fase do chefe.

---

## 📁 Estrutura

```text
Assets/_ChronoDefense/
├── Art/                 modelos 3D (.glb/.fbx), heróis, inimigos, chefes, torres, VFX
├── Data/                ScriptableObjects gerados (fases, traçados, campeões, inimigos)
├── Resources/Sprites/
│   ├── UI/              menu da saga, ícones da loja, botão de habilidade
│   └── Environment/     vegetação pintada por bioma (Forest, Savanna, Desert, Highland)
├── Scenes/              MainMenu · Gameplay
├── Scripts/
│   ├── Core/            Bootstrap, GameSession, fluxo de jogo, pools
│   ├── Data/            definições dos ScriptableObjects
│   ├── Systems/         CombatSimulation, CombatJobs, FlowField, SpatialHashGrid, dano
│   ├── UI/              HUD, menu, LevelRenderer, UnitRenderer, ArtLibrary, câmera
│   └── Editor/          geradores de dados, montagem de cenas, importadores
├── Settings/URP/        URP_Low · URP_Medium · URP_High
└── Tests/               EditMode e PlayMode

Tools/                   pipeline de arte (Python / PowerShell)
├── gen_env_art.py       gera a vegetação pintada dos biomas (chão, caminho, árvores, arbustos, pedras)
├── normalize_glb.py     normaliza modelos .glb (escala, pivô, texturas até 2048)
├── resize_glb_textures.py  reduz as texturas embutidas de um .glb (o jogo usa 1024; originais em Backup_Modelos_2048/)
├── separate_poses.py    separa as poses de um herói em um .glb por pose
└── README_3D.md         como gerar os modelos 3D (Tripo3D)
```

---

## 📚 Documentação

| Documento | Para quê |
| :-- | :-- |
| [`GDD_Tecnico_Unity6.md`](GDD_Tecnico_Unity6.md) | Sistemas, matemática, números de balanceamento e desempenho. **Manda no código.** |
| [`Biblia_do_Jogo_Refinada.md`](Biblia_do_Jogo_Refinada.md) | Arte, história, biomas, prompts 3D e interface. **Manda na direção de arte.** |
| [`Referencia_BTD6.md`](Referencia_BTD6.md) | Análise visual do Bloons TD 6 usada como referência |
| [`replica/recon.md`](replica/recon.md) · [`replica/features.csv`](replica/features.csv) | Mapa de sistemas do BTD6 e lista de recursos com o que o Chrono Defense já tem (Replica) |
| [`Claude.md`](Claude.md) | Diretrizes de engenharia do projeto |
| [`Tools/README_3D.md`](Tools/README_3D.md) | Pipeline de geração de modelos 3D |

Quando os dois documentos divergem num número, vale o GDD para código e matemática, e a Bíblia para arte e estilo.

---

## 🧪 Testes

Abra **Window ▸ General ▸ Test Runner** e rode as suítes **EditMode** e **PlayMode**.

- **Traçados:** sem cruzamentos, pontas fora da tela, enquadramento e alcance dos pontos de construção.
- **Sistemas:** posicionamento livre, soldados do Guardião, flow field e dano.
- **Alocação:** `StressWave_AllocatesZero` exige **0 bytes** de lixo durante 1800 quadros de combate.

---

## 🗺️ Próximos passos

- [ ] Modelos 3D finais dos campeões e ajuste da posição da mão no arremesso
- [ ] Nomes e campeões das Eras 2 a 5
- [x] Tela de configurações
- [ ] Música e efeitos sonoros (o volume já é salvo)
- [ ] Ligar a loja à Unity IAP
- [ ] Chão pintado à mão por fase (rio, ponte, aldeia)
- [x] Capítulos 2 a 10 da Era 1 (ondas provisórias: calibrar jogando)

---

## 📄 Licença

© Todos os direitos reservados. Código e arte de uso exclusivo do projeto Chrono Defense.

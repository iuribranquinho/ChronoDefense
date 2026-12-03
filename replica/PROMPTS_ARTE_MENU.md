# Arte pintada do menu — eras 2 a 5

Hoje só existe a arte da Era 1 (`Resources/Sprites/UI/Menu/MENU_E1_Main.png` e `MENU_E1_Back.png`). Nas eras 2–5 o jogo reaproveita essa arte com um **tom da era** (areia, musgo, sépia, aço) e escreve o nome da era por cima da placa. Quando a arte nova existir, o jogo passa a usá-la sozinho, sem mudar código.

## Regras para a arte encaixar no código
- **Arquivos:** `MENU_E{n}_Main.png` (1672 × 941 px, a mesma composição da Era 1) e `MENU_E{n}_Back.png` (versão desfocada e escura, para as sobras da tela). Mesma pasta da Era 1.
- **Não mude a posição de nada.** O código põe botões invisíveis em cima da arte, em coordenadas fixas (`UiArt.cs`):
  - as **10 pedras de fase** no mesmo lugar da Era 1, com o número pintado (1 a 10);
  - o **painel de madeira da direita** (título, miniatura do mapa, 3 estrelas vazias, botão JOGAR, botão de teste e Sair);
  - o **logotipo** CHRONO DEFENSE no topo direito, com a placa da era embaixo (agora com o nome da era certa);
  - a **engrenagem** de configurações no canto.
- Mude só o **cenário** em volta da estrada: bioma, construções, céu e paleta da era (Bíblia §4.2–4.5).
- Estilo igual ao da Era 1: pintura à mão, contorno escuro, saturação alta, luz de fim de tarde.

## Prompts (para usar com a arte da Era 1 como referência de composição)
Comece sempre com: *"Same composition, camera, layout and UI positions as the reference image (winding stone road with 10 numbered round stone level markers from bottom to top, wooden panel on the right with map preview, three empty stars, green PLAY button, logo top right). Change only the scenery and palette:"*

### Era 2 — Antiguidade · `MENU_E2_Main.png`
> sandstone desert valley with the Nile on one side, palm trees, obelisks, a small step pyramid and a ziggurat near the top marker, Greek marble columns and olive trees in the middle, a Roman aqueduct crossing the background, golden dust haze, strong midday sun; palette sandstone #E3B878, gold #F2C14E, lapis lazuli #2E4A9E, imperial purple #6B2D6B, bronze #A8692E, marble #F3EFE6. Logo plaque text: "Era 2 · Antiguidade".

### Era 3 — Idade Média · `MENU_E3_Main.png`
> green rolling hills with a stone castle and banners at the top marker, a Viking longship on a fjord at the bottom, a desert caravan route to one side, mongol yurts on a steppe, a medieval village with thatched roofs and a windmill, misty forests; palette castle grey, royal blue, crimson banners, gold heraldry, moss green. Logo plaque text: "Era 3 · Idade Média".

### Era 4 — Idade Moderna · `MENU_E4_Main.png`
> Renaissance harbor town at the bottom with galleons and a lighthouse, printing workshops, Florence domes and workshops with wooden flying machines in the middle, Dutch windmills and a clock tower, an observatory with a brass telescope at the top marker, warm sepia light; palette terracotta, brass, deep navy, parchment, copper. Logo plaque text: "Era 4 · Idade Moderna".

### Era 5 — Contemporânea & Futuro · `MENU_E5_Main.png`
> snowy Russian winter plain at the bottom, industrial city with brick chimneys and a factory in the middle, an atomic laboratory and bunkers, radio masts, a futuristic city and a rocket launch pad near the top, a lunar base on the horizon, cool steel-blue evening light with neon accents; palette steel blue, olive drab, brick red, neon cyan, white. Logo plaque text: "Era 5 · Contemporânea".

### `MENU_E{n}_Back.png`
> the same image, heavily blurred (gaussian ~40 px) and darkened ~40%, no text.

## Sensibilidade (Bíblia §8)
Sem símbolos religiosos ou políticos em destaque (cruzes, crescentes, foice e martelo, suásticas). Nenhuma figura histórica pintada no cenário.

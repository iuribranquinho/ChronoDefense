# Como gravar os vídeos e tirar as capturas da loja (Chrono Defense)

Preparado na sessão autônoma de 03/12 (Bloco 5). Não dá para gravar sem o Unity aberto, então ficou tudo pronto
para você rodar com dois cliques. **Nada disso vai para o celular**: o diretor de cena só existe no Editor.

## Antes da primeira vez
1. Abra o projeto. O `Packages/manifest.json` já pede o **Unity Recorder 5.1.5** — o Package Manager baixa sozinho.
   (Se ele oferecer uma versão 5.1.x mais nova, pode aceitar.)
2. Janela **Game** ▸ menu de resolução ▸ **1920×1080** (crie com "+" se não existir). Deixe a janela Game visível.
3. Se aparecer erro de compilação em `Scripts/Editor/Marketing/` (nome de assembly do Recorder diferente):
   apague essa pasta. As capturas continuam funcionando; os vídeos você grava pela janela do Recorder
   (Window ▸ General ▸ Recorder) enquanto joga.

## Capturas da loja (8 telas + destaque)
**Tools ▸ Chrono ▸ Marketing ▸ Capturas da loja.** O jogo entra em Play e sozinho:
1. `01_menu` — hub; 2. `02_saga` — mapa da saga; 3. `03_herois` — Salão dos Heróis;
4. `04_partida` — Fase 7 com 6 campeões em ação; 5. `05_chefe` — Fase 10 na onda do Mamute;
6. `06_evolucao` — Fase 25 com campeões evoluídos; 7. `07_partida_2` (Fase 42); 8. `08_partida_3` (Fase 77);
+ `destaque_1024x500` — a Fase 7 sem HUD, recortada para a **imagem de destaque** da Play.

Saída: `Marketing/Loja/*.png` (1920×1080). Leva uns 4–6 minutos (a fase do chefe é acelerada até a última onda).
Na Play Console: capturas de **celular** aceitam 16:9 entre 320 e 3840 px no lado — 1920×1080 serve. Escolha as
melhores 4–8. A imagem de destaque precisa ser exatamente 1024×500 (já sai assim) — vale pôr o logotipo por cima
num editor de imagem.

## Vídeos (1080p, 60 fps)
**Tools ▸ Chrono ▸ Marketing ▸ Gravar cenas.** Para cada fase (4, 10 chefe, 25, 42, 77) o diretor monta a defesa,
joga as ondas e grava duas tomadas:
- `E1_NNN_hud.mp4` — com HUD (para trailer e loja), 16–18 s;
- `E1_NNN_cinema.mp4` — sem HUD, 12–14 s, para recortar em **vertical 9:16** (Shorts/Reels/TikTok).
Saída: `Marketing/Gravacoes/` (fica fora do Git; ~20–40 MB por arquivo). Total ≈ 6–8 minutos.
Durante a gravação o Recorder trava o jogo em 60 fps: pode ficar lento na tela, o vídeo sai liso.

### Recortar o "cinema" para 9:16 (ffmpeg)
```
ffmpeg -i E1_010_cinema.mp4 -vf "crop=608:1080:(in_w-608)/2:0,scale=1080:1920:flags=lanczos" -c:v libx264 -crf 18 -preset veryfast -an E1_010_vertical.mp4
```
Para mirar outro ponto do mapa, troque `(in_w-608)/2` por um número de 0 a 1312 (posição horizontal do recorte).

## Ajustes rápidos (se quiser outras cenas)
Tudo em `Assets/_ChronoDefense/Scripts/UI/MarketingDirector.cs`:
- `VideoShots`: fase, nº de campeões, nível de melhoria, segundos com HUD, segundos sem HUD.
- `Stills()`: ordem das capturas e quanto tempo espera antes de cada uma.
- A defesa automática é o `Core/DemoBuilder.cs` (testado fora do Unity: monta 4+ campeões e o herói nas fases 4,
  10, 15, 33 e 60 e segura as 3 primeiras ondas).

## Problemas comuns
- **Nada acontece ao dar Play**: o comando escreve `Temp/ChronoMarketing.txt`; se você der Play manual depois, o
  diretor não liga (o arquivo é apagado na primeira leitura) — é de propósito.
- **Vídeo preto/sem arquivo**: confirme que a janela Game está aberta e em 1920×1080; veja o Console ("[Marketing]").
- **Tutorial ou derrota na gravação**: o diretor marca o tutorial como visto e liga vidas infinitas; se ainda
  aparecer algo, é bug — anote em `replica/BUGS.md`.

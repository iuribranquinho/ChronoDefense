# Robô de balanceamento

Joga as fases do Chrono Defense na **simulação real do jogo** (os mesmos `Systems/`, `Data/` e o gerador de dados), fora do Unity, em segundos. Serve para achar fases impossíveis ou fáceis demais antes de testar no celular.

- `bot.cs` — o "jogador mediano": lê a fase (voadores, camuflados, blindados), constrói na ordem certa, compra melhorias, põe o herói depois das 2 primeiras torres, usa a habilidade no inimigo mais adiantado e chama a próxima onda. Não usa poderes nem Continuar.
- `skilltests.cs` — confere as 7 habilidades de herói (Gara, Hammur-Abi, Trino, Alexandros, Julius, Yeshua).
- `rtcore.cs`, `rtunity.cs`, `rteditor.cs` — versões mínimas e funcionais do que o código usa da Unity (Mathematics, NativeArray, Jobs, Vector3, AssetDatabase em memória). Não vão para o jogo.

## Como rodar
Precisa do **mono** (no Windows: WSL com `sudo apt install mono-devel`, ou o Mono para Windows com Git Bash).

```
./build_and_run.sh 1 200          # as 200 fases: VENCEU/perdeu, vidas, até que onda, o que vazou
./build_and_run.sh 185 185 1 v    # uma fase com o detalhe de cada onda (ouro, vidas, torres e melhorias)
./build_and_run.sh skills         # testes das habilidades
```

A pasta `build/` é temporária. Nada aqui é importado pelo Unity (está fora de `Assets/`).

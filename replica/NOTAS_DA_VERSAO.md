# Notas da versão — Chrono Defense 0.1.0 (teste fechado)

A Play Console aceita até **500 caracteres por idioma** em "Notas da versão". Os blocos abaixo já estão no formato
dela (tags `<pt-BR>` / `<en-US>`) e dentro do limite — é só colar.

## Para colar na Play Console
```
<pt-BR>
Bem-vindo ao teste fechado do Chrono Defense!
• Era 1 completa: 100 fases na Pré-História e 10 chefes
• 4 campeões com evolução em 3 caminhos e o herói Krog
• Fácil, Médio, Difícil e modos especiais, Missões, Odisseia e Desafio do Dia
• Tutorial na primeira fase, português e inglês
• Sons e músicas provisórios
Conte o que achou: dificuldade, travadas e o que ficou confuso. Obrigado por testar!
</pt-BR>
<en-US>
Welcome to the Chrono Defense closed test!
• Full Era 1: 100 Prehistory levels and 10 bosses
• 4 champions with 3 upgrade paths and the hero Krog
• Easy, Medium, Hard and special modes, Quests, Odyssey and Daily Challenge
• First-level tutorial, Portuguese and English
• Placeholder sounds and music
Tell us what you think: difficulty, slowdowns and anything confusing. Thanks for testing!
</en-US>
```

## O que entrou nesta versão (detalhe interno, para o Iuri)
- Build de loja: App Bundle assinado, Android 10+, API alvo 36, ARM64 + ARMv7, ícone adaptável.
- Primeira experiência: tutorial curto na Fase 1; idiomas PT/EN nas Configurações.
- Áudio: 18 efeitos + 2 músicas sintetizados; volumes separados; vibração e números de ouro opcionais; tremor leve.
- Escopo: só a Era 1 (Eras 2–5 "em breve"); loja só com itens "em breve"; fase de teste escondida.
- Balanceamento: Difícil menos punitivo no começo (sem derrota nas 3 primeiras ondas); Fácil/Médio 100/100 no robô.
- Correções (QA): apagar progresso travava a partida; derrota "desfeita" por pausa→menu; ouro infinito com
  adiantar+continuar; Desafio do Dia e Odisseia na virada de dia/ano; janelas que fechavam ao tocar dentro; e mais
  (ver `replica/BUGS.md`).
- Ferramentas: comandos de capturas da loja e gravação de vídeos; testes EditMode rodando fora do Unity.

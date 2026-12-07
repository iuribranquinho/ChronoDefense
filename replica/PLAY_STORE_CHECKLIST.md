# Chrono Defense — Checklist da Google Play (teste fechado)

Escrito na sessão autônoma de 03/12/2026 (Bloco 1). O Bloco 3 acrescenta as seções de **Segurança de dados** e
**classificação indicativa (IARC)** no fim deste arquivo.

## O que já está pronto no projeto (não compilado — conferir ao abrir o Unity)
- Comando **Tools ▸ Chrono ▸ Build Android ▸ AAB de loja (release)** (`Editor/AndroidBuild.cs`, `BuildStore()`):
  - App Bundle (`.aab`), IL2CPP **Release**, **ARM64 + ARMv7**, `Development` desligado (sem Profiler, sem FPS);
  - Min API **29** (Android 10), Target API **36** (Android 16 — exigência da Play para apps novos e atualizações
    desde 31/08/2026);
  - ID `com.chronodefense.game`, nome "Chrono Defense", paisagem (esquerda/direita);
  - `bundleVersion` **0.1.0**; `bundleVersionCode` sobe +1 a cada AAB de loja (volta ao anterior se o build falhar);
  - ícone adaptável aplicado automaticamente (`Assets/_ChronoDefense/Art/Icon/`);
  - assinatura: usa a keystore de `Keystore/` **se existir**; sem ela, gera `..._DEBUG-ASSINADO.aab` e avisa
    (a Play **recusa** esse — serve só para conferir que o build passa).
  - Saída: `Builds/Android/ChronoDefense_0.1.0_vcN.aab`.
- Linha de comando: `.\Tools\unity_batch.ps1 -Mode method -Method ChronoDefense.Editor.AndroidBuild.BuildStoreFromCommandLine`
- Ícone da ficha da loja (512×512, PNG): `Assets/_ChronoDefense/Art/Icon/ICON_PlayStore_512.png`.
- `.gitignore` já ignora `Keystore/`, `*.keystore`, `*.jks` e `keystore.properties`.

## 1. Primeira abertura do Unity (antes de tudo)
1. Abrir o projeto e esperar compilar. Se aparecer erro em `AndroidBuild.cs`, ver "Riscos de compilação" abaixo.
2. **Tools ▸ Chrono ▸ Build Android ▸ Aplicar ícone do app** → conferir em Edit ▸ Project Settings ▸ Player ▸
   Android ▸ Icon ▸ Adaptive se fundo e frente apareceram (camada de fundo azul, frente com torre e engrenagens).
3. Conferir que o **Android SDK Platform 36** está instalado (Unity Hub ▸ Installs ▸ 6000.6.10f1 ▸ módulo Android).
   Se o Unity pedir para atualizar o SDK durante o build, aceitar (isso é você, não a sessão automática).
4. Rodar **Build Android ▸ AAB de loja (release)** uma vez **sem keystore** só para ver se passa
   (sai `_DEBUG-ASSINADO.aab`).

## 2. Criar a keystore de upload (só uma vez — GUARDAR PARA SEMPRE)
Com o Play App Signing (padrão), o Google guarda a chave do app; a sua keystore é só a **chave de upload**.
Se perder, dá para pedir troca no suporte, mas leva dias. Faça backup em 2 lugares fora do PC (pendrive + cofre de senhas).

Opção A — pelo Unity: Project Settings ▸ Player ▸ Android ▸ Publishing Settings ▸ **Keystore Manager** ▸
Create New ▸ salvar em `ChronoDefense\Keystore\chronodefense-upload.keystore`, alias `upload`, validade 50 anos.

Opção B — terminal (PowerShell), usando o JDK que vem com o Unity:
```powershell
cd C:\Users\iurib\Documents\ChronoDefense
mkdir Keystore
& "C:\Program Files\Unity\Hub\Editor\6000.6.10f1\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\keytool.exe" `
  -genkeypair -v -keystore Keystore\chronodefense-upload.keystore -alias upload `
  -keyalg RSA -keysize 2048 -validity 18250
```
(Pede a senha e nome/organização; pode pôr "Iuri" / "Chrono Defense" / BR.)

Depois crie `Keystore\keystore.properties` (texto puro, **não sobe para o Git**):
```
storePassword=SUA_SENHA
keyAlias=upload
keyPassword=SUA_SENHA
```
Alternativa sem arquivo: variáveis de ambiente `CHRONO_KEYSTORE_PASS`, `CHRONO_KEY_ALIAS`, `CHRONO_KEY_PASS`.
O comando lê, assina e apaga as senhas da memória do Editor no fim.

## 3. Gerar o AAB de loja
1. **Tools ▸ Chrono ▸ Build Android ▸ AAB de loja (release)**.
2. A janela final deve dizer "Assinado com a keystore de upload Keystore/chronodefense-upload.keystore".
3. Conferir tamanho: a Play aceita até 200 MB no módulo base (o Unity avisa acima disso —
   `AndroidValidateAppBundleSize` já está ligado). Se passar, ativar Play Asset Delivery
   (Player ▸ Publishing ▸ Split Application Binary) — só se precisar.
4. Opcional, recomendado: Build Profiles ▸ Android ▸ **Debug Symbols = Public** (formato zip) para os relatórios
   de travamento da Play mostrarem nomes de funções; subir o `.zip` de símbolos junto com o AAB.

## 4. Play Console
1. Criar a conta de desenvolvedor em play.google.com/console (taxa única de US$ 25; verificação de identidade).
2. **Conta pessoal nova**: para liberar a produção, o app precisa de um **teste fechado com pelo menos 12 testadores
   ativos por 14 dias seguidos**. Começar o teste fechado o quanto antes. (Conta de organização não tem essa regra.)
3. Criar o app: nome "Chrono Defense", idioma padrão Português (Brasil), Jogo, Gratuito (decidir monetização antes —
   ver pesquisa de mercado).
4. Testes ▸ **Teste fechado** ▸ criar faixa ▸ lista de e-mails dos testadores (ou Grupo do Google) ▸ subir o AAB.
   Aceitar o Play App Signing quando pedir.
5. Preencher o painel "Configurar seu app": política de privacidade (URL — Bloco 3 prepara), acesso ao app
   (tudo liberado sem login), anúncios (sim/não), classificação de conteúdo (IARC), público-alvo
   (**não marcar crianças <13** a menos que siga a política Famílias), Segurança de dados, app de governo (não),
   recursos financeiros (não), saúde (não).
6. Ficha da loja: nome (até 30), descrição curta (até 80), descrição completa (até 4000), **ícone 512×512**
   (`ICON_PlayStore_512.png`), **imagem de destaque 1024×500**, **2 a 8 capturas** de celular (Bloco 5 prepara os
   comandos de captura), categoria Estratégia, e-mail de contato.
7. Enviar para revisão. A primeira revisão costuma levar de alguns dias até ~1 semana.

## 5. A cada nova versão
- Mudar `StoreVersionName` em `AndroidBuild.cs` (0.1.1, 0.2.0...). O `versionCode` sobe sozinho.
- Gerar o AAB, subir na mesma faixa, escrever as notas da versão (PT e EN — Bloco 8 prepara).

## Riscos de compilação (conferir na volta)
- `PlayerSettings.GetSupportedIconKinds / GetPlatformIcons / SetPlatformIcons` com `NamedBuildTarget`: se o Unity
  reclamar da sobrecarga, trocar `android` por `BuildTargetGroup.Android` nessas três chamadas.
- `PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget, ...)`: idem, se faltar, usar `BuildTargetGroup.Android`.
- `(AndroidSdkVersions)36`: cast numérico; funciona mesmo se o enum não tiver o nome `AndroidApiLevel36`.
- `BuildPlayerOptions.extraScriptingDefines` (define `CHRONO_FPS` no APK release de medição).
- Alvo API 36 com edge-to-edge obrigatório: conferir no celular se HUD e botões respeitam a área segura (notch).
- Requisito de páginas de 16 KB (Android 15+): o Unity 6 já gera as bibliotecas alinhadas; a Play Console avisa se não.

## Ícone
Gerado a partir da arte existente do botão "Campeões" do hub (`HUB_Icon_Champions.png`, 308 px): torre de pedra
com engrenagens (= "defesa" + "tempo"), sem marca de terceiros. Por vir de 308 px, fica um pouco suave no 512.
**Recomendado antes da produção**: pintar a mesma ideia em 1024 px (sem aro, fundo separado) e substituir os três
PNGs em `Art/Icon/` com os mesmos nomes.
- `ICON_Adaptive_Background.png` (432×432): gradiente azul.
- `ICON_Adaptive_Foreground.png` (432×432, transparente): disco com torre + engrenagens dentro da zona segura (66 dp).
- `ICON_PlayStore_512.png` (512×512, sem transparência): selo com aro dourado — para a ficha da loja.

Fontes: [Requisito de API alvo — Android Developers](https://developer.android.com/google/play/requirements/target-sdk),
[Ajuda Play Console — API alvo](https://support.google.com/googleplay/android-developer/answer/11926878).

---

# Parte do Bloco 3 (03/12): privacidade, Segurança de dados e classificação

## 6. ANTES do AAB de loja: tirar dois pacotes que não são usados
O `Packages/manifest.json` tem **`com.unity.analytics` (3.8.2)** e **`com.unity.purchasing` (5.5.1)**, e o
Unity Connect está ligado (`ProjectSettings/UnityConnectSettings.asset`, `m_Enabled: 1`). Nenhum script do jogo usa
esses pacotes (conferido por busca: zero referências), mas:
- o **Purchasing** põe a permissão de cobrança do Google Play no AAB → a Play Console trata o app como "tem compras";
- o **Analytics** antigo pode mandar eventos de uso para a Unity e pode trazer a permissão do ID de publicidade.
Com eles, as respostas "não coleta nada" abaixo deixam de ser verdade. **Recomendado:** Window ▸ Package Manager ▸
remover os dois (ou apagar as duas linhas do manifest com o Unity fechado), e em Project Settings ▸ Services
desligar tudo. Os pacotes `com.unity.microsoft.gdk*` (Xbox/PC) também não servem para Android — opcional remover.
Depois de gerar o AAB, conferir em Play Console ▸ App bundle explorer ▸ Permissões: não deve aparecer
`com.android.vending.BILLING` nem `com.google.android.gms.permission.AD_ID`.
(Quando as compras de verdade entrarem — Passe da Era, Gemas — o Purchasing volta, e a Segurança de dados muda.)

## 7. Política de privacidade (obrigatória na Play)
- Texto pronto em `replica/POLITICA_PRIVACIDADE.md` e página pronta `replica/POLITICA_PRIVACIDADE.html` (PT + EN,
  funciona no celular e no modo escuro). Falta só pôr o **e-mail de contato** nos dois lugares marcados.
- Hospedar a página num endereço público e fixo (ex.: GitHub Pages de um repositório público só com esse HTML,
  ou Google Sites). Colar a URL em: Play Console ▸ Política do app ▸ Política de privacidade, **e** em
  `Assets/_ChronoDefense/Scripts/UI/GameLinks.cs` (`PrivacyPolicyUrl`) para o botão das Configurações abrir.

## 8. Formulário "Segurança de dados" (Play Console ▸ Conteúdo do app) — respostas
Valem **depois do passo 6** (sem Analytics/Purchasing):
| Pergunta | Resposta |
|---|---|
| O app coleta ou compartilha algum dos tipos de dados do usuário obrigatórios? | **Não** |
| (Com "Não", o formulário pula criptografia/exclusão) | — |
| Seção "Dados do usuário" resultante | "Nenhum dado coletado" / "Nenhum dado compartilhado com terceiros" |
Outras declarações em Conteúdo do app:
- **Anúncios:** "Não, meu app não contém anúncios".
- **ID de publicidade:** "Não" (o app não usa o ID de publicidade).
- **Acesso ao app:** "Todas as funcionalidades estão disponíveis sem restrições de acesso" (não tem login).
- **App de notícias / governo / recursos financeiros / saúde / COVID:** Não.
- **Público-alvo:** recomendação para o teste fechado: **13 anos ou mais** (13–15, 16–17, 18+). Marcar menores
  de 13 coloca o app nas regras do programa Famílias (revisão mais rígida, exigências extras de anúncio e
  conteúdo). Dá para mudar depois. Se marcar <13, responder também que o app não coleta dados de crianças.
- **Recursos que interagem com o usuário:** nenhum (sem chat, sem compartilhar localização, sem conteúdo de
  usuários). **Compras digitais:** nenhuma nesta versão (os preços em R$ da loja aparecem como "em breve").

## 9. Questionário de classificação (IARC) — respostas sugeridas
Categoria: **Jogo** (Jogos e entretenimento). E-mail de contato da classificação: o do desenvolvedor.
| Tema | Resposta | Observação |
|---|---|---|
| Violência | **Sim — violência de fantasia/desenho, leve** | Campeões atacam animais pré-históricos e inimigos estilizados; não há humanos realistas feridos, mutilação nem morte detalhada. **Conferir:** o efeito "Sangramento" mostra sangue? Se não mostra (só número/cor), responder "sem sangue". |
| Medo/terror | Não | |
| Sexualidade / nudez | Não | |
| Linguagem imprópria | Não | |
| Drogas, álcool, tabaco | Não | |
| Jogos de azar (apostas, cassino, caça-níqueis) | Não | O baú diário dá prêmios fixos por dia, não é sorteio. |
| Itens aleatórios pagos (loot box) | Não | |
| Humor ofensivo / discriminação | Não | |
| Interação entre usuários / chat | Não | |
| Compartilha localização | Não | |
| Compras digitais | Não (nesta versão) | Mudar quando as compras de verdade entrarem. |
Resultado esperado: algo como **PEGI 7 / ESRB Everyone 10+ / ClassInd 10** (a IARC decide; não é garantido).

**Ponto de atenção (para decidir antes das Eras 2–3):** o elenco de heróis tem figuras religiosas reais
(Jesus de Nazaré e o profeta Maomé como heróis jogáveis com modelo 3D). Para muitos muçulmanos, qualquer imagem do
profeta é ofensiva; isso pode gerar denúncias na loja e reação da comunidade. Não afeta o teste fechado (só a
Era 1), mas vale decidir com calma (trocar por outra figura histórica, ou representar sem rosto/imagem).

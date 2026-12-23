# Início rápido

**Leia em outros idiomas:**

<small id="lang-list">[English](../QUICKSTART.md) · [Português (Brasil)](./QUICKSTART.pt-BR.md) · [Deutsch](./QUICKSTART.de.md) · [Español](./QUICKSTART.es.md) · [Français](./QUICKSTART.fr.md) · [हिन्दी](./QUICKSTART.hi.md) · [日本語](./QUICKSTART.ja.md) · [한국어](./QUICKSTART.ko.md) · [简体中文](./QUICKSTART.zh-Hans.md) · [繁體中文](./QUICKSTART.zh-Hant.md)</small>

Guia do usuário final para o CursorPace. Para compilar a partir do código-fonte, consulte [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md).

## Instalar

Baixe uma compilação na página Releases deste repositório.

**Windows.** Execute `CursorPace-*-win-x64-setup.exe`. Se o SmartScreen avisar que o aplicativo não está assinado, escolha **Mais informações** e, em seguida, **Executar assim mesmo**. O **Entrar** requer o [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703). O instalador oferece a página de download quando ele está ausente.

**Linux.** Para a maioria das distribuições, `chmod +x CursorPace-*-linux-x64.AppImage` (ou o arquivo `linux-arm64`) e execute-o. No Debian ou Ubuntu, `sudo apt install ./CursorPace-*-linux-x64.deb` (ou `linux-arm64`) obtém o GTK e o WebKit. O login do Google pode ser bloqueado no WebKit; use GitHub, e-mail ou entre no Windows.

**macOS.** Abra `CursorPace-*-osx-arm64.dmg` (Apple Silicon) ou `*-osx-x64.dmg` (Intel) e arraste `CursorPace.app` para Aplicativos. Se o Gatekeeper bloquear o aplicativo não assinado, clique com o botão direito em **Abrir** uma vez e, em seguida, escolha **Abrir assim mesmo** em **Configurações do Sistema → Privacidade e Segurança**.

Após uma instalação empacotada, o CursorPace verifica as versões do GitHub na inicialização. Se uma versão mais recente estiver disponível, a janela abre mesmo quando o aplicativo foi iniciado na bandeja, e você pode escolher **Atualizar** ou **Ignorar**. **Ignorar** não memoriza a escolha; a próxima inicialização perguntará novamente. **Atualizar** baixa o pacote para esta instalação, verifica o arquivo SHA-256 publicado, instala-o e reinicia. Use **Configurações** → **Sobre** → **Verificar atualizações** para verificar imediatamente. Se você já estiver na versão mais recente, o aplicativo informará isso. Uma atualização de pacote Debian solicita permissão de administrador. Uma compilação não empacotada abre a página Releases em vez de instalar. A primeira versão que inclui esta verificação não pode atualizar uma instalação antiga por conta própria; instale essa versão manualmente uma vez.

## Primeira execução

**Iniciar na bandeja de notificação** está ativado por padrão, portanto, a primeira inicialização pode mostrar apenas o ícone da bandeja. Abra a janela a partir desse ícone ou inicie com `--show`. No Linux, o inicializador do menu da área de trabalho abre a janela diretamente.

1. Escolha **Entrar**.
2. Conclua o login do Google, GitHub ou de dois fatores na janela incorporada. Ela será fechada quando o Cursor aceitar a sessão. Se você já vir sua conta, escolha **Continuar**.
3. O ciclo de faturamento e o uso aparecem no gráfico.

Você pode entrar mais tarde em **Configurações** → **Conta Cursor**. Após uma atualização bem-sucedida, esse cabeçalho será lido como **Conta Cursor (conectada)**. **Atualizar** na barra de título, ou **Atualizar agora** nas Configurações, busca os dados imediatamente.

**Sair** limpa a sessão do Cursor. No Windows e macOS, um login salvo do Google ou GitHub pode permanecer, portanto, o próximo login pode pular essa senha. No Linux, **Sair** limpa todo o perfil do navegador. As amostras de uso permanecem no disco.

Com **Atualizar uso automaticamente** ativado, as atualizações ocorrem em uma marca de 1, 2, 4, 6 ou 12 horas a partir da meia-noite local. Na inicialização, uma atualização é executada apenas após a última tentativa bem-sucedida ter pelo menos 20 minutos e um intervalo agendado ter sido perdido ou o intervalo completo já ter decorrido.

## Janela principal

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="600">
</p>

Três cartões ficam acima do gráfico:

- **Início do ciclo** e **Próxima renovação**. No ciclo atual, o tempo restante fica ao lado da data de renovação.
- Uma previsão para cada modelo. Dentro do ciclo, este é o tempo de esgotamento. Quando a leitura está acima da linha tracejada de uso esperado, uma linha menor abaixo dela indica quando essa linha alcançará a leitura se o uso for interrompido. Sem uma estimativa de esgotamento, uma leitura acima da linha mostra esse tempo de recuperação. Sobre ou abaixo da linha, é a porcentagem projetada na renovação. No ciclo atual, uma data inclui a espera; a linha de recuperação quebra dentro do cartão quando a janela é estreita.
- **Última medição**: a amostra mais recente neste ciclo, com % do Cursor, % de Outros, % de Uso esperado e a distância de cada série em relação a esse ritmo.

Anterior e Próximo no cabeçalho do mês movem-se pelos ciclos armazenados. Abaixo desse cabeçalho, `Cursor dd-MMM HH:mm` é a atualização mais recente. Um ponto vermelho significa que a conta está desconectada ou a atualização falhou. Clique nele para abrir **Conta Cursor**. Quando um **Servidor de sincronização** está configurado, ele e seu último horário de sucesso também aparecem lá. Um ponto vermelho significa que a última tentativa falhou. Clique nele para abrir **Servidor de sincronização**.

| Intervalo | O que mostra |
| --- | --- |
| **1D** / **2D** | As últimas 24 ou 48 horas |
| **5D** | Os últimos cinco dias |
| **1S** | Os últimos sete dias |
| **2S** | Os últimos 14 dias |
| **1M** | Todo o ciclo exibido, uma amostra por dia local |

No ciclo ativo, um intervalo curto mostra o histórico até o momento atual e mantém tempo extra na escala para que as linhas parem antes da borda direita: 2 horas em **1D**, 4 horas em **2D**, 5 horas em **5D**, 6 horas em **1S** e 12 horas em **2S**. Esse tempo extra para na renovação. Em um ciclo anterior, o intervalo termina na renovação daquele ciclo. O início permanece no Início do ciclo quando a janela começaria antes disso.

Arraste sobre o Gráfico para aplicar zoom. O clique com o botão direito retorna para **1M**. Escolher um botão de intervalo, incluindo o que já está selecionado, remove o zoom e mostra esse intervalo. **Cada amostra até** (**2D**, **4D**, **7D** ou **14D**, padrão **14D**) define até onde o gráfico plota cada amostra e rotula a hora local. Intervalos mais longos mantêm a última amostra de cada dia e rotulam o dia do mês. O eixo vertical ajusta os valores na tela, até 120%.

Mova o ponteiro para ler Cursor, Outros modelos e Uso esperado naquele momento. Após a última amostra, Cursor e Outros mostram a estimativa, marcada como `estimated`. Durante um zoom, a leitura também mostra cada valor no início do zoom e a alteração a partir dali.

| Controle | Ação |
| --- | --- |
| **Atualizar** | Buscar o uso do Cursor agora. Oculto na página de Configurações |
| **Configurações** | Abrir Configurações nesta janela |
| **Voltar** | Retornar ao gráfico |
| **Minimizar** / **Maximizar** | Controles de janela padrão. O aplicativo permanece na bandeja |
| Fechar | Ocultar a janela. O aplicativo permanece na bandeja |

A janela lembra seu tamanho, posição e estado maximizado. Rótulos informativos podem ser selecionados e copiados.

## Esperado e estimado

- **Uso esperado** no gráfico é a linha tracejada de 0% no Início do ciclo até 100% na Próxima renovação. O cursor usa esta linha.
- **Cursor** e **Outros modelos** são as amostras medidas.
- **Esperado** em um CSV de ciclo segue cada amostra e, em seguida, distribui a cota restante até 100% na renovação.
- **Estimado** é a projeção pontilhada da última amostra em direção à renovação. Após a última amostra, o cursor usa esta linha. Sua taxa diária é a sua média desde o Início do ciclo combinada com sete dias na taxa esperada, para que um pico no início do ciclo ou uma semana tranquila não altere a previsão. O tempo restante e a porcentagem projetada na renovação usam a mesma taxa.

Modelos Cursor e Outros modelos permanecem independentes.

## Configurações

As Configurações substituem o gráfico. **Voltar**, ou o cabeçalho **Configurações**, retorna a ele. A última guia é aberta novamente na próxima vez, inclusive após uma reinicialização.

O **Servidor de sincronização** é opcional. [Servidor de sincronização CursorPace](https://github.com/wsj-br/CursorPace-SyncServer) compartilha amostras de uso e limites de ciclo de faturamento entre máquinas em uma rede local, para que um Mac, um PC com Windows e uma máquina Linux no mesmo ambiente de desenvolvimento mostrem o mesmo gráfico. Instale e execute o servidor a partir desse Repositório. Tema, Idioma, posicionamento da janela e opções de Inicialização permanecem em cada computador.

| Aba | O que você pode definir |
| --- | --- |
| Inicialização e Exibição | **Iniciar ao fazer login**, **Iniciar na bandeja de notificação**, tema (Sistema, Claro ou Escuro), **Idioma** (os locais no `locales/ui-languages.json` incorporado, com o inglês rotulado como **English (US)** e **English (UK)** adicionado para formatos de data e hora do Reino Unido; a primeira inicialização usa o local do sistema operacional; English (US) e English (UK) quando esse manifesto não pode ser lido) e **Cada amostra até** |
| Conta Cursor | **Entrar** (oculto enquanto estiver Conectado), **Atualizar agora**, **Sair** e atualização automática a cada 1, 2, 4, 6 ou 12 horas |
| Servidor de sincronização | **Sincronizar com o servidor**, URL do servidor, Token da API, Nome da máquina (o nome do host por padrão) e **Sincronizar agora**. O link abre o Repositório no GitHub do servidor de sincronização |
| Exportar e Backup | **Exportar ciclo em CSV** para o ciclo na tela, **Exportar uso** para cada amostra armazenada enquanto estiver conectado, e **Backup** / **Restaurar** de configurações e amostras como um único arquivo zip. **Abrir pasta** abre o destino |
| Sobre | Versão, data e hora da compilação em UTC, direitos autorais, Licença MIT, o Repositório no GitHub e **Verificar atualizações** |

O Backup e a Restauração mantêm o login do Cursor nesta máquina.

## Bandeja

Clique no ícone, ou escolha **Abrir**, para exibir a janela. **Sair** encerra o aplicativo. A dica de ferramenta mostra a porcentagem de hoje e, assim que houver dados suficientes, a porcentagem projetada na renovação.

No macOS, um clique abre o menu da bandeja, e o ícone do Dock fica oculto enquanto a janela estiver oculta ou minimizada. Exiba a janela a partir da bandeja, com `--show`, ou iniciando o aplicativo novamente.

Se o ícone estiver ausente, abra a área de notificação. No GNOME, a extensão AppIndicator pode ser necessária.

Uma segunda inicialização exibe a janela que já está em execução. Uma segunda inicialização com `--background` a deixa oculta. `--show` força a abertura da janela. **Iniciar ao fazer login** segue **Iniciar na bandeja de notificação**.

## Dados

```text
Windows: %LocalAppData%\CursorPace\
Linux:   ~/.local/share/CursorPace/
macOS:   ~/Library/Application Support/CursorPace/
```

`settings.json` contém preferências, posicionamento da janela e limites de ciclo. `usage-samples.json` contém as amostras. O login do Cursor reside em `WebView2` no Windows, `WebView` no Linux e macOS, ou `WebView-AppImage` ao executar um AppImage no Linux. Um arquivo que não puder ser analisado é copiado para `*.corrupt.json` e substituído por um em branco. Um arquivo bloqueado ou ilegível é deixado como está.

Exclua a pasta para começar do zero. No Windows, desinstalar o aplicativo a remove. No Linux e macOS, exclua-a manualmente.

## Renovação

Uma busca que relata um novo Início do ciclo arquiva o Ciclo anterior e mantém suas amostras. Anterior e Próximo abrem esses ciclos. O aplicativo também é atualizado quando a data local atinge a renovação armazenada. A janela pode permanecer oculta. O processo precisa estar em execução para essa verificação e para atualizações automáticas.

## Desinstalar

Saia pelo menu da bandeja. No Windows, desinstale o **CursorPace** em **Aplicativos instalados**. No Linux e macOS, exclua o aplicativo e, para um início limpo, a pasta de dados acima.

## Solução de problemas

**O aplicativo não inicia.** Finalize qualquer processo `CursorPace` e inicie novamente. No Windows, verifique o Visualizador de Eventos. No Linux, tente `journalctl --user -xe`. No macOS, verifique o Console.app. Se o Linux ficar em 100% de CPU, ou `crash.log` disser `Could not create glyphTypeface`, instale uma versão mais recente que a 0.3.0. Se **Iniciar ao fazer login** ainda apontar para um AppImage excluído, execute o novo AppImage uma vez.

**O login falha ou "O módulo especificado não pôde ser encontrado".** No Windows, instale o [WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703) (Evergreen x64). No Linux, instale `libwebkit2gtk-4.1-0`. Se o Google bloquear o navegador integrado, use o GitHub ou e-mail. Escolha **Continuar** quando sua Conta Cursor já estiver na tela.

**O uso não é atualizado.** Confirme a **Conta Cursor (conectada)** e as atualizações automáticas, ou escolha **Atualizar**. Verifique a data, a hora e o fuso horário do sistema. Após um limite de taxa do Cursor, o aplicativo aguarda pelo próximo intervalo.

**Um servidor de sincronização local está inacessível no macOS.** Consulte [soluções alternativas para sincronização local no macOS](#macos-local-sync-workarounds).

**O ícone da bandeja ou da barra de tarefas está ausente.** Abra a área de notificação. No Linux, reinicie o aplicativo para que ele possa gravar `~/.local/share/applications/CursorPace.desktop`. Se o ícone da barra de tarefas ainda for uma engrenagem genérica, saia uma vez ou, no X11, pressione Alt+F2, digite `r` e pressione Enter.

**O botão Abrir do AppManager não faz nada (Linux).** Versões mais antigas podiam excluir o inicializador registrado pelo AppManager. Atualize o CursorPace através do AppManager para que ele possa registrar o inicializador atual.

**As configurações não estão sendo salvas ou a porcentagem de hoje parece incorreta.** Confirme se você pode gravar na pasta de Dados. Se `settings.corrupt.json` existir, exclua-o e `settings.json` para redefinir. Em seguida, verifique o relógio e escolha **Atualizar**.

**Iniciar ao fazer login não faz nada.** Confirme se a configuração está ativada. O Windows armazena `CursorPace` na chave Run do usuário atual e adiciona `--background` quando a inicialização na bandeja está ativada. Um aplicativo macOS assinado aparece em **Abrir no Login**. Uma compilação não assinada usa `~/Library/LaunchAgents/com.cursorpace.app.plist` e inicia o `.app` com `/usr/bin/open`. O Linux usa `~/.config/autostart/cursor-pace.desktop`. Uma entrada AppImage precisa apontar para o arquivo `.AppImage`. Desative e ative a configuração, ou inicie o novo AppImage uma vez, para reescrevê-la.

**Dois ícones na bandeja ou desconectado após uma reinicialização do Linux.** Saia pela bandeja e inicie o aplicativo uma vez. No Linux, entre novamente em uma compilação atual para que a sessão seja armazenada em `cookies.sqlite`.

### Soluções alternativas para sincronização local no macOS

No macOS 15 ou posterior, permita o CursorPace quando ele solicitar acesso à **Rede Local**. Verifique a configuração em **Configurações do Sistema → Privacidade e Segurança → Rede Local**. O `Info.plist` do aplicativo explica por que o acesso é solicitado, mas não concede acesso nem substitui uma identidade de assinatura. Se o aplicativo não assinado ainda não conseguir alcançar seu servidor de sincronização LAN, tente uma destas opções:

1. **Use o endereço VPN do servidor (recomendado).** Se ambos os dispositivos usarem uma VPN como o Tailscale, insira o endereço VPN e a porta existente do servidor em **Configurações → Servidor de sincronização**. Mantenha o mesmo Token da API e escolha **Sincronizar agora**. Isso não altera as configurações de privacidade do macOS.
2. **Tente iniciar diretamente pelo Terminal.** Saia completamente do CursorPace pelo menu da bandeja e, em seguida, execute o executável abaixo pelo Terminal.app em vez de usar `open -a`. Tente sincronizar com a URL da LAN. A Apple documenta uma exceção de Rede Local para ferramentas de linha de comando iniciadas pelo Terminal e seus processos filhos; isso não é uma concessão persistente para o Finder ou inicializações de itens de login.

   ```bash
   /Applications/CursorPace.app/Contents/MacOS/CursorPace
   ```

3. **Permita apenas o IP da LAN do servidor em todo o sistema.** No macOS 15.5 ou posterior, a Apple documenta uma exceção de endereço para cada tipo de interface. Se você precisar que a URL da LAN funcione no Finder ou no login, substitua `192.0.2.10` pelo endereço IPv4 do seu servidor, mantenha `/32` para limitar a exceção a esse host e reinicie seu Mac após executar o comando. Para Wi-Fi, use `AllowedWiFiLocalNetworkAddresses` em vez disso.

   ```bash
   sudo defaults write com.apple.network.local-network \
     AllowedEthernetLocalNetworkAddresses -array-add "192.0.2.10/32"
   ```

Essa exceção permite que **todos os aplicativos** no Mac alcancem esse IP em **qualquer porta** sobre o tipo de interface selecionado. Use a opção VPN se desejar deixar as proteções de LAN por aplicativo inalteradas.

Consulte a [nota técnica de Privacidade de Rede Local da Apple](https://developer.apple.com/documentation/technotes/tn3179-understanding-local-network-privacy#macOS-considerations) para obter detalhes.

As traduções desta página são produzidas automaticamente. Prefira esta página em inglês caso uma tradução discorde do aplicativo.

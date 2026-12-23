# CursorPace

**Leia em outros idiomas:**

<small id="lang-list">[English](../README.md) · [Português (Brasil)](./README.pt-BR.md) · [Deutsch](./README.de.md) · [Español](./README.es.md) · [Français](./README.fr.md) · [हिन्दी](./README.hi.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md) · [简体中文](./README.zh-Hans.md) · [繁體中文](./README.zh-Hant.md)</small>

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="400">
</p>

Aplicativo de desktop para Windows, Linux e macOS que rastreia a cota de modelos do Cursor ao longo de um ciclo de faturamento. Entre com sua Conta Cursor para importar o uso automaticamente. O gráfico mostra duas porcentagens independentes: **Modelos Cursor** e **Outros modelos**.

A linha tracejada de **Uso esperado** é um ritmo constante de 0% no início do ciclo até 100% na próxima renovação. Cursor e Outros modelos seguem suas amostras. Uma estimativa separada projeta o consumo diário e a exaustão com base no seu ritmo médio até agora, suavizada em direção ao ritmo esperado para que um dia agitado ou uma semana tranquila não a alterem drasticamente. [QUICKSTART.md](QUICKSTART.pt-BR.md) abrange o gráfico, a bandeja e as configurações.

O login usa um WebView nativo incorporado (WebView2 no Windows, WKWebView no macOS, WebKitGTK no Linux) e sua sessão do painel do Cursor. Não há API oficial de plano pessoal nem chave de API de equipe.

## Requirements

- Windows 10 ou 11 x64, Linux x64 ou ARM64 ou macOS (Intel ou Apple Silicon)
- Para uma instalação de release no Windows: o payload do app é autocontido. **Entrar** também precisa do [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703) (já presente na maioria dos PCs com Windows 11; o instalador oferece a página de download se ele estiver ausente)
- Linux: WebKitGTK 4.1 (`libwebkit2gtk-4.1-0`; WPE pode funcionar dependendo da build do Avalonia WebView). Ícones de bandeja do GNOME podem precisar da extensão AppIndicator. O app usa Inter empacotada e ignora fontes `.woff` do sistema, então uma face WOFF padrão não pode travar ou causar falha na inicialização.
- macOS: WKWebView (embutido). As releases não são assinadas; o Gatekeeper pode exigir **Open Anyway** em **Configurações do Sistema → Privacidade e Segurança**
- Para compilar a partir do código-fonte: [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Instalar

1. Baixe a compilação para sua plataforma na página de Releases deste repositório:
   - **Windows**: `CursorPace-*-win-x64-setup.exe`
   - **Linux**: `CursorPace-*-linux-x64.AppImage` ou `*-linux-x64.deb` (x86_64), ou os arquivos `linux-arm64` correspondentes (ARM64)
   - **macOS**: `CursorPace-*-osx-arm64.dmg` (Apple Silicon) ou `*-osx-x64.dmg` (Intel)
2. **Windows**: execute o instalador. Se o SmartScreen avisar que o aplicativo não está assinado, escolha **Mais informações** e, em seguida, **Executar assim mesmo**. Se o WebView2 Runtime estiver faltando, abra a página de download que o instalador oferece.
3. **Linux**: torne o AppImage executável (`chmod +x`), depois execute-o. O primeiro lançamento pode levar um momento enquanto o pacote é extraído. No Debian ou Ubuntu, `sudo apt install ./CursorPace-*.deb` instala o pacote e obtém as dependências GTK/WebKit.
4. **macOS**: abra o DMG, arraste `CursorPace.app` para Aplicativos e abra-o. Se o Gatekeeper bloquear o aplicativo não assinado, clique com o botão direito e selecione **Abrir** uma vez, depois escolha **Abrir mesmo assim** em **Configurações do Sistema → Privacidade e Segurança**.
5. Entrar em Cursor. No Linux, o inicializador do menu da área de trabalho abre a janela diretamente. Se você iniciar o executável e ele abrir na bandeja de notificação, abra a janela a partir do ícone da bandeja ou inicie com `--show`.

Instalações via pacotes verificam a página de Releases deste repositório na inicialização. Se existir uma versão mais recente, a janela abre com **Atualizar** ou **Ignorar**. **Ignorar** perguntará novamente na próxima vez que o app for iniciado. **Atualizar** baixa o pacote correspondente, verifica seu checksum SHA-256, instala-o e reinicia. **Configurações** → **Sobre** → **Verificar atualizações** executa a mesma verificação. Uma atualização de `.deb` no Linux solicita permissão de administrador. Uma build não empacotada (por exemplo, `dotnet run`) pode reportar uma nova versão e abrir a página de Releases, mas não substitui a si mesma. Builds anteriores ao primeiro lançamento que inclui esta verificação ainda precisam de uma atualização manual. Pacotes de Windows e macOS não assinados ainda podem exibir o SmartScreen ou Gatekeeper.

Consulte [QUICKSTART.md](QUICKSTART.pt-BR.md) para a configuração inicial, login na Conta Cursor, o gráfico de uso, comportamento da bandeja e solução de problemas.

No macOS 15 ou posterior, conectar-se a um servidor de sincronização na sua rede local pode solicitar acesso à **Rede Local**. Se o aplicativo não assinado ainda não conseguir se conectar após você permitir o acesso, consulte [macOS local sync workarounds](QUICKSTART.pt-BR.md#macos-local-sync-workarounds) para opções de VPN, Terminal e exceções de host único que não exigem a assinatura do aplicativo.

## Features

- Entrar em Cursor e atualizar o uso sob demanda, ou automaticamente a cada 1, 2, 4, 6 ou 12 horas
- O Início do ciclo de faturamento e a Próxima renovação vêm do Cursor. Anterior e Próximo abrem ciclos armazenados anteriormente
- Cartões de resumo para as datas do ciclo, a previsão de cada modelo e a leitura mais recente em relação ao ritmo esperado
- Intervalos do Gráfico **1D**, **2D**, **5D**, **1S**, **2S** e **1M**, com arrastar para ampliar e leitura do Cursor. Intervalos menores que **1M** deixam algumas horas após o horário atual para que as linhas parem antes da borda direita
- Fecha para a bandeja de notificações. Inicialização ao fazer login opcional. Uma segunda inicialização abre a janela que já está em execução
- Tema claro, escuro ou do sistema, e uma escolha de idioma extraída do `locales/ui-languages.json` incorporado ao aplicativo. O menu identifica o inglês como **English (US)** e também oferece **English (UK)**, que mantém as strings em inglês e usa formatos de data e hora do Reino Unido. A primeira inicialização, e qualquer inicialização posterior sem idioma salvo, escolhe a localidade compatível mais próxima do sistema operacional. English (US) e English (UK) são as opções quando esse manifesto não pode ser lido. A janela lembra seu tamanho, posição e estado maximizado
- Exportar uso como CSV, e fazer backup ou restaurar configurações e amostras
- Verificar o GitHub Releases na inicialização, ou em **Configurações** → **Sobre**, e instalar uma build empacotada mais recente
- **Opcional.** [Servidor de sincronização CursorPace](https://github.com/wsj-br/CursorPace-SyncServer) mantém as instalações do CursorPace em uma rede local sincronizadas. Ele compartilha amostras de uso e limites do ciclo de faturamento, para que um Mac, um PC Windows e uma máquina Linux no mesmo ambiente de desenvolvimento mostrem o mesmo gráfico. Instale e execute o servidor a partir desse Repositório.

## Compilar a partir do código-fonte

No Windows (PowerShell) ou Linux/macOS (bash):

```bash
dotnet restore
dotnet build
dotnet test ./Tests/CursorPace.Tests.csproj
dotnet run --project ./CursorPace.csproj
```

Ou use os scripts do mantenedor: `.\scripts\dev.ps1` / `./scripts/dev.sh`. Esses scripts mostram a janela por padrão; use `.\scripts\dev.ps1 -NoShow` ou `./scripts/dev.sh --no-show` para usar a visibilidade de inicialização normal do aplicativo.

Publicação independente (mantenha `PublishSingleFile=false`):

```bash
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r linux-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=false
```

O login no Linux requer o WebKitGTK 4.1 instalado na máquina que executa o binário publicado.
Uma atualização de uso em segundo plano no Linux usa um host WebView transparente de 1x1 para que não
pisque a janela de login; macOS e Windows mantêm esse host no tamanho de login fora da tela.

O projeto carrega uma pequena compilação de compatibilidade do Avalonia.Controls.WebView 12.1.0 sob
`vendor/` para a correção da ABI do macOS `CGRect`/`CGSize`. Nenhum runtime WebView separado para macOS é
necessário.

Empacotamento de lançamento:

```powershell
.\scripts\build.ps1          # Windows: Inno Setup installer
```

```bash
./scripts/build.sh             # Linux: AppImage and .deb; macOS: DMG
```

Apenas publicar (Ignorar empacotamento): adicione `--skip-installer` / `-SkipInstaller`.

O fluxo de trabalho completo do colaborador está em [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md).

## Documentação

| Documento | Público |
| --- | --- |
| [QUICKSTART.md](QUICKSTART.pt-BR.md) | Instalação, login, uso diário, solução de problemas |
| [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md) | Compilar, testar, executar, empacotar, contribuir |
| [dev/CHANGELOG.md](../dev/CHANGELOG.md) | Alterações visíveis ao usuário |

## Isenção de responsabilidade

[Cursor](https://cursor.com/home) é um produto da Anysphere, Inc. CursorPace é um projeto independente e não está associado ou endossado pelo Cursor ou pela Anysphere.

## Licença

Copyright 2026 Waldemar Scudeller Jr.

Este software está licenciado sob a Licença MIT. Consulte o arquivo [LICENSE](../LICENSE) para obter detalhes.

As traduções desta página são produzidas automaticamente. Prefira esta página em inglês caso uma tradução discorde do aplicativo.

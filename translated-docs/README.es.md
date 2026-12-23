# CursorPace

**Leer en otros idiomas:**

<small id="lang-list">[English](../README.md) · [Português (Brasil)](./README.pt-BR.md) · [Deutsch](./README.de.md) · [Español](./README.es.md) · [Français](./README.fr.md) · [हिन्दी](./README.hi.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md) · [简体中文](./README.zh-Hans.md) · [繁體中文](./README.zh-Hant.md)</small>

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="400">
</p>

Aplicación de escritorio para Windows, Linux y macOS que rastrea la cuota de modelos de Cursor a lo largo de un ciclo de facturación. Iniciar sesión con su Cuenta Cursor para obtener el uso automáticamente. El Gráfico muestra dos porcentajes independientes: **Modelos de Cursor** y **Otros modelos**.

La línea discontinua de **Uso esperado** es un ritmo lineal desde el 0 % en el inicio del ciclo hasta el 100 % en la próxima renovación. Cursor y Otros modelos siguen tus muestras. Una estimación independiente proyecta el consumo diario y el agotamiento según tu ritmo promedio hasta ahora, suavizado hacia el ritmo esperado para que un día muy activo o una semana tranquila no lo distorsionen. [QUICKSTART.md](QUICKSTART.es.md) cubre el gráfico, la bandeja y la configuración.

El inicio de sesión utiliza un WebView nativo integrado (WebView2 en Windows, WKWebView en macOS, WebKitGTK en Linux) y su sesión del panel de control de Cursor. No existe una API oficial para planes personales ni una clave de API para equipos.

## Requisitos

- Windows 10 o 11 x64, Linux x64 o ARM64, o macOS (Intel o Apple Silicon)
- Para una instalación de la versión para Windows: la carga útil de la aplicación es autónoma. **Iniciar sesión** también necesita el [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703) (ya incluido en la mayoría de los equipos con Windows 11; el instalador ofrece la página de descarga si falta)
- Linux: WebKitGTK 4.1 (`libwebkit2gtk-4.1-0`; WPE puede funcionar según la compilación de Avalonia WebView). Es posible que los iconos de la bandeja de GNOME necesiten la extensión AppIndicator. La aplicación usa Inter incluido y omite las fuentes del `.woff` del sistema, por lo que una fuente WOFF predeterminada no puede bloquearse ni hacer que falle el inicio.
- macOS: WKWebView (integrado). Las versiones no están firmadas; Gatekeeper puede requerir **Open Anyway** en **System Settings → Privacy & Security**
- Para compilar desde el código fuente: [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Instalación

1. Descargue la compilación para su plataforma desde la página de Releases de este Repositorio:
   - **Windows**: `CursorPace-*-win-x64-setup.exe`
   - **Linux**: `CursorPace-*-linux-x64.AppImage` o `*-linux-x64.deb` (x86_64), o los archivos `linux-arm64` correspondientes (ARM64)
   - **macOS**: `CursorPace-*-osx-arm64.dmg` (Apple Silicon) o `*-osx-x64.dmg` (Intel)
2. **Windows**: ejecute el instalador. Si SmartScreen advierte que la aplicación no está firmada, elija **More info** y, a continuación, **Run anyway**. Si falta WebView2 Runtime, abra la página de descarga que ofrece el instalador.
3. **Linux**: haga que el AppImage sea ejecutable (`chmod +x`) y luego ejecútelo. El primer inicio puede tardar un momento mientras se extrae el paquete. En Debian o Ubuntu, `sudo apt install ./CursorPace-*.deb` instala el paquete y descarga las dependencias de GTK/WebKit.
4. **macOS**: abra el DMG, arrastre `CursorPace.app` a Applications y luego ábralo. Si Gatekeeper bloquea la aplicación no firmada, haga clic derecho en **Abrir** una vez y luego elija **Open Anyway** en **Configuración del Sistema → Privacidad y seguridad**.
5. Iniciar sesión en Cursor. En Linux, el lanzador del menú de escritorio abre la ventana directamente. Si inicia el ejecutable y se abre en la bandeja de notificaciones, abra la ventana desde el icono de la bandeja o inícielo con `--show`.

Las instalaciones empaquetadas consultan la página de Releases de este repositorio al inicio. Si existe una versión más reciente, se abre una ventana con las opciones **Actualizar** u **Omitir**. Al elegir **Omitir**, se volverá a preguntar la próxima vez que se inicie la aplicación. **Actualizar** descarga el paquete correspondiente, verifica su suma de comprobación SHA-256, lo instala y se reinicia. En **Configuración** → **Acerca de** → **Buscar actualizaciones** se ejecuta la misma comprobación. Una actualización de `.deb` en Linux solicita permisos de administrador. Una compilación no empaquetada (por ejemplo, `dotnet run`) puede informar de una nueva versión y abrir la página de Releases, pero no se reemplaza a sí misma. Las compilaciones anteriores a la primera versión que incluye esta comprobación aún requieren una actualización manual. Los paquetes de Windows y macOS no firmados pueden seguir mostrando SmartScreen o Gatekeeper.

Consulte [QUICKSTART.md](QUICKSTART.es.md) para la configuración inicial, el inicio de sesión en la Cuenta Cursor, el gráfico de uso, el comportamiento de la bandeja y la resolución de problemas.

En macOS 15 o versiones posteriores, conectarse a un Servidor de sincronización en su red local puede solicitar acceso a la **Red local**. Si la aplicación sin firmar aún no puede conectarse después de permitirlo, consulte [macOS local sync workarounds](QUICKSTART.es.md#macos-local-sync-workarounds) para ver opciones de VPN, Terminal y excepciones de host único que no requieren firmar la aplicación.

## Características

- Iniciar sesión en Cursor y actualizar el uso bajo demanda, o automáticamente cada 1, 2, 4, 6 o 12 horas
- El Inicio del ciclo de facturación y la Próxima renovación provienen de Cursor. Anterior y Siguiente abren ciclos almacenados anteriormente
- Tarjetas de resumen para las fechas del ciclo, el pronóstico de cada modelo y la lectura más reciente frente al ritmo esperado
- Rangos de Gráfico **1D**, **2D**, **5D**, **1S**, **2S** y **1M**, con arrastrar para ampliar y lectura del Cursor. Los rangos inferiores a **1M** dejan unas pocas horas después de la hora actual para que las líneas se detengan antes del borde derecho
- Se cierra en la bandeja de notificaciones. Inicio al iniciar sesión opcional. Un segundo inicio abre la ventana que ya se está ejecutando
- Tema claro, oscuro o del sistema, y una elección de idioma tomada del `locales/ui-languages.json` embebido en la aplicación. El menú etiqueta el inglés como **English (US)** y también ofrece **English (UK)**, que mantiene las cadenas en inglés y utiliza los formatos de fecha y hora del Reino Unido. El primer inicio, y cualquier inicio posterior sin idioma guardado, elige la configuración regional compatible más cercana del sistema operativo. English (US) y English (UK) son las opciones cuando no se puede leer ese manifiesto. La ventana recuerda su tamaño, posición y estado maximizado
- Exportar uso como CSV, y realizar una copia de seguridad o restaurar la configuración y las muestras
- Comprobar las versiones de GitHub al inicio, o desde **Configuración** → **Acerca de**, e instalar una compilación empaquetada más reciente
- **Opcional.** [Servidor de sincronización CursorPace](https://github.com/wsj-br/CursorPace-SyncServer) mantiene sincronizadas las instalaciones de CursorPace en una red local. Comparte muestras de uso y límites del ciclo de facturación, de modo que un Mac, un PC con Windows y una máquina Linux en el mismo entorno de desarrollo muestren el mismo gráfico. Instale y ejecute el servidor desde ese Repositorio.

## Compilar desde el código fuente

En Windows (PowerShell) o Linux/macOS (bash):

```bash
dotnet restore
dotnet build
dotnet test ./Tests/CursorPace.Tests.csproj
dotnet run --project ./CursorPace.csproj
```

O utilice los scripts de mantenimiento: `.\scripts\dev.ps1` / `./scripts/dev.sh`. Estos scripts muestran la ventana de forma predeterminada; utilice `.\scripts\dev.ps1 -NoShow` o `./scripts/dev.sh --no-show` para usar la visibilidad de inicio normal de la aplicación.

Publicación autónoma (mantener `PublishSingleFile=false`):

```bash
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r linux-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=false
```

El inicio de sesión en Linux requiere WebKitGTK 4.1 instalado en la máquina que ejecuta el binario publicado.
Una actualización de uso en segundo plano en Linux utiliza un host WebView transparente de 1x1 para que no
parpadee la ventana de inicio de sesión; macOS y Windows mantienen ese host al tamaño de inicio fuera de la pantalla.

El proyecto incluye una pequeña compilación de compatibilidad de Avalonia.Controls.WebView 12.1.0 bajo
`vendor/` para la corrección de la ABI de macOS `CGRect`/`CGSize`. No se requiere un tiempo de ejecución de WebView de macOS independiente.

Empaquetado de la versión:

```powershell
.\scripts\build.ps1          # Windows: Inno Setup installer
```

```bash
./scripts/build.sh             # Linux: AppImage and .deb; macOS: DMG
```

Solo publicar (Omitir empaquetado): añadir `--skip-installer` / `-SkipInstaller`.

El flujo de trabajo completo para colaboradores se encuentra en [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md).

## Documentación

| Documento | Audiencia |
| --- | --- |
| [QUICKSTART.md](QUICKSTART.es.md) | Instalación, inicio de sesión, uso diario, solución de problemas |
| [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md) | Compilar, probar, ejecutar, empaquetar, contribuir |
| [dev/CHANGELOG.md](../dev/CHANGELOG.md) | Cambios visibles para el usuario |

## Aviso legal

[Cursor](https://cursor.com/home) es un producto de Anysphere, Inc. CursorPace es un proyecto independiente y no está asociado con ni respaldado por Cursor o Anysphere.

## Licencia

Copyright 2026 Waldemar Scudeller Jr.

Este software está bajo la Licencia MIT. Consulte el archivo [LICENSE](../LICENSE) para obtener más detalles.

Las traducciones de esta página se producen automáticamente. Prefiera esta página en inglés cuando una traducción no coincida con la aplicación.

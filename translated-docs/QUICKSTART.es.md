# Inicio rápido

**Leer en otros idiomas:**

<small id="lang-list">[English](../QUICKSTART.md) · [Português (Brasil)](./QUICKSTART.pt-BR.md) · [Deutsch](./QUICKSTART.de.md) · [Español](./QUICKSTART.es.md) · [Français](./QUICKSTART.fr.md) · [हिन्दी](./QUICKSTART.hi.md) · [日本語](./QUICKSTART.ja.md) · [한국어](./QUICKSTART.ko.md) · [简体中文](./QUICKSTART.zh-Hans.md) · [繁體中文](./QUICKSTART.zh-Hant.md)</small>

Guía de usuario final para CursorPace. Para compilar desde el código fuente, consulte [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md).

## Instalación

Descargue una compilación desde la página de lanzamientos (Releases) de este repositorio.

**Windows.** Ejecute `CursorPace-*-win-x64-setup.exe`. Si SmartScreen advierte que la aplicación no está firmada, elija **Más información** y, a continuación, **Ejecutar de todas formas**. **Iniciar sesión** requiere el [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703). El instalador ofrece la página de descarga cuando falta este componente.

**Linux.** Para la mayoría de las distribuciones, `chmod +x CursorPace-*-linux-x64.AppImage` (o el archivo `linux-arm64`) y ejecútelo. En Debian o Ubuntu, `sudo apt install ./CursorPace-*-linux-x64.deb` (o `linux-arm64`) descarga GTK y WebKit. El inicio de sesión de Google puede estar bloqueado en WebKit; utilice GitHub, correo electrónico o inicie sesión en Windows.

**macOS.** Abra `CursorPace-*-osx-arm64.dmg` (Apple Silicon) o `*-osx-x64.dmg` (Intel) y arrastre `CursorPace.app` a Aplicaciones. Si Gatekeeper bloquea la aplicación no firmada, haga clic derecho y elija **Abrir** una vez, luego elija **Abrir de todas formas** en **Configuración del Sistema → Privacidad y seguridad**.

Tras una instalación empaquetada, CursorPace busca lanzamientos en GitHub al iniciar. Si hay una versión más reciente disponible, la ventana se abre incluso si la aplicación se inició en la bandeja, y puede elegir **Actualizar** u **Omitir**. **Omitir** no recuerda la elección; el próximo inicio volverá a preguntar. **Actualizar** descarga el paquete para esta instalación, verifica el archivo SHA-256 publicado, lo instala y se reinicia. Use **Configuración** → **Acerca de** → **Buscar actualizaciones** para comprobarlo inmediatamente. Si ya tiene la última versión, la aplicación lo indicará. Una actualización de paquete Debian solicita permisos de administrador. Una compilación sin empaquetar abre la página de lanzamientos en lugar de instalar. El primer lanzamiento que incluye esta comprobación no puede actualizar una instalación anterior por sí mismo; instale ese lanzamiento manualmente una vez.

## Primer uso

**Iniciar en la bandeja de notificaciones** está activado de forma predeterminada, por lo que el primer inicio puede mostrar solo el icono de la bandeja. Abra la ventana desde ese icono o inicie con `--show`. En Linux, el lanzador del menú de escritorio abre la ventana directamente.

1. Seleccione **Iniciar sesión**.
2. Finalice el inicio de sesión con Google, GitHub o mediante autenticación de dos factores en la ventana integrada. Esta se cerrará cuando Cursor acepte la sesión. Si ya ve su cuenta, seleccione **Continuar**.
3. El ciclo de facturación y el uso aparecen en el Gráfico.

Puede iniciar sesión más tarde desde **Configuración** → **Cuenta Cursor**. Después de una actualización exitosa, ese encabezado dirá **Cuenta de Cursor (conectada)**. **Actualizar** en la barra de título, o **Actualizar ahora** en Configuración, realiza la obtención inmediatamente.

**Cerrar sesión** borra la sesión de Cursor. En Windows y macOS, un inicio de sesión guardado de Google o GitHub puede permanecer, por lo que el siguiente inicio de sesión puede omitir esa contraseña. En Linux, **Cerrar sesión** borra todo el perfil del navegador. Las muestras de uso permanecen en el disco.

Con **Actualizar uso automáticamente** activado, las actualizaciones se realizan en una marca de 1, 2, 4, 6 o 12 horas desde la medianoche local. Al iniciar, una actualización solo se ejecuta después de que la última sea de al menos 20 minutos y se haya perdido un intervalo programado o ya haya transcurrido el intervalo completo.

## Ventana principal

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="600">
</p>

Tres tarjetas se sitúan sobre el gráfico:

- **Inicio del ciclo** y **Próxima renovación**. En el ciclo activo, el tiempo restante aparece junto a la fecha de renovación.
- Un pronóstico para cada modelo. Dentro del ciclo, este es el tiempo de agotamiento. Cuando la lectura está por encima de la línea discontinua de uso esperado, una línea más pequeña debajo indica cuándo esa línea alcanzará la lectura si el uso se detiene. Sin una estimación de agotamiento, una lectura por encima de la línea muestra ese tiempo de recuperación en su lugar. Si está sobre la línea o por debajo de ella, es el porcentaje proyectado en la renovación. En el ciclo activo, una fecha incluye la espera; la línea de recuperación se ajusta dentro de la tarjeta cuando la ventana es estrecha.
- **Última medición**: la muestra más reciente de este ciclo, con el % de Cursor, % de Otros, % de Uso esperado y qué tan lejos está cada serie de ese ritmo.

Anterior y Siguiente en el encabezado del mes permiten moverse a través de los ciclos almacenados. Bajo ese encabezado, `Cursor dd-MMM HH:mm` es la actualización más reciente. Un punto rojo significa que la sesión de la cuenta está cerrada o que la actualización falló. Haga clic en él para abrir **Cuenta Cursor**. Cuando se configura un servidor de sincronización, **Servidor de sincronización** y su última hora de éxito aparecen allí también. Un punto rojo significa que el último intento falló. Haga clic en él para abrir **Servidor de sincronización**.

| Rango | Lo que muestra |
| --- | --- |
| **1D** / **2D** | Las últimas 24 o 48 horas |
| **5D** | Los últimos cinco días |
| **1S** | Los últimos siete días |
| **2S** | Los últimos 14 días |
| **1M** | El ciclo completo mostrado, una muestra por día local |

En el ciclo en vivo, un rango corto muestra el historial hasta la hora actual, y luego mantiene tiempo adicional en la escala para que las líneas se detengan antes del borde derecho: 2 horas en **1D**, 4 horas en **2D**, 5 horas en **5D**, 6 horas en **1S** y 12 horas en **2S**. Ese tiempo adicional se detiene en la renovación. En un ciclo anterior, el rango termina en la renovación de dicho ciclo. El inicio permanece en el Inicio del ciclo cuando la ventana comenzaría antes de lo contrario.

Arrastre sobre el gráfico para hacer zoom. El clic derecho regresa a **1M**. Elegir un botón de rango, incluido el que ya está seleccionado, mantiene el zoom y muestra ese rango. **Cada muestra hasta** (**2D**, **4D**, **7D** o **14D**, predeterminado **14D**) establece hasta qué punto el Gráfico traza cada muestra y etiqueta la hora local. Los rangos más largos mantienen la última muestra de cada día y etiquetan el día del mes. El eje vertical se ajusta a los valores en pantalla, hasta un 120%.

Mueva el puntero para leer Cursor, Otros modelos y Uso esperado en ese momento. Después de la última muestra, Cursor y Other muestran la estimación, marcada como `estimated`. Durante un zoom, la lectura también muestra cada valor al inicio del zoom y el cambio desde ese punto.

| Control | Acción |
| --- | --- |
| **Actualizar** | Obtener el uso de Cursor ahora. Oculto en la página de Configuración |
| **Configuración** | Abrir Configuración en esta ventana |
| **Atrás** | Regresar al Gráfico |
| **Minimizar** / **Maximizar** | Controles de ventana estándar. La aplicación permanece en la bandeja |
| Cerrar | Ocultar la ventana. La aplicación permanece en la bandeja |

La ventana recuerda su tamaño, posición y estado maximizado. Las etiquetas informativas se pueden seleccionar y copiar.

## Esperado y estimado

- **Uso esperado** en el Gráfico es la línea discontinua desde el 0% en el Inicio del ciclo hasta el 100% en la Próxima renovación. El puntero utiliza esta línea.
- **Cursor** y **Otros modelos** son las muestras medidas.
- **Esperado** en un CSV de ciclo sigue a cada muestra, luego distribuye la cuota restante hasta el 100% en la renovación.
- **Estimado** es la proyección de puntos redondos desde la última muestra hacia la renovación. Después de la última muestra, el puntero utiliza esta línea. Su tasa diaria es su ritmo promedio desde el Inicio del ciclo combinado con siete días al ritmo esperado, de modo que un pico al principio del ciclo o una semana tranquila no alteren el pronóstico. El tiempo de finalización y el porcentaje proyectado en la renovación utilizan la misma tasa.

Los modelos de Cursor y Otros modelos permanecen independientes.

## Configuración

La Configuración reemplaza al Gráfico. **Atrás**, o el encabezado **Configuración**, regresa a él. La última pestaña se abrirá de nuevo la próxima vez, incluso después de un reinicio.

**Servidor de sincronización** es opcional. [Servidor de sincronización CursorPace](https://github.com/wsj-br/CursorPace-SyncServer) comparte muestras de uso y límites del ciclo de facturación entre máquinas en una red local, de modo que una Mac, una PC con Windows y una máquina Linux en el mismo entorno de desarrollo muestren el mismo Gráfico. Instale y ejecute el servidor desde ese Repositorio. El tema, el Idioma, la ubicación de la ventana y las opciones de Inicio permanecen en cada computadora.

| Pestaña | Lo que puede configurar |
| --- | --- |
| Inicio y pantalla | **Iniciar al iniciar sesión**, **Iniciar en la bandeja de notificaciones**, tema (Sistema, Claro u Oscuro), **Idioma** (las configuraciones regionales en el `locales/ui-languages.json` integrado, con inglés etiquetado como **English (US)** y **English (UK)** añadido para formatos de fecha y hora del Reino Unido; el primer inicio utiliza la configuración regional del sistema operativo; English (US) y English (UK) cuando no se puede leer ese manifiesto), y **Cada muestra hasta** |
| Cuenta Cursor | **Iniciar sesión** (oculto mientras está Conectado), **Actualizar ahora**, **Cerrar sesión** y actualización automática cada 1, 2, 4, 6 o 12 horas |
| Servidor de sincronización | **Sincronizar con el servidor**, URL del servidor, Token de API, Nombre del equipo (el nombre de host de forma predeterminada) y **Sincronizar ahora**. El enlace abre el repositorio del servidor de sincronización |
| Exportar y copia de seguridad | **Exportar ciclo a CSV** para el ciclo en pantalla, **Exportar uso** para cada muestra almacenada mientras se ha iniciado sesión, y **Copia de seguridad** / **Restaurar** de la configuración y las muestras como un archivo zip. **Abrir carpeta** abre el destino |
| Acerca de | Versión, fecha y hora de compilación UTC, copyright, Licencia MIT, el Repositorio de GitHub y **Buscar actualizaciones** |

La Copia de seguridad y Restaurar mantienen el inicio de sesión de Cursor en este equipo.

## Bandeja

Haga clic en el icono, o elija **Abrir**, para mostrar la ventana. **Salir** cierra la aplicación. La información sobre herramientas muestra el porcentaje de hoy y, una vez que haya suficientes Datos, el porcentaje proyectado en la renovación.

En macOS, un clic abre el menú de la bandeja y el icono del Dock se oculta mientras la ventana está oculta o minimizada. Muestre la ventana desde la bandeja, con `--show`, o iniciando la aplicación de nuevo.

Si falta el icono, abra el desbordamiento de notificaciones. En GNOME, puede ser necesaria la extensión AppIndicator.

Un segundo inicio muestra la ventana que ya se está ejecutando. Un segundo inicio de `--background` la deja oculta. `--show` fuerza la apertura de la ventana. **Iniciar al iniciar sesión** sigue a **Iniciar en la bandeja de notificaciones**.

## Datos

```text
Windows: %LocalAppData%\CursorPace\
Linux:   ~/.local/share/CursorPace/
macOS:   ~/Library/Application Support/CursorPace/
```

`settings.json` contiene las preferencias, la ubicación de las ventanas y los límites de ciclo. `usage-samples.json` contiene las muestras. El inicio de sesión de Cursor se encuentra en `WebView2` en Windows, `WebView` en Linux y macOS, o `WebView-AppImage` al ejecutar un AppImage de Linux. Un archivo que no se puede analizar se copia en `*.corrupt.json` y se reemplaza por uno en blanco. Un archivo bloqueado o ilegible se deja tal cual.

Elimine la carpeta para empezar de nuevo. En Windows, desinstalar la aplicación la elimina. En Linux y macOS, elimínela usted mismo.

## Renovación

Una solicitud que informa un nuevo inicio del ciclo archiva el ciclo anterior y conserva sus muestras. Anterior y Siguiente abren esos ciclos. La aplicación también se actualiza cuando la fecha local alcanza la fecha de renovación almacenada. La ventana puede permanecer oculta. El proceso debe estar en ejecución para esa comprobación y para las actualizaciones automáticas.

## Desinstalar

Sal de través del menú de la bandeja del sistema. En Windows, desinstala **CursorPace** desde **Aplicaciones instaladas**. En Linux y macOS, elimina la aplicación y, para empezar desde cero, elimina también la carpeta de datos indicada arriba.

## Solución de problemas

**La aplicación no se inicia.** Finalice cualquier proceso de `CursorPace` e iníciela de nuevo. En Windows, consulte el Visor de eventos. En Linux, pruebe `journalctl --user -xe`. En macOS, consulte Console.app. Si Linux se queda al 100% de CPU, o `crash.log` dice `Could not create glyphTypeface`, instale una versión posterior a la 0.3.0. Si **Iniciar al iniciar sesión** sigue apuntando a un AppImage eliminado, ejecute el nuevo AppImage una vez.

**El inicio de sesión falla o aparece "The specified module could not be found".** En Windows, instale [WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703) (Evergreen x64). En Linux, instale `libwebkit2gtk-4.1-0`. Si Google bloquea el navegador integrado, utilice GitHub o el correo electrónico. Elija **Continuar** cuando su Cuenta Cursor ya aparezca en pantalla.

**El uso no se actualiza.** Confirme la **Cuenta de Cursor (conectada)** y las actualizaciones automáticas, o elija **Actualizar**. Compruebe la fecha, la hora y la zona horaria del sistema. Después de alcanzar un límite de velocidad de Cursor, la aplicación espera al siguiente intervalo.

**Un servidor de sincronización local no está accesible en macOS.** Consulte [macOS local sync workarounds](#macos-local-sync-workarounds).

**Falta el icono de la bandeja o de la barra de tareas.** Abra el desbordamiento de notificaciones. En Linux, reinicie la aplicación para que pueda escribir `~/.local/share/applications/CursorPace.desktop`. Si el icono de la barra de tareas sigue siendo un engranaje genérico, cierre la sesión una vez o, en X11, presione Alt+F2, escriba `r` y presione Intro.

**El botón Abrir de AppManager no hace nada (Linux).** Las versiones anteriores podían eliminar el lanzador que registró AppManager. Actualice CursorPace a través de AppManager para que pueda registrar el lanzador actual.

**La configuración no se guarda o el porcentaje de hoy parece incorrecto.** Confirme que puede escribir en la carpeta de Datos. Si `settings.corrupt.json` existe, elimínelo junto con `settings.json` para restablecer. Luego, compruebe el reloj y elija **Actualizar**.

**Iniciar al iniciar sesión no hace nada.** Confirme que la configuración está activada. Windows almacena `CursorPace` en la clave Run del usuario actual y añade `--background` cuando el inicio en la bandeja está activado. Una aplicación de macOS firmada aparece en **Abrir al iniciar sesión**. Una compilación sin firmar utiliza `~/Library/LaunchAgents/com.cursorpace.app.plist` e inicia el `.app` con `/usr/bin/open`. Linux utiliza `~/.config/autostart/cursor-pace.desktop`. Una entrada de AppImage debe apuntar al archivo `.AppImage`. Desactive y active la configuración, o inicie la nueva AppImage una vez, para sobrescribirla.

**Dos iconos en la bandeja o sesión cerrada tras reiniciar Linux.** Salga desde la bandeja e inicie la aplicación una vez. En Linux, inicie sesión de nuevo en una compilación actual para que la sesión se almacene en `cookies.sqlite`.

### macOS local sync workarounds

En macOS 15 o posterior, permita a CursorPace cuando solicite acceso a **Red local**. Compruebe la configuración en **Configuración del Sistema → Privacidad y seguridad → Red local**. El `Info.plist` de la aplicación explica por qué se solicita el acceso, pero no otorga acceso ni reemplaza una identidad de firma. Si la aplicación sin firmar sigue sin poder acceder a su Servidor de sincronización LAN, pruebe una de estas opciones:

1. **Utilice la dirección VPN del servidor (recomendado).** Si ambos dispositivos utilizan una VPN como Tailscale, introduzca la dirección VPN del servidor y el puerto existente en **Configuración → Servidor de sincronización**. Mantenga el mismo Token de API y elija **Sincronizar ahora**. Esto no cambia la configuración de privacidad de macOS.
2. **Intente iniciar directamente desde Terminal.** Cierre completamente CursorPace desde su menú de bandeja y, a continuación, ejecute el ejecutable a continuación desde Terminal.app en lugar de utilizar `open -a`. Intente sincronizar con la URL de LAN. Apple documenta una excepción de Red local para herramientas de línea de comandos iniciadas desde Terminal y sus procesos secundarios; esto no es una concesión persistente para Finder o inicios de elementos de sesión.

   ```bash
   /Applications/CursorPace.app/Contents/MacOS/CursorPace
   ```

3. **Permita solo la IP de LAN del servidor en todo el sistema.** En macOS 15.5 o posterior, Apple documenta una excepción de dirección para cada tipo de interfaz. Si necesita que la URL de LAN funcione desde Finder o al iniciar sesión, reemplace `192.0.2.10` con la dirección IPv4 de su servidor, mantenga `/32` para limitar la excepción a ese host y reinicie su Mac después de ejecutar el comando. Para Wi-Fi, utilice `AllowedWiFiLocalNetworkAddresses` en su lugar.

   ```bash
   sudo defaults write com.apple.network.local-network \
     AllowedEthernetLocalNetworkAddresses -array-add "192.0.2.10/32"
   ```

Esta excepción permite que **cada aplicación** en el Mac acceda a esa IP en **cualquier puerto** a través del tipo de interfaz seleccionado. Utilice la opción VPN si desea dejar sin cambios las protecciones de LAN por aplicación.

Consulte [Apple's Local Network Privacy technote](https://developer.apple.com/documentation/technotes/tn3179-understanding-local-network-privacy#macOS-considerations) para obtener más detalles.

Las traducciones de esta página se producen automáticamente. Prefiera esta página en inglés cuando una traducción no coincida con la aplicación.

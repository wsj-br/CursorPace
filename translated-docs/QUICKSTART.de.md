# Schnellstart

**In anderen Sprachen lesen:**

<small id="lang-list">[English](../QUICKSTART.md) · [Português (Brasil)](./QUICKSTART.pt-BR.md) · [Deutsch](./QUICKSTART.de.md) · [Español](./QUICKSTART.es.md) · [Français](./QUICKSTART.fr.md) · [हिन्दी](./QUICKSTART.hi.md) · [日本語](./QUICKSTART.ja.md) · [한국어](./QUICKSTART.ko.md) · [简体中文](./QUICKSTART.zh-Hans.md) · [繁體中文](./QUICKSTART.zh-Hant.md)</small>

Benutzerhandbuch für CursorPace. Informationen zum Erstellen aus dem Quellcode finden Sie unter [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md).

## Installieren

Laden Sie einen Build von der Releases-Seite dieses Repositorys herunter.

**Windows.** Führen Sie `CursorPace-*-win-x64-setup.exe` aus. Wenn SmartScreen warnt, dass die App nicht signiert ist, wählen Sie **Weitere Informationen** und dann **Trotzdem ausführen**. Für **Anmelden** wird die [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703) benötigt. Das Installationsprogramm bietet die Download-Seite an, falls diese fehlt.

**Linux.** Für die meisten Distributionen `chmod +x CursorPace-*-linux-x64.AppImage` (oder die Datei `linux-arm64`) und führen Sie sie aus. Unter Debian oder Ubuntu lädt `sudo apt install ./CursorPace-*-linux-x64.deb` (oder `linux-arm64`) GTK und WebKit nach. Die Google-Anmeldung ist in WebKit möglicherweise blockiert; verwenden Sie GitHub, E-Mail oder melden Sie sich unter Windows an.

**macOS.** Öffnen Sie `CursorPace-*-osx-arm64.dmg` (Apple Silicon) oder `*-osx-x64.dmg` (Intel) und ziehen Sie `CursorPace.app` in den Programme-Ordner. Wenn Gatekeeper die nicht signierte App blockiert, klicken Sie einmal mit der rechten Maustaste auf **Öffnen** und wählen Sie dann **Trotzdem öffnen** in **Systemeinstellungen → Datenschutz & Sicherheit**.

Nach einer paketbasierten Installation prüft CursorPace beim Start die GitHub-Releases. Wenn eine neuere Version verfügbar ist, öffnet sich das Fenster, selbst wenn die App im Tray gestartet wurde, und Sie können **Aktualisieren** oder **Überspringen** wählen. **Überspringen** merkt sich diese Entscheidung nicht; beim nächsten Start wird erneut gefragt. **Aktualisieren** lädt das Paket für diese Installation herunter, prüft die veröffentlichte SHA-256-Datei, installiert es und startet neu. Verwenden Sie **Einstellungen** → **Über** → **Auf Updates prüfen**, um sofort eine Prüfung durchzuführen. Wenn Sie bereits die neueste Version verwenden, teilt Ihnen die App dies mit. Ein Upgrade eines Debian-Pakets erfordert Administratorrechte. Ein nicht paketierter Build öffnet stattdessen die Releases-Seite, anstatt die Installation durchzuführen. Das erste Release, das diese Prüfung enthält, kann eine ältere Installation nicht selbstständig aktualisieren; installieren Sie dieses Release einmal manuell.

## Erster Start

**Im Infobereich starten** ist standardmäßig aktiviert, daher zeigt der erste Start möglicherweise nur das Symbol im Infobereich an. Öffnen Sie das Fenster über dieses Symbol oder starten Sie es mit `--show`. Unter Linux öffnet der Desktop-Menüstarter das Fenster direkt.

1. Wählen Sie **Anmelden**.
2. Schließen Sie die Anmeldung über Google, GitHub oder die Zwei-Faktor-Authentifizierung im eingebetteten Fenster ab. Es schließt sich, sobald Cursor die Sitzung akzeptiert. Wenn Sie Ihr Konto bereits sehen, wählen Sie **Weiter**.
3. Der Abrechnungszeitraum und die Nutzung werden im Diagramm angezeigt.

Sie können sich später über **Einstellungen** → **Cursor-Konto** anmelden. Nach einer erfolgreichen Aktualisierung lautet diese Überschrift **Cursor-Konto (verbunden)**. **Aktualisieren** in der Titelleiste oder **Jetzt aktualisieren** in den Einstellungen führt sofort eine Aktualisierung durch.

**Abmelden** löscht die Cursor-Sitzung. Unter Windows und macOS kann eine gespeicherte Google- oder GitHub-Anmeldung bestehen bleiben, sodass bei der nächsten Anmeldung das Passwort möglicherweise übersprungen wird. Unter Linux löscht **Abmelden** das gesamte Browserprofil. Nutzungsproben bleiben auf der Festplatte.

Wenn **Nutzung automatisch aktualisieren** aktiviert ist, erfolgen Aktualisierungen im 1-, 2-, 4-, 6- oder 12-Stunden-Takt ab lokaler Mitternacht. Beim Start erfolgt eine Aktualisierung nur, wenn die letzte erfolgreiche Aktualisierung mindestens 20 Minuten zurückliegt und ein geplanter Zeitpunkt verpasst wurde oder das volle Intervall bereits abgelaufen ist.

## Hauptfenster

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="600">
</p>

Drei Karten befinden sich über dem Diagramm:

- **Zyklusstart** und **Nächste Verlängerung**. Im aktuellen Zyklus steht die verbleibende Zeit neben dem Verlängerungsdatum.
- Eine Prognose für jedes Modell. Innerhalb des Zyklus ist dies die Restlaufzeit. Wenn der Messwert über der gestrichelten Linie für die erwartete Nutzung liegt, gibt eine kleinere Linie darunter an, wann diese Linie den Messwert erreicht, falls die Nutzung gestoppt wird. Ohne Schätzung der Restlaufzeit zeigt ein Messwert über der Linie stattdessen diese Zeit bis zum Einholen an. Auf oder unter der Linie ist es der prognostizierten Prozentsatz bei der Verlängerung. Im aktuellen Zyklus enthält ein Datum die Wartezeit; die Linie für das Einholen wird innerhalb der Karte umgebrochen, wenn das Fenster schmal ist.
- **Letzte Messung**: die neueste Probe in diesem Zyklus, mit Cursor %, Other %, Erwartete Nutzung % und wie weit jede Serie von diesem Tempo entfernt ist.

Über die Schaltflächen „Zurück“ und „Weiter“ in der Monatsüberschrift können Sie durch die gespeicherten Zyklen navigieren. Unter dieser Überschrift zeigt `Cursor dd-MMM HH:mm` die letzte Aktualisierung an. Ein roter Punkt bedeutet, dass das Konto abgemeldet ist oder die Aktualisierung fehlgeschlagen ist. Klicken Sie darauf, um das **Cursor-Konto** zu öffnen. Wenn ein Synchronisierungsserver konfiguriert ist, werden dort auch **Synchronisierungsserver** und der Zeitpunkt der letzten erfolgreichen Synchronisierung angezeigt. Ein roter Punkt bedeutet, dass der letzte Versuch fehlgeschlagen ist. Klicken Sie darauf, um den **Synchronisierungsserver** zu öffnen.

| Bereich | Anzeige |
| --- | --- |
| **1T** / **2D** | Die letzten 24 oder 48 Stunden |
| **5T** | Die letzten fünf Tage |
| **1W** | Die letzten sieben Tage |
| **2W** | Die letzten 14 Tage |
| **1M** | Der gesamte angezeigte Zyklus, ein Messwert pro lokalem Tag |

Im aktuellen Zyklus zeigt ein kurzer Bereich den Verlauf bis zum aktuellen Zeitpunkt an und hält dann zusätzliche Zeit auf der Skala bereit, sodass die Linien vor dem rechten Rand enden: 2 Stunden bei **1T**, 4 Stunden bei **2D**, 5 Stunden bei **5T**, 6 Stunden bei **1W** und 12 Stunden bei **2W**. Diese zusätzliche Zeit endet bei der Verlängerung. In einem früheren Zyklus endet der Bereich bei der Verlängerung dieses Zyklus. Der Startpunkt bleibt beim Zyklusstart, wenn das Fenster andernfalls früher beginnen würde.

Ziehen Sie den Mauszeiger über das Diagramm, um zu zoomen. Ein Rechtsklick kehrt zu **1M** zurück. Die Auswahl einer Bereichsschaltfläche, einschließlich der bereits ausgewählten, beendet den Zoom und zeigt diesen Bereich an. **Jeder Messwert bis** (**2D**, **4T**, **7T** oder **14T**, Standard **14T**) legt fest, bis zu welchem Punkt das Diagramm jeden Messwert darstellt und die lokale Zeit beschriftet. Längere Bereiche behalten den letzten Messwert jedes Tages bei und beschriften den Tag des Monats. Die vertikale Achse passt sich den Werten auf dem Bildschirm bis zu 120 % an.

Bewegen Sie den Zeiger, um Cursor, Andere Modelle und Erwartete Nutzung zu diesem Zeitpunkt abzulesen. Nach dem letzten Messwert zeigen Cursor und Andere die Schätzung an, markiert mit `estimated`. Während eines Zooms zeigt die Anzeige auch jeden Wert am Zoom-Startpunkt sowie die Veränderung ab diesem Punkt an.

| Steuerung | Aktion |
| --- | --- |
| **Aktualisieren** | Cursor-Nutzung jetzt abrufen. Auf der Seite Einstellungen ausgeblendet |
| **Einstellungen** | Einstellungen in diesem Fenster öffnen |
| **Zurück** | Zum Diagramm zurückkehren |
| **Minimieren** / **Maximieren** | Standard-Fenstersteuerungen. Die App bleibt im Infobereich |
| Schließen | Fenster ausblenden. Die App bleibt im Infobereich |

Das Fenster merkt sich Größe, Position und maximierten Zustand. Informationstexte können ausgewählt und kopiert werden.

## Erwartet und geschätzt

- **Erwartete Nutzung** im Diagramm ist die gestrichelte Linie von 0 % beim Zyklusstart bis 100 % bei der Nächsten Verlängerung. Beim Hovern wird diese Linie verwendet.
- **Cursor** und **Andere Modelle** sind die gemessenen Messwerte.
- **Erwartet** in einer Zyklus-CSV folgt jedem Messwert und verteilt dann das verbleibende Kontingent bis 100 % bei der Verlängerung.
- **Geschätzt** ist die rund gepunktete Projektion vom letzten Messwert bis zur Verlängerung. Nach dem letzten Messwert verwendet das Hovern diese Linie. Die tägliche Rate entspricht Ihrer durchschnittlichen Geschwindigkeit seit Zyklusstart, gemischt mit sieben Tagen bei der erwarteten Geschwindigkeit, sodass ein Anstieg zu Beginn des Zyklus oder eine ruhige Woche die Prognose nicht verfälschen. Die Laufzeit und der projizierte Prozentsatz bei der Verlängerung verwenden dieselbe Rate.

Cursor-Modelle und Andere Modelle bleiben unabhängig.

## Einstellungen

Die Einstellungen ersetzen das Diagramm. **Zurück** oder die Überschrift **Einstellungen** kehrt zum Diagramm zurück. Der zuletzt geöffnete Tab wird beim nächsten Mal wieder geöffnet, auch nach einem Neustart.

**Synchronisierungsserver** ist optional. [CursorPace Sync-Server](https://github.com/wsj-br/CursorPace-SyncServer) teilt Nutzungsmesswerte und Abrechnungszyklusgrenzen über Maschinen in einem lokalen Netzwerk, sodass ein Mac, ein Windows-PC und eine Linux-Maschine in derselben Entwicklungsumgebung dasselbe Diagramm anzeigen. Installieren und starten Sie den Server aus diesem Repository. Design, Sprache, Fensterplatzierung und Startoptionen bleiben auf jedem Computer erhalten.

| Tab | Einstellmöglichkeiten |
| --- | --- |
| Start & Anzeige | **Beim Anmelden starten**, **Im Infobereich starten**, Design (System, Hell oder Dunkel), **Sprache** (die Gebietsschemas im eingebetteten `locales/ui-languages.json`, wobei Englisch als **English (US)** bezeichnet wird und **English (UK)** für Datums- und Uhrzeitformate im britischen Format hinzugefügt wurde; beim ersten Start wird das Gebietsschema des Betriebssystems verwendet; English (US) und English (UK), wenn dieses Manifest nicht gelesen werden kann) sowie **Jeder Messwert bis** |
| Cursor-Konto | **Anmelden** (ausgeblendet, wenn Verbunden), **Jetzt aktualisieren**, **Abmelden** und automatische Aktualisierung nach 1, 2, 4, 6 oder 12 Stunden |
| Synchronisierungsserver | **Mit Server synchronisieren**, Server-URL, API-Token, Computername (standardmäßig der Hostname) und **Jetzt neu synchronisieren**. Der Link öffnet das Repository des Synchronisierungsservers |
| Export & Backup | **Zyklus als CSV exportieren** für den aktuell angezeigten Zyklus, **Nutzungsdaten exportieren** für alle gespeicherten Stichproben während der Anmeldung sowie **Backup** / **Wiederherstellen** von Einstellungen und Stichproben als eine ZIP-Datei. **Ordner öffnen** öffnet das Zielverzeichnis |
| Info | Version, UTC-Build-Datum und -Uhrzeit, Copyright, MIT-Lizenz, das GitHub-Repository und **Auf Updates prüfen** |

Backup und Wiederherstellen belassen die Cursor-Anmeldung auf diesem Computer.

## Infobereich

Klicken Sie auf das Symbol oder wählen Sie **Öffnen**, um das Fenster anzuzeigen. **Beenden** schließt die Anwendung. Der Tooltip zeigt den heutigen Prozentsatz an und, sobald genügend Daten vorhanden sind, den prognostizierten Prozentsatz bei der Verlängerung.

Unter macOS öffnet ein Klick das Infobereich-Menü und das Dock-Symbol wird ausgeblendet, während das Fenster ausgeblendet oder minimiert ist. Zeigen Sie das Fenster über den Infobereich, mit `--show` oder durch erneutes Starten der App an.

Wenn das Symbol fehlt, öffnen Sie den Infobereich-Überlauf. Unter GNOME ist möglicherweise die AppIndicator-Erweiterung erforderlich.

Ein zweiter Start zeigt das bereits laufende Fenster. Ein zweiter `--background`-Start lässt es ausgeblendet. `--show` erzwingt das Öffnen des Fensters. **Beim Anmelden starten** folgt **Im Infobereich starten**.

## Daten

```text
Windows: %LocalAppData%\CursorPace\
Linux:   ~/.local/share/CursorPace/
macOS:   ~/Library/Application Support/CursorPace/
```

`settings.json` enthält Einstellungen, Fensterplatzierung und Zyklusgrenzen. `usage-samples.json` enthält die Messwerte. Die Cursor-Anmeldung befindet sich unter `WebView2` unter Windows, `WebView` unter Linux und macOS oder `WebView-AppImage` beim Ausführen eines Linux-AppImage. Eine Datei, die nicht geparst werden kann, wird nach `*.corrupt.json` kopiert und durch eine leere ersetzt. Eine gesperrte oder nicht lesbare Datei bleibt unverändert.

Löschen Sie den Ordner, um neu zu beginnen. Unter Windows wird er durch die Deinstallation der App entfernt. Unter Linux und macOS löschen Sie ihn selbst.

## Erneuerung

Ein Abruf, der einen neuen Zyklusstart meldet, archiviert den vorherigen Zyklus und behält dessen Stichproben bei. Vorheriger Zyklus und Nächster öffnen diese Zyklen. Die App außerdem
aktualisiert sich, wenn das lokale Datum das gespeicherte Erneuerungsdatum erreicht. Das Fenster kann ausgeblendet bleiben. Der Prozess muss für diese Überprüfung sowie für automatische Updates ausgeführt werden.

## Deinstallation

Beenden Sie das Programm über das Infobereich-Menü. Deinstallieren Sie unter Windows **CursorPace** über **Installierte Apps**. Löschen Sie unter Linux und macOS die App und für einen sauberen Neustart den oben genannten Datenordner.

## Fehlerbehebung

**Die App startet nicht.** Beenden Sie jeden `CursorPace`-Prozess und starten Sie erneut. Überprüfen Sie unter Windows die Ereignisanzeige. Versuchen Sie unter Linux `journalctl --user -xe`. Überprüfen Sie unter macOS die Console.app. Wenn Linux bei 100 % CPU hängt oder `crash.log` `Could not create glyphTypeface` anzeigt, installieren Sie eine Version neuer als 0.3.0. Wenn **Beim Anmelden starten** noch auf ein gelöschtes AppImage verweist, führen Sie das neue AppImage einmal aus.

**Anmeldung schlägt fehl oder „Das angegebene Modul wurde nicht gefunden“.** Installieren Sie unter Windows die [WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703) (Evergreen x64). Installieren Sie unter Linux `libwebkit2gtk-4.1-0`. Wenn Google den eingebetteten Browser blockiert, verwenden Sie GitHub oder E-Mail. Wählen Sie **Weiter**, wenn Ihr Cursor-Konto bereits auf dem Bildschirm angezeigt wird.

**Nutzung wird nicht aktualisiert.** Bestätigen Sie das **Cursor-Konto (verbunden)** und die automatischen Updates oder wählen Sie **Aktualisieren**. Überprüfen Sie das Systemdatum, die Uhrzeit und die Zeitzone. Nach Erreichen eines Cursor-Ratenlimits wartet die App auf das nächste Intervall.

**Ein lokaler Synchronisierungsserver ist unter macOS nicht erreichbar.** Siehe [macOS local sync workarounds](#macos-local-sync-workarounds).

**Das Symbol im Infobereich oder in der Taskleiste fehlt.** Öffnen Sie den Benachrichtigungsbereich. Starten Sie die App unter Linux neu, damit sie `~/.local/share/applications/CursorPace.desktop` schreiben kann. Wenn das Taskleistensymbol immer noch ein allgemeines Zahnrad ist, melden Sie sich einmal ab oder drücken Sie unter X11 Alt+F2, geben Sie `r` ein und drücken Sie die Eingabetaste.

**Die Schaltfläche Öffnen des AppManagers bewirkt nichts (Linux).** Ältere Versionen könnten den Launcher löschen, den der AppManager registriert hat. Aktualisieren Sie CursorPace über den AppManager, damit dieser den aktuellen Launcher registrieren kann.

**Einstellungen werden nicht gespeichert oder der heutige Prozentsatz sieht falsch aus.** Bestätigen Sie, dass Sie in den Datenordner schreiben können. Wenn `settings.corrupt.json` existiert, löschen Sie es und `settings.json`, um es zurückzusetzen. Überprüfen Sie dann die Uhrzeit und wählen Sie **Aktualisieren**.

**Beim Anmelden starten bewirkt nichts.** Bestätigen Sie, dass die Einstellung aktiviert ist. Windows speichert `CursorPace` im Run-Schlüssel des aktuellen Benutzers und fügt `--background` hinzu, wenn der Start im Infobereich aktiviert ist. Eine signierte macOS-App erscheint unter **Anmeldeobjekte**. Ein unsignierter Build verwendet `~/Library/LaunchAgents/com.cursorpace.app.plist` und startet `.app` mit `/usr/bin/open`. Linux verwendet `~/.config/autostart/cursor-pace.desktop`. Ein AppImage-Eintrag muss auf die `.AppImage`-Datei verweisen. Schalten Sie die Einstellung aus und wieder ein oder starten Sie das neue AppImage einmal, um sie neu zu schreiben.

**Zwei Symbole im Infobereich oder Abmeldung nach einem Linux-Neustart.** Beenden Sie die App über den Infobereich und starten Sie sie einmal neu. Melden Sie sich unter Linux bei einem aktuellen Build erneut an, damit die Sitzung in `cookies.sqlite` gespeichert wird.

### macOS local sync workarounds

Erlauben Sie unter macOS 15 oder höher den Zugriff auf das **Lokale Netzwerk**, wenn CursorPace danach fragt. Überprüfen Sie die Einstellung unter **Systemeinstellungen → Datenschutz & Sicherheit → Lokales Netzwerk**. Die `Info.plist` der App erklärt, warum der Zugriff angefordert wird, aber sie gewährt keinen Zugriff und ersetzt keine Signaturidentität. Wenn die unsignierte App Ihren LAN-Synchronisierungsserver immer noch nicht erreichen kann, versuchen Sie eine dieser Optionen:

1. **Verwenden Sie die VPN-Adresse des Servers (empfohlen).** Wenn beide Geräte ein VPN wie Tailscale verwenden, geben Sie die VPN-Adresse und den vorhandenen Port des Servers unter **Einstellungen → Synchronisierungsserver** ein. Behalten Sie das gleiche API-Token bei und wählen Sie **Jetzt neu synchronisieren**. Dies ändert nichts an den macOS-Datenschutzeinstellungen.
2. **Versuchen Sie, die App direkt über das Terminal zu starten.** Beenden Sie CursorPace vollständig über das Menü im Infobereich und führen Sie dann die unten stehende ausführbare Datei über Terminal.app aus, anstatt `open -a` zu verwenden. Versuchen Sie die Synchronisierung mit der LAN-URL. Apple dokumentiert eine Ausnahme für das lokale Netzwerk für Befehlszeilentools, die über das Terminal gestartet werden, sowie deren untergeordnete Prozesse; dies ist keine dauerhafte Berechtigung für Finder- oder Anmeldeobjekt-Starts.

   ```bash
   /Applications/CursorPace.app/Contents/MacOS/CursorPace
   ```

3. **Erlauben Sie systemweit nur die LAN-IP des Servers.** Unter macOS 15.5 oder höher dokumentiert Apple eine Adressausnahme für jeden Schnittstellentyp. Wenn die LAN-URL über den Finder oder bei der Anmeldung funktionieren soll, ersetzen Sie `192.0.2.10` durch die IPv4-Adresse Ihres Servers, behalten Sie `/32` bei, um die Ausnahme auf diesen Host zu beschränken, und starten Sie Ihren Mac nach Ausführung des Befehls neu. Verwenden Sie für WLAN stattdessen `AllowedWiFiLocalNetworkAddresses`.

   ```bash
   sudo defaults write com.apple.network.local-network \
     AllowedEthernetLocalNetworkAddresses -array-add "192.0.2.10/32"
   ```

Diese Ausnahme erlaubt **jeder App** auf dem Mac, diese IP über **jeden Port** auf dem ausgewählten Schnittstellentyp zu erreichen. Verwenden Sie die VPN-Option, wenn Sie die LAN-Schutzmaßnahmen pro App unverändert lassen möchten.

Weitere Informationen finden Sie unter [Apple's Local Network Privacy technote](https://developer.apple.com/documentation/technotes/tn3179-understanding-local-network-privacy#macOS-considerations).

Übersetzungen dieser Seite werden automatisch erstellt. Bevorzugen Sie diese englische Seite, wenn eine Übersetzung nicht mit der App übereinstimmt.

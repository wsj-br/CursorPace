# Démarrage rapide

**Lire dans d'autres langues :**

<small id="lang-list">[English](../QUICKSTART.md) · [Português (Brasil)](./QUICKSTART.pt-BR.md) · [Deutsch](./QUICKSTART.de.md) · [Español](./QUICKSTART.es.md) · [Français](./QUICKSTART.fr.md) · [हिन्दी](./QUICKSTART.hi.md) · [日本語](./QUICKSTART.ja.md) · [한국어](./QUICKSTART.ko.md) · [简体中文](./QUICKSTART.zh-Hans.md) · [繁體中文](./QUICKSTART.zh-Hant.md)</small>

Guide de l'utilisateur final pour CursorPace. Pour compiler à partir du code source, consultez [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md).

## Installation

Téléchargez une version depuis la page Releases de ce dépôt.

**Windows.** Exécutez `CursorPace-*-win-x64-setup.exe`. Si SmartScreen avertit que l'application n'est pas signée, choisissez **Plus d'informations**, puis **Exécuter quand même**. La **Connexion** nécessite le [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703). Le programme d'installation propose la page de téléchargement s'il est manquant.

**Linux.** Pour la plupart des distributions, `chmod +x CursorPace-*-linux-x64.AppImage` (ou le fichier `linux-arm64`) et exécutez-le. Sur Debian ou Ubuntu, `sudo apt install ./CursorPace-*-linux-x64.deb` (ou `linux-arm64`) récupère GTK et WebKit. La connexion Google peut être bloquée dans WebKit ; utilisez GitHub, l'e-mail ou connectez-vous sur Windows.

**macOS.** Ouvrir `CursorPace-*-osx-arm64.dmg` (Apple Silicon) ou `*-osx-x64.dmg` (Intel) et faites glisser `CursorPace.app` vers Applications. Si Gatekeeper bloque l'application non signée, faites un clic droit sur **Ouvrir** une fois, puis choisissez **Ouvrir quand même** dans **Paramètres Système → Confidentialité et sécurité**.

Après une installation via un package, CursorPace vérifie les versions sur GitHub Releases au démarrage. Si une version plus récente est disponible, la fenêtre s'ouvre même si l'application a démarré dans la zone de notification, et vous pouvez choisir **Mettre à niveau** ou **Ignorer**. **Ignorer** ne mémorise pas le choix ; la question est posée à nouveau au prochain démarrage. **Mettre à niveau** télécharge le package pour cette installation, vérifie le fichier SHA-256 publié, l'installe et redémarre. Utilisez **Paramètres** → **À propos** → **Rechercher des mises à jour** pour vérifier immédiatement. Si vous disposez déjà de la dernière version, l'application vous en informe. Une mise à niveau via un package Debian demande l'autorisation de l'administrateur. Un build non packagé ouvre la page des Releases au lieu de l'installation. La première version incluant cette vérification ne peut pas mettre à jour seule une installation plus ancienne ; installez cette version une fois manuellement.

## Première exécution

**Démarrer dans la zone de notification** est activé par défaut, donc le premier lancement peut n'afficher que l'icône de la zone de notification. Ouvrez la fenêtre à partir de cette icône, ou lancez-la avec `--show`. Sur Linux, le lanceur du menu du bureau ouvre directement la fenêtre.

1. Choisissez **Connexion**.
2. Terminez la connexion via Google, GitHub ou l'authentification à deux facteurs dans la fenêtre intégrée. Celle-ci se ferme lorsque Cursor accepte la session. Si vous voyez déjà votre compte, choisissez **Continuer**.
3. Le cycle de facturation et l'utilisation apparaissent sur le graphique.

Vous pouvez vous connecter plus tard depuis **Paramètres** → **Compte Cursor**. Après une mise à jour réussie, cet en-tête indique **Compte Cursor (connecté)**. **Actualiser** dans la barre de titre, ou **Actualiser maintenant** dans les Paramètres, récupère les données immédiatement.

La **Déconnexion** efface la session Cursor. Sur Windows et macOS, une connexion Google ou GitHub enregistrée peut subsister, donc la prochaine connexion peut ignorer ce mot de passe. Sur Linux, la **Déconnexion** efface tout le profil du navigateur. Les échantillons d'utilisation restent sur le disque.

Avec **Mettre à jour l'utilisation automatiquement** activé, les actualisations se produisent à 1, 2, 4, 6 ou 12 heures à partir de minuit heure locale. Au lancement, une actualisation ne s'exécute que si la dernière réussite date d'au moins 20 minutes et qu'un créneau prévu a été manqué ou que l'intervalle complet s'est déjà écoulé.

## Fenêtre principale

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="600">
</p>

Trois cartes se trouvent au-dessus du Graphique :

- **Début du cycle** et **Prochain renouvellement**. Pour le cycle en cours, le temps restant s'affiche à côté de la date de renouvellement.
- Une prévision pour chaque modèle. À l'intérieur du cycle, il s'agit du temps d'épuisement. Lorsque la lecture est au-dessus de la ligne pointillée d'utilisation prévue, une ligne plus petite en dessous indique quand cette ligne rattrape la lecture si l'utilisation s'arrête. En l'absence d'estimation d'épuisement, une lecture au-dessus de la ligne affiche ce temps de rattrapage à la place. Sur la ligne ou en dessous, il s'agit du pourcentage projeté au renouvellement. Pour le cycle en cours, une date inclut l'attente ; la ligne de rattrapage s'adapte à l'intérieur de la carte lorsque la fenêtre est étroite.
- **Dernière mesure** : l'échantillon le plus récent de ce cycle, avec le %, l'Autre %, l'Utilisation prévue %, et la distance de chaque série par rapport à ce rythme.

Les options Précédent et Suivant sur l'en-tête du mois permettent de naviguer entre les cycles enregistrés. Sous cet en-tête, `Cursor dd-MMM HH:mm` correspond à la dernière actualisation. Un point rouge indique que le compte est déconnecté ou que l'actualisation a échoué. Cliquez dessus pour ouvrir **Compte Cursor**. Lorsqu'un serveur de synchronisation est configuré, **Serveur de synchronisation** et l'heure de sa dernière réussite s'affichent également à cet endroit. Un point rouge signifie que la dernière tentative a échoué. Cliquez dessus pour ouvrir **Serveur de synchronisation**.

| Plage | Ce qu'elle affiche |
| --- | --- |
| **1J** / **2D** | Les dernières 24 ou 48 heures |
| **5J** | Les cinq derniers jours |
| **1S** | Les sept derniers jours |
| **2S** | Les 14 derniers jours |
| **1M** | Le cycle complet affiché, un échantillon par jour local |

Sur le cycle en direct, une courte période affiche l'historique jusqu'à l'heure actuelle, puis conserve du temps supplémentaire sur l'échelle afin que les lignes s'arrêtent avant le bord droit : 2 heures sur **1J**, 4 heures sur **2D**, 5 heures sur **5J**, 6 heures sur **1S** et 12 heures sur **2S**. Ce temps supplémentaire s'arrête au renouvellement. Sur un cycle précédent, la période se termine au renouvellement de ce cycle. Le début reste fixé au Début du cycle lorsque la fenêtre commencerait autrement plus tôt.

Faites glisser le curseur sur le graphique pour zoomer. Un clic droit permet de revenir à **1M**. Le choix d'un bouton de plage, y compris celui déjà sélectionné, conserve le zoom et affiche cette plage. **Chaque échantillon jusqu'à** (**2D**, **4 j**, **7 j** ou **14 j**, par défaut **14 j**) définit la distance à laquelle le graphique trace chaque échantillon et indique l'heure locale. Les plages plus longues conservent le dernier échantillon de chaque jour et indiquent le jour du mois. L'axe vertical s'ajuste aux valeurs à l'écran, jusqu'à 120 %.

Déplacez le pointeur pour lire Cursor, Autres modèles et Utilisation prévue à ce moment-là. Après le dernier échantillon, Cursor et Autres affichent l'estimation, marquée `estimated`. Pendant un zoom, la lecture indique également chaque valeur au début du zoom ainsi que le changement depuis ce point.

| Contrôle | Action |
| --- | --- |
| **Actualiser** | Récupérer l'utilisation de Cursor maintenant. Masqué sur la page Paramètres |
| **Paramètres** | Ouvrir les Paramètres dans cette fenêtre |
| **Retour** | Revenir au graphique |
| **Réduire** / **Agrandir** | Contrôles de fenêtre standard. L'application reste dans la barre d'état système |
| Fermer | Masquer la fenêtre. L'application reste dans la barre d'état système |

La fenêtre mémorise sa taille, sa position et son état agrandi. Les étiquettes d'information peuvent être sélectionnées et copiées.

## Utilisation prévue et estimée

- L'**Utilisation prévue** sur le graphique est la ligne pointillée allant de 0 % au début du cycle à 100 % au prochain renouvellement. Le survol utilise cette ligne.
- **Cursor** et **Autres modèles** sont les échantillons mesurés.
- La valeur **Expected** dans un CSV de cycle suit chaque échantillon, puis espace le quota restant jusqu'à 100 % au renouvellement.
- La valeur **Estimated** est la projection en pointillés ronds allant du dernier échantillon vers le renouvellement. Après le dernier échantillon, le survol utilise cette ligne. Son taux quotidien est la moyenne de votre rythme depuis le début du cycle mélangée à sept jours au rythme prévu, de sorte qu'une accélération en début de cycle ou une semaine calme n'influence pas brusquement les prévisions. Le délai d'épuisement et le pourcentage projeté au renouvellement utilisent le même taux.

Les modèles Cursor et les Autres modèles restent indépendants.

## Paramètres

Les paramètres remplacent le graphique. **Retour**, ou le titre **Paramètres**, permet d’y revenir. L’onglet ouvert en dernier se rouvre au prochain lancement, y compris après un redémarrage.

Le **Serveur de synchronisation** est optionnel. Le [Serveur de synchronisation CursorPace](https://github.com/wsj-br/CursorPace-SyncServer) partage les exemples d'utilisation et les limites du cycle de facturation entre les machines d'un réseau local, afin qu'un Mac, un PC Windows et une machine Linux dans le même environnement de développement affichent le même graphique. Installez et lancez le serveur à partir de ce dépôt. Le thème, la langue, le placement des fenêtres et les options de démarrage restent propres à chaque ordinateur.

| Onglet | Ce que vous pouvez définir |
| --- | --- |
| Démarrage et affichage | **Lancer à la connexion**, **Démarrer dans la zone de notification**, thème (Système, Clair ou Sombre), **Langue** (les paramètres régionaux dans le `locales/ui-languages.json` intégré, avec l'anglais étiqueté **English (US)** et **English (UK)** ajouté pour les formats de date et d'heure britanniques ; le premier lancement utilise les paramètres régionaux du système d'exploitation ; English (US) et English (UK) lorsque ce manifeste ne peut pas être lu), et **Chaque échantillon jusqu'à** |
| Compte Cursor | **Connexion** (masqué lorsque Connecté), **Actualiser maintenant**, **Déconnexion**, et actualisation automatique toutes les 1, 2, 4, 6 ou 12 heures |
| Serveur de synchronisation | **Synchroniser avec le serveur**, URL du serveur, Jeton API, Nom de la machine (le nom d'hôte par défaut) et **Synchroniser maintenant**. Le lien ouvre le Dépôt GitHub du serveur de synchronisation |
| Exporter et sauvegarder | **Exporter le cycle en CSV** pour le cycle à l'écran, **Exporter l'utilisation** pour chaque échantillon stocké pendant la connexion, et **Sauvegarder** / **Restaurer** les paramètres et les échantillons sous forme de fichier zip unique. **Ouvrir le dossier** ouvre la destination |
| À propos | Version, date et heure de compilation UTC, copyright, Licence MIT, le Dépôt GitHub et **Rechercher des mises à jour** |

La sauvegarde et la restauration conservent la connexion Cursor sur cette machine.

## Zone de notification

Cliquez sur l'icône, ou choisissez **Ouvrir**, pour afficher la fenêtre. **Quitter** ferme l'application. L'info-bulle affiche le pourcentage d'aujourd'hui et, une fois qu'il y a suffisamment de données, le pourcentage projeté au renouvellement.

Sur macOS, un clic ouvre le menu de la zone de notification, et l'icône du Dock est masquée lorsque la fenêtre est masquée ou réduite. Affichez la fenêtre depuis la zone de notification, avec `--show`, ou en relançant l'application.

Si l'icône est manquante, ouvrez la zone de débordement des notifications. Sur GNOME, l'extension AppIndicator peut être requise.

Un second lancement affiche la fenêtre déjà en cours d'exécution. Un second lancement `--background` la laisse masquée. `--show` force l'ouverture de la fenêtre. **Lancer à la connexion** suit **Démarrer dans la zone de notification**.

## Données

```text
Windows: %LocalAppData%\CursorPace\
Linux:   ~/.local/share/CursorPace/
macOS:   ~/Library/Application Support/CursorPace/
```

`settings.json` contient les préférences, le placement de la fenêtre et les limites de cycle. `usage-samples.json` contient les échantillons. La connexion Cursor se trouve dans `WebView2` sur Windows, `WebView` sur Linux et macOS, ou `WebView-AppImage` lors de l'exécution d'une AppImage Linux. Un fichier qui ne peut pas être analysé est copié dans `*.corrupt.json` et remplacé par un fichier vide. Un fichier verrouillé ou illisible est laissé tel quel.

Supprimez le dossier pour recommencer à zéro. Sur Windows, la désinstallation de l'application le supprime. Sur Linux et macOS, supprimez-le vous-même.

## Renouvellement

Une récupération qui signale un nouveau Début du cycle archive le Cycle précédent et conserve ses échantillons. Précédent et Suivant ouvrent ces cycles. L'application s'actualise également lorsque la date locale atteint le renouvellement stocké. La fenêtre peut rester masquée. Le processus doit être en cours d'exécution pour cette vérification et pour les mises à jour automatiques.

## Désinstallation

Quittez depuis le menu de la zone de notification. Sur Windows, désinstallez **CursorPace** depuis **Applications installées**. Sur Linux et macOS, supprimez l'application et, pour un démarrage propre, le dossier de données ci-dessus.

## Dépannage

**L'application ne démarre pas.** Terminez tout processus `CursorPace` et relancez. Sur Windows, vérifiez l'Observateur d'événements. Sur Linux, essayez `journalctl --user -xe`. Sur macOS, vérifiez Console.app. Si Linux reste à 100 % de CPU, ou si `crash.log` indique `Could not create glyphTypeface`, installez une version plus récente que 0.3.0. Si **Lancer à la connexion** pointe toujours vers une AppImage supprimée, exécutez la nouvelle AppImage une fois.

**La Connexion échoue, ou « Le module spécifié est introuvable ».** Sous Windows, installez le [WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703) (Evergreen x64). Sous Linux, installez `libwebkit2gtk-4.1-0`. Si Google bloque le navigateur intégré, utilisez GitHub ou l'e-mail. Choisissez **Continuer** lorsque votre Compte Cursor est déjà à l'écran.

**L'utilisation ne se met pas à jour.** Confirmez le **Compte Cursor (connecté)** et les mises à jour automatiques, ou choisissez **Actualiser**. Vérifiez la date, l'heure et le fuseau horaire du système. Après une limite de débit Cursor, l'application attend le prochain intervalle.

**Un Serveur de synchronisation local est inaccessible sur macOS.** Consultez les [solutions de contournement pour la synchronisation locale sur macOS](#macos-local-sync-workarounds).

**L'icône de la barre d'état ou de la barre des tâches est manquante.** Ouvrez la zone de débordement des notifications. Sous Linux, redémarrez l'application afin qu'elle puisse écrire `~/.local/share/applications/CursorPace.desktop`. Si l'icône de la barre des tâches reste un engrenage générique, déconnectez-vous une fois, ou sous X11, appuyez sur Alt+F2, tapez `r` et appuyez sur Entrée.

**Le bouton Ouvrir d'AppManager ne fait rien (Linux).** Les anciennes versions pouvaient supprimer le lanceur enregistré par AppManager. Mettez à jour CursorPace via AppManager afin qu'il puisse enregistrer le lanceur actuel.

**Les Paramètres ne sont pas enregistrés, ou le pourcentage d'aujourd'hui semble incorrect.** Confirmez que vous pouvez écrire dans le dossier des Données. Si `settings.corrupt.json` existe, supprimez-le ainsi que `settings.json` pour réinitialiser. Vérifiez ensuite l'horloge et choisissez **Actualiser**.

**Lancer à la connexion ne fait rien.** Confirmez que le paramètre est activé. Windows stocke `CursorPace` dans la clé Run de l'utilisateur actuel, et ajoute `--background` lorsque le démarrage en barre d'état est activé. Une application macOS signée apparaît sous **Ouvrir à la connexion**. Une version non signée utilise `~/Library/LaunchAgents/com.cursorpace.app.plist` et démarre le `.app` avec `/usr/bin/open`. Linux utilise `~/.config/autostart/cursor-pace.desktop`. Une entrée AppImage doit pointer vers le fichier `.AppImage`. Désactivez et réactivez le paramètre, ou lancez la nouvelle AppImage une fois pour la réécrire.

**Deux icônes de barre d'état, ou déconnecté après un redémarrage sous Linux.** Quittez depuis la barre d'état et démarrez l'application une fois. Sous Linux, reconnectez-vous sur une version actuelle afin que la session soit stockée dans `cookies.sqlite`.

### Solutions de contournement pour la synchronisation locale sur macOS

Sur macOS 15 ou version ultérieure, autorisez CursorPace lorsqu'il demande l'accès au **Réseau local**. Vérifiez le paramètre dans **Paramètres Système → Confidentialité et sécurité → Réseau local**. Le `Info.plist` de l'application explique pourquoi l'accès est demandé, mais cela n'accorde pas l'accès et ne remplace pas une identité de signature. Si l'application non signée ne parvient toujours pas à atteindre votre Serveur de synchronisation LAN, essayez l'une de ces options :

1. **Utilisez l'adresse VPN du serveur (recommandé).** Si les deux appareils utilisent un VPN tel que Tailscale, saisissez l'adresse VPN du serveur et le port existant dans **Paramètres → Serveur de synchronisation**. Conservez le même Jeton API et choisissez **Synchroniser maintenant**. Cela ne modifie pas les paramètres de confidentialité de macOS.
2. **Essayez de lancer directement depuis le Terminal.** Quittez complètement CursorPace depuis son menu de barre d'état, puis exécutez l'exécutable ci-dessous depuis Terminal.app plutôt que d'utiliser `open -a`. Essayez de synchroniser avec l'URL LAN. Apple documente une exception Réseau local pour les outils en ligne de commande lancés depuis le Terminal et leurs processus enfants ; il ne s'agit pas d'une autorisation persistante pour le Finder ou les lancements d'éléments de connexion.

   ```bash
   /Applications/CursorPace.app/Contents/MacOS/CursorPace
   ```

3. **Autorisez uniquement l'IP LAN du serveur à l'échelle du système.** Sur macOS 15.5 ou version ultérieure, Apple documente une exception d'adresse pour chaque type d'interface. Si vous avez besoin que l'URL LAN fonctionne depuis le Finder ou à la connexion, remplacez `192.0.2.10` par l'adresse IPv4 de votre serveur, conservez `/32` pour limiter l'exception à cet hôte, et redémarrez votre Mac après avoir exécuté la commande. Pour le Wi-Fi, utilisez `AllowedWiFiLocalNetworkAddresses` à la place.

   ```bash
   sudo defaults write com.apple.network.local-network \
     AllowedEthernetLocalNetworkAddresses -array-add "192.0.2.10/32"
   ```

Cette exception permet à **chaque application** sur le Mac d'atteindre cette IP sur **n'importe quel port** via le type d'interface sélectionné. Utilisez l'option VPN si vous souhaitez laisser les protections LAN par application inchangées.

Consultez la [note technique d'Apple sur la confidentialité du réseau local](https://developer.apple.com/documentation/technotes/tn3179-understanding-local-network-privacy#macOS-considerations) pour plus de détails.

Les traductions de cette page sont produites automatiquement. Préférez cette page en anglais si une traduction est en contradiction avec l'application.

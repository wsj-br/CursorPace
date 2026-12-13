# Démarrage rapide

**Lire dans d'autres langues :**

<small id="lang-list">[English](../QUICKSTART.md) · [Português (Brasil)](./QUICKSTART.pt-BR.md) · [Deutsch](./QUICKSTART.de.md) · [Español](./QUICKSTART.es.md) · [Français](./QUICKSTART.fr.md) · [हिन्दी](./QUICKSTART.hi.md) · [日本語](./QUICKSTART.ja.md) · [한국어](./QUICKSTART.ko.md) · [简体中文](./QUICKSTART.zh-Hans.md) · [繁體中文](./QUICKSTART.zh-Hant.md)</small>

Guide de l'utilisateur final pour CursorPace. Pour la compilation à partir des sources, voir [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md).

## Installer

Téléchargez une version depuis la page des versions de ce dépôt.

**Windows.** Exécutez `CursorPace-*-win-x64-setup.exe`. Si SmartScreen vous avertit que l'application n'est pas signée, choisissez **Plus d'informations**, puis **Exécuter quand même**. La fonction **Se connecter** nécessite le [runtime Microsoft Edge WebView2](https://go.microsoft.com/fwlink/p/?LinkId=2124703). L'installateur propose la page de téléchargement s'il est manquant.

**Linux.** Pour la plupart des distributions, `chmod +x CursorPace-*-linux-x64.AppImage` (ou le fichier `linux-arm64`) et exécutez-le. Sur Debian ou Ubuntu, `sudo apt install ./CursorPace-*-linux-x64.deb` (ou `linux-arm64`) installe GTK et WebKit. La connexion Google peut être bloquée dans WebKit ; utilisez GitHub, l'e-mail, ou connectez-vous sous Windows.

**macOS.** Ouvrez `CursorPace-*-osx-arm64.dmg` (Apple Silicon) ou `*-osx-x64.dmg` (Intel) et faites glisser `CursorPace.app` vers Applications. Si Gatekeeper bloque l'application non signée, faites un clic droit sur **Ouvrir** une fois, puis choisissez **Ouvrir quand même** dans **Réglages Système → Confidentialité et sécurité**.

## Première exécution

**Démarrer dans la zone de notification** est activée par défaut, donc le premier lancement peut n'afficher que l'icône de la zone de notification. Ouvrez la fenêtre à partir de cette icône, ou lancez avec `--show`. Sous Linux, le lanceur du menu du bureau ouvre directement la fenêtre.

1. Choisissez **Se connecter**.
2. Terminez la connexion Google, GitHub ou l'authentification à deux facteurs dans la fenêtre intégrée. Elle se ferme lorsque Cursor accepte la session. Si vous voyez déjà votre compte, choisissez **Continuer**.
3. Le cycle de facturation et l'utilisation apparaissent sur le graphique.

Vous pouvez vous connecter plus tard depuis **Paramètres** → **Compte Cursor**. Après une mise à jour réussie, ce titre devient **Compte Cursor (connecté)**. **Actualiser** dans la barre de titre, ou **Actualiser maintenant** dans les Paramètres, récupère les données immédiatement.

**Se déconnecter** efface la session Cursor. Sur Windows et macOS, une connexion Google ou GitHub enregistrée peut subsister, de sorte que la prochaine connexion peut ignorer ce mot de passe. Sur Linux, **Se déconnecter** efface tout le profil du navigateur. Les échantillons d'utilisation restent sur le disque.

Avec l'option **Mettre à jour l'utilisation automatiquement** activée, les actualisations se produisent à 1, 2, 4, 6 ou 12 heures à partir de minuit heure locale. Au lancement, une actualisation ne s'exécute que si la dernière réussite date d'au moins 20 minutes et qu'un créneau programmé a été manqué ou que l'intervalle complet s'est déjà écoulé.

## Fenêtre principale

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="600">
</p>

Trois cartes se trouvent au-dessus du graphique :

- **Début du cycle** et **Prochain renouvellement**. Sur le cycle en cours, le temps restant s'affiche à côté de la date de renouvellement.
- Une prévision pour chaque modèle. Dans le cycle, il s'agit du temps d'épuisement. Lorsque la lecture est au-dessus de la ligne prévue en pointillés, une ligne plus petite en dessous indique quand cette ligne rattrape la lecture si l'utilisation s'arrête. Sans estimation d'épuisement, une lecture au-dessus de la ligne indique plutôt ce temps de rattrapage. Sur ou sous la ligne, il s'agit du pourcentage projeté au renouvellement. Sur le cycle en cours, une date est accompagnée du temps d'attente.
- **Dernière mesure** : l'échantillon le plus récent de ce cycle, avec Cursor %, Autre %, Utilisation prévue %, et l'écart de chaque série par rapport à ce rythme.

Les boutons Précédent et Suivant sur l'en-tête du mois permettent de naviguer entre les cycles stockés. Sous cet en-tête, `Cursor dd-MMM HH:mm` est la dernière actualisation. Un point rouge signifie que le compte est déconnecté ou que l'actualisation a échoué. Cliquez dessus pour ouvrir **Compte Cursor**. Lorsqu'un serveur de synchronisation est configuré, **Serveur de synchronisation** et l'heure de sa dernière réussite apparaissent également. Un point rouge signifie que la dernière tentative a échoué. Cliquez dessus pour ouvrir **Serveur de synchronisation**.

| Plage | Ce qu'elle montre |
| --- | --- |
| **1J** / **2J** | Les dernières 24 ou 48 heures |
| **5J** | Les cinq derniers jours |
| **1S** | Les sept derniers jours |
| **2S** | Les 14 derniers jours |
| **1M** | L'intégralité du cycle affiché, un échantillon par jour local |

Sur le cycle en cours, un intervalle court affiche l'historique jusqu'à l'heure actuelle, puis ajoute du temps supplémentaire sur l'échelle afin que les lignes s'arrêtent avant le bord droit : 2 heures sur **1J**, 4 heures sur **2J**, 5 heures sur **5J**, 6 heures sur **1S**, et 12 heures sur **2S**. Ce temps supplémentaire s'arrête au renouvellement. Pour un cycle antérieur, la plage se termine au renouvellement de ce cycle. Le début reste fixé au début du cycle lorsque la fenêtre commencerait autrement plus tôt.

Faites glisser la souris sur le tracé pour zoomer. Un clic droit ramène à **1M**. Choisir un bouton de plage, y compris celui déjà sélectionné, quitte le zoom et affiche cette plage. **Chaque échantillon jusqu'à** (**2J**, **4J**, **7J** ou **14J**, par défaut **14J**) définit jusqu'où le graphique trace chaque échantillon et étiquette l'heure locale. Les plages plus longues conservent le dernier échantillon de chaque jour et étiquettent le jour du mois. L'axe vertical s'adapte aux valeurs à l'écran, jusqu'à 120 %.

Déplacez le pointeur pour lire Cursor, Autres modèles et Utilisation prévue à ce moment-là. Après le dernier échantillon, Cursor et Autres affichent l'estimation, marquée `estimated`. Pendant un zoom, la lecture affiche également chaque valeur au début du zoom et la modification à partir de là.

| Contrôle | Action |
| --- | --- |
| **Actualiser** | Récupérer l'utilisation de Cursor maintenant. Masqué sur la page Paramètres |
| **Paramètres** | Ouvrir les Paramètres dans cette fenêtre |
| **Retour** | Revenir au graphique |
| **Réduire** / **Agrandir** | Contrôles de fenêtre standard. L'application reste dans la zone de notification |
| Fermer | Masquer la fenêtre. L'application reste dans la zone de notification |

La fenêtre mémorise sa taille, sa position et son état agrandi. Les étiquettes d'information peuvent être sélectionnées et copiées.

## Prévu et estimé

- Sur le graphique, **Utilisation prévue** est la ligne pointillée de 0 % au début du cycle à 100 % au prochain renouvellement. Le survol utilise cette ligne.
- **Cursor** et **Autres modèles** sont les échantillons mesurés.
- Dans un CSV de cycle, **Prévu** suit chaque échantillon, puis répartit le quota restant pour atteindre 100 % au renouvellement.
- **Estimé** est la projection en pointillés ronds du dernier échantillon vers le renouvellement. Au-delà du dernier échantillon, le survol utilise cette ligne. Son taux quotidien est votre rythme moyen depuis le début du cycle, combiné à sept jours au rythme prévu, de sorte qu’un pic en début de cycle ou une semaine calme ne fait pas varier la prévision. Le délai d’épuisement et le pourcentage projeté au renouvellement utilisent le même taux.

Modèles Cursor et Autres modèles restent indépendants.

## Paramètres

Les Paramètres remplacent le graphique. **Retour**, ou l'en-tête **Paramètres**, y ramène. Le dernier onglet s'ouvre à nouveau la prochaine fois, y compris après un redémarrage.

Le **Serveur de synchronisation** est facultatif. Le [Serveur de synchronisation CursorPace](https://github.com/wsj-br/CursorPace-SyncServer) partage les échantillons d'utilisation et les limites du cycle de facturation entre les machines d'un réseau local, de sorte qu'un Mac, un PC Windows et une machine Linux dans le même environnement de développement affichent le même graphique. Installez et exécutez le serveur à partir de ce dépôt. Le thème, la langue, le placement de la fenêtre et les options de démarrage restent sur chaque ordinateur.

| Onglet | Ce que vous pouvez définir |
| --- | --- |
| Démarrage et affichage | **Lancer à la connexion**, **Démarrer dans la zone de notification**, thème (Système, Clair ou Sombre), **Langue** (les paramètres régionaux dans le `locales/ui-languages.json` intégré, ou l'anglais lorsque ce manifeste ne peut pas être lu), et **Chaque échantillon jusqu'à** |
| Compte Cursor | **Se connecter** (masqué lorsque Connecté), **Actualiser maintenant**, **Se déconnecter**, et actualisation automatique toutes les 1, 2, 4, 6 ou 12 heures |
| Serveur de synchronisation | **Synchroniser avec le serveur**, URL du serveur, jeton API, nom de la machine (le nom d'hôte par défaut) et **Resynchroniser maintenant**. Le lien ouvre le dépôt du serveur de synchronisation |
| Exporter et sauvegarder | **Exporter le CSV du cycle** pour le cycle affiché à l'écran, **Exporter l'utilisation** pour chaque échantillon stocké pendant que vous êtes connecté, et **Sauvegarde** / **Restaurer** des paramètres et des échantillons sous forme d'un fichier zip. **Ouvrir le dossier** ouvre la destination |
| À propos | Version, date et heure de compilation UTC, droits d'auteur, Licence MIT et le dépôt GitHub |

La sauvegarde et la restauration conservent la connexion Cursor sur cette machine.

## Tiroir

Cliquez sur l'icône, ou choisissez **Ouvrir**, pour afficher la fenêtre. **Quitter** ferme l'application. L'info-bulle affiche le pourcentage d'aujourd'hui et, une fois qu'il y a suffisamment de données, le pourcentage projeté au renouvellement.

Sous macOS, un clic ouvre le menu de la zone de notification, et l'icône du Dock est masquée tant que la fenêtre est masquée ou minimisée. Affichez la fenêtre depuis la zone de notification, avec `--show`, ou en lançant l'application à nouveau.

Si l'icône est manquante, ouvrez le débordement des notifications. Sous GNOME, l'extension AppIndicator peut être requise.

Un deuxième lancement affiche la fenêtre déjà en cours d'exécution. Un deuxième lancement de `--background` la laisse masquée. `--show` force l'ouverture de la fenêtre. **Lancer à la connexion** suit **Démarrer dans la zone de notification**.

## Données

```text
Windows: %LocalAppData%\CursorPace\
Linux:   ~/.local/share/CursorPace/
macOS:   ~/Library/Application Support/CursorPace/
```

`settings.json` contient les préférences, le positionnement de la fenêtre et les limites du cycle. `usage-samples.json` contient les échantillons. La connexion Cursor se trouve dans `WebView2` sous Windows, `WebView` sous Linux et macOS, ou `WebView-AppImage` lors de l'exécution d'une AppImage Linux. Un fichier qui ne peut pas être analysé est copié dans `*.corrupt.json` et remplacé par un fichier vide. Un fichier verrouillé ou illisible est laissé tel quel.

Supprimez le dossier pour recommencer. Sous Windows, la désinstallation de l'application le supprime. Sous Linux et macOS, supprimez-le vous-même.

## Renouvellement

Une récupération qui signale un nouveau début du cycle archive le cycle précédent et conserve ses échantillons. Précédent et Suivant ouvrent ces cycles. L'application se rafraîchit également lorsque la date locale atteint le renouvellement stocké. La fenêtre peut rester masquée. Le processus doit être en cours d'exécution pour cette vérification et pour les mises à jour automatiques.

## Désinstallation

Quittez depuis le menu de la zone de notification. Sous Windows, désinstallez **CursorPace** depuis **Applications installées**. Sous Linux et macOS, supprimez l'application et, pour un nouveau départ, le dossier de données ci-dessus.

## Dépannage

**L'application ne démarre pas.** Terminez tout processus `CursorPace` et relancez l'application. Sous Windows, vérifiez l'Observateur d'événements. Sous Linux, essayez `journalctl --user -xe`. Sous macOS, vérifiez Console.app. Si Linux utilise 100 % du processeur, ou si `crash.log` indique `Could not create glyphTypeface`, installez une version plus récente que 0.3.0. Si **Lancer à la connexion** pointe toujours vers une AppImage supprimée, exécutez la nouvelle AppImage une fois.

**La connexion échoue, ou "Le module spécifié est introuvable".** Sous Windows, installez le [runtime WebView2](https://go.microsoft.com/fwlink/p/?LinkId=2124703) (Evergreen x64). Sous Linux, installez `libwebkit2gtk-4.1-0`. Si Google bloque le navigateur intégré, utilisez GitHub ou l'e-mail. Choisissez **Continuer** lorsque votre compte Cursor est déjà affiché à l'écran.

**L'utilisation ne se met pas à jour.** Confirmez **Compte Cursor (connecté)** et les mises à jour automatiques, ou choisissez **Actualiser**. Vérifiez la date, l'heure et le fuseau horaire du système. Après une limite de débit Cursor, l'application attend le prochain intervalle.

**Un serveur de synchronisation local est inaccessible sur macOS.** Consultez [Solutions de contournement pour la synchronisation locale sur macOS](#macos-local-sync-workarounds).

**L'icône de la barre d'état système ou de la barre des tâches est manquante.** Ouvrez le débordement des notifications. Sous Linux, redémarrez l'application pour qu'elle puisse écrire `~/.local/share/applications/CursorPace.desktop`. Si l'icône de la barre des tâches est toujours un engrenage générique, déconnectez-vous une fois, ou sous X11, appuyez sur Alt+F2, tapez `r`, puis appuyez sur Entrée.

**Le bouton Ouvrir d'AppManager ne fait rien (Linux).** Les versions antérieures pouvaient supprimer le lanceur qu'AppManager avait enregistré. Mettez à jour CursorPace via AppManager afin qu'il puisse enregistrer le lanceur actuel.

**Les Paramètres ne sont pas enregistrés, ou le pourcentage d'aujourd'hui semble incorrect.** Confirmez que vous pouvez écrire dans le dossier de Données. Si `settings.corrupt.json` existe, supprimez-le ainsi que `settings.json` pour réinitialiser. Vérifiez ensuite l'horloge et choisissez **Actualiser**.

**Lancer à la connexion ne fait rien.** Confirmez que le paramètre est activé. Windows stocke `CursorPace` dans la clé Run de l'utilisateur actuel, et ajoute `--background` lorsque le démarrage depuis la barre d'état système est activé. Une application macOS signée apparaît sous **Ouvrir à la connexion**. Une version non signée utilise `~/Library/LaunchAgents/com.cursorpace.app.plist` et démarre le `.app` avec `/usr/bin/open`. Linux utilise `~/.config/autostart/cursor-pace.desktop`. Une entrée AppImage doit pointer vers le fichier `.AppImage`. Désactivez et réactivez le paramètre, ou lancez la nouvelle AppImage une fois, pour la réécrire.

**Deux icônes de barre d'état système, ou déconnecté après un redémarrage Linux.** Quittez depuis la barre d'état système et démarrez l'application une fois. Sous Linux, connectez-vous à nouveau sur une version actuelle afin que la session soit stockée dans `cookies.sqlite`.

### Solutions de contournement pour la synchronisation locale sur macOS

Sur macOS 15 ou version ultérieure, autorisez CursorPace lorsqu'il demande l'accès au **Réseau local**. Vérifiez le réglage dans **Réglages Système → Confidentialité et sécurité → Réseau local**. Le `Info.plist` de l'application explique pourquoi l'accès est demandé, mais il n'accorde pas l'accès et ne remplace pas une identité de signature. Si l'application non signée ne peut toujours pas atteindre votre serveur de synchronisation LAN, essayez l'une de ces options :

1. **Utilisez l'adresse VPN du serveur (recommandé).** Si les deux appareils utilisent un VPN tel que Tailscale, saisissez l'adresse VPN du serveur et le port existant dans **Paramètres → Serveur de synchronisation**. Conservez le même Jeton API et choisissez **Resynchroniser maintenant**. Cela ne modifie pas les réglages de confidentialité de macOS.
2. **Essayez de lancer directement depuis le Terminal.** Quittez complètement CursorPace depuis son menu de la barre d'état, puis exécutez l'exécutable ci-dessous depuis Terminal.app plutôt que d'utiliser `open -a`. Essayez de synchroniser avec l'URL LAN. Apple documente une exception de Réseau local pour les outils en ligne de commande lancés depuis le Terminal et leurs processus enfants ; il ne s'agit pas d'une autorisation persistante pour les lancements depuis le Finder ou les éléments de connexion.

   ```bash
   /Applications/CursorPace.app/Contents/MacOS/CursorPace
   ```

3. **Autorisez uniquement l'adresse IP LAN du serveur à l'échelle du système.** Sur macOS 15.5 ou version ultérieure, Apple documente une exception d'adresse pour chaque type d'interface. Si vous avez besoin que l'URL LAN fonctionne depuis le Finder ou à la connexion, remplacez `192.0.2.10` par l'adresse IPv4 de votre serveur, conservez `/32` pour limiter l'exception à cet hôte, et redémarrez votre Mac après avoir exécuté la commande. Pour le Wi-Fi, utilisez `AllowedWiFiLocalNetworkAddresses` à la place.

   ```bash
   sudo defaults write com.apple.network.local-network \
     AllowedEthernetLocalNetworkAddresses -array-add "192.0.2.10/32"
   ```

Cette exception permet à **chaque application** sur le Mac d'atteindre cette IP sur **n'importe quel port** via le type d'interface sélectionné. Utilisez l'option VPN si vous souhaitez laisser les protections LAN par application inchangées.

Consultez la [note technique d'Apple sur la confidentialité du réseau local](https://developer.apple.com/documentation/technotes/tn3179-understanding-local-network-privacy#macOS-considerations) pour plus de détails.

Les traductions de cette page sont produites automatiquement. Préférez cette page en anglais lorsqu'une traduction ne correspond pas à l'application.

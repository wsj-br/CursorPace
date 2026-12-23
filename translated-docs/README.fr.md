# CursorPace

**Lire dans d'autres langues :**

<small id="lang-list">[English](../README.md) · [Português (Brasil)](./README.pt-BR.md) · [Deutsch](./README.de.md) · [Español](./README.es.md) · [Français](./README.fr.md) · [हिन्दी](./README.hi.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md) · [简体中文](./README.zh-Hans.md) · [繁體中文](./README.zh-Hant.md)</small>

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="400">
</p>

Application de bureau pour Windows, Linux et macOS qui suit le quota de modèles Cursor sur un cycle de facturation. Connectez-vous avec votre compte Cursor pour récupérer automatiquement l'utilisation. Le graphique affiche deux pourcentages indépendants : **Cursor Models** et **Autres modèles**.

La ligne en pointillés **Utilisation prévue** représente une progression linéaire de 0 % au Début du cycle à 100 % au Prochain renouvellement. Cursor et Autres modèles suivent vos échantillons. Une estimation distincte projette la consommation quotidienne et l'épuisement à partir de votre rythme moyen actuel, lissés vers le rythme prévu afin qu'une journée chargée ou une semaine calme ne provoquent pas de fluctuations. [QUICKSTART.md](QUICKSTART.fr.md) couvre le Graphique, la barre d'état et les Paramètres.

La Connexion utilise un WebView natif intégré (WebView2 sur Windows, WKWebView sur macOS, WebKitGTK sur Linux) et votre session du tableau de bord Cursor. Il n'existe pas d'API officielle pour les plans personnels ni de clé d'API d'équipe.

## Requirements

- Windows 10 ou 11 x64, Linux x64 ou ARM64, ou macOS (Intel ou Apple Silicon)
- Pour une installation via une version Windows : le package de l'application est autonome. La **Connexion** nécessite également le [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703) (déjà présent sur la plupart des PC sous Windows 11 ; le programme d'installation propose la page de téléchargement s'il est manquant)
- Linux : WebKitGTK 4.1 (`libwebkit2gtk-4.1-0` ; WPE peut fonctionner selon la build Avalonia WebView). Les icônes de la zone de notification GNOME peuvent nécessiter l'extension AppIndicator. L'application utilise la police Inter intégrée et ignore les polices `.woff` du système afin qu'une police par défaut WOFF ne puisse pas bloquer ou faire planter le Démarrage.
- macOS : WKWebView (intégré). Les versions ne sont pas signées ; Gatekeeper peut nécessiter de choisir **Ouvrir** dans **Paramètres → Confidentialité et sécurité**
- Pour compiler à partir du code source : [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Installation

1. Téléchargez la version correspondant à votre plateforme depuis la page Releases de ce dépôt :
   - **Windows** : `CursorPace-*-win-x64-setup.exe`
   - **Linux** : `CursorPace-*-linux-x64.AppImage` ou `*-linux-x64.deb` (x86_64), ou les fichiers `linux-arm64` correspondants (ARM64)
   - **macOS** : `CursorPace-*-osx-arm64.dmg` (Apple Silicon) ou `*-osx-x64.dmg` (Intel)
2. **Windows** : exécutez le programme d'installation. Si SmartScreen avertit que l'application n'est pas signée, choisissez **Informations complémentaires**, puis **Exécuter quand même**. Si le runtime WebView2 est manquant, ouvrez la page de téléchargement proposée par l'installateur.
3. **Linux** : rendez l'AppImage exécutable (`chmod +x`), puis exécutez-la. Le premier lancement peut prendre un moment pendant l'extraction du bundle. Sur Debian ou Ubuntu, `sudo apt install ./CursorPace-*.deb` installe le package et récupère les dépendances GTK/WebKit.
4. **macOS** : ouvrez le DMG, faites glisser `CursorPace.app` dans Applications, puis ouvrez-le. Si Gatekeeper bloque l'application non signée, faites un clic droit sur **Ouvrir** une fois, puis choisissez **Ouvrir** dans **Paramètres → Confidentialité et sécurité**.
5. Se connecter à Cursor. Sur Linux, le lanceur du menu de bureau ouvre directement la fenêtre. Si vous démarrez l'exécutable et qu'il s'ouvre dans la zone de notification, ouvrez la fenêtre depuis l'icône de la zone de notification ou lancez-le avec `--show`.

Les installations packagées vérifient la page Releases de ce dépôt au Démarrage. Si une Version plus récente existe, la fenêtre s'ouvre avec **Mettre à niveau** ou **Ignorer**. **Ignorer** reposera la question au prochain démarrage de l'application. **Mettre à niveau** télécharge le package correspondant, vérifie sa somme de contrôle SHA-256, l'installe et redémarre. **Paramètres** → **À propos** → **Rechercher des mises à jour** effectue la même vérification. Une mise à niveau Linux `.deb` demande une autorisation administrateur. Une build non packagée (par exemple `dotnet run`) peut signaler une nouvelle version et ouvrir la page Releases, mais elle ne se remplace pas elle-même. Les builds antérieures à la première version incluant cette vérification nécessitent toujours une mise à niveau manuelle. Les packages Windows et macOS non signés peuvent toujours afficher des avertissements SmartScreen ou Gatekeeper.

Consultez [QUICKSTART.md](QUICKSTART.fr.md) pour la configuration initiale, la connexion au Compte Cursor, le graphique d'utilisation, le comportement de la zone de notification et le dépannage.

Sur macOS 15 ou version ultérieure, la connexion à un Serveur de synchronisation sur votre réseau local peut demander l'accès au **Réseau local**. Si l'application non signée ne parvient toujours pas à se connecter après l'autorisation, consultez [macOS local sync workarounds](QUICKSTART.fr.md#macos-local-sync-workarounds) pour les options de VPN, de Terminal et d'exception d'hôte unique qui ne nécessitent pas la signature de l'application.

## Features

- Se connecter à Cursor et actualiser l'utilisation à la demande, ou automatiquement toutes les 1, 2, 4, 6 ou 12 heures
- Le Début du cycle de facturation et le Prochain renouvellement proviennent de Cursor. Les options précédentes et suivantes ouvrent les cycles stockés précédemment
- Cartes récapitulatives pour les dates de cycle, les prévisions de chaque modèle et la dernière lecture par rapport au rythme attendu
- Plages du Graphique **1J**, **2D**, **5J**, **1S**, **2S** et **1M**, avec glisser-pour-zoomer et lecture par pointeur. Les plages inférieures à **1M** laissent quelques heures après l'heure actuelle afin que les lignes s'arrêtent avant le bord droit
- Se réduit dans le centre de notifications. Option de lancement au démarrage. Un second lancement ouvre la fenêtre déjà en cours d'exécution
- Thème clair, sombre ou système, et un choix de langue basé sur le `locales/ui-languages.json` intégré à l'application. Le menu indique **English (US)** et propose également **English (UK)**, qui conserve les chaînes en anglais et utilise les formats de date et d'heure du Royaume-Uni. Le premier lancement, ainsi que tout démarrage ultérieur sans langue enregistrée, choisit la locale prise en charge la plus proche du système d'exploitation. English (US) et English (UK) sont les choix par défaut lorsque ce manifeste ne peut pas être lu. La fenêtre mémorise sa taille, sa position et son état maximisé
- Exporter l'utilisation au format CSV, et sauvegarder ou restaurer les paramètres et les échantillons
- Vérifier les versions sur GitHub au démarrage, ou depuis **Paramètres** → **À propos**, et installer une version packagée plus récente
- **Optionnel.** [Serveur de synchronisation CursorPace](https://github.com/wsj-br/CursorPace-SyncServer) maintient les installations de CursorPace synchronisées sur un réseau local. Il partage les échantillons d'utilisation et les limites du cycle de facturation, afin qu'un Mac, un PC Windows et une machine Linux dans le même environnement de développement affichent le même graphique. Installez et exécutez le serveur depuis ce Dépôt.

## Compiler à partir de la source

Sur Windows (PowerShell) ou Linux/macOS (bash) :

```bash
dotnet restore
dotnet build
dotnet test ./Tests/CursorPace.Tests.csproj
dotnet run --project ./CursorPace.csproj
```

Ou utilisez les scripts de maintenance : `.\scripts\dev.ps1` / `./scripts/dev.sh`. Ces scripts affichent la fenêtre par défaut ; utilisez `.\scripts\dev.ps1 -NoShow` ou `./scripts/dev.sh --no-show` pour utiliser la visibilité de démarrage normale de l'application.

Publication autonome (conserver `PublishSingleFile=false`) :

```bash
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r linux-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=false
```

La connexion sous Linux nécessite WebKitGTK 4.1 installé sur la machine qui exécute le binaire publié.
Une actualisation de l'utilisation en arrière-plan sous Linux utilise un hôte WebView transparent 1x1 afin de ne pas
faire clignoter la fenêtre de connexion ; macOS et Windows conservent cet hôte à la taille de connexion hors écran.

Le projet contient une petite version de compatibilité d'Avalonia.Controls.WebView 12.1.0 sous
`vendor/` pour la correction de l'ABI macOS `CGRect`/`CGSize`. Aucun runtime WebView macOS séparé n'est
requis.

Packaging de la version :

```powershell
.\scripts\build.ps1          # Windows: Inno Setup installer
```

```bash
./scripts/build.sh             # Linux: AppImage and .deb; macOS: DMG
```

Publication uniquement (ignorer le packaging) : ajoutez `--skip-installer` / `-SkipInstaller`.

Le flux de travail complet des contributeurs se trouve dans [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md).

## Documentation

| Document | Public |
| --- | --- |
| [QUICKSTART.md](QUICKSTART.fr.md) | Installation, connexion, utilisation quotidienne, dépannage |
| [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md) | Compiler, tester, exécuter, packager, contribuer |
| [dev/CHANGELOG.md](../dev/CHANGELOG.md) | Changements visibles par l'utilisateur |

## Avertissement

[Cursor](https://cursor.com/home) est un produit d'Anysphere, Inc. CursorPace est un projet indépendant et n'est pas associé à ou approuvé par Cursor ou Anysphere.

## Licence

Copyright 2026 Waldemar Scudeller Jr.

Ce logiciel est distribué sous la Licence MIT. Consultez le fichier [LICENSE](../LICENSE) pour plus de détails.

Les traductions de cette page sont produites automatiquement. Préférez cette page en anglais si une traduction est en contradiction avec l'application.

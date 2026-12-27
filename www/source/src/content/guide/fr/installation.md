<!-- source: d223ef57 -->
# Installation

## Ce qu’il vous faut

| | Minimum | Recommandé |
|---|---|---|
| Système | Windows 10 version 1809 ou Windows 11, 64 bits | Windows 11, 64 bits |
| Processeur | 4 cœurs avec AVX | 6 cœurs ou plus avec AVX2 |
| Carte graphique | OpenGL 4.3 | Vulkan 1.3 |
| Mémoire | 8 Go | 16 Go |
| Écran | 1280x720 | 1920x1080 ou plus |

Le processeur et la carte graphique comptent pour les émulateurs. Les jeux PS5 demandent un PC rapide avec Vulkan 1.3. OrbisPro lui-même fonctionne aussi sur des PC moins rapides.

Installez d’abord ce programme :

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

Ces composants ne sont nécessaires que dans certains cas :

- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) pour le navigateur Internet. Windows 11 et la plupart des PC sous Windows 10 l’ont déjà.
- Media Feature Pack pour les arrière-plans animés sur les éditions « N » de Windows. Vous le trouvez dans les paramètres Windows, sous les fonctionnalités facultatives.
- La [police SST](https://font.download/font/sst) si vous voulez la police de la PS4. OrbisPro l’utilise dès qu’elle est installée dans Windows.

## Installer OrbisPro

1. Ouvrez la [dernière version](https://github.com/SvenGDK/OrbisPro/releases/latest) et téléchargez tous les fichiers dont le nom commence par `OrbisPro`.
2. Placez-les dans le même dossier et ouvrez le fichier `.exe`. Il extrait OrbisPro.
3. Déplacez le dossier extrait sur un lecteur avec assez d’espace, par exemple vers `D:\OrbisPro`. Évitez les dossiers OneDrive et les dossiers temporaires, car RPCS3 refuse d’y démarrer.
4. Ouvrez `OrbisPro.exe`.

Windows demande une autorisation à chaque démarrage. OrbisPro a besoin des droits d’administrateur pour rechercher des jeux dans tous les dossiers et pour démarrer tous les programmes.

Continuez avec le [premier démarrage](first-start.md). Les émulateurs de vos consoles viennent plus tard : OrbisPro [les installe pour vous](emulators.md#install-and-update-emulators).

## Mettre à jour la version 0.4.1 ou une version antérieure

Ouvrez **OrbisPro Update** sur l’écran d’accueil. OrbisPro télécharge le programme de mise à jour, le démarre et se ferme. Le programme de mise à jour travaille ensuite sans poser de questions :

1. Il télécharge la nouvelle version et la vérifie.
2. Il installe .NET Desktop Runtime 11 de Microsoft si votre PC ne l’a pas.
3. Il remplace les fichiers du programme et redémarre OrbisPro.

Si la recherche de mises à jour ne fonctionne pas, téléchargez [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe), copiez-le dans le dossier qui contient `OrbisPro.exe` et démarrez-le à partir de là.

Vos paramètres, votre bibliothèque, vos jeux, vos émulateurs et vos sauvegardes ne changent pas. Le programme de mise à jour supprime les fichiers du programme dont OrbisPro n’a plus besoin. En cas de problème, il rétablit l’ancienne version, même après une coupure de courant.

## Mises à jour suivantes

Ouvrez **Mise à jour d’OrbisPro** sur l’écran d’accueil, ou **Paramètres > Système > Rechercher des mises à jour**. OrbisPro télécharge la nouvelle version, la vérifie, remplace ses propres fichiers et redémarre. Vous pouvez annuler le téléchargement à tout moment.

## Réparer OrbisPro

OrbisPro ne démarre pas parce que des fichiers manquent ou sont endommagés ? Démarrez `OrbisProUpdate.exe` dans le dossier d’OrbisPro et choisissez **Réinstaller**. Si le fichier n’est pas là, [téléchargez-le](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) et copiez-le dans le dossier. Vos paramètres et vos jeux sont conservés.

Si une mise à jour a été interrompue, par exemple parce que le PC a été éteint, démarrez OrbisPro ou `OrbisProUpdate.exe`. Les deux rétablissent la version d’avant la mise à jour.

## Supprimer OrbisPro

Supprimez le dossier d’OrbisPro. Il contient tout ce qu’OrbisPro enregistre, y compris les émulateurs et leurs sauvegardes.

Trois émulateurs enregistrent aussi des données ailleurs :

| Émulateur | Emplacement |
|---|---|
| ePSXe | Clé de registre `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 à partir de la version 1.7 | `Documents\PCSX2`, sauf si PCSX2 est en mode portable |
| Vita3K | `%APPDATA%\Vita3K`, sauf si Vita3K est en mode portable |

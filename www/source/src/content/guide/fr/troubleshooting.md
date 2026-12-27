<!-- source: b08b7c34 -->
# Dépannage

## Journaux

OrbisPro note les problèmes dans `System\Logs`. Il y a un fichier par jour, et `Update.log` pour le programme de mise à jour. Joignez le fichier quand vous [signalez un problème](https://github.com/SvenGDK/OrbisPro/issues). Il contient des noms de jeux et de dossiers de votre PC : relisez-le avant de le publier.

## Démarrage

| Problème | Solution |
|---|---|
| Windows indique que .NET est absent | Installez [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe) |
| Rien ne se passe | OrbisPro ne peut pas s’ouvrir deux fois. Cherchez-le dans la barre des tâches. S’il ne réagit pas, arrêtez `OrbisPro.exe` dans le Gestionnaire des tâches |
| OrbisPro ne démarre pas après une mise à jour, ou des fichiers manquent | Démarrez `OrbisProUpdate.exe` dans le dossier d’OrbisPro et choisissez **Réinstaller**. Voir [Réparer OrbisPro](installation.md#repair-orbispro) |
| Windows demande une autorisation à chaque démarrage | OrbisPro a besoin des droits d’administrateur pour rechercher dans tous les dossiers et démarrer tous les programmes |
| L’arrière-plan reste sombre | Les éditions « N » de Windows ont besoin du Media Feature Pack. Sans lui, choisissez une image comme arrière-plan |

## Manette

| Problème | Solution |
|---|---|
| Chaque touche agit deux fois | Fermez DS4Windows et les programmes similaires. OrbisPro n’en a pas besoin |
| La manette ne réagit pas | Ouvrez **Paramètres > Paramètres des manettes > Tester la manette**. Si la manette n’y apparaît pas, connectez-la avec un câble |
| Une manette PS3 ne réagit pas | Elle a besoin du pilote DsHidMini. Voir [Commandes](controls.md#special-controllers) |
| Impossible de coupler une nouvelle manette Bluetooth | Maintenez les touches Share (Création) et PS enfoncées jusqu’à ce que la barre lumineuse clignote rapidement, et gardez la manette près du PC. Si OrbisPro indique que Windows est occupé, désactivez puis réactivez le Bluetooth, ou redémarrez le PC |
| Une manette Bluetooth couplée ne se connecte pas | Appuyez sur sa touche PS ou Xbox. C’est la manette qui doit établir la connexion |
| Les symboles ne correspondent pas à la manette | Choisissez une autre disposition dans **Paramètres > Paramètres des manettes > Icônes des touches** |
| La manette fonctionne dans OrbisPro, mais pas dans un jeu | Configurez-la dans l’émulateur : ouvrez **Paramètres > Émulateurs**, sélectionnez l’émulateur, puis sa première ligne, par exemple **Ouvrir RPCS3** |

## Jeux

| Problème | Solution |
|---|---|
| Le message « Fermeture juste après le démarrage » s’affiche | L’émulateur a rencontré un problème. Ouvrez l’émulateur lui-même et démarrez-y le jeu pour voir son message |
| Le message « … s’est arrêté à cause d’une erreur » s’affiche | L’émulateur ne connaît pas une fonction dont le jeu a besoin, ou il a rencontré un problème. Recherchez une mise à jour de l’émulateur, ou choisissez-en un autre dans les options du jeu |
| OrbisPro vous demande de renommer un fichier | Certains émulateurs anciens ne reconnaissent que les caractères de la langue de Windows. Renommez le fichier `.cue`, par exemple en `Game.cue`, mais gardez les noms des fichiers qui l’accompagnent |
| Un jeu PS5 ne démarre pas ou affiche des erreurs | Installez l’autre émulateur ou sa mise à jour dans **Paramètres > Émulateurs > Configurer les émulateurs**. Choisissez-le ensuite dans les options du jeu |
| Un fichier BIOS manque | Copiez-le dans le dossier indiqué par le message. Voir [Émulateurs](emulators.md#bios-files) |
| Une image PS3 ne démarre pas | Les images chiffrées ont besoin d’une clé. Voir [Émulateurs](emulators.md#ps3-disc-images) |
| RPCS3 indique qu’il ne doit pas s’exécuter depuis un emplacement temporaire | Déplacez le dossier d’OrbisPro hors des dossiers temporaires et des dossiers OneDrive |
| OrbisPro ne trouve pas un jeu PC | Ajoutez son fichier `.exe` dans l’explorateur de fichiers : appuyez sur Options et choisissez **Ajouter à la bibliothèque** |
| Une copie de jeu n’est pas dans la liste | Ouvrez **Bibliothèque > Copies de jeux**, appuyez sur Options et ajoutez son dossier. Les archives comme `.zip` et `.7z` doivent d’abord être extraites |
| La touche PS ou Xbox ne quitte pas le jeu | Quelques jeux dotés de leur propre protection bloquent tous les autres programmes. Fermez le jeu dans son propre menu |
| Un jeu perd sa connexion en ligne après une pause | Il est complètement suspendu pendant que vous êtes sur l’écran d’accueil. Redémarrez-le |

## Réseau

| Problème | Solution |
|---|---|
| La liste des réseaux Wi-Fi est vide | Windows 11 ne les montre qu’aux programmes autorisés à accéder à votre position. Dans les paramètres Windows, sous **Confidentialité et sécurité > Localisation**, activez **Services de localisation** et **Autoriser les applications de bureau à accéder à votre position** |
| Impossible d’utiliser un réseau Wi-Fi | Connectez-vous une fois dans les paramètres Windows aux réseaux qui demandent un nom d’utilisateur ou un certificat. OrbisPro peut ensuite s’y connecter |
| Impossible de télécharger un émulateur | GitHub n’accepte que 60 requêtes par heure. Réessayez plus tard, ou téléchargez l’émulateur sur son site web et copiez-le dans son dossier |
| Des lecteurs réseau manquent dans l’explorateur de fichiers | Windows ne montre pas les lecteurs réseau connectés aux programmes qui ont les droits d’administrateur. Copiez les fichiers sur un lecteur local |

## Démarrer avec de nouveaux paramètres

Fermez OrbisPro et renommez `System\Settings.ini`. OrbisPro démarre alors avec la configuration initiale. Votre bibliothèque est conservée.

<!-- source: 407a2b54 -->
# Mise à jour v0.5.0

- OrbisPro est réécrit en C# et a besoin de [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe).
- .NET Framework 3.5 et DirectX End-User Runtime ne sont plus nécessaires.
- Les paramètres, la bibliothèque, les dossiers, les jeux et les émulateurs de la version 0.4.1 continuent de fonctionner.
- Le programme de mise à jour installe lui-même .NET Desktop Runtime. Comment mettre à jour : [Installation](docs/installation.md#update-from-version-041-or-older)

# Nouveautés
- Jeux PlayStation 5 avec KytyPS5 et SharpEmu. OrbisPro installe les packages et démarre les dossiers de jeu et les images .zar et .exfat
- Télécharge et installe 14 émulateurs depuis leurs sources officielles, et les met à jour à votre demande. Les sauvegardes et les fichiers BIOS sont conservés
- Émulateur préféré pour chaque console, et un autre pour un jeu précis si vous le souhaitez
- Indique la compatibilité des jeux PS4 et PS5 avec chaque émulateur
- Affiche un message quand un émulateur s’arrête à cause d’une erreur, et indique comment passer à un autre émulateur
- 18 langues : allemand, anglais, arabe, chinois (simplifié, traditionnel), coréen, espagnol (Espagne, Amérique latine), français, hébreu, italien, japonais, néerlandais, polonais, portugais (Brésil, Portugal), russe et turc (#14)
- Pages de droite à gauche en arabe et en hébreu
- Les manettes PlayStation 4 et 5, Nintendo Switch et Steam fonctionnent directement, y compris en Bluetooth. DS4Windows n’est plus nécessaire
- Manettes PlayStation 3 avec le pilote DsHidMini, et quelques modèles sans ce pilote
- Jusqu’à huit manettes en même temps
- Joystick gauche, joystick droit et répétition automatique quand une touche reste enfoncée
- Les icônes des touches suivent l’appareil utilisé
- Commande complète à la souris, et touches Entrée, Échap, Espace et F2 au clavier
- Chaque page s’adapte à toutes les résolutions, à tous les formats d’image et à la mise à l’échelle de Windows
- Jeux Xbox avec xemu, jeux Xbox 360 avec Xenia (#14) et jeux Dreamcast avec Flycast
- Reconnaît les disques GameCube, Wii, Dreamcast, Saturn, Mega CD, PS3, Xbox et Xbox 360 (#13). [Disques](docs/discs.md) indique lesquels démarrent depuis un lecteur de PC
- Copie les disques qu’un émulateur ne peut pas lire depuis le lecteur
- Installe le logiciel système de la PS Vita en arrière-plan et affiche la progression
- Copies de jeux : affiche les jeux de console du dossier « Games » et de vos propres dossiers
- Menu de l’écran d’accueil : notifications, téléchargements, paramètres et alimentation, avec mise en veille, redémarrage et arrêt
- Clavier à l’écran pour tous les champs de texte, y compris dans le navigateur Internet, avec les lettres de toutes les langues
- Navigateur Internet : pointeur au joystick gauche, page d’accueil, zoom, téléchargements dans la liste des téléchargements
- Lecteur multimédia : volume, pistes audio, sous-titres, vitesse, format d’image, musique
- Visionneuse d’images : zoom, image suivante et précédente
- Galerie pour les dossiers d’images et de vidéos
- Les mises à jour s’installent dans OrbisPro. Chaque fichier est vérifié, et l’ancienne version est rétablie après une erreur ou une coupure de courant
- Nouveau programme de mise à jour (OrbisProUpdate.exe) : un seul fichier qui n’a pas besoin de .NET, continue les téléchargements interrompus, supprime les fichiers inutilisés des anciennes versions et répare OrbisPro
- Journaux dans « System\Logs »

# Fonctions achevées
- Écran d’accueil : « Informations » et « Désinstaller » dans le menu des options
- Paramètres : mise à jour, vidéo, volume des notifications (désormais le volume du système), test de la connexion Internet, état de la connexion, dossier de téléchargement, intervalle de lecture des quatre manettes
- Paramètres des émulateurs RPCS3, Mednafen et Fusion. OrbisPro lit et modifie désormais les vrais fichiers de paramètres de tous les émulateurs
- Explorateur de fichiers : déplacer, nouveau dossier, copie de dossiers entiers, progression et annulation
- Téléchargements : progression, annulation, reprise après une coupure de connexion

# Corrections
- Plantage après la configuration et à chaque démarrage sur les PC sans Wi-Fi (#10, #12)
- Impossible de terminer la configuration à la dernière page (#11)
- Impossible d’ajouter des applications, et les applications retirées réapparaissaient (#15)
- Plantage à chaque démarrage après la sélection de « AutoScaling »
- Quitter et reprendre un jeu ne fonctionnait jamais
- La console des images disque n’était jamais reconnue
- OrbisPro ne réagissait plus après certaines actions, par exemple quand un jeu ne pouvait pas démarrer
- Plantage avec des jeux désinstallés entre-temps
- Plantage sans connexion Internet, sans adaptateur Bluetooth et quand un dossier ne pouvait pas être ouvert
- Sur certains PC, la recherche de jeux ne se terminait jamais et utilisait toute la mémoire
- L’indicateur de batterie affichait toujours « critique »
- Certains paramètres n’étaient jamais enregistrés : intervalle de lecture, disposition des touches, notifications
- De mauvaises clés étaient écrites dans les paramètres de PCSX2, PPSSPP et Vita3K
- Les copies étaient signalées comme terminées malgré des erreurs, et il était impossible de les annuler
- La fermeture d’une fenêtre arrêtait tout le programme avec toutes ses fenêtres
- Les mises à jour remplaçaient la liste des applications par la liste d’origine
- L’installation de PKG annonçait une réussite malgré des erreurs et créait des éléments en double
- Les mots de passe Wi-Fi étaient enregistrés en clair. C’est désormais Windows qui les enregistre
- La déconnexion d’un réseau Wi-Fi supprimait son mot de passe enregistré
- Impossible de connecter les manettes et les casques Bluetooth
- L’émulateur PS1 se fermait immédiatement sur les PC où il n’avait jamais été ouvert
- Sur les versions actuelles de Windows, Kega Fusion n’affichait qu’une image noire en plein écran
- Kega Fusion perdait toutes les sauvegardes, car ses paramètres contenaient un dossier d’un autre PC
- Certains émulateurs ne pouvaient pas ouvrir les jeux dont le nom contient des caractères spéciaux
- Les changements des paramètres d’un émulateur étaient perdus quand cet émulateur était encore ouvert

# Changements internes
- Les textes des paramètres des émulateurs ont leurs propres fichiers de ressources
- Réécriture de VB.NET en C#, passage de .NET 9 à .NET 11
- Une seule fenêtre avec des pages remplace 25 fenêtres
- Tous les textes sont dans des fichiers de ressources, tous les paramètres des émulateurs dans des fichiers JSON
- Le projet se compile sans les fichiers qui manquaient dans le dépôt
- Packages remplacés :
  - SharpDX -> SDL3
  - CoreAudio -> NAudio
  - InTheHand.Net.Bluetooth -> fonctions Bluetooth de Windows
  - Newtonsoft.Json -> System.Text.Json
  - PS4_Tools et orbis-pub-cmd -> LibOrbisPkg
  - DotNetZip, SharpZipLib -> SharpCompress
  - FontAwesome, DiscUtils, HtmlAgilityPack, GameArchives -> code d’OrbisPro
- Packages mis à jour :
  - LibVLCSharp 3.10.2, LibVLC 3.0.24
  - ManagedNativeWifi 3.2.0
  - Microsoft.Web.WebView2 1.0.4443.33
  - System.Management 11.0.1

<!-- source: 8244e37b -->
# Émulateurs

OrbisPro démarre les jeux de console avec d’autres programmes, les émulateurs. Il peut les installer, les mettre à jour et modifier leurs paramètres.

## Installer et mettre à jour les émulateurs

![Configuration des émulateurs](images/emulators.jpg)

1. Ouvrez **Paramètres > Émulateurs > Configurer les émulateurs**. La page affiche tous les émulateurs et indique ce qui manque.
2. Sélectionnez un émulateur et choisissez **Installer**. OrbisPro télécharge la dernière version depuis la source officielle, la vérifie et la place dans son dossier.
3. Appuyez sur Carré (X sur Xbox, S sur le clavier) pour rechercher des mises à jour. Sélectionnez un émulateur qui a une version plus récente pour l’installer, ou choisissez **Tout mettre à jour** dans le menu des options.

Une mise à jour conserve vos paramètres, vos sauvegardes et vos fichiers BIOS. Seuls PCSX2 1.6, Mednafen 0.9 et la version d’origine de Xenia démarrent avec de nouveaux paramètres après leur mise à jour, et OrbisPro vous prévient avant. En cas de problème, l’ancienne version est rétablie. OrbisPro n’installe les mises à jour qu’à votre demande.

Si vous démarrez un jeu dont l’émulateur manque, OrbisPro propose de l’installer.

Vous pouvez aussi copier vous-même un émulateur dans son dossier.

## Consoles prises en charge

| Console | Émulateur | Dossier dans `System\Emulators` | Types de fichiers |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue, bin, iso, img, ccd, mds, mdf, nrg, ecm. Avec **Démarrer avec**, aussi pbp et cdi |
| PlayStation 2 | PCSX2 | `PCSX2` | iso, bin, img, mdf, iso.gz, cso, elf, et chd à partir de la version 1.7 |
| PlayStation 3 | RPCS3 | `rpcs3` | iso, dossiers de jeu |
| PlayStation 4 | shadPS4 | `shadps4` | pkg (installe le jeu), dossiers de jeu |
| PlayStation 5 | KytyPS5 | `KytyPS5` | Dossiers de jeu, zar |
| PlayStation 5, PlayStation 4 | SharpEmu | `SharpEmu` | pkg (installe les jeux PS5), dossiers de jeu, zar, exfat |
| PSP | PPSSPP | `ppsspp` | iso, cso, chd, pbp, dossiers de jeu |
| PS Vita | Vita3K | `vita3k` | vpk, dossiers de jeu |
| GameCube, Wii | Dolphin | `Dolphin` | iso, gcm, rvz, wia, gcz, wbfs, ciso, tgc, wad, dol |
| Mega Drive, 32X, Mega CD, Master System, Game Gear | Kega Fusion | `Fusion` | md, gen, smd, bin, 32x, sms, gg, sg, sc, cue, iso |
| NES, SNES, Game Boy, Game Boy Advance, Virtual Boy, PC Engine, Neo Geo Pocket, Lynx, WonderSwan | Mednafen | `mednafen` | nes, fds, sfc, smc, gb, gbc, gba, vb, pce, sgx, cue, ngp, ngc, lnx, ws, wsc |
| Saturn | Mednafen 1.21 ou plus récent | `mednafen` | cue, ccd, toc, m3u |
| Dreamcast | Flycast | `Flycast` | cdi, gdi, chd, cue |
| Xbox | xemu | `xemu` | iso (images du disque complet et images XISO) |
| Xbox 360 | Xenia Canary ou Xenia | `Xenia` | iso, xex, zar, et les jeux téléchargés, qui n’ont pas d’extension de fichier |

Xenia peut afficher un message lors de son tout premier démarrage. Répondez-y une fois avec une souris ou un clavier.

## Plusieurs émulateurs pour une console

Les jeux PS5 fonctionnent dans KytyPS5 et dans SharpEmu, les jeux PS4 dans shadPS4 et dans SharpEmu. Sans choix de votre part, OrbisPro utilise SharpEmu pour les jeux PS5 et shadPS4 pour les jeux PS4. Si vous avez installé les deux, vous pouvez choisir :

- **Pour tous les jeux d’une console :** ouvrez **Paramètres > Émulateurs > Émulateurs préférés** et choisissez-en un.
- **Pour un seul jeu :** ouvrez les options du jeu et sélectionnez **Choisir l’émulateur**.

**Informations**, dans les options d’un jeu, affiche sa compatibilité avec chaque émulateur, si les développeurs des émulateurs ont publié des résultats.

## PlayStation 5

Les émulateurs de la PS5 sont récents. Certains jeux sont jouables, d’autres s’arrêtent au menu ou ne démarrent pas encore. Si un jeu pose problème, essayez l’autre émulateur et installez de temps en temps les nouvelles versions.

Les deux émulateurs nécessitent une carte graphique compatible avec Vulkan 1.3 et un pilote à jour. Ils n’ont besoin ni de fichier BIOS ni de logiciel système.

- Copiez les jeux extraits dans `Games\PS5`, ou ajoutez leur dossier dans **Bibliothèque > Copies de jeux**. Un dossier de jeu contient le fichier `eboot.bin`.
- Les jeux dans un fichier `.zar` démarrent dans les deux émulateurs, les images `.exfat` dans SharpEmu.
- Dans SharpEmu, maintenez L1, R1 et R3 enfoncées pour ouvrir le menu.
- Dans KytyPS5, appuyez sur F2 pour afficher la fréquence d’images et sur F11 pour quitter le plein écran.
- KytyPS5 a besoin de 13 Go de mémoire libre pour chaque jeu.

## Fichiers BIOS

Certains émulateurs ont besoin du BIOS de la console. OrbisPro ne fournit pas ces fichiers. Copiez-les depuis votre propre console dans le dossier de l’émulateur.

| Console | Dossier dans `System\Emulators` | Fichier |
|---|---|---|
| PlayStation | `ePSXe\bios` | Par exemple `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | Le fichier de 4 Mo ou plus, par exemple `SCPH-70012.bin` |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin` (Japon), `mpr-17933.bin` (autres régions) |
| Xbox | `xemu` | `mcpx_1.0.bin`, `Complex_4627.bin` et `xbox_hdd.qcow2` |
| Mega CD | Au choix | Ouvrez Kega Fusion et sélectionnez les fichiers sous **Options > Set Config > Sega CD** |
| PlayStation 4 | `shadps4\user\sys_modules` | Modules système, nécessaires pour certains jeux |

OrbisPro trouve lui-même les fichiers BIOS de la PlayStation, de la PlayStation 2 et de la Xbox. S’il manque un fichier, un message indique le bon dossier. Le fichier `xbox_hdd.qcow2` est un disque dur vide pour la Xbox. Vous pouvez le télécharger [sur le site de xemu](https://xemu.app/docs/required-files/).

## Logiciel système de la PS3 et de la PS Vita

1. Ouvrez **Paramètres > Émulateurs > Configurer les émulateurs** et sélectionnez RPCS3 ou Vita3K.
2. Choisissez **Télécharger le logiciel système**. Le fichier vient du serveur PlayStation officiel.
3. Choisissez **Installer le logiciel système**. RPCS3 s’ouvre : confirmez sa demande avec une souris ou un clavier, puis fermez-le une fois l’installation terminée. Vita3K installe le fichier en arrière-plan et OrbisPro affiche la progression.
4. Pour la PS Vita, répétez ces deux étapes avec le pack de polices.

## Jeux PS Vita

Le premier démarrage copie le jeu dans Vita3K et dure donc plus longtemps. Un dossier de jeu doit contenir le fichier `work.bin` dans `sce_sys\package`. Ce fichier contient la licence du jeu.

## Images disque PS3

Les images de disques PS3 sont souvent chiffrées. RPCS3 a alors besoin de la clé du disque. C’est un petit fichier qui porte le même nom que l’image, avec l’extension `.dkey` ou `.key`.

OrbisPro trouve la clé à l’un de ces endroits :

- à côté de l’image
- dans un dossier voisin de l’image ou de son dossier, par exemple `PS3\Keys` pour `PS3\Images\Game.iso`
- dans `System\Emulators\rpcs3\data\redump`

Les images déchiffrées et les jeux extraits n’ont pas besoin de clé.

## Packages PS4 et PS5

1. Sélectionnez un fichier `.pkg` dans l’explorateur de fichiers. OrbisPro affiche son contenu et la compatibilité du jeu avec les émulateurs.
2. Choisissez **Installer**. Le jeu apparaît dans la bibliothèque une fois l’installation terminée.

Installez d’abord le jeu, puis ses mises à jour et ses contenus additionnels.

SharpEmu installe les packages PS5. Les jeux fonctionnent ensuite aussi dans KytyPS5.

Les packages du PlayStation Store sont chiffrés pour une seule console et aucun PC ne peut les ouvrir. OrbisPro l’indique avant l’installation.

## Paramètres des émulateurs

**Paramètres > Émulateurs** affiche les paramètres de chaque émulateur, que vous pouvez ainsi modifier à la manette. OrbisPro les écrit dans les fichiers d’origine de l’émulateur et ne change que la ligne du paramètre. Fermez l’émulateur avant de modifier ses paramètres, car il enregistre ses propres valeurs quand il se ferme.

Les nouveaux paramètres utilisent la langue d’OrbisPro, si la console la connaît. Un émulateur sans paramètres les crée quand vous l’ouvrez une fois. Pour les manettes et d’autres fenêtres spéciales, choisissez la première ligne de la liste, par exemple **Ouvrir RPCS3**. L’émulateur lui-même s’ouvre alors.

Mednafen n’a pas de fenêtre de paramètres. Pendant un jeu, appuyez sur Alt+Maj+1 : il vous demande alors les touches de la manette.

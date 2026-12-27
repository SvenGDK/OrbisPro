<!-- source: 7019ce54 -->
# Bibliothèque et fichiers

## Bibliothèque

**Bibliothèque**, sur l’écran d’accueil, comporte deux parties :

| Partie | Contenu |
|---|---|
| Bibliothèque | Tout ce que vous avez ajouté : jeux PC, applications et jeux de console |
| Copies de jeux | Les jeux de console qu’OrbisPro trouve dans vos dossiers de copies |

### Ajouter des jeux PC et des applications

1. Ouvrez la bibliothèque et appuyez sur Options.
2. Choisissez **Rechercher des jeux** ou **Rechercher des applications**.
3. Sélectionnez ce que vous voulez et confirmez.

OrbisPro trouve les jeux de Steam, Epic Games, GOG, Ubisoft Connect et Xbox. Sur les lecteurs que vous sélectionnez, il parcourt aussi les dossiers `Games`, `Program Files` et `Program Files (x86)`.

S’il manque un jeu, ouvrez l’explorateur de fichiers, sélectionnez son fichier `.exe`, appuyez sur Options et choisissez **Ajouter à la bibliothèque**.

### Ajouter des jeux de console

1. Copiez vos images disque, vos ROM ou vos jeux extraits dans le dossier `Games` d’OrbisPro. Il contient un dossier pour chaque console.
2. Ouvrez **Bibliothèque > Copies de jeux**. OrbisPro lit les fichiers et affiche le titre et la console.
3. Appuyez sur Triangle (Y sur Xbox, A sur le clavier) pour ajouter un jeu à la bibliothèque et à l’écran d’accueil.

Vos jeux peuvent rester ailleurs. Dans la liste des copies de jeux, appuyez sur Options et choisissez **Ajouter un dossier de copies**.

Vous pouvez aussi démarrer une copie de jeu directement, sans l’ajouter. **Démarrer avec**, dans ses options, utilise un autre émulateur pour ce seul démarrage.

Si vous avez installé plusieurs émulateurs capables de démarrer un jeu, ouvrez ses options dans la bibliothèque et sélectionnez **Choisir l’émulateur**. Voir [Plusieurs émulateurs pour une console](emulators.md#several-emulators-for-one-console).

OrbisPro lit le contenu d’un fichier pour trouver la console. Un jeu PS2 et un jeu GameCube peuvent donc tous deux se terminer par `.iso`. Si le contenu n’est pas clair, OrbisPro vous pose la question. Pour les jeux en plusieurs fichiers, utilisez le fichier `.cue`, `.gdi` ou `.m3u`.

### Jaquettes et arrière-plans

- Jeux PC : OrbisPro contient des images pour de nombreux jeux. Les autres jeux affichent l’icône de leur programme.
- Jeux PS1 et PS2 : OrbisPro télécharge la jaquette sur Internet.
- Jeux PS3, PS4, PS5, PSP et PS Vita dans des dossiers : les images viennent du jeu.

Vous pouvez ajouter vos propres images. Donnez-leur le nom du programme ou le titre du jeu :

| Image | Dossier | Nom du fichier pour `MyGame.exe` |
|---|---|---|
| Icône | `Assets\GameIcons` | `MyGame_icon.jpg` ou `MyGame_icon.png` |
| Arrière-plan | `Assets\GameBackgrounds` | `MyGame_BG.jpg` ou `MyGame_BG.png` |

Sur l’écran d’accueil, appuyez sur F1 (L1 et R1 ensemble) pour charger les nouvelles images.

## Explorateur de fichiers

![Explorateur de fichiers](images/file-browser.jpg)

Les lecteurs et le dossier d’OrbisPro sont à gauche. Appuyez sur Gauche pour en choisir un autre.

Sélectionnez un fichier pour l’ouvrir avec la partie d’OrbisPro qui convient :

| Fichier | Ce qui se passe |
|---|---|
| Programme (`.exe`) | Il démarre |
| Image disque, ROM ou dossier de jeu | Le jeu démarre dans l’émulateur qui convient |
| Package PS4 ou PS5 (`.pkg`) | L’[installateur PKG](emulators.md#ps4-and-ps5-packages) s’ouvre |
| Vidéo ou musique | Le [lecteur multimédia](media-and-web.md#media-player) s’ouvre |
| Image | La [visionneuse d’images](media-and-web.md#picture-viewer) s’ouvre |

Le menu des options propose d’autres actions :

- **Démarrer avec** : choisissez l’émulateur pour ce seul démarrage.
- **Ajouter à la bibliothèque**, **Ajouter aux applications** et **Ajouter tous les jeux de ce dossier**.
- **Copier** et **Déplacer** : sélectionnez un ou plusieurs éléments, ouvrez le dossier de destination et choisissez **Coller**. Si un nom existe déjà, OrbisPro demande s’il doit conserver les deux fichiers ou remplacer l’ancien.
- **Supprimer** : place l’élément dans la Corbeille après confirmation.
- **Nouveau dossier** et **Informations**.
- **Ouvrir dans Windows** : utilise le programme que Windows associe au fichier.

Les éléments du même nom qui viennent de dossiers différents reçoivent un numéro : rien ne se perd. Les copies continuent en arrière-plan quand vous quittez la page. Vous les trouvez dans **Téléchargements** sur l’écran d’accueil.

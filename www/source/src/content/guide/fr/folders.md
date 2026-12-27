<!-- source: f5982af7 -->
# Dossiers et fichiers

OrbisPro garde tout dans son propre dossier.

| Dossier ou fichier | Contenu |
|---|---|
| `OrbisPro.exe` et d’autres fichiers | Le programme |
| `Apps\AppsList.json` | Vos applications |
| `Games\GamesList.json` | Vos jeux |
| `Games\PS1`, `Games\PS2` et d’autres | Emplacement de vos images disque et de vos ROM |
| `Assets\GameIcons`, `Assets\GameBackgrounds` | Images des jeux. Les jaquettes téléchargées sur Internet sont dans `Assets\GameIcons\Covers` |
| `System\Settings.ini` | Paramètres d’OrbisPro |
| `System\Folders.json` | Vos dossiers de l’écran d’accueil |
| `System\Emulators` | Émulateurs avec leurs paramètres, leurs fichiers BIOS et leurs sauvegardes |
| `System\Backgrounds` | Arrière-plans animés |
| `System\Downloads` | Téléchargements, sauf si vous avez choisi un autre dossier |
| `System\Emulators\Versions.json` | Versions des émulateurs installés par OrbisPro |
| `System\Cache` | Listes de titres de jeux, images de jeux, liens vers les jeux dont le nom contient des caractères spéciaux, et mises à jour inachevées. Vous pouvez supprimer ce dossier quand OrbisPro est fermé |
| `System\WebView2` | Cookies et autres données du navigateur Internet |
| `System\Logs` | Journaux |

## Copie de sécurité

Pour garder une copie de votre configuration, copiez ces fichiers quand OrbisPro est fermé :

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

Pour les sauvegardes et les fichiers BIOS, copiez aussi `System\Emulators`.

## Déplacer OrbisPro

Fermez OrbisPro et déplacez le dossier entier. Les éléments de la bibliothèque contiennent le chemin complet de chaque jeu. Si vos jeux se trouvent dans le dossier déplacé, ajoutez-les à nouveau.

## Fichiers endommagés

Si OrbisPro ne peut pas lire l’une de ses listes, il démarre avec une liste vide et conserve l’ancien fichier avec l’extension `.damaged`. Vous pouvez réparer ce fichier avec un éditeur de texte et lui redonner son nom d’origine.

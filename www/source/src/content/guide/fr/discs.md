<!-- source: 80309e4b -->
# Disques

Insérez un disque de jeu : OrbisPro l’affiche au début de l’écran d’accueil, avec son titre et sa console. Sélectionnez-le pour démarrer le jeu. Les options du disque permettent de l’éjecter.

| Console | Fonctionnement | Nécessaire |
|---|---|---|
| PlayStation | Démarre depuis le lecteur dans ePSXe | Fichier BIOS |
| PlayStation 2 | Démarre depuis le lecteur dans PCSX2 | Fichier BIOS |
| PlayStation 3 | Démarre depuis le lecteur dans RPCS3 | Un lecteur Blu-ray capable de lire les disques PS3, et la clé du disque dans `System\Emulators\rpcs3\data\redump` |
| Mega CD | Démarre depuis le lecteur dans Kega Fusion | Fichiers BIOS |
| PC Engine CD | OrbisPro copie le disque sur votre PC et ajoute le jeu à la bibliothèque. Seule l’ancienne version Mednafen 0.9 le démarre depuis le lecteur | `syscard3.pce` |
| Saturn | OrbisPro copie le disque sur votre PC et ajoute le jeu à la bibliothèque | Mednafen 1.21 ou plus récent, fichier BIOS |
| Dreamcast | Seuls les CD-R démarrent depuis le lecteur dans Flycast | Rien |

Pour les fichiers BIOS, voir [Émulateurs](emulators.md).

## Ce que les lecteurs de PC ne peuvent pas lire

- **Dreamcast (GD-ROM) :** un lecteur de PC ne lit que la petite partie intérieure d’un disque original. Le jeu se trouve dans la partie extérieure. Utilisez une image disque.
- **GameCube et Wii :** les lecteurs de PC ne lisent pas ces disques. Utilisez une image disque.
- **Xbox et Xbox 360 :** les lecteurs de PC ne trouvent pas le jeu sur ces disques. Utilisez une image disque.

## Copier un disque

Pour les disques Saturn et PC Engine, OrbisPro ouvre la page **Copie du disque**.

1. Confirmez la copie. OrbisPro l’enregistre dans `Games`, dans le dossier de la console.
2. Attendez la fin de la copie. Elle continue en arrière-plan quand vous quittez la page.
3. Démarrez le jeu depuis la bibliothèque. Vous n’avez plus besoin du disque.

Un disque rayé peut interrompre la copie. Nettoyez-le et réessayez.

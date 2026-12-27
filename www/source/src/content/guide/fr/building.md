<!-- source: 5fdb34b8 -->
# Compiler le code source

## Outils

- Windows 10 version 1809 ou ultérieure, 64 bits
- [SDK .NET 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- Facultatif : Visual Studio 2026 avec la charge de travail **Développement .NET Desktop**
- Uniquement pour le programme de mise à jour final : la charge de travail **Développement Desktop en C++**

## Compilation

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

Le programme se trouve dans `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`.

Le dépôt ne contient ni les arrière-plans, ni les images des jeux, ni les émulateurs. Pour tester une version compilée avec les fichiers d’une installation existante, indiquez son dossier dans la variable d’environnement `ORBISPRO_DATA` :

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## Projets

| Projet | Contenu |
|---|---|
| `OrbisPro` | L’application (C#, WPF) |
| `OrbisProUpdate` | Le programme de mise à jour pour les versions jusqu’à 0.4.1 et pour les réparations (C#, un seul fichier qui fonctionne sans .NET) |
| `LibOrbisPkg` | Bibliothèque pour les packages PS4, de [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg), LGPL-3.0. Les dates et les noms ne dépendent plus de la langue de Windows |

## Programme de mise à jour

Cette commande crée le fichier `OrbisProUpdate.exe` final :

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

OrbisPro et le programme de mise à jour partagent le code de `OrbisPro\Updates`. Tous deux comparent leur version avec `LatestBuild.txt` dans le dossier principal du dépôt et installent le fichier `Update.zip` qui se trouve à côté.

## Structure de l’application

| Dossier | Contenu |
|---|---|
| `Shell` | La fenêtre, ses pages, les boîtes de dialogue, la saisie de texte et les messages |
| `Home`, `Explorers`, `Multimedia`, `Queues`, `Dialogs`, `Settings`, `SystemSetup`, `EmulatorSetup` | Les pages |
| `Controls`, `Themes` | Contrôles et styles communs |
| `Input` | Manettes et icônes des touches |
| `Emulators` | Une classe pour chaque émulateur : dossiers, types de fichiers, ligne de commande, vérification du BIOS et emplacement de sa dernière version |
| `Updates` | Télécharge, vérifie et installe les nouvelles versions. Fait aussi partie du programme de mise à jour |
| `Services` | Tout ce qui n’a pas d’interface : bibliothèque, images disque, recherche de jeux, sessions, réseau, son |
| `Tasks` | Téléchargements, copies et installations en arrière-plan |
| `Config` | Éditeurs pour les fichiers de paramètres INI, TOML, YAML, JSON et autres |
| `Localization` | Textes dans toutes les langues, polices et sens d’écriture |
| `Typing` | Touches du clavier à l’écran, et règles pour le coréen, le japonais et le chinois |

Quelques règles qui gardent le code simple :

- Il y a une seule fenêtre. Chaque page dérive de `OrbisPage` et reçoit ses touches avec `OnButton`. Le clavier, la souris et les manettes arrivent tous sous la forme de `PadButton`.
- Les tâches lentes s’exécutent en arrière-plan. Une tâche qui dure plus de quelques secondes dérive de `BackgroundTask`.
- Les textes vont dans `Localization`, pas dans le code.
- Les avertissements comptent comme des erreurs.

## Ajouter une langue

`xx` représente le code de la langue, par exemple `fr` ou `pt-BR`.

1. Copiez `OrbisPro\Localization\Strings.resx` sous le nom `Strings.xx.resx` et traduisez les valeurs. Conservez les espaces réservés comme `{0}`.
2. Copiez `OrbisPro\Localization\Options.resx` sous le nom `Options.xx.resx`. Ce fichier contient les textes des paramètres des émulateurs. Le texte anglais est la clé. Un mot placé après `|` ne fait qu’expliquer la clé : ne le reprenez pas dans la traduction.
3. Copiez `OrbisProUpdate\Texts\en.txt` sous le nom `xx.txt` et traduisez les textes du programme de mise à jour.
4. Ajoutez le code à `LanguageCodes.cs`, le nom de la langue à la liste `Languages` dans `Loc.cs`, et le code à `SatelliteResourceLanguages` dans `OrbisPro.csproj`.
5. Ajoutez les touches du clavier à l’écran à `Typing\KeyboardLayout.cs`, et le numéro que les consoles utilisent pour cette langue à `Emulators\ConsoleLanguage.cs`.

Quand un texte manque, le texte anglais s’affiche. Les langues écrites de droite à gauche ne demandent rien de plus : la fenêtre inverse elle-même ses pages.

## Modifier les paramètres des émulateurs

Les pages des paramètres des émulateurs viennent des fichiers JSON de `Settings\Definitions`. Chaque entrée indique la section et la clé dans le fichier de paramètres de l’émulateur :

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

Les textes sont en anglais. Leurs traductions se trouvent dans les fichiers `Options` du dossier `Localization`.

| Type | Signification |
|---|---|
| `bool` | Activé ou désactivé |
| `choice` | Une liste de valeurs sous `choices` |
| `number` | Un nombre avec `min`, `max` et `step` |
| `text` | Texte libre |
| `files` | L’un des fichiers de `folder` qui correspondent à `pattern` |
| `folder` | Un dossier que l’utilisateur sélectionne |

## Ajouter un émulateur

1. Dérivez une classe de `Emulator` dans le dossier `Emulators`. Elle indique le dossier, le programme, les consoles, les types de fichiers et la source des téléchargements, et elle crée la ligne de commande.
2. Ajoutez-la à `EmulatorCatalog`.
3. Pour ses paramètres, ajoutez un fichier à `Settings\Definitions` et une entrée dans `EmulatorSettings.cs`.

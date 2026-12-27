# Website of OrbisPro

The folder `www` contains the finished website. This folder contains its source. The website uses [Astro](https://astro.build) and TypeScript.

## Publish

GitHub publishes the folder `www` at https://svengdk.github.io/OrbisPro/ after every push to `main`. The file `.github/workflows/website.yml` does this.

GitHub needs one setting for it: open **Settings > Pages** in the repository and choose **GitHub Actions** under **Source**. Do this before the first push. If you did it later, open **Actions > Website** and choose **Run workflow**.

## Change

You need [Node.js](https://nodejs.org) 24 or later.

```
cd www/source
npm install
npm run dev
```

The last command shows the website at `http://localhost:4321` and updates it while you work.

```
npm run build
```

This command checks the project and all internal links, and writes the finished website into `www`. Run it after every change, then commit the complete folder `www`.

| Content | Place |
|---|---|
| Texts of the pages | `src/i18n`, one file for each language |
| Guide in English | `docs` in the main folder of the repository |
| Guide in all other languages | `src/content/guide`, one folder for each language |
| Version of OrbisPro | `LatestBuild.txt` in the main folder |
| Changes of the current version | `Changelog v... - v....md` in the main folder, translations in `src/content/changes` |
| Older versions | `src/data/history.ts`, their texts in `src/i18n` under `changelog` |
| Games on the home page | `src/data/tour.ts`, their pictures in `src/assets/covers` and `src/assets/scenes` |
| Consoles and emulators | `src/data/consoles.ts` |
| Screenshots | `src/assets/shots`, one folder for each language |
| Picture for the GitHub page of the project | `artwork/github-social-preview.png` |

## New version of OrbisPro

1. Add the previous version to `src/data/history.ts`, and its text to every file in `src/i18n`.
2. Translate the new list of changes in `src/content/changes`. Without a translation, the page shows the English text.
3. Run `npm run build`.

The page **Download** reads the files of the latest release from GitHub, so it needs no change.

## Translations

Every translation begins with a number, for example `<!-- source: a655155d -->`. It stands for the English text at the time of the translation. When the English text changes, the build names the translation and the new number. Update the translation, then the number.

All languages use the anchors of the English pages, for example `guide/emulators/#bios-files`. A translation needs the same headings in the same order. The build stops when one is missing.

## Add a language

`xx` stands for the language code, for example `cs`.

1. Copy `src/i18n/en.ts` to `xx.ts`, translate the texts, and add the file to `src/i18n/index.ts`. For languages that run from right to left, set `direction` to `rtl`.
2. Translate the guide into `src/content/guide/xx`, and the files in `src/content/changes`, `credits` and `privacy`.
3. Add the screenshots to `src/assets/shots/xx`, and the picture for social networks `public/social/orbispro-xx.png`.
4. Run `npm run build`.

## Other address

Change `address` in `src/site.ts` and run `npm run build`. For an own domain, also enter it under **Settings > Pages**.

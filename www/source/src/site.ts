import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';

/** Public address of the website. Change it here when the website moves, then run "npm run build". */
export const address = 'https://svengdk.github.io/OrbisPro/';

export const repository = 'https://github.com/SvenGDK/OrbisPro';
export const releases = `${repository}/releases`;
export const latestRelease = `${releases}/latest`;
export const issues = `${repository}/issues`;
export const updater = `${repository}/raw/main/OrbisProUpdate.exe`;
export const runtime = 'https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe';

/** Main folder of the repository. It contains the documentation and the version file. */
export const repositoryFolder = findRepository(process.cwd());

/** Newest version of OrbisPro. The program reads the same file when it searches for updates. */
export const version = readFileSync(join(repositoryFolder, 'LatestBuild.txt'), 'utf8').trim();

function findRepository(folder: string): string {
  if (existsSync(join(folder, 'LatestBuild.txt'))) return folder;
  const parent = dirname(folder);
  if (parent === folder) throw new Error('LatestBuild.txt was not found. The website has to be inside of the OrbisPro repository.');
  return findRepository(parent);
}

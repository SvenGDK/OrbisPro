/**
 * Copies the finished website from "dist" to the folder "www", which GitHub publishes.
 * published.json lists these files, so the next build can remove old ones without touching anything else.
 */
import { existsSync, mkdirSync, readdirSync, readFileSync, rmdirSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';

const source = dirname(import.meta.dirname);
const finished = join(source, 'dist');
const target = dirname(source);
const list = join(source, 'published.json');

const before: readonly string[] = existsSync(list) ? JSON.parse(readFileSync(list, 'utf8')) : [];
const files = readdirSync(finished, { recursive: true, withFileTypes: true })
  .filter((entry) => entry.isFile())
  .map((entry) => join(entry.parentPath, entry.name).slice(finished.length + 1).replaceAll('\\', '/'))
  .sort();
if (files.some((file) => file.startsWith('source/'))) throw new Error('The website must not contain a page named "source".');

const old = before.filter((file) => !files.includes(file));
for (const file of old) {
  rmSync(join(target, file), { force: true });
  for (let folder = dirname(file); folder !== '.' && existsSync(join(target, folder)) && readdirSync(join(target, folder)).length === 0; folder = dirname(folder)) {
    rmdirSync(join(target, folder));
  }
}

let changed = 0;
for (const file of files) {
  const content = readFileSync(join(finished, file));
  const path = join(target, file);
  if (existsSync(path) && readFileSync(path).equals(content)) continue;
  mkdirSync(dirname(path), { recursive: true });
  writeFileSync(path, content);
  changed++;
}
writeFileSync(list, `${JSON.stringify(files, null, 2)}\n`);
console.log(`The website is ready in ${target}: ${files.length} files, ${changed} new or changed, ${old.length} removed.`);

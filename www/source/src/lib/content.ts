import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { texts, type Language } from '../i18n/index.ts';
import { issues, repository, repositoryFolder, version } from '../site.ts';
import { versionOf } from './guide.ts';
import type { Links } from './links.ts';
import { anchorsOf, render, type Document } from './markdown.ts';

const contentFolder = join(repositoryFolder, 'www/source/src/content');
const read = (path: string): string => readFileSync(path, 'utf8').replaceAll('\r\n', '\n').replace(/^\uFEFF/, '');

function options(language: Language, links: Links) {
  return {
    headingLink: texts(language).guide.link,
    isRightToLeft: links.isRightToLeft,
    link: (href: string): string => {
      if (/^(https?:|#)/.test(href)) return href;
      // The list of changes links to the documentation in the repository.
      const topic = /^docs\/([\w-]+)\.md(#.*)?$/.exec(href);
      if (topic) return links.to(`guide/${topic[1]}/${topic[2] ?? ''}`);
      // Files such as licenses exist once for all languages.
      return /\.\w+$/.test(href) ? links.file(href) : links.to(href);
    },
  };
}

/** Text page such as "privacy" from the folder "content". */
export async function readText(name: string, language: Language, links: Links): Promise<Document> {
  const file = (code: Language): string => read(join(contentFolder, name, `${code}.md`));
  return render(file(language), { ...options(language, links), anchors: await anchorsOf(file('en')) });
}

export interface Changes extends Document {
  readonly isEnglish: boolean;
  /** The file on GitHub. */
  readonly source: string;
}

/** Changes of the current version. The English file lies in the main folder of the repository, where the program reads it too. */
export async function readChanges(language: Language, links: Links): Promise<Changes> {
  const name = readdirSync(repositoryFolder).find((file) => file.startsWith('Changelog v') && file.endsWith(` - v${version}.md`));
  if (!name) throw new Error(`The main folder contains no "Changelog v... - v${version}.md".`);

  const english = read(join(repositoryFolder, name));
  const file = join(contentFolder, 'changes', `${language}.md`);
  const translation = language !== 'en' && existsSync(file) ? read(file) : undefined;
  // A translation of an older version would be wrong here.
  const isCurrent = translation !== undefined && /<!-- source: (\w+) -->/.exec(translation)?.[1] === versionOf(english);
  if (translation !== undefined && !isCurrent) console.warn(`[changes] The ${language} translation does not belong to "${name}" (${versionOf(english)}). The page shows the English text.`);

  const [first = '', ...rest] = (isCurrent ? translation : english)
    .replace(/<!--[\s\S]*?-->/g, '')
    // "(#14)" leads to the report on GitHub.
    .replace(/(?<=[( ])#(\d+)/g, `[#$1](${issues}/$1)`)
    .trimStart()
    .split('\n');
  const document = await render([first, ...rest.map((line) => line.replace(/^# /, '## '))].join('\n'), options(language, links));
  return { ...document, isEnglish: !isCurrent && language !== 'en', source: `${repository}/blob/main/${encodeURIComponent(name)}` };
}

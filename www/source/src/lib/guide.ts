import { createHash } from 'node:crypto';
import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import type { Topic } from '../data/guide.ts';
import { texts, type Language } from '../i18n/index.ts';
import { repository, repositoryFolder } from '../site.ts';
import type { Links } from './links.ts';
import { anchorsOf, render, type Document } from './markdown.ts';
import { createPicture, shot } from './pictures.ts';

/** Pictures of the folder "docs/images" and the screenshots that replace them on the website. */
const screenshots: Readonly<Record<string, string>> = {
  'home.jpg': 'home',
  'file-browser.jpg': 'file-browser',
  'emulator-settings.jpg': 'emulator-settings',
  'emulators.jpg': 'emulators',
  'gamepad-test.jpg': 'gamepad-test',
};

export interface GuidePage extends Document {
  /** True when the translation is missing and the English text is shown. */
  readonly isEnglish: boolean;
  /** File in the repository, for the link to its editor. */
  readonly file: string;
}

const read = (path: string): string => readFileSync(path, 'utf8').replaceAll('\r\n', '\n').replace(/^\uFEFF/, '');

/** Number that a translation contains, so the build can tell when the English page has changed since then. */
export const versionOf = (text: string): string => createHash('sha256').update(text).digest('hex').slice(0, 8);

/** Reads a topic. English comes from the documentation of the repository, translations from "content/guide". */
export async function readTopic(topic: Topic, language: Language, links: Links): Promise<GuidePage> {
  const englishFile = `docs/${topic}.md`;
  const english = read(join(repositoryFolder, englishFile));
  const file = `www/source/src/content/guide/${language}/${topic}.md`;
  const isEnglish = language === 'en' || !existsSync(join(repositoryFolder, file));
  const source = isEnglish ? english : read(join(repositoryFolder, file));

  const made = /<!-- source: (\w+) -->/.exec(source)?.[1];
  if (!isEnglish && made !== versionOf(english)) console.warn(`[guide] ${file} is older than ${englishFile} (${versionOf(english)}).`);

  const t = texts(language);
  const anchors = await anchorsOf(english);
  const document = await render(source, {
    headingLink: t.guide.link,
    isRightToLeft: links.isRightToLeft,
    anchors,
    link: (href) => translate(href, links),
    picture: async (href, text) => {
      const name = screenshots[href.split('/').at(-1) ?? ''];
      if (!name) throw new Error(`${englishFile} contains the unknown picture ${href}. Add it to src/lib/guide.ts.`);
      const picture = await createPicture(shot(language, name));
      return `<figure class="screen"><picture><source type="image/avif" srcset="${picture.sources}" sizes="(min-width: 1200px) 760px, 92vw"><img src="${picture.fallback}" width="${picture.width}" height="${picture.height}" alt="${text}" loading="lazy" decoding="async"></picture></figure>\n`;
    },
  });
  if (document.headings.length !== anchors.length) throw new Error(`${file} has ${document.headings.length} headings, but ${englishFile} has ${anchors.length}.`);
  return { ...document, isEnglish: isEnglish && language !== 'en', file: isEnglish ? englishFile : file };
}

/** "emulators.md#bios-files" leads to the page of the website, other files lead to GitHub. */
function translate(href: string, links: Links): string {
  if (/^(https?:|#)/.test(href)) return href;
  const [file = '', anchor] = href.split('#', 2);
  const hash = anchor === undefined ? '' : `#${decodeURIComponent(anchor)}`;
  if (file === 'README.md') return links.to('guide/');
  if (/^[\w-]+\.md$/.test(file)) return links.to(`guide/${file.slice(0, -3)}/${hash}`);
  return `${repository}/blob/main/${file.replace(/^\.\.\//, '')}${hash}`;
}

import { address } from '../site.ts';
import { defaultLanguage, languages, texts, type Language } from '../i18n/index.ts';

/** Address of a page from the main folder of the website: "features/" becomes "de/features/" in German. */
export const pathOf = (language: Language, page: string): string =>
  (language === defaultLanguage ? '' : `${language}/`) + page;

/** Complete address, for search engines and social networks. */
export const absolute = (path: string): string => new URL(path, address).href;

/**
 * Address from one page to another without the main folder, so the website works at every address.
 * @param from Path of the current page, for example "/de/guide/controls/".
 * @param to Target from the main folder, for example "de/guide/emulators/#bios-dateien".
 */
export function relative(from: string, to: string): string {
  const [target = '', anchor] = to.split('#', 2);
  const hash = anchor === undefined ? '' : `#${anchor}`;
  const start = from.split('/').filter(Boolean);
  const end = target.split('/').filter(Boolean);
  const isFile = target !== '' && !target.endsWith('/');

  let same = 0;
  while (same < start.length && same < end.length - (isFile ? 1 : 0) && start[same] === end[same]) same++;
  if (same === start.length && same === end.length) return hash || './';

  const rest = end.slice(same).join('/');
  return ('../'.repeat(start.length - same) + rest + (rest && !isFile ? '/' : '') || './') + hash;
}

/** Everything a page needs to link to other pages in its language. */
export function linksFor(url: URL, language: Language) {
  const from = url.pathname;
  const root = pathOf(language, '');
  const page = from.slice(1 + root.length);
  return {
    /** Page without its language, for example "guide/controls/". */
    page,
    path: from.slice(1),
    isRightToLeft: texts(language).language.direction === 'rtl',
    to: (target: string): string => (target.startsWith('#') ? target : relative(from, root + target)),
    file: (target: string): string => relative(from, target),
    /** The same page in all languages. */
    versions: languages.map((code) => ({ code, href: relative(from, pathOf(code, page)), absolute: absolute(pathOf(code, page)) })),
  };
}

export type Links = ReturnType<typeof linksFor>;

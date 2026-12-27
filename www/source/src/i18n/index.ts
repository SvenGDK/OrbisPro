import { isolate } from '../lib/mixed.ts';
import { ar } from './ar.ts';
import { de } from './de.ts';
import { en, type Dictionary } from './en.ts';
import { es419 } from './es-419.ts';
import { es } from './es.ts';
import { fr } from './fr.ts';
import { he } from './he.ts';
import { it } from './it.ts';
import { ja } from './ja.ts';
import { ko } from './ko.ts';
import { nl } from './nl.ts';
import { pl } from './pl.ts';
import { ptBR } from './pt-BR.ts';
import { ptPT } from './pt-PT.ts';
import { ru } from './ru.ts';
import { tr } from './tr.ts';
import { zhHans } from './zh-Hans.ts';
import { zhHant } from './zh-Hant.ts';

export type { Dictionary };

/** The order is that of the language menu. */
const dictionaries = {
  en,
  de,
  es,
  'es-419': es419,
  fr,
  it,
  nl,
  pl,
  'pt-BR': ptBR,
  'pt-PT': ptPT,
  tr,
  ru,
  he,
  ar,
  ja,
  ko,
  'zh-Hans': zhHans,
  'zh-Hant': zhHant,
} satisfies Record<string, Dictionary>;

export type Language = keyof typeof dictionaries;

/** Entries that no visitor reads. */
const names: ReadonlySet<string> = new Set(['id', 'shot', 'href', 'code', 'region', 'direction']);

/** English is at the main address, the others are in their own folder. */
export const defaultLanguage: Language = 'en';
export const languages = Object.keys(dictionaries) as readonly Language[];

const prepared = new Map<Language, Dictionary>();

/** Texts of a language. In those that run from right to left, English parts keep their order. */
export function texts(language: Language): Dictionary {
  const dictionary: Dictionary = dictionaries[language];
  if (dictionary.language.direction !== 'rtl') return dictionary;

  const found = prepared.get(language) ?? (protect(dictionary) as Dictionary);
  prepared.set(language, found);
  return found;
}

/** Texts with links or code are protected when they become HTML. */
function protect(value: unknown): unknown {
  if (typeof value === 'string') return /[[\]`*]/.test(value) ? value : isolate(value);
  if (Array.isArray(value)) return value.map(protect);
  return Object.fromEntries(Object.entries(value as object).map(([key, entry]) => [key, names.has(key) ? (entry as unknown) : protect(entry)]));
}

/** Fills the places {0}, {1} and so on. */
export const fill = (text: string, ...values: readonly (string | number)[]): string =>
  text.replace(/\{(\d)\}/g, (place, index: string) => String(values[Number(index)] ?? place));

/** Creates the same page in every language. */
export const languagePaths = () =>
  languages.map((language) => ({ params: { language: language === defaultLanguage ? undefined : language }, props: { language } }));

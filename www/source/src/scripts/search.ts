/** Search in all pages of one language. The index loads when the search opens for the first time. */

interface IndexedPage {
  /** Address from the main folder of the language. */
  readonly p: string;
  readonly t: string;
  /** Anchor, heading and text of each part. */
  readonly s: readonly (readonly [string, string, string])[];
}

interface Part {
  readonly href: string;
  readonly page: string;
  readonly title: string;
  readonly text: string;
  readonly normalPage: string;
  readonly normalTitle: string;
  readonly normalText: string;
}

const MAXIMUM = 20;
const AROUND = 70;

const dialog = document.querySelector<HTMLDialogElement>('#search')!;
const input = dialog.querySelector('input')!;
const state = dialog.querySelector<HTMLElement>('.search-state')!;
const list = dialog.querySelector<HTMLElement>('.search-results')!;
let parts: Promise<readonly Part[]> | undefined;

/** Removes accents character by character, so positions stay the same: "Ё" and "é" become "е" and "e". */
const normal = (text: string): string =>
  Array.from(text, (character) => character.normalize('NFD')[0]?.toLowerCase()[0] ?? character).join('');

async function load(): Promise<readonly Part[]> {
  const answer = await fetch(dialog.dataset['index']!);
  if (!answer.ok) throw new Error(String(answer.status));
  const pages = (await answer.json()) as readonly IndexedPage[];
  return pages.flatMap(({ p, t, s }) =>
    s.map(([id, title, text]) => ({
      href: `${dialog.dataset['root']}${p}${id ? `#${id}` : ''}`,
      page: t,
      title,
      text,
      normalPage: normal(t),
      normalTitle: normal(title),
      normalText: normal(text),
    })),
  );
}

/** Pattern for a term. A hyphen may be missing, so "wifi" also finds "Wi-Fi". */
const patternOf = (term: string): RegExp => new RegExp(Array.from(term, (character) => character.replace(/[$()*+./?[\\\]^{|}]/, '\\$&')).join('-?'), 'gu');

/** Words that begin with the term count more than words that only contain it. */
function rate(text: string, term: RegExp, startValue: number, insideValue: number): number {
  let value = 0;
  for (const { index } of text.matchAll(term)) {
    if (index === 0 || !/[\p{L}\p{N}]/u.test(text[index - 1]!)) return startValue;
    value = insideValue;
  }
  return value;
}

function find(all: readonly Part[], terms: readonly RegExp[]): Part[] {
  return all
    .map((part) => {
      let points = 0;
      for (const term of terms) {
        const found = rate(part.normalTitle, term, 12, 5) + rate(part.normalPage, term, 6, 2) + rate(part.normalText, term, 3, 1);
        if (found === 0) return { part, points: 0 };
        points += found;
      }
      return { part, points };
    })
    .filter(({ points }) => points > 0)
    .sort((a, b) => b.points - a.points)
    .slice(0, MAXIMUM)
    .map(({ part }) => part);
}

/** Text with marked terms. */
function marked(text: string, terms: readonly RegExp[]): DocumentFragment {
  const plain = normal(text);
  const places = terms
    .flatMap((term) => [...plain.matchAll(term)].map(({ index, 0: { length } }) => ({ start: index, end: index + length })))
    .sort((a, b) => a.start - b.start || b.end - a.end);

  const fragment = document.createDocumentFragment();
  let done = 0;
  for (const { start, end } of places) {
    if (start < done) continue;
    const mark = document.createElement('mark');
    mark.textContent = text.slice(start, end);
    fragment.append(text.slice(done, start), mark);
    done = end;
  }
  fragment.append(text.slice(done));
  return fragment;
}

function excerpt({ text, normalText }: Part, terms: readonly RegExp[]): string {
  const middle = Math.min(...terms.map((term) => normalText.search(term)).map((position) => (position < 0 ? Infinity : position)));
  const start = middle <= AROUND || middle === Infinity ? 0 : text.indexOf(' ', middle - AROUND) + 1;
  const last = (middle === Infinity ? 0 : middle) + AROUND * 2;
  const end = last >= text.length ? text.length : text.lastIndexOf(' ', last);
  return `${start > 0 ? '… ' : ''}${text.slice(start, end)}${end < text.length ? ' …' : ''}`;
}

async function show(): Promise<void> {
  const query = input.value;
  const words = normal(query).split(/\s+/).filter(Boolean);
  if (words.join('').length < 2) {
    list.replaceChildren();
    state.textContent = dialog.dataset['hint']!;
    return;
  }

  let all: readonly Part[];
  try {
    all = await (parts ??= load());
  } catch {
    parts = undefined;
    state.textContent = dialog.dataset['failed']!;
    return;
  }
  if (query !== input.value) return;

  const terms = words.map(patternOf);
  const results = find(all, terms);
  state.textContent = results.length > 0 ? dialog.dataset['results']!.replace('{0}', String(results.length)) : dialog.dataset['empty']!;
  list.replaceChildren(
    ...results.map((part) => {
      const link = document.createElement('a');
      link.href = part.href;
      const title = document.createElement('b');
      title.append(marked(part.title, terms));
      link.append(title);
      if (part.title !== part.page) {
        const page = document.createElement('small');
        page.textContent = `  ${part.page}`;
        link.append(page);
      }
      const text = document.createElement('p');
      text.append(marked(excerpt(part, terms), terms));
      link.append(text);
      link.addEventListener('click', () => dialog.close());
      const item = document.createElement('li');
      item.append(link);
      return item;
    }),
  );
}

input.addEventListener('input', () => void show());
dialog.querySelector('form')!.addEventListener('submit', (event) => {
  event.preventDefault();
  list.querySelector('a')?.click();
});
dialog.querySelector('[data-close]')!.addEventListener('click', () => dialog.close());
dialog.addEventListener('click', (event) => {
  if (event.target === dialog) dialog.close();
});
dialog.addEventListener('keydown', (event) => {
  if (event.key !== 'ArrowDown' && event.key !== 'ArrowUp') return;
  const links = [...list.querySelectorAll('a')];
  const index = links.indexOf(document.activeElement as HTMLAnchorElement) + (event.key === 'ArrowDown' ? 1 : -1);
  event.preventDefault();
  if (index < 0) input.focus();
  else links[index]?.focus();
});

export function open(): void {
  if (!dialog.open) dialog.showModal();
  input.select();
  parts ??= load();
  parts.catch(() => (parts = undefined));
}

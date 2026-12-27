/** Small functions of every page: colors, header, search, language note and use without internet. */
import { symbol } from './symbol.ts';

const page = document.documentElement;

for (const element of document.querySelectorAll<HTMLElement>('[data-needs-script], [data-search]')) element.hidden = false;

/* ---------- Light and dark ---------- */

const choices = document.querySelectorAll<HTMLButtonElement>('[data-theme-choice]');

function showTheme(): void {
  const chosen = page.dataset['theme'] ?? '';
  for (const button of choices) button.setAttribute('aria-pressed', String(button.dataset['themeChoice'] === chosen));

  // The browser colors its own bars like the page.
  for (const meta of document.querySelectorAll<HTMLMetaElement>('meta[name="theme-color"]')) {
    const isLight = chosen === '' ? meta.media.includes('light') : chosen === 'light';
    meta.content = isLight ? '#f4f6fc' : '#090b16';
  }
}

for (const button of choices) {
  button.addEventListener('click', () => {
    const theme = button.dataset['themeChoice'] ?? '';
    if (theme) page.dataset['theme'] = theme;
    else delete page.dataset['theme'];
    remember('theme', theme);
    showTheme();
    button.closest<HTMLElement>('[popover]')?.hidePopover();
  });
}
showTheme();

/** Some browsers do not allow to store anything in private windows. */
function remember(key: string, value: string): void {
  try {
    if (value) localStorage.setItem(key, value);
    else localStorage.removeItem(key);
  } catch {
    // The choice is only valid for this page then.
  }
}

function recall(key: string): string | null {
  try {
    return localStorage.getItem(key);
  } catch {
    return null;
  }
}

/* ---------- Header on a picture ---------- */

const header = document.querySelector<HTMLElement>('.site-header.on-picture');
if (header) {
  const update = (): void => void header.classList.toggle('solid', scrollY > 12);
  addEventListener('scroll', update, { passive: true });
  update();
}

/* ---------- Search ---------- */

async function openSearch(): Promise<void> {
  const { open } = await import('./search.ts');
  open();
}

for (const button of document.querySelectorAll('[data-search]')) button.addEventListener('click', openSearch);
addEventListener('keydown', (event) => {
  const isTyping = event.target instanceof HTMLElement && event.target.closest('input, textarea, select, [contenteditable]') !== null;
  const isShortcut = (event.key.toLowerCase() === 'k' && (event.ctrlKey || event.metaKey)) || (event.key === '/' && !isTyping && !event.ctrlKey && !event.altKey);
  if (!isShortcut || document.querySelector('dialog[open]')) return;
  event.preventDefault();
  void openSearch();
});

/* ---------- Language ---------- */

const GLOBE = 'M3.5 12a8.5 8.5 0 1 0 17 0a8.500 8.500 0 1 0-17 0h17M12 3.500c3.200 3 3.200 14 0 17c-3.200-3-3.200-14 0-17z';
const CLOUD = 'M7 18a4 4 0 0 1-.5-8a6 6 0 0 1 11.300 1.500a3.300 3.300 0 0 1 .200 6.500zM4 4l16 16';

// Offers the language of the visitor once. Search engines always see the page they asked for.
const versions = [...document.querySelectorAll<HTMLAnchorElement>('#language-menu a[data-language]')];
for (const link of document.querySelectorAll<HTMLAnchorElement>('a[data-language]')) {
  link.addEventListener('click', () => remember('language', link.dataset['language'] ?? ''));
}
if (!recall('language')) {
  const best = navigator.languages.map((code) => versions.find((link) => link.dataset['language'] === languageFor(code))).find((link) => link !== undefined);
  if (best && best.dataset['language'] !== page.lang) offer(best);
}

/** The version for a language of the browser. Spanish, Portuguese and Chinese have two variants. */
function languageFor(code: string): string {
  const [language = '', ...rest] = code.toLowerCase().split('-');
  const region = rest.at(-1) ?? '';
  switch (language) {
    case 'es':
      return region === '' || region === 'es' ? 'es' : 'es-419';
    case 'pt':
      return region === '' || region === 'br' ? 'pt-BR' : 'pt-PT';
    case 'zh':
      return rest.includes('hant') || (!rest.includes('hans') && ['tw', 'hk', 'mo'].includes(region)) ? 'zh-Hant' : 'zh-Hans';
    case 'iw':
      return 'he';
    default:
      return language;
  }
}

function offer(link: HTMLAnchorElement): void {
  const target = document.createElement('a');
  target.href = link.href;
  target.textContent = link.dataset['available'] ?? link.textContent;
  target.addEventListener('click', () => remember('language', link.lang));
  const close = document.createElement('button');
  close.type = 'button';
  close.className = 'round';
  close.setAttribute('aria-label', link.dataset['close'] ?? '');
  close.append(symbol('M6 6l12 12M18 6L6 18'));
  const note = toast(GLOBE, target, close);
  note.lang = link.lang;
  note.dir = 'auto';
  close.addEventListener('click', () => {
    remember('language', page.lang);
    note.remove();
  });
}

/** Message in the style of OrbisPro: a white field with a blue symbol. */
function toast(picture: string, ...content: Node[]): HTMLElement {
  const note = document.createElement('div');
  note.className = 'toast';
  const field = document.createElement('span');
  field.className = 'toast-symbol';
  field.append(symbol(picture));
  note.append(field, ...content);
  document.body.append(note);
  return note;
}

/* ---------- Use without internet ---------- */

const root = document.body.dataset['root'] || './';
const { connection } = navigator as Navigator & { readonly connection?: { readonly saveData?: boolean } };
if (import.meta.env.PROD && 'serviceWorker' in navigator && !connection?.saveData) {
  addEventListener('load', () => {
    navigator.serviceWorker.register(`${root}sw.js`, { scope: root }).catch(() => undefined);
  });
}

let offlineNote: HTMLElement | undefined;

function showOffline(): void {
  offlineNote?.remove();
  offlineNote = undefined;
  if (navigator.onLine) return;
  const text = document.createElement('p');
  text.setAttribute('role', 'status');
  text.textContent = document.body.dataset['offline'] ?? '';
  offlineNote = toast(CLOUD, text);
}
addEventListener('online', showOffline);
addEventListener('offline', showOffline);
showOffline();

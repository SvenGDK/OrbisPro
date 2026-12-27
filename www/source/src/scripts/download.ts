/** Shows the files of the newest release, and whether OrbisPro runs on this device. */
import { symbol } from './symbol.ts';

interface Release {
  readonly name: string;
  readonly published_at: string;
  readonly assets: readonly { readonly name: string; readonly size: number; readonly browser_download_url: string }[];
}

const API = 'https://api.github.com/repos/SvenGDK/OrbisPro/releases/latest';
const VERSION_FILE = 'https://raw.githubusercontent.com/SvenGDK/OrbisPro/main/LatestBuild.txt';
/** Older packages need another version of .NET, which the updater replaces. */
const FIRST_WITH_NET_11 = '0.5.0';

const language = document.documentElement.lang;
const area = document.querySelector<HTMLElement>('[data-files]')!;
const list = area.querySelector<HTMLElement>('.file-list')!;
const state = area.querySelector<HTMLElement>('.file-state')!;

const fill = (text: string, ...values: string[]): string => text.replace(/\{(\d)\}/g, (_, index: string) => values[Number(index)] ?? '');

function sizeOf(bytes: number): string {
  const units = ['kilobyte', 'megabyte', 'gigabyte'] as const;
  let value = bytes / 1000;
  let unit = 0;
  while (value >= 1000 && unit < units.length - 1) {
    value /= 1000;
    unit++;
  }
  return new Intl.NumberFormat(language, { style: 'unit', unit: units[unit]!, maximumFractionDigits: value < 10 ? 2 : 0 }).format(value);
}

/** Negative when the first version is older. */
function compare(first: string, second: string): number {
  const [a, b] = [first, second].map((version) => version.split('.').map(Number)) as [number[], number[]];
  for (let i = 0; i < 3; i++) if ((a[i] ?? 0) !== (b[i] ?? 0)) return (a[i] ?? 0) - (b[i] ?? 0);
  return 0;
}

async function read(address: string): Promise<Response> {
  const answer = await fetch(address, { signal: AbortSignal.timeout(12000) });
  if (!answer.ok) throw new Error(String(answer.status));
  return answer;
}

/** Newest version of OrbisPro. The file can be newer than this website. */
async function readVersion(): Promise<string> {
  const known = area.dataset['version']!;
  try {
    const text = (await (await read(VERSION_FILE)).text()).trim();
    return /^\d+(\.\d+){1,3}$/.test(text) && compare(text, known) > 0 ? text : known;
  } catch {
    return known;
  }
}

function showFiles({ name, published_at: published, assets }: Release): string | undefined {
  // The page of a release can also contain files that are not part of the package.
  const files = assets.filter((file) => file.name.startsWith('OrbisPro')).sort((a, b) => a.name.localeCompare(b.name, 'en', { numeric: true }));
  if (files.length === 0) throw new Error('no files');

  list.replaceChildren(
    ...files.map((file) => {
      const link = document.createElement('a');
      link.href = file.browser_download_url;
      const title = document.createElement('b');
      title.textContent = file.name;
      const size = document.createElement('span');
      size.textContent = sizeOf(file.size);
      link.append(symbol('M12 4v11M7 10.500l5 5 5-5M5 20h14'), title, size);
      link.addEventListener('click', () => {
        link.classList.add('done');
        link.querySelector('path')!.setAttribute('d', 'M5 12.500l4.500 4.500L19 7.500');
      });
      const item = document.createElement('li');
      item.append(link);
      return item;
    }),
  );
  list.hidden = false;

  const date = new Intl.DateTimeFormat(language, { dateStyle: 'long' }).format(new Date(published));
  const total = files.reduce((sum, file) => sum + file.size, 0);
  state.textContent = `${fill(area.dataset['list']!, name, date)} · ${fill(area.dataset['total']!, sizeOf(total))}`;
  return files.map((file) => /v?(\d+\.\d+(?:\.\d+)?)/.exec(file.name)?.[1]).find((version) => version !== undefined);
}

/** The complete package is often older than the newest version, because updates come separately. */
function showOlder(packed: string, newest: string): void {
  if (compare(packed, newest) >= 0) return;
  const note = area.querySelector<HTMLElement>('[data-older]')!;
  note.querySelector('h3')!.textContent = fill(note.dataset['title']!, packed, newest);
  const text = note.querySelector('p')!;
  if (compare(packed, FIRST_WITH_NET_11) >= 0) {
    text.textContent = note.dataset['text']!;
  } else {
    const [before = '', name = '', after = ''] = note.dataset['legacy']!.split(/\[([^\]]+)\]\(\{0\}\)/);
    const link = document.createElement('a');
    link.href = area.dataset['updater']!;
    link.textContent = name;
    text.replaceChildren(before, link, fill(after, '', newest));
  }
  note.hidden = false;
}

async function start(): Promise<void> {
  try {
    const [release, newest] = await Promise.all([read(API).then((answer) => answer.json() as Promise<Release>), readVersion()]);
    const packed = showFiles(release);
    if (packed) showOlder(packed, newest);
  } catch {
    list.hidden = true;
    state.textContent = area.dataset['failed']!;
  } finally {
    state.classList.remove('loading');
  }
}

/* ---------- This device ---------- */

interface ClientHints {
  getHighEntropyValues(hints: readonly string[]): Promise<{ readonly architecture?: string }>;
}

async function showDevice(): Promise<void> {
  const note = document.querySelector<HTMLElement>('[data-device]')!;
  if (note.dataset['device'] === 'windows') {
    const hints = (navigator as Navigator & { readonly userAgentData?: ClientHints }).userAgentData;
    const { architecture } = (await hints?.getHighEntropyValues(['architecture']).catch(() => undefined)) ?? {};
    if (architecture === 'arm') note.dataset['device'] = 'arm';
    return;
  }

  // The address reaches the PC faster than typing it.
  const button = note.querySelector<HTMLButtonElement>('[data-share]')!;
  button.addEventListener('click', async () => {
    const data = { title: document.title, url: location.href.split('#')[0]! };
    if (navigator.canShare?.(data)) {
      await navigator.share(data).catch(() => undefined);
      return;
    }
    await navigator.clipboard?.writeText(data.url).then(
      () => (button.querySelector('span')!.textContent = button.dataset['copied']!),
      () => undefined,
    );
  });
}

void start();
void showDevice();

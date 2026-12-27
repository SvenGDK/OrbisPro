/** Tour on the home page. It works like the Home screen of OrbisPro: arrow keys, swipe, mouse or gamepad. */
import { watch } from './pads.ts';

const hero = document.querySelector<HTMLElement>('.hero')!;
const tabs = [...hero.querySelectorAll<HTMLButtonElement>('[role="tab"]')];
const panels = [...hero.querySelectorAll<HTMLElement>('[role="tabpanel"]')];
const pictures = [...hero.querySelectorAll<HTMLElement>('.hero-picture')];
let current = 0;

/** In Arabic and Hebrew, the next tile is on the left. */
const forward = document.documentElement.dir === 'rtl' ? -1 : 1;

/** Large pictures only load when they are needed. The browser skips them while they are not part of the layout. */
async function load(index: number): Promise<void> {
  const picture = pictures[index]!;
  picture.classList.add('needed');
  await picture.querySelector('img')?.decode().catch(() => undefined);
}

function select(index: number, focus = false): void {
  const next = Math.max(0, Math.min(tabs.length - 1, index));
  if (next === current) return;
  current = next;
  hero.style.setProperty('--selected', String(next));
  tabs.forEach((tab, position) => {
    tab.setAttribute('aria-selected', String(position === next));
    tab.tabIndex = position === next ? 0 : -1;
  });
  panels.forEach((panel, position) => panel.classList.toggle('active', position === next));
  if (focus) tabs[next]!.focus({ preventScroll: true });
  updateSteps();

  void load(next).then(() => {
    if (current !== next) return;
    pictures.forEach((picture, position) => picture.classList.toggle('active', position === next));
    if (next + 1 < pictures.length) void load(next + 1);
  });
}

const open = (): void => panels[current]!.querySelector<HTMLAnchorElement>('a')?.click();

tabs.forEach((tab, index) => {
  tab.addEventListener('pointerenter', () => void load(index));
  // As in OrbisPro: the first click selects a tile, the second one opens it.
  tab.addEventListener('click', () => (index === current ? open() : select(index)));
});

/* ---------- Buttons ---------- */

const steps = [...hero.querySelectorAll<HTMLButtonElement>('[data-step]')];
function updateSteps(): void {
  for (const button of steps) {
    const target = current + Number(button.dataset['step']);
    button.disabled = target < 0 || target >= tabs.length;
  }
}
for (const button of steps) button.addEventListener('click', () => select(current + Number(button.dataset['step'])));
updateSteps();

/* ---------- Keyboard ---------- */

/** Windows and menus that receive the keys first. */
const opened = CSS.supports('selector(:popover-open)') ? 'dialog[open], :popover-open' : 'dialog[open]';

const isVisible = (): boolean => {
  const { bottom, height } = hero.getBoundingClientRect();
  return bottom > Math.min(innerHeight, height) * 0.45;
};

addEventListener('keydown', (event) => {
  if (event.altKey || event.ctrlKey || event.metaKey || event.shiftKey) return;
  const isInRow = tabs.includes(document.activeElement as HTMLButtonElement);
  const isFree = document.activeElement === document.body && isVisible() && !document.querySelector(opened);
  if (!isInRow && !isFree) return;

  const target = { ArrowLeft: current - forward, ArrowRight: current + forward }[event.key] ?? (isInRow ? { Home: 0, End: tabs.length - 1 }[event.key] : undefined);
  if (target === undefined) return;
  event.preventDefault();
  select(target, isInRow);
});

/* ---------- Touch ---------- */

let start: { x: number; y: number } | undefined;
hero.addEventListener('pointerdown', (event) => {
  start = event.pointerType === 'mouse' ? undefined : { x: event.clientX, y: event.clientY };
});
hero.addEventListener('pointerup', (event) => {
  if (!start) return;
  const x = event.clientX - start.x;
  const y = event.clientY - start.y;
  start = undefined;
  if (Math.abs(x) > 40 && Math.abs(x) > Math.abs(y) * 1.5) select(current + (x < 0 ? forward : -forward));
});
hero.addEventListener('pointercancel', () => (start = undefined));

/* ---------- Gamepad ---------- */

watch((_, started) => {
  if (!isVisible() || document.querySelector('dialog[open]')) return;
  if (started.has('left')) select(current - forward);
  if (started.has('right')) select(current + forward);
  if (started.has('cross')) open();
});

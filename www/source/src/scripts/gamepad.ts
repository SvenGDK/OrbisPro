/** Lights up the pressed buttons of a gamepad and shows their function in OrbisPro. */
import { functionOf } from '../data/buttons.ts';
import { isSupported, watch, type PadButton, type PadState } from './pads.ts';

const test = document.querySelector<HTMLElement>('.pad-test')!;
const message = test.querySelector<HTMLElement>('.pad-message')!;
const keys = new Map([...test.querySelectorAll<SVGElement>('[data-pad]')].map((key) => [key.dataset['pad'] as PadButton, key]));
const sticks = [...test.querySelectorAll<SVGElement>('[data-stick]')];
const rows = [...test.querySelectorAll<HTMLElement>('[data-function]')];
const layouts = [...test.querySelectorAll<HTMLInputElement>('input[name="pad-layout"]')];
const STICK_RANGE = 14;

let name = '';
let visible = false;
new IntersectionObserver(([entry]) => (visible = entry?.isIntersecting ?? false)).observe(test);

function say(text: string): void {
  if (message.textContent !== text) message.textContent = text;
}

function show(state: PadState, started: ReadonlySet<PadButton>): void {
  if (!visible) return;
  if (state.name !== name) {
    name = state.name;
    const layout = layouts.find((input) => input.value === state.layout);
    if (layout) layout.checked = true;
    say(test.dataset['connected']!.replace('{0}', name));
  }

  for (const [button, key] of keys) key.classList.toggle('pressed', state.pressed.has(button));
  sticks.forEach((stick, index) => {
    const x = state.sticks[index === 0 ? 0 : 2] * STICK_RANGE;
    const y = state.sticks[index === 0 ? 1 : 3] * STICK_RANGE;
    stick.querySelector('.pad-cap')!.setAttribute('transform', `translate(${x.toFixed(1)} ${y.toFixed(1)})`);
  });

  const active = new Set([...state.pressed].map((button) => functionOf[button]));
  for (const row of rows) row.classList.toggle('pressed', active.has(row.dataset['function'] as never));

  for (const button of started) {
    const row = rows.find((element) => element.dataset['function'] === functionOf[button]);
    say(`${test.dataset['connected']!.replace('{0}', name)}. ${row?.querySelector('th')?.textContent ?? test.dataset['unused']}`);
  }
}

function forget(): void {
  name = '';
  say(test.dataset['waiting']!);
  for (const element of test.querySelectorAll('.pressed')) element.classList.remove('pressed');
}

if (isSupported) watch(show, forget);
else say(test.dataset['missing']!);

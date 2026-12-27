import type { Dictionary } from '../i18n/en.ts';
import type { PadButton } from '../scripts/pads.ts';

type Texts = Dictionary['home']['gamepad'];
export type ButtonFunction = keyof Texts['functions'];
export type ButtonLayout = keyof Texts['layouts'];

/** Buttons on the Home screen, the same as in docs/controls.md. "#" begins a key of the dictionary, "@" a button with a picture. */
export const functions: readonly { readonly id: ButtonFunction; readonly keys: Readonly<Record<ButtonLayout, string>> }[] = [
  { id: 'move', keys: { playstation: '#stick', xbox: '#stick', nintendo: '#stick', keyboard: '#arrows', mouse: '#point' } },
  { id: 'select', keys: { playstation: '@cross', xbox: 'A', nintendo: 'A', keyboard: '#enter', mouse: '#left' } },
  { id: 'back', keys: { playstation: '@circle', xbox: 'B', nintendo: 'B', keyboard: '#escape', mouse: '#right' } },
  { id: 'extra', keys: { playstation: '@triangle', xbox: 'Y', nintendo: 'Y', keyboard: 'A', mouse: '#hints' } },
  { id: 'options', keys: { playstation: 'Options', xbox: '#menu', nintendo: '+', keyboard: 'F2', mouse: '#hints' } },
  { id: 'applications', keys: { playstation: '#share', xbox: '#view', nintendo: '−', keyboard: 'O', mouse: '#hints' } },
  { id: 'page', keys: { playstation: 'L1, R1', xbox: 'LB, RB', nintendo: 'L, R', keyboard: '#pages', mouse: '#wheel' } },
  { id: 'home', keys: { playstation: '#ps', xbox: '#xbox', nintendo: '#switchHome', keyboard: '#homeKey', mouse: '#none' } },
];

/** What a button of the gamepad does in OrbisPro. */
export const functionOf: Readonly<Partial<Record<PadButton, ButtonFunction>>> = {
  up: 'move', down: 'move', left: 'move', right: 'move',
  cross: 'select', circle: 'back', triangle: 'extra', options: 'options', share: 'applications', l1: 'page', r1: 'page', ps: 'home',
};

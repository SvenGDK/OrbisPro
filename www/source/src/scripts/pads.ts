/** Reads gamepads in the same way as OrbisPro: the left stick works like the directional buttons. */

export type PadButton =
  | 'cross' | 'circle' | 'square' | 'triangle' | 'l1' | 'r1' | 'l2' | 'r2' | 'share' | 'options'
  | 'l3' | 'r3' | 'up' | 'down' | 'left' | 'right' | 'ps' | 'touch';
export type PadLayout = 'playstation' | 'xbox' | 'nintendo';

export interface PadState {
  readonly name: string;
  readonly layout: PadLayout;
  readonly pressed: ReadonlySet<PadButton>;
  /** Left and right stick from -1 to 1. */
  readonly sticks: readonly [number, number, number, number];
}

type Listener = (state: PadState, started: ReadonlySet<PadButton>) => void;

/** Order of the standard layout: https://w3c.github.io/gamepad/#remapping */
const ORDER: readonly PadButton[] = [
  'cross', 'circle', 'square', 'triangle', 'l1', 'r1', 'l2', 'r2', 'share', 'options', 'l3', 'r3', 'up', 'down', 'left', 'right', 'ps', 'touch',
];
const NINTENDO: Partial<Record<PadButton, PadButton>> = { cross: 'circle', circle: 'cross', square: 'triangle', triangle: 'square' };
const PRESS = 0.6;
const RELEASE = 0.4;

const listeners = new Set<Listener>();
const lost = new Set<() => void>();
const last = new Map<number, ReadonlySet<PadButton>>();
let frame = 0;

export const isSupported = typeof navigator.getGamepads === 'function';

/** Browsers describe gamepads differently: "Name (Vendor: 054c Product: 0ce6)" or "054c-0ce6-Name". */
function describe(id: string): { name: string; layout: PadLayout } {
  const name = id.replace(/\s*\([^()]*(?:Vendor|STANDARD GAMEPAD)[^()]*\)\s*$/i, '').replace(/^[\da-f]{1,4}-[\da-f]{1,4}-/i, '').trim();
  const layout = /054c|dualsense|dualshock|playstation|^wireless controller/i.test(id) ? 'playstation' : /057e|nintendo|joy-con|pro controller/i.test(id) ? 'nintendo' : 'xbox';
  return { name: name || 'Gamepad', layout };
}

function read(pad: Gamepad, before: ReadonlySet<PadButton>): PadState {
  const { name, layout } = describe(pad.id);
  const pressed = new Set<PadButton>();
  pad.buttons.forEach((button, index) => {
    const key = ORDER[index];
    if (key && (button.pressed || button.value > 0.5)) pressed.add(layout === 'nintendo' ? (NINTENDO[key] ?? key) : key);
  });
  const [x = 0, y = 0, rightX = 0, rightY = 0] = pad.axes;
  const direction = (value: number, key: PadButton): void => {
    if (value > (before.has(key) ? RELEASE : PRESS)) pressed.add(key);
  };
  direction(-x, 'left');
  direction(x, 'right');
  direction(-y, 'up');
  direction(y, 'down');
  return { name, layout, pressed, sticks: [x, y, rightX, rightY] };
}

function update(): void {
  frame = 0;
  let any = false;
  for (const pad of navigator.getGamepads()) {
    if (!pad?.connected) continue;
    any = true;
    const before = last.get(pad.index) ?? new Set<PadButton>();
    const state = read(pad, before);
    last.set(pad.index, state.pressed);
    const started = new Set([...state.pressed].filter((button) => !before.has(button)));
    for (const listener of listeners) listener(state, started);
  }
  if (any && !document.hidden) frame = requestAnimationFrame(update);
}

function start(): void {
  if (frame === 0 && listeners.size > 0 && isSupported) frame = requestAnimationFrame(update);
}

/** Calls the listener for every picture of the display while a gamepad is connected. */
export function watch(listener: Listener, onLost?: () => void): void {
  listeners.add(listener);
  if (onLost) lost.add(onLost);
  start();
}

addEventListener('gamepadconnected', start);
document.addEventListener('visibilitychange', start);
addEventListener('gamepaddisconnected', (event) => {
  last.delete(event.gamepad.index);
  if (![...navigator.getGamepads()].some((pad) => pad?.connected)) for (const callback of lost) callback();
});

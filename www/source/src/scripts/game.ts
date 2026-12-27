/** Small game that shows how OrbisPro leaves and continues a game. */
import { watch } from './pads.ts';

const WIDTH = 960;
const HEIGHT = 540;
const GROUND = 452;
const PLAYER_X = 210;
const GRAVITY = 2300;
const JUMP = 860;
const START_SPEED = 270;
const END_SPEED = 430;

interface Thing {
  x: number;
  y: number;
  size: number;
  color: number;
  isTaken?: boolean;
}

const demo = document.querySelector<HTMLElement>('.demo')!;
const screen = demo.querySelector<HTMLElement>('.demo-screen')!;
const canvas = demo.querySelector('canvas')!;
const play = demo.querySelector<HTMLButtonElement>('[data-play]')!;
const jumpButton = demo.querySelector<HTMLButtonElement>('[data-jump]')!;
const homeButton = demo.querySelector<HTMLButtonElement>('[data-home]')!;
const lightsText = demo.querySelector<HTMLElement>('.demo-lights')!;
const message = demo.querySelector<HTMLElement>('[data-message]')!;
const context = canvas.getContext('2d')!;

const colors = [
  ['#7ce8df', '#d5fff8'],
  ['#ff8ec0', '#ffd5e6'],
  ['#ffb35c', '#ffe9b8'],
  ['#8ea6ff', '#e3e9ff'],
] as const;

let isRunning = false;
let frame = 0;
let last = 0;
let distance = 0;
let height = 0;
let speedUp = 0;
let isHolding = false;
let stumble = 0;
let lights = 0;
let mushrooms: Thing[] = [];
let sparks: Thing[] = [];
let nextMushroom = 700;
let background: HTMLCanvasElement | undefined;
let hills: HTMLCanvasElement | undefined;

/* ---------- Pictures ---------- */

/** Always the same numbers, so the garden looks the same on every visit. */
function numbers(seed: number): () => number {
  let state = seed;
  return () => (state = (state * 16807) % 2147483647) / 2147483647;
}

function layer(width: number, paint: (to: CanvasRenderingContext2D) => void): HTMLCanvasElement {
  const result = document.createElement('canvas');
  const scale = canvas.width / WIDTH;
  result.width = Math.ceil(width * scale);
  result.height = canvas.height;
  const to = result.getContext('2d')!;
  to.scale(scale, scale);
  paint(to);
  return result;
}

function disc(to: CanvasRenderingContext2D, x: number, y: number, radius: number, fill: string | CanvasGradient): void {
  to.fillStyle = fill;
  to.beginPath();
  to.arc(x, y, radius, 0, Math.PI * 2);
  to.fill();
}

function glow(to: CanvasRenderingContext2D, x: number, y: number, radius: number, color: string, strength: number): void {
  const light = to.createRadialGradient(x, y, 0, x, y, radius);
  light.addColorStop(0, color);
  light.addColorStop(1, `${color}00`);
  to.globalAlpha = strength;
  disc(to, x, y, radius, light);
  to.globalAlpha = 1;
}

function paintSky(to: CanvasRenderingContext2D): void {
  const sky = to.createLinearGradient(0, 0, 0, HEIGHT);
  for (const [position, color] of [[0, '#0a0e33'], [0.4, '#1a2468'], [0.68, '#3d3f9c'], [0.86, '#8a5fb5'], [1, '#e48bb0']] as const) sky.addColorStop(position, color);
  to.fillStyle = sky;
  to.fillRect(0, 0, WIDTH, HEIGHT);
  const next = numbers(12);
  for (let i = 0; i < 90; i++) {
    to.globalAlpha = 0.3 + next() * 0.7;
    disc(to, next() * WIDTH, next() * 330, 0.5 + next() * 1.2, '#e9ecff');
  }
  to.globalAlpha = 1;
  glow(to, 690, 250, 270, '#fff1c9', 0.55);
  disc(to, 690, 250, 104, '#ffeec2');
  for (const [x, y, radius] of [[650, 218, 20], [708, 200, 11], [732, 262, 25], [672, 280, 15], [700, 318, 17], [744, 212, 8]] as const) disc(to, x, y, radius, '#f5d294');
}

function paintHills(to: CanvasRenderingContext2D): void {
  for (const [base, size, color] of [[392, 26, '#37368a'], [424, 18, '#242870']] as const) {
    to.fillStyle = color;
    to.beginPath();
    to.moveTo(0, HEIGHT);
    // Complete waves, so the end fits to the beginning.
    for (let x = 0; x <= WIDTH; x += 8) to.lineTo(x, base + Math.sin((x / WIDTH) * Math.PI * 4 + base) * size + Math.sin((x / WIDTH) * Math.PI * 10) * size * 0.3);
    to.lineTo(WIDTH, HEIGHT);
    to.fill();
  }
}

function paintFlower(x: number, tall: number, kind: number): void {
  const [dark, light] = colors[kind % colors.length]!;
  const y = GROUND + 26 - tall;
  context.strokeStyle = '#2b7f7c';
  context.lineWidth = 4;
  context.beginPath();
  context.moveTo(x, GROUND + 60);
  context.quadraticCurveTo(x - 6, y + tall / 2, x + 4, y);
  context.stroke();
  glow(context, x + 4, y, 58, dark, 0.4);
  if (kind % 2 === 0) {
    for (let i = 0; i < 8; i++) {
      const angle = (i * Math.PI) / 4;
      disc(context, x + 4 + Math.cos(angle) * 11, y + Math.sin(angle) * 11, 6.5, i % 2 ? dark : light);
    }
    disc(context, x + 4, y, 6.5, '#fff2b8');
  } else {
    context.fillStyle = light;
    context.beginPath();
    context.moveTo(x + 4, y - 25);
    context.bezierCurveTo(x + 24, y - 8, x + 22, y + 14, x + 4, y + 18);
    context.bezierCurveTo(x - 16, y + 14, x - 14, y - 8, x + 4, y - 25);
    context.fill();
  }
}

function paintMushroom({ x, size, color }: Thing): void {
  const [dark, light] = colors[color % colors.length]!;
  glow(context, x, GROUND - size * 0.8, size * 2, dark, 0.45);
  context.fillStyle = '#ffeede';
  context.beginPath();
  context.roundRect(x - size * 0.2, GROUND - size * 0.8, size * 0.4, size * 0.9, size * 0.12);
  context.fill();
  context.fillStyle = dark;
  context.beginPath();
  context.ellipse(x, GROUND - size * 0.72, size * 0.72, size * 0.62, 0, Math.PI, 0);
  context.closePath();
  context.fill();
  for (const [left, top, radius] of [[-0.34, -0.95, 0.1], [0.04, -1.12, 0.13], [0.38, -0.92, 0.09]] as const) disc(context, x + left * size, GROUND + top * size, radius * size, light);
}

function paintPlayer(time: number): void {
  const onGround = height === 0;
  const step = onGround ? Math.sin(time * 13) : 0;
  const y = GROUND - height - Math.abs(step) * 4;
  const stretch = onGround ? 1 + step * 0.03 : 1 + Math.max(-0.08, Math.min(0.1, speedUp / 6000));
  if (stumble > 0 && Math.floor(stumble * 14) % 2 === 0) return;

  context.save();
  context.translate(PLAYER_X, y);
  context.scale(1 / stretch, stretch);
  glow(context, 34, -34, 90, '#ffe7a3', 0.7);
  // Dress
  context.fillStyle = '#d9d4f6';
  context.beginPath();
  context.moveTo(-20, 2);
  context.bezierCurveTo(-24, -30, -16, -56, 0, -56);
  context.bezierCurveTo(17, -56, 25, -30, 21, 2);
  context.fill();
  // Head and hat
  disc(context, 1, -64, 15.5, '#fbeeda');
  context.fillStyle = '#4b3fa8';
  context.beginPath();
  context.moveTo(-17, -66);
  context.quadraticCurveTo(-12, -94, 20, -96);
  context.quadraticCurveTo(8, -88, 19, -67);
  context.quadraticCurveTo(0, -76, -17, -66);
  context.fill();
  disc(context, 3, -62, 2, '#1a1a40');
  disc(context, 12, -62, 2, '#1a1a40');
  // Lantern
  context.strokeStyle = '#d9d4ff';
  context.lineWidth = 5;
  context.lineCap = 'round';
  context.beginPath();
  context.moveTo(17, -36);
  context.lineTo(32, -42);
  context.stroke();
  context.fillStyle = '#3a2f7a';
  context.fillRect(25, -38, 17, 21);
  context.fillStyle = '#ffe9a8';
  context.fillRect(28, -34, 11, 13);
  context.restore();
}

function paint(time: number): void {
  if (!background || !hills) return;
  context.drawImage(background, 0, 0, WIDTH, HEIGHT);
  const shift = (distance * 0.12) % WIDTH;
  context.drawImage(hills, -shift, 0, WIDTH, HEIGHT);
  context.drawImage(hills, WIDTH - shift, 0, WIDTH, HEIGHT);

  // Flowers behind the way. Their number depends on the place, so they never jump.
  const step = 130;
  const behind = distance * 0.55;
  for (let i = Math.floor(behind / step) - 1; i * step - behind < WIDTH + 60; i++) paintFlower(i * step - behind + ((i * 37) % 50), 90 + ((i * 53) % 70), Math.abs(i));

  const ground = context.createLinearGradient(0, GROUND - 6, 0, HEIGHT);
  ground.addColorStop(0, '#171b52');
  ground.addColorStop(1, '#080a22');
  context.fillStyle = ground;
  context.fillRect(0, GROUND - 4, WIDTH, HEIGHT);
  context.strokeStyle = '#2a3080';
  context.lineWidth = 3;
  context.beginPath();
  for (let i = Math.floor(distance / 34); i * 34 - distance < WIDTH; i++) {
    const x = i * 34 - distance;
    context.moveTo(x, GROUND + 2);
    context.lineTo(x + 5, GROUND - 7 - ((i * 7) % 8));
  }
  context.stroke();

  for (const spark of sparks) {
    if (spark.isTaken) continue;
    const y = spark.y + Math.sin(time * 4 + spark.x / 40) * 4;
    glow(context, spark.x, y, 24, '#fff0ad', 0.75);
    disc(context, spark.x, y, 5.5, '#fff8d8');
  }
  for (const mushroom of mushrooms) paintMushroom(mushroom);
  paintPlayer(time);
}

/* ---------- Rules ---------- */

function addThings(): void {
  if (distance < nextMushroom) return;
  const x = WIDTH + 80;
  const size = 38 + Math.random() * 22;
  mushrooms.push({ x, y: 0, size, color: Math.floor(Math.random() * 3) });
  // A bow of lights leads over the mushroom.
  const count = 3 + Math.floor(Math.random() * 3);
  for (let i = 0; i < count; i++) {
    const place = i - (count - 1) / 2;
    sparks.push({ x: x + place * 46, y: GROUND - 150 + place * place * 13, size: 5, color: 0 });
  }
  nextMushroom = distance + 430 + Math.random() * 380;
}

function move(seconds: number): void {
  const speed = Math.min(END_SPEED, START_SPEED + distance / 60);
  distance += speed * seconds;
  addThings();

  if (height > 0 || speedUp > 0) {
    // A short press makes a low jump.
    speedUp -= GRAVITY * (speedUp > 0 && !isHolding ? 2.1 : 1) * seconds;
    height = Math.max(0, height + speedUp * seconds);
    if (height === 0) speedUp = 0;
  }

  stumble = Math.max(0, stumble - seconds);
  for (const thing of [...mushrooms, ...sparks]) thing.x -= speed * seconds;
  for (const spark of sparks) {
    if (spark.isTaken || Math.hypot(spark.x - PLAYER_X - 6, spark.y - (GROUND - height - 42)) > 44) continue;
    spark.isTaken = true;
    lights++;
  }
  for (const { x, size } of mushrooms) {
    if (stumble > 0 || Math.abs(x - PLAYER_X) > size * 0.6 + 12 || height > size * 1.05) continue;
    stumble = 1;
    lights = Math.max(0, lights - 2);
  }
  mushrooms = mushrooms.filter(({ x }) => x > -100);
  sparks = sparks.filter(({ x, isTaken }) => x > -40 && !isTaken);
}

function tick(time: number): void {
  if (!isRunning) return;
  move(Math.min(0.034, (time - last) / 1000));
  last = time;
  paint(time / 1000);
  lightsText.textContent = demo.dataset['lights']!.replace('{0}', String(lights));
  frame = requestAnimationFrame(tick);
}

/* ---------- Leave and continue ---------- */

function prepare(): void {
  const scale = Math.min(2, Math.max(1, (screen.clientWidth / WIDTH) * devicePixelRatio));
  if (background && canvas.width === Math.round(WIDTH * scale)) return;
  canvas.width = Math.round(WIDTH * scale);
  canvas.height = Math.round(HEIGHT * scale);
  context.setTransform(scale, 0, 0, scale, 0, 0);
  background = layer(WIDTH, paintSky);
  hills = layer(WIDTH, paintHills);
}

function start(): void {
  if (isRunning) return;
  prepare();
  isRunning = true;
  demo.dataset['state'] = 'running';
  jumpButton.disabled = homeButton.disabled = false;
  message.textContent = demo.dataset['running']!;
  screen.focus({ preventScroll: true });
  last = performance.now();
  frame = requestAnimationFrame(tick);
}

/** The game keeps its last picture and its state. Nothing is calculated until it continues. */
function leave(focus = true): void {
  if (!isRunning) return;
  isRunning = isHolding = false;
  cancelAnimationFrame(frame);
  demo.dataset['state'] = 'waiting';
  jumpButton.disabled = homeButton.disabled = true;
  play.querySelector(':scope > span:not(.demo-face)')!.textContent = demo.dataset['resume']!;
  message.textContent = demo.dataset['waiting']!;
  if (focus) play.focus({ preventScroll: true });
}

function jump(): void {
  isHolding = true;
  if (isRunning && height === 0) {
    speedUp = JUMP;
    height = 0.1;
  }
}
const land = (): void => void (isHolding = false);

play.addEventListener('click', start);
homeButton.addEventListener('click', () => leave());
jumpButton.addEventListener('pointerdown', jump);
jumpButton.addEventListener('pointerup', land);
jumpButton.addEventListener('pointerleave', land);
jumpButton.addEventListener('keydown', (event) => {
  if (event.key === 'Enter' && !event.repeat) jump();
});
jumpButton.addEventListener('keyup', land);
canvas.addEventListener('pointerdown', jump);
canvas.addEventListener('pointerup', land);
canvas.addEventListener('pointercancel', land);

demo.addEventListener('keydown', (event) => {
  if (!isRunning) return;
  if (event.key === 'Home' || event.key === 'Escape') {
    event.preventDefault();
    leave();
  } else if (event.target === screen && [' ', 'x', 'X', 'Enter', 'ArrowUp'].includes(event.key)) {
    event.preventDefault();
    if (!event.repeat) jump();
  }
});
demo.addEventListener('keyup', land);

// Leaves the game by itself when nobody can see it.
document.addEventListener('visibilitychange', () => {
  if (document.hidden) leave(false);
});
let isVisible = false;
new IntersectionObserver(
  ([entry]) => {
    isVisible = (entry?.intersectionRatio ?? 0) > 0.6;
    if (!entry?.isIntersecting) leave(false);
  },
  { threshold: [0, 0.6] },
).observe(screen);

watch(({ pressed }, started) => {
  if (!isVisible) return;
  if (isRunning) {
    if (started.has('ps') || (pressed.has('share') && pressed.has('options'))) leave();
    else if (started.has('cross')) jump();
    else if (!pressed.has('cross')) land();
  } else if (started.has('cross') || started.has('ps')) {
    start();
  }
});

import type { ImageMetadata } from 'astro';
import { getImage } from 'astro:assets';
import type { Language } from '../i18n/index.ts';

type Files = Record<string, { default: ImageMetadata }>;
const shots: Files = import.meta.glob('../assets/shots/*/*.webp', { eager: true });
const scenes: Files = import.meta.glob('../assets/scenes/*.webp', { eager: true });
const covers: Files = import.meta.glob('../assets/covers/*.webp', { eager: true });
const consoles = import.meta.glob<string>('../assets/consoles/*.svg', { eager: true, query: '?url', import: 'default' });

function find<T>(files: Record<string, T>, path: string): T {
  const file = files[path];
  if (!file) throw new Error(`The picture ${path} does not exist.`);
  return file;
}

/** Screenshot of OrbisPro in the language of the page. */
export const shot = (language: Language, name: string) => find(shots, `../assets/shots/${language}/${name}.webp`).default;
/** Background and icon of a game. */
export const scene = (name: string) => find(scenes, `../assets/scenes/${name}.webp`).default;
export const cover = (name: string) => find(covers, `../assets/covers/${name}.webp`).default;
export const consolePicture = (id: string) => find(consoles, `../assets/consoles/${id}.svg`);

export interface Picture {
  /** Addresses of all sizes in the small AVIF format. */
  readonly sources: string;
  /** JPEG for old browsers. */
  readonly fallback: string;
  readonly width: number;
  readonly height: number;
}

export interface PictureOptions {
  readonly widths?: readonly number[];
  readonly fallbackWidth?: number;
  /** 0 to 100, for AVIF. */
  readonly quality?: number;
}

/** Creates all sizes of a picture. */
export async function createPicture(image: ImageMetadata, options: PictureOptions = {}): Promise<Picture> {
  const { widths = [640, 1280, 1920], fallbackWidth = 1280, quality = 58 } = options;
  const sizes = widths.filter((width) => width <= image.width);
  const files = await Promise.all(sizes.map((width) => getImage({ src: image, width, format: 'avif', quality })));
  const fallback = await getImage({ src: image, width: Math.min(fallbackWidth, image.width), format: 'jpg', quality: 76 });
  return {
    sources: files.map((file, index) => `${file.src} ${sizes[index]}w`).join(', '),
    fallback: fallback.src,
    width: image.width,
    height: image.height,
  };
}

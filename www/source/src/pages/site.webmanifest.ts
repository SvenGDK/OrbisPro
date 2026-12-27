import type { APIRoute } from 'astro';
import { texts } from '../i18n/index.ts';

/** Icons and colors for browsers and phones. "browser" means that nobody offers to install the website as OrbisPro. */
export const GET: APIRoute = () =>
  new Response(
    JSON.stringify({
      name: 'OrbisPro',
      short_name: 'OrbisPro',
      description: texts('en').home.description,
      lang: 'en',
      start_url: './',
      scope: './',
      display: 'browser',
      background_color: '#090b16',
      theme_color: '#090b16',
      icons: [
        { src: 'icon-192.png', sizes: '192x192', type: 'image/png' },
        { src: 'icon-512.png', sizes: '512x512', type: 'image/png' },
        { src: 'icon-maskable.png', sizes: '512x512', type: 'image/png', purpose: 'maskable' },
      ],
    }),
  );

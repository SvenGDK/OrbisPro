import type { APIRoute } from 'astro';
import { absolute } from '../lib/links.ts';

/** Search engines read this file only at the beginning of an address, for example after a change to an own domain. */
export const GET: APIRoute = () => new Response(`User-agent: *\nAllow: /\n\nSitemap: ${absolute('sitemap.xml')}\n`);

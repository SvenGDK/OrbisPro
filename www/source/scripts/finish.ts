/**
 * Last part of the build:
 * - makes all addresses relative, so the website works in every folder
 * - adds a security policy to every page
 * - checks all internal links
 * - creates sitemap.xml and the service worker
 */
import type { AstroIntegration } from 'astro';
import { createHash } from 'node:crypto';
import { readdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { languages } from '../src/i18n/index.ts';
import { absolute, pathOf } from '../src/lib/links.ts';
import { address } from '../src/site.ts';

/** GitHub Pages shows this page for every wrong address, so it cannot use relative addresses. */
const MISSING = '404.html';

export const finish = (): AstroIntegration => ({
  name: 'finish',
  hooks: {
    'astro:build:done': ({ dir, pages, logger }) => {
      const folder = fileURLToPath(dir);
      const files = readdirSync(folder, { recursive: true, withFileTypes: true })
        .filter((entry) => entry.isFile())
        .map((entry) => join(entry.parentPath, entry.name).slice(folder.length).replaceAll('\\', '/'))
        .sort();
      const read = (file: string): string => readFileSync(join(folder, file), 'utf8');
      const write = (file: string, text: string): void => writeFileSync(join(folder, file), text);

      for (const file of files) {
        if (file.endsWith('.css')) write(file, read(file).replaceAll('/assets/', './'));
        if (file.endsWith('.html')) write(file, addPolicy(makeRelative(read(file), file)));
      }

      const names = pages.map(({ pathname }) => pathname).filter((name) => name !== '404/');
      write('sitemap.xml', createSitemap(names));
      write('sw.js', createWorker(files, read));

      const problems = checkLinks([...files, 'sitemap.xml', 'sw.js'], read);
      if (problems.length > 0) throw new Error(`Wrong links:\n${problems.join('\n')}`);
      logger.info(`${names.length} pages, all internal links are correct.`);
    },
  },
});

function makeRelative(html: string, file: string): string {
  const root = file === MISSING ? new URL(address).pathname : '../'.repeat(file.split('/').length - 1) || './';
  return html.replace(/(?<=["\s,])\/assets\//g, `${root}assets/`);
}

/** The browser only loads files of this website and the list of releases from GitHub, and starts no foreign scripts. */
function addPolicy(html: string): string {
  if (/<[^>]+\sstyle="/.test(html)) throw new Error('The policy does not allow the attribute "style". Use a class.');
  const inline = [...html.matchAll(/<script(?![^>]*\ssrc=)(?![^>]*ld\+json)[^>]*>([\s\S]*?)<\/script>/g)];
  const hashes = inline.map(([, code = '']) => ` 'sha256-${createHash('sha256').update(code).digest('base64')}'`);
  const policy = [
    "default-src 'none'",
    `script-src 'self'${hashes.join('')}`,
    "style-src 'self'",
    "font-src 'self'",
    "img-src 'self' data:",
    "connect-src 'self' https://api.github.com https://raw.githubusercontent.com",
    "manifest-src 'self'",
    "worker-src 'self'",
    "base-uri 'none'",
    "form-action 'none'",
  ].join('; ');
  return html.replace(/<meta charset="utf-8"\s*\/?>/, `$&<meta http-equiv="Content-Security-Policy" content="${policy}">`);
}

function createSitemap(pages: readonly string[]): string {
  const translated = languages.filter((language) => pathOf(language, '') !== '');
  const names = pages.filter((page) => !translated.some((language) => page.startsWith(pathOf(language, ''))));
  const entries = names.flatMap((name) => {
    const versions = languages.map((language) => `    <xhtml:link rel="alternate" hreflang="${language}" href="${absolute(pathOf(language, name))}"/>`);
    return languages.map((language) => `  <url>\n    <loc>${absolute(pathOf(language, name))}</loc>\n${versions.join('\n')}\n  </url>`);
  });
  return `<?xml version="1.0" encoding="UTF-8"?>
<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9" xmlns:xhtml="http://www.w3.org/1999/xhtml">
${entries.join('\n')}
</urlset>
`;
}

function createWorker(files: readonly string[], read: (file: string) => string): string {
  const pageOf = (file: string): string => file.replace(/index\.html$/, '');
  const offline = /^(guide\/.*|faq\/)index\.html$|^search\.json$/;
  const contents = files.filter((file) => /\.(html|css|js|json)$/.test(file)).map(read);
  const build = {
    version: createHash('sha256').update(contents.join()).digest('hex').slice(0, 12),
    files: files.filter((file) => /^assets\/.*\.(css|js)$/.test(file)),
    pages: Object.fromEntries(
      languages.map((language) => {
        const root = pathOf(language, '');
        // Each language only needs its own fonts. Its pages name them.
        const fonts = new Set([...read(`${root}index.html`).matchAll(/assets\/[\w.-]+\.woff2/g)].map(([font]) => font));
        return [root, [...fonts, ...files.filter((file) => file.startsWith(root) && offline.test(file.slice(root.length))).map(pageOf)]];
      }),
    ),
  };
  return `const BUILD = ${JSON.stringify(build)};\n${readFileSync(join(process.cwd(), 'src/worker.js'), 'utf8')}`;
}

function checkLinks(files: readonly string[], read: (file: string) => string): string[] {
  const known = new Set(files);
  const base = new URL(address);
  const anchors = new Map<string, ReadonlySet<string>>();
  const anchorsOf = (file: string): ReadonlySet<string> => {
    const found = anchors.get(file) ?? new Set([...read(file).matchAll(/\sid="([^"]+)"/g)].map(([, id = '']) => id));
    anchors.set(file, found);
    return found;
  };

  return files
    .filter((file) => file.endsWith('.html'))
    .flatMap((file) => {
      const html = read(file);
      const single = [...html.matchAll(/\s(?:href|src|data-index)="([^"]*)"/g)].map(([, link = '']) => link);
      const several = [...html.matchAll(/\ssrcset="([^"]*)"/g)].flatMap(([, list = '']) => list.split(',').map((entry) => entry.trim().split(' ')[0] ?? ''));
      return [...new Set([...single, ...several])]
        .map((link) => ({ link, url: new URL(link.replaceAll('&amp;', '&'), new URL(file, base)) }))
        .filter(({ url }) => url.href.startsWith(base.href))
        .filter(({ url }) => {
          const path = decodeURIComponent(url.pathname.slice(base.pathname.length));
          const target = path === '' || path.endsWith('/') ? `${path}index.html` : path;
          return !known.has(target) || (url.hash !== '' && !anchorsOf(target).has(decodeURIComponent(url.hash.slice(1))));
        })
        .map(({ link }) => `  ${file}: ${link}`);
    });
}

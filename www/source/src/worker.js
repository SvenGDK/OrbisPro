/**
 * Keeps visited pages and the guide for times without internet.
 * scripts/finish.ts adds the constant BUILD with the version and the files of the website.
 */

const CACHE = `orbispro-${BUILD.version}`;
const root = self.registration.scope;

/** Folder of a language, "" for English. */
const folderOf = (address) => {
  const folder = `${address.slice(root.length).split('/')[0]}/`;
  return folder in BUILD.pages ? folder : '';
};

self.addEventListener('install', (event) => {
  event.waitUntil(
    (async () => {
      // The guide is only stored in the language of the open page.
      const [page] = await self.clients.matchAll({ type: 'window', includeUncontrolled: true });
      const files = [...BUILD.files, ...BUILD.pages[folderOf(page?.url ?? root)]];
      const cache = await caches.open(CACHE);
      await cache.addAll(files.map((file) => new Request(root + file, { cache: 'no-cache' })));
      await self.skipWaiting();
    })(),
  );
});

self.addEventListener('activate', (event) => {
  event.waitUntil(
    (async () => {
      const old = (await caches.keys()).filter((name) => name.startsWith('orbispro-') && name !== CACHE);
      await Promise.all(old.map((name) => caches.delete(name)));
      await self.clients.claim();
    })(),
  );
});

self.addEventListener('fetch', (event) => {
  const { request } = event;
  if (request.method !== 'GET' || !request.url.startsWith(root)) return;
  if (request.url.startsWith(`${root}assets/`)) event.respondWith(storedFirst(event));
  else if (request.mode === 'navigate' || request.url.endsWith('/search.json')) event.respondWith(networkFirst(event));
});

/** For files with a number in their name, because they never change. */
async function storedFirst(event) {
  const cache = await caches.open(CACHE);
  return (await cache.match(event.request)) ?? store(event, cache, await fetch(event.request));
}

/** For pages. The visitor always sees the newest text when there is a connection. */
async function networkFirst(event) {
  const cache = await caches.open(CACHE);
  try {
    return store(event, cache, await fetch(event.request));
  } catch {
    const stored = await cache.match(event.request, { ignoreSearch: true });
    if (stored) return stored;
    return event.request.mode === 'navigate' ? Response.redirect(`${root}${folderOf(event.request.url)}guide/`) : Response.error();
  }
}

function store(event, cache, answer) {
  if (answer.ok) event.waitUntil(cache.put(event.request, answer.clone()));
  return answer;
}

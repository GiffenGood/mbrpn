/* Manifest version: k4F0m9c4 */
// Caches the whole app on the first visit, so later visits load without the network.
// Each deploy has its own cache: a visit gets all of one version or all of another.
self.importScripts('./service-worker-assets.js');

const cachePrefix = 'mbrpn-';
const cacheName = cachePrefix + self.assetsManifest.version;
const include = [/\.html$/, /\.js$/, /\.wasm$/, /\.css$/, /\.png$/, /\.dat$/, /\.webmanifest$/];
const exclude = [/^service-worker\.js$/, /^404\.html$/];

self.addEventListener('install', event => event.waitUntil((async () => {
    const requests = self.assetsManifest.assets
        .filter(a => include.some(p => p.test(a.url)) && !exclude.some(p => p.test(a.url)))
        // index.html is rewritten after the manifest is made, so its hash would not match.
        .map(a => a.url === 'index.html'
            ? new Request(a.url, { cache: 'no-cache' })
            : new Request(a.url, { integrity: a.hash, cache: a.url.startsWith('_framework/') ? 'default' : 'no-cache' }));
    const cache = await caches.open(cacheName);
    await cache.addAll(requests);
})()));

// interop.js sends this once the page has finished loading its own files.
self.addEventListener('message', event => {
    if (event.data === 'activate') self.skipWaiting();
});

self.addEventListener('activate', event => event.waitUntil((async () => {
    const keys = await caches.keys();
    await Promise.all(keys
        .filter(key => key.startsWith(cachePrefix) && key !== cacheName)
        .map(key => caches.delete(key)));
})()));

self.addEventListener('fetch', event => {
    if (event.request.method !== 'GET') return;
    event.respondWith((async () => {
        const cache = await caches.open(cacheName);
        const cached = await cache.match(event.request.mode === 'navigate' ? 'index.html' : event.request);
        return cached || fetch(event.request);
    })());
});

/* index.html: 4787C32CD9A3A246CDCD717896C496C3FF7B819B61BF8D67993F4503825F4A32 */

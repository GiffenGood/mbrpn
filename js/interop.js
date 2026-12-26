// Keyboard capture, viewport fitting and localStorage bridge for the MB-RPN.
window.mbrpn = {
    isTouch: function () {
        return window.matchMedia('(pointer: coarse)').matches
            || window.location.search.indexOf('mobile=1') >= 0;
    },

    // Browser key -> KeyId. Letters are matched without case.
    _keyIds: {
        '0': 'D0', '1': 'D1', '2': 'D2', '3': 'D3', '4': 'D4',
        '5': 'D5', '6': 'D6', '7': 'D7', '8': 'D8', '9': 'D9',
        '.': 'Point', ',': 'Point', 'enter': 'Enter',
        '+': 'Add', '-': 'Subtract', '*': 'Multiply', '/': 'Divide', '%': 'Percent',
        'backspace': 'CLx', 'delete': 'CLx', 'escape': 'On', ' ': 'RunStop',
        'arrowdown': 'SST', 'arrowup': 'SST',   // use g-BST on screen for stepping backwards
        'f': 'F', 'g': 'G', 's': 'STO', 'r': 'RCL',
        'n': 'N', 'i': 'I', 'p': 'PV', 'm': 'PMT', 'v': 'FV', 'c': 'CHS', 'e': 'EEX',
        'y': 'YtoX', 'x': 'XExchangeY', 'd': 'RollDown', 'q': 'Reciprocal', 'l': 'PercentT',
    },

    // Until the .NET runtime is up, the page is a static picture of the calculator. Input
    // made on it waits here and is replayed, in order, as soon as the real one takes over.
    _dotnetRef: null,
    _early: [],
    _used: false,   // any key or click since the page loaded

    _send: function (keyId) {
        if (window.mbrpn._dotnetRef) window.mbrpn._dotnetRef.invokeMethodAsync('OnKey', keyId);
        else window.mbrpn._early.push(keyId);
    },

    // ---- Key feedback: runs here, not in .NET, so it is immediate and works while loading ----

    // The key goes down now and comes back up after `released`, but stays down long enough
    // to be seen.
    _press: function (el, released) {
        window.mbrpn._click();
        el.classList.add('pressed');
        const token = el._press = {};
        Promise.all([released, new Promise(function (r) { setTimeout(r, 90); })]).then(function () {
            if (el._press === token) el.classList.remove('pressed');
        });
    },

    _audio: null,

    // A 30 ms key click, synthesized so there is no sound file to download.
    _click: function () {
        try {
            if (!window.mbrpn._audio) {
                const ctx = new AudioContext(), rate = ctx.sampleRate;
                const buffer = ctx.createBuffer(1, Math.round(rate * 0.03), rate);
                const data = buffer.getChannelData(0);
                for (let i = 0; i < data.length; i++) {
                    const t = i / rate;
                    data[i] = 1.4 * Math.sin(Math.PI * i / (data.length - 1)) * Math.exp(-160 * t)
                        * (Math.sin(2 * Math.PI * 1100 * t) + 0.3 * Math.sin(2 * Math.PI * 2200 * t));
                }
                window.mbrpn._audio = { ctx: ctx, buffer: buffer };
            }
            const audio = window.mbrpn._audio;
            audio.ctx.resume();
            const source = audio.ctx.createBufferSource();
            source.buffer = audio.buffer;
            source.connect(audio.ctx.destination);
            source.start();
        } catch { }   // no audio device: the calculator works silently
    },

    init: function (dotnetRef) {
        window.mbrpn._dotnetRef = dotnetRef;
        window.mbrpn._early.splice(0).forEach(window.mbrpn._send);
        requestAnimationFrame(window.mbrpn.fit);
        window.mbrpn._startServiceWorker();
    },

    // ---- Offline cache: later visits load without touching the network ----

    _startServiceWorker: function () {
        if (!('serviceWorker' in navigator)) return;
        // A new version may only replace the cached files once this page has loaded all of
        // its own, which is the case by now. The page then reloads to show it, unless the
        // calculator is already in use: then the next visit gets the new version.
        navigator.serviceWorker.addEventListener('controllerchange', function () {
            if (!window.mbrpn._used) window.location.reload();
        });
        const activate = function (worker) {
            if (worker && navigator.serviceWorker.controller) worker.postMessage('activate');
        };
        navigator.serviceWorker.register('service-worker.js', { updateViaCache: 'none' }).then(function (reg) {
            activate(reg.waiting);
            const watch = function (worker) {
                if (!worker) return;
                worker.addEventListener('statechange', function () {
                    if (worker.state === 'installed') activate(worker);
                });
            };
            watch(reg.installing);
            reg.addEventListener('updatefound', function () { watch(reg.installing); });
        }).catch(function () { });   // the cache is an optimization, never a requirement
    },

    // Scales the calculator to the viewport. On touch devices in landscape it fills the
    // screen edge-to-edge like a real calculator; elsewhere it only ever shrinks to fit.
    fit: function () {
        const touch = window.mbrpn.isTouch();
        document.documentElement.classList.toggle('touch', touch);
        const el = document.querySelector('.calc-body');
        if (!el) return;
        const w = el.offsetWidth, h = el.offsetHeight;   // layout size, unaffected by transform
        if (!w || !h) return;
        const vw = window.innerWidth, vh = window.innerHeight;
        const landscape = vw > vh;
        const scale = (touch && landscape)
            ? Math.min(vw / w, vh / h)
            : Math.min(1, (vw - 24) / w, (vh - 24) / h);
        const prev = window.mbrpn._lastFit;
        if (prev && prev.w === w && prev.h === h && Math.abs(prev.scale - scale) < 0.001) return;
        window.mbrpn._lastFit = { w: w, h: h, scale: scale };
        const root = document.documentElement.style;
        root.setProperty('--calc-w', w + 'px');
        root.setProperty('--calc-h', h + 'px');
        root.setProperty('--calc-scale', scale);
    },

    // Scrolls the help panel, and nothing around it, to the current step of the walkthrough.
    showHelpStep: function () {
        const body = document.querySelector('.help-body');
        const step = body.querySelector('.help-steps .current') || body.querySelector('.help-finished');
        if (step) body.scrollTo({ top: step.offsetTop - body.clientHeight / 4, behavior: 'smooth' });
    },

    save: function (key, value) { try { localStorage.setItem(key, value); } catch { } },
    load: function (key) { try { return localStorage.getItem(key); } catch { return null; } },
};

window.addEventListener('keydown', function (e) {
    if (e.ctrlKey || e.metaKey || e.altKey) return;
    if (e.target.closest('input')) {   // the help search
        if (e.key === 'Escape') e.target.blur();
        return;
    }
    const keyId = window.mbrpn._keyIds[e.key.toLowerCase()];
    if (!keyId) return;
    window.mbrpn._used = true;
    e.preventDefault();
    const el = document.querySelector('[data-key="' + keyId + '"]');
    if (el) window.mbrpn._press(el);
    window.mbrpn._send(keyId);
});
document.addEventListener('pointerdown', function (e) {
    window.mbrpn._used = true;
    const el = e.button === 0 && e.target.closest('[data-key]');
    if (!el) return;
    window.mbrpn._press(el, new Promise(function (release) {
        window.addEventListener('pointerup', release, { once: true });
        window.addEventListener('pointercancel', release, { once: true });
    }));
});
document.addEventListener('click', function (e) {
    // Phones only let sound start once a tap has ended; this lets the first one through.
    if (window.mbrpn._audio) window.mbrpn._audio.ctx.resume();
    const key = e.target.closest('[data-shell] [data-key]');   // the live calculator has no data-shell
    if (key) window.mbrpn._send(key.dataset.key);
});
window.addEventListener('resize', function () { window.mbrpn.fit(); });
window.addEventListener('orientationchange', function () { setTimeout(window.mbrpn.fit, 60); });
if (window.ResizeObserver) {
    // Catches viewport/layout changes that fire no resize event (and Blazor's first render).
    new ResizeObserver(function () { window.mbrpn.fit(); }).observe(document.body);
}
window.mbrpn.fit();

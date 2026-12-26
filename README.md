# MB-RPN — an RPN financial calculator in Blazor WebAssembly

**MB-RPN** is a .NET Blazor WebAssembly financial calculator with its own dark, glowing
visual identity and an interactive history panel. It is an independent implementation
that is functionally compatible with the HP-12C: RPN stack discipline,
10-significant-digit arithmetic, the financial solvers, dates, statistics, and full
keystroke programming on the same keyboard layout, matching the documented behavior of
that calculator.

## Running

```
dotnet run --project src\MBRPN.Web        # dev server
dotnet test                                # engine test suite (handbook examples)
dotnet publish src\MBRPN.Web -c Release    # static site in bin\Release\net10.0\publish\wwwroot
```

Requires the .NET 10 SDK.

## Deploying to GitHub Pages

One-time setup:

1. `gh auth login` (GitHub CLI, interactive).
2. `gh repo create mbrpn --public --source . --push` — creates the repo and pushes `main`.
3. After the first deploy (step below), enable Pages once:
   `gh api repos/{owner}/mbrpn/pages -X POST -f "source[branch]=gh-pages" -f "source[path]=/"`
   (or Settings → Pages → Deploy from a branch → `gh-pages`).

Every deploy after that: run **`deploy.cmd`** (double-click, or `.\deploy.ps1`). It runs
the test suite, publishes a Release build, patches the output for Pages (base href
`/mbrpn/`, the calculator pre-drawn into `index.html`, `.nojekyll`, `404.html`), and force-pushes it to the `gh-pages` branch. The
site is served at `https://<your-username>.github.io/mbrpn/` about a minute later.
The repo must stay public for free Pages hosting; the deployed app's saved state lives
under the `github.io` origin, separate from localhost.

### How it loads fast

- **Static shell** — `tools\MBRPN.Shell` renders the calculator to HTML and puts it in the
  published `index.html`, so it is on screen before .NET starts. Its display says
  "Loading" until the buttons respond. Clicks and keys made in the meantime are queued and
  replayed.
- **Offline cache** — a service worker stores the app on the first visit, so later visits
  need no network. After a deploy, the first visit starts with the old version while the
  new one downloads, then reloads to show it. If the calculator is already in use by then,
  the next visit shows it instead.

Neither applies to `dotnet run`, which always loads the current code.

### Installing it as an app

The site is a PWA (`wwwroot\manifest.webmanifest`), so it can be installed and then opens
in its own window, online or not:

- **Chrome or Edge on a computer** — the install icon at the right of the address bar.
- **Android** — browser menu → *Install app* or *Add to Home screen*.
- **iPhone or iPad** — Share → *Add to Home Screen*.

The icons are drawn in `tools\icons\icon.svg`; after editing it, run
`tools\icons\render.ps1` to remake the PNGs.

## Projects

| Project | What it is |
|---|---|
| `src\MBRPN.Engine` | UI-independent calculator engine. `CalculatorEngine.Press(KeyId)` in, `DisplayState` out; interaction history with structured replay. |
| `src\MBRPN.Web` | Blazor WASM front end: dark-tech CSS faceplate, glowing SVG seven-segment display, help and history panels, keyboard mapping, localStorage continuous memory. |
| `tools\MBRPN.Shell` | Deploy step that renders the calculator into the published `index.html`. |
| `tests\MBRPN.Engine.Tests` | xUnit suite (177 tests) driving the engine key-by-key and asserting on display text, using the handbook's worked examples, plus history recording/replay, the examples and walkthroughs of the help, and rename-verification tests. |

## What's implemented

- **RPN stack** — X/Y/Z/T, LAST X, exact stack-lift rules (ENTER/CLx/Σ+ disable lift,
  T replicates on drop), 10-digit mantissa entry, EEX, CHS.
- **Display** — FIX 0–9 with thousands separators, scientific mode (f .), overflow
  `9.999999 99`, mantissa peek (f CLEAR PREFIX), RND.
- **Math** — + − × ÷, yˣ, 1/x, √x, LN, eˣ, n!, FRAC, INTG, %, Δ%, %T with HP domain errors.
- **Storage** — R0–R9, R.0–R.9, STO arithmetic (`STO + 4`), Error 1 on overflow.
- **TVM** — n, i, PV, PMT, FV with the store-vs-compute rule, BEGIN/END modes, odd periods
  (simple or compound via `STO EEX`, C annunciator), n rounded up as on the real unit,
  iterative i solver, 12× / 12÷, CLEAR FIN.
- **AMORT** — per-payment interest rounded to the current FIX setting (results depend on
  the display setting, exactly like the hardware); INT (360- and 365-day simple interest).
- **NPV / IRR** — CF₀/CFⱼ/Nⱼ stored in the real machine's registers, grouped discounting,
  bracketing solver, Errors 3/7.
- **Bonds** — f PRICE / f YTM, semiannual actual/actual with the final-period simple-interest case.
- **Depreciation** — SL, SOYD, DB with salvage floor.
- **Dates** — D.MY / M.DY, g DATE with weekday digit, g ΔDYS (actual + 30/360), Error 8.
- **Statistics** — Σ+/Σ− into R1–R6, x̄/ȳ, x̄w, s, linear estimates x̂,r / ŷ,r.
- **Programming** — P/R, 8 lines growing to 99 by converting registers (7 lines each),
  keycode display (`43,33 00`), R/S, SST/BST, GTO nn, GTO . nn editing, PSE, x≤y, x=0,
  g MEM (`P-08 r-20`), non-blocking run loop in the UI.
- **Continuous memory** — full state persists to localStorage; ON toggles the display off
  without losing anything.
- **Key feedback** — keys glow on hover, sink when pressed (by mouse, touch or keyboard) and
  click. The click is synthesized with Web Audio.
- **Help** — the panel at the top right shows what a key does when you point at it or press it,
  and explains errors. When idle it is a searchable list of topics. A topic opens as a
  walkthrough that follows your keys, takes your own numbers, and marks the next key on the
  calculator, with a worked example below it. The texts are in `src\MBRPN.Engine\Help`, and
  the tests key in every example.
- **Interactive history** — the panel below the help records meaningful
  operations (coalesced number entry + operation, e.g. `100 ENTER`, `25 +` with its
  result). Every entry is stored structurally as its logical key sequence; clicking one
  replays exactly that operation against the calculator's **current** state (no snapshot
  restore) and records itself as a new entry. Clear button empties it; history is
  session-only. On narrow screens both panels move below the calculator; in mobile-landscape
  full-screen mode they are hidden.

## Keyboard shortcuts

digits `0–9` `.` `Enter` `+ − × ÷` `%` — as printed. `f` `g` prefixes; `s` STO, `r` RCL,
`n` `i`, `p` PV, `m` PMT, `v` FV, `c` CHS, `e` EEX, `y` yˣ, `x` x≷y, `d` R↓, `q` 1/x,
`l` %T, `Space` R/S, `↓` SST, `Backspace`/`Delete` CLx, `Esc` ON.

## Fidelity notes

- Numbers are stored as a 10-significant-digit decimal mantissa plus exponent (±99),
  mirroring the HP-12C's BCD registers, so `1 ÷ 3 × 3 = 1.00` and FIX rounding behave
  like the hardware. Transcendentals compute in double precision and round back to 10 digits.
- Iterative solvers (i, IRR, YTM) bracket and bisect exactly the classes of roots the
  handbook documents, and report the handbook's error numbers when no single answer exists.
- The 7-segment display, teal/violet shifted legends, CLEAR rule, and tall ENTER key are
  drawn entirely with CSS/SVG — no images. The layout matches the HP-12C keyboard; the
  visual identity (graphite case, glowing segments) is MB-RPN's own.
- On touch devices the keyboard-shortcut hints are hidden and the calculator scales to
  the viewport; in landscape it fills the screen edge-to-edge like a real calculator
  (`mbrpn.fit()` in `wwwroot/js/interop.js`; append `?mobile=1` to preview on desktop).

## License

MIT — see [LICENSE](LICENSE).

## Trademark notice

MB-RPN is an independent implementation and is not affiliated with, authorized by, or
endorsed by HP Inc. HP and HP-12C are trademarks of HP Inc., used here only to describe
compatibility.

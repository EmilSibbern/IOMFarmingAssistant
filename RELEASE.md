# Release checklist

## Sprint 6 display checks

Verified locally with the Docker release build at 1280 pixels wide and 375 × 812 CSS pixels. All 92 Release tests passed, including 25 formatter cases. Mobile coverage used a resized browser viewport.

1. Start in a fresh browser profile. Confirm Overview shows Tin on Floor 1 at **23.04K** per hour with Gaming and two places selected.
2. Open Display settings with Enter. Choose Scientific and three places. Check for **2.304E+4** and a hover value of **23040**.
3. Press Escape and open Best Ore. Select Standard, check **23,040**, reload, and confirm Standard and three places are still selected.
4. At mobile width, open Best Veins. For Stone Vein, switch Scientific from zero to one place. Confirm **2E+2** becomes **1.9E+2** while the underlying rate stays **192**. Check the preview and ensure the controls fit.
5. Restore Gaming and two places. Confirm both the settings and results update without a page reload.

## Local verification · 2026-12-20

These checks apply to the Sprint 5 build using the v3.4.6 calculator snapshot. Production deployment is a separate decision.

### Build and hosting

From the repository root with Docker Compose v2, run the following. The image build restores .NET dependencies in the SDK stage. The runtime needs only Docker.

```sh
docker compose config --quiet
docker compose build --no-cache
docker compose up -d --build
docker compose ps
docker compose exec -T web nginx -t
docker compose exec -T web id -u
```

- [x] Built without the layer cache and rehearsed standard Compose startup. The web service reached healthy status and ran as UID 101.
- [x] Nginx accepted its configuration. The published web root contained neither source directory nor .env file.
- [x] Loaded /, /ore, /veins, /stats and /import directly on http://localhost:5080. CSS, mine.svg and the fingerprinted Blazor bootstrap script returned HTTP 200 with correct content types. Missing CSS and framework script paths returned 404.
- [x] Confirmed the published app boots and calculates in Chrome. The local port binds to loopback. A database, migrations, secrets and persistent server volumes are unnecessary.

### Calculation and profile checks

Use the .NET 10 SDK for development checks.

```sh
dotnet restore
dotnet format --verify-no-changes --no-restore
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
dotnet list package --vulnerable --include-transitive
```

- [x] Formatting passed. Release build had zero warnings and errors. All 67 tests passed. NuGet reported no known vulnerable packages from the configured sources.
- [x] Matched 792 cached default screen and rate values, 492 ore rates and 960 vein rates. These counts overlap in scope and are not counts of unique player profiles. See [reference methods](CALCULATIONS.md).
- [x] Verified that changing target, importing stats and editing a profile preserve agreement between dashboard and calculator results. Starter Tin shows floor 1 at 23,040 per hour. Stone shows floors 1–8 at 192 per hour.
- [x] Verified modified Tin at 86,400 per hour, imported Wonderland on floor 109 at 1,899.757 per hour, forced drone comparisons, tied groups, unavailable research, World 4 filtering, missing inputs, zero yields and temporary Veinmorpher changes.
- [x] Rejected malformed input without replacing a profile. Verified manual and imported values after reload, reset cancellation and confirmation, corrupt data protection and failed-write warnings.

### Anonymous browser checks

Use a fresh browser profile and synthetic inputs. Never use a player's actual data in a test log.

- [x] Ran both calculators at 360 and 1440 pixels in Chrome. Checked all five primary routes at 320, 360, 390, 768 and 1160 pixels without page-width overflow.
- [x] Verified keyboard focus through navigation into page controls, skip-link focus on main content, keyboard disclosure controls and slider adjustment. Checked initial visible controls at 360 pixels for at least 24 pixels in width and 44 in height.
- [x] Reviewed text and input contrast. White on the primary violet measured 6.32:1, muted text on card backgrounds 8.17:1 and field outlines against cards 3.93:1. These are targeted checks, not a formal accessibility certification.
- [x] Added a unique test marker to an ignored JSON property. Inspected request URLs, headers, bodies, browser console, local profile and Compose logs. No marker appeared. The application made only local GET requests during the run, with no WebSocket connection. Recognized values remain readable in local storage on this browser profile.

### Discrepancies and release decision

An initial skip link moved the URL without reliably focusing the content. Explicit focus passed the retest. The version footer now shows the resolved data version. No rate discrepancies remain in the tested scenarios. Any new mismatch blocks release until the source, inputs and expected results are reconciled and the tests pass again.

The test inputs include synthetic JSON and offline evaluations of workbook formulas. No actual player export or live Google Sheets recalculation was used. Browser testing used Chrome viewport simulation. Other browsers, physical mobile devices and public HTTPS routing remain unverified.

## Production procedure · pending separate approval

- [ ] Confirm the release commit, target domain, Dokploy project, previous working revision and explicit approval for production deployment.
- [ ] In Dokploy use the repository root, compose.yaml and service web. Supply WEB_PORT only if needed to avoid loopback conflicts. Route the HTTPS domain to internal port 8080. Do not expose a database or publish an additional public port.
- [ ] Verify container health and HTTPS. Repeat the direct-route, asset, anonymous sample import and default calculation checks on the target origin. Localhost profiles do not transfer to a different origin.
- [ ] If checks fail, stop the rollout. Restore the previous working revision through Dokploy under the applicable approval. Recheck health and routes. Preserve local storage and avoid clearing player profiles.

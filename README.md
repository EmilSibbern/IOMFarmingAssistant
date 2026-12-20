# IOM Farming Assistant

A browser-only Blazor WebAssembly tool for comparing ore and vein farming floors.
The current version supports local profiles, game imports, Best Ore and Best Veins.

## Best Veins

Open [Best Veins](http://localhost:5080/veins) after starting Compose. Select any of the 21 veins. Locked entries explain the missing world or research requirement. The natural zone shows where the vein normally spawns. Portal drops can make a floor outside that zone the best choice.

The recommendation compares the best **Drone off** and **Drone on** rates. Select either card to inspect its ranking. Equal rates share a row. **Show all** expands beyond the first five groups. Enable **Include World 4 floors** to consider World 4 for earlier veins.

Set spawn, income, research and Veinmorpher values under **My stats → Veins** for manual profiles. A blank research count assumes the vein is unlocked within your world, while zero blocks all veins. Double spawn applies through the specified research count. For imported profiles, open **Veinmorpher chances** on the calculator to adjust the two values absent from the export. These overrides reset when leaving the page. See [vein reference cases](CALCULATIONS.md#best-veins-verification).

## Best Ore

Open [Best Ore](http://localhost:5080/ore) after starting Compose. Select an ore in an unlocked world. The top card shows the recommended setup. Select **Drone off** or **Drone on** to compare the rankings without changing your saved equipment. The comparison shows the first 20 positive results and can expand to all eligible floors. To include World 4 for earlier ores, use the checkbox after unlocking World 4.

Use **Edit my stats** to adjust your profile, save and return to the calculator. Your selected ore stays active during navigation while unlocked. A reload starts with Tin. For manual portals, select World 2 or above, enable the Void Drone in Drones and set its chance in Portals. Fuel and World 4 upgrades affect the multiplier. Imported profiles use the supplied multiplier. The zero-chance recommendation follows the sheet even when both setups yield the same amount.

A warning indicates when bomb damage cannot reliably clear a floor in one hit. Rates assume one hit per screen. Imported profiles with crafting data also receive bomb advice. See [reference cases](CALCULATIONS.md#best-ore-verification) for reproducible examples.

## Player setup

1. Open **Import** and paste the JSON from the game's Stats screen or EXPORTSTATS. **Try sample** provides a synthetic profile.
2. Select **Review import**. Check recognized and missing values before applying. Each import replaces the previous imported snapshot. Missing fields remain blank. Unrecognized fields are ignored.
3. In **My stats**, switch between Manual and Imported. To edit an imported profile, choose **Copy to manual** and confirm replacement of your manual values. You can also start in Manual without an export.
4. Choose a category or search by name or export key. Enter percentages in percentage points, for example 25 for 25%. Select **Save changes** and reload to verify. **Reset all stats** requires confirmation and clears both profiles.

The game export stays in browser memory during review. Only recognized values, manual edits and the selected mode persist in local storage under `iom.player` (schema 1). Profiles are local to the browser and site origin. Anyone using that browser profile can see them. A read failure protects existing storage until an explicit reset. Write failures leave changes in memory for the session.

See the [export field index](IMPORT.md). The importer accepts JSON objects up to two million characters. It stores raw percentage points for later calculations. The two steak fields share one timer. Research accepts a count or a list of enabled flags. Manual-only controls include World 4 speed reduction, six portal bonuses and both Veinmorpher chances. Tests use synthetic inputs derived from the workbook. Compatibility with an unmodified live game export remains unverified.
See the [sprint plan](SPRINTPLAN.md) and [calculation map and reference examples](CALCULATIONS.md).

## Local preview

Run `docker compose up -d --build` with Docker Compose v2 and open http://localhost:5080.
Check health with `docker compose ps`. Stop with `docker compose down`.
The optional WEB_PORT setting in .env.example changes the loopback binding.
No credentials, host .NET runtime, database, migrations or persistent server volumes are required.

## Development

Use the .NET 10 SDK (container build uses 10.0.400).
Run `dotnet build -c Release`, `dotnet test -c Release` and `dotnet format --verify-no-changes`.
For hot reload run `dotnet watch --project src/Iom.Web`.
The Web project renders in the browser. Iom.Core embeds version 3.4.6 game data and floor shares. Iom.Tests checks table integrity and default rates across 132 floors.
Use synthetic fixtures only. Keep real player exports out of Git and Docker contexts.

## Dokploy

After separate production approval, use the same compose.yaml and route HTTPS to service web on internal port 8080.
The local port is loopback-only. Choose an unused WEB_PORT if sharing a host.
The production image serves published static files with unprivileged Nginx.
The development server adds debugging and hot reload. Neither mode needs an application API.
Verify the container health, browser startup and deep links after rollout.

# IOM Farming Assistant

A browser-only Blazor WebAssembly tool for comparing ore and vein farming floors and planning fishing upgrades.
Choose an ore and a vein on **Overview** to see the recommended floors, hourly yields and Void Drone advice side by side. The starter profile shows example rates until you import or save stats. Open **Compare ore floors** or **Compare vein floors** to inspect alternative setups. The dashboard always shows the recommendation, even if you inspect the other drone state.

The app shares the selected targets, World 4 switches and imported Veinmorpher adjustments between pages. Reloading resets those temporary choices. Saved profiles stay in this browser. Expand **Missing stats** to see which defaults affect the estimate. On a calculator, open **How the recommendation works** for the contributing rates and multipliers.

## Navigation

**Mining** contains Best Ore and Best Veins. **Fishing** contains Optimal Fishing, Legendary Fishing and Fish Farming Cards. Select a category or focus it and press Enter, then Tab to a calculator. Escape or clicking outside closes the dropdown. Direct URLs and Overview shortcuts still work.

## Optimal Fishing

Open [Optimal Fishing](http://localhost:5080/fishing) from Overview or the main navigation. Select the dock you farm to evaluate tier 2 power and polychrome gains. Each row identifies the dock and fish slot that pays for the next level. **Docks** shows the next boat unlock. **Gems & progress** tracks gilds and tributes independently of fish costs.

Import EXPORTSTATS or open **My stats → Fishing**. Enter upgrade levels, then use Fishing enhancements, Fishing cards and Fishing bonuses as needed. Fishing totals are optional overrides for aggregate values like rod power. When experimenting on a manual copy of an import, clear any totals you want calculated from levels. Save changes before returning. The dock selection lasts for the current session.

See [calculation assumptions](CALCULATIONS.md#optimal-fishing) and [supported fishing fields](IMPORT.md#fishing).

## Legendary Fishing

Open [Legendary Fishing](http://localhost:5080/legendary-fishing) from Overview or the main navigation. Search for a fish or dock and combine the dock and status filters. Filters leave the overall totals unchanged. Each fish lists both tribute costs and rewards, the card bonuses and the gilding price.

Choose **Edit legendary progress** to set the catch and tribute stage and card tier for each dock. Save changes before returning. Imports stay read-only until copied to manual. Both fishing pages read the same fields, so no profile migration is needed. See [legendary progress](CALCULATIONS.md#legendary-fishing).

## Fish Farming Cards

Open [Fish Farming Cards](http://localhost:5080/fish-farming-cards) to compare 44 regular and 11 legendary cards. Filter by dock, current tier or name. Card rankings use average time, Dock comparison selects the fastest matching drop in each dock, and Sushi costs ranks by expected consumption. Expand the table to see every lock reason. Overview shows the fastest eligible drop across all docks.

Automatic mode compares docks independently using your full setup. Switch it off to place the fisherman and divide drones across unlocked docks. Advanced settings cover Lootbugs, daily playtime, Angler Suit, fuel, game speed and Sushi ticks. These simulation choices reset on reload, switching profiles or replacing an import. Shared progress persists through **My stats → Fishing cards** or EXPORTSTATS. Edit tick speed and other bonuses under the fishing categories.

See [card calculations and assumptions](CALCULATIONS.md#fish-farming-cards).

## Display settings

Open the sliders button in the header to change number notation and choose 0–3 decimal places. The preview and calculated values update immediately. Hover over a result to see the underlying value. For example, the starter Tin rate of 23,040 per hour displays as follows with two decimal places.

| Mode | Display |
| --- | --- |
| Gaming (default) | 23.04K |
| Scientific | 2.3E+4 |
| Standard | 23,040 |

Gaming uses K, M, B, T, Qa, Qi, Sx, Sp, Oc, No and Dc in steps of 1,000, followed by aa, ab and so on. The default is two decimal places. Trailing zeros disappear and rounding can promote a value to the next suffix. A nonzero value that would round to zero uses scientific notation.

Preferences stay in this browser under `iom.display`, separate from player profiles. If storage is unavailable, the selection lasts for the current page session. Raw stat inputs, floor identifiers and the calculations behind rankings keep their original values.

## Best Veins

Open [Best Veins](http://localhost:5080/veins) after starting Compose. Select any of the 21 veins. Locked entries explain the missing world or research requirement. The natural zone shows where the vein normally spawns. Portal drops can make a floor outside that zone the best choice.

The recommendation compares the best **Drone off** and **Drone on** rates. Select either card to inspect its ranking. Equal rates share a row. **Show all** expands beyond the first five groups. Enable **Include World 4 floors** to consider World 4 for earlier veins.

Set spawn, income, research and Veinmorpher values under **My stats → Veins** for manual profiles. A blank research count assumes the vein is unlocked within your world, while zero blocks all veins. Double spawn applies through the specified research count. For imported profiles, open **Veinmorpher chances** on the calculator to adjust the two values absent from the export. These overrides reset on reload, importing a replacement profile or switching profiles. See [vein reference cases](CALCULATIONS.md#best-veins-verification).

## Best Ore

Open [Best Ore](http://localhost:5080/ore) after starting Compose. Select an ore in an unlocked world. The top card shows the recommended setup. Select **Drone off** or **Drone on** to compare the rankings without changing your saved equipment. The comparison shows the first 20 positive results and can expand to all eligible floors. To include World 4 for earlier ores, use the checkbox after unlocking World 4.

Use **Edit my stats** to adjust your profile, save and return to the calculator. Your selected ore stays active during navigation while unlocked. A reload starts with Tin. For manual portals, select World 2 or above, enable the Void Drone in Drones and set its chance in Portals. Fuel and World 4 upgrades affect the multiplier. Imported profiles use the supplied multiplier. The zero-chance recommendation follows the sheet even when both setups yield the same amount.

A warning indicates when bomb damage cannot reliably clear a floor in one hit. Rates assume one hit per screen. Imported profiles with crafting data also receive bomb advice. See [reference cases](CALCULATIONS.md#best-ore-verification) for reproducible examples.

## Player setup

1. Open **Import** and paste the JSON from the game's Stats screen or EXPORTSTATS. **Try sample** provides a synthetic profile.
2. Select **Review import**. Check recognized, skipped and missing values before applying. Invalid optional fields are listed with a warning and left blank. Cancel to keep the previous import. Each import replaces the previous imported snapshot. Missing fields remain blank. Unrecognized fields are ignored.
3. In **My stats**, switch between Manual and Imported. To edit an imported profile, choose **Copy to manual** and confirm replacement of your manual values. You can also start in Manual without an export.
4. Choose a category or search by name or export key. Enter percentages in percentage points, for example 25 for 25%. Select **Save changes** and reload to verify. **Reset all stats** requires confirmation and clears both profiles.

The game export stays in browser memory during review. Only recognized values, manual edits and the selected mode persist in local storage under `iom.player` (schema 1). Profiles are local to the browser and site origin. Anyone using that browser profile can see them. A read failure protects existing storage until an explicit reset. Write failures leave changes in memory for the session.

See the [export field index](IMPORT.md). The importer accepts JSON objects up to two million characters. It stores raw percentage points for later calculations. Expired Golden Steak timers import as zero. Research accepts a count or a list of enabled flags. Manual-only controls include World 4 speed reduction, six portal bonuses and both Veinmorpher chances. Tests use synthetic inputs derived from the workbook. A live export also passed local import and reload checks. No player export is stored in this repository.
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
The Web project renders in the browser. Iom.Core embeds v3.4.6 game data and calculates ore and vein yields in the browser. Iom.Tests checks data integrity, import and profile handling, dashboard results, rate comparisons and rankings.
Use synthetic fixtures only. Keep real player exports out of Git and Docker contexts.

## Dokploy

After separate production approval, use the same compose.yaml and route HTTPS to service web on internal port 8080.
The local port is loopback-only. Choose an unused WEB_PORT if sharing a host.
The production image serves published static files with unprivileged Nginx.
The development server adds debugging and hot reload. Neither mode needs an application API.
Verify the container health, browser startup and deep links after rollout.

## Sources and limitations

The reference is [IOM Best Floor To Farm v3.4.6](https://docs.google.com/spreadsheets/d/1I6nTBpxTeCsIN23_CvTRw1Nyqn1qBTZKlJAIpIv9n8w/edit?gid=548859560). Its Welcome sheet credits **CrisRody and Metzli** as original maintainers. This independent calculator uses a fixed data snapshot. Its reference game version is v2.2.64. Updating the source sheet does not update the application.

See the [calculation map and comparison results](CALCULATIONS.md), [sprint plan](SPRINTPLAN.md) and [release checklist](RELEASE.md). The reference tests use cached default values and offline evaluations of workbook formulas. They cover synthetic imports. They do not prove compatibility with every game version, live game export or recalculation in Google Sheets. Actual rates can be lower when a screen takes multiple hits. No accounts, synchronization or server-side profile backups are available.

# Calculator reference · version 3.4.6

Source [IOM Best Floor To Farm](https://docs.google.com/spreadsheets/d/1I6nTBpxTeCsIN23_CvTRw1Nyqn1qBTZKlJAIpIv9n8w/edit?gid=548859560), reviewed 2026-12-20. The Welcome tab credits CrisRody and Metzli as original maintainers. The link can change. The files in this commit freeze the numeric inputs and default results for this version.

## Reproduce the baseline

Use the default manual values, World 1, Tin on Best Ore and Stone Vein on Best Veins. No account or export is needed to run the local checks. Run `dotnet test -c Release` and inspect [DefaultRates.csv](tests/Iom.Tests/DefaultRates.csv). Each floor f corresponds to source row f + 1.

| Case | Expected results | Source |
|---|---|---|
| Tin, floor 1 | 10 nodes × 0.8 × 2,880 screens/hour = 23,040 per hour. Relative value 0.8. | Floors U2, Best Ore X34 and AB38 |
| Tin, floor 2 | 14,400 per hour, relative value 0.5. Floor 1 improves on floor 2 by 60%. | Floors U3, Best Ore AB39 and E20 |
| Stone Vein | Floors 1–8 tie at 2,880 / 15 = 192 per hour. Floor 9 yields zero. The top group scores 1. | Best Veins AJ2:AJ10, AA20, C20:D20 |
| Zero portal chance | Forced Void yields the same rates. Both E11 cells show No for this World 1 setup. | Floors V2:V133 and Best Veins AK2:AK133 |

The CSV columns after Floor correspond to Floors Q, Best Veins AF, Floors U, Floors V, Best Veins AJ and Best Veins AK. These are cached per-floor values before the unlocked-world filter. The independent manual-default calculation in ReferenceTests checks 792 values, including inaccessible floors. It is a baseline for later calculators. It does not establish parity for modified stats.

## Data lineage

[Embedded tables](src/Iom.Core/Data) use one-based IDs and inclusive ranges. Preserve source order when refreshing them.

| Table | Floors columns | Rules |
|---|---|---|
| Floors | A2:H133 | World caps 42, 72, 102, 132. Primary ID is half the floor rounded up plus max(0, floor((f − 13) / 6)). Secondary is next. E:F split 80/20 on odd floors and 50/50 on even floors. G:H resolve names. |
| Ores | AT2:BA87 | Carry world labels down. Row minus one is ID. Use AU name, AV cost and numeric AX health. Blank AZ reduction means zero. BA is an optional critical tier. AY is dynamic. |
| Veins | AK2:AP22 | Name, floor endpoints, rarity and ore endpoints. Magma starts on floor 9 with primary ore 5 but its portal range starts at ore 6. Keep the two ranges independent. |
| Modifiers | AA2:AH24 | Match all intervals containing f. I uses maximum golden chance or the player default. J, K, M and N multiply rainbow, golden ore, portal and speed factors respectively, default 1. L adds prismatic adjustments, default 0. |

On refresh, compare C:D lookups to G:H, verify row counts and unique keys, check the zone boundaries, then recapture reference columns from the same version. Review changed outputs before updating tests. Keep player exports outside the repository.

## Input selection and shared logic

JSON A5 accepts an export. B2 requests loading. The named flag Is_JSON_Loaded reads I1, which requires the success message in A6. G supplies the key, H the zero-based offset when present, I extracts a value, J interprets it and K supplies the calculator input. See the [key and consumer index](IMPORT.md). Preserve missing values separately from zero. For example K3 converts a percent to a fraction capped at 1. K16 supplies unlocked worlds and K34 supplies nodes.

| Dependency | Best Ore | Best Veins |
|---|---|---|
| Selection, W4 override | E5, E7 | E5, E7 |
| Manual chance and multiplier pairs | P:Q rows 5, 9, 13, 17, 30, 34 → V5:V16 | P:Q rows 5, 8, 11 → V7:V12 |
| Manual output and nodes | Q26, Q23 → V17:V18 | Q23, Q20, Q17 → V5, V6, V13 |
| Portal settings | G24:I24, M5, M8, L:M rows 12, 15, 19 → V19:V27 | G33:I33 and same L:M controls → V14:V22 |
| Speed, W3 bypass, W4 reduction, world | I35, I39, I43, I19 → V28:V31 | Q29, Q33, Q37, I28 → V23:V26 |

Imported speed starts with JSON K12. Remove the current floor speed modifier and active world penalty using K15 before applying the candidate floor factors. Q and AF use 3,600 / 1.25 screens per hour times speed and N, then 0.7 in W3 unless bypassed or 1 minus reduction in W4. Numeric manual W4 reduction accepts percentages or fractions, rounds to tenths and clamps to 0.2–0.8.

## Ore path

1. AD4 builds the world list. Floors Y2 identifies the ore. S sums its matching shares. T sums share divided by ore ID for each ID at least Y2.
2. P combines the better of the two golden ore outcomes with V17, golden floor expectation and nested rainbow, galactic and prismatic effects. Clamp the adjusted prismatic chance to [0,1].
3. Base U = nodes × S × P × Q. Portal R = min(M × Y3, 1) / V19 for positive chance, otherwise 1. Y3 preserves uncapped chance. Y4 weights normal through galactic portal multipliers by exclusive probabilities from AA17:AA23. Void V replaces S with (1 − R × V19) × S + R × Y4 × T.
4. AA38 takes the top two positive base results. AA42 takes up to 20 positive Void results under the world cap, excluding W4 unless E7 or ore ID > 66. Rank by descending yield then ascending floor. X38 and X42 drive E11, favoring base on ties. Zero chance uses imported K47 or manual world ≥ 2. AB normalizes against X34 or X35. C20:E21 present floors, scores and improvement.
5. Imported bomb advice E13 uses V49 comparing Y71 with Y70. Transmuter must win strictly. Floors AY applies AZ reduction and guaranteed crit multipliers to JSON bomb damage, respecting BA tier requirements and strict damage > health. W checks both ores.

## Vein path

1. V53 matches the vein. V54:V58 read its zone, rarity and ore range. V59 assigns worlds at vein IDs 6, 11 and 16. JSON K70 gates research and K71 enables doubled spawn.
2. V61 blends nodes with capped spawn per rarity using I19. V62 combines golden, rainbow and other income effects using I22. AG marks in-zone floors. AM counts eligible ore IDs up to each node ID divided by that ID. AH weights those fractions by floor shares.
3. AE adjusts portal chance for the floor. AI blends AG with AH × V67 using the adjusted chance when V63 enables Void. AJ = V61 × AI × AF × V6 × V62. AK forces Void. AA17 and AA18 compare the best forced and unassisted rates. E11 handles unavailable veins, ties and the zero-chance fallback.
4. AA23 filters positive unlocked results, restricting W4 unless E7 or V59 = 4. Sort by rate descending then floor ascending. Start a new group when the drop exceeds 1e-9 times the previous rate. Show up to five groups, normalize by AA20 and collapse contiguous floor labels.

## Export limitations

The XLSX contains DUMMYFUNCTION wrappers in JSON (151), Best Ore (30), Best Veins (4) and Floors (884). They affect JSON parsing, dynamic lists, interval filters and spilled ranking results. Some cells retain only a cached value or an error, including AY2. Never substitute those errors for player stats. Use the original Sheets formulas and recalculated comparison cases for imported profiles, nonzero portal effects, bomb decisions and full ranking checks in later sprints.

## Best Ore verification

Run `dotnet test -c Release --filter FullyQualifiedName~OreTests`. The [test inputs](tests/Iom.Tests/OreTests.cs) and [independent rate fixture](tests/Iom.Tests/OreRates.csv) use the v3.4.6 reference. Each pair below gives the leading floor and ore per hour. Rates shown here are rounded to three decimal places.

| Profile | Drone | Expected | Actual | Advice |
|---|---|---|---|---|
| Default Tin | Off | 1 · 23,040 | 1 · 23,040 | Off |
| Default Tin | On | 1 · 23,040 | 1 · 23,040 | Equal yield |
| Modified Tin | Off | 1 · 46,080 | 1 · 46,080 | Lower yield |
| Modified Tin | On | 1 · 86,400 | 1 · 86,400 | On |
| Imported Omeletite | Off | 73 · 389,965.363 | 73 · 389,965.363 | Off |
| Imported Omeletite | On | 73 · 302,396.013 | 73 · 302,396.013 | Lower yield |

- **Default** uses World 1, 10 ores per screen and 1× speed. Floors 1 and 2 score 0.8 and 0.5. The independently recalculated values also match the cached U and V columns.
- **Modified manual** uses World 2 with the Void Drone equipped and fueled at grade 1, 25% portal chance, 50% golden floor chance and a 3× golden floor multiplier. The top four drone floors are 1, 2, 3 and 4 at 86,400, 64,800, 26,880 and 24,000.
- **Imported** uses the synthetic Export constant in OreTests. Select Omeletite and include World 4. Floor 89 at 1.05× converts to 2× base speed after removing 0.75 and 0.7 factors. The best two unassisted floors are 73 and 74. The first four drone floors are 73, 74, 75 and 76.

### How the reference was produced

An independent offline evaluator read the arithmetic expressions from the XLSX export. It applied manual inputs or synthetic JSON J/K values to Best Ore V5:V31, V50, V52, V63 and V65:V71, then evaluated AA12, portal weights AA17:AB23 and Floors Y2:Y5. For each floor it substituted the source row A:N into the P2:V2 expressions. The resulting CSV stores U and V for 42, 72 and 132 floors respectively. The tests compare all 492 rates to five decimal places and check the full positive ordering by yield descending and floor ascending.

This check covers the workbook calculation path for those scenarios. It does not execute Google Sheets' JSON text parser or its spilled sorting functions. Inputs for the imported case are synthetic. Version-specific behavior on other game exports remains unverified.

### Interpretation

The efficiency column divides the rate by the best rate in the selected comparison. The sheet score divides it by X34 or X35. Missing stats use the defaults described in the calculator. The portal chance keeps its uncapped value until the local floor penalty is applied. One-shot warnings use strict greater-than damage and guaranteed critical tiers. A warning does not change the rate. Imported crafting advice compares Y70 and Y71 when the necessary crafting fields exist and the denominator is nonzero.

## Best Veins verification

Run `dotnet test -c Release --filter FullyQualifiedName~VeinTests`. The [scenarios](tests/Iom.Tests/VeinTests.cs) use version 3.4.6. Each cell below shows the best floors and veins per hour. The report rounds rates to three decimals. The test compares seven decimal places.

| Profile | Drone | Expected | Actual | Recommendation |
|---|---|---|---|---|
| World 1 Stone | Off | 1–8 · 192 | 1–8 · 192 | Off at zero chance |
| World 1 Stone | On | 1–8 · 192 | 1–8 · 192 | Equal yield |
| World 2 Magma | Off | 9–18 · 864 | 9–18 · 864 | Lower yield |
| World 2 Magma | On | 18 · 1,056 | 18 · 1,056 | On |
| World 3 Industrial | Off | 85–88 · 29,079 | 85–88 · 29,079 | Off |
| World 3 Industrial | On | 88 · 19,356.393 | 88 · 19,356.393 | Lower yield |
| Imported Wonderland | Off | 103–108 · 1,625.702 | 103–108 · 1,625.702 | Lower yield |
| Imported Wonderland | On | 109 · 1,899.757 | 109 · 1,899.757 | On |
| Imported Industrial | Off | 85–88 · 2,322.432 | 85–88 · 2,322.432 | Lower yield |
| Imported Industrial | On | 93 · 3,209.880 | 93 · 3,209.880 | On |

### Reproduction

- Stone uses the unmodified World 1 defaults. Floors 1–8 score 1. Floor 9 yields zero.
- Magma uses World 2, spawn 2×, income 3× and a fueled grade 1 Void Drone with 25% portal chance. The natural zone starts at floor 9 but portal eligibility starts at ore 6.
- Industrial uses World 3, spawn 2×, income 3×, grade 2 Void fuel, 50% portals and 50% golden portals at 2×. Golden, rainbow and gleaming chances are 25%, 40% and 50% with multipliers 2×, 3× and 4×. Veinmorpher chances are 10% and 30%.
- The synthetic World 4 export in VeinTests has 21 researched veins, 17 double-spawn upgrades, 150% portal chance and speed 1.05× on floor 89. Select Wonderland, then Industrial with World 4 included. Floor 109 can beat the Wonderland zone through portal drops alone.

### Reference method and limitations

The [rate fixture](tests/Iom.Tests/VeinRates.csv) was generated independently of the C# engine. An offline evaluator read the arithmetic expressions from the XLSX export, supplied the corresponding manual cells or synthetic JSON J/K inputs and evaluated Best Veins V5:V26, speed and portal helpers, V61:V67 and AM node fractions. It substituted each floor’s source values in AE:AK, forcing V63 off and on to compare AJ and the forced AK column. Default results were cross-checked against the saved AJ and AK values for World 1.

The five scenarios cover 42, 72, 102, 132 and 132 floors. Tests compare all 960 rates and both positive orderings. Additional cases check locked worlds, research, zero yield, chance crossover, stacked multipliers and adjacent rate grouping within 1e-9 relative tolerance. Crossover checks use a 50% Stone portal chance and base multipliers 0.99×, 1× and 1.01×. Only the last one recommends the drone.

The offline evaluation does not execute the live Sheets parser or dynamic ranking functions. Imported scenarios use synthetic data. Missing research is treated as unknown, with an explicit warning for imports. Manual research counts can simulate progression even though the original sheet checks those counts only for imports.

## Optimal Fishing

Source [Obefish](https://docs.google.com/spreadsheets/d/18_K3KlY_ewqjb26oirX8qVdWVPhGBC-qVrUdKQ1KedE/edit?gid=668200856#gid=668200856), Control-Upgs and Fish Farming Cards. Prices and zero-based fish IDs are embedded in FishingData.cs. No live sheet access is required.

- Evaluate one level at a time. Divide its target fish cost by expected fish per hour, starting with no inventory. The rod and all drones fish the target dock, with power divided by the fish rating and capped at 9.99. Apply the card, income, shiny and super shiny factors and expected ticks per hour divided by dock ticks. Additional active-play and event ticks are excluded.
- Rank eligible gains by (fractional growth per hour)^1.5 divided by the absolute natural logarithm of hours. The constant 100,000 in BB cancels in comparisons. At exactly one hour a positive gain gets first priority. Boats and zero gains remain visible below positive upgrades.
- Each dock has four regular gilds, one legendary gild and two tributes. The full cost is 15,171,500 gems. Enhancement and skill spending are excluded.
- Reference rows 3–5 give rod 10 fish, 20% growth, 8h 20m, drone 12 fish, 30%, 17h, boat 15 fish, 61h 15m. FishingTests checks these cases and exercises every price entry. Advanced combinations have not all been compared to live sheet results.

## Legendary Fishing

The [Legendary Fishing worksheet](https://docs.google.com/spreadsheets/d/18_K3KlY_ewqjb26oirX8qVdWVPhGBC-qVrUdKQ1KedE/edit) supplies the costs and bonuses in B3:Y30. The sheet uses icons for resources. Names were checked against the [game data reference](https://github.com/andreivoinea/aiom/blob/HEAD/packages/data/src/fishing/fishing.ts) and [Obelisk Guide](https://obeliskguide.com/wiki). Search accepts Solarys and Melting Gobbous alongside Solaris and Melting Gibbous.

- Each dock has four goals, one catch, two tributes and one legendary gild. The catch and tribute stage comes from fishing_legendary_tribute_levels_array. A card level of 2 or higher in fishing_legendary_card_levels_array counts as gilded. Missing entries count as zero. Card and catch progress are independent.
- Remaining gems sum unpaid tributes and legendary gilds, starting at 14,891,000. Optimal Fishing includes another 280,500 in regular gilds. Costs show full requirements without subtracting inventory.
- The sheet lists base, gilded and polychrome bonuses. Infernal ownership is tracked without extrapolating an additional bonus. Sheet suffix q is displayed as Qa in Gaming notation.

## Fish Farming Cards

The [Fish Farming Cards worksheet](https://docs.google.com/spreadsheets/d/18_K3KlY_ewqjb26oirX8qVdWVPhGBC-qVrUdKQ1KedE/edit) supplies D3:BF22 and B25:B56. Names follow [public game data](https://github.com/andreivoinea/aiom/blob/HEAD/packages/data/src/fishing/fishing.ts) in export order. Missing levels count as zero. Each owned tier includes the lower tiers.

- Each dock gets a separate full-power comparison in automatic mode. Manual assignments share one fisherman and the profile’s drone capacity. Tick frequency combines the clock, active Lootbug and Angler contributions before applying double, triple and 5× bonuses. The 19-minute Angler cooldown loses 40 seconds per suit level, so the simulator rejects levels above 28.
- Regular yield uses the same power cap, card and shiny multipliers as Optimal Fishing. Divide yield per success by 1,500 × 1.1^fishIndex for Base or ten times that for Polychrome. Tier 2 raises both thresholds 100-fold. Infernal uses 100 billion or 200 billion. Base requires gilding and Infernal drops require Volcano Tribute II.
- Legendary cards require four Polychrome or higher cards. Round the fourth fish power ratio to two decimals, take the integer part and divide by 150,000. Apply the Angler fuel bonus and divide by three for Infernal. The worksheet has no legendary fish/hour yield.
- For probability p per success and n successes per hour, hourly chance is 1 − (1 − p)^n and expected hours are 1/(pn). Sushi uses 100 divided by the drop probability for 100 Sushi. Chances cap at 100%. Very small probabilities retain precision even where the sheet displays zero.
- Starter Guppy yields 1.2 fish/hour, 0.079971% hourly chance, 1,250 average hours and about 884.31 Sushi. FishCardTests checks all 44 row-14 rates with both boats unlocked and no other bonuses.

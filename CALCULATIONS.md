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

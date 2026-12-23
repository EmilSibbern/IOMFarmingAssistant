# IOM Farming Assistant

[Project](https://github.com/users/EmilSibbern/projects/4) · [Milestones](https://github.com/EmilSibbern/IOMFarmingAssistant/milestones)

Follow tasks in order. Story milestones indicate final acceptance. No estimates or dates assigned. Production deployment requires separate approval.

## User stories
- [US01 · Reliable game data and calculation accuracy](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/1)
- [US02 · Import game stats](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/2)
- [US03 · Manually configure player stats](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/3)
- [US04 · Remember player settings](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/4)
- [US05 · Find the best floor for ore](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/5)
- [US06 · Compare ore farming efficiency](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/6)
- [US07 · Receive drone recommendations](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/7)
- [US08 · Find the best floor for veins](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/8)
- [US09 · Compare vein farming efficiency](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/9)
- [US10 · Understand calculation results](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/10)
- [US11 · View a personalized dashboard](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/11)
- [US12 · Use the application on mobile](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/12)
- [US13 · Use the application privately without registration](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/13)
- [US14 · Run and maintain the application](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/14)
- [US15 · Choose how farming numbers are displayed](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/43)
- [US16 · Choose the best fishing upgrade](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/47)
- [US17 · Track legendary fishing progression](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/52)
- [US18 · Find the most efficient fish cards to farm](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/58)
- [US19 · Import game stats reliably](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/66)
- [US20 · Navigate calculators by category](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/67)

## [Sprint 1 — Foundation and spreadsheet analysis](https://github.com/EmilSibbern/IOMFarmingAssistant/milestone/1)

Start the container and show documented formula dependencies and verified reference data.

**Completed 2026-12-20.** The Compose container passed its health check. All 10 tests passed, including 792 comparisons with the manual defaults. See the [calculation map](CALCULATIONS.md), [import index](IMPORT.md) and [reference tests](tests/Iom.Tests/ReferenceTests.cs). Modified player profiles and full calculator parity remain scheduled for later sprints.

- [S1.1 · Initialize solution and project structure](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/15) · Stories #14, #1 · Dependencies None
- [S1.2 · Configure Docker, Compose and development environment](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/16) · Stories #14 · Dependencies #15
- [S1.3 · Document spreadsheet formulas and dependencies](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/17) · Stories #1 · Dependencies #15
- [S1.4 · Extract and validate game data tables](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/18) · Stories #1 · Dependencies #17
- [S1.5 · Establish calculation reference tests](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/19) · Stories #1 · Dependencies #18

## [Sprint 2 — Game stats and player configuration](https://github.com/EmilSibbern/IOMFarmingAssistant/milestone/2)

Import a game export, edit stats and reload with saved values intact.

**Completed 2026-12-20.** Verified the [player setup workflow](README.md#player-setup) using synthetic game JSON. All 32 tests passed. Checked keyboard access and layout at 360 and 1160 pixels, manual edits, mode switching, reload, storage failures and confirmed reset in Chrome. A live player export was unavailable.

- [S2.1 · Implement the player stats model](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/20) · Stories #2, #3 · Dependencies #17
- [S2.2 · Implement JSON import and validation](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/21) · Stories #2, #13 · Dependencies #20
- [S2.3 · Build the dark application layout and navigation](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/22) · Stories #12, #13 · Dependencies #15
- [S2.4 · Implement manual stat editing](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/23) · Stories #3 · Dependencies #20, #22
- [S2.5 · Implement local storage and reset functionality](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/24) · Stories #4, #13 · Dependencies #21, #23

## [Sprint 3 — Best Ore calculator](https://github.com/EmilSibbern/IOMFarmingAssistant/milestone/3)

Select an ore and match floor rankings and drone advice against reference cases.

**Completed 2026-12-20.** All 46 tests passed. The [ore verification report](CALCULATIONS.md#best-ore-verification) covers 492 rates and both drone rankings for three profiles. Chrome checks covered selection, edits, expanded rankings, one-shot warnings, zero yield and synthetic import. US07 remains open for its Sprint 4 vein checks.

- [S3.1 · Implement floor and world calculations](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/25) · Stories #5 · Dependencies #19, #20
- [S3.2 · Implement portal and ore modifiers](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/26) · Stories #5 · Dependencies #25
- [S3.3 · Implement ore efficiency calculations](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/27) · Stories #5, #6 · Dependencies #25, #26
- [S3.4 · Implement drone recommendations](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/28) · Stories #7 · Dependencies #27
- [S3.5 · Build Best Ore results and comparison interface](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/29) · Stories #5, #6, #7 · Dependencies #28, #23
- [S3.6 · Verify Best Ore spreadsheet parity](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/30) · Stories #5, #6, #7 · Dependencies #29

## [Sprint 4 — Best Veins calculator](https://github.com/EmilSibbern/IOMFarmingAssistant/milestone/4)

Compare eligible vein floors and explain a setup matching reference cases.

**Completed 2026-12-20.** All 62 tests passed, including 960 vein rate comparisons. The [verification report](CALCULATIONS.md#best-veins-verification) records both drone states across four worlds. Chrome checks covered the World 4 toggle, portal-only recommendations, research restrictions, warnings, Veinmorpher adjustments, navigation and both calculators. US07 covers both ore and vein advice.

- [S4.1 · Implement vein eligibility and world restrictions](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/31) · Stories #8 · Dependencies #25
- [S4.2 · Implement vein spawn and income modifiers](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/32) · Stories #8 · Dependencies #31
- [S4.3 · Implement vein efficiency calculations](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/33) · Stories #8, #9 · Dependencies #32
- [S4.4 · Implement Void Drone comparisons](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/34) · Stories #7, #9 · Dependencies #33, #28
- [S4.5 · Build Best Veins results and comparison interface](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/35) · Stories #8, #9 · Dependencies #34
- [S4.6 · Verify Best Veins spreadsheet parity](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/36) · Stories #8, #9, #7 · Dependencies #35

## [Sprint 5 — Dashboard, quality and release preparation](https://github.com/EmilSibbern/IOMFarmingAssistant/milestone/5)

Demonstrate both calculators on desktop and mobile with passing compatibility checks and a tested deployment guide.

**Completed 2026-12-20.** All 67 tests passed. Chrome verified dashboard agreement, calculator workflows, keyboard navigation and privacy. A clean Docker build passed the local startup rehearsal. See the [release checklist](RELEASE.md) for reproduction steps, limitations and the separate production approval step.

- [S5.1 · Build the dashboard and recommendation summaries](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/37) · Stories #11 · Dependencies #30, #36
- [S5.2 · Implement calculation explanations and contextual help](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/38) · Stories #10 · Dependencies #37
- [S5.3 · Complete responsive design and accessibility checks](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/39) · Stories #12 · Dependencies #38
- [S5.4 · Complete regression and spreadsheet compatibility testing](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/40) · Stories #1, #13 · Dependencies #39
- [S5.5 · Verify Docker configuration and hosting readiness](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/41) · Stories #14 · Dependencies #16, #40
- [S5.6 · Complete documentation, credits and release checklist](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/42) · Stories #14 · Dependencies #41

## [Sprint 6 — Number notation and display preferences](https://github.com/EmilSibbern/IOMFarmingAssistant/milestone/6)

Choose Gaming, Scientific or Standard and 0–3 decimals on desktop and mobile. Verify immediate updates on Overview, Best Ore and Best Veins, reload persistence, precise hover values and unchanged calculation results.

**Completed 2026-12-20.** All 92 Release tests passed. The local Docker build passed desktop and mobile viewport checks, including keyboard controls, live formatting and reload persistence. See [display checks](RELEASE.md#sprint-6-display-checks).

- [S6.1 · Format farming values in three notations](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/44) · Story #43 · Dependencies #42
- [S6.2 · Add responsive display settings and live results](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/45) · Story #43 · Dependencies #44
- [S6.3 · Verify display preferences and document behavior](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/46) · Story #43 · Dependencies #45

## [Sprint 7 — Optimal Fishing](https://github.com/EmilSibbern/IOMFarmingAssistant/milestone/7)

Choose the next fishing upgrade, check dock and gem requirements, verify sheet examples, saved stats and responsive navigation, and pass regression checks.

**Acceptance passed.** All 101 Release tests passed. Compose configuration, Docker build and container health passed. Chrome checks at 320, 390, 1024 and 1440 pixels covered Overview, rankings, dock changes, gem progress, saving, reloading and importing. See [calculation assumptions](CALCULATIONS.md#optimal-fishing).

- [S7.1 · Match sheet rates, docks and gem costs](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/48) · Story #47 · Dependencies #46
- [S7.2 · Connect manual and imported fishing stats](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/49) · Story #47 · Dependencies #48
- [S7.3 · Show fishing rankings and Overview](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/50) · Story #47 · Dependencies #49
- [S7.4 · Verify and document Optimal Fishing](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/51) · Story #47 · Dependencies #50

## [Sprint 8 — Legendary Fishing](https://github.com/EmilSibbern/IOMFarmingAssistant/milestone/8)

Compare both tribute tiers and cards across 11 docks. Verify shared manual and imported progress, gem totals, responsive layouts, regression tests and Docker.

**Acceptance passed.** All 109 Release tests passed. Checked 121 prices and amounts against the sheet, both tiers of rewards and 33 card bonuses. Compose validation, Docker build and Chrome checks passed at 320, 390, 1024 and 1440 pixels. See [legendary progress](CALCULATIONS.md#legendary-fishing).

- [S8.1 · Extract legendary fish, tribute costs and rewards](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/53) · Story #52 · Dependencies #51
- [S8.2 · Integrate legendary fishing with player profiles](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/54) · Story #52 · Dependencies #53
- [S8.3 · Build the Legendary Fishing category and filters](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/55) · Story #52 · Dependencies #54
- [S8.4 · Add progress summaries and remaining gem calculations](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/56) · Story #52 · Dependencies #55
- [S8.5 · Verify spreadsheet accuracy, responsiveness and documentation](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/57) · Story #52 · Dependencies #56

## [Sprint 9 — Fish Farming Cards](https://github.com/EmilSibbern/IOMFarmingAssistant/milestone/9)

Compare 55 cards by time and Sushi, verify allocations and shared progress against the workbook, and pass mobile, desktop, Docker and regression checks.

**Acceptance passed.** All 119 Release tests passed including 44 regular yields, Lake probabilities and Sushi, tier gates and manual allocations. Chrome at 320, 390, 1024 and 1440 pixels passed direct navigation, filters, profile reload, import and cross-page progress checks. Compose validation, image build and container health passed. See [calculation assumptions](CALCULATIONS.md#fish-farming-cards).

- [S9.1 · Extract fish data and spreadsheet formulas](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/59) · Story #58 · Dependencies #57
- [S9.2 · Implement farming rates and card probabilities](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/60) · Story #58 · Dependencies #59
- [S9.3 · Implement drone allocation and advanced bonuses](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/61) · Story #58 · Dependencies #60
- [S9.4 · Implement Sushi costs and card progression](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/62) · Story #58 · Dependencies #61
- [S9.5 · Build the calculator, rankings and filters](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/63) · Story #58 · Dependencies #62
- [S9.6 · Integrate shared profiles and Overview recommendations](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/64) · Story #58 · Dependencies #63
- [S9.7 · Verify spreadsheet accuracy, responsiveness and documentation](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/65) · Story #58 · Dependencies #64

## [Sprint 10 — Navigation and import reliability](https://github.com/EmilSibbern/IOMFarmingAssistant/milestone/10)

Import expired timers, warn about invalid optional fields and preserve saved profiles. Navigate all five calculators on desktop and mobile. Pass regression tests and Docker checks.

**Acceptance passed.** 133 Release tests passed. Compose validation, image build and container health passed. Chrome at 320, 390, 1024 and 1440 pixels passed import, reload, keyboard navigation, dropdown dismissal, direct URLs and Overview shortcuts. Touch was exercised at 320 and 390 pixels. Partial imports and cancellation preserved manual settings. See [import review](IMPORT.md#import-review).

- [S10.1 · Fix negative Golden Steak timer imports](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/68) · Story #66 · Dependencies #65
- [S10.2 · Handle invalid optional stats with import warnings](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/69) · Story #66 · Dependencies #68
- [S10.3 · Add Mining and Fishing dropdown navigation](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/70) · Story #67 · Dependencies #69
- [S10.4 · Implement responsive and accessible dropdown behavior](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/71) · Story #67 · Dependencies #70
- [S10.5 · Verify imports, navigation and regression tests](https://github.com/EmilSibbern/IOMFarmingAssistant/issues/72) · Stories #66 and #67 · Dependencies #69 and #71

# Calculation map in progress

Source: [IOM Best Floor To Farm v3.4.6](https://docs.google.com/spreadsheets/d/1I6nTBpxTeCsIN23_CvTRw1Nyqn1qBTZKlJAIpIv9n8w/edit?gid=548859560).
The Welcome tab credits CrisRody and Metzli as original maintainers.

| Area | Observed behavior | Verification still needed |
| --- | --- | --- |
| JSON A5, I3 and J3 | Normalizes a raw export and separates keys and values. | Map arrays and defaults, preserving zero versus missing values. |
| Best Ore AD4 | Selects the world-specific nonempty ore list using V31. | Trace manual and imported inputs through each rate and drone decision. |
| Floors A:H | Worlds end at floors 42, 72, 102 and 132. C and D index the ore list in AU. Odd floors use 80/20 and even floors use 50/50. Floor 1 starts with Tin and Copper. | Verify every ore index and world transition against the source. |
| Floors I:L | Inclusive intervals in AA:AB select modifiers. Golden floor uses maximum, rainbow and golden ore use products, prismatic changes sum. | Check overlapping ranges, empty ranges and downstream rates. |
| Best Veins AA17:AA18 | Compares rates subject to unlocked world and W4 eligibility. E7 and V59 affect the cutoff. | Compare forced Void and default outcomes for all eligible worlds. |

The XLSX export wraps some Google Sheets calculations in DUMMYFUNCTION and stores fallback results.
Those cached results cannot validate changes to input scenarios. Compare against recalculated source cases before claiming parity.
Only the basic ore split is implemented so far.

# Proposal 0034: Coverage (D8) and domain-vs-controller coverage (P9) are advisory

- **Number:** 0034
- **Filed:** 2026-12-21
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** as for [proposal 0032](0032-retire-d10-test-quality.md). Making D8 and P9 advisory lets
  CCA stop executing test suites to read them.
- **Moves scores:** yes.
- **Status:** Accepted by [decision 0034](../decisions/0034-coverage-is-advisory.md)

## Problem

D8 ("Code Coverage", *"How much of the code is actually exercised by tests"*) and P9 ("Domain vs controller
coverage") are scored. A coverage figure exists in only two ways, and neither can be compared across producers:

1. **The producer executes the suite.** Over the 15,374 repositories of proposal 0032, D8 has a reading on **5,352
   (35 %)**; the median is 4.8 and **1,952 read 0**, most of them suites that ran but could not pass where the scan
   runs. The figure measures whether a suite runs in that producer's sandbox as much as how much of the code it
   exercises, so two producers with different sandboxes publish different numbers for the same commit. Of 26 settled
   disputes, 25 were settled as false.
2. **The repository carries a report.** Nobody can vouch for its age, its origin or what it measured, and anyone can
   write one; a scored figure read from it could be moved by writing a file.

The fact itself (how much of the code the team's own tests exercise, and whether that report is kept current) is worth
telling a team and a buyer. It is not a number producers can be compared on.

## Change

In the next rubric version: D8 and P9 are marked **advisory** in the catalog (`"advisory": true`). They keep their ids
and definitions; a producer may still report them, and they take no part in any lens or the headline, like every
other advisory dimension.

## Effect on published scores

Recomputed exactly ([0032-0034-recomputation.md](0032-0034-recomputation.md)): D8 has a reading on 6,547 published
repositories; 4,750 move (4,502 up, 248 down), median **+0.47**, 5th-95th percentile −0.02 to +5.60, extremes −4.71 to
+10.30; **838 bands change**: 815 up (779 Weak → Adequate), 23 down. P9: 219 move, median 0.00; 15 bands change (14 up).

## Alternatives considered

- **Score coverage from a carried report.** It can be written by hand to move a score.
- **Retire D8.** Coverage is a figure buyers ask for; as advisory it is still reported where a producer has it.

## Questions for the decider

1. Advisory, or retired?

# Proposal 0032: Retire D10, test quality

- **Number:** 0032
- **Filed:** 2026-12-21
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains CCA, an engine that produces CAI evidence and that computed the
  measurement below, and the Assure, Assert and Assay products of Canine Development built on it; the proposer also
  owns code measured by CAI. Retiring D10 also removes work CCA spends time on. The proposer is also the acting
  maintainer, i.e. the decider ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** yes.
- **Status:** Accepted by [decision 0032](../decisions/0032-retire-d10-test-quality.md)

## Problem

D10 ("Test Quality", production-readiness lens, scored, ceiling rung Prevented) is defined as *"Whether the tests
truly assert behaviour rather than just running the code."* Measured against the evidence
[decision 0013](../decisions/0013-a-dimension-enters-the-standard-on-evidence.md) asks of a dimension, over the latest
completed measurement of each of 15,374 repositories measured by one producer between 2026-11-21 and 2026-12-21:

1. **Activation.** 6,849 repositories (45 %) carry a reading; the others have no test suite the producer can read.
2. **Saturation.** Of the 6,849, 5,646 (**82 %**) read 9.5 or more; the median is 10.
3. **Disputes.** 674 findings were disputed and settled. **670 were settled as false** (the producer corrected its
   detector), 4 stood. A dimension whose findings are wrong in 99 % of the settled cases does not tell a team where
   its tests fail to assert.
4. **The construct.** Whether a test "truly asserts behaviour" is a judgement on each test; what implementations read
   instead (assertion counts, empty tests, mocks that verify nothing) is close to ceiling on almost every suite that
   exists, and where it is not, the settled disputes say the reading is mostly wrong.

## Change

In the next rubric version: D10 is removed from the catalog. Its id is retired and never reused. The
production-readiness lens is computed from its remaining dimensions.

## Effect on published scores

Recomputed exactly by the reference scorer over every published delivery
([0032-0034-recomputation.md](0032-0034-recomputation.md)): of 7,883 published repositories with a D10 reading, 5,113
move (661 up, 4,452 down), median **−0.09**, 5th-95th percentile −1.51 to +0.15, extremes −5.65 to +7.67;
**150 bands change**: 19 up, 131 down (119 Adequate → Weak).

## Alternatives considered

- **Keep it and correct the detector.** The disputes record corrections since October; the dimension still sits at
  the ceiling for 82 % of the suites it reads, so a corrected detector would fail 0013's saturation bar.
- **Make it advisory.** Nobody needs producers compared on it (0013); a producer may keep the advice as its own.

## Questions for the decider

1. Retire the id outright?

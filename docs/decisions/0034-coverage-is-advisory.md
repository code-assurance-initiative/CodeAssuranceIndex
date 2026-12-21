# Decision 0034: Coverage (D8) and domain-vs-controller coverage (P9) are advisory

- **Decision:** 0034
- **Date:** 2026-12-21
- **Decided by:** Jimmy Borch, for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0034: Coverage (D8) and domain-vs-controller coverage (P9) are advisory](../proposals/0034-coverage-is-advisory.md)
- **Outcome:** Accepted as written; its question answered below.
- **Supersedes:** nothing.

## Conflicts and recusals

As for [decision 0032](0032-retire-d10-test-quality.md). Nobody else can decide today, so nobody recused.

## Comment

None. The comment period is paused until the steering group exists
([decision 0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md)). The decision is recorded, its
reasons are written and it is reversible.

## Reasons

- A coverage figure read by executing the suite measures the producer's sandbox as much as the code: readable on 35 %
  of repositories, and 1,952 of those read 0.
- A coverage figure read from a report the repository carries can be written by hand; a score must not move with it.
- The figure is still worth telling a team and a buyer, so it stays as advice rather than being retired.

## The exact effect

Recomputed by the reference scorer before this decision ([0032-0034-recomputation.md](../proposals/0032-0034-recomputation.md)).
All 18,661 published headlines were reproduced to within 0.05 first. D8: of 6,547 repositories with a reading, 4,750
move (4,502 up, 248 down), median +0.47; **838 bands change**: 815 up, 23 down. P9: 219 move, median 0.00; 15 bands
change.

## Answers to the proposal's questions

1. **Advisory.** D8 and P9 keep their ids and definitions and take no part in any lens or the headline.

## What took effect

- Proposal 0034's status, and the proposal and decision indexes.

## What did not yet take effect

- **The rubric version.** Marking D8 and P9 advisory takes effect in the next rubric version, published through the
  rubric gate with this decision linked.
- **Producers' implementations.** Each producer follows when it measures under that version.

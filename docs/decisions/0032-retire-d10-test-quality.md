# Decision 0032: Retire D10, test quality

- **Decision:** 0032
- **Date:** 2026-12-21
- **Decided by:** Jimmy Borch, for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0032: Retire D10, test quality](../proposals/0032-retire-d10-test-quality.md)
- **Outcome:** Accepted as written; its question answered below.
- **Supersedes:** nothing.

## Conflicts and recusals

The proposer and the decider are the same person, who maintains CCA and the Assure, Assert and Assay products of
Canine Development, and whose engine computed the measurement behind the proposal and spends time on the dimension it
retires. The change applies to every producer alike and its effect was recomputed by the reference scorer over every
published delivery. Nobody else can decide today, so nobody recused.

## Comment

None. The comment period is paused until the steering group exists
([decision 0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md)). The decision is recorded, its
reasons are written and it is reversible; the steering group may revisit it when it exists.

## Reasons

- 82 % of the suites it reads sit at 9.5 or more: it fails decision 0013's saturation argument.
- 670 of 674 settled disputes found its findings false.

## The exact effect

Recomputed by the reference scorer before this decision ([0032-0034-recomputation.md](../proposals/0032-0034-recomputation.md)).
All 18,661 published headlines were reproduced to within 0.05 first. Of 7,883 repositories with a D10 reading, 5,113
move (661 up, 4,452 down), median −0.09; **150 bands change**: 19 up, 131 down.

## Answers to the proposal's questions

1. **Retired outright.** D10's id is never reused.

## What took effect

- Proposal 0032's status, and the proposal and decision indexes.
- D10's id is retired and never reused.

## What did not yet take effect

- **The rubric version.** Removing D10 from the catalog takes effect in the next rubric version, published through the
  rubric gate with this decision linked. Until then every published score stands under the rubric version its
  delivery names.
- **Producers' implementations.** Each producer follows when it measures under that version.

# Decision 0033: Retire D11, test reliability

- **Decision:** 0033
- **Date:** 2026-12-21
- **Decided by:** Jimmy Borch, for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0033: Retire D11, test reliability](../proposals/0033-retire-d11-test-reliability.md)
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

- 95 % of the suites it reads sit at 9.5 or more: it fails decision 0013's saturation argument.
- It is readable on 29 % of repositories, and two runs in a scan observe flakiness only by chance.

## The exact effect

Recomputed by the reference scorer before this decision ([0032-0034-recomputation.md](../proposals/0032-0034-recomputation.md)).
All 18,661 published headlines were reproduced to within 0.05 first. Of 5,410 repositories with a D11 reading, 2,688
move (222 up, 2,466 down), median −0.03; **203 bands change**: 6 up, 197 down.

## Answers to the proposal's questions

1. **Retired outright.** D11's id is never reused.

## What took effect

- Proposal 0033's status, and the proposal and decision indexes.
- D11's id is retired and never reused.

## What did not yet take effect

- **The rubric version.** Removing D11 from the catalog takes effect in the next rubric version, published through the
  rubric gate with this decision linked. Until then every published score stands under the rubric version its
  delivery names.
- **Producers' implementations.** Each producer follows when it measures under that version.

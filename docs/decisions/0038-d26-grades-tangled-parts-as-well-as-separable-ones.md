# Decision 0038: D26 does not grade an oversized project's tangled parts

- **Decision:** 0038
- **Date:** 2026-12-23
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0038: D26 grades an oversized project's tangled parts as well as its separable ones](../proposals/0038-d26-grades-tangled-parts-as-well-as-separable-ones.md)
- **Outcome:** Rejected.
- **Supersedes:** nothing.

## Conflicts and recusals

The proposer and the decider are the same person. His engine produces CAI evidence and he owns code measured by CAI. A rejection
leaves every score where it was. Nobody else can decide today, so nobody recused.

## Comment

None. The comment period is paused until the steering group exists
([decision 0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md)). The measurements below were posted on the
proposal's pull request before the decision.

## Reasons

A prototype of the rule was run on the Rust repositories that motivated the proposal and on the reference sample of
[decision 0037](0037-r9-reads-import-cycles-between-rust-modules-too.md): the 30 most-starred Rust repositories on GitHub, selected
by a rule fixed before any result was read. 24 were scored. The others are single small crates or have no Cargo graph.

- The motivating repositories score 8.8 to 9.8. Their multi-project penalty is spread over 28 to 55 crates, so crates with a tangled
  share of 0.58 to 0.86 barely move the score.
- The reference median is 8.9. 11 of the 24 reference repositories score below the lowest motivating one. One- and two-crate applications
  fall hardest (to 1.0, 3.0 and 4.8), because the modules of an application crate reference each other, as is normal.
- Weighting the penalty by lines instead of spreading it evenly over projects would lower the motivating repositories, but it would lower the
  single-crate reference applications as much.

The property measured does not separate the two groups, so the rule would move scores without telling a reader anything.

## Answers to the proposal's questions

1. **Not answered: the proposal is rejected.**
2. **Not answered: the proposal is rejected.** D26 for C# and Visual Basic .NET is unchanged.

## What took effect

- Proposal 0038's status, and the proposal and decision indexes.

## What did not yet take effect

Nothing. D26's definition is unchanged.

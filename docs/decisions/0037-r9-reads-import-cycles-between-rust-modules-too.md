# Decision 0037: R9 does not read import cycles between Rust modules

- **Decision:** 0037
- **Date:** 2026-12-23
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0037: R9 reads import cycles between Rust modules too](../proposals/0037-r9-reads-module-cycles-in-rust.md)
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

The proposal was meant to let R9 see a structural weakness in the Rust repositories that motivated it. A prototype of the rule was run
on those repositories and on a reference sample: the 30 most-starred Rust repositories on GitHub. The sample rule was fixed before any
result was read: skip archived repositories, those over 500 MB and those without a root Cargo.toml. 28 of the 30 had at least 20
production files.

- **As written** (10 − 1.5 per cycle − 0.1 per file in a cycle, parent⇄child edges counted), the score reaches 0 on half of all
  repositories measured, well-regarded ones included. The rule does not tell them apart.
- **Amended** to the share of production files in a module cycle, with parent⇄child edges left out: the reference median is 0.22,
  with quartiles from 0.14 to 0.34. The motivating repositories read 0.11 to 0.43, inside that range. Five well-regarded repositories
  read 0.43 or more.

Module cycles within a crate are common in well-regarded Rust code. No threshold on either scale separates the two groups, so the
property does not measure what the proposal set out to measure. A rule that scores well-regarded code as low as the code it was
written for would move scores without telling a reader anything.

## Answers to the proposal's questions

1. **Not answered: the proposal is rejected.** A size-relative R9 for every language is left to a later proposal with its own
   evidence, if any comes.

## What took effect

- Proposal 0037's status, and the proposal and decision indexes.

## What did not yet take effect

Nothing. R9's definition is unchanged.

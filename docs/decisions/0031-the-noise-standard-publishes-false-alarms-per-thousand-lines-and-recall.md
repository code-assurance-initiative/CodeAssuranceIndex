# Decision 0031: The Noise Standard publishes false alarms per 1,000 lines and recall

- **Decision:** 0031
- **Date:** 2026-12-20
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0031: The Noise Standard publishes false alarms per 1,000 lines and recall](../proposals/0031-the-noise-standard-publishes-false-alarms-per-thousand-lines-and-recall.md)
- **Outcome:** Accepted as written; its question answered below.
- **Supersedes:** the noise rate as the published figure of method `noise-1.0-draft`, from period 2026-12.

## Conflicts and recusals

The proposer and the decider are the same person. He maintains an engine that would submit under the standard and already publishes the
same pair of figures under its own method, so it is ready first. Against that: any participant counts its lines by the definition in
[production-code.md](../spec/production-code.md), the method is the same for every participant, and no result has been published under
the old version. Nobody else can decide today, so nobody recused.

## Comment

None. The comment period is paused until the steering group exists
([decision 0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md)).

## Reasons

- A share of findings moves with the code and with how much a tool reports. False alarms per 1,000 lines move with how often the tool says
  something untrue, per amount of code it read.
- Recall beside it makes silence visible: a tool that reports nothing has no false alarms and no recall.
- Every repository's lines in the publication lets a reader replay the arithmetic and see whether one repository carries the figure.

## Answers to the proposal's questions

1. **Yes.** A period is published under the version in force for it, and `noise-1.0-draft` defined a different publication. No result was
   published under it, so nothing already published is reinterpreted.

## What took effect

- Proposal 0031's status, and the proposal and decision indexes.
- Method version `noise-2.0` at `/api/noise/method`, effective from 2026-12, with its published figures, its line counting and its
  required fields.
- `/api/noise/publication` requires `repositories` and `clusterTallies`, refuses a period governed by `noise-1.0-draft`, and publishes
  `falseAlarmsPer1000Lines` with its interval, `estimatedFalseAlarms`, `linesScanned`, `findingsPer1000Lines`, `repositories`,
  `leaveOneOut` and recall. `/api/noise/published` serves the same.
- The compliance mark's wording names the published figures.

## What did not yet take effect

- **Participants' submissions.** A participant publishes under `noise-2.0` once its submission carries each repository's production lines.
- **A recency comparison in the new unit.** The recency strata publish as counts. Comparing false alarms per 1,000 lines between strata
  needs each repository's stratum on the publication, which a later change can add.

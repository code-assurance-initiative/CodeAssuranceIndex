# Decision 0036: The incidental-frontend rule of R4 applies to the other frontend dimensions

- **Decision:** 0036
- **Date:** 2026-12-22
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0036: The incidental-frontend rule of R4 applies to the other frontend dimensions](../proposals/0036-incidental-frontend-applies-to-all-frontend-dimensions.md)
- **Outcome:** Accepted as written; its two questions answered below.
- **Supersedes:** nothing.

## Conflicts and recusals

The proposer and the decider are the same person. He maintains an engine that produces CAI evidence and commercial
products built on it, and owns code measured by CAI. The problem was found by comparing his engine's readings with
another measurement service's published ratings of the same public repositories. The change lowers no bar for his
engine: it applies to every producer's R1, R2, R3, R7 and R10 alike, and the share it reads is counted by the
production-lines definition every producer already uses for decision 0024's share. Nobody else can decide today, so
nobody recused.

## Comment

None. The comment period is paused until the steering group exists
([decision 0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md)).

## Reasons

- R1, R2, R3, R7 and R10 read only the frontend files, and each folds as its own item of the code-health lens, worst
  first. Where the frontend is a small slice of a repository written in another language, a reading of that slice sets
  the lens of the whole repository: on the evidence repository, a slice of 2 % of the production code took the lens from
  60.8 to 32.9.
- R4 already holds the rule that a frontend under 15 % of the production lines does not decide its reading alone. The
  same files deserve the same rule in every dimension that reads them, and one definition, in the page every dimension
  already refers to for production lines, keeps the threshold from drifting between pages.
- The slice's findings are still reported; only the score of a slice that is incidental to the repository leaves the
  number.

## Answers to the proposal's questions

1. **The same 15 % as R4, one definition.** *Incidental frontend* is defined once, in
   [production-code.md](../spec/production-code.md#incidental-frontend), and every frontend dimension refers to it. A
   change to the threshold is a change to that one definition.
2. **Plain 15 % for R1, R2, R3, R7 and R10.** They are not measured whenever the frontend is incidental. R4 keeps its
   further condition: it is not measured only when, in addition, no loadable test exists and the repository is tested
   elsewhere. R4 reads whether tests reach the frontend; the other five read the frontend code itself, and have nothing
   to be tested elsewhere for.

## What took effect

- Proposal 0036's status, and the proposal and decision indexes.
- [production-code.md](../spec/production-code.md): a new section, *Incidental frontend*, with R4's threshold.
- [R1](../spec/dimensions/R1.md), [R2](../spec/dimensions/R2.md), [R3](../spec/dimensions/R3.md),
  [R7](../spec/dimensions/R7.md) and [R10](../spec/dimensions/R10.md), *Not measured when*: the line quoted in the
  proposal's *Change* section.
- [R4](../spec/dimensions/R4.md), *Thresholds*: *Incidental frontend* now refers to the shared definition; R4's own rule
  is otherwise unchanged.

## What did not yet take effect

- **The rubric version.** The new definitions take effect in the next rubric version, published through the rubric gate
  with this decision linked. Until then every published score stands under the rubric version its delivery names.
- **Producers' implementations.** Each producer follows when it measures under that version. For it to take effect,
  a producer:
  1. counts the repository's production lines, and those of JavaScript, TypeScript and HTML pages, as
     [production-code.md](../spec/production-code.md) defines them (the counts it already states in
     `productionLineShare.linesByLanguage`);
  2. when JavaScript, TypeScript and HTML pages together hold less than 15 % of the production lines, leaves R1, R2,
     R3, R7 and R10 out of the evidence bundle or sends them with no score, and still reports their findings;
  3. keeps R4's rule as it is, now read against the shared definition;
  4. records the change as a new measurement version of its engine, and stamps the deliveries it measures under the
     new rubric version.

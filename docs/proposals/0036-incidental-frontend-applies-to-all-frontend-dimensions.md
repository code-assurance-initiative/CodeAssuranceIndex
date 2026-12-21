# Proposal 0036: The incidental-frontend rule of R4 applies to the other frontend dimensions

- **Number:** 0036
- **Filed:** 2026-12-22
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that produces CAI evidence, and commercial products built on it, and owns
  code measured by CAI. The problem was found by comparing that engine's readings with another measurement service's published
  ratings of the same public repositories. He is also the acting maintainer, i.e. the decider
  ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** yes.
- **Status:** Accepted by [decision 0036](../decisions/0036-incidental-frontend-applies-to-all-frontend-dimensions.md)

## Problem

R4 already knows that a small JavaScript or TypeScript slice in a repository written in another language should not decide the
lens alone: it is not measured when "the frontend is incidental" (JavaScript, TypeScript and HTML pages under 15 % of production
lines) and the repository is tested elsewhere. R1 (type safety), R2 (complexity), R3 (large files), R7 (dead code) and R10
(duplication) read the same frontend files and have no such rule.

Each is folded as a separate item, worst first. On one public, mostly-Rust application measured on 21 December 2026, the
JavaScript was 2 % of production code (scripting preludes and a web host). R1 scored 0 (8 untyped files) and R3 scored 0 (4
files over 400 lines): two zero items set the code-health lens to 32.9, against 60.8 without the slice, and its siblings read
70-75. The finding is true of the slice; the lens reports it as the state of the whole repository.

## Change

Define **incidental frontend** once, in production-code.md, with R4's threshold: the production lines of JavaScript, TypeScript
and HTML pages together are less than 15 % of all the repository's production lines. In R1, R2, R3, R7 and R10, *Not measured
when*, add:

> - The frontend is incidental ([production-code.md](../production-code.md)).

R4 keeps its own rule, now referring to the shared definition.

## Effect on published scores

Repositories with a small frontend slice lose those items from code health where they were scored; the slice's findings are
still reported. Not yet measured over the corpus; the decider should have the count before deciding.

## Alternatives considered

- **Weight items by the share of code they read.** A size-weighted fold changes the fold for every lens; larger change.
- **Keep it.** A 2 % slice sets the lens of the whole repository.

## Questions for the decider

1. The same threshold as R4 (15 %), or a separate one?
2. R4 also requires "tested elsewhere"; the others have nothing to be tested elsewhere for. Plain 15 % for them?

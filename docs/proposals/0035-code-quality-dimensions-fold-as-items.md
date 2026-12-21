# Proposal 0035: Code-quality dimensions fold as items of the code-health lens, not as one category average

- **Number:** 0035
- **Filed:** 2026-12-22
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that produces CAI evidence, and commercial products built on it, and owns
  code measured by CAI. The problem was found by comparing that engine's readings with another measurement service's published
  ratings of the same public repositories. He is also the acting maintainer, i.e. the decider
  ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** yes.
- **Status:** Accepted by [decision 0035](../decisions/0035-code-quality-dimensions-fold-as-items.md)

## Problem

The code-health lens folds worst first (cai-scoring.md §4.1): its worst item weighs most. But D1 (function size), D2
(complexity), D3 (god classes), D4 (duplication) and D18 sit in one category, `code-quality`, which is averaged first
(§3: `category = 10 × Σ (score × coverage × confidence) / Σ confidence`). Only the average reaches the worst-first fold.

So a codebase whose complexity is at the floor is protected by its good duplication score. On one public Rust application
measured on 21 December 2026, D1 and D2 were at their floor of 2.0, D3 8.4 and D4 9.2: the category averaged 5.55 and the lens
read 72.6. Folded as items, as every other code-health dimension already is (R1, R2, R3, X1 … have no category), the same
readings give 52.2. The worst-first rule exists so that one bad property is not averaged away; the category does exactly that.

## Change

In the rubric catalog, remove the `code-quality` category: D1, D2, D3, D4 and D18 fold into the code-health lens as items at
`score × 10`, like the lens's other dimensions. In cai-scoring.md §2.3, remove `code-quality` from the category table.
`explicit-debt` (D17) is the same case and is treated the same way (question 1).

## Effect on published scores

Code-health lens scores fall where one of these dimensions is much worse than the others, and the headline with them. Not yet
measured over the corpus; the reference scorer can refold every published delivery under the changed catalog, and the decider
should have the count, median and range of the change, and bands changed, before deciding. A new rubric version.

## Alternatives considered

- **Keep the category, take its minimum.** A second fold rule for one category.
- **Keep it.** Leaves complexity averaged away by duplication.

## Questions for the decider

1. Remove `explicit-debt` as well (D17 alone in it, so no averaging today), for one rule?
2. The other lenses' categories (`architecture`, `testing`, `security`, …): the same question applies; this proposal is
   limited to code health, where the effect was found. Open a proposal for the others?

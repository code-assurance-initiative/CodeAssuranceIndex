# Proposal 0033: AX4 is not measured when the codebase names no layer and declares no rule

- **Number:** 0033
- **Filed:** 2026-12-22
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that produces CAI evidence, and commercial products built on it, and owns
  code measured by CAI. The problem was found by comparing that engine's readings with another measurement service's published
  ratings of the same public repositories. He is also the acting maintainer, i.e. the decider
  ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** yes.
- **Status:** Accepted by [decision 0033](../decisions/0033-ax4-is-not-measured-without-layers-or-rules.md)

## Problem

AX4 checks two things: that references between named layers point inward, and that declared dependency rules hold. Its page
says so, and then says: "A codebase with no layer names and no broken declared rule scores 10."

In that case nothing was checked. No module is named for a layer, so no reference can point the wrong way, and no rule was
declared, so none can be broken. The 10 is not a reading of the code; it is the absence of anything to read. It still folds
into the architecture lens as a full item, beside dimensions that did read something. On seven public Rust applications measured
on 21 December 2026 (crates with no layer names, no declared rules), AX4 contributed a 10 to every architecture score while the
dimension had nothing to judge.

## Change

In AX4.md, *Not measured when*, add:

> - No module or folder is named for a layer, and the repository declares no dependency rule. Nothing can point the wrong way
>   and nothing can be broken, so there is nothing to score.

In *What the result is not*, replace

> A codebase with no layer names and no broken declared rule scores 10.

with

> A codebase with layer names or declared rules and no violation scores 10. A codebase with neither is not measured.

## Effect on published scores

Every published delivery in which AX4 scored 10 with no layer-named module and no declared rule loses that item from its
architecture lens; the lens is then folded from what remains. Not yet measured over the corpus: the reference scorer can refold
every published delivery under the changed catalog, and the decider should have that count (how many, median and range of the
change, bands changed) before deciding.

## Alternatives considered

- **Keep the 10 and lower its weight.** The fold has no per-item weight but rank; a weight rule for one dimension is a special case.
- **Score it 5.** A number for nothing measured is still a claim.

## Questions for the decider

1. Measure the corpus effect before deciding (recommended), or decide on the principle?

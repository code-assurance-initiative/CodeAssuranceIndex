# Decision 0040: More kinds of software have a word

- **Decision:** 0040
- **Date:** 2027-01-01
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0040: More kinds of software have a word](../proposals/0040-more-kinds-of-software.md)
- **Outcome:** Accepted as written; its question answered below.
- **Supersedes:** nothing.

## Conflicts and recusals

The proposer and the decider are the same person. He maintains an engine that already gives these values, commercial products built on it,
and a yearly report that groups by the tags, so his engine and his company gain first. Against that: the values and their definitions are
in the standard, any producer may state them on the same terms (§2 of [subject-tags.md](../spec/subject-tags.md)), no producer has to,
and no score depends on them. Nobody else can decide today, so nobody recused.

## Comment

None was taken before adoption. The 14-day period (this change moves no number) runs after it, to **2027-01-15**, on the decision's pull
request or in an issue. An unresolved objection from a commenter not affiliated with the proposer reopens the decision.

## Reasons

- A comparison by kind of software is only as useful as the kinds it can name, and most codebases had none.
- Where an application runs is a property of the code whoever owns the platform; limiting it to one vendor's left out most software.
- A reader who sees how many codebases a panel says nothing about cannot take the rows for the whole.
- It costs nothing to a producer that does not state them, and no published score moves.

## Answers to the proposal's questions

1. **Yes.** The bar is §2's and is not raised for one value. The delivery carries the precision and the number, and a later check replaces them.

## What took effect

- Proposal 0040's status, and the proposal and decision indexes.
- The values in [subject-tags.md](../spec/subject-tags.md) §3, in `schemas/cai-delivery-1.0.schema.json` and on the survey page; package
  MINOR 1.6 in [cai-delivery-package.md](../spec/cai-delivery-package.md) §8.
- The row "None stated" in [corpus-sheet.md](../spec/corpus-sheet.md) §5, from the first sweep of a registry build that holds this decision.

## What did not yet take effect

- **Producers' deliveries.** A producer may state a value from the moment the registry runs a build with this decision in it, and only
  once it has checked it as §2 asks. Results already published carry it only when the codebase is measured again.

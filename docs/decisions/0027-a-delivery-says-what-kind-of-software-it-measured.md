# Decision 0027: A delivery says what kind of software it measured

- **Decision:** 0027
- **Date:** 2026-12-12
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0027: A delivery says what kind of software it measured](../proposals/0027-a-delivery-says-what-kind-of-software-it-measured.md)
- **Outcome:** Accepted as written; its two questions answered below.
- **Supersedes:** nothing.

## Conflicts and recusals

The proposer and the decider are the same person. He maintains an engine that already works out these tags, commercial products built on
it, and a yearly report that will use them, so his engine and his company gain first. Against that: every value and its definition is in
the standard, any producer may state the same values on the same terms, no producer has to, and no score depends on one. Nobody else can
decide today, so nobody recused.

## Comment

None. The comment period is paused until the steering group exists
([decision 0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md)).

## Reasons

- A reader who compares a codebase with others like it needs the same words for "like it" from every producer. Only the standard can own
  those words.
- What a codebase is belongs beside its languages, under the same signature, and apart from the evidence the score folds from.
- A tag is sometimes wrong. The reader is told how often the producer was right about that value, so nobody has to take the word for it.
- It costs nothing to a producer that does not want it, and no published score moves.

## Answers to the proposal's questions

1. **Yes**, 0.75 over at least 10 codebases. It may be raised when more than one producer states tags.
2. **Yes**, a language model may be a judge, when the judges work apart and do not see the producer's answer.

## What took effect

- Proposal 0027's status, and the proposal and decision indexes.
- [subject-tags.md](../spec/subject-tags.md), and `subject.tags` in [cai-delivery-package.md](../spec/cai-delivery-package.md) and in
  `schemas/cai-delivery-1.0.schema.json`: package MINOR 1.4.
- The survey page's section *What kind of software this is*, on pages whose newest delivery carries tags.

## What did not yet take effect

- **Producers' deliveries.** A producer may state tags from the moment the registry runs a build with this decision in it. Results already
  published carry none until the codebase is measured again.
- **Pages over many codebases.** No corpus page groups by a tag yet. One that does must say how many codebases carry it.

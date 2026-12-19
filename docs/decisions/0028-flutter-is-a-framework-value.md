# Decision 0028: Flutter is a framework value

- **Decision:** 0028
- **Date:** 2026-12-19
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0028: Flutter is a framework value](../proposals/0028-flutter-is-a-framework-value.md)
- **Outcome:** Accepted as written; its question answered below.
- **Supersedes:** nothing.

## Conflicts and recusals

The proposer and the decider are the same person. He maintains an engine that already gives this value, commercial products built on it,
and a yearly report that groups by the tags, so his engine and his company gain first. Against that: the value and its definition are in
the standard, any producer may state it on the same terms (§2 of [subject-tags.md](../spec/subject-tags.md)), no producer has to, and no
score depends on it. Nobody else can decide today, so nobody recused.

## Comment

None. The comment period is paused until the steering group exists
([decision 0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md)).

## Reasons

- Flutter is a common way to build an application for phones, and the list had no word for it, so two producers that know it would each
  have to say it in their own words, or not at all.
- It is a framework by the list's own definition: the production code is built on it, as its build files and code show. It is not a
  platform: it runs on several, which `android` and `ios` already name.
- It costs nothing to a producer that does not state it, and no published score moves.

## Answers to the proposal's questions

1. **Yes.** A value added to a closed list is an additive change that a reader on the older schema refuses, so it takes a MINOR of its own,
   and the signed `schemaVersion` names it. `flutter` is MINOR 1.5.

## What took effect

- Proposal 0028's status, and the proposal and decision indexes.
- `flutter` (Flutter) in [subject-tags.md](../spec/subject-tags.md) §3, in `schemas/cai-delivery-1.0.schema.json` and on the survey page;
  package MINOR 1.5 in [cai-delivery-package.md](../spec/cai-delivery-package.md) §8.

## What did not yet take effect

- **Producers' deliveries.** A producer may state `flutter` from the moment the registry runs a build with this decision in it, and only
  once it has checked the value as §2 asks. Results already published carry it only when the codebase is measured again.

# Decision 0032: CAI states how its dimensions relate to ISO/IEC 25010 and ISO/IEC 5055

- **Decision:** 0032
- **Date:** 2026-12-24
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0032: CAI states how its dimensions relate to ISO/IEC 25010 and ISO/IEC 5055](../proposals/0032-cai-states-how-its-dimensions-relate-to-iso-25010-and-iso-5055.md)
- **Outcome:** Accepted as written; its three questions answered below. The page is published only once it has been checked
  against the standards' own text (answer 1).
- **Supersedes:** nothing.

## Conflicts and recusals

The proposer and the decider are the same person. His engine produces CAI evidence, and a buyer who reads quality in ISO terms can
read CAI more easily after this, which helps every engine that produces CAI evidence, his included. Against that: the page moves no
score, names no producer, and every row quotes the dimension's own page. Nobody else can decide today, so nobody recused.

## Comment

None. The comment period is paused until the steering group exists
([decision 0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md)).

## Reasons

- Buyers, auditors and procurement read quality in the terms of these two standards. A mapping the standard states, row by row and
  each row justified from a dimension's own page, is checkable, while one left to every reader and vendor is not.
- The page claims no conformance and changes no definition, weight or score.
- A page meant to be read by auditors cannot rest on a secondary source, so it is checked against the standards first.

## Answers to the proposal's questions

1. **Buy both standards and check before publication.** The Initiative buys ISO/IEC 25010:2023 and ISO/IEC 5055:2021. The
   characteristic and sub-characteristic names, and the weakness lists with their counts, are checked against the purchased texts
   (their terms and definitions, and 5055's lists), and every row that differs is corrected in this pull request before it merges.
   The page quotes names and CWE ids only, never the standards' text. The secondary sources stay named on the page beside the
   standards themselves.
2. **Keep the mapping as written.** D32 and AXP1 map to confidentiality, and C4, C5 and ES3 to none. ISO/IEC 27701 as a third
   reference is left to a later proposal with its own evidence.
3. **Keep the rule.** A mapping quotes the dimension's own page, so a catalog dimension without a page is listed by name and not
   mapped. It gets its row in the same pull request that gives it a page.

## What took effect

On the merge of this pull request, after the check of answer 1:

- [iso-alignment.md](../spec/iso-alignment.md) and [iso-alignment.tsv](../spec/iso-alignment.tsv), listed in the specification's
  index.
- Proposal 0032's status, and the proposal and decision indexes.

## What did not yet take effect

Nothing that this decision adopts. Until the check is recorded on this pull request, the pull request is not merged and the page is
not published.

## The check of answer 1, 2026-12-27

Both standards were bought, and the page and its table were checked against them.

- **ISO/IEC 25010:2023, clause 3:** all nine characteristics and forty sub-characteristics match by name and grouping. One mapping
  was missing. The accessibility dimensions (AC1-AC6 and AXR1) now also contribute to user assistance, because the 2023 edition
  splits the earlier "accessibility" into inclusivity and user assistance, and its note names accessibility rules as a way to
  reach the latter.
- **ISO/IEC 5055:2021, clauses 6 and 7:** the lists taken from MITRE's view 1305 were not the standard's. They are now the
  standard's own:

  | Characteristic | Before | Now | Added | Removed |
  |---|---|---|---|---|
  | Reliability | 73 | 74 | CWE-391 | none |
  | Security | 78 | 73 | CWE-1057 | CWE-624, 764, 833, 917, 1058, 1096 |
  | Performance efficiency | 18 | 18 | none | none |
  | Maintainability | 28 | 29 | CWE-1121 | none |

- **Rows that changed because of it:** D1 and R2 count CWE-1121. X3 and D17 count CWE-391. PF3, X1 and X13 count CWE-833 under
  Reliability only.
- No definition, weight or score changed.

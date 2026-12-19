# Decision 0029: The corpus sheet reads overview first, and says how sure each figure is

- **Decision:** 0029
- **Date:** 2026-12-19
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0029: The corpus sheet reads overview first, and says how sure each figure is](../proposals/0029-the-corpus-sheet-reads-overview-first-and-says-how-sure-each-figure-is.md)
- **Outcome:** Accepted as written; its two questions answered below.
- **Supersedes:** nothing.

## Conflicts and recusals

The proposer and the decider are the same person. His engine produces most of the deliveries the sheet reads and states the subject tags
§5 reads, so his engine is the most visible on the sheet. Against that: the sheet is composed by the standard from published deliveries
whoever measured them, it names no producer, and the precision rule is the same for every row. Nobody else can decide today, so nobody
recused.

## Comment

None. The comment period is paused until the steering group exists
([decision 0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md)).

## Reasons

- The owner reviewed five mockups and a combined second version of the whole page, and chose the overview-first page with compact cuts
  and a section by kind of software.
- A count beside a median leaves the reader to work out how precise the median is. The light does that work by a rule the standard
  states, and keeps the count one hover away.
- The median's constant is measured on real scores, not assumed, and is published with how it was measured.

## Answers to the proposal's questions

1. **Yes, once, and said here.** The page shows the newest reading only, and a citation of the sheet names the day of the reading it
   cites. From this decision on, §6 is Series and §7 Elsewhere. A section that a reading cannot state is still absent with the others
   keeping their numbers.
2. **No.** The package, the schema, the rubric and every score are unchanged, so no package MINOR and no rubric version is minted. The
   change is recorded in the changelog and in the new specification page.

## What took effect

- Proposal 0029's status, and the proposal and decision indexes.
- [corpus-sheet.md](../spec/corpus-sheet.md), listed in the specification's index.
- The corpus sheet as Change 2 to 6 describe it, from the first sweep of a registry build that holds this decision.
- The `kinds` object in each corpus reading recorded from then on.

## What did not yet take effect

- **The page's islands.** The overview, the cut boards and the kind panels are drawn by the site's islands `cai-overview`,
  `cai-cut-board` and `cai-kind-panels`. The site must serve them before a registry build with this decision publishes the sheet;
  a sheet naming an island the site does not serve renders those sections as nothing.

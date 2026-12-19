# Proposal 0030: The corpus sheet names only the kinds somebody carries

- **Number:** 0030
- **Filed:** 2026-12-19
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** as in [proposal 0029](0029-the-corpus-sheet-reads-overview-first-and-says-how-sure-each-figure-is.md): the
  proposer maintains an engine that produces most of the deliveries the sheet reads and states the subject tags §5 reads, and is the
  acting maintainer, i.e. the decider ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** no.
- **Status:** Accepted by [decision 0030](../decisions/0030-the-corpus-sheet-names-only-the-kinds-somebody-carries.md)

## Problem

Under [decision 0029](../decisions/0029-the-corpus-sheet-reads-overview-first-and-says-how-sure-each-figure-is.md) each panel of §5 By
kind of software ends with the values the standard defines that nobody in the reading carries. On the first live sheet that line is longer
than the panel above it: the industry panel names sixteen industries no codebase carries yet. It repeats the list in
[subject-tags.md](../spec/subject-tags.md) §3, says nothing about the codebases read, and pushes the rows that do say something apart.

## Change

1. **A panel lists only the values somebody carries.** The line naming the values with no carrier is removed.
2. **A facet nobody carries is no panel.** A panel with no rows is not drawn; it appears with its first carrier.

The values the standard defines stay where they are defined, in subject-tags.md §3. Nothing else on the sheet, in the corpus reading or in
any package changes.

## Effect on published scores

None.

## Alternatives considered

- **Keep the line, folded away.** It would still be a list the standard already publishes, one click further away.
- **Keep the line only for facets with few values.** A rule about how long a list may be before it is hidden, for a line that tells the
  reader nothing about the codebases read.

## Questions

None.

# Decision 0026: D28 reads the year before the analysed commit, and says so

- **Decision:** 0026
- **Date:** 2026-12-03
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0026: D28 reads the year before the analysed commit, and says so](../proposals/0026-d28-reads-the-year-before-the-analysed-commit.md)
- **Outcome:** Accepted as written; its two questions answered below.
- **Supersedes:** nothing.

## Conflicts and recusals

The proposer and the decider are the same person. He maintains an engine that produces CAI evidence and commercial
products built on it, his engine computed the measurement behind the proposal, and that engine already reads the
history the proposal defines, so the decision brings the standard to his engine's reading. It also lowers no bar for
it: the change removes results from every producer's D28 alike, and the corpus is named with its commits
([0026-evidence.tsv](../proposals/0026-evidence.tsv)) so another producer can reproduce it. Nobody else can decide
today, so nobody recused.

## Comment

None. The comment period is paused until the steering group exists (decision 0019).

## Reasons

- A definition must name what is read. "The full git history" names no bound a producer can keep within a bounded
  fetch and read, so the largest repositories are either unmeasured or measured over a part each producer chooses.
- A reading anchored on the analysed commit and bounded in days gives the same result for the same commit from any
  complete copy and on any day, as D35 and D15 do. A reading over everything the copy's references reach does not.
- The loss is stated, measured and small: on the evidence corpus, 32 secrets outside test paths in 6 of 26
  repositories leave the reading, every one of them added more than a year before the analysed commit and gone from
  its files. A secret still in the files is counted however old it is.
- The definition stops claiming more than a bounded reading delivers.

## Answers to the proposal's questions

1. **Yes**, 365 days, anchored on the analysed commit's commit date, both ends included. It is the window D35's recency
   uses, so a producer reads one window for every history reading of the standard.
2. **Yes**, a secret the files of the analysed commit hold counts whatever its age: it is in the delivered code, and
   reading those files needs no history.

## What took effect

- Proposal 0026's status, and the proposal and decision indexes.
- [D28's page](../spec/dimensions/D28.md): the population, threshold, denominator, *not measured when* and *what the
  result is not* as quoted in the proposal's *Change* section.

## What did not yet take effect

- **The rubric version.** D28's new definition, the text quoted in the proposal's *Change* section, takes effect in
  the next rubric version, published through the rubric gate with this decision linked. Until then every published
  score stands under the rubric version its delivery names.
- **Producers' implementations.** Each producer follows when it measures under that version. For it to take effect,
  a producer:
  1. reads the commits any reference reaches whose commit date lies in the 365 days that end at the analysed commit's
     commit date, and the files of the analysed commit;
  2. counts a secret in scope when a commit in that window adds it or the files of the analysed commit hold it;
  3. anchors the window on the analysed commit's date, never on the wall clock;
  4. keeps the unit, the scope, the exclusions and the curve unchanged;
  5. records the change as a new measurement version of its engine, and stamps the deliveries it measures under the
     new rubric version.

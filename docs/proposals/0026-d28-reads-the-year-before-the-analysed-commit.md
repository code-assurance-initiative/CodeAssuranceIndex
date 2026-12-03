# Proposal 0026: D28 reads the year before the analysed commit, and says so

- **Number:** 0026
- **Filed:** 2026-12-03
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that produces CAI evidence and that computed the
  measurements below, and commercial products built on that engine; he also owns code measured by CAI. That engine
  already reads the history this proposal defines, so the change brings the standard to an implementation's reading;
  it applies to every producer alike. The proposer is also the acting maintainer, i.e. the decider
  ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** yes (D28).
- **Status:** Accepted by [decision 0026](../decisions/0026-d28-reads-the-year-before-the-analysed-commit.md)

## Problem

D28 ("Secrets (history)") reads *"Whether any secrets were ever committed — scanned across the full git history, not
just now."* Its page counts every secret that any commit reachable from any reference holds, over the whole history.

1. **The whole history cannot always be read, and the definition gives no bound to read instead.** The largest
   repositories hold tens of gigabytes of history, and some land more than ten thousand commits in a month. A producer
   that must fetch and read a repository within a bounded time either reads part of it, which the page counts as *not
   measured*, or reads a part it chose itself. Two producers that bound the read differently publish different D28 for
   the same commit, and neither departs from a text that names no bound.
2. **The same commit can measure differently on different copies.** A reading over "everything any reference reaches"
   depends on which references and how much history the copy holds. Every other history reading in the standard is
   anchored on the analysed commit and bounded in time (D35 since [decision 0021](../decisions/0021-d35-reads-recent-history.md)),
   so a pinned measurement gives the same reading on any day and from any complete copy. D28 is the one that is not.
3. **The definition claims more than any bounded reading delivers.** A producer that reads a year and publishes under
   "the full git history" states something that is not true of its result.

## Change

In the next rubric version, D28's definition reads:

> *"Whether any secrets were committed: the git history searched back 365 days before the analysed commit, and the
> files of the analysed commit."*

replacing *"Whether any secrets were ever committed — scanned across the full git history, not just now."*

On [D28's page](../spec/dimensions/D28.md):

- **Which commits.** Every commit that any of the repository's references can reach, whether or not it is an ancestor
  of the analysed commit, whose commit date lies in the 365 days that end at the analysed commit's commit date (both
  ends included). The files of the analysed commit itself are also read. A repository with less history than that is
  read whole. This replaces *"every commit that any of the repository's branches, tags or other references can reach"*.
- **Thresholds.** A secret in scope counts when a commit in the window adds it, or when the files of the analysed commit
  hold it. This replaces *"as soon as one commit holds it"*.
- **Denominator.** None; the score uses the absolute count over the window and the files of the analysed commit. This
  replaces *"over the whole history"*.
- **Not measured when.** The history in the window, or the files of the analysed commit, could not be read in full.
- **What the result is not.** It does not cover a secret added before the window that the analysed commit no longer
  holds. Every copy still holds it, and a secret never rotated still grants access, but it is outside the reading.

The anchor is the date of the analysed commit, never the wall clock, as for D35 and D15. The unit, the scope, the
exclusions and the curve `score = max(0, 10 − n)` are unchanged.

## Why a year

A year is the bound the standard's other history readings already use (D35's recency, under decision 0021), so a
producer reads one window for all of them. A secret committed inside the year stays counted for a year after it was
added, whatever is done to the files; one still in the files is counted however old it is. What leaves the reading is a
secret added more than a year before the analysed commit and removed from the files since: the case whose remedy
(rotate it, or rewrite the history) the reading could not confirm either way.

## Effect on published scores

Measured over 26 repositories in C#, TypeScript, JavaScript and Go with complete history, each at the commit named in
[0026-evidence.tsv](0026-evidence.tsv). The counts are distinct (rule, file, value) triples found by gitleaks with
its default rules and the measuring engine's additions, over the whole history, before D28's scope rules, so they bound
the effect from above:

- 106,556 triples over the whole history, 1,953 of them first added before the window and never added again inside it.
- Of those 1,953: 1,910 lie under test or fixture paths, out of D28's scope already; 11 are still in the files of the
  analysed commit and stay counted; **32 leave the reading**, in 6 repositories.
- **Repositories hit** outside test paths: 10 of 26 before, 7 of 26 after. The three that leave are those whose only
  secrets were added more than a year before the analysed commit and are gone from its files.

D28 subtracts one point per counted secret, so a repository moves by at most the number of its secrets that leave,
capped by the curve. A published D28 reading does not store the history it read and cannot be recomputed; the exact
effect arrives with each repository's next measurement, as for decisions 0020 and 0021. The change only removes
results, so the precision of what remains is that of today's reading on a subset; it was not judged separately.

## Alternatives considered

- **Keep the whole history and say "not measured" when it cannot be read.** It keeps the definition true, but leaves
  the largest repositories unmeasured, and the bound a producer may stop at undefined.
- **A longer window, such as three years.** It keeps more old secrets, but cannot be read within a bounded time for the
  largest repositories either, and departs from the one window the other history readings share.
- **Count a secret held by any commit in the window, not only one added there.** A secret added before the window and
  deleted inside it would count; but reading it requires the history before the window, which is what the bound is for.

## Questions for the decider

1. Is a year the right bound, and is the analysed commit's date the right anchor?
2. Should a secret added before the window and still held by the analysed commit's files count, as proposed?

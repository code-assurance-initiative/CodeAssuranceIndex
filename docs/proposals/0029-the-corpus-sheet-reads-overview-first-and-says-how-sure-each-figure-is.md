# Proposal 0029: The corpus sheet reads overview first, and says how sure each figure is

- **Number:** 0029
- **Filed:** 2026-12-19
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that produces CAI evidence, and commercial products built on it. That engine
  produces most of the deliveries the corpus sheet is read from today, and it states subject tags, which the new §5 reads; another engine
  would appear on the sheet on the same terms. The proposer also publishes a yearly report from the CAI's public results, and owns code
  measured by CAI. He is also the acting maintainer, i.e. the decider ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** no. The sheet reads published results; nothing the scorer reads changes.
- **Status:** Accepted by [decision 0029](../decisions/0029-the-corpus-sheet-reads-overview-first-and-says-how-sure-each-figure-is.md)

## Problem

The corpus sheet (`/state-of-the-corpus/`) is the standard's reading of every published measured codebase together. On 19 December 2026
it had three problems.

1. **It is long, and its answer is at the bottom.** The page was 5,514 pixels tall at 1,280 wide. §3 (by language) and §4 (by country)
   were full tables, one row per language and one per country with five numeric columns each, and took most of the page. A reader who
   wants the state of the corpus in one look has to scroll past both.
2. **A count does not say how sure a figure is.** Each row stated the number of codebases it was taken over, and left the reader to judge
   what that number means for the median beside it. 30 codebases and 3,000 look alike in a column of counts; the medians they give do
   not: the first is known to within about ±5 CAI points, the second to within ±0.5. Rows a reader should not compare were set exactly
   like rows they could.
3. **It does not read the subject tags.** Since [decision 0027](../decisions/0027-a-delivery-says-what-kind-of-software-it-measured.md) a
   delivery may say what kind of software it measured. The sheet is the one place a comparison across many codebases can be read, and it
   says nothing about kinds.

## Change

1. **A new specification page, [corpus-sheet.md](../spec/corpus-sheet.md),** states how the sheet reads the corpus, its sections, and the
   precision rule below. It is listed in the specification's index.
2. **An overview first.** Under the title, one card per section with its headline figure and nothing else, linking down to the section,
   then the key to the precision lights. The masthead that stated the corpus size and the number read for security is replaced by the
   day of the reading above the title; the exact instant stays in the note at the foot of the page.
3. **A precision light on every row, in place of its count** (corpus-sheet.md §2). A median of *n* codebases is known to within
   28/√*n* CAI points; a share of *k* in *n* to within 196 · √(*p*(1 − *p*)/*ñ*) percentage points, with two codebases with the property
   and two without added first (*ñ* = *n* + 4, *p* = (*k* + 2)/*ñ*). Sure: every median within ±2 and every share within ±5. Indicative:
   within ±5 and ±10. Too few to read: wider. A row is as precise as its least precise figure. The light is a filled, half or ring
   circle; its word is printed only in the key, and its tip states the counts and half-widths, so every share can still be checked
   against its counts.
4. **§3 and §4 become compact boards.** Per row: name, light, a dot for the median against the median of all published codebases, and a
   small bar for the share carrying a known-vulnerable component. Every language and every country with a page of its own is a row:
   the sure rows first, then the indicative, then those too few to read, each group by median, highest first, in two columns. §4 ends
   with one row, **Unknown**, for the codebases whose owner could not be placed, read like any row. The full tables leave the sheet;
   each row's own page keeps its full figures. The caveat about what a country is moves behind §4's (i).
5. **§5 By kind of software is added.** Over the codebases whose newest delivery carries a tag: one panel per facet of
   [subject-tags.md](../spec/subject-tags.md) §3, a row per value somebody carries, with its median and middle half against those of the
   whole population; a row too few to read is faded; each panel names the values the standard defines that nobody carries yet. Then every
   industry by band, the industries too few to read named rather than drawn. The overview's §5 figure, "classified", is taken over the
   codebases whose newest delivery is a package of MINOR 1.4 or later.
6. **The sections are renumbered once:** §5 Series becomes §6, §6 Elsewhere becomes §7.
7. **The recorded reading keeps §5.** Each sweep's appended row in `corpus_readings` gains a `kinds` object: the population's size,
   median, quartiles and band counts, and the same for every value with a carrier. Rows already recorded are not touched.

## Effect on published scores

None. The sheet reads published deliveries; no delivery, rubric or score changes.

## Alternatives considered

- **Keep the counts and add the light beside them.** The owner's review of the mockups found the count columns were what made §3 and §4
  long and hard to read; the light says what the count means, and the tip keeps the count one hover away.
- **A plain Wald interval for shares.** It is zero wide at 0 % and 100 %, so a share of none of three would be sure.
- **Computing the median's spread from each reading's own scores.** It would move the thresholds from one reading to the next under the
  same rows; a measured constant, re-measured and published when the scores move, keeps them still and checkable.
- **A share of the whole corpus for §5.** A value that is not listed says nothing (subject-tags.md §1), so the codebases nobody tagged
  are not "none of these", and §5 is read over the tagged codebases only.
- **Leaving the section numbers alone and putting §5 last.** The kinds belong with the other cuts, before the series and the links.

## Questions for the decider

1. The sheet says "a citation of §4 has to mean the same section on every reading". Is renumbering §5 and §6 once acceptable?
2. Does a page change with no change to the package, the rubric or a score take a version of anything?

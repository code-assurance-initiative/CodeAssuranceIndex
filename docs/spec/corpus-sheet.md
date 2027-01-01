# The corpus sheet

How the standard reads every published measured codebase together and publishes the reading at `/state-of-the-corpus/`
([decision 0029](../decisions/0029-the-corpus-sheet-reads-overview-first-and-says-how-sure-each-figure-is.md)). The sheet is composed by
the standard from the published deliveries, whoever measured them; a producer contributes measurements, never sections.

## 1. The reading

1. **One codebase, one reading.** A codebase is read by its newest published delivery. An older delivery is never counted in its place.
2. **Every figure states its population.** Each share is taken over the codebases that were measured for it, never over the corpus, and
   a codebase that was not measured for a figure is outside its population rather than counted as passing or failing it.
3. **A reading is kept as it was taken.** Each sweep appends one row to the registry's corpus readings and never writes to a row already
   there. A correction is a later reading on a later day. A row holds the counts the sheet was drawn from; a figure added to the sheet
   later is in the rows taken from then on and absent from the rows taken before, which is the truth about them.

## 2. How sure a figure is

Every row of §3 to §5 carries a light that says how precise its figures are, read off the row's own counts. Each figure is judged on its
own population, and a row is as precise as its least precise figure.

| Figure | 95 % half-width |
|---|---|
| The median CAI of *n* codebases | 28 / √*n* CAI points |
| A share of *k* in *n* | 196 · √(*p*(1 − *p*) / *ñ*) percentage points, with *ñ* = *n* + 4 and *p* = (*k* + 2) / *ñ* |

| Light | Shape | When |
|---|---|---|
| Sure | filled | every median within ±2 CAI points and every share within ±5 percentage points |
| Indicative | half | otherwise, every median within ±5 and every share within ±10 |
| Too few to read | ring | any median wider than ±5 or any share wider than ±10 |

In counts: a median is sure from 196 codebases and too few to read under 32; a share near one half is sure from 381 and too few to read
under 93.

**Where 28 comes from.** The median's half-width shrinks with √*n*, and the constant is the spread of real CAI scores around their
median. It was measured by resampling the 1,028 scores of the codebases that carried subject tags in the reading of 19 December 2026:
for each *n*, 4,000 samples of *n* drawn with replacement, the 2.5th and 97.5th percentiles of their medians, and half the distance
between them. Half-width × √*n* came to 27.7 at *n* = 30, 28.0 at 100, 27.9 at 200 and 28.0 at 500. It is measured again when the
corpus's scores have moved enough to change it, and the measurement is published with the change.

**Why two and two are added to a share.** The plain interval *p* ± 1.96 · √(*p*(1 − *p*) / *n*) is zero wide when none or all of the
codebases have the property, however few they are, so "0 of 3" would be sure. Adding two with the property and two without before taking
the width (Agresti and Coull) changes the width by little at a few hundred codebases and keeps three codebases from being sure of
anything.

The light's tip states the counts and the half-width of each figure, so every figure can be checked against the counts it came from. The
light is drawn by shape as well as colour, and its word is printed only in the key at the top of the sheet.

## 3. The sections

The sheet opens with an overview: one card per section, its headline figure, linking down to it. Then:

1. **§1 Population**: how many of the codebases read for security have a dependency graph a scanner could resolve.
2. **§2 Findings**: the security findings, each over its own population.
3. **§3 By language**: every language with a page of its own (at least 5 codebases), the sure rows first, then the indicative, then
   those too few to read, each group by median, highest first: per row the light, the median
   against the median of all published codebases, and the share of measurable codebases carrying a known-vulnerable component.
4. **§4 By country**: the same, for every country with a page of its own (at least 10 codebases), and last one row, **Unknown**, for the
   codebases whose owner could not be placed in a country, read like any other row.
5. **§5 By kind of software** ([subject-tags.md](subject-tags.md)): over the codebases whose newest delivery carries a tag, one panel per
   facet somebody carries, a row per value somebody carries, each with its median and middle half against those of the whole population;
   the last row of a panel, **None stated**, is the codebases of the population no value of that facet is stated for, which does not say
   they have none ([decision 0040](../decisions/0040-more-kinds-of-software.md)); a row too few to read is faded; the values nobody carries are left to subject-tags.md §3
   ([decision 0030](../decisions/0030-the-corpus-sheet-names-only-the-kinds-somebody-carries.md)). Then every industry by band, each
   codebase in the band its own verdict states, and the industries too few to read named instead of drawn. The overview's share for §5 is
   taken over the codebases whose newest delivery is a package of MINOR 1.4 or later, the first that can carry a tag.
6. **§6 Series**: the median of every recorded reading, one point a week.
7. **§7 Elsewhere**: the pages of this reading.

A section the reading cannot state is absent, and the others keep their numbers.

No median is inked with a band: the codebases in a row were scored under many rubric versions, and no single one backs a band word for
their median. Bands are drawn only where they are defined, on each codebase's own score.

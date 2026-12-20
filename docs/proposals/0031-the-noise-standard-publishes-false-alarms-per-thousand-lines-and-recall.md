# Proposal 0031: The Noise Standard publishes false alarms per 1,000 lines and recall

- **Number:** 0031
- **Filed:** 2026-12-20
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that would submit under the Noise Standard, and commercial products built on
  it. That engine already counts production lines and publishes the same pair of figures under its own method. He is also the acting
  maintainer, i.e. the decider ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** no. The Noise Standard publishes no CAI score.
- **Status:** Accepted by [decision 0031](../decisions/0031-the-noise-standard-publishes-false-alarms-per-thousand-lines-and-recall.md)

## Problem

A publication under the Noise Standard (method `noise-1.0-draft`) leads with a noise rate: findings judged noise over findings judged.
That share answers "a share of what?" with the code, and not with the tool:

- A codebase with few real problems makes almost every finding noise. One false alarm there reads as a high share; the same false alarm
  on code with many real problems reads as a low one. The tool is the same in both.
- A team that fixes true findings before the scan leaves the scan fewer true findings and the same false ones, and the share rises with no
  change in the tool.
- The cheapest way to lower a share is to report less. Every real problem a tool misses is a true finding absent from the denominator.

The method already knew this: it published valid and noise findings per 100k lines of code beside the share, and required a recall figure
with it. It still made the share the headline, and the lines it divided by were one number for the whole run, typed by the participant.

## Change

1. **The two published figures** are false alarms per 1,000 production lines and recall. No share of findings is published as a figure.
   - **False alarms per 1,000 lines** are the false alarms in everything the tool reported, divided by the production lines of every
     measured repository, times 1,000. The false alarms are estimated: the share of judged findings judged noise, applied to every finding
     reported. A repository with no finding still counts in the lines.
   - **Lines** are production lines as [production-code.md](../spec/production-code.md) defines them: lines of production code that are
     neither blank nor only a comment, at the measured revision.
   - **The interval** is a bootstrap that resamples repositories (2,000 replicates, a fixed published seed, the 2.5th and 97.5th
     percentiles), because findings cluster by repository. Below two repositories no interval is drawn.
   - **Recall** stays as it was: an estimate with the method that produced it named, or `none` with its reason.
   - Beside them: findings per 1,000 lines (what a reader of the code has to read, never a figure about the tool), every repository's lines
     and counts, and the figure with each repository left out in turn, naming the repository that moves it most.
2. **A publication carries its repositories.** Each names its repository, its production lines and the findings reported on it. Their
   findings add up to the census. Per-repository judged and noise counts (`clusterTallies`) are required, and name only listed
   repositories. The single `locCovered` figure, the `clusters` count and `previousRate` leave the contract.
3. **What leaves the publication:** the noise rate and its interval, the noise and valid findings per 100k lines, the per-class and
   per-stratum rates, the overfitting gap in points, the pooled and repository-weighted averages, the minimum detectable difference and
   `distinguishableFromPrevious`. Claim classes and recency strata publish as judged and noise counts. The rolling twelve-month figure is
   false alarms per 1,000 lines over the window.
4. **What stays:** the census, the exclusion ceiling, the actionability split of valid findings, the re-judge, the crowd spot-check, the
   fix-rate anchor, the configuration and the provenance. These are about the judging or about valid findings, and none of them is a share
   of findings judged noise.
5. **Method version `noise-2.0`**, effective from period 2026-12. No holdout for 2026-12 has been drawn, so the change-control rule holds.
   A period governed by `noise-1.0-draft` (2026-09 to 2026-11) is refused at publication, because it would publish in a shape its version
   did not define. No result has been published under `noise-1.0-draft`.

## Effect on published scores

None. No CAI score reads the Noise Standard, and no Noise Standard result has been published.

## Alternatives considered

- **Keep the share beside the new figures.** A figure that is published gets quoted, and the share is the one that rewards reporting less.
- **Keep one line total per run.** The interval resamples repositories, and a reader cannot check a total nobody broke down.
- **A closed-form interval on the count.** False alarms cluster by repository; an interval that treats them as independent is too narrow.

## Questions for the decider

1. Should periods governed by `noise-1.0-draft` be refused rather than published in the new shape? The proposer thinks so (Change 5).

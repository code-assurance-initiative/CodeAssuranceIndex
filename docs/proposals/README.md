# Proposals — how a change to CAI is asked for

Every change to the standard, to the benchmark process, or to the process for the benchmark's answer keys starts
here as a numbered proposal, and takes effect only through a numbered decision in [`../decisions/`](../decisions/README.md)
([ADR-0012](../adr/0012-changes-go-through-proposals-and-decisions.md)). The steps, the comment periods and the rule
on who may accept a score-moving change are in
[GOVERNANCE.md](../GOVERNANCE.md#how-a-change-to-the-standard-is-decided); this page is how to file one and where
they are listed.

A correction that moves no number and changes no process (a typo, a broken link, a reference-scorer defect against
the published text) is an ordinary pull request, not a proposal. A finding in one survey is not a proposal either:
[CHALLENGE.md](../CHALLENGE.md) has the routes for disputes.

## Filing

1. Open an issue describing the problem, so it can be discussed before anyone writes the change.
2. Open a pull request adding `docs/proposals/NNNN-short-title.md`, copied from the template below, with the next
   free number. Numbers are never reused, including for a proposal that is withdrawn or rejected.
3. Fill in the registration block. **Declared interests are required**: if you build or work for an engine that
   produces CAI or benchmark evidence, or own code measured by CAI, say which. A proposal without a declaration is not
   filed. A declared interest does not disqualify a proposal; an undeclared one does.
4. Add a row to the index below, with status *Proposed*.

A proposal written elsewhere (in another repository, or by someone who does not use pull requests) may be registered
by a maintainer as it stands: the registration block is prepended and the proposal's own text is not edited.

## Lifecycle

| Status | Meaning |
|---|---|
| Proposed | Filed and open for comment on its pull request or issue. |
| Accepted | A decision accepted it, whole or amended; the decision says which, and what took effect. |
| Rejected | A decision rejected it, with written reasons. It stays here. |
| Withdrawn | The proposer withdrew it before a decision. It stays here. |
| Superseded | A later proposal, accepted by a later decision, replaced it. It stays here, linking to both. |

Once filed, a proposal's text is not edited. Only the *Status* line of its registration block changes, and only to
link the decision that moved it. A change of mind after a decision is a new proposal.

## Who decides, today

Until the steering group exists, the acting maintainer decides, for the CAI team: today that is
**Jimmy Borch**, who is the whole team. That holds for a score-moving proposal too. The comment period runs after the
decision, and an unresolved objection from a commenter not affiliated with the proposer reopens it
([GOVERNANCE.md](../GOVERNANCE.md)). The acting maintainer also maintains the Canine Code Analyzer (CCA), an engine measured
by the benchmark, so a decision on a proposal that particularly affects it says so.

## Template

```markdown
# Proposal NNNN: <short title>

- **Number:** NNNN
- **Filed:** YYYY-MM-DD
- **Proposer:** <name, organisation>
- **Declared interests:** <the engine you build or work for, the code measured by CAI you own, or "none">
- **Moves scores:** yes / no
- **Status:** Proposed

## Problem

What is wrong or missing today, with evidence. Link the issue.

## Change

Exactly what the standard or process would say after this proposal. Quote the text being replaced and the text
replacing it.
Check every sentence of a changed definition against GOVERNANCE.md, *How a definition is written*: it states no
method and decides no noise. If the problem is that correct reports are noise somewhere, fix the engine instead; it is
not a proposal.

## Effect on published scores

If scores move: on which corpus it was measured, how many scores move, by how much (median, range), and how many
bands change. If it was not measured, say why.

## Alternatives considered

What else could solve the problem, and why this one.

## Questions for the decider

Anything the proposer cannot settle alone. The decision answers each one.
```

## Index

| Proposal | Title | Filed | Status |
|---|---|---|---|
| [0001](0001-answer-key-dispute-path.md) | A dispute path for CAI answer keys | 2026-10-16 | Accepted by [decision 0001](../decisions/0001-adopt-the-answer-key-dispute-path.md) |
| [0002](0002-rubric-versions-are-published-by-the-initiative.md) | Rubric versions are published by the Initiative, not by an implementation | 2026-10-16 | Accepted by [decision 0002](../decisions/0002-rubric-versions-are-published-by-the-initiative.md) |
| [0003](0003-survey-pages-link-the-producers-public-report.md) | Survey pages link the producer's public report, and producers are encouraged to publish one | 2026-10-22 | Accepted as amended by [decision 0003](../decisions/0003-survey-pages-link-the-producers-public-report.md) |
| [0005](0005-migrated-contributors-are-read-by-tool.md) | Contributors no longer read by a language model are catalogued as tools, and their descriptions say what is measured | 2026-11-01 | Accepted by [decision 0005](../decisions/0005-migrated-contributors-are-read-by-tool.md) |
| [0006](0006-vulnerability-database-findings-are-advisory.md) | Correct a defect against the reproducibility promise: vulnerability-database findings are advisory | 2026-11-03 | Accepted by [decision 0006](../decisions/0006-vulnerability-database-findings-are-advisory.md) |
| [0007](0007-producers-are-named-by-their-products.md) | Producers are named by their products, not by Watchdog | 2026-11-04 | Accepted by [decision 0007](../decisions/0007-producers-are-named-by-their-products.md) |
| [0008](0008-a-scanner-mapping-covers-every-rule-its-scanner-emits.md) | Correct the Watchdog mapping for its engine's rule-id rename, and require a mapping to cover every rule its scanner emits | 2026-11-05 | Accepted by [decision 0008](../decisions/0008-a-scanner-mapping-covers-every-rule-its-scanner-emits.md); superseded by [decision 0012](../decisions/0012-the-standard-names-no-producer.md) |
| [0009](0009-concepts-a-known-defect-corpus-needs.md) | Add the concepts a known-defect corpus needs to the taxonomy | 2026-11-05 | Accepted by [decision 0009](../decisions/0009-concepts-a-known-defect-corpus-needs.md) |
| [0010](0010-hub-concentration-advisory-dimension.md) | Hub concentration as an advisory architecture dimension | 2026-11-05 | Proposed (measurement being settled) |
| [0011](0011-interim-pragmatic-governance.md) | An interim pragmatic rule, so a clear improvement is not frozen until a steering group exists | 2026-11-06 | Accepted by [decision 0011](../decisions/0011-interim-pragmatic-governance.md) |
| [0012](0012-the-standard-names-no-producer.md) | The standard names no producer: every producer-specific file, default and promotion leaves CAI | 2026-11-06 | Accepted by [decision 0012](../decisions/0012-the-standard-names-no-producer.md) |
| [0013](0013-a-dimension-enters-the-standard-on-evidence.md) | A dimension enters the standard on evidence, and the standard holds only what must be comparable | 2026-11-06 | Accepted as amended by [decision 0013](../decisions/0013-a-dimension-enters-the-standard-on-evidence.md) |
| [0014](0014-retire-pf2-allocation-hygiene.md) | Retire PF2, allocation hygiene | 2026-11-06 | Proposed (exact recomputation by the reference scorer, then comment, before a decision) |
| [0015](0015-retire-d39-il-efficiency.md) | Retire D39, IL efficiency | 2026-11-11 | Accepted by [decision 0015](../decisions/0015-retire-d39-il-efficiency.md) |
| [0016](0016-retire-ac7-a11y-enforcement.md) | Retire AC7, accessibility enforcement, and leave its advice to the markup dimensions | 2026-11-11 | Accepted by [decision 0016](../decisions/0016-retire-ac7-a11y-enforcement.md) |
| [0017](0017-m1-and-m3-say-what-they-read.md) | M1 and M3 say what they read; project naming leaves M3 | 2026-11-11 | Accepted by [decision 0017](../decisions/0017-m1-and-m3-say-what-they-read.md) |
| [0018](0018-retire-d9-test-distribution.md) | Retire D9, test distribution | 2026-11-11 | Accepted by [decision 0018](../decisions/0018-retire-d9-test-distribution.md) |
| [0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md) | The comment period is paused until the steering group exists | 2026-11-11 | Superseded by [proposal 0039](0039-the-comment-period-runs-again.md) and [decision 0039](../decisions/0039-the-comment-period-runs-again.md) |
| [0020](0020-d4-and-r10-score-the-share-of-lines-in-a-copy.md) | D4 and R10 score the share of lines in a copy | 2026-11-13 | Accepted by [decision 0020](../decisions/0020-d4-and-r10-score-the-share-of-lines-in-a-copy.md) |
| [0021](0021-d35-reads-recent-history.md) | D35 reads the recent history, so a broken coupling leaves the reading | 2026-11-21 | Accepted by [decision 0021](../decisions/0021-d35-reads-recent-history.md) |
| 0022, 0023 | Held for two drafts in preparation (D16 Bus Factor, D6 Cohesion), filed when ready | | |
| [0024](0024-a-definition-says-what-not-how.md) | A definition says what is measured and how it is scored, never how an engine finds it | 2026-11-24 | Accepted by [decision 0024](../decisions/0024-a-definition-says-what-not-how.md) |
| [0025](0025-a-definition-decides-no-noise.md) | A definition decides no noise | 2026-11-25 | Accepted by [decision 0025](../decisions/0025-a-definition-decides-no-noise.md) |
| [0026](0026-d28-reads-the-year-before-the-analysed-commit.md) | D28 reads the year before the analysed commit, and says so | 2026-12-03 | Accepted by [decision 0026](../decisions/0026-d28-reads-the-year-before-the-analysed-commit.md) |
| [0027](0027-a-delivery-says-what-kind-of-software-it-measured.md) | A delivery says what kind of software it measured | 2026-12-12 | Accepted by [decision 0027](../decisions/0027-a-delivery-says-what-kind-of-software-it-measured.md) |
| [0028](0028-flutter-is-a-framework-value.md) | Flutter is a framework value | 2026-12-19 | Accepted by [decision 0028](../decisions/0028-flutter-is-a-framework-value.md) |
| [0029](0029-the-corpus-sheet-reads-overview-first-and-says-how-sure-each-figure-is.md) | The corpus sheet reads overview first, and says how sure each figure is | 2026-12-19 | Accepted by [decision 0029](../decisions/0029-the-corpus-sheet-reads-overview-first-and-says-how-sure-each-figure-is.md) |
| [0030](0030-the-corpus-sheet-names-only-the-kinds-somebody-carries.md) | The corpus sheet names only the kinds somebody carries | 2026-12-19 | Accepted by [decision 0030](../decisions/0030-the-corpus-sheet-names-only-the-kinds-somebody-carries.md) |
| [0031](0031-the-noise-standard-publishes-false-alarms-per-thousand-lines-and-recall.md) | The Noise Standard publishes false alarms per 1,000 lines and recall | 2026-12-20 | Accepted by [decision 0031](../decisions/0031-the-noise-standard-publishes-false-alarms-per-thousand-lines-and-recall.md) |
| [0032](0032-cai-states-how-its-dimensions-relate-to-iso-25010-and-iso-5055.md) | CAI states how its dimensions relate to ISO/IEC 25010 and ISO/IEC 5055 | 2026-12-21 | Accepted by [decision 0032](../decisions/0032-cai-states-how-its-dimensions-relate-to-iso-25010-and-iso-5055.md) |
| [0033](0033-ax4-is-not-measured-without-layers-or-rules.md) | AX4 is not measured when the codebase names no layer and declares no rule | 2026-12-22 | Accepted by [decision 0033](../decisions/0033-ax4-is-not-measured-without-layers-or-rules.md) |
| [0034](0034-d26-parts-are-modules-where-a-file-is-a-module.md) | In a language where a file is a module, D26's parts are modules | 2026-12-22 | Accepted by [decision 0034](../decisions/0034-d26-parts-are-modules-where-a-file-is-a-module.md) |
| [0035](0035-code-quality-dimensions-fold-as-items.md) | Code-quality dimensions fold as items of the code-health lens, not as one category average | 2026-12-22 | Accepted by [decision 0035](../decisions/0035-code-quality-dimensions-fold-as-items.md) |
| [0036](0036-incidental-frontend-applies-to-all-frontend-dimensions.md) | The incidental-frontend rule of R4 applies to the other frontend dimensions | 2026-12-22 | Accepted by [decision 0036](../decisions/0036-incidental-frontend-applies-to-all-frontend-dimensions.md) |
| [0037](0037-r9-reads-module-cycles-in-rust.md) | R9 reads import cycles between Rust modules too | 2026-12-23 | Rejected by [decision 0037](../decisions/0037-r9-reads-import-cycles-between-rust-modules-too.md) |
| [0038](0038-d26-grades-tangled-parts-as-well-as-separable-ones.md) | D26 grades an oversized project's tangled parts as well as its separable ones | 2026-12-23 | Rejected by [decision 0038](../decisions/0038-d26-grades-tangled-parts-as-well-as-separable-ones.md) |
| [0039](0039-the-comment-period-runs-again.md) | The comment period runs again | 2026-12-27 | Accepted by [decision 0039](../decisions/0039-the-comment-period-runs-again.md) |
| [0040](0040-more-kinds-of-software.md) | More kinds of software have a word | 2027-01-01 | Accepted by [decision 0040](../decisions/0040-more-kinds-of-software.md) |

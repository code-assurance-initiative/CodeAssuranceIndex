# Governance

**Status: being formed.** This document says what is true today, and then what the process is. Where the two
disagree, this file is wrong and should be corrected.

## Who decides what the standard says — today

Today: one person, publishing under the Code Assurance Initiative. The steering group that is meant to decide is
being assembled and does not exist yet, and the association that is meant to own the standard has not been founded
yet. As of 2026-11-06 the group has **no founding date**.

Until the steering group exists, the standard is **not frozen**: it is changed deliberately, on the record, and
reversibly ([decision 0011](decisions/0011-interim-pragmatic-governance.md)). The acting maintainer may decide any
proposal — a number-moving one included — rather than wait for a body that has no founding date, because a standstill
of the one-to-five years an open-ended wait could run would stop the standard raising quality, which is the only
reason it exists. Three things make deciding now safe enough to do without the group, and they are mechanical, not a
matter of good behaviour:

1. **Every decision is recorded** in [`docs/decisions/`](decisions/README.md), with the proposer's and decider's
   conflict stated, the reasons written, and a note that it was taken under this interim rule.
2. **The comment period runs after adoption**, not before: 30 days for a change that moves a number, 14 otherwise
   ([decision 0039](decisions/0039-the-comment-period-runs-again.md)). Anyone may comment, on the decision's pull request,
   which stays open for comment after it is merged, or in an [issue](https://github.com/code-assurance-initiative/CodeAssuranceIndex/issues).
   Each decision names the day its period ends. An objection is answered on the record, and an unresolved one from a
   commenter **not affiliated with the proposer** reopens the decision. Nothing is accepted in a way that cannot be
   reopened. The decisions whose period was paused, or never held because of the pause, are open for comment to
   **2027-01-26**; decision 0039 lists them.
3. **The steering group may revisit any interim decision** when it exists, and this rule asks it to. An interim
   decision is the working rule, not a settled one.

The mechanical guarantees below hold throughout, so a disputed decision can always be read, traced and, failing
persuasion, forked. This is written down so the weakness — one conflicted person deciding — stays visible rather than
papered over, and so the interim state cannot quietly become permanent: at each year's turn the acting maintainer
re-states here whether it still applies and why the group does not yet exist.

**Restated on 2026-12-27, for the turn to 2027.** The interim rule still applies. The group does not exist yet because
the acting maintainer does not have the network to put one together alone. So it is now sought in the open: first among
public bodies and the communities that own software together, who are meant to hold most of the seats
([below](#the-steering-group-being-formed)), and among people who know software quality and have no tie to the
maintainer's products. The aim is that they take the standard over, not that they advise its maintainer. Anyone who wants
to take part can say so in an [issue](https://github.com/code-assurance-initiative/CodeAssuranceIndex/issues).

## What holds in the meantime

These are mechanical, and they work whether anyone behaves well or not:

- **A score-moving change mints a new rubric version.** The version a score names never changes underneath it, so the
  rules it was judged by can still be read ([ADR-0004](adr/0004-versioned-frozen-rubrics.md)).
- **Every score names its rubric version**, so a number that moves can be traced to the reason.
- **Nothing scores in secret.** A way of scoring that is not in the published rules is rejected before it can ship, so
  there is no private rule to appeal to.
- **The licences permit a fork.** Code under Apache-2.0 and the specification under CC BY 4.0 ([IPR.md](IPR.md)) mean
  disagreeing with the Initiative does not require its permission.

## How a change to the standard is decided

The same process applies now and after the steering group exists; only *who decides* at step 4 changes. It covers the
standard, the benchmark process and the process for the benchmark's answer keys alike
([ADR-0012](adr/0012-changes-go-through-proposals-and-decisions.md)): the benchmark's repository implements decisions
taken here and does not take its own.

1. **Issue.** Anyone opens an issue describing the problem — not yet the solution. Defects in the published text, in
   the reference scorer, or in how a rule measures, are all welcome. Issues that are not about the rules (a finding in
   one survey, for example) are routed per [CHALLENGE.md](CHALLENGE.md).
2. **Proposal.** A change to what the standard says — a dimension, a weight, a formula, a band, the qualification
   scheme, this process — or to how the benchmark is run or its answer keys are made and corrected, is written as a
   proposal: a pull request adding `docs/proposals/NNNN-short-title.md` from
   [the template](proposals/README.md#template). It states the problem, the change, what it does to published scores
   (measured, where it can be), the alternatives considered, and the proposer's declared interests. (This file called
   it an RFC until 2026-10-16; none was ever filed under that name.)
3. **Public comment.** The proposal is open for comment for **at least 30 days** (14 for a change that moves no
   number). Comments happen on the pull request, where everyone can read them. *Until the steering group exists this
   step comes after the decision (the interim rule above)*.
4. **Decision.** The steering group decides by simple majority of the members who are not conflicted (see below),
   with at least half of all members taking part. Until the steering group exists, the acting maintainer decides,
   under the interim pragmatic rule above ([decision 0011](decisions/0011-interim-pragmatic-governance.md)): the
   decision is recorded with its conflict and reasons, the comment period runs after adoption, and an unresolved
   unaffiliated objection reopens it. A proposal is no longer made to wait for the group.
5. **Record.** Every decision is a numbered record in [`docs/decisions/`](decisions/README.md): accepted, accepted as
   amended, or rejected; by whom; the vote and the recusals where there were any; the comment taken; and **the
   reasons**. Nothing changes until that record exists. A rejected proposal stays in the repository with its reasons;
   a rejection without written reasons is not a decision. Proposals and decisions are never edited once recorded; a
   change of mind is a new proposal and a new decision.
6. **Release.** An accepted proposal that moves a score ships only in a new rubric version, with the measured effect
   on published scores stated in its release note.

## What the catalog holds, and the evidence a dimension needs

Adopted by [decision 0013](decisions/0013-a-dimension-enters-the-standard-on-evidence.md).

**What the catalog holds.** A **scored** dimension is the standard: every producer measures it to the same definition,
and it moves the score. An **advisory** dimension is in the catalog only when producers must be comparable on it — a
candidate on its way to being scored, or a descriptive reading that readers compare across producers. Anything that
needs no comparison across producers — advice, remediation tasks, a producer's own signals — is the producer's
extension on top of the standard, outside the catalog, and is never read as a CAI result.

**How a definition is written** ([decision 0024](decisions/0024-a-definition-says-what-not-how.md); applies from the
first rubric version that carries its rewritten definitions, published after the dimension pages). A dimension's
definition says what is measured and how it is scored, never how an engine finds it. It states the property, the unit
and denominator, any threshold at which something counts, the score curve and population, and what the result is
not; it never states an engine's method, a tool as the means, one language's syntax for a property of several, an
engine's name, voice, components or decision numbers, or an engine's coverage. The test for any sentence: would an
engine that finds the same property better have to ask CAI first? If yes, the sentence does not belong in the
definition. The catalog's one-paragraph definition holds the property, the population (what is excluded), any
threshold that decides what is found, and what the result is not; the unit, denominator, every threshold, the curve
and the languages a dimension applies to are on its page in [spec/dimensions/](spec/dimensions/). An engine's method lives in its own, public documentation, and is judged by
CAI's measurement of its results ([ENGINE-QUALIFICATION.md](ENGINE-QUALIFICATION.md)), never by its recipe.

**A definition decides no noise** ([decision 0025](decisions/0025-a-definition-decides-no-noise.md)). Whether a
finding is noise (a report a maintainer should not act on, in that code base, its architecture, its conventions or its
context) is a judgement, and an engine makes it. A definition never exempts something because reporting it would be
noise somewhere: no exemption by architecture, style, framework, intent or kind of code base ("in a vertical-slice code
base, repeated wiring is not counted"). Such a sentence fails 0024's test, since an engine that judges noise better
would have to ask CAI first. A definition may still bound its population and set a threshold at which something counts
(tests, generated and vendored code excluded; a block of at least so many lines), as long as they apply to every code
base alike and say what the property is, not when reporting it is useful. CAI measures each engine's judgement of
noise as its precision ([ENGINE-QUALIFICATION.md](ENGINE-QUALIFICATION.md)), and publishes it beside the engine's
results. A change motivated by findings being noise is an engine change, and is not a proposal.

**Evidence before a proposal.** A proposal to add a dimension, re-define one or retire one is filed with a measurement
of an implementation of exactly that definition over a corpus whose repositories and commits are named, so that
another producer can reproduce it; evidence from any producer counts. It reports, per language:

1. **Activation** — the share of repositories it applies to.
2. **Repositories hit** per (dimension, kind) — never a share of rows, which measures the draw, not the definition.
3. **Saturation** — the share at the scale's floor and at its ceiling.
4. **Blind-judge precision** — on a random sample of its results, the share that independent judges who did not see
   the proposal call valid, and how far the judges agree.
5. **Disputes** — where results were disputed by the people or agents fixing them, the share disputed and the share
   of disputes upheld.
6. **The construct** — named repositories from the top and the bottom of its scale, and why they differ in the
   quality the dimension names rather than in what kind of code they are.

**Bars.** Proposed values — at least 200 repositories in at least three languages; a blind sample of at least 50
results with at least four of five judges agreeing and at least 75 % valid; upheld disputes at most 25 % for a scored
dimension; an argument for any dimension with more than half its repositories at one end of its scale — are reported
against from today and become binding with the first rubric version after the review below, at values it calibrates.

**Review of the scored dimensions.** Every scored dimension publishes the six measures by **2027-03-01**. One that
misses a bar is reviewed — re-defined, made advisory, retired, or kept with a recorded reason — never removed
automatically.

## The steering group (being formed)

Its purpose is to make step 4 a decision by several independent parties instead of one.

- **5 to 7 members**, each a named person representing a named organisation, elected for two years at a time.
- **No single organisation or group of companies holds more than one seat.**
- **Suppliers of measurement tools or of code measured by CAI hold at most one third of the seats.** The rest are
  public bodies and communities that buy and own software, and education and research.
- Members, their organisations and their declared interests are listed in this file.

The intended owner of the standard is an independent, non-profit association whose members elect the steering group.
Until it is founded, the steering group is appointed by invitation and says so here.

## Conflicts of interest

- **A member whose organisation supplies an engine** (a tool that produces CAI evidence) does not take part in
  decisions about engine measurement, and does not vote on a proposal that particularly affects its own engine. The
  recusal is recorded in the decision.
- **Every declared interest is public**, here, in the proposal and in the decision.
- The standard **does not own an engine.** The reference implementation is a separate community project
  ([open-assurance/reference-implementation](https://github.com/open-assurance/reference-implementation)) and is
  measured like any other engine ([ENGINE-QUALIFICATION.md](ENGINE-QUALIFICATION.md)).

## The bar this page will be held to

The Initiative will not describe its governance as *independent* until all four are true:

1. The steering group exists, its members are named here, and no single company controls it.
2. How a change is proposed — and how one is refused — is published, with who decided and why. *(Since 2026-10-16
   the procedure exists and has been used: proposals in [`docs/proposals/`](proposals/README.md), decisions in
   [`docs/decisions/`](decisions/README.md). [Decision 0001](decisions/0001-adopt-the-answer-key-dispute-path.md) is
   the first. What is still missing is the steering group: every decision so far was taken by one person, who also
   maintains an engine measured by the benchmark, and the first one skipped its comment period and says so. Since
   [decision 0011](decisions/0011-interim-pragmatic-governance.md) (2026-11-06) the maintainer decides under an
   explicit interim rule — recorded and reversible, with the comment period after adoption — rather than under a
   standstill the practice had already left behind. Until the group exists, this bar is met on paper and not in
   substance. Two proposals have been refused, with the reasons on record: 0037 and 0038.)*
3. More than one organisation scores codebases under the standard, so it is not being written around a single
   product.
4. The rubric versions are published by the Initiative, not by an implementation. *(Since 2026-10-16, by
   [decision 0002](decisions/0002-rubric-versions-are-published-by-the-initiative.md), a version enters `rubrics/`
   only through a pull request a maintainer merges, the rubric gate refuses a version that changes nothing the scorer
   reads, and a score-relevant version needs an accepted proposal. No implementation writes to this repository.)*

**The fourth is the most important, and it is met in form, not yet in substance.** Until 2026-10-16 rubric catalogs
were minted and pushed by one implementation, which is a commercial product: an implementation writing the rules it
is measured by, which is precisely the conflict this page exists to be honest about. Publication is now the
Initiative's. But every catalog so far was still written by that implementation's emitter, and the one maintainer
who merges also maintains it. A second maintainer with no tie to it is what turns the merge into a review. Until
then, "open standard" describes the licences, the published rules and a published process, not independent
decision rights.

## Disagreeing

Two different complaints, two routes — see [CHALLENGE.md](CHALLENGE.md).

- **A finding is wrong.** That is the implementation's to answer.
- **A rule is wrong.** That is the standard's. Open an issue, and if it needs a change to the rules, a proposal.
- **A benchmark answer key is wrong.** That is the benchmark's dispute path, adopted by
  [decision 0001](decisions/0001-adopt-the-answer-key-dispute-path.md).

A standard is read most carefully by the people who did not write it, and that is the reading this one wants.

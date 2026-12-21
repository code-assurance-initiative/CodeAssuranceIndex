# Decision 0033: AX4 is not measured when the codebase names no layer and declares no rule

- **Decision:** 0033
- **Date:** 2026-12-22
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0033: AX4 is not measured when the codebase names no layer and declares no rule](../proposals/0033-ax4-is-not-measured-without-layers-or-rules.md)
- **Outcome:** Accepted as written; its question answered below.
- **Supersedes:** nothing.

## Conflicts and recusals

The proposer and the decider are the same person. He maintains an engine that produces CAI evidence and commercial
products built on it, and owns code measured by CAI. The problem was found by comparing his engine's readings with
another measurement service's published ratings of the same public repositories. The change lowers no bar for his
engine: it takes the same unmeasured 10 out of every producer's AX4 alike, and what decides it (a module or folder named
for a layer, a declared dependency rule) is read from the repository, so any producer reaches the same answer. Nobody
else can decide today, so nobody recused.

## Comment

None. The comment period is paused until the steering group exists
([decision 0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md)).

## Reasons

- A score is a reading of the code. Where no module or folder is named for a layer and no dependency rule is declared,
  AX4 has nothing to read: no reference can point the wrong way and no rule can be broken. The 10 it gave was the
  absence of anything to judge, folded into the architecture lens beside dimensions that did read something.
- The standard already treats a reading with nothing to read as not measured, never as a score: an unmeasured
  meta-dimension is left out of the bundle or sent with no score, and contributes nothing
  ([cai-scoring.md](../spec/cai-scoring.md) §1.1). AX4 now does the same.
- A codebase that names its layers or declares its rules is still measured exactly as before, and scores 10 when
  nothing breaks them: that 10 is a reading.

## Answers to the proposal's questions

1. **Decided on the principle.** A score for nothing measured is wrong whatever its size on the corpus, so the size does
   not decide the rule. The corpus effect (how many published deliveries lose the item, the median and range of the
   change to the architecture lens and the headline, and the bands that change) is measured and stated when the rubric
   version that carries this definition is published.

## What took effect

- Proposal 0033's status, and the proposal and decision indexes.
- [AX4's page](../spec/dimensions/AX4.md): the new *Not measured when* entry and the *What the result is not* sentence,
  as quoted in the proposal's *Change* section.

## What did not yet take effect

- **The rubric version.** AX4's new definition takes effect in the next rubric version, published through the rubric
  gate with this decision linked, together with the corpus effect named in the answer above. Until then every published
  score stands under the rubric version its delivery names.
- **Producers' implementations.** Each producer follows when it measures under that version. For it to take effect,
  a producer:
  1. reads, as today, every module's layer and every folder layer under AX4's *Population*, and the repository's
     declared dependency rules;
  2. when no module and no folder is named for a layer (every module's layer is Unknown and no folder declares a layer)
     and the repository declares no dependency rule, leaves AX4 out of the evidence bundle or sends it with no score:
     it is not measured, and is never sent as a score of 10 or 0;
  3. otherwise measures AX4 exactly as before, unit, denominator, thresholds and curve unchanged;
  4. records the change as a new measurement version of its engine, and stamps the deliveries it measures under the
     new rubric version.

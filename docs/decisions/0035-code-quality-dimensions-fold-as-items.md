# Decision 0035: Code-quality dimensions fold as items of the code-health lens, not as one category average

- **Decision:** 0035
- **Date:** 2026-12-22
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0035: Code-quality dimensions fold as items of the code-health lens, not as one category average](../proposals/0035-code-quality-dimensions-fold-as-items.md)
- **Outcome:** Accepted as written; its two questions answered below.
- **Supersedes:** nothing.

## Conflicts and recusals

The proposer and the decider are the same person. He maintains an engine that produces CAI evidence and commercial
products built on it, and owns code measured by CAI. The problem was found by comparing his engine's readings with
another measurement service's published ratings of the same public repositories. The change lowers no bar for his
engine: it changes the fold, which is the same for every producer and is computed by the open reference scorer from the
evidence each producer sends, so the same readings move the same way whoever measured them. Nobody else can decide
today, so nobody recused.

## Comment

None. The comment period is paused until the steering group exists
([decision 0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md)).

## Reasons

- The code-health lens folds worst first so that one bad property is not averaged away. The `code-quality` category
  averaged D1, D2, D3, D4 and D18 before the lens saw them, so complexity at its floor was hidden by good duplication:
  on the evidence repository, the category read 5.55 and the lens 72.6, where the same readings folded as items give
  52.2.
- Every other contributor of the lens (R1, R2, R3, X1 and the rest) already folds as an item. Folding the lens's
  dimensions the same way gives the lens one rule.
- The change is to the fold, so it is the rubric's to make and the reference scorer's to compute: no producer measures
  anything differently.

## Answers to the proposal's questions

1. **Yes, `explicit-debt` too.** D17 folds as an item like D1, D2, D3, D4 and D18: one rule for the code-health lens.
   The rule is written per lens, not per category: a lens whose catalog entry declares `foldsDimensionsAsItems` folds
   every one of its dimensions as an item, and from the next rubric version `codeHealth` declares it.
2. **Not in this decision.** The other lenses' categories (`architecture`, `docs`, `git-mining`, `testing`,
   `dependencies`, `security`, `security-compliance`) keep their fold until a proposal with evidence from those lenses
   changes it. Such a proposal needs only to declare the field for its lens.

## The rule now holding

From the first rubric version that applies this decision, written into [cai-scoring.md](../spec/cai-scoring.md) §1.2,
§1.1, §2.3, §3, §4.1 and §6:

- A lens's catalog entry may declare `foldsDimensionsAsItems: true`. In such a lens every scored dimension with
  confidence above 0 is its own item of the within-lens worst-first fold, at `10 × score × coverage`, beside the lens's
  category scores and meta-dimensions. Confidence 0 is not measured and gives no item; an advisory dimension gives none.
- A dimension of such a lens has no category. A catalog that files one under a category is refused. A bundle may leave
  the dimension's category empty or state a category of that same lens (the delivery schema 1.0 requires a category on
  every dimension); a category of another lens is refused, as a category that contradicts the catalog always was. The
  stated category never enters the fold.
- The critical gate reads an item as it read the dimension inside its category: a dimension with confidence above 0
  whose `score × coverage` is under the gate caps its lens's band, by name.
- The headline's coherence cap reads each item as a category of one, so the headline still never out-promises the
  weakest of the dimensions the `code-quality` category used to average.
- A catalog that does not declare the field folds every lens through categories. No published rubric version declares
  it, so every published score folds exactly as it was published.

## What took effect

- Proposal 0035's status, and the proposal and decision indexes.
- [cai-scoring.md](../spec/cai-scoring.md): the rule above, so a second implementation reproduces it.
- **The reference scorer** ([`src/Cai.Scoring`](../../src/Cai.Scoring)): `CatalogLens.FoldsDimensionsAsItems`, read by
  `CaiScorer.Score`; a catalog that files a category in such a lens is refused; tests in
  `tests/Cai.Tests/CodeHealthFoldsDimensionsAsItemsTests.cs`, among them one that no published rubric version declares
  the field. The rubric gate already counts any change to a catalog's `lenses` as moving numbers.

## What did not yet take effect

- **The rubric version.** The next rubric version declares `foldsDimensionsAsItems: true` on `codeHealth` and files D1,
  D2, D3, D4, D17 and D18 under no category, published through the rubric gate with this decision linked. The proposal
  asked for the corpus effect (how many scores move, median and range, bands changed); the reference scorer refolds
  every published delivery under that catalog, and the count is stated when the version is published. Until then every
  published score stands under the rubric version its delivery names.
- **The reference scorer package.** Producers fold with the published package; the version carrying this rule is
  packed from the merge of this decision and named in the changelog.
- **Producers' implementations.** No producer measures anything differently. For it to take effect, a producer:
  1. takes the reference scorer package that carries this rule, or implements §2.3, §3, §4.1 and §6 of
     [cai-scoring.md](../spec/cai-scoring.md) as written;
  2. stamps its deliveries with the new rubric version and folds them under its catalog;
  3. keeps sending D1, D2, D3, D4, D17 and D18 in `dimensions[]` with their score, confidence and coverage; the
     category it states for them is either empty or `code-quality` / `explicit-debt`, and is not folded;
  4. records the change as a new measurement version of its engine.

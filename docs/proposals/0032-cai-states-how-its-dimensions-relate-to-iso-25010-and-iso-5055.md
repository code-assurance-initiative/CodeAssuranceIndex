# Proposal 0032: CAI states how its dimensions relate to ISO/IEC 25010 and ISO/IEC 5055

- **Number:** 0032
- **Filed:** 2026-12-21
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that produces CAI evidence, and commercial products built on it, and owns
  code measured by CAI. A buyer who reads quality in ISO terms can read CAI more easily after this, which helps every engine that
  produces CAI evidence, the proposer's included. He is also the acting maintainer, i.e. the decider
  ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** no. The page is informative; no definition, weight or rubric changes.
- **Status:** Accepted by [decision 0032](../decisions/0032-cai-states-how-its-dimensions-relate-to-iso-25010-and-iso-5055.md)

## Problem

Buyers, auditors and procurement describe software quality in the terms of two international standards: ISO/IEC 25010:2023, the
product quality model (nine characteristics, from functional suitability to safety), and ISO/IEC 5055:2021, which counts named
code weaknesses (CWE) under reliability, security, performance efficiency and maintainability. Measurement services that sell to
them state that their measurement is "aligned to ISO/IEC 25010".

CAI mentions neither standard anywhere: no page, no dimension, no history. A reader who asks "which part of 25010 does this
score cover, and what does it not cover?" has to work it out from 146 dimension pages, and nothing tells them where CAI is
silent. That makes the standard harder to adopt than it needs to be, and it leaves the claim "aligned to 25010" to whoever
makes it, checked by nobody.

## Change

1. **A new informative page, [iso-alignment.md](../spec/iso-alignment.md),** with its row-by-row table
   [iso-alignment.tsv](../spec/iso-alignment.tsv). For each of the 146 dimensions that have a page it states the 25010:2023
   characteristic and sub-characteristic it measures, whether that is its primary property or a contribution, and, where the
   dimension counts a weakness on the 5055 lists, the CWE ids. Every row quotes the phrase from the dimension's own page that
   justifies it. It lists, per characteristic, what CAI covers (scored and not-scored-today apart) and what it does not cover at
   all (compatibility, safety, most of interaction capability, capacity, adaptability, replaceability). It names its sources.
2. **The page says what it does not claim:** a CAI score is not a 25010 evaluation and not a 5055 measure, and nothing becomes
   conformant to either standard because of it.
3. **One rule decides a mapping:** a dimension maps to a characteristic when it reads the product (its code, configuration, build,
   and the tests and documentation that ship with it); a dimension that reads people, history or the organisation maps to none,
   with its reason. Tests and documentation contribute to testability and analysability and are never primary. Under this rule
   PF1 (benchmarks in the repository) and P4 (deployment and rollback configuration) contribute, and P1, P3, P6, P12 and R6
   (pipeline and tooling) map to none.
4. **A 5055 link is a match of weakness to weakness.** No dimension page names a CWE id. An id is given only where the page
   describes the weakness the CWE entry defines, and a near miss gets no id (for example AX4, the direction dependencies point
   in, and CWE-1054, a call that skips layers). *Corrected on 2026-12-27:* the example was D1 and CWE-1121, said not to be on
   the 5055 lists. It is on the standard's list for maintainability, though not in MITRE's view, so D1 and R2 now carry it.
5. **The specification index lists the page.** When a dimension page is added or its property changes, its row here changes in the
   same pull request.

## Effect on published scores

None. Nothing the scorer reads changes.

## Alternatives considered

- **Say nothing about ISO.** Leaves the comparison to every reader and every vendor, unchecked.
- **Map only the scored dimensions.** Hides half the coverage; the page lists not-scored-today dimensions apart instead.
- **Claim conformance.** Not true: 25010 defines no measurements, and 5055 conformance needs its own detection patterns.
- **Split the mixed security dimensions (D29, D31, D41, D42, D44, S1, X14 and four runtime ones) across sub-characteristics.**
  Their pages do not say which; splitting would be a guess. They are counted under Security with the sub-characteristic open.

## Questions for the decider

1. **The sources before publication.** The 25010:2023 names come from a secondary source (iso25000.com) checked against the IEC
   webstore listing (edition 2, 2023-11-15, nine characteristics); the 5055 lists come from MITRE's CWE view 1305, which MITRE
   builds from the CISQ/OMG measures ISO adopted, and which differ slightly from the counts CISQ states (28 against 29 for
   maintainability). Should the Initiative buy both standards and check the names and lists against their clauses 3 and 7
   before the page is published, or publish with the sources as stated?
2. **Privacy.** 25010 has no privacy characteristic. D32 and AXP1 (personal data logged, stored or sent on) are mapped to
   confidentiality; C4, C5 and ES3 (retention, data-subject rights, erasure) to none. Keep, or add ISO/IEC 27701 as a third
   reference later?
3. **The 16 catalog dimensions without a page** (all advisory, among them D30, known-vulnerable dependencies) are not mapped,
   because a mapping must quote the dimension's own page. They are listed by name on the page. Keep that rule?

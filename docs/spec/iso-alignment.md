# How CAI's dimensions relate to ISO/IEC 25010 and ISO/IEC 5055

**Informative.** This page says, for every dimension the standard defines, which quality characteristic of ISO/IEC 25010:2023
(the product quality model) it measures, and, where a dimension counts a weakness on the ISO/IEC 5055:2021 lists, which one. It
changes no definition and no score. The row-by-row mapping, with the phrase from each dimension's own page that justifies it,
is [iso-alignment.tsv](iso-alignment.tsv).

**What it does not claim.** A CAI score is not an ISO/IEC 25010 evaluation and not an ISO/IEC 5055 measure, and no codebase or
engine is conformant to either standard because of this page. ISO/IEC 25010 defines characteristics, not measurements; a CAI
dimension is one way of measuring a part of one. An ISO/IEC 5055 measure counts every occurrence of every weakness on its lists
by the detection patterns of that standard; a CAI dimension that counts one of those weaknesses under its own rules is evidence
about that weakness, and nothing more.

**The rule for a mapping.** A dimension maps to a characteristic when it reads the product: its code, configuration, build and
the tests and documentation that ship with it. A dimension that reads the people who work on it, its history or the organisation
around it maps to none, with the reason given. Tests and documentation are read as evidence of testability and analysability, so
they contribute and are never primary.

## How to read this

- Input: the 146 dimension pages in `docs/spec/dimensions/` of the CAI repository (rubric catalog `rubric-2026.11.7` defines 162 dimensions; the 16 without a page are listed at the end and are **not mapped**).
- **Scored** means the page says `Scored: yes` and nothing else (107 dimensions). **Not scored today** covers the 38 pages whose status reads "yes in the standard (the catalog does not declare it advisory); the one existing engine reports it advisory, so no published score includes it", and GD1, whose page says "yes, advisory" (published 0-10, never folded). In the tables these are listed separately so no claim about published CAI numbers rests on them.
- **primary**: the dimension's own page states the property in words that match the sub-characteristic's definition (for example "hard to test and change" → Testability, Modifiability). **contributes**: the measured thing bears on the sub-characteristic but the page does not state it as the purpose, or the dimension measures a proxy (presence of a practice, tests of the product rather than the product). In the lists below a trailing `*` marks "contributes".
- `(not fixed by the spec)` as sub-characteristic: the page plainly measures Security, but neither the page nor the 25010 definitions settle *which* security sub-characteristic (headers, hardening, SAST mixtures). These are counted under Security only.
- Every justification in [iso-alignment.tsv](iso-alignment.tsv) is a quotation from the page itself; a script checked that every quoted phrase occurs in its page (whitespace normalised) and that every CWE id listed is on the list of that characteristic in ISO/IEC 5055:2021 itself (its clauses 6 and 7).
- **5055 links are by weakness match, not by citation.** No dimension page names a CWE id. D29 says it counts weaknesses "of a recognised kind (for example one listed in CWE or the OWASP Top Ten)" and names examples by description. A CWE id is given only where the page describes the same weakness the CWE entry defines (e.g. X16 "a loop that never ends" → CWE-835 Loop with Unreachable Exit Condition). Where the page describes something near but not the same, no CWE is given. A 5055 measure counts *all* occurrences of *all* its CWEs using the detection patterns in the standard's own text (clause 8); a CAI dimension that counts one of those weaknesses with its own rules is evidence about that weakness, **not** a conformant 5055 measure.

## ISO/IEC 25010:2023: coverage per characteristic and sub-characteristic

| Characteristic | Sub-characteristic | Scored dimensions | Not scored today | Count (primary / contributes) |
|---|---|---|---|---|
| Functional suitability | Functional completeness | IC1* | GD1* | 0 / 2 |
| Functional suitability | Functional correctness | — | X25* | 0 / 1 |
| Functional suitability | Functional appropriateness | — | — | 0 / 0  **GAP** |
| Performance efficiency | Time behaviour | PF1*, PF3, X23* | — | 1 / 2 |
| Performance efficiency | Resource utilization | PF1*, X2*, X23 | PF2, X18* | 2 / 3 |
| Performance efficiency | Capacity | — | — | 0 / 0  **GAP** |
| Compatibility | Co-existence | — | — | 0 / 0  **GAP** |
| Compatibility | Interoperability | — | — | 0 / 0  **GAP** |
| Interaction capability | Appropriateness recognizability | — | — | 0 / 0  **GAP** |
| Interaction capability | Learnability | — | — | 0 / 0  **GAP** |
| Interaction capability | Operability | AC4* | — | 0 / 1 |
| Interaction capability | User error protection | — | — | 0 / 0  **GAP** |
| Interaction capability | User engagement | — | — | 0 / 0  **GAP** |
| Interaction capability | Inclusivity | AC1, AC2, AC3, AC4, AC5, AC6 | AXR1 | 7 / 0 |
| Interaction capability | User assistance | AC1*, AC2*, AC3*, AC4*, AC5*, AC6* | AXR1* | 0 / 7 |
| Interaction capability | Self-descriptiveness | — | — | 0 / 0  **GAP** |
| Reliability | Faultlessness | AX1, AX2, AX9*, D17*, DM5*, DM9*, DM11, DM12*, ES1, PF3*, X1, X3, X5* | X6, X7, X8*, X9*, X12*, X13, X16, X18*, X19*, X21*, X22, X26*, X27, X28, X29, X30*, X32 | 15 / 15 |
| Reliability | Availability | P2* | X17* | 0 / 2 |
| Reliability | Fault tolerance | ED1*, ED4, P7 | — | 2 / 1 |
| Reliability | Recoverability | ES1*, P4*, P5 | — | 1 / 2 |
| Security | Confidentiality | C1, C2, D13, D28, D32, D40 | AXA1, AXK1*, AXP1 | 8 / 1 |
| Security | Integrity | C1*, C2*, D36*, ES2* | AXK1*, SC1*, X24* | 0 / 7 |
| Security | Non-repudiation | C3* | — | 0 / 1 |
| Security | Accountability | C3 | — | 1 / 0 |
| Security | Authenticity | D36* | AXA1* | 0 / 2 |
| Security | Resistance | — | X15*, X17* | 0 / 2 |
| Security | (not fixed by the spec) | D29, D31, D41, D42, D44*, S1, X14 | AXH1, AXI1, AXO1*, AXS1 | 9 / 2 |
| Maintainability | Modularity | AX4, AX5, AX6, AX7, AX8, AX10*, D3*, D5, D6, D7, D23, D26, D35, DM1, DM3, DM4*, DM5*, DM6, DM7*, DM10, ED2*, R9, R11 | AX3, X31* | 18 / 7 |
| Maintainability | Reusability | P10 | — | 1 / 0 |
| Maintainability | Analysability | D2, D3*, D17*, D18*, D27, ED3*, IC1*, M1*, M2*, M3*, M4*, P2, R2*, R3*, R7*, R9*, X3*, X4* | X12*, X20* | 3 / 17 |
| Maintainability | Modifiability | D1, D4*, D5*, D12*, D15*, DM9, P8*, R5*, R8*, R10* | X10* | 2 / 9 |
| Maintainability | Testability | AX8*, D1, D8*, D10*, D11*, DM12, P9*, P11*, R2*, R4* | AXB2* | 2 / 9 |
| Maintainability | (not fixed by the spec) | DM2*, R1* | — | 0 / 2 |
| Flexibility | Adaptability | — | — | 0 / 0  **GAP** |
| Flexibility | Scalability | AX9* | — | 0 / 1 |
| Flexibility | Installability | P4*, R8* | AXB1*, AXB2* | 0 / 4 |
| Flexibility | Replaceability | — | — | 0 / 0  **GAP** |
| Safety | Operational constraint | — | — | 0 / 0  **GAP** |
| Safety | Risk identification | — | — | 0 / 0  **GAP** |
| Safety | Fail safe | — | — | 0 / 0  **GAP** |
| Safety | Hazard warning | — | — | 0 / 0  **GAP** |
| Safety | Safe integration | — | — | 0 / 0  **GAP** |

Distinct dimensions per characteristic (any strength, scored or not): Functional suitability 3; Performance efficiency 6; Compatibility 0; Interaction capability 7; Reliability 37; Security 27; Maintainability 64; Flexibility 5; Safety 0.

**Mapped to no 25010 characteristic (12)**, each with its reason:

- C4 Data Retention (scored): "data has a defined lifetime" [none: legal compliance (GDPR storage limitation); 25010:2023 has no privacy/compliance characteristic]
- C5 Data-Subject Rights (scored): "GDPR data-subject requests are supported in code" [none: legal compliance (GDPR data-subject rights); a functional requirement of one regulation, not a 25010 product characteristic]
- D14 License Compliance (scored): "licenses of third-party packages are compatible with your policy" [none: legal/licensing compliance of third-party packages; not a 25010 product characteristic]
- D16 Bus Factor (scored): "knowledge is concentrated in too few people" [none: people/process: distribution of knowledge among contributors (git history), not a property of the product]
- D34 Knowledge Freshness (scored): "Whether anyone still has living knowledge of each file" [none: people/process: whether contributors still know the code, not a property of the product]
- D37 Vulnerability-disclosure Policy (scored): "publishes a coordinated-vulnerability-disclosure policy" [none: governance: presence of a disclosure policy file, a process artefact, not a property of the product]
- ES3 PII in the event store (scored): "a GDPR right-to-erasure risk" [none: legal compliance (GDPR right to erasure) of stored data; 25010:2023 has no privacy/compliance characteristic]
- P1 CI/CD gates (scored): "an automated pipeline builds and tests every change" [none: development process: the CI pipeline, not the product]
- P3 Security & performance tooling (scored): "presence, not runtime" [none: development process: tooling wired into the pipeline (presence, not runtime)]
- P6 Release Hygiene (scored): "a maintained changelog and explicit version stamping" [none: release-management process: changelog and version stamping]
- P12 CI test-gate honesty (scored-in-standard; engine-reports-advisory): "Whether the CI gate executes the test inventory it appears to have" [none: development process: what the CI gate runs]
- R6 Tooling (scored): "The presence of that wiring" [none: development process: tooling wired in scripts/CI (presence, not that it runs)]

## Gaps: what ISO/IEC 25010:2023 names and CAI does not measure

- **Compatibility** (co-existence, interoperability): no dimension. Nearest are P10 (library API and semantic versioning, mapped to Reusability) and AXO1 (served API description diffed against the committed one, mapped to Security); neither page states interoperability as its property.
- **Safety** (operational constraint, risk identification, fail safe, hazard warning, safe integration): no dimension. CAI has no functional-safety lens.
- **Functional suitability**: only proxies. GD1 and IC1 (unfinished code) contribute to functional completeness and X25 (inert configuration knob) to functional correctness. CAI does not, and from code alone cannot, judge whether functions meet their requirements; functional appropriateness is not touched.
- **Performance efficiency / Capacity**: no dimension. Time behaviour and resource utilization are covered only by code-hygiene readings (PF2, PF3, X2, X18, X23) and by benchmark presence (PF1); nothing measures actual response time or throughput.
- **Interaction capability**: only what the accessibility lens reads (AC1-AC6, AXR1): inclusivity, with contributions to user assistance (the 2023 edition splits the earlier "accessibility" into these two) and, from AC4, to operability. Appropriateness recognizability, learnability, user error protection, user engagement and self-descriptiveness: no dimension.
- **Reliability / Availability**: only contributions (P2 health checks, X17 process-ending stack overflow); no dimension measures uptime or redundancy. Recoverability rests on P5 (primary), with ES1 and P4 contributing.
- **Flexibility**: adaptability and replaceability have no dimension; scalability only via AX9 (read-replica routing); installability only via proxies (AXB1, AXB2, P4, R8).
- **Security / Non-repudiation**: only C3 (audit trail) contributes. Authenticity has no primary dimension (AXA1 and D36 contribute); no page measures authentication strength itself.
- Note the converse: CAI measures much that 25010 does not model as product quality: process and people (P1, P3, P6, P12, R6, D16, D34), legal compliance (C4, C5, D14, ES3) and governance (D37).

## ISO/IEC 5055:2021: coverage per characteristic

### Reliability: 13 of 74 weaknesses in the list touched

- Scored dimensions: AX2, D17, P7, PF3, X1, X3
- Not scored today: X13, X16, X18, X22, X26, X7
  - CWE-252 Unchecked Return Value: X3
  - CWE-390 Detection of Error Condition Without Action: D17, X3
  - CWE-391 Unchecked Error Condition: D17, X3
  - CWE-392 Missing Report of Error Condition: X7 (not scored)
  - CWE-404 Improper Resource Shutdown or Release: X18 (not scored)
  - CWE-476 NULL Pointer Dereference: X3
  - CWE-567 Unsynchronized Access to Shared Data in a Multithreaded Context: AX2
  - CWE-667 Improper Locking: X22 (not scored)
  - CWE-772 Missing Release of Resource after Effective Lifetime: X18 (not scored)
  - CWE-820 Missing Synchronization: X26 (not scored)
  - CWE-833 Deadlock: PF3, X1, X13 (not scored)
  - CWE-835 Loop with Unreachable Exit Condition: X16 (not scored)
  - CWE-1088 Synchronous Access of Remote Resource without Timeout: P7
- Not covered by any page (61; a child CWE is listed here unless a page describes it, even when its parent is touched): CWE-119, CWE-120, CWE-123, CWE-125, CWE-130, CWE-131, CWE-170, CWE-194, CWE-195, CWE-196, CWE-197, CWE-248, CWE-366, CWE-369, CWE-394, CWE-401, CWE-415, CWE-416, CWE-424, CWE-456, CWE-457, CWE-459, CWE-480, CWE-484, CWE-543, CWE-562, CWE-595, CWE-597, CWE-662, CWE-665, CWE-672, CWE-681, CWE-682, CWE-703, CWE-704, CWE-758, CWE-764, CWE-775, CWE-786, CWE-787, CWE-788, CWE-805, CWE-821, CWE-822, CWE-823, CWE-824, CWE-825, CWE-908, CWE-1045, CWE-1051, CWE-1058, CWE-1066, CWE-1070, CWE-1077, CWE-1079, CWE-1082, CWE-1083, CWE-1087, CWE-1096, CWE-1097, CWE-1098

### Security: 18 of 73 weaknesses in the list touched

- Scored dimensions: AX2, C3, D13, D28, D29, IC1, X3
- Not scored today: X15, X16, X18, X22, X26, X28
  - CWE-22 Improper Limitation of a Pathname to a Restricted Directory: D29
  - CWE-77 Improper Neutralization of Special Elements used in a Command: D29
  - CWE-79 Improper Neutralization of Input During Web Page Generation: D29
  - CWE-89 Improper Neutralization of Special Elements used in an SQL Command: D29
  - CWE-129 Improper Validation of Array Index: X28 (not scored)
  - CWE-252 Unchecked Return Value: X3
  - CWE-259 Use of Hard-coded Password: D13, D28
  - CWE-321 Use of Hard-coded Cryptographic Key: D13, D28
  - CWE-404 Improper Resource Shutdown or Release: X18 (not scored)
  - CWE-567 Unsynchronized Access to Shared Data in a Multithreaded Context: AX2
  - CWE-570 Expression is Always False: IC1
  - CWE-667 Improper Locking: X22 (not scored)
  - CWE-772 Missing Release of Resource after Effective Lifetime: X18 (not scored)
  - CWE-778 Insufficient Logging: C3
  - CWE-789 Memory Allocation with Excessive Size Value: X15 (not scored)
  - CWE-798 Use of Hard-coded Credentials: D13, D28
  - CWE-820 Missing Synchronization: X26 (not scored)
  - CWE-835 Loop with Unreachable Exit Condition: X16 (not scored)
- Not covered by any page (55; a child CWE is listed here unless a page describes it, even when its parent is touched): CWE-23, CWE-36, CWE-78, CWE-88, CWE-90, CWE-91, CWE-99, CWE-119, CWE-120, CWE-123, CWE-125, CWE-130, CWE-131, CWE-134, CWE-194, CWE-195, CWE-196, CWE-197, CWE-366, CWE-369, CWE-401, CWE-415, CWE-416, CWE-424, CWE-434, CWE-456, CWE-457, CWE-477, CWE-480, CWE-502, CWE-543, CWE-564, CWE-571, CWE-606, CWE-611, CWE-643, CWE-652, CWE-662, CWE-665, CWE-672, CWE-681, CWE-682, CWE-732, CWE-775, CWE-783, CWE-786, CWE-787, CWE-788, CWE-805, CWE-821, CWE-822, CWE-823, CWE-824, CWE-825, CWE-1057

### Performance efficiency: 2 of 18 weaknesses in the list touched

- Scored dimensions: —
- Not scored today: X18
  - CWE-404 Improper Resource Shutdown or Release: X18 (not scored)
  - CWE-772 Missing Release of Resource after Effective Lifetime: X18 (not scored)
- Not covered by any page (16; a child CWE is listed here unless a page describes it, even when its parent is touched): CWE-401, CWE-424, CWE-775, CWE-1042, CWE-1043, CWE-1046, CWE-1049, CWE-1050, CWE-1057, CWE-1060, CWE-1067, CWE-1072, CWE-1073, CWE-1089, CWE-1091, CWE-1094

### Maintainability: 7 of 29 weaknesses in the list touched

- Scored dimensions: D1, D17, D4, D5, IC1, R10, R2, R3, R7, R9
- Not scored today: AX3, X12
  - CWE-561 Dead Code: D17, IC1, R7, X12 (not scored)
  - CWE-570 Expression is Always False: IC1
  - CWE-1041 Use of Redundant Code: D4, R10
  - CWE-1047 Modules with Circular Dependencies: AX3 (not scored), D5, R9
  - CWE-1080 Source Code File with Excessive Number of Lines of Code: R3
  - CWE-1085 Invokable Control Element with Excessive Volume of Commented-out Code: D17
  - CWE-1121 Excessive McCabe Cyclomatic Complexity Value: D1, R2
- Not covered by any page (22; a child CWE is listed here unless a page describes it, even when its parent is touched): CWE-407, CWE-478, CWE-480, CWE-484, CWE-571, CWE-783, CWE-1045, CWE-1048, CWE-1051, CWE-1052, CWE-1054, CWE-1055, CWE-1062, CWE-1064, CWE-1074, CWE-1075, CWE-1079, CWE-1084, CWE-1086, CWE-1087, CWE-1090, CWE-1095


## Catalog dimensions with no page (not mapped)

The rubric catalog `rubrics/rubric-2026.11.7/rubric-catalog.json` defines 16 dimensions that have no page in `docs/spec/dimensions/`; the catalog declares every one of them advisory. Under the rule "justified by the dimension's own spec text" they are not mapped. Their catalog titles: D19 Documentation Quality, D20 ADR Quality, D21 Naming Consistency, D22 Internal API Consistency, D24 Comment Value, D25 ADR Conformance, D30 Dependency Vulnerabilities, D43 Malicious Dependencies, DM8 Value-object opportunities, ED5 Idempotency, LA1 Personal-Data Handling (GDPR), LA2 Alt-Text Quality (WCAG 1.1.1), LA3 Vulnerability-Disclosure Policy, LA4 Dev/Test/Prod Separation, LA5 Link & Button Text Quality (WCAG 2.4.4), LA6 Heading & Label Text Quality (WCAG 2.4.6). D30 (known-vulnerable dependencies) would be the obvious Security mapping once it has a page; it is advisory by decision 0006, and 5055 does not cover vulnerable components.

## Sources

- **The standards themselves.** ISO/IEC 25010:2023 (edition 2, 2023-11): the nine characteristics and forty sub-characteristics, by name and grouping, checked against clause 3. ISO/IEC 5055:2021: the four weakness lists, checked against clauses 6 and 7. Both were bought and read for this page on 2026-12-27, as [decision 0032](../decisions/0032-cai-states-how-its-dimensions-relate-to-iso-25010-and-iso-5055.md) asks. The page gives names, CWE ids and counts only, never the standards' text.
- **How ISO/IEC 5055 counts.** Reliability 74, Security 73, Performance efficiency 18 and Maintainability 29: 194 places on the four lists, held by 137 different weaknesses. The standard states 19 for Performance efficiency, because its clause 7.2 lists CWE-1060 twice. Its table for Security (6.7) also prints CWE-917, which clause 7.4 does not have; the 73 it states is the count without it, and this page follows clause 7.4.
- **Where MITRE's view differs.** Earlier drafts of this page took the lists from MITRE's CWE view 1305, "CISQ Quality Measures (2020)", https://cwe.mitre.org/data/definitions/1305.html (CWE 5.1). Against the standard it lacks CWE-1121 (Maintainability), CWE-391 (Reliability) and CWE-1057 (Security), and it has six more under Security: CWE-624, CWE-764, CWE-833, CWE-917, CWE-1058 and CWE-1096. A reader who counts from MITRE's view gets other totals than this page.
- Public pages that describe the standards, for a reader without a copy: https://iso25000.com/index.php/en/iso-25000-standards/iso-25010 (25010; it does not state the edition), https://webstore.iec.ch/en/publication/90024 (25010:2023, edition 2.0) and https://www.it-cisq.org/standards/code-quality-standards/ (5055, and that it is OMG's ASCQM, https://www.omg.org/spec/ASCQM/ , adopted by ISO).
- CAI: `docs/spec/README.md`, `docs/spec/cai-scoring.md` (lenses, categories, advisory vs scored), `docs/spec/dimensions/*.md` (146 pages), `rubrics/rubric-2026.11.7/rubric-catalog.json`.

# Proposals 0032 to 0034: the exact recomputation

The effect on published scores of proposals [0032](0032-retire-d10-test-quality.md),
[0033](0033-retire-d11-test-reliability.md) and [0034](0034-coverage-is-advisory.md), recomputed exactly by the
reference scorer before any decision. The proposals themselves are not edited; this file is their evidence. Taken
2026-12-21.

## Method

- **What was folded:** the latest published delivery of every repository the registry publishes: **18,661**
  repositories, each under the rubric version its delivery names.
- **How:** with `CaiScorer.Score` (`Cai.Scoring`), once as published and once per proposal with its readings removed
  from the evidence, then once with all three together. A dimension absent from the evidence leaves its lens, exactly
  as a dimension the rubric no longer lists or marks advisory.
  - 0032: D10's reading removed. 0033: D11's reading removed. 0034: D8's and P9's readings removed.
- **Check:** all 18,661 published headlines were reproduced to within 0.05 before any change, so each difference below
  is that proposal alone.
- **Data:** every repository whose headline moves by 0.05 or more under the three together (11,318), its headline as
  published, under each proposal alone and under all three, and its band before and after, is in
  [`0032-0034-recomputation.tsv`](0032-0034-recomputation.tsv).

Headlines are on the 0-100 scale. "Moves" means a change of 0.05 or more. Bands are the scorer's own, per
repository (its quality bar included).

## Result

| | 0032 D10 | 0033 D11 | 0034 D8 | 0034 P9 |
|---|---:|---:|---:|---:|
| Repositories with the reading | 7,883 | 5,410 | 6,547 | 18,660 |
| Headline moves | 5,113: 661 up, 4,452 down | 2,688: 222 up, 2,466 down | 4,750: 4,502 up, 248 down | 219: 144 up, 75 down |
| Change, median | **−0.09** | **−0.03** | **+0.47** | **0.00** |
| Change, 5th-95th percentile | −1.51 to +0.15 | −2.07 to 0.00 | −0.02 to +5.60 | 0.00 to 0.00 |
| Change, extremes | −5.65 to +7.67 | −5.30 to +6.49 | −4.71 to +10.30 | −1.31 to +5.82 |
| Band changes | **150**: 19 up, 131 down | **203**: 6 up, 197 down | **838**: 815 up, 23 down | **15**: 14 up, 1 down |

All three together touch 18,660 repositories; 11,318 move (3,901 up, 7,417 down), median 0.00, 5th-95th percentile
−1.15 to +4.33, extremes −5.53 to +10.30, and **999 bands change**: 824 up (787 Weak → Adequate), 175 down (155
Adequate → Weak).

- **0032 and 0033:** a reading near 10 leaves a production-readiness lens it sat above, so most moves are small and
  down.
- **0034:** a low coverage reading (often 0, a suite that could not pass where it was run) leaves the lens, so most
  moves are up.

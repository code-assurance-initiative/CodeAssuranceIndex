# Proposal 0033: Retire D11, test reliability

- **Number:** 0033
- **Filed:** 2026-12-21
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** as for [proposal 0032](0032-retire-d10-test-quality.md). Retiring D11 removes the second
  full run of a test suite that CCA made to read it.
- **Moves scores:** yes.
- **Status:** Accepted by [decision 0033](../decisions/0033-retire-d11-test-reliability.md)

## Problem

D11 ("Test Reliability", production-readiness lens, scored, ceiling rung Verified) is defined as *"Whether the tests
pass reliably, with no flakiness."* Reading it needs the suite executed more than once inside an isolated scan. Over
the same 15,374 repositories as proposal 0032:

1. **Activation.** 4,495 repositories (**29 %**) carry a reading; for the others the suite could not be run where the
   scan runs (credentials, networks, databases, containers, devices), which says nothing about its reliability.
2. **Saturation.** Of the 4,495, 4,292 (**95 %**) read 9.5 or more; the median is 10.
3. **Disputes.** None.
4. **The construct.** Flakiness is real, but two runs in a scan observe it only by chance: a suite with a 1-in-50
   flaky test passes two runs 96 % of the time. A team learns about its flaky tests from its own CI history, which a
   measurement of one commit does not have.

## Change

In the next rubric version: D11 is removed from the catalog. Its id is retired and never reused.

## Effect on published scores

Recomputed exactly ([0032-0034-recomputation.md](0032-0034-recomputation.md)): of 5,410 published repositories with a
D11 reading, 2,688 move (222 up, 2,466 down), median **−0.03**, 5th-95th percentile −2.07 to 0.00, extremes −5.30 to
+6.49; **203 bands change**: 6 up, 197 down (182 Adequate → Weak).

## Alternatives considered

- **More runs.** Each run is a full execution of the suite; three or five would multiply the cost of every
  measurement to read a dimension that is at 10 for 95 % of suites.
- **Read CI history.** Not part of what a measurement of one commit is; a producer may offer it as its own advice.

## Questions for the decider

1. Retire the id outright?

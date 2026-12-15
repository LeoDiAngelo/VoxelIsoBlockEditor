# Known issues and open work

Initial static review, not runtime-confirmed. See ../QUALITY_REVIEW.md for file/method/line evidence, and ../VALIDATION.md for regression coverage. Do not mark resolved without actual candidate-specific verification. Update status with date, evidence link and remaining limitations.

| ID | Priority | Status | Summary |
|---|---|---|---|
| Q1 | P1 | OPEN / source risk | Superseded dirty/full generations may lose coverage; deterministic normal and packed repro first. |
| Q2 | P1 | OPEN / source risk | Worker/upload faults and acknowledgement/recovery. |
| Q3 | P1 | OPEN / source risk | Bounded scene parser, atomic save/load and compatibility. |
| Q4 | P1 | OPEN / source risk | Failed mutations, palette saturation, occupancy/index consistency. |
| Q5 | P2 | OPEN / unverified | WPF/GPU lifecycle resize/reload/reset. |
| Q6 | P2 | OPEN / unmeasured | Snapshot/upload latency and allocations; comparable perf baseline required. |
| Q7 | P2 | OPEN / source observation | No formal tests in supplied solution, testability and documentation gaps. |

Priority: Windows baseline first, Q1 reproduction and owner-approved fix, then Q2–Q5, measured Q6 and focused Q7. Test project setup may be a separate prerequisite task. Never claim initial hypotheses are reproduced unless observed.

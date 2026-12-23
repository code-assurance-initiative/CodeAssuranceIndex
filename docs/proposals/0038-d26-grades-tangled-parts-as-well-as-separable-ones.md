# Proposal 0038: D26 grades an oversized project's tangled parts as well as its separable ones

- **Number:** 0038
- **Filed:** 2026-12-23
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that produces CAI evidence, and commercial products built on it, and owns
  code measured by CAI. The problem was found by comparing that engine's readings with another measurement service's published
  ratings of the same public repositories. He is also the acting maintainer, i.e. the decider
  ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** yes.
- **Status:** Rejected by [decision 0038](../decisions/0038-d26-grades-tangled-parts-as-well-as-separable-ones.md)

## Problem

[D26](../spec/dimensions/D26.md) asks whether each project is "a focused, coherent unit rather than an oversized grab-bag". For an
oversized project it reads one thing: the **separable share**, the types in parts that reach the rest only through a shared core.
A project with no separable part "scores 10, whatever its size", and the text says why: "A large project whose parts reference
each other is one coherent unit."

That reads one kind of grab-bag and calls the other kind coherent. An oversized project whose parts all reference each other in a
loop is not a unit that holds together; it is one whose parts can no longer be told apart. In December 2026 seven public Rust
applications of 270,000-700,000 production lines each had one to four crates over D26's bounds (one of 45,000 lines and 234
types over 11 directories). No flagged crate had a separable part in six of them, and only a small one in the seventh; D26 read
10 on all seven. Another service's published
rating of the same code put their architecture near the bottom of its scale, and named the oversized crates and one module cycle
covering 53 % of the largest one as its main findings.

There is a second gap, in the text only. With two or more projects, D26.md charges each flagged project on its size alone
(`1 + clamp(log2(overshoot), 0, 1)`). Outside C# and Visual Basic .NET, the existing reading weights that charge by the project's
separable share wherever the references between its parts can be read, so a coherent oversized project costs nothing in a
repository of many projects, as it costs nothing alone. The text does not say so, and in C# and Visual Basic .NET the reading
charges size alone. One rule should govern one project and many, in every language.

## Change

In D26.md:

1. **Pending re-definition, Parts of one project**, add after *Separable share*:

   > - **Tangled part:** a part that is not in the shared core and that belongs to a tangle. A tangle is a largest group of two or
   >   more parts outside the shared core in which every part reaches every other by following references (references touching
   >   the shared core are not followed).
   > - **Tangled share:** the types in all tangled parts ÷ all the project's types.
   > - **Seam share:** the larger of the separable share and the tangled share. A type is never in both: a separable part
   >   reaches the rest only through the shared core, so it is in no tangle.

2. **Unit and denominator, One project:** "the figure used is its **separable share**" becomes "the figure used is its **seam
   share**". Rename the section *Parts of one project (separable share)* to *Parts of a project (seam share)*: the rules apply to
   every flagged project whose references can be read, whatever the project count.

3. **Score, Two or more projects:** the penalty becomes

   > penalty = (1 + clamp(log2(overshoot), 0, 1)) × w
   >
   > where w is the project's seam share when the references between its parts can be read, and 1 when they cannot.

4. **Score, Exactly one project:** "score = clamp(10 × (1 − separable share), 0, 10). A flagged project with no separable part
   scores 10, whatever its size." becomes "score = clamp(10 × (1 − seam share), 0, 10). A flagged project with neither a separable
   nor a tangled part scores 10, whatever its size."

5. **What the result is not:** "It is not a request to split. A large project whose parts reference each other is one coherent
   unit." becomes "It is not a request to split. A large project whose parts depend on a shared core, with no loop between them,
   is one coherent unit."

## Effect on published scores

- Oversized projects whose parts form loops outside their shared core score lower, alone or among many.
- Outside C# and Visual Basic .NET, the two-or-more-projects formula states what the existing reading already does, so such a
  repository with no tangled part does not move.
- In C# and Visual Basic .NET, a repository of several projects whose oversized projects are coherent (no separable and no tangled
  part) rises: those projects stop costing on size alone.
- Not yet measured over the corpus; the decider has the count before deciding.

## Alternatives considered

- **Charge oversized projects on size alone again**, as the two-or-more text says today. Reads a coherent large project as a
  grab-bag, which D26 was changed to stop doing for one project.
- **Leave tangles to R9** ([proposal 0037](0037-r9-reads-module-cycles-in-rust.md)). R9 reads cycles between files in any project,
  large or small; D26 reads whether a project too large for its bounds is still one unit. A tangle between parts is the second
  property: it is the reason the size is a problem. The two can both fall on one repository, from two properties.
- **Weigh a tangle by its share of references instead of types.** Every other share in D26 counts types; one unit keeps the
  shares comparable.

## Questions for the decider

1. Should a tangle need a minimum size (for example at least 5 % of the project's types) before it counts, as a separable part
   needs at least 5 types?
2. Apply the seam-share weight to C# and Visual Basic .NET repositories of several projects too (as written), or keep size alone
   there until their effect is measured?

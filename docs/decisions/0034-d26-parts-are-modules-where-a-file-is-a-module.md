# Decision 0034: In a language where a file is a module, D26's parts are modules

- **Decision:** 0034
- **Date:** 2026-12-22
- **Decided by:** Jimmy Borch (owner), for the CAI team (the acting maintainer, under the interim pragmatic rule of
  [decision 0011](0011-interim-pragmatic-governance.md))
- **Proposal:** [0034: In a language where a file is a module, D26's parts are modules](../proposals/0034-d26-parts-are-modules-where-a-file-is-a-module.md)
- **Outcome:** Accepted as written; its question answered below.
- **Supersedes:** nothing.

## Conflicts and recusals

The proposer and the decider are the same person. He maintains an engine that produces CAI evidence and commercial
products built on it, and owns code measured by CAI. The problem was found by comparing his engine's readings with
another measurement service's published ratings of the same public repositories. The change lowers no bar for his
engine: it applies to every producer's D26 alike, and the module path it reads is the one the language itself declares,
so any producer reaches the same parts. Nobody else can decide today, so nobody recused.

## Comment

None. The comment period is paused until the steering group exists
([decision 0019](0019-the-comment-period-is-paused-until-the-steering-group-exists.md)).

## Reasons

- D26's separable share needs the parts of one project. Read by directory, a Rust crate whose modules are files directly
  in `src/` is one part, the root, so its separable share is 0 and it scores 10 whatever its size: the dimension sees no
  structure where the language declares one.
- In Rust the module path is the structure: `src/render.rs` is the module `render` exactly as `src/render/mod.rs` is.
  Reading parts by module path reads what the language declares, and gives the same parts from the same source to any
  producer.
- Where directories already are the structure the language declares, the directory rule stays.

## Answers to the proposal's questions

1. **Rust now**, the language where the evidence was found. In another language where a file is a module (for example
   Python), the directory rule holds until a later proposal, with its own evidence from that language, gives it the
   module rule.

## What took effect

- Proposal 0034's status, and the proposal and decision indexes.
- [D26's page](../spec/dimensions/D26.md), *Pending re-definition*, *Parts of one project (separable share)*: the *Root*
  and *Part* rules as quoted in the proposal's *Change* section.

## What did not yet take effect

- **The rubric version.** D26's new definition takes effect in the next rubric version, published through the rubric
  gate with this decision linked. Until then every published score stands under the rubric version its delivery names.
- **Producers' implementations.** Each producer follows when it measures under that version. For it to take effect,
  a producer:
  1. for a Rust project that is the only project in the population and is flagged, reads each type's module path (the
     path the crate's module tree gives the file that declares it, so `src/render.rs` and `src/render/mod.rs` are both
     `render`) instead of its directory;
  2. takes as the root the deepest module path that holds at least 90 % of the types, in it or below it, and as the
     parts the first module below the root;
  3. keeps the directory rule for every language other than C#, Visual Basic .NET and Rust, and every other rule of D26
     unchanged: bounds, spread, references, shared core, separable part and score;
  4. records the change as a new measurement version of its engine, and stamps the deliveries it measures under the
     new rubric version.

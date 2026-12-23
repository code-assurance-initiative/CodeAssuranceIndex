# Proposal 0037: R9 reads import cycles between Rust modules too

- **Number:** 0037
- **Filed:** 2026-12-23
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that produces CAI evidence, and commercial products built on it, and owns
  code measured by CAI. The problem was found by comparing that engine's readings with another measurement service's published
  ratings of the same public repositories. He is also the acting maintainer, i.e. the decider
  ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** yes.
- **Status:** Rejected by [decision 0037](../decisions/0037-r9-reads-import-cycles-between-rust-modules-too.md)

## Problem

No scored dimension reads a cycle between the modules inside one project outside the frontend languages.

- [AX3](../spec/dimensions/AX3.md) reads cycles between projects only: "Cycles between namespaces inside one project are reported
  next to this dimension but are not counted."
- [R9](../spec/dimensions/R9.md) reads cycles between files, but only in JavaScript and TypeScript.
- [D26](../spec/dimensions/D26.md) reads a project's size and its separable parts, not cycles between them.

So a project whose modules form one large cycle, where most of its files can only be understood and changed together, reads 10 on
every architecture dimension that looks at structure. In December 2026 seven public Rust applications of 270,000-700,000
production lines each read 10 on AX3 and D26, and 81-90 on the architecture lens. Another service's published rating of the
same code put their architecture near the bottom of its scale, and named one module cycle covering 53 % of the largest crate as
its main finding. The cycle is in the code: the crate graph is acyclic, and the cycle runs between the modules of one crate.

In Rust a module is a file (`src/render.rs` is the module `render`), and a module names another through a path in the same crate
(`use crate::render::Canvas`, `super::`, `self::`). That is the same property R9 reads in JavaScript and TypeScript: files that
load each other in a loop.

## Change

In R9.md:

1. **Property:** replace "Import cycles in the module graph of the frontend code (the code of the user interface that runs in the
   browser or another client)" with "Import cycles in the module graph of the code".
2. **Applies to:** add "Rust, where each source file is a module (a `mod.rs` or a file named for its module)."
3. **Unit and denominator**, after the list of what is not an import, add:

   > **In Rust**, file A imports file B when A names an item that B declares through a path inside the same crate: a `use`
   > declaration or a qualified path starting at `crate::`, `self::` or `super::`, or at a module of the crate. A path is
   > followed through re-exports (`pub use`) to the file that declares the item, so a re-export alone does not make the
   > re-exporting file part of a cycle. A glob (`use m::*`) imports the file of module `m`. These are not imports: a `mod`
   > declaration (it declares a child module, it does not use it), a path to another crate, a path written in a macro's
   > definition, and a path inside a `#[cfg(test)]` item. Each crate is its own graph: a cycle never spans two crates
   > (AX3 reads those).

4. **What the result is not:** replace "It is not limited to code that runs in a browser. Production code in the same languages that
   runs on a server is read too." with "It reads JavaScript, TypeScript and Rust. Other languages' module cycles are not read yet."

The score, the thresholds and *Not measured when* are unchanged.

## Effect on published scores

Rust repositories whose modules import each other in a loop score below 10 on R9, in the architecture lens. Rust repositories
with no such loop gain R9 at 10. Not yet measured over the corpus; the decider has the count before deciding.

## Alternatives considered

- **Count the namespace cycles AX3 already reports.** AX3's property is the build graph; a project cycle blocks a build, a module
  cycle does not. Mixing the two makes neither readable.
- **A new dimension for backend module cycles.** The property is R9's, word for word, except the language. A second dimension
  for the same property splits one reading in two.
- **Every language at once** (Python, Go, Java and C# packages or namespaces). Each language's notion of "imports" needs its own
  definition and its own evidence; Rust is the one where the gap is measured today.

## Questions for the decider

1. R9's score is an absolute count (1.5 a cycle, 0.1 a file in a cycle). One cycle of 300 Rust files scores 0. Keep the score as
   it is for Rust, or decide a size-relative score for every language in R9 by a later proposal?

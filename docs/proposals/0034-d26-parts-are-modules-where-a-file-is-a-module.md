# Proposal 0034: In a language where a file is a module, D26's parts are modules

- **Number:** 0034
- **Filed:** 2026-12-22
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that produces CAI evidence, and commercial products built on it, and owns
  code measured by CAI. The problem was found by comparing that engine's readings with another measurement service's published
  ratings of the same public repositories. He is also the acting maintainer, i.e. the decider
  ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** yes.
- **Status:** Accepted by [decision 0034](../decisions/0034-d26-parts-are-modules-where-a-file-is-a-module.md)

## Problem

D26 judges whether one large project is one coherent unit, from the share of its types that sit in parts reaching the rest only
through a shared core. Its page fixes the parts: in C# and Visual Basic .NET by namespace, and "In other languages, it is the
deepest directory that holds at least 90 % of the types … a part is the first … directory below the root."

In Rust a module is a file: `src/render.rs` is the module `render` as much as `src/render/mod.rs` is. Crates commonly keep
most modules as files directly in `src/`. Read by directory, all of those files are one part, the root, and the separable share
is 0, whatever the size. On 21 December 2026 one public Rust crate of 130,000 production lines held 563 of its 588 types in flat
files in `src/`; D26 read it as a single part and scored 10 ("A flagged project with no separable part scores 10, whatever its
size"). The directory rule does not see the structure the language itself declares.

## Change

In D26.md, *Parts of one project (separable share)*, replace the *Root* and *Part* rules for "other languages" with:

> - **Root:** in C# and Visual Basic .NET, the longest dotted namespace prefix that holds at least 90 % of the types, in it or
>   below it. In a language whose module system makes each source file a module (Rust), the deepest module path that holds at
>   least 90 % of the types. In other languages, the deepest directory that holds at least 90 % of the types. Each type is
>   counted once, where it is declared.
> - **Part:** the first namespace segment, module or directory below the root, as above.

## Effect on published scores

Rust projects flagged by size, whose modules are files below one directory, are measured on their modules. Not yet measured over
the corpus; the decider should have the count before deciding.

## Alternatives considered

- **Every language by module path.** Python also makes a file a module, but its packages are directories and the directory rule
  reads them; extending it there is a separate question (below).
- **Keep directories.** Leaves the largest Rust crates scored 10 with nothing measured.

## Questions for the decider

1. Rust only, or every language where a file is a module (Rust, Python, others)?

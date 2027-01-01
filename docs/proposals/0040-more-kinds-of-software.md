# Proposal 0040: More kinds of software have a word

- **Number:** 0040
- **Filed:** 2027-01-01
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that produces CAI evidence, and commercial products built on it. That engine
  already gives all of these values and could state them as soon as they are listed; another engine would have to build them first. The
  proposer also publishes a yearly report from the CAI's public results that groups by the tags, and owns code measured by CAI. He is
  also the acting maintainer, i.e. the decider ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** no. A tag never scores ([subject-tags.md](../spec/subject-tags.md) §1).
- **Status:** Accepted by [decision 0040](../decisions/0040-more-kinds-of-software.md)

## Problem

The corpus sheet compares codebases by kind of software, and the lists it draws from are short. On 1 January 2027 it showed three
frameworks, one platform and three ways of organising code. A codebase built on Next.js, Django or Ruby on Rails has no word to carry
it. A platform is defined as one vendor's, so an application that runs in a browser, on a server or on a desktop has none at all. And
a reader cannot see how many of the codebases a panel says nothing about.

## Change

1. **Nineteen frameworks join** [subject-tags.md](../spec/subject-tags.md) §3: Angular, Axum, chi, Django, Express, Flask, Gin, Gorilla
   mux, gRPC, Hono, Jetpack Compose, Laravel, NestJS, Next.js, Ruby on Rails, React Native, Streamlit, Tauri and Vue. Each is defined as
   the others are: the production code is built on it, as its build files and code show.
2. **A platform is where the application runs, whoever owns it.** `web`, `server` and `desktop` join Android and iOS, each with a
   definition of its own. Android and iOS now say in words what was left open: a library made for their applications carries them too.
3. **Two ways of organising code join:** `layered` and `event-driven`.
4. **The corpus sheet ends each panel with a row "None stated"** ([corpus-sheet.md](../spec/corpus-sheet.md) §5): the codebases of the
   population that no value of that facet is stated for. It is not a value, and it does not say they have none.
5. **The package becomes MINOR 1.6**, [cai-delivery-package.md](../spec/cai-delivery-package.md) §8. Every 1.5 package stays valid. A
   package that states one of the new values is one a 1.5 reader's schema refuses, and the version in its signed payload says why.

The rules for stating a value (§2) do not change.

## Evidence that the words can be used

The proposer's engine was checked as §2 asks, on 1 January 2027: random draws from the codebases it gave each value, outside those used to
build or tune it, each read by three language-model judges working apart who did not see its answer. The rules were written down before
each draw.

| Values | Right, of those judged |
|---|---|
| Axum, Django, Flask, Gin, Hono, NestJS, Next.js, Rails, React Native, Tauri, Vue | 12 of 12 each |
| Angular, chi, Express, Gorilla mux, Laravel, Streamlit | 11 of 12 each |
| gRPC, Jetpack Compose | 10 of 12 each |
| Android, iOS | 12 of 12 each |
| `web`, `desktop` | 10 of 12 each |
| `server`, `event-driven` | 9 of 12 each, which is the bar |
| `layered` | 16 of 20 |

Two things went wrong first. `server` failed its first check (8 of 12): the engine's rule was changed, and the numbers above for `web`,
`server`, `desktop`, `layered` and `event-driven` are from a new draw with the new rule. Android and iOS failed (6 and 7 of 12) under a
first wording by which a library has no platform; the wording here was then checked on a new draw.

## Effect on published scores

None. The scorer reads `evidence`; the tags are in `subject`. Every package already signed keeps verifying byte for byte.

## Alternatives considered

- **One proposal per value.** Twenty-four proposals with the same argument, and as many package versions.
- **Any framework name a producer likes.** Then a word would mean what its producer meant by it, and two producers could not be compared.
- **Windows, macOS and Linux instead of `desktop`.** Most desktop code is built for all three, and the code often does not say which.
- **A value "other".** A producer that knows a framework the list lacks would say less by "other" than by nothing; the row "None stated"
  shows the reader how much is unsaid.

## Questions for the decider

1. Does a value that passes exactly at the bar (`server`, `event-driven`) go in? The proposer thinks so: the bar is §2's, and each
   delivery carries the precision and the number beside the value, so a reader sees it.

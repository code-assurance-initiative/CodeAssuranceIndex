# Proposal 0028: Flutter is a framework value

- **Number:** 0028
- **Filed:** 2026-12-19
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that produces CAI evidence, and commercial products built on it. That engine
  already gives this value and could state it as soon as it is listed; another engine would have to build it first. The proposer also
  publishes a yearly report from the CAI's public results that groups by the tags, and owns code measured by CAI. He is also the acting
  maintainer, i.e. the decider ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** no. A tag never scores ([subject-tags.md](../spec/subject-tags.md) §1).
- **Status:** Accepted by [decision 0028](../decisions/0028-flutter-is-a-framework-value.md)

## Problem

The frameworks a delivery may state ([subject-tags.md](../spec/subject-tags.md) §3) are four: ASP.NET Core, FastAPI, React and Spring
Boot. A codebase whose user interface is built with Flutter, the toolkit for Dart that builds one application for phones, the web and the
desktop, has no word to carry it. A producer that knows it cannot say so, because the schema refuses a value the standard does not define.
A reader comparing phone apps can see that two of them run on Android, but not that both are built the same way.

## Change

1. **`flutter` joins the frameworks** in [subject-tags.md](../spec/subject-tags.md) §3, defined as every framework value is: the
   production code is built on Flutter, as its build files and code show. A codebase that only mentions Flutter, or holds it in an example
   or a test, is not built on it.
2. **`schemas/cai-delivery-1.0.schema.json` admits it**, and the survey page names it "Flutter".
3. **The package becomes MINOR 1.5**, [cai-delivery-package.md](../spec/cai-delivery-package.md) §8. Every 1.4 package stays valid under
   1.5. A package that states `flutter` is one a 1.4 reader's schema refuses, and the version in its signed payload tells that reader why.

The rules for stating a value (§2) do not change: a producer states `flutter` only once it has checked it on a random draw of codebases it
gave the value, against at least three independent judges, with at least 10 codebases and a precision of at least 0.75.

## Effect on published scores

None. The scorer reads `evidence`; the tags are in `subject`. Every package already signed keeps verifying byte for byte.

## Alternatives considered

- **Flutter as a platform.** A platform in §3 is where the application runs, when that is one vendor's. Flutter is what the code is built
  on, and it runs on several platforms, which `android` and `ios` already name.
- **Dart as the value.** The language is already in `subject.languages`, and much Dart code is not built on Flutter.
- **No new MINOR.** §8 bumps MINOR for an additive change, and a value the older schema refuses is one a reader must be able to place.

## Questions for the decider

1. Does adding a value to a closed list take a MINOR of its own? The proposer thinks so (Change 3).

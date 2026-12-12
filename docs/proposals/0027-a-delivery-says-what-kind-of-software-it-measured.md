# Proposal 0027: A delivery says what kind of software it measured

- **Number:** 0027
- **Filed:** 2026-12-12
- **Proposer:** Jimmy Borch, for the CAI team.
- **Declared interests:** the proposer maintains an engine that produces CAI evidence, and commercial products built on it. That engine
  already works out the tags proposed here, so it could state them at once; another engine would have to build them first. The proposer
  also publishes a yearly report from the CAI's public results and wants to use the tags in it, and owns code measured by CAI. He is also
  the acting maintainer, i.e. the decider ([decision 0011](../decisions/0011-interim-pragmatic-governance.md)).
- **Moves scores:** no. Nothing the scorer reads changes, and the change below forbids a tag to enter a score.
- **Status:** Accepted by [decision 0027](../decisions/0027-a-delivery-says-what-kind-of-software-it-measured.md)

## Problem

A published result says how good a codebase is, how large it is and which languages it is written in. It does not say what kind of
software it is. On 12 December 2026 the registry held the results of 18,458 codebases, and none of them answers any of these:

1. **Is this score fair to compare with that one?** A phone app, a web framework and a hospital system are measured on one scale, as they
   should be. A reader who wants to compare like with like has only language and size to go by.
2. **How do codebases built one way compare with codebases built another?** The architecture lens scores how well the structure holds
   together, whatever the structure is. No page can say how it comes out for codebases built in vertical slices, or around a core.
3. **Is this software meant for use at all?** Course work, demos and starter templates are in the corpus beside products. A figure over
   all of them mixes the two, and nothing published lets a reader separate them.

Each producer, and each person who uses the open results, can answer these alone, with its own words for the same things. Then two
answers cannot be compared, which is the problem a standard exists to solve.

## Change

1. **The delivery package gains `subject.tags`** (MINOR 1.4, optional, under the signature like the rest of the payload): architecture,
   frameworks, platforms and industry. [cai-delivery-package.md](../spec/cai-delivery-package.md) §3.1 names it and
   `schemas/cai-delivery-1.0.schema.json` gates it.
2. **The standard owns the words.** A new page, [subject-tags.md](../spec/subject-tags.md), defines every value by the property it names.
   The schema refuses a value that is not on it. A new value is added by pull request: it moves no score.
3. **A producer states only what it has checked.** Page §2: on codebases it did not tune on, drawn at random from those it gave the
   value, against at least three independent judges, with at least 10 codebases and a precision of at least 0.75. Each tag carries its precision and the number behind it.
4. **A tag never scores**, and a value that is not stated says nothing. Page §1.
5. **The survey page shows the tags** in the standard's words, under who stated them. A codebase with none shows nothing.

Everything takes effect when the decision is merged. No producer has to state a tag.

## Effect on published scores

None. The scorer reads `evidence`; the tags are in `subject`. Every package already signed keeps verifying byte for byte: an absent field
never enters the signed form, and a test holds that.

## Alternatives considered

- **A field in the evidence bundle**, where descriptive figures such as `busFactor` travel. It needs no schema change, because the bundle
  admits unknown fields. But the bundle is what the score folds from, and every producer would choose its own words. What a codebase *is*
  belongs beside its languages.
- **Only values with a precision of 0.90 or more.** It would leave out a value that is right four times in five, and hide
  that it is. With the precision on the tag, a reader who needs 0.90 can choose those. The floor of 0.75 keeps out a value that is
  wrong more than one time in four.
- **No floor, only the number.** The standard chose that for what an engine *finds* (decision 0024), where the measure is the standard's
  own. Here it is the producer's, about a word that readers will group by without reading the number beside it.
- **Runtime as a tag** (JVM, .NET, Go). It says almost nothing the language does not.
- **A tag for code without a recognisable structure.** That is a judgement of quality, which the score already makes.
- **The owner of the code states the tags.** Better where it happens, and a producer may ask. But the owners of open code have not been
  asked, and most will never answer.

## Questions for the decider

1. Is 0.75 over 10 codebases the right floor? The proposer thinks so for a first version, because the number travels with the tag. The
   proposer's own engine meets it today for three frameworks, one platform and six industries. Its architecture values are checked only on
   a collection put together to contain them, so it may not state them until they are checked on a random draw.
2. May a language model be a judge? The page says yes, as it may be for the standard's own drafts (decision 0024), provided the judges
   work apart and do not see the producer's answer.

#!/usr/bin/env python3
"""Seed a LOCAL CAI registry with published subjects, for the end-to-end render.

★★ THIS EXISTS BECAUSE "THE TESTS ARE GREEN" SAYS NOTHING ABOUT WHAT A READER GETS. The standard's
pages are composed here and rendered by imprint; only a real browser over really-published files
shows whether the node trees the builders emit become pages.

★★ THE DELIVERIES ARE FIXTURES, NOT ARTIFACTS. They carry no real signature — the sweep reads
`package_json` and never verifies it, and the schema/ingest gate is covered by its own test
(`DeliveryCarriesThePageFactsTests`). Writing them straight into the store keeps this harness to the
one question it is for: does what the standard composes RENDER.

★ MINOR 1.1 THROUGHOUT, deliberately: the whole point is to render the pages that only exist when a
delivery carries languages, an origin and a security reading.
"""

import argparse
import json
import os
import random
import sqlite3
import sys
from datetime import datetime, timedelta, timezone

LANGUAGES = [
    ("csharp", ["typescript"]), ("csharp", []), ("go", []), ("go", ["shell"]),
    ("typescript", ["css"]), ("python", []), ("rust", []), ("java", ["kotlin"]),
]
COUNTRIES = ["Denmark", "Denmark", "Denmark", "Germany", "Germany", "United States", None]
ADVISORIES = ["GHSA-aaaa-bbbb-cccc", "CVE-2026-0001", "CVE-2026-0002"]
PACKAGES = ["left-pad", "Acme.Widgets", "google.golang.org/grpc"]

# ★★ ONE OF EACH SEEN TOO FEW TIMES TO GET A PAGE. Both indexes end with a sentence saying how many
#    were HELD BACK — "N are not listed, because each was seen in fewer than 3 codebases... They are
#    absent from the list rather than folded into it" — which is what stops a table of counts reading
#    as a census of the corpus. Nothing had ever rendered it, because nothing here was ever below the
#    floor. These two are carried by a single subject each.
RARE_ADVISORY = "CVE-2026-0099"
RARE_PACKAGE = "Acme.Rarely"
RARE_ORDINAL = 6


# The two subjects whose delivery count is deliberately short of the rest.
ONCE_OWNER = "acme-once"
TWICE_OWNER = "acme-twice"

# ★★ AND ONE SUBJECT AS THE PRODUCER USED TO SEND THEM. Every one of the 6,276 subjects in the live
#    registry holds a MINOR 1.0 delivery: no subject.languages, no subject.origin, no
#    evidence.securityReading. That is the page the standard will publish for almost every codebase
#    the moment publication is granted, and until now nothing had ever drawn one. A harness that only
#    renders the newest shape proves the newest shape.
THIN_OWNER = "acme-thin"


def readings_for(ordinal, requested):
    """How many deliveries this subject gets — one, two, or the full run."""
    if ordinal == 0:
        return 1
    if ordinal == 1:
        return min(2, requested)
    return requested


def thin_payload(subject, cai, band, scanned, ordinal, at):
    """A delivery in the shape the producer sent before MINOR 1.1: no languages, no origin, no
    security reading. Everything the standard derives from those is absent from its page, which is
    the point of rendering one."""
    return {
        "schemaVersion": "1.0",
        "deliveryId": f"cd_local_{ordinal}_{int(at.timestamp())}",
        "issuedAt": scanned,
        "issuer": {"name": "codeassuranceindex.info", "keyId": "local"},
        "producer": {"name": "watchdog.canine.dev", "scanner": "watchdog-surveyor",
                     "scannerVersion": "local"},
        "subject": subject,
        "rubricVersion": "rubric-2026.08.15",
        "measurement": {"measuredLoc": 12000, "productionLoc": 9000,
                        "analyzableProjects": 4, "scannedAt": scanned},
        # ★ THE SAME LENSES AS EVERY OTHER SUBJECT. What MINOR 1.0 lacks is subject.languages,
        #   subject.origin and evidence.securityReading — the verdict is untouched by the version, so
        #   giving this one fewer lenses would render a page the producer never sent and invite a
        #   defect report about the lens note. (It did, for one render, before this comment existed.)
        "verdict": {"cai": cai, "band": band, "aggregate": cai, "coherenceNote": "",
                    "lenses": [{"lens": "codeHealth", "score": cai, "band": band, "weight": 0.5,
                                "contribution": cai / 2, "criticalGated": False,
                                "criticalContributors": [], "itemCount": 3},
                               {"lens": "maturity", "score": max(0.0, cai - 8), "band": band,
                                "weight": 0.5, "contribution": cai / 2, "criticalGated": False,
                                "criticalContributors": [], "itemCount": 2}],
                    "categories": []},
        "evidence": {"rubricVersion": "rubric-2026.08.15", "commit": "3f9a1c2",
                     "analyzableProjects": 4, "productionLoc": 9000, "headlineScore": cai,
                     "dimensions": [{"id": "D1", "category": "code-quality",
                                     "score": round(cai / 10, 2), "confidence": 0.95}]},
    }


def owner_of(ordinal):
    """The named owners the screenshot runner asks for by path — see `payload` for why they exist."""
    named = {0: ONCE_OWNER, 1: TWICE_OWNER, 2: THIN_OWNER}
    return named.get(ordinal, f"acme-{ordinal % 9}")


def band_of(cai):
    for floor, band in ((90, "Exemplary"), (70, "Strong"), (50, "Adequate")):
        if cai >= floor:
            return band
    return "Weak"


def origin_of(country):
    if country is None:
        return {"declared": False, "unresolvedReason": "blank"}
    return {"country": country, "declared": True, "resolvedBy": "countryName"}


def advisories_of(ordinal):
    # ★★ INDEXED BY ordinal // 3, NOT ordinal. `affected` is `ordinal % 3 == 0`, so indexing the
    #    catalogue by `ordinal % 3` handed every affected subject entry [0] and the other two
    #    advisories — and the other two packages — could never appear. The index published one row
    #    and looked right. Two moduli that are the same modulus is a fixture that tests one case
    #    while appearing to test three.
    rare = ordinal == RARE_ORDINAL
    return [{"advisoryId": RARE_ADVISORY if rare else ADVISORIES[(ordinal // 3) % len(ADVISORIES)],
             "package": RARE_PACKAGE if rare else PACKAGES[(ordinal // 3) % len(PACKAGES)],
             "packageVersion": "1.3.0",
             "inherited": ordinal % 2 == 0}]


def security_reading(ordinal, affected):
    return {
        "vulnMeasurable": ordinal % 7 != 0,
        "vulnScanFailed": ordinal % 11 == 0,
        "vulnAffected": affected,
        "vulnHighOrCritical": affected and ordinal % 6 == 0,
        "vulnCritical": affected and ordinal % 12 == 0,
        "findings": 3 if affected else 0,
        "findingsCritical": 1 if affected and ordinal % 12 == 0 else 0,
        "findingsHigh": 1 if affected and ordinal % 6 == 0 else 0,
        "findingsMedium": 1 if affected else 0,
        "findingsLow": 1 if affected else 0,
        "disclosureMeasured": True,
        "disclosurePolicy": ordinal % 4 == 0,
        "disclosureContact": ordinal % 8 == 0,
        "secretsHistoryMeasured": True,
        "secretsHistoryAffected": ordinal % 9 == 0,
        "secretsHistoryFindings": 2 if ordinal % 9 == 0 else 0,
        "secretsCurrentMeasured": True,
        "secretsCurrentAffected": ordinal % 17 == 0,
        "supplyChainMeasurable": ordinal % 5 != 0,
        "sbom": ordinal % 6 == 0,
        "provenance": ordinal % 10 == 0,
        "signing": ordinal % 4 == 0,
        "pinnedActions": ordinal % 3 == 0,
        "advisoriesRead": True,
        "advisoryListComplete": ordinal % 13 != 0,
        "advisories": advisories_of(ordinal) if affected else [],
    }


def narration_of(ordinal, repository, language):
    # ★★ NARRATION ON EVERY SHAPE BUT ONE, AND THE ONE IS DELIBERATE. `acme-twice` (ordinal 1) is left
    #    UNNARRATED so the render shows both states side by side: about half of any real corpus is
    #    scanned with no model route, and "absent renders nothing" is a claim only a screenshot can
    #    settle — a heading over a blank gap is what a unit test cannot see and a reader cannot miss.
    #
    # ★ The markdown exercises the converter rather than reading prettily: a heading, wrapped prose, a
    #   bulleted list, an inline link, emphasis, and the REDACTOR'S OWN blockquote notice, which is the
    #   one line the published changelog adds and the one a reader most needs to reach them.
    return None if ordinal == 1 else {
        "systemOverview": (
            f"## What {repository.split('/')[1]} is\n\n"
            f"A {language} service that takes payment intents off a queue, holds them against a\n"
            f"ledger, and settles them in batches. It has been **in production since 2023** and its\n"
            "public surface is a single HTTP API.\n\n"
            "### How it is put together\n\n"
            "- A queue consumer, which owns retries\n"
            "- A ledger, which owns the money and nothing else\n"
            "- A settlement job, run nightly\n\n"
            "The rubric it was scored under is published at "
            "[codeassuranceindex.info](https://codeassuranceindex.info/rubric/)."),
        "changelog": (
            "# Health changelog\n\n"
            "> **This is the PUBLIC form of this artifact. The details of SECURITY findings are "
            "deliberately withheld.**\n\n"
            "- High: security finding (details withheld)\n"
            "- Duplication fell in the cart (src/Cart.cs)\n"
            "- Test coverage rose to *71%*\n"),
    }


def payload(ordinal, at, rng):
    language, secondary = LANGUAGES[ordinal % len(LANGUAGES)]
    country = COUNTRIES[ordinal % len(COUNTRIES)]
    # ★★ THE FIRST TWO SUBJECTS ARE NAMED, BECAUSE THEY ARE THE STATES NOTHING RENDERED. Every
    #    seeded subject used to get the same three deliveries, so the harness only ever drew a
    #    three-point trend — while the most common portrait in production is a repository measured
    #    ONCE (its first survey) and the next most common is one measured twice. The one-reading
    #    page is where "1 measurements over time" was published for months. Named owners so the
    #    screenshot runner can ask for them by path rather than guess which ordinal is which.
    thin = ordinal == 2
    repository = f"{owner_of(ordinal)}/service-{ordinal}"
    cai = round(35 + rng.random() * 55, 1)
    band = band_of(cai)
    # ★ CORPUS_E2E_CLEAN renders the corpus nobody has drawn: one where NOTHING is affected, so every
    #   share in §2 is a true zero. A zero share is the most valuable thing the sheet can say, and it is
    #   also the easiest to drop by accident — CorpusReading refuses a share only when its DENOMINATOR is
    #   empty, and this is what proves that in a render rather than in a unit test.
    affected = ordinal % 3 == 0 and os.environ.get("CORPUS_E2E_CLEAN") != "1"
    scanned = at.isoformat().replace("+00:00", "Z")

    subject = {"repository": repository, "commit": "3f9a1c2", "host": "github.com"}
    if thin:
        # A 1.0 subject states where the code is and nothing about what it is.
        return thin_payload(subject, cai, band, scanned, ordinal, at)

    subject["languages"] = {"primary": language, "secondary": secondary}
    subject["origin"] = origin_of(country)
    reading = security_reading(ordinal, affected)
    narration = narration_of(ordinal, repository, language)

    # ★ OMITTED, NOT NULL, when there is none: the payload schema declares `narration` as an object and
    #   refuses additional properties, so a null would be a delivery the registry's own gate rejects —
    #   a fixture that cannot be ingested tests the ingest and nothing else.
    body = {
        "schemaVersion": "1.2" if narration else "1.1",
        "deliveryId": f"cd_local_{ordinal}_{int(at.timestamp())}",
        "issuedAt": scanned,
        "issuer": {"name": "codeassuranceindex.info", "keyId": "local"},
        "producer": {"name": "watchdog.canine.dev", "scanner": "watchdog-surveyor",
                     "scannerVersion": "local"},
        "subject": subject,
        "rubricVersion": "rubric-2026.08.15",
        "measurement": {"measuredLoc": 12000, "productionLoc": 9000,
                        "analyzableProjects": 4, "scannedAt": scanned},
        "verdict": {"cai": cai, "band": band, "aggregate": cai, "coherenceNote": "",
                    "lenses": [{"lens": "codeHealth", "score": cai, "band": band, "weight": 0.5,
                                "contribution": cai / 2, "criticalGated": False,
                                "criticalContributors": [], "itemCount": 3},
                               {"lens": "maturity", "score": max(0.0, cai - 8), "band": band,
                                "weight": 0.5, "contribution": cai / 2, "criticalGated": False,
                                "criticalContributors": [], "itemCount": 2}],
                    "categories": []},
        "evidence": {"rubricVersion": "rubric-2026.08.15", "commit": "3f9a1c2",
                     "analyzableProjects": 4, "productionLoc": 9000, "headlineScore": cai,
                     "dimensions": [{"id": "D1", "category": "code-quality",
                                     "score": round(cai / 10, 2), "confidence": 0.95}],
                     "securityReading": reading},
    }

    if narration:
        body["narration"] = narration

    # ★ THE PRODUCER'S PUBLIC REPORT (decision 0003, MINOR 1.3), on every subject but every fifth, so the
    #   portrait renders with the report card AND without it. The thin subject never has one: a 1.0
    #   delivery predates the field. The host is the listed system's own, or the page refuses the link.
    if ordinal % 5 != 4:
        owner, name = repository.split("/", 1)
        body["schemaVersion"] = "1.3"
        body["reports"] = [{
            "url": f"https://watchdog.canine.dev/api/oss/{owner}/{name}/report?run=local-{ordinal}",
            "system": "watchdog",
        }]

    # ★ SUBJECT TAGS (decision 0027, MINOR 1.4) on three subjects in four, so §5 of the sheet renders
    #   with panels that have rows, rows too few to read, values nobody carries, and a population that
    #   is smaller than the corpus — the four states decision 0029 asks it to show.
    #   Every invented subject is a 1.5 package from here, tagged or not: a producer at 1.5 that states no
    #   tag for a codebase is the "not classified" the overview's share is taken against.
    body["schemaVersion"] = "1.5"
    if tags := tags_of(ordinal, language):
        subject["tags"] = tags

    return body


INDUSTRIES = ["developer-tools-infrastructure"] * 6 + ["learning-and-examples"] * 4 + \
    ["media-entertainment-games"] * 3 + ["finance-banking", "healthcare-life-sciences", "public-sector"]
FRAMEWORKS = {"csharp": "aspnetcore", "python": "fastapi", "java": "spring-boot", "typescript": "react"}


def tags_of(ordinal, language):
    if ordinal % 4 == 3:
        return None
    def tag(value):
        return {"value": value, "precision": 0.92, "judged": 12}
    tags = {"industry": tag(INDUSTRIES[ordinal % len(INDUSTRIES)])}
    if language in FRAMEWORKS and ordinal % 3 != 0:
        tags["frameworks"] = [tag(FRAMEWORKS[language])]
    if language == "java" and ordinal % 2 == 0:
        tags["platforms"] = [tag("android")]
    return tags


def import_deliveries(connection, path, now):
    """Load real registry rows and grant each subject publication.

    ★★ THE ONE THING THE HARNESS COULD NOT DO WAS RENDER A REAL SUBJECT. Everything else it draws is
       invented, which proves the composition handles the shapes I thought of. Production's own
       deliveries carry the shapes nobody thought of — an owner whose profile line has no country, a
       language with no display mapping, an advisory list twenty-nine long — and they are public
       artefacts, so a read-only export of them is the truest fixture there is.
    """
    with open(path, encoding="utf-8") as handle:
        rows = json.load(handle)

    for row in rows:
        connection.execute(
            "INSERT OR REPLACE INTO deliveries (delivery_id, owner_org_id, repository, commit_sha, "
            "host, producer, rubric_version, cai, band, issued_at, key_id, canonical_sha256, "
            "signature_value, package_json, published_at) VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)",
            (row["deliveryId"], row["ownerOrgId"], row["repository"], row["commitSha"], row["host"],
             row["producer"], row["rubricVersion"], row["cai"], row["band"], row["issuedAt"],
             row["keyId"], row["canonicalSha256"], row["signatureValue"], row["packageJson"],
             row["publishedAt"]))

    subjects = sorted({(r["ownerOrgId"], r["repository"]) for r in rows})
    for org, repository in subjects:
        connection.execute(
            "INSERT OR REPLACE INTO publications (owner_org_id, repository, status, granted_at, "
            "withdrawn_at) VALUES (?,?,?,?,NULL)",
            (org, repository, "granted", now.isoformat().replace("+00:00", "Z")))

    connection.commit()
    print(f"imported {len(rows)} real deliveries over {len(subjects)} subjects from {path}, "
          f"each granted publication")
    return 0


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--db", required=True)
    parser.add_argument("--subjects", type=int, default=40)
    parser.add_argument("--readings", type=int, default=3,
                        help="deliveries per subject, so a portrait can draw a trend")
    parser.add_argument("--weeks", type=int, default=8,
                        help="backdated corpus readings, so the sheet's series has more than one day")
    parser.add_argument("--import-deliveries", metavar="FILE",
                        help="render REAL production deliveries instead of invented ones: a JSON array of "
                             "registry rows exported read-only from the live store. Subjects are granted "
                             "publication exactly as the invented ones are, so the sweep composes the pages "
                             "production WOULD publish for them")
    args = parser.parse_args()

    rng = random.Random(20260923)
    now = datetime.now(timezone.utc).replace(microsecond=0)

    connection = sqlite3.connect(args.db)
    try:
        tables = {r[0] for r in connection.execute(
            "SELECT name FROM sqlite_master WHERE type='table'")}
        missing = {"deliveries", "publications", "corpus_readings"} - tables
        if missing:
            # ★ FAIL LOUDLY RATHER THAN CREATE. The schema belongs to the registry, and a table
            #   invented here would drift from it silently — then the harness would prove a render
            #   over a store the real one does not have.
            print(f"error: {args.db} has no {', '.join(sorted(missing))} table — boot Cai.Web "
                  f"against it once so the registry creates its own schema, then seed.",
                  file=sys.stderr)
            return 2

        if args.import_deliveries:
            return import_deliveries(connection, args.import_deliveries, now)

        for ordinal in range(args.subjects):
            readings = readings_for(ordinal, args.readings)
            for reading in range(readings):
                at = now - timedelta(days=(readings - reading) * 30)
                p = payload(ordinal, at, rng)
                connection.execute(
                    "INSERT OR REPLACE INTO deliveries (delivery_id, owner_org_id, repository, "
                    "commit_sha, host, producer, rubric_version, cai, band, issued_at, key_id, "
                    "canonical_sha256, signature_value, package_json, published_at) "
                    "VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)",
                    (p["deliveryId"], "org-local", p["subject"]["repository"], "3f9a1c2",
                     "github.com", "watchdog.canine.dev", p["rubricVersion"], p["verdict"]["cai"],
                     p["verdict"]["band"], p["issuedAt"], "local", "sha", "sig",
                     json.dumps({"payload": p, "signature": {"alg": "ed25519", "keyId": "local",
                                                             "canon": "RFC8785-json", "value": "local"}}),
                     p["issuedAt"]))

            connection.execute(
                "INSERT OR REPLACE INTO publications (owner_org_id, repository, status, granted_at, "
                "withdrawn_at) VALUES (?,?,?,?,NULL)",
                ("org-local", payload(ordinal, now, rng)["subject"]["repository"], "granted",
                 now.isoformat().replace("+00:00", "Z")))

        # ★★ BACKDATED CORPUS READINGS, BECAUSE §5 CANNOT BE RENDERED WITHOUT THEM. The series takes
        #    the latest reading of each DAY — so a re-run cannot put two marks on one date — which
        #    means every sweep a harness performs in one sitting collapses to a single point, and a
        #    trend over one point is correctly refused. Without these the newest code on the sheet
        #    would go unrendered while the run reported success, which is exactly the shape of gap
        #    this whole harness exists to close.
        #
        # ★ They are DATED READINGS, not a decoration: each is a real row of the append-only record
        #   the line is drawn through, and the medians drift so the chart has a shape to show.
        for week in range(args.weeks, 0, -1):
            at = (now - timedelta(days=7 * week)).isoformat().replace("+00:00", "Z")
            median = round(52 + (args.weeks - week) * 1.1, 1)
            codebases = max(1, args.subjects - week * 2)
            connection.execute(
                "INSERT OR REPLACE INTO corpus_readings (taken_at, codebases, median_cai, reading_json) "
                "VALUES (?,?,?,?)",
                (at, codebases, median, json.dumps({"codebases": codebases})))

        connection.commit()
        print(f"seeded {args.subjects} published subjects × up to {args.readings} readings "
              f"(one measured once, one twice), "
              f"and {args.weeks} backdated corpus readings, into {args.db}")
        return 0
    finally:
        connection.close()


if __name__ == "__main__":
    sys.exit(main())

using System.Text.Json.Serialization;
using Cai.Scoring;

namespace Cai.Delivery;

/// <summary>
/// The signed content of a CAI-delivery package — the point-in-time, self-contained record that codeassuranceindex.info attests.
/// Everything under <see cref="DeliveryPackage.Payload"/> is covered by the Ed25519 signature; editing any field breaks
/// verification. It carries the CAI verdict cai RECOMPUTED (never one it was handed), the evidence that verdict folds
/// from (so a consumer can reproduce it), and the provenance that says who measured what, when, under which ruleset.
///
/// The signature attests: "codeassuranceindex.info folded THIS evidence under rubric <c>rubricVersion</c> to CAI
/// <c>Verdict.Cai</c> for <c>Subject</c>, as submitted by <c>Producer</c>, at <c>IssuedAt</c>." It does NOT attest that
/// the evidence is a truthful measurement of the real repository — that is the producer's claim (closed-loop: the
/// producer is a registered producer; 3rd-party producer conformance is deferred).
/// </summary>
public sealed record DeliveryPayload
{
    /// <summary>The package format version — <c>MAJOR.MINOR</c> (see <see cref="DeliverySchema"/>). A verifier MUST
    /// reject a MAJOR it does not implement; a newer MINOR is forward-compatible (unknown fields are ignored). Covered by
    /// the signature, so the version cannot be downgraded on the wire. Distinct from <see cref="RubricVersion"/>: this
    /// versions the WIRE SHAPE, the rubric versions the MATH.</summary>
    [JsonPropertyName("schemaVersion")] public string SchemaVersion { get; init; } = DeliverySchema.Current;

    /// <summary>cai's stable identifier for this delivery (assigned at push time), e.g. <c>cd_2f8a…</c>. Lets a grant,
    /// an access request or a report reference the exact artifact.</summary>
    [JsonPropertyName("deliveryId")] public string DeliveryId { get; init; } = "";

    /// <summary>When cai signed this delivery — RFC 3339 / ISO 8601 UTC (e.g. <c>2026-07-01T10:32:04Z</c>). Provenance;
    /// not part of the score.</summary>
    [JsonPropertyName("issuedAt")] public string IssuedAt { get; init; } = "";

    /// <summary>Who signed — cai — and with which key. The <see cref="DeliveryIssuer.KeyId"/> selects the public key a
    /// verifier resolves (offline, from a pinned key set, or from cai's published key set).</summary>
    [JsonPropertyName("issuer")] public DeliveryIssuer Issuer { get; init; } = new();

    /// <summary>Who MEASURED the code (produced the evidence). Stamped by cai from the authenticated producer identity at
    /// push time, so a sharer cannot forge a false producer.</summary>
    [JsonPropertyName("producer")] public DeliveryProducer Producer { get; init; } = new();

    /// <summary>What was measured — repository identity + the commit. Git-independent provenance carried IN the artifact,
    /// so the package stands alone once shared (no repo access required to read or verify it).</summary>
    [JsonPropertyName("subject")] public DeliverySubject Subject { get; init; } = new();

    /// <summary>The frozen rubric version the verdict was computed under (e.g. <c>rubric-2026.08.15</c>). Same evidence +
    /// same rubric ⇒ the same number — the reproducibility anchor (ADR-0002 / ADR-0004).</summary>
    [JsonPropertyName("rubricVersion")] public string RubricVersion { get; init; } = "";

    /// <summary>
    /// The content digest of the rubric catalog this verdict was folded under, as <c>sha256:&lt;base64url&gt;</c>
    /// (see <see cref="RubricDigest"/>). Null on packages minted before the field existed, and omitted from the
    /// canonical bytes when null — so older signatures keep verifying unchanged.
    ///
    /// <para>This is what turns <see cref="RubricVersion"/> from a NAME into a BINDING. The version string alone says
    /// which ruleset was claimed; the digest says what that ruleset actually contained, and the signature covers it.
    /// Because an issued package cannot be recalled, every delivered report becomes an independent witness to the
    /// rubric's content at scoring time: if a published rubric is later edited under its own name, any holder of an
    /// older report can prove it by re-digesting the current catalog and comparing. The publisher cannot rewrite
    /// evidence already in someone else's hands.</para>
    /// </summary>
    [JsonPropertyName("rubricContentHash")] public string? RubricContentHash { get; init; }

    /// <summary>The quality bar the repo was judged against (shifts band cutlines only, never the score). Absent ⇒
    /// production baseline. Mirrors <see cref="EvidenceBundle.QualityBar"/>.</summary>
    [JsonPropertyName("qualityBar")] public string? QualityBar { get; init; }

    /// <summary>Measurement provenance metrics (scanned LoC, project counts, scan time) — context for a reader, not
    /// inputs to the fold beyond what <see cref="Evidence"/> already carries.</summary>
    [JsonPropertyName("measurement")] public DeliveryMeasurement Measurement { get; init; } = new();

    /// <summary>
    /// The prose a survey is made of — what this system is, and how it got to this score. ADDED AT MINOR 1.2.
    /// Null when the run was not narrated.
    /// </summary>
    /// <remarks>
    /// <para>★★ THE PRODUCER WROTE IT AND HAD NOWHERE TO SEND IT. Every run bundle holds a changelog, and about
    /// half hold a system overview written from the codebase's whole history; the producer's own public survey
    /// showed both, and the standard's survey page showed neither, because 1.1 has no field for prose. Nothing
    /// was dropping it — it was never picked up.</para>
    ///
    /// <para>★★ IN THE ENVELOPE, NOT BESIDE IT. A page composed from a URL the producer serves would be the
    /// standard repeating something it cannot check, which is the one thing moving composition here was meant to
    /// end. Prose inside the package is covered by the same signature as the score, so a reader can verify it came
    /// from the measurement it claims to describe.</para>
    ///
    /// <para>★ NULL, NEVER EMPTY. Narration needs the model route and about half the corpus was scanned without
    /// it. "No prose" is a fact about the scan; empty prose reads as a fact about the codebase.</para>
    /// </remarks>
    [JsonPropertyName("narration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DeliveryNarration? Narration { get; init; }

    /// <summary>
    /// Where the producer's public reports about this measurement can be read. ADDED AT MINOR 1.3
    /// (decision 0003). Null when the producer offers none.
    /// </summary>
    /// <remarks>
    /// <para>★★ A LIST, BECAUSE ONE MEASUREMENT CAN HAVE SEVERAL WRITE-UPS. One engine measures, and several
    /// systems built on it may each publish a report about the same scan. Each report names the listed system
    /// that wrote it, so a page can say whose report a reader is opening.</para>
    ///
    /// <para>★ A LINK, NOT THE FINDINGS. The report is the producer's judgement and the producer answers for it
    /// (ADR-0003); the standard only carries where to read it, signed with the measurement it is about.</para>
    ///
    /// <para>★ NULL, NEVER EMPTY. Not publishing a report is a legitimate choice, and an empty list would be a
    /// field that says nothing.</para>
    /// </remarks>
    [JsonPropertyName("reports")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<DeliveryReport>? Reports { get; init; }

    /// <summary>The CAI verdict cai recomputed from <see cref="Evidence"/> — the headline, band and per-lens/per-category
    /// roll-up. This is what a reader consumes; <see cref="Evidence"/> is what lets them reproduce it.</summary>
    [JsonPropertyName("verdict")] public DeliveryVerdict Verdict { get; init; } = new();

    /// <summary>The embedded evidence bundle — the open record the verdict folds from (ADR-0002). Its presence is what
    /// makes the package self-verifying: a consumer can re-fold it with <see cref="CaiScorer.Score(EvidenceBundle, RubricCatalog)"/>
    /// under the catalog <see cref="RubricVersion"/> names — which <see cref="RubricContentHash"/> lets them prove is the
    /// document it was computed from — and confirm the headline
    /// matches <see cref="DeliveryVerdict.Cai"/>, independent of the signature.</summary>
    [JsonPropertyName("evidence")] public EvidenceBundle Evidence { get; init; } = new();
}

/// <summary>Who signed a delivery (cai) and with which key.</summary>
public sealed record DeliveryIssuer
{
    /// <summary>The issuer identity — always cai for a valid delivery.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = "codeassuranceindex.info";

    /// <summary>The signing key id — selects the public key a verifier uses. Retained forever once used, so old
    /// deliveries verify after key rotation (frozen-key policy, analogous to frozen rubrics).</summary>
    [JsonPropertyName("keyId")] public string KeyId { get; init; } = "";
}

/// <summary>Who measured the code (produced the evidence). Stamped by cai from the authenticated producer.</summary>
public sealed record DeliveryProducer
{
    /// <summary>The producer's account/identity, e.g. <c>producer.example</c>.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = "";

    /// <summary>The scanner/analyzer that produced the evidence, e.g. <c>example-analyzer</c>.</summary>
    [JsonPropertyName("scanner")] public string? Scanner { get; init; }

    /// <summary>The scanner version — part of provenance so a reader knows which analyzer build measured the code.</summary>
    [JsonPropertyName("scannerVersion")] public string? ScannerVersion { get; init; }
}

/// <summary>The repository the delivery is about — carried in the artifact so it is git-independent and portable.</summary>
public sealed record DeliverySubject
{
    /// <summary>The repository identity as the producer names it, e.g. <c>acme/checkout-api</c>.</summary>
    [JsonPropertyName("repository")] public string Repository { get; init; } = "";

    /// <summary>The commit the evidence was measured at (mirrors <see cref="EvidenceBundle.Commit"/>).</summary>
    [JsonPropertyName("commit")] public string? Commit { get; init; }

    /// <summary>Optional host/forge (e.g. <c>github.com</c>) — provenance only.</summary>
    [JsonPropertyName("host")] public string? Host { get; init; }

    /// <summary>What the subject is written in. Null when the producer does not say.</summary>
    /// <remarks>
    /// ★★ ADDED AT MINOR 1.1 BECAUSE THE STANDARD'S OWN PAGES NEED IT AND NOTHING CARRIED IT. The
    /// language field guides group every measured subject by exactly this, and a 1.0 delivery says only
    /// what a subject scored, never what it is. Additive, so a 1.0 package keeps verifying byte for byte
    /// and simply groups under no language — which is the honest reading of a producer that did not say.
    /// <para>★ It is the SUBJECT's, not the evidence's: what a codebase is written in is a fact about the
    /// codebase, and it does not change because a different rubric was folded over it.</para>
    /// </remarks>
    [JsonPropertyName("languages")] public SubjectLanguages? Languages { get; init; }

    /// <summary>Where the codebase's owner says they are. Null when the producer does not say.</summary>
    /// <remarks>
    /// ★★ ADDED AT MINOR 1.1 FOR THE STANDARD'S COUNTRY CUT, WHICH CANNOT BE PUBLISHED WITHOUT ITS
    /// DENOMINATORS. The only origin signal that exists anywhere is the owning forge account's free-text
    /// profile line, and about half of owners leave it blank — so a country share taken over the accounts
    /// that happen to fill in a profile field measures who fills in a profile field, not where software is
    /// written. <see cref="SubjectOrigin.Declared"/> travels beside <see cref="SubjectOrigin.Country"/> for
    /// exactly that reason, and the standard counts owners considered, declared and resolved from them.
    /// <para>★ It is the PRODUCER's reading of a free-text line, not a fact the standard can check, which is
    /// why <see cref="SubjectOrigin.ResolvedBy"/> rides with it: a country named outright is a far better
    /// claim than a city name spotted inside a sentence, and a page that cannot separate them cannot be
    /// argued with.</para>
    /// </remarks>
    [JsonPropertyName("origin")] public SubjectOrigin? Origin { get; init; }

    /// <summary>What kind of software the subject is, as the producer states it (docs/spec/subject-tags.md). ADDED AT MINOR 1.4.
    /// Descriptive: never folded into the CAI. Omitted when null, so a package without tags signs as it did before.</summary>
    [JsonPropertyName("tags")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SubjectTags? Tags { get; init; }
}

/// <summary>The kinds of software a subject is. Each list is absent, never empty, and a value that is not listed says nothing: it does
/// not say the subject lacks the property. The values are the standard's own (docs/spec/subject-tags.md §3), gated by the schema.</summary>
public sealed record SubjectTags
{
    /// <summary>How the production code is organised, e.g. <c>vertical-slices</c>.</summary>
    [JsonPropertyName("architecture")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<SubjectTag>? Architecture { get; init; }

    /// <summary>The frameworks the production code is built on, e.g. <c>spring-boot</c>.</summary>
    [JsonPropertyName("frameworks")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<SubjectTag>? Frameworks { get; init; }

    /// <summary>The vendor platforms the application runs on, e.g. <c>android</c>.</summary>
    [JsonPropertyName("platforms")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<SubjectTag>? Platforms { get; init; }

    /// <summary>Whom the software serves, e.g. <c>healthcare-life-sciences</c>. At most one.</summary>
    [JsonPropertyName("industry")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SubjectTag? Industry { get; init; }
}

/// <summary>One value, and how often the producer was right about it when it was checked (docs/spec/subject-tags.md §2).</summary>
public sealed record SubjectTag
{
    /// <summary>A value the standard defines.</summary>
    [JsonPropertyName("value")] public string Value { get; init; } = "";

    /// <summary>Of the codebases the producer gave this value in its check, the share where the judges agreed.</summary>
    [JsonPropertyName("precision")] public double Precision { get; init; }

    /// <summary>How many codebases that share is taken over.</summary>
    [JsonPropertyName("judged")] public int Judged { get; init; }
}

/// <summary>Where a subject's owner says they are, and how well that answer is known.</summary>
/// <remarks>
/// ★★ AN UNRESOLVED ORIGIN IS AN ANSWER WITH A REASON, NEVER A MISSING VALUE. "Declared nothing" and
/// "declared something unplaceable" are different facts about a population, and collapsing them into one
/// "unknown" is how an unresolved share stops being reportable. A subject whose owner declared nothing,
/// declared a joke, or declared something the producer could not place carries no
/// <see cref="Country"/> — it is never mapped to a placeholder, which is how an "unknown" bucket becomes a
/// country on a chart.
/// </remarks>
public sealed record SubjectOrigin
{
    /// <summary>The normalised country, or null when the declared location did not resolve to one.</summary>
    [JsonPropertyName("country")] public string? Country { get; init; }

    /// <summary>The owner wrote SOMETHING in the field, placeable or not — the honest answer to "could this
    /// codebase have had a country at all".</summary>
    [JsonPropertyName("declared")] public bool Declared { get; init; }

    /// <summary>
    /// How the country was found: <c>countryName</c>, <c>cityName</c>, <c>usState</c>,
    /// <c>countryNameInText</c>, <c>cityNameInText</c>. Null when nothing resolved.
    /// </summary>
    /// <remarks>
    /// ★ Recorded beside the answer because the methods are not equally strong: a country named outright is
    /// a far better claim than a city name spotted inside a sentence.
    /// </remarks>
    [JsonPropertyName("resolvedBy")] public string? ResolvedBy { get; init; }

    /// <summary>
    /// Why nothing resolved: <c>blank</c>, <c>nonGeographic</c>, <c>unrecognised</c>, <c>ambiguous</c>.
    /// Null when a country did resolve.
    /// </summary>
    /// <remarks>
    /// ★ <c>ambiguous</c> is kept apart from <c>unrecognised</c> because it is a different fact: the
    /// producer knew exactly what was written — a bare "Georgia", a bare "CA" — and refused to flip a coin,
    /// which is a defensible line on a published page, while "never heard of this place" is a gap in the
    /// tables. Merging them would hide which of the two a bigger vocabulary would fix.
    /// </remarks>
    [JsonPropertyName("unresolvedReason")] public string? UnresolvedReason { get; init; }
}

/// <summary>The languages a subject is written in, as the producer names them.</summary>
/// <remarks>
/// ★ PRIMARY AND SECONDARY, not a flat list. A page groups by ONE language and says which others
/// materially share the codebase; a flat list would make the grouping arbitrary, and the first entry
/// would silently become the answer.
/// </remarks>
public sealed record SubjectLanguages
{
    /// <summary>The dominant language, lower-case (e.g. <c>csharp</c>). Null when none dominates.</summary>
    [JsonPropertyName("primary")] public string? Primary { get; init; }

    /// <summary>The languages that materially share the codebase, dominant first.</summary>
    [JsonPropertyName("secondary")] public IReadOnlyList<string> Secondary { get; init; } = [];
}

/// <summary>
/// The written account of one measurement: what the system is, and how it got here.
/// </summary>
/// <remarks>
/// ★ TWO FIELDS, BOTH OPTIONAL, BECAUSE A RUN CAN HAVE EITHER. A changelog needs a previous reading to compare
/// against, so a repository's first survey has none; a system overview needs the model route, which about half
/// the corpus was scanned without. Each is carried when it exists and omitted when it does not.
/// </remarks>
public sealed record DeliveryNarration
{
    /// <summary>How this codebase got to this score since the reading before it — markdown. Null on a first survey.</summary>
    [JsonPropertyName("changelog")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Changelog { get; init; }

    /// <summary>What this system IS, written from the codebase's whole history — markdown. Null when not narrated.</summary>
    [JsonPropertyName("systemOverview")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SystemOverview { get; init; }
}

/// <summary>One public report about a measurement, and the listed system that wrote it.</summary>
/// <remarks>
/// ★ The URL must be https and readable without an account or a payment, describe the same subject and commit as
/// the delivery, and stay readable while the survey that links it is published (decision 0003). The system is an
/// id from the standard's producer listing; a page shows a report only when the listing lets this producer name
/// that system and the URL's host belongs to it.
/// </remarks>
public sealed record DeliveryReport
{
    /// <summary>Where the report is read: an absolute <c>https</c> URL about this delivery's commit.</summary>
    [JsonPropertyName("url")] public string Url { get; init; } = "";

    /// <summary>The listed system that wrote it, e.g. <c>example-system</c>.</summary>
    [JsonPropertyName("system")] public string System { get; init; } = "";
}

/// <summary>Measurement-scale provenance shown to a reader (never re-folded into the score).</summary>
public sealed record DeliveryMeasurement
{
    /// <summary>Total measured lines of code (the size the package attests, feeding the LoC price bucket downstream).</summary>
    [JsonPropertyName("measuredLoc")] public long? MeasuredLoc { get; init; }

    /// <summary>Hand-written production LoC (mirrors <see cref="EvidenceBundle.ProductionLoc"/>).</summary>
    [JsonPropertyName("productionLoc")] public int ProductionLoc { get; init; }

    /// <summary>Production (non-test, non-tooling) project count (mirrors <see cref="EvidenceBundle.AnalyzableProjects"/>).</summary>
    [JsonPropertyName("analyzableProjects")] public int AnalyzableProjects { get; init; }

    /// <summary>When the code was scanned — RFC 3339 UTC. May precede <see cref="DeliveryPayload.IssuedAt"/> (sign time).</summary>
    [JsonPropertyName("scannedAt")] public string? ScannedAt { get; init; }
}

/// <summary>The recomputed CAI verdict carried in a delivery — the headline the reader trusts, with the per-lens and
/// per-category roll-up. Built from a <see cref="CaiScore"/> by <see cref="DeliveryBuilder"/>; all values are rounded to
/// the delivery's fixed precision so the canonical form is stable across machines.</summary>
public sealed record DeliveryVerdict
{
    /// <summary>The 0–100 headline CAI.</summary>
    [JsonPropertyName("cai")] public double Cai { get; init; }

    /// <summary>The published band label (Exemplary / Strong / Adequate / Weak / Critical).</summary>
    [JsonPropertyName("band")] public string Band { get; init; } = "";

    /// <summary>The legacy equal-weight category aggregate (transparency; not the headline).</summary>
    [JsonPropertyName("aggregate")] public double Aggregate { get; init; }

    /// <summary>The unweighted category mean (null when no category layer was folded).</summary>
    [JsonPropertyName("categoryMean")] public double? CategoryMean { get; init; }

    /// <summary>Non-empty when the headline band was capped so it does not out-promise the weakest category.</summary>
    [JsonPropertyName("coherenceNote")] public string CoherenceNote { get; init; } = "";

    /// <summary>The per-lens roll-up, in canonical lens order.</summary>
    [JsonPropertyName("lenses")] public IReadOnlyList<DeliveryLens> Lenses { get; init; } = [];

    /// <summary>The per-category breakdown.</summary>
    [JsonPropertyName("categories")] public IReadOnlyList<DeliveryCategory> Categories { get; init; } = [];
}

/// <summary>One lens's result in a delivery verdict.</summary>
public sealed record DeliveryLens
{
    /// <summary>The lens key (e.g. <c>codeHealth</c>).</summary>
    [JsonPropertyName("lens")] public string Lens { get; init; } = "";

    /// <summary>The lens's rolled-up 0–100 score.</summary>
    [JsonPropertyName("score")] public double Score { get; init; }

    /// <summary>The lens's published band label.</summary>
    [JsonPropertyName("band")] public string Band { get; init; } = "";

    /// <summary>The lens's worst-first OWA share of the headline.</summary>
    [JsonPropertyName("weight")] public double Weight { get; init; }

    /// <summary>The lens's weight × score contribution to the headline.</summary>
    [JsonPropertyName("contribution")] public double Contribution { get; init; }

    /// <summary>True when a measured, non-advisory contributor below the critical gate capped this lens's band at Fair.</summary>
    [JsonPropertyName("criticalGated")] public bool CriticalGated { get; init; }

    /// <summary>The ids of the contributors that gated the band (so a reader can name WHY), e.g. <c>["C1"]</c>.</summary>
    [JsonPropertyName("criticalContributors")] public IReadOnlyList<string> CriticalContributors { get; init; } = [];

    /// <summary>How many items (categories + meta-dimensions) folded into this lens.</summary>
    [JsonPropertyName("itemCount")] public int ItemCount { get; init; }
}

/// <summary>One category's roll-up in a delivery verdict (score null when nothing deterministic measured it).</summary>
public sealed record DeliveryCategory
{
    /// <summary>The category key (e.g. <c>code-quality</c>).</summary>
    [JsonPropertyName("category")] public string Category { get; init; } = "";

    /// <summary>The lens this category feeds.</summary>
    [JsonPropertyName("lens")] public string Lens { get; init; } = "";

    /// <summary>The category's confidence-weighted 0–100 score, or null when nothing deterministic measured it.</summary>
    [JsonPropertyName("score")] public double? Score { get; init; }

    /// <summary>How many dimensions folded into this category.</summary>
    [JsonPropertyName("dimensionCount")] public int DimensionCount { get; init; }
}

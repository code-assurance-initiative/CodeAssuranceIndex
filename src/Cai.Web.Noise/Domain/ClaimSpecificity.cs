namespace Cai.Web.Noise;

/// <summary>
/// How falsifiable a finding's claim is — the declaration without which two tools' rates are not comparable.
/// </summary>
/// <remarks>
/// <para>★★ A NOISE RATE PENALISES SPECIFICITY UNLESS THIS IS DECLARED. "Line 42 dereferences a value that
/// may be null" can be opened and shown false. "This file is a hotspot with declining code health" cannot —
/// a reader may disagree with it but has no way to falsify it, so it has no clean false-positive state. The
/// more checkable a tool's output, the more of it can be shown wrong, and the worse it looks beside a
/// competitor whose claims are softer. That is backwards, and it is the actual shape of this market:
/// behavioural-analysis vendors publish research on whether their metrics predict outcomes and publish no
/// false-positive rate at all; rule-based scanners document rules exhaustively and publish no measured error
/// rate either. <b>The first vendor to publish a noise rate is compared against silence, and silence reads
/// as clean.</b></para>
///
/// <para>★★ So the rate publishes PER CLASS and never only pooled. A tool that is 95 % pointwise and one
/// that is 80 % statistical do not have comparable pooled rates, and presenting them side by side is a
/// category error the standard refuses to make.</para>
/// </remarks>
internal enum ClaimClass
{
    /// <summary>A claim about a specific location. Fully falsifiable — "line 42 dereferences null".</summary>
    Pointwise,

    /// <summary>A claim about a named artefact's shape. Mostly falsifiable — "this class has 14 dependencies".</summary>
    Structural,

    /// <summary>
    /// A claim about attention or risk. NOT directly falsifiable — "this file is a hotspot".
    /// </summary>
    /// <remarks>
    /// ★ A tool whose output is entirely this gets no noise rate, and the standard says so rather than
    /// scoring it zero. "Not measurable under this method" is an honest cell in a table; a blank that reads
    /// as clean is not.
    /// </remarks>
    Statistical,

    /// <summary>
    /// A recommendation resting on any of the above — scored SEPARATELY from the finding it rests on.
    /// </summary>
    /// <remarks>
    /// ★★ A detection can be right while its recommendation is wrong. That is the <c>valid-not-actionable</c>
    /// verdict, and for behavioural dimensions it is the USUAL failure mode rather than an edge case:
    /// "split that area out of the file" told to a file that is one function. Pooled with the detection it
    /// reads as a false positive; scored separately it reads as thin advice on a true finding, which is a
    /// different defect with a different fix.
    /// </remarks>
    Advisory,
}

/// <summary>One class's judged findings within a run.</summary>
/// <param name="Class">Which class.</param>
/// <param name="Judged">Findings of this class that reached a verdict.</param>
/// <param name="Noise">Of those, how many were noise.</param>
internal sealed record ClaimClassTally(ClaimClass Class, int Judged, int Noise)
{
    /// <summary>Whether this class admits a false alarm at all.</summary>
    public bool Measurable => Class != ClaimClass.Statistical;
}

/// <summary>
/// The comparability rules: what a count may be compared against, and what must be verified first.
/// </summary>
internal static class ClaimSpecificity
{
    /// <summary>Parse a wire value, or null when the vocabulary does not know it.</summary>
    public static ClaimClass? ParseOrNull(string? value) =>
        (value ?? "").Trim().ToLowerInvariant().Replace("-", "").Replace("_", "") switch
        {
            "pointwise" => ClaimClass.Pointwise,
            "structural" => ClaimClass.Structural,
            "statistical" => ClaimClass.Statistical,
            "advisory" => ClaimClass.Advisory,
            _ => null,
        };

    /// <summary>The wire value.</summary>
    public static string Wire(ClaimClass value) => value switch
    {
        ClaimClass.Pointwise => "pointwise",
        ClaimClass.Structural => "structural",
        ClaimClass.Statistical => "statistical",
        _ => "advisory",
    };

    /// <summary>What the class asserts, published so a reader can check the declaration against the output.</summary>
    public static string Describes(ClaimClass value) => value switch
    {
        ClaimClass.Pointwise => "A claim about a specific location. Fully falsifiable.",
        ClaimClass.Structural => "A claim about a named artefact's shape. Mostly falsifiable.",
        ClaimClass.Statistical =>
            "A claim about attention or risk. NOT directly falsifiable, so it has no false-alarm state.",
        _ => "A recommendation resting on a finding. Scored separately from the finding it rests on.",
    };
}

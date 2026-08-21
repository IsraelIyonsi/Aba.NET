namespace Aba;

/// <summary>
/// Why a candidate string is not a valid ABA routing number.
/// </summary>
public enum AbaFailureReason
{
    /// <summary>The input is a valid routing number; no failure applies.</summary>
    None = 0,

    /// <summary>The input, after trimming, is not exactly nine characters long (or is null, empty, or whitespace).</summary>
    WrongLength,

    /// <summary>The input contains a character that is not an ASCII digit.</summary>
    NonDigit,

    /// <summary>The ABA checksum did not resolve to a nonzero multiple of ten.</summary>
    BadChecksum,

    /// <summary>The first two digits (the Federal Reserve routing symbol) fall outside every assigned range.</summary>
    InvalidRoutingSymbol,
}

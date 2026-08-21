namespace Aba;

/// <summary>
/// The outcome of validating a candidate ABA routing number: whether it is valid, and either the
/// Federal Reserve category and district it resolves to, or the reason it was rejected.
/// </summary>
public sealed record AbaValidationResult
{
    private AbaValidationResult(
        bool isValid,
        AbaFailureReason reason,
        AbaRoutingCategory? category,
        int? federalReserveDistrict)
    {
        IsValid = isValid;
        Reason = reason;
        Category = category;
        FederalReserveDistrict = federalReserveDistrict;
    }

    /// <summary>True when the input is a valid ABA routing number.</summary>
    public bool IsValid { get; }

    /// <summary>The reason for rejection, or <see cref="AbaFailureReason.None"/> when <see cref="IsValid"/> is true.</summary>
    public AbaFailureReason Reason { get; }

    /// <summary>
    /// The routing category on success, derived from the routing symbol; null on failure, or when the
    /// routing-symbol check was relaxed and the symbol falls outside every assigned range.
    /// </summary>
    public AbaRoutingCategory? Category { get; }

    /// <summary>
    /// The Federal Reserve district (1 to 12) on success where the category carries one; null on
    /// failure, and null for the government and traveler's-check categories, which have no district.
    /// </summary>
    public int? FederalReserveDistrict { get; }

    /// <summary>Creates a successful result carrying the derived category and district.</summary>
    /// <param name="category">The routing category, or null when the symbol was not classified.</param>
    /// <param name="federalReserveDistrict">The Federal Reserve district, or null when none applies.</param>
    /// <returns>A valid result.</returns>
    internal static AbaValidationResult Success(AbaRoutingCategory? category, int? federalReserveDistrict) =>
        new(isValid: true, AbaFailureReason.None, category, federalReserveDistrict);

    /// <summary>Creates a failed result carrying the reason for rejection.</summary>
    /// <param name="reason">The reason the input was rejected.</param>
    /// <returns>An invalid result.</returns>
    internal static AbaValidationResult Failure(AbaFailureReason reason) =>
        new(isValid: false, reason, category: null, federalReserveDistrict: null);
}

namespace Aba;

/// <summary>
/// Validates US ABA routing and transit numbers fully offline: the nine-digit length, the ABA
/// checksum, and the Federal Reserve routing-symbol range.
/// </summary>
public static class RoutingNumber
{
    private const int RoutingNumberLength = 9;

    private const int OnesWeight = 1;
    private const int ThreesWeight = 3;
    private const int SevensWeight = 7;

    /// <summary>
    /// The ABA checksum weights applied cyclically to the nine digits (positions 1/4/7, 2/5/8, 3/6/9).
    /// </summary>
    private static readonly int[] PositionWeights = { ThreesWeight, SevensWeight, OnesWeight };

    private const int ChecksumModulus = 10;

    private const int DecimalBase = 10;

    private const int RoutingSymbolLength = 2;

    private static readonly RoutingSymbolRange[] RoutingSymbolRanges =
    {
        new(Low: 0, High: 0, AbaRoutingCategory.Government, DistrictOffset: null),
        new(Low: 1, High: 12, AbaRoutingCategory.FederalReserve, DistrictOffset: 0),
        new(Low: 21, High: 32, AbaRoutingCategory.Thrift, DistrictOffset: 20),
        new(Low: 61, High: 72, AbaRoutingCategory.Electronic, DistrictOffset: 60),
        new(Low: 80, High: 80, AbaRoutingCategory.TravelersCheck, DistrictOffset: null),
    };

    /// <summary>
    /// Returns whether the input is a valid ABA routing number.
    /// </summary>
    /// <param name="routingNumber">The candidate routing number; leading and trailing whitespace is trimmed.</param>
    /// <param name="strict">
    /// When true (the default), the Federal Reserve routing symbol must fall in an assigned range.
    /// When false, only the length and checksum are enforced.
    /// </param>
    /// <returns>True when the input is a valid routing number.</returns>
    public static bool IsValid(string? routingNumber, bool strict = true) =>
        Validate(routingNumber, strict).IsValid;

    /// <summary>
    /// Validates the input and reports either the derived Federal Reserve category and district, or a typed reason for rejection.
    /// </summary>
    /// <param name="routingNumber">The candidate routing number; leading and trailing whitespace is trimmed.</param>
    /// <param name="strict">
    /// When true (the default), the Federal Reserve routing symbol must fall in an assigned range.
    /// When false, only the length and checksum are enforced and an unclassified symbol yields a null category.
    /// </param>
    /// <returns>A result describing validity and, on success, the routing category and district.</returns>
    public static AbaValidationResult Validate(string? routingNumber, bool strict = true)
    {
        var span = routingNumber.AsSpan().Trim();

        if (span.Length != RoutingNumberLength)
        {
            return AbaValidationResult.Failure(AbaFailureReason.WrongLength);
        }

        var weightedSum = 0;
        var routingSymbol = 0;
        for (var i = 0; i < RoutingNumberLength; i++)
        {
            var c = span[i];
            if (!IsAsciiDigit(c))
            {
                return AbaValidationResult.Failure(AbaFailureReason.NonDigit);
            }

            var digit = c - '0';
            weightedSum += PositionWeights[i % PositionWeights.Length] * digit;

            if (i < RoutingSymbolLength)
            {
                routingSymbol = (routingSymbol * DecimalBase) + digit;
            }
        }

        var category = Classify(routingSymbol, out var district);
        if (strict && category is null)
        {
            return AbaValidationResult.Failure(AbaFailureReason.InvalidRoutingSymbol);
        }

        if (weightedSum == 0 || weightedSum % ChecksumModulus != 0)
        {
            return AbaValidationResult.Failure(AbaFailureReason.BadChecksum);
        }

        return AbaValidationResult.Success(category, district);
    }

    private static bool IsAsciiDigit(char c) => c is >= '0' and <= '9';

    private static AbaRoutingCategory? Classify(int routingSymbol, out int? district)
    {
        foreach (var range in RoutingSymbolRanges)
        {
            if (routingSymbol >= range.Low && routingSymbol <= range.High)
            {
                district = range.DistrictOffset is { } offset ? routingSymbol - offset : null;
                return range.Category;
            }
        }

        district = null;
        return null;
    }

    private readonly record struct RoutingSymbolRange(
        int Low,
        int High,
        AbaRoutingCategory Category,
        int? DistrictOffset);
}

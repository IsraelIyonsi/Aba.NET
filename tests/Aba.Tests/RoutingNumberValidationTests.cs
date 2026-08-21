using Aba;

namespace AbaTests;

public sealed class RoutingNumberValidationTests
{
    public static TheoryData<string, AbaRoutingCategory, int?> ValidRoutingNumbers => new()
    {
        // Real, in-use ABA routing numbers act as the objective oracle.
        { "021000021", AbaRoutingCategory.FederalReserve, 2 },  // JPMorgan Chase, NY
        { "011401533", AbaRoutingCategory.FederalReserve, 1 },  // Evans Bank, NY
        { "121000248", AbaRoutingCategory.FederalReserve, 12 }, // Wells Fargo
        { "026009593", AbaRoutingCategory.FederalReserve, 2 },  // Bank of America
        { "322271627", AbaRoutingCategory.Thrift, 12 },         // Chase, CA
    };

    [Theory]
    [MemberData(nameof(ValidRoutingNumbers))]
    public void Validate_accepts_real_routing_numbers(string routingNumber, AbaRoutingCategory category, int? district)
    {
        var result = RoutingNumber.Validate(routingNumber);

        Assert.True(result.IsValid);
        Assert.Equal(AbaFailureReason.None, result.Reason);
        Assert.Equal(category, result.Category);
        Assert.Equal(district, result.FederalReserveDistrict);
    }

    [Theory]
    [MemberData(nameof(ValidRoutingNumbers))]
    public void IsValid_agrees_with_Validate_for_valid_numbers(string routingNumber, AbaRoutingCategory category, int? district)
    {
        _ = category;
        _ = district;

        Assert.True(RoutingNumber.IsValid(routingNumber));
    }

    [Fact]
    public void Validate_trims_surrounding_whitespace()
    {
        var result = RoutingNumber.Validate("  021000021  ");

        Assert.True(result.IsValid);
    }

    public static TheoryData<string?, AbaFailureReason> InvalidRoutingNumbers => new()
    {
        // Wrong length.
        { null, AbaFailureReason.WrongLength },
        { "", AbaFailureReason.WrongLength },
        { "   ", AbaFailureReason.WrongLength },
        { "12345678", AbaFailureReason.WrongLength },
        { "0210000210", AbaFailureReason.WrongLength },

        // Non-digit characters.
        { "02100002A", AbaFailureReason.NonDigit },
        { "0210 0021", AbaFailureReason.NonDigit },

        // Valid routing symbol but failing checksum.
        { "021000022", AbaFailureReason.BadChecksum },

        // Routing symbol outside every assigned range (strict, the default).
        { "130000000", AbaFailureReason.InvalidRoutingSymbol },
        { "990000000", AbaFailureReason.InvalidRoutingSymbol },
    };

    [Theory]
    [MemberData(nameof(InvalidRoutingNumbers))]
    public void Validate_rejects_with_the_expected_reason(string? routingNumber, AbaFailureReason reason)
    {
        var result = RoutingNumber.Validate(routingNumber);

        Assert.False(result.IsValid);
        Assert.Equal(reason, result.Reason);
        Assert.Null(result.Category);
        Assert.Null(result.FederalReserveDistrict);
    }

    [Theory]
    [MemberData(nameof(InvalidRoutingNumbers))]
    public void IsValid_agrees_with_Validate_for_invalid_numbers(string? routingNumber, AbaFailureReason reason)
    {
        _ = reason;

        Assert.False(RoutingNumber.IsValid(routingNumber));
    }
}

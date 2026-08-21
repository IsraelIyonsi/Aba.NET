using Aba;

namespace AbaTests;

public sealed class ChecksumTests
{
    private static readonly int[] PositionWeights = { 3, 7, 1 };

    private static int WeightedSum(string routingNumber)
    {
        var sum = 0;
        for (var i = 0; i < routingNumber.Length; i++)
        {
            sum += PositionWeights[i % PositionWeights.Length] * (routingNumber[i] - '0');
        }

        return sum;
    }

    [Theory]
    [InlineData("021000021", 30)]
    [InlineData("011401533", 60)]
    [InlineData("121000248", 60)]
    [InlineData("026009593", 110)]
    [InlineData("322271627", 120)]
    [InlineData("021000022", 31)]
    public void Weighted_sum_matches_the_independent_3_7_1_oracle(string routingNumber, int expectedSum)
    {
        Assert.Equal(expectedSum, WeightedSum(routingNumber));
    }

    [Theory]
    [InlineData("021000021")]
    [InlineData("011401533")]
    [InlineData("121000248")]
    [InlineData("026009593")]
    [InlineData("322271627")]
    public void A_nonzero_multiple_of_ten_checksum_is_accepted(string routingNumber)
    {
        var sum = WeightedSum(routingNumber);

        Assert.True(sum != 0 && sum % 10 == 0);
        Assert.True(RoutingNumber.IsValid(routingNumber));
    }

    [Fact]
    public void All_zero_digits_are_rejected_as_a_bad_checksum()
    {
        // The weighted sum is zero: a multiple of ten, but the spec requires a NONZERO multiple.
        var result = RoutingNumber.Validate("000000000");

        Assert.False(result.IsValid);
        Assert.Equal(AbaFailureReason.BadChecksum, result.Reason);
    }

    [Fact]
    public void Relaxed_mode_accepts_an_unassigned_routing_symbol_with_a_valid_checksum()
    {
        // Routing symbol 99 is unassigned, but the checksum is a nonzero multiple of ten.
        var strict = RoutingNumber.Validate("990000000", strict: true);
        var relaxed = RoutingNumber.Validate("990000000", strict: false);

        Assert.False(strict.IsValid);
        Assert.Equal(AbaFailureReason.InvalidRoutingSymbol, strict.Reason);

        Assert.True(relaxed.IsValid);
        Assert.Equal(AbaFailureReason.None, relaxed.Reason);
        Assert.Null(relaxed.Category);
        Assert.Null(relaxed.FederalReserveDistrict);
    }

    [Fact]
    public void Relaxed_mode_still_rejects_a_bad_checksum()
    {
        Assert.False(RoutingNumber.IsValid("130000000", strict: false));
    }

    [Theory]
    [InlineData("021000021", AbaRoutingCategory.FederalReserve, 2)]
    [InlineData("322271627", AbaRoutingCategory.Thrift, 12)]
    public void Routing_symbol_resolves_to_category_and_district(
        string routingNumber, AbaRoutingCategory category, int district)
    {
        var result = RoutingNumber.Validate(routingNumber);

        Assert.Equal(category, result.Category);
        Assert.Equal(district, result.FederalReserveDistrict);
    }
}

namespace Aba;

/// <summary>
/// The category a routing number's Federal Reserve routing symbol places it in.
/// </summary>
public enum AbaRoutingCategory
{
    /// <summary>Routing symbol 00: used by some United States government and thrift institutions.</summary>
    Government,

    /// <summary>Routing symbols 01 to 12: the twelve Federal Reserve districts.</summary>
    FederalReserve,

    /// <summary>Routing symbols 21 to 32: thrift institutions, mapping to districts 1 to 12.</summary>
    Thrift,

    /// <summary>Routing symbols 61 to 72: electronic transactions, mapping to districts 1 to 12.</summary>
    Electronic,

    /// <summary>Routing symbol 80: traveler's checks.</summary>
    TravelersCheck,
}

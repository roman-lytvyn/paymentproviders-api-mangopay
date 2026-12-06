using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UnifiedBankWirePayInResponseCreditedAccountInternationalAccountDetailsAddress
{
    [JsonProperty("StreetName")]
    public string? StreetName { get; set; }

    [JsonProperty("PostCode")]
    public string? PostCode { get; set; }

    [JsonProperty("TownName")]
    public string? TownName { get; set; }

    [JsonProperty("CountrySubDivision")]
    public string? CountrySubDivision { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }
}

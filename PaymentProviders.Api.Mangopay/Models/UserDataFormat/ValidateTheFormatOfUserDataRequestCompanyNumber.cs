using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ValidateTheFormatOfUserDataRequestCompanyNumber
{
    [JsonProperty("CompanyNumber")]
    public string? CompanyNumber { get; set; }

    [JsonProperty("CountryCode")]
    public string? CountryCode { get; set; }
}

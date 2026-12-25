using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ValidateTheFormatOfUserDataResponseCompanyNumber
{
    [JsonProperty("CompanyNumber")]
    public string? CompanyNumber { get; set; }

    [JsonProperty("CountryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("IsValid")]
    public bool? IsValid { get; set; }

    [JsonProperty("ValidationRules")]
    public List<string>? ValidationRules { get; set; }
}

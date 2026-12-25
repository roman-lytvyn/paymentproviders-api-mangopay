using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LookUpMetadataForAPaymentMethodResponse
{
    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Bin")]
    public string? Bin { get; set; }

    [JsonProperty("IssuerCountryCode")]
    public string? IssuerCountryCode { get; set; }

    [JsonProperty("IssuingBank")]
    public string? IssuingBank { get; set; }

    [JsonProperty("BinData")]
    public List<LookUpMetadataForAPaymentMethodResponseBinDataItems>? BinData { get; set; }

    [JsonProperty("TokenFormat")]
    public string? TokenFormat { get; set; }
}

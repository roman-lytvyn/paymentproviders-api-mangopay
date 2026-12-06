using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CardInfo
{
    [JsonProperty("BIN")]
    public string? BIN { get; set; }

    [JsonProperty("IssuingBank")]
    public string? IssuingBank { get; set; }

    [JsonProperty("IssuerCountryCode")]
    public string? IssuerCountryCode { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("SubType")]
    public string? SubType { get; set; }

    [JsonProperty("Brand")]
    public string? Brand { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SortCodeAccountNumber
{
    [JsonProperty("SortCode")]
    public string? SortCode { get; set; }

    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }
}

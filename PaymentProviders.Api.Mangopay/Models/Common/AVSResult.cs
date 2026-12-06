using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class AVSResult
{
    [JsonProperty("AVSResult")]
    public string? AVSResultValue { get; set; }
}

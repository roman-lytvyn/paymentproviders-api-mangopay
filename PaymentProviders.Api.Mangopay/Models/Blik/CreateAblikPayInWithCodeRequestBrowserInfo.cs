using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAblikPayInWithCodeRequestBrowserInfo
{
    [JsonProperty("UserAgent")]
    public string? UserAgent { get; set; }

    [JsonProperty("JavascriptEnabled")]
    public bool? JavascriptEnabled { get; set; }
}

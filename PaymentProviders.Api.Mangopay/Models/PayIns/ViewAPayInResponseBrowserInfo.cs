using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAPayInResponseBrowserInfo
{
    [JsonProperty("AcceptHeader")]
    public string? AcceptHeader { get; set; }

    [JsonProperty("JavaEnabled")]
    public bool? JavaEnabled { get; set; }

    [JsonProperty("Language")]
    public string? Language { get; set; }

    [JsonProperty("ColorDepth")]
    public long? ColorDepth { get; set; }

    [JsonProperty("ScreenHeight")]
    public long? ScreenHeight { get; set; }

    [JsonProperty("ScreenWidth")]
    public long? ScreenWidth { get; set; }

    [JsonProperty("TimeZoneOffset")]
    public long? TimeZoneOffset { get; set; }

    [JsonProperty("UserAgent")]
    public string? UserAgent { get; set; }

    [JsonProperty("JavascriptEnabled")]
    public bool? JavascriptEnabled { get; set; }
}

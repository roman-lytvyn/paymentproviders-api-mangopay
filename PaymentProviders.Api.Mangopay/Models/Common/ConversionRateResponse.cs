using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ConversionRateResponse
{
    [JsonProperty("ClientRate")]
    public decimal? ClientRate { get; set; }

    [JsonProperty("MarketRate")]
    public decimal? MarketRate { get; set; }

    [JsonProperty("FinalRate")]
    public decimal? FinalRate { get; set; }
}

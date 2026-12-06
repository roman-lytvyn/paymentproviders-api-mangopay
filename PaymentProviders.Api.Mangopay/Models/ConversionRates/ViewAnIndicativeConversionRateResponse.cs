using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAnIndicativeConversionRateResponse
{
    [JsonProperty("DebitedCurrency")]
    public string? DebitedCurrency { get; set; }

    [JsonProperty("CreditedCurrency")]
    public string? CreditedCurrency { get; set; }

    [JsonProperty("ClientRate")]
    public decimal? ClientRate { get; set; }

    [JsonProperty("MarketRate")]
    public decimal? MarketRate { get; set; }

    [JsonProperty("MarketRateDate")]
    public long? MarketRateDate { get; set; }
}

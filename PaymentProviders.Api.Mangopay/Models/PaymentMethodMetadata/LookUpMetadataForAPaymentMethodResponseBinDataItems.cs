using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LookUpMetadataForAPaymentMethodResponseBinDataItems
{
    [JsonProperty("CardType")]
    public string? CardType { get; set; }

    [JsonProperty("CommercialIndicator")]
    public string? CommercialIndicator { get; set; }

    [JsonProperty("SubType")]
    public string? SubType { get; set; }

    [JsonProperty("Brand")]
    public string? Brand { get; set; }
}

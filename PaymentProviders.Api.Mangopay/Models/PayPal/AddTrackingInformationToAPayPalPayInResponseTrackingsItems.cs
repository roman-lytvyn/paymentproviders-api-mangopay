using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class AddTrackingInformationToAPayPalPayInResponseTrackingsItems
{
    [JsonProperty("TrackingNumber")]
    public string? TrackingNumber { get; set; }

    [JsonProperty("Carrier")]
    public string? Carrier { get; set; }

    [JsonProperty("NotifyBuyer")]
    public bool? NotifyBuyer { get; set; }
}

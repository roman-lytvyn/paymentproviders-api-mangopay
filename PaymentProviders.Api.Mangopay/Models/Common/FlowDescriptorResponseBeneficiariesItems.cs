using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class FlowDescriptorResponseBeneficiariesItems
{
    [JsonProperty("UserId")]
    public string? UserId { get; set; }
}

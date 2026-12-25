using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class FlowDescriptorRequestBeneficiariesItems
{
    [JsonProperty("UserId")]
    public string? UserId { get; set; }
}

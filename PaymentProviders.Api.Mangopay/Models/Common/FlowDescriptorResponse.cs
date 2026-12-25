using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class FlowDescriptorResponse
{
    [JsonProperty("FlowId")]
    public string? FlowId { get; set; }

    [JsonProperty("Beneficiaries")]
    public List<FlowDescriptorResponseBeneficiariesItems>? Beneficiaries { get; set; }
}

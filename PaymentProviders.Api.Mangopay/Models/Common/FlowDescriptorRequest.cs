using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class FlowDescriptorRequest
{
    [JsonProperty("Beneficiaries")]
    public List<FlowDescriptorRequestBeneficiariesItems>? Beneficiaries { get; set; }
}

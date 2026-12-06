using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SubmitADisputeRequest
{
    [JsonProperty("ContestedFunds")]
    public SubmitADisputeRequestContestedFunds? ContestedFunds { get; set; }
}

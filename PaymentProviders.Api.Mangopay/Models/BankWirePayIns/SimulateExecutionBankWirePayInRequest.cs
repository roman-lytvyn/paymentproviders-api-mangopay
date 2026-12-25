using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SimulateExecutionBankWirePayInRequest
{
    [JsonProperty("Action")]
    public string? Action { get; set; }
}

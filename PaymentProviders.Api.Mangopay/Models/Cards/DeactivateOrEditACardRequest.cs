using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class DeactivateOrEditACardRequest
{
    [JsonProperty("Active")]
    public bool? Active { get; set; }

    [JsonProperty("CardHolderName")]
    public string? CardHolderName { get; set; }
}

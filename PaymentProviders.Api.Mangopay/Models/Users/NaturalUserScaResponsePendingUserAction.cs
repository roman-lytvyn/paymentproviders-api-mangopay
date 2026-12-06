using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class NaturalUserScaResponsePendingUserAction
{
    [JsonProperty("RedirectUrl")]
    public string? RedirectUrl { get; set; }
}

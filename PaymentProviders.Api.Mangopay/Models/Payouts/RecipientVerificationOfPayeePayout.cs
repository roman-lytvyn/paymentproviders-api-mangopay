using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RecipientVerificationOfPayeePayout
{
    [JsonProperty("RecipientVerificationId")]
    public string? RecipientVerificationId { get; set; }

    [JsonProperty("RecipientVerificationCheck")]
    public string? RecipientVerificationCheck { get; set; }

    [JsonProperty("RecipientVerificationMessage")]
    public string? RecipientVerificationMessage { get; set; }
}

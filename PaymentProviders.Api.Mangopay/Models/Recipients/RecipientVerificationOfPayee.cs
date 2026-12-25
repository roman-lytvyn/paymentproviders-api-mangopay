using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RecipientVerificationOfPayee
{
    [JsonProperty("RecipientVerificationId")]
    public string? RecipientVerificationId { get; set; }

    [JsonProperty("RecipientVerificationCheck")]
    public string? RecipientVerificationCheck { get; set; }

    [JsonProperty("RecipientVerificationMessage")]
    public string? RecipientVerificationMessage { get; set; }

    [JsonProperty("RecipientVerificationPayeeSuggestedName")]
    public string? RecipientVerificationPayeeSuggestedName { get; set; }
}

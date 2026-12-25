using Newtonsoft.Json;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

public class InstantPayoutEligibilityResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedUserId")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? CreditedUserId { get; set; }

    [JsonProperty("DebitedFunds")]
    public InstantPayoutEligibilityResponseDebitedFunds? DebitedFunds { get; set; }
}

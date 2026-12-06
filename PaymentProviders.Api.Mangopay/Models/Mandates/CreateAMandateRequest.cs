using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAMandateRequest
{
    [JsonProperty("RecipientId")]
    public string? RecipientId { get; set; }

    [JsonProperty("BankAccountId")]
    public string? BankAccountId { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAWalletRequest
{
    [JsonProperty("Description")]
    public string? Description { get; set; }

    [JsonProperty("Owners")]
    public List<string>? Owners { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}

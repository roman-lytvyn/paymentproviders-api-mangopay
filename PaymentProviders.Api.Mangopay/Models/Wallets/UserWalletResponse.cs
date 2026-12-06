using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UserWalletResponse
{
    [JsonProperty("Description")]
    public string? Description { get; set; }

    [JsonProperty("Owners")]
    public List<string>? Owners { get; set; }

    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Balance")]
    public UserWalletResponseBalance? Balance { get; set; }

    [JsonProperty("Currency")]
    public string? Currency { get; set; }

    [JsonProperty("FundsType")]
    public string? FundsType { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }
}

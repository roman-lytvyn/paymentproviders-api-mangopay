using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class AuthorIdWalletIdFeesAmount
{
    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("WalletId")]
    public string? WalletId { get; set; }

    [JsonProperty("FeesAmount")]
    public long? FeesAmount { get; set; }

    [JsonProperty("TransferDate")]
    public long? TransferDate { get; set; }
}

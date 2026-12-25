using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LocalBankTransferHKDRequest
{
    [JsonProperty("BankCode")]
    public string? BankCode { get; set; }

    [JsonProperty("BranchCode")]
    public string? BranchCode { get; set; }

    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("BIC")]
    public string? BIC { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UnifiedBankWirePayInResponseDebitedAccount
{
    [JsonProperty("AccountOwner")]
    public string? AccountOwner { get; set; }

    [JsonProperty("BankAccount")]
    public string? BankAccount { get; set; }

    [JsonProperty("BankCode")]
    public string? BankCode { get; set; }

    [JsonProperty("AddressLine1")]
    public string? AddressLine1 { get; set; }

    [JsonProperty("AddressLine2")]
    public string? AddressLine2 { get; set; }

    [JsonProperty("AddressLine3")]
    public string? AddressLine3 { get; set; }
}

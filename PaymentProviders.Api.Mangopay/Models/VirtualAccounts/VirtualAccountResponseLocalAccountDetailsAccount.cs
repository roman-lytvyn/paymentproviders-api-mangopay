using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class VirtualAccountResponseLocalAccountDetailsAccount
{
    [JsonProperty("BSBCode")]
    public string? BSBCode { get; set; }

    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("BranchCode")]
    public string? BranchCode { get; set; }

    [JsonProperty("InstitutionNumber")]
    public string? InstitutionNumber { get; set; }

    [JsonProperty("Iban")]
    public string? Iban { get; set; }

    [JsonProperty("Bic")]
    public string? Bic { get; set; }

    [JsonProperty("BankCode")]
    public string? BankCode { get; set; }

    [JsonProperty("SortCode")]
    public string? SortCode { get; set; }

    [JsonProperty("BCNumber")]
    public string? BCNumber { get; set; }

    [JsonProperty("AchNumber")]
    public string? AchNumber { get; set; }

    [JsonProperty("FedWireNumber")]
    public string? FedWireNumber { get; set; }

    [JsonProperty("AccountType")]
    public string? AccountType { get; set; }
}

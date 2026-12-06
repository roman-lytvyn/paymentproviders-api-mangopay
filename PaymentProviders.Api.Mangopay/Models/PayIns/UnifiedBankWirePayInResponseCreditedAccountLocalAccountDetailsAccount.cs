using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UnifiedBankWirePayInResponseCreditedAccountLocalAccountDetailsAccount
{
    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("SortCode")]
    public string? SortCode { get; set; }

    [JsonProperty("AchNumber")]
    public string? AchNumber { get; set; }

    [JsonProperty("FedWireNumber")]
    public string? FedWireNumber { get; set; }

    [JsonProperty("AccountType")]
    public string? AccountType { get; set; }

    [JsonProperty("BranchCode")]
    public string? BranchCode { get; set; }

    [JsonProperty("InstitutionNumber")]
    public string? InstitutionNumber { get; set; }

    [JsonProperty("Bsb")]
    public string? Bsb { get; set; }
}

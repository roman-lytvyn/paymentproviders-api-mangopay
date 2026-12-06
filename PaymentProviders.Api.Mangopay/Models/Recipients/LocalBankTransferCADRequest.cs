using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LocalBankTransferCADRequest
{
    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("InstitutionNumber")]
    public string? InstitutionNumber { get; set; }

    [JsonProperty("BranchCode")]
    public string? BranchCode { get; set; }

    [JsonProperty("BankName")]
    public string? BankName { get; set; }
}

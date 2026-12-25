using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class BankWirePayInResponseTransactionDetailsItems
{
    [JsonProperty("BankTransactionDomainCode")]
    public string? BankTransactionDomainCode { get; set; }

    [JsonProperty("BankTransactionDomainFamilyCode")]
    public string? BankTransactionDomainFamilyCode { get; set; }

    [JsonProperty("BankTransactionDomainSubFamilyCode")]
    public string? BankTransactionDomainSubFamilyCode { get; set; }

    [JsonProperty("References")]
    public List<BankWirePayInResponseTransactionDetailsItemsReferencesItems>? References { get; set; }

    [JsonProperty("DebtorName")]
    public string? DebtorName { get; set; }

    [JsonProperty("DebtorAccount")]
    public string? DebtorAccount { get; set; }

    [JsonProperty("DebtorAgent")]
    public string? DebtorAgent { get; set; }

    [JsonProperty("DebtorAddressLine1")]
    public string? DebtorAddressLine1 { get; set; }

    [JsonProperty("DebtorAddressLine2")]
    public string? DebtorAddressLine2 { get; set; }

    [JsonProperty("DebtorAddressLine3")]
    public string? DebtorAddressLine3 { get; set; }

    [JsonProperty("RemittanceInformationLine1")]
    public string? RemittanceInformationLine1 { get; set; }

    [JsonProperty("RemittanceInformationLine2")]
    public string? RemittanceInformationLine2 { get; set; }

    [JsonProperty("RemittanceInformationLine3")]
    public string? RemittanceInformationLine3 { get; set; }

    [JsonProperty("RemittanceInformationLine4")]
    public string? RemittanceInformationLine4 { get; set; }
}

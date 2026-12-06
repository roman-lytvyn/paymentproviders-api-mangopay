using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class VirtualAccountResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("WalletId")]
    public string? WalletId { get; set; }

    [JsonProperty("VirtualAccountPurpose")]
    public string? VirtualAccountPurpose { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("Active")]
    public bool? Active { get; set; }

    [JsonProperty("AccountOwner")]
    public string? AccountOwner { get; set; }

    [JsonProperty("Capabilities")]
    public VirtualAccountCapabilities? Capabilities { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("LocalAccountDetails")]
    public VirtualAccountResponseLocalAccountDetails? LocalAccountDetails { get; set; }

    [JsonProperty("InternationalAccountDetails")]
    public List<VirtualAccountResponseInternationalAccountDetailsItem>? InternationalAccountDetails { get; set; }
}

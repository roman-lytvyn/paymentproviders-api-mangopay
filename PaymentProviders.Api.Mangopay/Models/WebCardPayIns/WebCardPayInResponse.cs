using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class WebCardPayInResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedUserId")]
    public string? CreditedUserId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorResponse? FlowDescriptor { get; set; }

    [JsonProperty("DebitedFunds")]
    public WebCardPayInResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public WebCardPayInResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public WebCardPayInResponseFees? Fees { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("ExecutionDate")]
    public long? ExecutionDate { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Nature")]
    public string? Nature { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("DebitedWalletId")]
    public string? DebitedWalletId { get; set; }

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("ExecutionType")]
    public string? ExecutionType { get; set; }

    [JsonProperty("RedirectURL")]
    public string? RedirectURL { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("TemplateURL")]
    public string? TemplateURL { get; set; }

    [JsonProperty("CardType")]
    public string? CardType { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("SecureMode")]
    public string? SecureMode { get; set; }

    [JsonProperty("Billing")]
    public BillingDefaultsShippingUserResponse? Billing { get; set; }

    [JsonProperty("Shipping")]
    public ShippingDefaultsBillingUserResponse? Shipping { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("BankName")]
    public string? BankName { get; set; }

    [JsonProperty("AuthenticationResult")]
    public AuthenticationResult? AuthenticationResult { get; set; }
}

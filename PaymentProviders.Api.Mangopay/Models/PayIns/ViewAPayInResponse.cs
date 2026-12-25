using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAPayInResponse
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
    public ViewAPayInResponseFlowDescriptor? FlowDescriptor { get; set; }

    [JsonProperty("DebitedFunds")]
    public ViewAPayInResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public ViewAPayInResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public ViewAPayInResponseFees? Fees { get; set; }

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

    [JsonProperty("SecureMode")]
    public string? SecureMode { get; set; }

    [JsonProperty("CardId")]
    public string? CardId { get; set; }

    [JsonProperty("SecureModeReturnURL")]
    public string? SecureModeReturnURL { get; set; }

    [JsonProperty("SecureModeRedirectURL")]
    public string? SecureModeRedirectURL { get; set; }

    [JsonProperty("SecureModeNeeded")]
    public bool? SecureModeNeeded { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("SecurityInfo")]
    public AVSResult? SecurityInfo { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }

    [JsonProperty("BrowserInfo")]
    public ViewAPayInResponseBrowserInfo? BrowserInfo { get; set; }

    [JsonProperty("IpAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("Billing")]
    public ViewAPayInResponseBilling? Billing { get; set; }

    [JsonProperty("Shipping")]
    public ViewAPayInResponseShipping? Shipping { get; set; }

    [JsonProperty("Requested3DSVersion")]
    public string? Requested3DSVersion { get; set; }

    [JsonProperty("Applied3DSVersion")]
    public string? Applied3DSVersion { get; set; }

    [JsonProperty("PreferredCardNetwork")]
    public string? PreferredCardNetwork { get; set; }

    [JsonProperty("PaymentCategory")]
    public string? PaymentCategory { get; set; }

    [JsonProperty("CardInfo")]
    public CardInfo? CardInfo { get; set; }

    [JsonProperty("AuthenticationResult")]
    public AuthenticationResult? AuthenticationResult { get; set; }

    [JsonProperty("RecurringPayinRegistrationId")]
    public string? RecurringPayinRegistrationId { get; set; }

    [JsonProperty("PreauthorizationId")]
    public string? PreauthorizationId { get; set; }

    [JsonProperty("ExtendedPreauthorizationId")]
    public string? ExtendedPreauthorizationId { get; set; }

    [JsonProperty("DepositId")]
    public string? DepositId { get; set; }

    [JsonProperty("RedirectURL")]
    public string? RedirectURL { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("TemplateURL")]
    public string? TemplateURL { get; set; }

    [JsonProperty("CardType")]
    public string? CardType { get; set; }

    [JsonProperty("BankName")]
    public string? BankName { get; set; }

    [JsonProperty("LineItems")]
    public List<ViewAPayInResponseLineItemsItem>? LineItems { get; set; }

    [JsonProperty("ShippingPreference")]
    public string? ShippingPreference { get; set; }

    [JsonProperty("PaypalBuyerAccountEmail")]
    public string? PaypalBuyerAccountEmail { get; set; }

    [JsonProperty("Reference")]
    public string? Reference { get; set; }

    [JsonProperty("Trackings")]
    public List<ViewAPayInResponseTrackingsItem>? Trackings { get; set; }

    [JsonProperty("CancelURL")]
    public string? CancelURL { get; set; }

    [JsonProperty("PaypalOrderID")]
    public string? PaypalOrderID { get; set; }

    [JsonProperty("BuyerCountry")]
    public string? BuyerCountry { get; set; }

    [JsonProperty("BuyerFirstname")]
    public string? BuyerFirstname { get; set; }

    [JsonProperty("BuyerPhone")]
    public string? BuyerPhone { get; set; }

    [JsonProperty("BuyerLastname")]
    public string? BuyerLastname { get; set; }

    [JsonProperty("PaypalPayerID")]
    public string? PaypalPayerID { get; set; }

    [JsonProperty("VirtualAccountId")]
    public string? VirtualAccountId { get; set; }

    [Obsolete("Deprecated by Mangopay.")]
    [JsonProperty("BankingAliasId")]
    public string? BankingAliasId { get; set; }

    [JsonProperty("DeclaredDebitedFunds")]
    public ViewAPayInResponseDeclaredDebitedFunds? DeclaredDebitedFunds { get; set; }

    [JsonProperty("DeclaredFees")]
    public ViewAPayInResponseDeclaredFees? DeclaredFees { get; set; }

    [JsonProperty("WireReference")]
    public string? WireReference { get; set; }

    [JsonProperty("BankAccount")]
    public ViewAPayInResponseBankAccount? BankAccount { get; set; }

    [JsonProperty("DebitedBankAccount")]
    public ViewAPayInResponseDebitedBankAccount? DebitedBankAccount { get; set; }

    [JsonProperty("CreditedAccount")]
    public UnifiedBankWirePayInResponseCreditedAccount? CreditedAccount { get; set; }

    [JsonProperty("DebitedAccount")]
    public UnifiedBankWirePayInResponseDebitedAccount? DebitedAccount { get; set; }

    [JsonProperty("PendingAction")]
    public UnifiedBankWirePayInResponsePendingAction? PendingAction { get; set; }

    [JsonProperty("ReconciliationDetails")]
    public UnifiedBankWirePayInResponseReconciliationDetails? ReconciliationDetails { get; set; }

    [JsonProperty("TransactionDetails")]
    public List<ViewAPayInResponseTransactionDetailsItem>? TransactionDetails { get; set; }

    [JsonProperty("OperationId")]
    public string? OperationId { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("BIC")]
    public string? BIC { get; set; }

    [JsonProperty("IBAN")]
    public string? IBAN { get; set; }

    [JsonProperty("PaymentFlow")]
    public string? PaymentFlow { get; set; }

    [JsonProperty("Scheme")]
    public string? Scheme { get; set; }

    [JsonProperty("ProcessingStatus")]
    public string? ProcessingStatus { get; set; }

    [JsonProperty("Recurring")]
    public bool? Recurring { get; set; }

    [JsonProperty("DeepLinkURL")]
    public string? DeepLinkURL { get; set; }

    [JsonProperty("Phone")]
    public string? Phone { get; set; }

    [JsonProperty("Code")]
    public string? Code { get; set; }

    [JsonProperty("Email")]
    public string? Email { get; set; }

    [JsonProperty("PaymentMethod")]
    public string? PaymentMethod { get; set; }

    [JsonProperty("AdditionalData")]
    public string? AdditionalData { get; set; }

    [JsonProperty("QRCodeURL")]
    public string? QRCodeURL { get; set; }

    [JsonProperty("ChargeDate")]
    public long? ChargeDate { get; set; }

    [JsonProperty("MandateId")]
    public string? MandateId { get; set; }

    [JsonProperty("DirectDebitType")]
    public string? DirectDebitType { get; set; }
}

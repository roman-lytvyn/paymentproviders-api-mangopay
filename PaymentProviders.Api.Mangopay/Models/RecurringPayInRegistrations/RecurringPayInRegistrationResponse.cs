using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RecurringPayInRegistrationResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("CurrentState")]
    public RecurringPayInRegistrationResponseCurrentState? CurrentState { get; set; }

    [JsonProperty("RecurringType")]
    public string? RecurringType { get; set; }

    [JsonProperty("TotalAmount")]
    public RecurringPayInRegistrationResponseTotalAmount? TotalAmount { get; set; }

    [JsonProperty("CycleNumber")]
    public long? CycleNumber { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CardId")]
    public string? CardId { get; set; }

    [JsonProperty("CreditedUserId")]
    public string? CreditedUserId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorResponse? FlowDescriptor { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("Billing")]
    public BillingDefaultsShippingUserResponse? Billing { get; set; }

    [JsonProperty("Shipping")]
    public ShippingDefaultsBillingUserResponse? Shipping { get; set; }

    [JsonProperty("EndDate")]
    public long? EndDate { get; set; }

    [JsonProperty("Frequency")]
    public string? Frequency { get; set; }

    [JsonProperty("FixedNextAmount")]
    public bool? FixedNextAmount { get; set; }

    [JsonProperty("FractionedPayment")]
    public bool? FractionedPayment { get; set; }

    [JsonProperty("FreeCycles")]
    public long? FreeCycles { get; set; }

    [JsonProperty("FirstTransactionDebitedFunds")]
    public RecurringPayInRegistrationResponseFirstTransactionDebitedFunds? FirstTransactionDebitedFunds { get; set; }

    [JsonProperty("FirstTransactionFees")]
    public RecurringPayInRegistrationResponseFirstTransactionFees? FirstTransactionFees { get; set; }

    [JsonProperty("NextTransactionDebitedFunds")]
    public RecurringPayInRegistrationResponseNextTransactionDebitedFunds? NextTransactionDebitedFunds { get; set; }

    [JsonProperty("NextTransactionFees")]
    public RecurringPayInRegistrationResponseNextTransactionFees? NextTransactionFees { get; set; }

    [JsonProperty("Migration")]
    public bool? Migration { get; set; }

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("ProfilingAttemptReference")]
    public string? ProfilingAttemptReference { get; set; }

    [JsonProperty("CardInfo")]
    public CardInfo? CardInfo { get; set; }
}

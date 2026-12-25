using Newtonsoft.Json;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateARecurringPayInRegistrationRequest
{
    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("FlowDescriptor")]
    public FlowDescriptorRequest? FlowDescriptor { get; set; }

    [JsonProperty("FirstTransactionDebitedFunds")]
    public CreateARecurringPayInRegistrationRequestFirstTransactionDebitedFunds? FirstTransactionDebitedFunds { get; set; }

    [JsonProperty("FirstTransactionFees")]
    public CreateARecurringPayInRegistrationRequestFirstTransactionFees? FirstTransactionFees { get; set; }

    [JsonProperty("Billing")]
    public BillingDefaultsShippingUserRequest? Billing { get; set; }

    [JsonProperty("Shipping")]
    public ShippingDefaultsBillingUserRequest? Shipping { get; set; }

    [JsonProperty("NextTransactionDebitedFunds")]
    public CreateARecurringPayInRegistrationRequestNextTransactionDebitedFunds? NextTransactionDebitedFunds { get; set; }

    [JsonProperty("NextTransactionFees")]
    public CreateARecurringPayInRegistrationRequestNextTransactionFees? NextTransactionFees { get; set; }

    [JsonProperty("ProfilingAttemptReference")]
    public string? ProfilingAttemptReference { get; set; }

    [JsonProperty("CardId")]
    public string? CardId { get; set; }

    [JsonProperty("EndDate")]
    public long? EndDate { get; set; }

    [JsonProperty("FixedNextAmount")]
    public bool? FixedNextAmount { get; set; }

    [JsonProperty("Frequency")]
    public string? Frequency { get; set; }

    [JsonProperty("FractionedPayment")]
    public bool? FractionedPayment { get; set; }

    [JsonProperty("FreeCycles")]
    public long? FreeCycles { get; set; }

    [JsonProperty("Migration")]
    public bool? Migration { get; set; }

    [JsonProperty("PaymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("PaymentData")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? PaymentData { get; set; }
}

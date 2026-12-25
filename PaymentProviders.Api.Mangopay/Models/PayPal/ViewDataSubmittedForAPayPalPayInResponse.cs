using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewDataSubmittedForAPayPalPayInResponse
{
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    [JsonProperty("first_interaction_date")]
    public string? FirstInteractionDate { get; set; }

    [JsonProperty("sender_phone")]
    public string? SenderPhone { get; set; }

    [JsonProperty("receiver_create_date")]
    public string? ReceiverCreateDate { get; set; }

    [JsonProperty("receiver_address_country_code")]
    public string? ReceiverAddressCountryCode { get; set; }

    [JsonProperty("rcs")]
    public string? Rcs { get; set; }

    [JsonProperty("stc")]
    public string? Stc { get; set; }

    [JsonProperty("sender_create_date")]
    public string? SenderCreateDate { get; set; }

    [JsonProperty("transaction_is_tangible")]
    public string? TransactionIsTangible { get; set; }

    [JsonProperty("receiver_email")]
    public string? ReceiverEmail { get; set; }

    [JsonProperty("vertical")]
    public string? Vertical { get; set; }

    [JsonProperty("sender_country_code")]
    public string? SenderCountryCode { get; set; }

    [JsonProperty("txn_count_total")]
    public string? TxnCountTotal { get; set; }

    [JsonProperty("sender_signup_ip")]
    public string? SenderSignupIp { get; set; }

    [JsonProperty("rdauuid")]
    public string? Rdauuid { get; set; }

    [JsonProperty("receiver_account_id")]
    public string? ReceiverAccountId { get; set; }

    [JsonProperty("sender_last_name")]
    public string? SenderLastName { get; set; }

    [JsonProperty("sender_account_id")]
    public string? SenderAccountId { get; set; }

    [JsonProperty("api_caller")]
    public string? ApiCaller { get; set; }

    [JsonProperty("sender_first_name")]
    public string? SenderFirstName { get; set; }

    [JsonProperty("sender_popularity_score")]
    public string? SenderPopularityScore { get; set; }

    [JsonProperty("recipient_popularity_score")]
    public string? RecipientPopularityScore { get; set; }

    [JsonProperty("sender_email")]
    public string? SenderEmail { get; set; }
}

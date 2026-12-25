using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseLocalBankTransfer
{
    [JsonProperty("AUD")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf0Aud? AUD { get; set; }

    [JsonProperty("CAD")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf1Cad? CAD { get; set; }

    [JsonProperty("CHF")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf2Chf? CHF { get; set; }

    [JsonProperty("CZK")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf3Czk? CZK { get; set; }

    [JsonProperty("DKK")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf4Dkk? DKK { get; set; }

    [JsonProperty("EUR")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf5Eur? EUR { get; set; }

    [JsonProperty("GBP")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf6Gbp? GBP { get; set; }

    [JsonProperty("HKD")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf7Hkd? HKD { get; set; }

    [JsonProperty("HUF")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf8Huf? HUF { get; set; }

    [JsonProperty("MXN")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf9Mxn? MXN { get; set; }

    [JsonProperty("NOK")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf10Nok? NOK { get; set; }

    [JsonProperty("PLN")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf11Pln? PLN { get; set; }

    [JsonProperty("RON")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf12Ron? RON { get; set; }

    [JsonProperty("SEK")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf13Sek? SEK { get; set; }

    [JsonProperty("SGD")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf14Sgd? SGD { get; set; }

    [JsonProperty("TRY")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf15Try? TRY { get; set; }

    [JsonProperty("USD")]
    public ViewTheSchemaForARecipientResponseLocalBankTransferOneOf16Usd? USD { get; set; }
}

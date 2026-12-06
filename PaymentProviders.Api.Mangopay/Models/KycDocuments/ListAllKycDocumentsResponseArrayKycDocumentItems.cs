using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllKycDocumentsResponseArrayKycDocumentItems
{
    [JsonProperty("Object (KYCDocument)")]
    public ListAllKycDocumentsResponseArrayKycDocumentItemsObjectKycDocument? ObjectKYCDocument { get; set; }
}

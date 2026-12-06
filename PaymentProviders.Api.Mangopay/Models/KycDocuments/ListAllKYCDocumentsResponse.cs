using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllKYCDocumentsResponse
{
    [JsonProperty("Array (KYCDocument)")]
    public List<ListAllKycDocumentsResponseArrayKycDocumentItems>? ArrayKYCDocument { get; set; }
}

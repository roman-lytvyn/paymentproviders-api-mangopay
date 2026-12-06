using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAuthorizationsForAllCountriesResponse
{
    [JsonProperty("Array (Authorizations)")]
    public List<ListAuthorizationsForAllCountriesResponseArrayAuthorizationsItems>? ArrayAuthorizations { get; set; }
}

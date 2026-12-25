using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UboDeclarationResponseUbosItemsObjectUbo
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("LastName")]
    public string? LastName { get; set; }

    [JsonProperty("Nationality")]
    public string? Nationality { get; set; }

    [JsonProperty("Address")]
    public Address? Address { get; set; }

    [JsonProperty("Birthplace")]
    public UboDeclarationResponseUbosItemsObjectUboBirthplace? Birthplace { get; set; }

    [JsonProperty("IsActive")]
    public bool? IsActive { get; set; }
}

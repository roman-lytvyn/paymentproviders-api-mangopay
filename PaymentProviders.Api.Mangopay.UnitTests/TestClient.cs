namespace PaymentProviders.Api.Mangopay.UnitTests;

public static class TestClient
{
	public static MangopayApiClient Client(this StubHandler stub) =>
		new(new MangopayApiSettings { ClientId = "client-1", ApiKey = "key-1" }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.Authorization!.ToString(), Is.EqualTo("Bearer token-1"));
		Assert.That(request.RequestUri!.Host, Is.EqualTo("api.sandbox.mangopay.com"));
	}
}

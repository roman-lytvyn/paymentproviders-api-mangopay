using System.Net;
using System.Text;
using PaymentProviders.Api.Mangopay.Models;

namespace PaymentProviders.Api.Mangopay.UnitTests;

public class RequestTests
{
	[Test]
	public async Task InsertsTheClientIdAfterTheVersion()
	{
		var stub = new StubHandler();

		await stub.Client().Transfers.GetTransferAsync("transfer-1");

		Assert.That(stub.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/v2.01/client-1/transfers/transfer-1"));
	}

	[Test]
	public async Task KeepsTheVersionOfTheIntentsApi()
	{
		var stub = new StubHandler();

		await stub.Client().Intents.GetIntentAsync("intent-1");

		Assert.That(stub.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/v3.0/client-1/payins/intents/intent-1"));
	}

	[Test]
	public async Task LeavesPathsWithoutAClientIdAlone()
	{
		var stub = new StubHandler();

		await stub.Client().CountryAuthorizations.ListAuthorizationsCountriesAsync();

		Assert.That(stub.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/v2.01/countries/authorizations"));
	}

	[Test]
	public async Task RequestsTheTokenWithBasicAuthentication()
	{
		var stub = new StubHandler();

		await stub.Client().Transfers.GetTransferAsync("transfer-1");

		var token = stub.TokenRequests.Single();
		var expected = Convert.ToBase64String(Encoding.UTF8.GetBytes("client-1:key-1"));
		Assert.That(token.Headers.Authorization!.ToString(), Is.EqualTo("Basic " + expected));
		Assert.That(stub.TokenBodies[0], Is.EqualTo("grant_type=client_credentials"));
		Assert.That(token.Content!.Headers.ContentType!.MediaType, Is.EqualTo("application/x-www-form-urlencoded"));
	}

	[Test]
	public async Task ReusesTheToken()
	{
		var stub = new StubHandler();
		var client = stub.Client();

		await client.Transfers.GetTransferAsync("transfer-1");
		await client.Transfers.GetTransferAsync("transfer-2");

		Assert.That(stub.TokenRequests, Has.Count.EqualTo(1));
		Assert.That(stub.Requests, Has.Count.EqualTo(2));
	}

	[Test]
	public async Task RequestsANewTokenAfterAnUnauthorizedAnswer()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.Unauthorized, "{\"Message\":\"The authorization credentials are not valid\",\"Type\":\"invalid_credentials\"}"));
		var client = stub.Client();

		var first = await client.Transfers.GetTransferAsync("transfer-1");
		await client.Transfers.GetTransferAsync("transfer-2");

		Assert.That(first.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
		Assert.That(stub.TokenRequests, Has.Count.EqualTo(2));
	}

	[Test]
	public async Task ReturnsAFailedTokenCallAsTheAnswer()
	{
		var stub = new StubHandler();
		var handler = new FailingTokenHandler();
		var client = new MangopayApiClient(new MangopayApiSettings { ClientId = "client-1", ApiKey = "wrong" }, innerHandler: handler);

		var response = await client.Transfers.GetTransferAsync("transfer-1");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
		Assert.That(response.Error!.Type, Is.EqualTo("unauthorized_client"));
		Assert.That(response.Error.Message, Does.Contain("locked"));
		Assert.That(stub.Requests, Is.Empty);
	}

	[Test]
	public async Task SendsTheIdempotencyKey()
	{
		var stub = new StubHandler();

		await stub.Client().Transfers.CreateTransferAsync(new CreateATransferRequest { Tag = "order-1" }, new MangopayRequestOptions { IdempotencyKey = "0123456789abcdef-key" });

		Assert.That(stub.Requests[0].Headers.GetValues("Idempotency-Key").Single(), Is.EqualTo("0123456789abcdef-key"));
		Assert.That(stub.Bodies[0], Does.Contain("order-1"));
	}

	[Test]
	public async Task SendsNoIdempotencyKeyByDefault()
	{
		var stub = new StubHandler();

		await stub.Client().Transfers.CreateTransferAsync(new CreateATransferRequest());

		Assert.That(stub.Requests[0].Headers.Contains("Idempotency-Key"), Is.False);
	}

	[Test]
	public async Task SendsPagingInTheQuery()
	{
		var stub = new StubHandler();

		await stub.Client().Users.ListUsersAsync(new UsersListUsersOptions { Page = 2, PerPage = 50, Sort = "CreationDate:DESC" });

		var query = stub.Requests[0].RequestUri!.Query;
		Assert.That(query, Does.Contain("page=2").And.Contain("per_page=50").And.Contain("Sort=CreationDate%3ADESC"));
	}

	[Test]
	public async Task UsesTheProductionHost()
	{
		var stub = new StubHandler();
		var client = MangopayApiClient.Create("client-1", "key-1", MangopayEnvironment.Production);
		var live = new MangopayApiClient(new MangopayApiSettings { ClientId = "client-1", ApiKey = "key-1", Environment = MangopayEnvironment.Production }, innerHandler: stub);

		await live.Transfers.GetTransferAsync("transfer-1");

		Assert.That(client, Is.Not.Null);
		Assert.That(stub.Requests[0].RequestUri!.Host, Is.EqualTo("api.mangopay.com"));
		Assert.That(stub.TokenRequests[0].RequestUri!.Host, Is.EqualTo("api.mangopay.com"));
	}

	[Test]
	public void RequiresTheCredentials()
	{
		Assert.Throws<ArgumentException>(() => MangopayApiClient.Create("", "key-1"));
		Assert.Throws<ArgumentException>(() => MangopayApiClient.Create("client-1", " "));
		Assert.Throws<ArgumentNullException>(() => new MangopayApiClient(null!));
	}

	private sealed class FailingTokenHandler : HttpMessageHandler
	{
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
			Task.FromResult(StubHandler.Json(HttpStatusCode.BadRequest, "{\"error\":\"unauthorized_client\",\"error_description\":\"This account has been temporarily locked for security reasons. Please try again later.\"}"));
	}
}

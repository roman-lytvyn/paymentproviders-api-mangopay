using System.Net;

namespace PaymentProviders.Api.Mangopay.UnitTests;

public class ResponseTests
{
	[Test]
	public async Task ReadsTheValue()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK, "{\"Id\":\"transfer-1\",\"Tag\":\"order-1\"}"));

		var response = await stub.Client().Transfers.GetTransferAsync("transfer-1");

		Assert.That(response.IsSuccess, Is.True);
		Assert.That(response.Value!.Id, Is.EqualTo("transfer-1"));
		Assert.That(response.Error, Is.Null);
	}

	[Test]
	public async Task ReadsTheError()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadRequest,
			"{\"Message\":\"One or several required parameters are invalid.\",\"Type\":\"param_error\",\"Id\":\"abc#1\",\"Date\":1740581497.0,\"errors\":{\"IBAN\":\"The value is not a valid IBAN\"}}"));

		var response = await stub.Client().Transfers.GetTransferAsync("transfer-1");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Value, Is.Null);
		Assert.That(response.Error!.Type, Is.EqualTo("param_error"));
		Assert.That(response.Error.Id, Is.EqualTo("abc#1"));
		Assert.That(response.Error.Date, Is.EqualTo(1740581497.0));
		Assert.That(response.Error.Errors!["IBAN"], Is.EqualTo("The value is not a valid IBAN"));
		Assert.That(response.Error.ToString(), Does.Contain("param_error").And.Contain("IBAN"));
	}

	[Test]
	public async Task ReadsAnErrorWithoutFields()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.Conflict,
			"{\"Message\":\"A resource has already been created with this Idempotency Key\",\"Type\":\"idempotent_creation_conflict\",\"Id\":\"x#1\",\"Date\":1789130931,\"errors\":null}"));

		var response = await stub.Client().Transfers.GetTransferAsync("transfer-1");

		Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
		Assert.That(response.Error!.Type, Is.EqualTo("idempotent_creation_conflict"));
		Assert.That(response.Error.Errors, Is.Null);
	}

	[Test]
	public async Task KeepsAnUnreadableErrorBody()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway) { Content = new StringContent("<html>bad gateway</html>") });

		var response = await stub.Client().Transfers.GetTransferAsync("transfer-1");

		Assert.That(response.Error!.Message, Is.EqualTo("<html>bad gateway</html>"));
	}

	[Test]
	public async Task ReadsThePagingAndRateLimitHeaders()
	{
		var stub = new StubHandler(_ =>
		{
			var response = StubHandler.Json(HttpStatusCode.OK, "[]");
			response.Headers.Add("x-number-of-pages", "4");
			response.Headers.Add("x-number-of-items", "37");
			response.Headers.Add("X-RateLimit", "63015, 121914");
			response.Headers.Add("X-RateLimit-Remaining", "436985, 878086");
			response.Headers.Add("X-RateLimit-Reset", "1715241060, 1715241960");
			return response;
		});

		var response = await stub.Client().Users.ListUsersAsync();

		Assert.That(response.NumberOfPages, Is.EqualTo(4));
		Assert.That(response.NumberOfItems, Is.EqualTo(37));
		Assert.That(response.RateLimit, Is.EqualTo("63015, 121914"));
		Assert.That(response.RateLimitRemaining, Is.EqualTo("436985, 878086"));
		Assert.That(response.RateLimitReset, Is.EqualTo("1715241060, 1715241960"));
	}
}

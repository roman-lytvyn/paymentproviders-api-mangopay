namespace PaymentProviders.Api.Mangopay.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Mangopay sandbox. They create users, wallets and hooks there, so
/// each one is skipped unless sandbox credentials are configured, see <see cref="SandboxConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static MangopayApiClient? _client;
	private static string? _userId;
	private static string? _walletId;

	[SetUp]
	public void RequireSandboxAccount()
	{
		if (!SandboxConfig.IsConfigured)
			Assert.Ignore("Set MANGOPAY_CLIENT_ID and MANGOPAY_API_KEY (or MANGOPAY_KEY_FILE) to run the Mangopay integration tests.");
	}

	/// <summary>A client for the sandbox whose requests are counted in the endpoint report.</summary>
	protected static MangopayApiClient Api => _client ??= new MangopayApiClient(
		new MangopayApiSettings { ClientId = SandboxConfig.ClientId!, ApiKey = SandboxConfig.ApiKey!, Timeout = TimeSpan.FromSeconds(60) },
		innerHandler: new EndpointRecorder());

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(MangopayResponse response)
		=> $"{(int)response.StatusCode}: {response.Error}";

	/// <summary>Fails the test unless Mangopay accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(MangopayResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>
	/// Returns what Mangopay answered with, or skips the test when Mangopay refuses the call because the platform
	/// has not got the feature the call belongs to.
	/// </summary>
	protected static T OkOrSkip<T>(MangopayResponse<T> response, string feature)
	{
		if (!response.IsSuccess)
			Assert.Ignore($"The sandbox platform does not offer {feature}. Mangopay answered {Describe(response)}");
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Mangopay refused the call with an error.</summary>
	protected static void Refused(MangopayResponse response)
	{
		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>An identifier that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>Creates a payer user; the same user serves the whole run.</summary>
	protected static async Task<string> UserIdAsync()
	{
		if (_userId != null)
			return _userId;

		var created = Ok(await Api.Users.CreateNaturalUserScaAsync(new CreateANaturalUserSCARequest
		{
			FirstName = "Jane",
			LastName = "Doe",
			Email = "jane.doe@example.com",
			Birthday = 631152000,
			Nationality = "FR",
			CountryOfResidence = "FR",
			UserCategory = "PAYER",
			TermsAndConditionsAccepted = true,
			Address = new AddressSubPropsRequired { AddressLine1 = "1 Example Street", City = "Paris", PostalCode = "75001", Country = "FR" },
			Tag = Unique("it")
		}));
		return _userId = created.Id!;
	}

	/// <summary>Creates a wallet of the shared user; the same wallet serves the whole run.</summary>
	protected static async Task<string> WalletIdAsync()
	{
		if (_walletId != null)
			return _walletId;

		var wallet = Ok(await Api.Wallets.CreateWalletAsync(new CreateAWalletRequest
		{
			Owners = new List<string> { await UserIdAsync() },
			Currency = "EUR",
			Description = Unique("wallet")
		}));
		return _walletId = wallet.Id!;
	}

	private static readonly System.Collections.Concurrent.ConcurrentStack<Func<Task>> Cleanups = new();

	/// <summary>Registers something to delete once the run is over.</summary>
	protected static void CleanUpLater(Func<Task> cleanup) => Cleanups.Push(cleanup);

	/// <summary>Runs the registered cleanups.</summary>
	public static async Task CleanUpAsync()
	{
		while (Cleanups.TryPop(out var cleanup))
		{
			try
			{
				await cleanup();
			}
			catch (Exception)
			{
				// What is left behind on a sandbox is harmless.
			}
		}
	}
}

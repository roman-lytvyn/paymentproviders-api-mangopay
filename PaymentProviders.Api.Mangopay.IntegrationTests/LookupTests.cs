namespace PaymentProviders.Api.Mangopay.IntegrationTests;

public class LookupTests : TestsBase
{
	[Test]
	public async Task Client_IsRead()
	{
		var client = Ok(await Api.Client.GetClientAsync());

		Assert.That(client.ClientId, Is.EqualTo(SandboxConfig.ClientId).IgnoreCase);
	}

	[Test]
	public async Task ClientWallets_AreListed()
	{
		Ok(await Api.ClientWallets.ListClientWalletsAsync());
		Ok(await Api.ClientWallets.ListClientWalletsFundstypeAsync("FEES"));
		OkOrSkip(await Api.ClientWallets.GetClientWalletAsync("FEES", "EUR"), "client wallets");
		OkOrSkip(await Api.Transactions.ListTransactionsClientWalletAsync("FEES", "EUR"), "client wallet transactions");
	}

	[Test]
	public async Task CountryAuthorizations_AreRead()
	{
		Ok(await Api.CountryAuthorizations.ListAuthorizationsCountriesAsync());
		Ok(await Api.CountryAuthorizations.GetAuthorizationsCountryAsync("FR"));
	}

	[Test]
	public async Task ConversionRate_IsRead()
	{
		OkOrSkip(await Api.ConversionRates.GetConversionRateAsync("EUR", "GBP"), "conversions");
	}

	[Test]
	public async Task PayoutMethods_AreRead()
	{
		OkOrSkip(await Api.Recipients.GetPayoutMethodsAsync("EUR", "FR"), "recipients");
	}

	[Test]
	public async Task Users_AreListed()
	{
		Ok(await Api.Users.ListUsersAsync(new UsersListUsersOptions { PerPage = 5 }));
	}

	[Test]
	public async Task Lists_ThatNeedNoSetup_CanBeRead()
	{
		OkOrSkip(await Api.Disputes.ListDisputesAsync(), "disputes");
		OkOrSkip(await Api.Mandates.ListMandatesAsync(), "mandates");
		OkOrSkip(await Api.KycDocuments.ListKycDocumentsAsync(), "KYC document lists");
		OkOrSkip(await Api.Reports.ListReportsLegacyAsync(), "reports");
		OkOrSkip(await Api.Settlements.ListSettlementsAsync(), "settlements");
		OkOrSkip(await Api.VirtualAccounts.GetVirtualAccountAvailabilitiesAsync(), "virtual accounts");
	}
}

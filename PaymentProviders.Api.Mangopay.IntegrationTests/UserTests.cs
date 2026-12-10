namespace PaymentProviders.Api.Mangopay.IntegrationTests;

public class UserTests : TestsBase
{
	[Test]
	public async Task User_IsCreatedAndRead()
	{
		var userId = await UserIdAsync();

		var user = Ok(await Api.Users.GetUserScaAsync(userId));
		Assert.That(user.Id, Is.EqualTo(userId));
		OkOrSkip(await Api.Users.GetUserScaStatusAsync(userId), "SCA status");
		OkOrSkip(await Api.UserRegulatoryStatus.GetUserRegulatoryStatusAsync(userId), "regulatory status");
	}

	[Test]
	public async Task Wallet_IsCreatedReadAndUpdated()
	{
		var userId = await UserIdAsync();
		var walletId = await WalletIdAsync();

		var wallet = Ok(await Api.Wallets.GetWalletAsync(walletId));
		Assert.That(wallet.Currency, Is.EqualTo("EUR"));

		var description = Unique("renamed");
		var updated = Ok(await Api.Wallets.UpdateWalletAsync(walletId, new UpdateAWalletRequest { Description = description }));
		Assert.That(updated.Description, Is.EqualTo(description));

		Ok(await Api.Wallets.ListWalletsUserAsync(userId));
		Ok(await Api.Transactions.ListTransactionsUserAsync(userId));
		Ok(await Api.Transactions.ListTransactionsWalletAsync(walletId));
	}

	[Test]
	public async Task UserOwnedLists_CanBeRead()
	{
		var userId = await UserIdAsync();

		Ok(await Api.BankAccounts.ListBankAccountsUserAsync(userId, true));
		Ok(await Api.Cards.ListCardsUserAsync(userId));
		Ok(await Api.KycDocuments.ListKycDocumentsUserAsync(userId));
		Ok(await Api.Mandates.ListMandatesUserAsync(userId));
		Ok(await Api.Disputes.ListDisputesUserAsync(userId));
		Ok(await Api.Recipients.ListRecipientsUserAsync(userId));
	}

	[Test]
	public async Task KycDocument_IsCreatedAndRead()
	{
		var userId = await UserIdAsync();

		var document = Ok(await Api.KycDocuments.CreateKycDocumentAsync(userId, new CreateAKYCDocumentRequest { Type = "IDENTITY_PROOF" }));
		var read = Ok(await Api.KycDocuments.GetKycDocumentAsync(document.Id!));

		Assert.That(read.Id, Is.EqualTo(document.Id));
	}

	[Test]
	public async Task UnknownWallet_IsRefused()
	{
		Refused(await Api.Wallets.GetWalletAsync("wlt_does_not_exist"));
	}
}

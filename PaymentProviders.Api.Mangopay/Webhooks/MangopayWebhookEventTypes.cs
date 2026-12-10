namespace PaymentProviders.Api.Mangopay.Webhooks;

/// <summary>The values of <see cref="MangopayWebhookNotification.EventType"/> and of the event type of a hook.</summary>
public static class MangopayWebhookEventTypes
{
	/// <summary>A pay-in was created.</summary>
	public const string PayInNormalCreated = "PAYIN_NORMAL_CREATED";

	/// <summary>A pay-in succeeded.</summary>
	public const string PayInNormalSucceeded = "PAYIN_NORMAL_SUCCEEDED";

	/// <summary>A pay-in failed.</summary>
	public const string PayInNormalFailed = "PAYIN_NORMAL_FAILED";

	/// <summary>A refund of a pay-in was created.</summary>
	public const string PayInRefundCreated = "PAYIN_REFUND_CREATED";

	/// <summary>A refund of a pay-in succeeded.</summary>
	public const string PayInRefundSucceeded = "PAYIN_REFUND_SUCCEEDED";

	/// <summary>A refund of a pay-in failed.</summary>
	public const string PayInRefundFailed = "PAYIN_REFUND_FAILED";

	/// <summary>A payout was created.</summary>
	public const string PayOutNormalCreated = "PAYOUT_NORMAL_CREATED";

	/// <summary>A payout succeeded.</summary>
	public const string PayOutNormalSucceeded = "PAYOUT_NORMAL_SUCCEEDED";

	/// <summary>A payout failed.</summary>
	public const string PayOutNormalFailed = "PAYOUT_NORMAL_FAILED";

	/// <summary>A refund of a payout was created.</summary>
	public const string PayOutRefundCreated = "PAYOUT_REFUND_CREATED";

	/// <summary>A refund of a payout succeeded.</summary>
	public const string PayOutRefundSucceeded = "PAYOUT_REFUND_SUCCEEDED";

	/// <summary>A refund of a payout failed.</summary>
	public const string PayOutRefundFailed = "PAYOUT_REFUND_FAILED";

	/// <summary>A transfer was created.</summary>
	public const string TransferNormalCreated = "TRANSFER_NORMAL_CREATED";

	/// <summary>A transfer succeeded.</summary>
	public const string TransferNormalSucceeded = "TRANSFER_NORMAL_SUCCEEDED";

	/// <summary>A transfer failed.</summary>
	public const string TransferNormalFailed = "TRANSFER_NORMAL_FAILED";

	/// <summary>A refund of a transfer was created.</summary>
	public const string TransferRefundCreated = "TRANSFER_REFUND_CREATED";

	/// <summary>A refund of a transfer succeeded.</summary>
	public const string TransferRefundSucceeded = "TRANSFER_REFUND_SUCCEEDED";

	/// <summary>A refund of a transfer failed.</summary>
	public const string TransferRefundFailed = "TRANSFER_REFUND_FAILED";

	/// <summary>A KYC document was created.</summary>
	public const string KycCreated = "KYC_CREATED";

	/// <summary>A KYC document was submitted for validation.</summary>
	public const string KycValidationAsked = "KYC_VALIDATION_ASKED";

	/// <summary>A KYC document was validated.</summary>
	public const string KycSucceeded = "KYC_SUCCEEDED";

	/// <summary>A KYC document was refused.</summary>
	public const string KycFailed = "KYC_FAILED";

	/// <summary>A validated KYC document is no longer valid.</summary>
	public const string KycOutdated = "KYC_OUTDATED";

	/// <summary>A user reached the light KYC level.</summary>
	public const string UserKycLight = "USER_KYC_LIGHT";

	/// <summary>A user reached the regular KYC level.</summary>
	public const string UserKycRegular = "USER_KYC_REGULAR";

	/// <summary>The inflows of a user were blocked.</summary>
	public const string UserInflowsBlocked = "USER_INFLOWS_BLOCKED";

	/// <summary>The inflows of a user were unblocked.</summary>
	public const string UserInflowsUnblocked = "USER_INFLOWS_UNBLOCKED";

	/// <summary>The outflows of a user were blocked.</summary>
	public const string UserOutflowsBlocked = "USER_OUTFLOWS_BLOCKED";

	/// <summary>The outflows of a user were unblocked.</summary>
	public const string UserOutflowsUnblocked = "USER_OUTFLOWS_UNBLOCKED";

	/// <summary>A user account was submitted for validation.</summary>
	public const string UserAccountValidationAsked = "USER_ACCOUNT_VALIDATION_ASKED";

	/// <summary>A user account was activated.</summary>
	public const string UserAccountActivated = "USER_ACCOUNT_ACTIVATED";

	/// <summary>A user account was closed.</summary>
	public const string UserAccountClosed = "USER_ACCOUNT_CLOSED";

	/// <summary>A UBO declaration was created.</summary>
	public const string UboDeclarationCreated = "UBO_DECLARATION_CREATED";

	/// <summary>A UBO declaration was submitted for validation.</summary>
	public const string UboDeclarationValidationAsked = "UBO_DECLARATION_VALIDATION_ASKED";

	/// <summary>A UBO declaration was validated.</summary>
	public const string UboDeclarationValidated = "UBO_DECLARATION_VALIDATED";

	/// <summary>A UBO declaration was refused.</summary>
	public const string UboDeclarationRefused = "UBO_DECLARATION_REFUSED";

	/// <summary>A UBO declaration is incomplete.</summary>
	public const string UboDeclarationIncomplete = "UBO_DECLARATION_INCOMPLETE";

	/// <summary>A dispute was opened.</summary>
	public const string DisputeCreated = "DISPUTE_CREATED";

	/// <summary>A dispute was submitted.</summary>
	public const string DisputeSubmitted = "DISPUTE_SUBMITTED";

	/// <summary>A dispute needs an action from the platform.</summary>
	public const string DisputeActionRequired = "DISPUTE_ACTION_REQUIRED";

	/// <summary>A dispute needs a further action from the platform.</summary>
	public const string DisputeFurtherActionRequired = "DISPUTE_FURTHER_ACTION_REQUIRED";

	/// <summary>A dispute was closed.</summary>
	public const string DisputeClosed = "DISPUTE_CLOSED";

	/// <summary>A mandate was created.</summary>
	public const string MandateCreated = "MANDATE_CREATED";

	/// <summary>A mandate was submitted.</summary>
	public const string MandateSubmitted = "MANDATE_SUBMITTED";

	/// <summary>A mandate was activated.</summary>
	public const string MandateActivated = "MANDATE_ACTIVATED";

	/// <summary>A mandate failed.</summary>
	public const string MandateFailed = "MANDATE_FAILED";

	/// <summary>A mandate expired.</summary>
	public const string MandateExpired = "MANDATE_EXPIRED";

	/// <summary>An instant payout succeeded.</summary>
	public const string InstantPayoutSucceeded = "INSTANT_PAYOUT_SUCCEEDED";

	/// <summary>An instant payout failed.</summary>
	public const string InstantPayoutFailed = "INSTANT_PAYOUT_FAILED";
}

namespace PaymentProviders.Api.Mangopay;

public partial class MangopayResponse
{
	/// <summary>The <c>x-number-of-pages</c> of a list answer: the total number of pages.</summary>
	public int? NumberOfPages { get; set; }

	/// <summary>The <c>x-number-of-items</c> of a list answer: the total number of items.</summary>
	public int? NumberOfItems { get; set; }

	/// <summary>The <c>x-ratelimit</c> of the answer: the number of calls made in each time window.</summary>
	public string? RateLimit { get; set; }

	/// <summary>The <c>x-ratelimit-remaining</c> of the answer: the number of calls left in each time window.</summary>
	public string? RateLimitRemaining { get; set; }

	/// <summary>The <c>x-ratelimit-reset</c> of the answer: the Unix timestamps at which the time windows reset.</summary>
	public string? RateLimitReset { get; set; }
}

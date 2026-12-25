# Mangopay API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fmangopay?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/mangopay/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fmangopay?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/mangopay/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fmangopay%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/mangopay/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Mangopay)](https://www.nuget.org/packages/PaymentProviders.Api.Mangopay)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Mangopay)](https://www.nuget.org/packages/PaymentProviders.Api.Mangopay)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/mangopay/-/blob/main/LICENSE)

A typed client for the [Mangopay API](https://docs.mangopay.com/api-reference/overview): users, wallets, cards, pay-ins,
transfers, payouts, refunds, disputes, KYC, conversions, webhooks and reports.

- **Token and client id handled.** The client fetches and renews the access token and adds your client id to every path.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Mangopay's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Mangopay
```

## Quick start

1. Create a sandbox account in the [Mangopay Dashboard](https://dashboard.sandbox.mangopay.com/). The client id is the
   one you choose at sign-up.
2. In the Dashboard open Developers > API keys and generate the API key (the client password). See the
   [Mangopay docs](https://docs.mangopay.com/).
3. The client uses the sandbox unless you ask for production. Create a wallet:

```csharp
using PaymentProviders.Api.Mangopay;
using PaymentProviders.Api.Mangopay.Models;

var mangopay = MangopayApiClient.Create(clientId, apiKey);

var wallet = await mangopay.Wallets.CreateWalletAsync(new CreateAWalletRequest
{
    Owners = new List<string> { userId },
    Currency = "EUR",
    Description = "Jane Doe's wallet"
});

if (wallet.IsSuccess)
    Console.WriteLine(wallet.Value!.Id);
```

Pass `MangopayEnvironment.Production` as the last argument of `Create` to move real money. The client keeps the access
token and requests a new one shortly before it expires, so create it once and share it.

## Common tasks

### Look up a pay-in

```csharp
var payIn = await mangopay.PayIns.GetPayInAsync("payin-id");

if (payIn.IsSuccess)
    Console.WriteLine(payIn.Value!.Status);
```

### Pay in with a registered card

```csharp
var direct = await mangopay.DirectCardPayIns.CreateDirectCardPayInAsync(new CreateADirectCardPayInRequest
{
    AuthorId = userId,
    CardId = "card-id",
    CreditedWalletId = walletId,
    DebitedFunds = new CreateADirectCardPayInRequestDebitedFunds { Currency = "EUR", Amount = 1000 },
    Fees = new CreateADirectCardPayInRequestFees { Currency = "EUR", Amount = 0 },
    SecureModeReturnURL = "https://example.com/return"
});
```

### Move money between wallets

```csharp
var transfer = await mangopay.Transfers.CreateTransferAsync(new CreateATransferRequest
{
    AuthorId = userId,
    DebitedWalletId = walletId,
    CreditedWalletId = otherWalletId,
    DebitedFunds = new CreateATransferRequestDebitedFunds { Currency = "EUR", Amount = 500 },
    Fees = new CreateATransferRequestFees { Currency = "EUR", Amount = 0 }
});
```

### Refund a pay-in

```csharp
var refund = await mangopay.Refunds.CreateRefundPayInAsync("payin-id", new CreateARefundForAPayInRequest());
```

### List users page by page

```csharp
var users = await mangopay.Users.ListUsersAsync(new UsersListUsersOptions { Page = 2, PerPage = 50 });

if (users.IsSuccess)
    Console.WriteLine($"{users.NumberOfItems} users on {users.NumberOfPages} pages");
```

## Handling responses

Calls return `MangopayResponse<T>`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Mangopay accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer, `null` when the call failed |
| `Error` | what Mangopay reported (`Message`, `Type`, `Id`, `Date`, `Errors`), `null` when the call succeeded |
| `NumberOfPages`, `NumberOfItems` | the `x-number-of-pages` and `x-number-of-items` headers of a list answer |
| `RateLimit`, `RateLimitRemaining`, `RateLimitReset` | the `x-ratelimit`, `x-ratelimit-remaining` and `x-ratelimit-reset` headers: the calls made, the calls left and the reset times of each time window |

```csharp
var response = await mangopay.Transfers.GetTransferAsync("transfer-id");

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error!.Type} {response.Error.Message} ({response.Error.Id})");
```

## Repeating a call safely

Set an idempotency key on a POST call to send it again without it being processed twice. A key is 16 to 36 alphanumeric
characters or dashes; Mangopay blocks every later request with the same key for 24 hours and answers it with a `409`
conflict, whatever the answer to the first one was:

```csharp
var key = Guid.NewGuid().ToString();

var created = await mangopay.Transfers.CreateTransferAsync(request, new MangopayRequestOptions { IdempotencyKey = key });
```

To read the answer of the first call, use `mangopay.ApiResponses.GetApiResponseAsync(key)`.

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var found = await mangopay.Transfers.GetTransferAsync("transfer-id", cancellationToken: timeout.Token);
```

The environment and the request timeout are settings. The third argument of the constructor takes your own
`HttpMessageHandler`, for example for a proxy:

```csharp
var client = new MangopayApiClient(new MangopayApiSettings
{
    ClientId = clientId,
    ApiKey = apiKey,
    Environment = MangopayEnvironment.Production,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

The public IP address your calls come from must be declared in the IP allowlist of your client id.

## Webhooks

Register the URL of your page with `mangopay.Webhooks.CreateHookAsync`. Mangopay notifies it with a GET request whose
query holds `EventType`, `RessourceId` and `Date`. The notification is not signed: fetch the resource it names to check
that the event is still relevant and authentic.

```csharp
using PaymentProviders.Api.Mangopay.Webhooks;

app.MapGet("/mangopay/webhooks", async (HttpRequest request) =>
{
    var notification = MangopayWebhookReader.Parse(request.QueryString.Value);
    if (notification == null)
        return Results.BadRequest();

    // notification.EventType is one of MangopayWebhookEventTypes
    // fetch the resource named by notification.ResourceId to confirm the event, then handle it

    return Results.Ok();
});
```

Respond with a 200 within 2 seconds. Mangopay retries a notification that was not acknowledged every 10 minutes for the
first hour, then every 8 hours for the next 3 days. After 100 consecutive failures for the same event type the hook is
set to `INVALID` and no more notifications are sent; set its `Validity` back to `VALID` with `mangopay.Webhooks.UpdateHookAsync`.
`mangopay.Events.ListEventsAsync` lists the events of the last 45 days.

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var mangopay = new MangopayApiClient(settings, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your access token, your API key and your customers' data. Do not write them to logs as they are.

## Running the tests

The unit tests need no Mangopay account:

```
dotnet test PaymentProviders.Api.Mangopay.UnitTests
```

The integration tests call the Mangopay sandbox. Provide the client id and API key of a sandbox platform through the
`MANGOPAY_CLIENT_ID` and `MANGOPAY_API_KEY` environment variables (or a JSON file with `clientId` and `apiKey` members,
named by `MANGOPAY_KEY_FILE`) and run:

```
dotnet test PaymentProviders.Api.Mangopay.IntegrationTests
```

Without credentials these tests are skipped. The webhook test additionally needs `WEBHOOK_INBOX_URL` and
`WEBHOOK_INBOX_TOKEN`: it registers a hook that points at a public inbox, waits for the real delivery and fetches the
resource the notification names.

Every endpoint of the client is called, or listed with the reason in `SandboxLimits.cs`; the run writes
`endpoints.txt` with one line per endpoint, and the endpoints badge above is built from it. Webhook event types that the
sandbox cannot send are listed with their reason in `WebhookLimits.cs`.

## Test coverage

The client is covered by unit tests only. Its endpoints were not exercised against a live sandbox, and receiving real
webhooks was not verified, because Mangopay gives sandbox access only through its sales team. Request and response models follow the provider's published API
specification, so expect to find differences when you run it against a real account, and please report them.

## License

[MIT](LICENSE)


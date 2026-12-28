# Gateway webhooks

Batches and asynchronous video jobs on the AI Gateway can take minutes or hours. Instead of polling, give the job a webhook URL. When the job finishes, the Gateway posts a signed event to that URL. `GatewayWebhook.VerifyGatewayWebhookAsync` checks the signature and gives you a typed event, so you don't write the HMAC, size, and timestamp checks yourself.

This guide needs v0.11.0 or later and an `AI_GATEWAY_API_KEY`. The code is the `GatewayBatchWebhook` example, an ASP.NET Core app. The Gateway must reach your webhook over public HTTPS, so set `PUBLIC_BASE_URL` to the public address of the app, for example a tunnel to localhost:

```bash
PUBLIC_BASE_URL=https://your-tunnel.example dotnet run -f net10.0 --project examples/GatewayBatchWebhook
curl -X POST http://localhost:5000/batches
```

## Start a job with a webhook

Each job gets its own signing secret, in the start response at `providerMetadata.gateway.asyncJob.webhookSigningSecret`. `GatewayProviderMetadata.From` reads it. Save it with the job, and put a token of your own in the webhook URL, so you can find the job and its secret when the webhook arrives:

<!-- snippet: gateway-webhook-start -->
<a id='snippet-gateway-webhook-start'></a>
```cs
// Use a database in production. The secret must survive a restart and must not be logged.
var jobs = new ConcurrentDictionary<string, BatchJob>();
var gateway = GatewayProvider.Create();

app.MapPost("/batches", async (HttpContext context) =>
{
    // A token of your own in the URL finds the job, and its secret, when the webhook arrives.
    var token = Guid.NewGuid().ToString("N");

    var batch = await Batch.StartBatchAsync(
        new StartBatchOptions
        {
            Provider = ApiOrProvider<IBatchApi, IBatchProvider>.FromProvider(gateway),
            Requests =
            [
                new BatchRequest("holiday-1", "text", "anthropic/claude-haiku-5.5-batch")
                {
                    Prompt = "Invent a new holiday in one sentence.",
                    // v0.11.0 sends unset options as null, and the Gateway rejects that (#3293).
                    ProviderOptions = new GatewayProviderOptions(),
                },
            ],
            WebhookUrl = $"{publicBaseUrl}/api/batch-webhook?token={token}",
        },
        context.RequestAborted
    );

    var job = GatewayProviderMetadata.From(batch.ProviderMetadata)?.AsyncJob;
    if (job?.WebhookSigningSecret is not { } secret)
    {
        return Results.Problem("The Gateway returned no webhook signing secret.");
    }

    jobs[token] = new BatchJob(batch, secret);
    return Results.Ok(new { batchId = batch.Id, status = batch.Status });
});
```
<sup><a href='/examples/GatewayBatchWebhook/Program.cs#L22-L59' title='Snippet source file'>snippet source</a> | <a href='#snippet-gateway-webhook-start' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The job record:

<!-- snippet: gateway-webhook-job -->
<a id='snippet-gateway-webhook-job'></a>
```cs
sealed record BatchJob(BatchReference Batch, string SigningSecret);
```
<sup><a href='/examples/GatewayBatchWebhook/Program.cs#L105-L107' title='Snippet source file'>snippet source</a> | <a href='#snippet-gateway-webhook-job' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

- The secret is sensitive. Store it, don't log it, and don't send it to the browser.
- A video job works the same way: set `WebhookUrl` on `StartVideo.StartVideoAsync` with a Gateway video model.
- In v0.11.0, a Gateway batch request without `ProviderOptions` fails with "Invalid providerOptions namespaces", because unset options are sent as `null`. Set `ProviderOptions = new GatewayProviderOptions()` until [#3293](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/3293) is fixed.

## Verify the delivery

The endpoint finds the job by its token, then verifies the request before it trusts anything in it:

<!-- snippet: gateway-webhook-verify -->
<a id='snippet-gateway-webhook-verify'></a>
```cs
app.MapPost("/api/batch-webhook", async (string token, HttpContext context) =>
{
    if (!jobs.TryGetValue(token, out var job))
    {
        return Results.Unauthorized();
    }

    try
    {
        // Reads the raw body once, checks its size, the timestamp and the HMAC, then parses the event.
        var webhookEvent = await GatewayWebhook.VerifyGatewayWebhookAsync(
            new VerifyGatewayWebhookOptions
            {
                HttpRequest = context.Request,
                Secret = job.SigningSecret,
            },
            context.RequestAborted
        );

        app.Logger.LogInformation(
            "Webhook {Type} for job {JobId}: {Status}",
            webhookEvent.Type,
            webhookEvent.Data.JobId,
            webhookEvent.Data.Status
        );

        if (webhookEvent is GatewayBatchWebhookEvent { Type: "batch.completed" })
        {
            // Answer fast. Read the results in the background with Batch.GetBatchResults.
        }

        return Results.NoContent();
    }
    catch (GatewayWebhookVerificationError error)
    {
        // 401 for a bad signature or timestamp, 413 for a large body, 400 for a malformed one.
        return Results.StatusCode(error.StatusCode);
    }
});
```
<sup><a href='/examples/GatewayBatchWebhook/Program.cs#L61-L101' title='Snippet source file'>snippet source</a> | <a href='#snippet-gateway-webhook-verify' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`VerifyGatewayWebhookAsync` reads the raw body once, up to `MaxBodyBytes`, checks the `x-ai-gateway-signature` header (`t=<unix seconds>,v1=<hex>`, an HMAC-SHA256 of `<t>.<body>`), rejects a timestamp outside `MaxAgeSeconds`, and parses the event. When a check fails, it throws `GatewayWebhookVerificationError`, whose `StatusCode` is the status to answer:

| Request | Status |
| --- | --- |
| Valid signature and fresh timestamp | 204 from the endpoint |
| Wrong secret, changed body, or timestamp older than 5 minutes | 401 |
| Body over 64 KiB | 413 |
| Body that is not valid JSON, or that was already read | 400 |
| Unknown token in the URL | 401 from the endpoint |

We checked each row by posting signed and tampered requests to this endpoint.

- `HttpRequest` takes an ASP.NET Core request on `net10.0`. On other hosts, or on `netstandard2.0`, set `Request` to an `HttpRequestMessage` instead.
- Don't bind the body to a parameter before you verify it. The check needs the raw bytes.
- `MaxAgeSeconds` defaults to 300, and `double.PositiveInfinity` turns the check off. `MaxBodyBytes` defaults to 64 KiB.
- The error is never retryable, so answer with its status and move on.

## Handle the event

A batch event is a `GatewayBatchWebhookEvent` and a video event is a `GatewayVideoWebhookEvent`. An unknown type is a plain `GatewayWebhookEvent`. Each has `Type`, `CreatedAt`, and `Data` with `JobId`, `Status`, `ModelId`, `CreatedAt`, `CompletedAt`, and `Error`. `Raw` holds the whole JSON. The SDK doesn't validate the payload shape beyond the signature.

Answer fast with a 2xx, and do the work in the background: read the batch results with `Batch.GetBatchResults`, or the video with `GetVideoStatus`. Make the handler idempotent, for example by job id, so a repeated delivery does no harm.

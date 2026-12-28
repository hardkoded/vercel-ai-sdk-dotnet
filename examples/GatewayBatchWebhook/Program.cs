// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using Vercel.AI;
using Vercel.AI.Gateway;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AI_GATEWAY_API_KEY")))
{
    Console.WriteLine("Set AI_GATEWAY_API_KEY to run this example.");
    return;
}

// The public HTTPS address of this app, for example a tunnel to localhost. The Gateway posts the webhook there.
var publicBaseUrl = Environment.GetEnvironmentVariable("PUBLIC_BASE_URL")?.TrimEnd('/')
    ?? "https://example.com";

var app = WebApplication.CreateBuilder(args).Build();

#region gateway-webhook-start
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
#endregion

#region gateway-webhook-verify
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
#endregion

app.Run();

#region gateway-webhook-job
sealed record BatchJob(BatchReference Batch, string SigningSecret);
#endregion

// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using LiveCamera;
using Vercel.AI.Gateway;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AI_GATEWAY_API_KEY")))
{
    Console.WriteLine("Set AI_GATEWAY_API_KEY to run this example.");
    return;
}

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var modelId = app.Configuration["Model"] ?? "google/gemini-live-1";
if (GatewayProvider.Create().RealtimeModel(modelId) is not GatewayRealtimeModel model)
{
    Console.WriteLine($"{modelId} is a Live model. This example needs a turn-based one.");
    return;
}

var camera = new CameraAssistant(model);

app.UseDefaultFiles();
app.UseStaticFiles();

// The JSON content type forces a CORS preflight, so other sites cannot spend the Gateway key.
app.MapPost("/api/scan", (ScanRequest request, CancellationToken cancellationToken) =>
    Run(() => camera.ScanAsync(request.Frame, cancellationToken), cancellationToken)
);

app.MapPost("/api/ask", (AskRequest request, CancellationToken cancellationToken) =>
    Run(
        () => camera.AskAsync(request.Frame, request.Question, cancellationToken),
        cancellationToken
    )
);

app.Run();

async Task<IResult> Run<T>(Func<Task<T>> action, CancellationToken aborted)
{
    try
    {
        return Results.Ok(await action());
    }
    catch (Exception exception) when (exception is not OperationCanceledException)
    {
        app.Logger.LogError(exception, "Gateway request failed.");
        return Results.Problem(exception.Message, statusCode: StatusCodes.Status502BadGateway);
    }
    catch (OperationCanceledException) when (!aborted.IsCancellationRequested)
    {
        return Results.Problem(
            "The model did not answer in time.",
            statusCode: StatusCodes.Status504GatewayTimeout
        );
    }
}

internal sealed record ScanRequest(string Frame);

internal sealed record AskRequest(string Frame, string Question);

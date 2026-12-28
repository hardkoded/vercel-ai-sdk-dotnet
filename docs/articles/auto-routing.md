# Auto Routing

[AI Gateway Auto Routing](https://vercel.com/docs/ai-gateway/models-and-providers/auto-routing) picks the model of each request for you. Send a text request to `vercel/auto`. A small decision model rates how hard the request is, and the Gateway sends it to the target model that covers that difficulty best for its price. Routine prompts land on lower-cost models, hard prompts on the most capable one, and your code keeps one model ID and no routing logic. Auto Routing is in public beta.

This guide needs v0.11.0 or later and an `AI_GATEWAY_API_KEY`. The code is the `GenerateTextGatewayAutoRouting` example:

```bash
dotnet run -f net10.0 --project examples/GenerateTextGatewayAutoRouting
```

## Call `vercel/auto`

`GatewayModelId.VercelAuto` is the `vercel/auto` model ID. Use it like any other language model ID, with `GenerateTextAsync`, `StreamTextAsync`, or an `Agent`:

<!-- snippet: auto-routing-generate -->
<a id='snippet-auto-routing-generate'></a>
```cs
var client = new AiClient(GatewayProvider.Create());

var result = await client.GenerateTextAsync(
    new GenerateTextOptions
    {
        ModelId = GatewayModelId.VercelAuto, // "vercel/auto"
        Prompt = "Explain the difference between optimistic and pessimistic locking.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/GenerateTextGatewayAutoRouting/Program.cs#L15-L27' title='Snippet source file'>snippet source</a> | <a href='#snippet-auto-routing-generate' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## See which model answered

The model that the Gateway chose writes the answer. `providerMetadata.gateway.routing` names it (`canonicalSlug`) and the provider that served it (`finalProvider`):

<!-- snippet: auto-routing-served-model -->
<a id='snippet-auto-routing-served-model'></a>
```cs
if (
    result.ProviderMetadata is { } metadata
    && metadata.TryGetProperty("gateway", out var gateway)
    && gateway.TryGetProperty("routing", out var routing)
)
{
    Console.WriteLine($"Model: {routing.GetProperty("canonicalSlug")}");
    Console.WriteLine($"Provider: {routing.GetProperty("finalProvider")}");
}
```
<sup><a href='/examples/GenerateTextGatewayAutoRouting/Program.cs#L29-L39' title='Snippet source file'>snippet source</a> | <a href='#snippet-auto-routing-served-model' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`providerMetadata.gateway.router` holds the whole decision:

- `candidates`: the target models and providers, in the order the Gateway planned to try them. Each has a `reason`, such as `ranked` or `user-request`.
- `tier`: the difficulty the decision model gave the request (`light`, `standard`, `advanced`, or `frontier`).
- `decision.outcome`: `rated` when the decision model rated the request, `pin` when a warm session kept it on its model, and `skipped`, `timeout`, `unavailable`, or `failed` when the Gateway fell back to a fixed estimate that leans toward Standard.
- `decision.switch` (`up`, `down`, or `auto`) on a turn where the user asked for another model.

This helper prints the served model, the outcome, any switch, and the candidates:

<!-- snippet: auto-routing-router -->
<a id='snippet-auto-routing-router'></a>
```cs
static string Router(GenerateTextResult result)
{
    if (
        result.ProviderMetadata is not { } metadata
        || !metadata.TryGetProperty("gateway", out var gateway)
        || !gateway.TryGetProperty("router", out var router)
    )
    {
        return "no routing decision";
    }

    var model = gateway.GetProperty("routing").GetProperty("canonicalSlug");
    var outcome =
        router.TryGetProperty("decision", out var decision)
        && decision.TryGetProperty("outcome", out var value)
            ? value.ToString()
            : "none";
    var switched =
        decision.ValueKind == JsonValueKind.Object
        && decision.TryGetProperty("switch", out var direction)
            ? $"; switch: {direction}"
            : "";
    var candidates = router.TryGetProperty("candidates", out var list)
        ? string.Join(
            ", ",
            list.EnumerateArray()
                .Select(c => $"{c.GetProperty("model")}@{c.GetProperty("provider")}")
        )
        : "";
    return $"{model} (outcome: {outcome}{switched}; candidates: {candidates})";
}
```
<sup><a href='/examples/GenerateTextGatewayAutoRouting/Program.cs#L68-L100' title='Snippet source file'>snippet source</a> | <a href='#snippet-auto-routing-router' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`providerMetadata.gateway.routing.modelAttempts` also lists the decision call (`role: "decision"`, model `vercel/decision`) with its own usage and cost. The [AI Gateway logs](https://vercel.com/docs/ai-gateway/observability-and-spend/logs) show the same decision in their **Routing Decision** panel.

## Keep a conversation on its model

Pass a stable `SessionId` for each conversation. The Gateway pins the conversation to the model and provider that served it, so follow-up turns reuse its warm prompt cache, which is usually faster and cheaper:

<!-- snippet: auto-routing-session -->
<a id='snippet-auto-routing-session'></a>
```cs
var sessionId = $"sess_{Guid.NewGuid()}";

async Task<GenerateTextResult> Ask(string prompt) =>
    await client.GenerateTextAsync(
        new GenerateTextOptions
        {
            ModelId = GatewayModelId.VercelAuto,
            Prompt = prompt,
            ProviderOptions = new GatewayProviderOptions { SessionId = sessionId },
        }
    );

var first = await Ask("Rename the variable `cnt` to `count` in: var cnt = items.Length;");
var second = await Ask(
    "Now use your smartest model and explain when that rename could break reflection-based code."
);
```
<sup><a href='/examples/GenerateTextGatewayAutoRouting/Program.cs#L45-L62' title='Snippet source file'>snippet source</a> | <a href='#snippet-auto-routing-session' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

- While the cache is warm, a new message moves the conversation only up, to a more capable model, and only when the gain outweighs losing the cache. Once the cache goes cold, the Gateway can pick any target, including a cheaper one.
- Tool-result turns stay on the pinned model, with no decision call.
- `vercel/auto` turns on [automatic caching](https://vercel.com/docs/ai-gateway/models-and-providers/automatic-caching), so providers that cache only on request still build a warm prefix.
- Set `SessionAffinity = false` in `GatewayProviderOptions` to rate every request.

## Let users ask for another model

Users can steer the routing in plain words, in any major language: "use your smartest model for this", "switch to a cheaper model", or "go back to picking the model automatically". The Gateway reads the request from the message, so your app needs no extra UI.

The second prompt of the example asks for the smartest model. When we ran it, the first turn went to `google/gemini-helium` and the second one moved up one target, to `google/gemini-4-neon`, with `decision.switch` set to `up` and the chosen model first in `candidates` with `reason: "user-request"`. The exact models change as Vercel updates the targets.

- A request steps up or down one target model, or jumps to the strongest one. You can't name a specific model.
- With a `SessionId`, the choice holds for the next turns until the user asks for automatic choice again. Without one, it applies to that request only.
- On a switch turn the Gateway adds a short note, about 100 input tokens, so the new model knows the switch already happened.
- Asking for more or less reasoning effort switches the model. It doesn't change the reasoning setting of the served model. Set `Reasoning` on the request for that.

## Pricing and limits

- There is no subscription or routing fee. A request is billed as up to two standard requests: the decision call, at the decision model's rates and logged as `vercel/decision`, and the routed request, at the served model's rates.
- No decision call runs, and none is billed, when a warm pin keeps a tool-result turn on its model, or when there is nothing to rate.
- Only HTTP text requests. Batches and WebSocket connections don't support `vercel/auto`.
- Auto Routing uses Vercel's provider credentials, so BYOK doesn't apply.
- Target models don't require Zero Data Retention by default. If your team qualifies, set `ZeroDataRetention = true` and `DisallowPromptTraining = true` in `GatewayProviderOptions`. Team model and provider allowlists narrow the targets.

`GatewayModelCapabilitiesLookup.Get("vercel/auto")` returns an entry with `Router` set. It lists no providers and no per-model options, because the router picks the model per request. `gateway` provider options still apply.

## When to use it

Use `vercel/auto` when your prompts vary in difficulty and you want routine ones on cheaper models without writing the routing yourself. To move existing traffic without a code change, point a [routing rule](https://vercel.com/docs/ai-gateway/models-and-providers/routing-rules) at `vercel/auto`.

Call a model directly when every request must use the same model, for example for evaluations, reproducible output, or a feature only one model supports.

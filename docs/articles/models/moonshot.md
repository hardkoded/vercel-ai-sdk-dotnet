# Moonshot

`MoonshotProvider` in the `Vercel.AI.Moonshot` namespace creates the Moonshot models that this port implements. The API reference lists every option: [MoonshotProvider](/api/Vercel.AI.Moonshot/MoonshotProvider/).

Browse the upstream catalog of Moonshot models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `CreateChatModel`, `LanguageModel` | [`kimi-k3`](https://vercel.com/ai-gateway/models/kimi-k3), [`kimi-k3.1-pro`](https://vercel.com/ai-gateway/models/kimi-k3.1-pro), `moonshot-v1-32k`, [`kimi-k2.5`](https://vercel.com/ai-gateway/models/kimi-k2.5), `moonshot-v1-8k` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

```csharp
using Vercel.AI.Moonshot;

var model = MoonshotProvider.Create().CreateChatModel("kimi-k3");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```

See the [Providers](providers.md) guide for authentication and provider options.

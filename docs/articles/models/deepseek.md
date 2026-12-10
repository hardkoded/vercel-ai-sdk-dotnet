# DeepSeek

`DeepSeekProvider` in the `Vercel.AI.DeepSeek` namespace creates the DeepSeek models that this port implements. The API reference lists every option: [DeepSeekProvider](/api/Vercel.AI.DeepSeek/DeepSeekProvider/).

Browse the upstream catalog of DeepSeek models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `ChatModel`, `ResponsesModel` | [`deepseek-v4-pro`](https://vercel.com/ai-gateway/models/deepseek-v4-pro), `deepseek-chat`, [`deepseek-v4-flash`](https://vercel.com/ai-gateway/models/deepseek-v4-flash) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

```csharp
using Vercel.AI.DeepSeek;

var model = DeepSeekProvider.Create().ChatModel("deepseek-v4-pro");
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

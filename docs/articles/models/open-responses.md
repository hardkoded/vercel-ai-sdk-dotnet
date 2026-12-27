# Open Responses

`OpenResponsesProvider` in the `Vercel.AI.OpenResponses` namespace creates the Open Responses models that this port implements. The API reference lists every option: [OpenResponsesProvider](/api/Vercel.AI.OpenResponses/OpenResponsesProvider/).

Browse the upstream catalog of Open Responses models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | [`openai/gpt-6-astra`](https://vercel.com/ai-gateway/models/gpt-6-astra) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-open-responses-1 -->
<a id='snippet-models-open-responses-1'></a>
```cs
var model = OpenResponsesProvider.Create().LanguageModel("openai/gpt-6-astra");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/OpenResponsesDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-open-responses-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The API key is optional. When `OpenResponsesOptions.ApiKey` (or the `AI_GATEWAY_API_KEY` environment variable) holds a key, it is sent as a bearer token in the `Authorization` header. Without a key the header is omitted, so a local server that needs no authentication works.

See the [Providers](providers.md) guide for authentication and provider options.

## Settings

`OpenResponsesOptions` configures the provider. Besides the endpoint, the key and the headers, these settings change what a model does:

- `SupportedUrls`: URL patterns by media type that the endpoint can fetch directly. Each value is a regular expression. A URL that does not match is downloaded before the call. The default is `image/*` for HTTP and HTTPS URLs. `SupportedUrlsProvider` returns the patterns when they are needed, and wins over `SupportedUrls`.
- `TransformRequestBody`: changes the request body before it is sent, for example to add a vendor-specific field. It receives the body, the provider options of the call, and the warning list. Return null to keep the body.
- `GenerateId`: the ID generator of generated parts such as URL citation sources.

```cs
var provider = OpenResponsesProvider.Create(
    new OpenResponsesOptions
    {
        Name = "meta",
        BaseUrl = "https://api.meta.ai/v1",
        SupportedUrls = new Dictionary<string, string>
        {
            ["image/*"] = "^https?://.*\\z",
            ["application/pdf"] = "^https?://.*\\z",
        },
        TransformRequestBody = (body, context) =>
        {
            body["prompt_cache_retention"] = "24h";
            return body;
        },
    }
);
```

`OpenResponsesLanguageModel.Serialize` keeps a static `SupportedUrls`. It throws `SerializationError` when `TransformRequestBody`, `SupportedUrlsProvider` or extensions are configured, because a function cannot cross a workflow boundary. `OpenResponsesLanguageModel.Deserialize(serialized, configure)` restores the model.

The serialized config holds the resolved request headers, including the `Authorization` header with the API key, as upstream does. **Store it as a secret.** An API key or headers that resolve asynchronously cannot cross the boundary, so `Serialize` throws `SerializationError`. The restored model sends the serialized headers. In `configure`:

- `ApiKey` replaces the serialized `Authorization` header.
- `Headers` drops all serialized headers. Include the credentials in them, or set `ApiKey`.
- A `BaseUrl` of another origin also drops all serialized headers, so saved credentials do not reach another server.

When the config holds headers, the restored model reads no environment variable for the key, unless `configure` sets `ApiKeyEnvironmentVariable`. A config without headers, from an earlier version, reads it as a new model does.

## Citations, phases and response metadata

A `url_citation` annotation of the output becomes a URL source (`GeneratedSource`, or `SourceStreamPart`) and a `Citation` of the text (`GeneratedText.Citations`, `TextEndStreamPart.Citations`). The `phase` of an assistant message (`commentary` or `final_answer`) is in the provider metadata of the text, and is sent back when you replay it. A refusal is returned as text with the `ContentFilter` finish reason.

The provider metadata of a result, and of the stream's `finish` part, holds the `responseId`, the `serviceTier`, and the `logprobs` when you request them with `TopLogprobs` or `Include`. Read the entries with `OpenResponsesProviderMetadata.From`, `OpenResponsesTextProviderMetadata.From`, `OpenResponsesReasoningProviderMetadata.From` and `OpenResponsesToolCallProviderMetadata.From`. Pass the provider name as the second argument.

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:open-responses-provider-options:start -->

| Operation | Option               | Description                                                                                                                                |
| --------- | -------------------- | ------------------------------------------------------------------------------------------------------------------------------------------ |
| language  | `reasoningEffort`    | Provider-native reasoning effort. The value is passed through to the endpoint and takes precedence over the top-level `reasoning` setting. |
| language  | `reasoningSummary`   | Controls reasoning summary output from the model. Valid values: 'concise', 'detailed', 'auto'.                                             |
| language  | `systemMessageMode`  | How system messages are sent: 'system', 'developer', or 'remove'. When omitted, system messages are joined into `instructions`.            |
| language  | `store`              | Whether to store the response for later retrieval.                                                                                         |
| language  | `include`            | Additional output to include, such as encrypted reasoning or output token logprobs.                                                        |
| language  | `previousResponseId` | The ID of the response to use as the prior turn for this request.                                                                          |
| language  | `metadata`           | Developer-defined metadata to store with the response.                                                                                     |
| language  | `parallelToolCalls`  | Whether the model may call multiple tools in parallel.                                                                                     |
| language  | `maxToolCalls`       | Maximum number of tool calls the model may make while generating the response.                                                             |
| language  | `safetyIdentifier`   | Stable end-user identifier for abuse detection.                                                                                            |
| language  | `promptCacheKey`     | Key used when reading from or writing to the prompt cache.                                                                                 |
| language  | `truncation`         | How input is truncated when it exceeds the context window: 'auto' or 'disabled'.                                                           |
| language  | `serviceTier`        | Service tier for the request: 'auto', 'default', 'flex', or 'priority'.                                                                    |
| language  | `topLogprobs`        | Number of most likely tokens to return at each position (0 to 20).                                                                         |
| language  | `textVerbosity`      | Verbosity of generated text output: 'low', 'medium', or 'high'.                                                                            |
| language  | `strictJsonSchema`   | Whether to use strict JSON schema validation for structured outputs and tools.                                                             |
| language  | `streamOptions`      | Options that control streamed response behavior, such as `includeObfuscation`.                                                             |

<!-- model-capabilities:open-responses-provider-options:end -->

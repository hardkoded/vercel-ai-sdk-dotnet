# Claude Platform on AWS

`AnthropicAwsProvider` in the `Vercel.AI.Anthropic` namespace creates the Claude Platform on AWS models. They use the Anthropic Messages API, so they take the Anthropic model ids and the `anthropic` provider options. See [Anthropic](anthropic.md) for the provider options and [Providers](providers.md) for authentication.

## Region

Set `AnthropicOptions.Region` or the `AWS_REGION` environment variable. There is no default region. A missing region throws `LoadSettingError`:

- Without a `BaseUrl`, the host is `https://aws-external-anthropic.{region}.api.aws/v1`, so the region is needed when the model is created. It must be a single DNS label.
- With a `BaseUrl`, an API key needs no region. SigV4 signing needs one for each signed request.

The same region signs the request. It wins over the `Region` of the credentials that `CredentialProvider` returns.

## Workspace ID

Set `AnthropicOptions.WorkspaceId` or the `ANTHROPIC_AWS_WORKSPACE_ID` environment variable. It is sent as the `anthropic-workspace-id` header on every request, also with a custom `BaseUrl`. A request without it throws `LoadSettingError`. An `anthropic-workspace-id` entry in `AnthropicOptions.Headers` replaces the header value.

## Request headers

`AnthropicOptions.Headers` are added to every request. Unlike the [Anthropic provider](anthropic.md#request-headers), the API key or auth token replaces a configured `x-api-key` or `Authorization` header.

A configured `user-agent`, from `AnthropicOptions.Headers` or from one call, keeps its value. `ai-sdk-anthropic-aws/<version>` and the runtime user agent are appended to it as each request is sent, so `CreateHeadersAsync` does not include them.

## Model capabilities

Use `AnthropicAwsModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Anthropic` to look up a model's declared capabilities and provider options, grouped by endpoint.

<!-- model-capabilities:anthropic-aws-language:start -->

| Model               | Image Input | Object Generation | Tool Usage | Tool Streaming | Computer Use                                                          | Web Search | Tool Search | Compaction |
| ------------------- | ----------- | ----------------- | ---------- | -------------- | --------------------------------------------------------------------- | ---------- | ----------- | ---------- |
| `claude-opus-5-6`   | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_toolset_20260801.                      | ✅          | ✅           | ✅          |
| `claude-opus-5-5`   | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_toolset_20260801.                      | ✅          | ✅           | ✅          |
| `claude-opus-5`     | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_20251124 or computer_toolset_20260801. | ✅          | ✅           | ✅          |
| `claude-sonnet-5-6` | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_toolset_20260801.                      | ✅          | ✅           | ✅          |
| `claude-sonnet-5-5` | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_toolset_20260801.                      | ✅          | ✅           | ✅          |
| `claude-sonnet-5`   | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_20251124 or computer_toolset_20260801. | ✅          | ✅           | ✅          |
| `claude-haiku-5-5`  | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_toolset_20260801.                      | ✅          | ✅           | ✅          |
| `claude-fable-5-2`  | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_toolset_20260801.                      | ✅          | ✅           | ✅          |
| `claude-fable-5-1`  | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_20251124 or computer_toolset_20260801. | ✅          | ✅           | ✅          |
| `claude-fable-5`    | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_20251124 or computer_toolset_20260801. | ✅          | ✅           | ✅          |
| `claude-opus-4-8`   | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_20251124 or computer_toolset_20260801. | ✅          | ✅           | ✅          |
| `claude-opus-4-7`   | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_20251124.                              | ✅          | ✅           | ✅          |
| `claude-opus-4-6`   | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_20251124.                              | ✅          | ✅           | ✅          |
| `claude-sonnet-4-6` | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_20251124.                              | ✅          | ✅           | ✅          |
| `claude-opus-4-5`   | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_20250124 or computer_20251124.         | ✅          | ✅           | ❌          |
| `claude-haiku-4-5`  | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_20250124.                              | ✅          | ✅           | ❌          |
| `claude-sonnet-4-5` | ✅           | ✅                 | ✅          | ✅              | Conditional: Requires computer_20250124.                              | ✅          | ✅           | ❌          |

<!-- model-capabilities:anthropic-aws-language:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:anthropic-aws-provider-options:start -->

| Operation | Option                          | Description                                        |
| --------- | ------------------------------- | -------------------------------------------------- |
| language  | `thread`                        | Create or continue a short-lived message thread.   |
| language  | `sendReasoning`                 | Whether to send reasoning to the model.            |
| language  | `includePings`                  | Include transient ping events in streams.          |
| language  | `midConversationSystemMessages` | Keep later system messages in the conversation.    |
| language  | `structuredOutputMode`          | How structured outputs are generated.              |
| language  | `thinking`                      | Extended thinking configuration.                   |
| language  | `disableParallelToolUse`        | Use at most one tool per response.                 |
| language  | `cacheControl`                  | Prompt cache control settings.                     |
| language  | `metadata`                      | Request metadata, such as a user ID.               |
| language  | `mcpServers`                    | MCP servers to use in the request.                 |
| language  | `container`                     | Container and Agent Skills configuration.          |
| language  | `toolStreaming`                 | Fine-grained streaming of tool inputs and outputs. |
| language  | `effort`                        | Effort spent on thinking, text, and tool calls.    |
| language  | `taskBudget`                    | Advisory token budget for an agentic task.         |
| language  | `speed`                         | Fast mode for faster output token speeds.          |
| language  | `serviceTier`                   | Service tier for the request.                      |
| language  | `inferenceGeo`                  | Where model inference runs.                        |
| language  | `fallbacks`                     | Server-side fallback models.                       |
| language  | `anthropicBeta`                 | Additional beta features to enable.                |
| language  | `safeguards`                    | Server-side safeguards to run.                     |
| language  | `compaction`                    | On-demand conversation summary.                    |
| language  | `contextManagement`             | Server-side context management.                    |

<!-- model-capabilities:anthropic-aws-provider-options:end -->

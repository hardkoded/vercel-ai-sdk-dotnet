// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Anthropic;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests;

/// <summary>Vertex, Anthropic, MaaS, and xAI request targets.</summary>
public sealed class GoogleVertexTests
{
    private const string AnthropicTests =
        "packages/google-vertex/src/anthropic/google-vertex-anthropic-provider.test.ts::google-vertex-anthropic-provider::";
    private const string AnthropicNodeTests =
        "packages/google-vertex/src/anthropic/google-vertex-anthropic-provider-node.test.ts::google-vertex-anthropic-provider-node::";
    private const string AnthropicEdgeTests =
        "packages/google-vertex/src/anthropic/edge/google-vertex-anthropic-provider-edge.test.ts::google-vertex-anthropic-provider-edge::";
    private const string VertexNodeTests =
        "packages/google-vertex/src/google-vertex-provider.test.ts::google-vertex-provider::";
    private const string VertexEdgeTests =
        "packages/google-vertex/src/edge/google-vertex-provider-edge.test.ts::google-vertex-provider-edge::";
    private const string MaasTests =
        "packages/google-vertex/src/maas/google-vertex-maas-provider.test.ts::google-vertex-maas-provider::";
    private const string MaasNodeTests =
        "packages/google-vertex/src/maas/google-vertex-maas-provider-node.test.ts::google-vertex-maas-provider-node::";
    private const string MaasEdgeTests =
        "packages/google-vertex/src/maas/edge/google-vertex-maas-provider-edge.test.ts::google-vertex-maas-provider-edge::";
    private const string ChatResponse =
        "{\"id\":\"chatcmpl-1\",\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"ok\"},\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":1,\"completion_tokens\":1}}";
    private const string AnthropicResponse =
        "{\"type\":\"message\",\"id\":\"msg_1\",\"content\":[{\"type\":\"text\",\"text\":\"ok\"}],\"stop_reason\":\"end_turn\",\"usage\":{\"input_tokens\":1,\"output_tokens\":1}}";

    [Fact]
    [UpstreamTest(
        AnthropicTests + "should create a language model with default settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_Anthropic_requests_to_rawPredict_without_native_structured_output_or_strict_tools()
    {
        var handler = new RecordingHandler { ResponseText = AnthropicResponse };
        var provider = GoogleVertexAnthropicProvider.Create(
            new GoogleVertexAnthropicOptions
            {
                Project = "test-project",
                Location = "test-location",
            },
            handler
        );
        var model = Assert.IsType<AnthropicLanguageModel>(
            provider.LanguageModel("claude-sonnet-4-5@20250929")
        );
        Assert.Equal("googleVertex.anthropic.messages", model.Provider);

        var options = GoogleTestSupport.Hello();
        options.JsonSchema = GoogleTestSupport.Element(
            "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"}}}"
        );
        options.Tools = new[]
        {
            GoogleTestSupport.Function("lookup", "{\"type\":\"object\"}", strict: true),
        };
        await model.DoGenerateAsync(options, CancellationToken.None).ConfigureAwait(false);

        Assert.Equal(
            "https://test-location-aiplatform.googleapis.com/v1/projects/test-project/locations/test-location/publishers/anthropic/models/claude-sonnet-4-5@20250929:rawPredict",
            handler.Uris[0]
        );
        Assert.Equal(
            "https://test-location-aiplatform.googleapis.com/v1/projects/test-project/locations/test-location/publishers/anthropic/models/claude-sonnet-4-5@20250929:streamRawPredict",
            provider.PredictUrl("claude-sonnet-4-5@20250929", streaming: true)
        );
        var body = JsonNode.Parse(handler.Body)!.AsObject();
        Assert.False(body.ContainsKey("model"));
        Assert.Equal("vertex-2023-10-16", body["anthropic_version"]!.GetValue<string>());
        Assert.False(body.ContainsKey("output_config"));
        var tools = body["tools"]!.AsArray();
        Assert.Contains(tools, tool => tool!["name"]!.GetValue<string>() == "json");
        Assert.All(tools, tool => Assert.False(tool!.AsObject().ContainsKey("strict")));
    }

    [Fact]
    [UpstreamTest(
        AnthropicTests + "should throw an error when using new keyword",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rejects_the_new_keyword_for_Anthropic_models()
    {
        var error = Assert.Throws<InvalidOperationException>(() =>
            AnthropicOnVertex("test-project", "global").New("test-model-id")
        );
        Assert.Equal(
            "The Anthropic model function cannot be called with the new keyword.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        AnthropicTests + "should use correct URL for global location",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Uses_the_global_Anthropic_publisher_url()
    {
        Assert.Equal(
            "https://aiplatform.googleapis.com/v1/projects/test-project/locations/global/publishers/anthropic/models",
            AnthropicOnVertex("test-project", "global").BaseUrl
        );
    }

    [Fact]
    [UpstreamTest(
        AnthropicTests + "should use region-prefixed URL for non-global locations",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Prefixes_the_Anthropic_host_with_the_region()
    {
        Assert.Equal(
            "https://us-central1-aiplatform.googleapis.com/v1/projects/test-project/locations/us-central1/publishers/anthropic/models",
            AnthropicOnVertex("test-project", "us-central1").BaseUrl
        );
    }

    [Fact]
    [UpstreamTest(
        AnthropicTests + "should use multi-region URL for eu location",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Uses_the_eu_Anthropic_host()
    {
        Assert.Equal(
            "https://aiplatform.eu.rep.googleapis.com/v1/projects/test-project/locations/eu/publishers/anthropic/models",
            AnthropicOnVertex("test-project", "eu").BaseUrl
        );
    }

    [Fact]
    [UpstreamTest(
        AnthropicTests + "should use multi-region URL for us location",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Uses_the_us_Anthropic_host()
    {
        Assert.Equal(
            "https://aiplatform.us.rep.googleapis.com/v1/projects/test-project/locations/us/publishers/anthropic/models",
            AnthropicOnVertex("test-project", "us").BaseUrl
        );
    }

    [Fact]
    [UpstreamTest(
        AnthropicTests + "should pass baseURL to the model when created",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_a_custom_Anthropic_base_url()
    {
        var handler = new RecordingHandler { ResponseText = AnthropicResponse };
        var provider = GoogleVertexAnthropicProvider.Create(
            new GoogleVertexAnthropicOptions
            {
                Project = "p",
                Location = "global",
                BaseUrl = "https://custom-url.com",
            },
            handler
        );
        await provider
            .LanguageModel("test-model-id")
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("https://custom-url.com/test-model-id:rawPredict", handler.Uris[0]);
    }

    [Fact]
    [UpstreamTest(
        AnthropicTests + "should throw NoSuchModelError for textEmbeddingModel",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rejects_Anthropic_embedding_models()
    {
        var error = Assert.Throws<AiSdkException>(() =>
            AnthropicOnVertex("p", "global").EmbeddingModel("text")
        );
        Assert.Contains("google.vertex.anthropic", error.Message);
    }

    [Fact]
    [UpstreamTest(
        AnthropicTests + "should include googleVertexAnthropicTools (subset of anthropicTools)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Lists_the_Anthropic_tools_that_Vertex_accepts()
    {
        Assert.Equal(
            new[]
            {
                "anthropic.bash_20241022",
                "anthropic.bash_20250124",
                "anthropic.text_editor_20241022",
                "anthropic.text_editor_20250124",
                "anthropic.text_editor_20250429",
                "anthropic.text_editor_20250728",
                "anthropic.computer_20241022",
                "anthropic.web_search_20250305",
                "anthropic.tool_search_regex_20251119",
                "anthropic.tool_search_bm25_20251119",
            },
            GoogleVertexAnthropicProvider.Tools
        );
        Assert.DoesNotContain(
            "anthropic.code_execution_20250825",
            GoogleVertexAnthropicProvider.Tools
        );
        Assert.DoesNotContain(
            "anthropic.code_execution_20260120",
            GoogleVertexAnthropicProvider.Tools
        );
    }

    [Fact]
    [UpstreamTest(
        AnthropicTests + "should pass custom headers to the model constructor",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_custom_Anthropic_headers()
    {
        var handler = new RecordingHandler { ResponseText = AnthropicResponse };
        var options = new GoogleVertexAnthropicOptions { Project = "p", Location = "global" };
        options.Headers["Custom-Header"] = "custom-value";
        await GoogleVertexAnthropicProvider
            .Create(options, handler)
            .LanguageModel("test-model-id")
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("custom-value", handler.RequestHeaders["Custom-Header"]);
        Assert.False(handler.RequestHeaders.ContainsKey("Authorization"));
        Assert.False(handler.RequestHeaders.ContainsKey("x-api-key"));
    }

    [Fact]
    [UpstreamTest(
        AnthropicTests
            + "should create a Google Vertex Anthropic provider instance with custom settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Creates_an_Anthropic_provider_with_custom_settings()
    {
        var options = new GoogleVertexAnthropicOptions
        {
            Project = "custom-project",
            Location = "custom-location",
            BaseUrl = "https://custom.base.url",
        };
        options.Headers["Custom-Header"] = "value";
        var provider = GoogleVertexAnthropicProvider.Create(options);
        Assert.Equal("custom-project", provider.Project);
        Assert.Equal("custom-location", provider.Location);
        Assert.Equal("https://custom.base.url", provider.BaseUrl);
        Assert.Equal("value", provider.Options.Headers["Custom-Header"]);
        Assert.NotNull(provider.LanguageModel("test-model-id"));
    }

    [Fact]
    [UpstreamTest(
        AnthropicTests + "should not support URL sources to force base64 conversion",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Accepts_no_Anthropic_URL_sources()
    {
        var model = Assert.IsType<AnthropicLanguageModel>(
            AnthropicOnVertex("p", "global").LanguageModel("test-model-id")
        );
        Assert.Empty(model.SupportedUrls);
        Assert.False(model.SupportsUrl("image/*", "https://example.com/image.png"));
    }

    [Theory]
    [InlineData("claude-opus-4-5@20251101", true)]
    [InlineData("claude-sonnet-4-5@20250929", true)]
    [InlineData("claude-haiku-4-5@20251001", true)]
    [InlineData("claude-sonnet-4-6", true)]
    [InlineData("claude-opus-4-8", true)]
    [InlineData("claude-opus-5", true)]
    [InlineData("claude-opus-5-5", true)]
    [InlineData("claude-fable-5-1", true)]
    [InlineData("claude-sonnet-6", true)]
    [InlineData("claude-sonnet-5", true)]
    [InlineData("claude-sonnet-5-5", true)]
    [InlineData("claude-haiku-5-5", true)]
    [InlineData("claude-fable-5", true)]
    [InlineData("claude-sonnet-4-5-20250929", false)]
    [InlineData("claude-3-5-sonnet-v2@20241022", false)]
    [InlineData("claude-opus-4-1@20250805", false)]
    [InlineData("claude-opus-4@20250514", false)]
    [InlineData("claude-sonnet-4@20250514", false)]
    [InlineData("claude-3-7-sonnet@20250219", false)]
    [InlineData("custom-deployment", false)]
    [UpstreamTest(
        AnthropicTests + "should gate the native-output opt-in by Vertex model support: %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4b8f00efff97de78e52667359aa33267a1036c46"
    )]
    public void Gates_the_native_output_opt_in_by_Vertex_model_support(
        string modelId,
        bool supported
    )
    {
        var provider = GoogleVertexAnthropicProvider.Create(
            new GoogleVertexAnthropicOptions
            {
                Project = "p",
                Location = "global",
                SupportsNativeStructuredOutput = true,
            },
            new RecordingHandler()
        );

        Assert.Equal(supported, provider.SupportsNativeStructuredOutputFor(modelId));
        Assert.False(provider.SupportsStrictTools);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(false)]
    [UpstreamTest(
        AnthropicTests + "should keep native output disabled without an opt-in (%s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4b8f00efff97de78e52667359aa33267a1036c46"
    )]
    public void Keeps_native_output_disabled_without_an_opt_in(bool? supportsNativeStructuredOutput)
    {
        var options = new GoogleVertexAnthropicOptions { Project = "p", Location = "global" };
        if (supportsNativeStructuredOutput != null)
        {
            options.SupportsNativeStructuredOutput = supportsNativeStructuredOutput.Value;
        }

        var provider = GoogleVertexAnthropicProvider.Create(options, new RecordingHandler());

        Assert.False(provider.SupportsNativeStructuredOutputFor("claude-sonnet-4-6"));
    }

    [Fact]
    [UpstreamTest(
        AnthropicTests
            + "should support combining tools with structured outputs (inherited from Anthropic)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Creates_Anthropic_Messages_models()
    {
        var model = Assert.IsType<AnthropicLanguageModel>(
            AnthropicOnVertex("test-project", "us-east5")
                .LanguageModel("claude-3-5-sonnet-v2@20241022")
        );
        Assert.Equal("claude-3-5-sonnet-v2@20241022", model.ModelId);
        Assert.Equal("googleVertex.anthropic.messages", model.Provider);
    }

    [Fact]
    [UpstreamTest(
        AnthropicNodeTests + "uses custom generateAuthToken when provided and skips the default",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        AnthropicEdgeTests + "uses custom generateAuthToken when provided and skips the default",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_the_generated_Anthropic_bearer_token()
    {
        var handler = new RecordingHandler { ResponseText = AnthropicResponse };
        var calls = 0;
        await AnthropicWithToken(handler, _ =>
            {
                calls++;
                return Task.FromResult("custom-token");
            })
            .ConfigureAwait(false);
        Assert.Equal("Bearer custom-token", handler.RequestHeaders["Authorization"]);
        Assert.Equal(1, calls);
    }

    [Fact]
    [UpstreamTest(
        AnthropicNodeTests + "merges custom generateAuthToken with user-provided headers",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        AnthropicEdgeTests + "merges custom generateAuthToken with user-provided headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Merges_the_generated_Anthropic_token_with_custom_headers()
    {
        var handler = new RecordingHandler { ResponseText = AnthropicResponse };
        await AnthropicWithToken(
                handler,
                _ => Task.FromResult("custom-token"),
                new Dictionary<string, string?> { ["Custom-Header"] = "custom-value" }
            )
            .ConfigureAwait(false);
        Assert.Equal("Bearer custom-token", handler.RequestHeaders["Authorization"]);
        Assert.Equal("custom-value", handler.RequestHeaders["Custom-Header"]);
    }

    [Fact]
    [UpstreamTest(
        AnthropicNodeTests + "invokes custom generateAuthToken on each headers resolution",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        AnthropicEdgeTests + "invokes custom generateAuthToken on each headers resolution",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Generates_an_Anthropic_token_for_each_request()
    {
        var handler = new RecordingHandler { ResponseText = AnthropicResponse };
        var calls = 0;
        var options = new GoogleVertexAnthropicOptions
        {
            Project = "test-project",
            Location = "global",
            GenerateAuthToken = _ => Task.FromResult("token-" + ++calls),
        };
        var model = GoogleVertexAnthropicProvider
            .Create(options, handler)
            .LanguageModel("test-model-id");
        await model
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("Bearer token-1", handler.RequestHeaders["Authorization"]);
        await model
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("Bearer token-2", handler.RequestHeaders["Authorization"]);
        Assert.Equal(2, calls);
    }

    [Fact]
    [UpstreamTest(
        AnthropicNodeTests + "propagates errors thrown from custom generateAuthToken",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        AnthropicEdgeTests + "propagates errors thrown from custom generateAuthToken",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Propagates_Anthropic_token_errors()
    {
        var handler = new RecordingHandler { ResponseText = AnthropicResponse };
        var error = await Assert
            .ThrowsAsync<InvalidOperationException>(() =>
                AnthropicWithToken(handler, _ =>
                    throw new InvalidOperationException("token mint failed")
                )
            )
            .ConfigureAwait(false);
        Assert.Equal("token mint failed", error.Message);
        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    [UpstreamTest(
        AnthropicNodeTests + "user-provided Authorization in headers overrides the generated token",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        AnthropicEdgeTests + "user-provided Authorization in headers overrides the generated token",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_a_caller_supplied_Anthropic_authorization_header()
    {
        var handler = new RecordingHandler { ResponseText = AnthropicResponse };
        await AnthropicWithToken(
                handler,
                _ => Task.FromResult("custom-token"),
                new Dictionary<string, string?> { ["Authorization"] = "Bearer user-override" }
            )
            .ConfigureAwait(false);
        Assert.Equal("Bearer user-override", handler.RequestHeaders["Authorization"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/maas/google-vertex-maas-provider.test.ts::google-vertex-maas-provider::should not call createOpenAICompatible at provider creation time",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Does_not_create_the_MaaS_client_until_a_model_is_requested()
    {
        var provider = new GoogleVertexMaasProvider("test-project", "global");
        Assert.False(provider.ClientCreated);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/maas/google-vertex-maas-provider.test.ts::google-vertex-maas-provider::should create a provider with correct base URL for global location",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Uses_the_global_MaaS_url()
    {
        Assert.Equal(
            "https://aiplatform.googleapis.com/v1/projects/test-project/locations/global/endpoints/openapi",
            new GoogleVertexMaasProvider("test-project", "global").BaseUrl
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/maas/google-vertex-maas-provider.test.ts::google-vertex-maas-provider::should create a provider with correct base URL for regional location",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Uses_a_regional_MaaS_url()
    {
        Assert.Equal(
            "https://us-central1-aiplatform.googleapis.com/v1/projects/test-project/locations/us-central1/endpoints/openapi",
            new GoogleVertexMaasProvider("test-project", "us-central1").BaseUrl
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/maas/google-vertex-maas-provider.test.ts::google-vertex-maas-provider::should create a provider with correct base URL for multi-region location",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Uses_a_multi_region_MaaS_url()
    {
        Assert.Equal(
            "https://aiplatform.us.rep.googleapis.com/v1/projects/test-project/locations/us/endpoints/openapi",
            new GoogleVertexMaasProvider("test-project", "us").BaseUrl
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/maas/google-vertex-maas-provider.test.ts::google-vertex-maas-provider::should default to global location when not specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Defaults_MaaS_to_the_global_location()
    {
        var provider = new GoogleVertexMaasProvider("test-project", null);
        Assert.Equal("global", provider.Location);
        Assert.Contains("/locations/global/", provider.BaseUrl);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/maas/google-vertex-maas-provider.test.ts::google-vertex-maas-provider::should use custom baseURL when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Uses_a_custom_MaaS_base_url()
    {
        Assert.Equal(
            "https://example.com/maas",
            new GoogleVertexMaasProvider("p", "global", "https://example.com/maas/").BaseUrl
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/maas/google-vertex-maas-provider.test.ts::google-vertex-maas-provider::should construct correct URL with trailing slash removed from baseURL",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Trims_a_trailing_slash_from_the_MaaS_base_url()
    {
        Assert.Equal(
            "https://example.com/maas",
            GoogleVertexEndpoints.MaasBaseUrl("p", "global", "https://example.com/maas/")
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/maas/google-vertex-maas-provider.test.ts::google-vertex-maas-provider::should construct correct URL when baseURL is empty string",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rebuilds_the_MaaS_url_when_the_base_url_is_empty()
    {
        Assert.Equal(
            "https://aiplatform.googleapis.com/v1/projects/test-project/locations/global/endpoints/openapi",
            GoogleVertexEndpoints.MaasBaseUrl("test-project", "global", "")
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/maas/google-vertex-maas-provider.test.ts::google-vertex-maas-provider::should cache the provider after first access",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Caches_the_MaaS_client_after_the_first_model()
    {
        var provider = new GoogleVertexMaasProvider("test-project", "global");
        provider.LanguageModel("meta/llama-3.1-8b-instruct-maas");
        Assert.True(provider.ClientCreated);
        provider.LanguageModel("meta/llama-3.1-8b-instruct-maas");
        Assert.True(provider.ClientCreated);
    }

    [Fact]
    [UpstreamTest(
        "packages/google-vertex/src/maas/google-vertex-maas-provider.test.ts::google-vertex-maas-provider::should default Llama 4 max tokens without overriding explicit or other model settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Defaults_Llama_4_max_tokens_only_when_unset()
    {
        var llama = GoogleVertexMaasProvider.TransformBody(
            "meta/llama-4-scout-17b-16e-instruct-maas",
            new JsonObject { ["model"] = "meta/llama-4-scout-17b-16e-instruct-maas" }
        );
        Assert.Equal(8192, llama["max_tokens"]!.GetValue<int>());
        var explicitTokens = GoogleVertexMaasProvider.TransformBody(
            "meta/llama-4-scout-17b-16e-instruct-maas",
            new JsonObject { ["max_tokens"] = 10 }
        );
        Assert.Equal(10, explicitTokens["max_tokens"]!.GetValue<int>());
        var other = GoogleVertexMaasProvider.TransformBody(
            "meta/llama-3.1-8b-instruct-maas",
            new JsonObject()
        );
        Assert.False(other.ContainsKey("max_tokens"));
    }

    [Fact]
    public async Task Sends_the_generated_Vertex_bearer_token()
    {
        var handler = new RecordingHandler();
        var calls = 0;
        var options = new VertexOptions
        {
            Project = "test-project",
            GenerateAuthToken = _ => Task.FromResult("mock-auth-token-" + ++calls),
        };
        await GoogleVertexProvider
            .Create(options, handler)
            .LanguageModel("gemini-2.5-flash")
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("Bearer mock-auth-token-1", handler.RequestHeaders["Authorization"]);
        Assert.False(handler.RequestHeaders.ContainsKey("x-goog-api-key"));
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task Sends_custom_Vertex_headers_with_the_generated_token()
    {
        var handler = new RecordingHandler();
        var options = new VertexOptions
        {
            Project = "test-project",
            GenerateAuthToken = _ => Task.FromResult("mock-auth-token"),
        };
        options.Headers["Custom-Header"] = "custom-value";
        await GoogleVertexProvider
            .Create(options, handler)
            .LanguageModel("gemini-2.5-flash")
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("Bearer mock-auth-token", handler.RequestHeaders["Authorization"]);
        Assert.Equal("custom-value", handler.RequestHeaders["Custom-Header"]);
    }

    [Fact]
    [UpstreamTest(
        VertexNodeTests + "should pass options through to base provider when apiKey is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        VertexEdgeTests + "should pass options through to base provider when apiKey is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_the_Vertex_api_key_instead_of_the_token_generator()
    {
        var handler = new RecordingHandler();
        var calls = 0;
        var options = new VertexOptions
        {
            Project = "test-project",
            ApiKey = "test-api-key",
            UpstreamRoutes = true,
            GenerateAuthToken = _ => Task.FromResult("token-" + ++calls),
        };
        await GoogleVertexProvider
            .Create(options, handler)
            .LanguageModel("gemini-2.5-flash")
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("test-api-key", handler.RequestHeaders["x-goog-api-key"]);
        Assert.False(handler.RequestHeaders.ContainsKey("Authorization"));
        Assert.Equal(0, calls);
    }

    [Fact]
    [UpstreamTest(
        MaasNodeTests + "should create provider with auth wrapper",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        MaasNodeTests + "should generate auth token and add to request headers",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        MaasEdgeTests + "should create provider with auth wrapper",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        MaasEdgeTests + "should generate auth token and add to request headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_the_generated_token_to_partner_endpoints()
    {
        var handler = new RecordingHandler { ResponseText = ChatResponse };
        var calls = 0;
        var options = new GoogleVertexPartnerOptions
        {
            Project = "test-project",
            GenerateAuthToken = _ => Task.FromResult("mock-auth-token-" + ++calls),
        };
        await Partner(options, handler)
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal(
            "https://aiplatform.googleapis.com/v1/projects/test-project/locations/global/endpoints/openapi/chat/completions",
            handler.Uris.Single()
        );
        Assert.Equal("Bearer mock-auth-token-1", handler.RequestHeaders["Authorization"]);
        Assert.StartsWith("application/json", handler.RequestHeaders["Content-Type"]);
        Assert.Equal(1, calls);
    }

    [Fact]
    [UpstreamTest(
        MaasNodeTests + "should merge custom headers with auth header",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        MaasEdgeTests + "should merge custom headers with auth header",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Merges_custom_headers_with_the_partner_token()
    {
        var handler = new RecordingHandler { ResponseText = ChatResponse };
        var options = new GoogleVertexPartnerOptions
        {
            Project = "test-project",
            GenerateAuthToken = _ => Task.FromResult("mock-auth-token"),
        };
        options.Headers["X-Custom"] = "header-value";
        options.Headers["Authorization"] = "Bearer user-value";
        await Partner(options, handler)
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("header-value", handler.RequestHeaders["X-Custom"]);
        Assert.Equal("Bearer mock-auth-token", handler.RequestHeaders["Authorization"]);
        Assert.StartsWith("application/json", handler.RequestHeaders["Content-Type"]);
    }

    [Fact]
    [UpstreamTest(
        MaasTests + "should pass custom fetch to openai-compatible provider",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        MaasNodeTests + "should use custom fetch when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        MaasEdgeTests + "should use custom fetch when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_partner_requests_through_the_custom_handler()
    {
        var handler = new RecordingHandler { ResponseText = ChatResponse };
        var options = new GoogleVertexPartnerOptions
        {
            Project = "test-project",
            GenerateAuthToken = _ => Task.FromResult("mock-auth-token"),
        };
        var result = await Partner(options, handler)
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal(1, handler.Calls);
        Assert.Equal("Bearer mock-auth-token", handler.RequestHeaders["Authorization"]);
        Assert.NotEmpty(result.Content);
    }

    [Fact]
    [UpstreamTest(
        MaasNodeTests + "should preserve headers from init parameter",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        MaasEdgeTests + "should preserve headers from init parameter",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_call_headers_on_MaaS_requests()
    {
        var handler = new RecordingHandler { ResponseText = ChatResponse };
        var options = new GoogleVertexPartnerOptions
        {
            Project = "test-project",
            GenerateAuthToken = _ => Task.FromResult("mock-auth-token"),
        };
        var call = GoogleTestSupport.Hello();
        call.Headers = new Dictionary<string, string?>
        {
            ["User-Agent"] = "test-agent",
            ["X-Request-ID"] = "test-id",
        };
        await Partner(options, handler)
            .DoGenerateAsync(call, CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal("test-agent", handler.RequestHeaders["User-Agent"]);
        Assert.Equal("test-id", handler.RequestHeaders["X-Request-ID"]);
        Assert.Equal("Bearer mock-auth-token", handler.RequestHeaders["Authorization"]);
    }

    [Fact]
    public void Rejects_locations_that_would_rewrite_the_host()
    {
        Assert.Throws<ArgumentException>(() =>
            GoogleVertexEndpoints.RequireLabel("us.central1", "location")
        );
        Assert.Throws<ArgumentException>(() =>
            GoogleVertexEndpoints.RequireLabel("bad\nlabel", "location")
        );
        var handler = new RecordingHandler();
        Assert.Throws<ArgumentException>(() =>
            GoogleVertexProvider.Create(
                new VertexOptions { Project = "p", Region = "us.central1" },
                handler
            )
        );
        Assert.Equal(0, handler.Calls);
    }

    private static GoogleVertexAnthropicProvider AnthropicOnVertex(string project, string location)
    {
        return GoogleVertexAnthropicProvider.Create(
            new GoogleVertexAnthropicOptions { Project = project, Location = location },
            new RecordingHandler()
        );
    }

    private static Task<LanguageModelGenerateResult> AnthropicWithToken(
        RecordingHandler handler,
        Func<CancellationToken, Task<string>> token,
        IReadOnlyDictionary<string, string?>? headers = null
    )
    {
        var options = new GoogleVertexAnthropicOptions
        {
            Project = "test-project",
            Location = "global",
            GenerateAuthToken = token,
        };
        foreach (var pair in headers ?? new Dictionary<string, string?>())
        {
            options.Headers[pair.Key] = pair.Value;
        }

        return GoogleVertexAnthropicProvider
            .Create(options, handler)
            .LanguageModel("test-model-id")
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);
    }

    private static ILanguageModel Partner(
        GoogleVertexPartnerOptions options,
        RecordingHandler handler
    )
    {
        return new GoogleVertexMaasProvider(options, handler).LanguageModel(
            "meta/llama-3.1-8b-instruct-maas"
        );
    }

    private static GoogleVertexProvider Upstream(
        string project,
        string location,
        RecordingHandler? handler = null
    )
    {
        return GoogleVertexProvider.Create(
            new VertexOptions
            {
                Project = project,
                Region = location,
                UpstreamRoutes = true,
            },
            handler ?? new RecordingHandler()
        );
    }
}

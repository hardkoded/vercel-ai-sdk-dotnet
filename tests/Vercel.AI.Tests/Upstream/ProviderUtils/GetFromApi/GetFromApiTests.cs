// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.ProviderUtils.ApiFetchMock;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.GetFromApi;

/// <summary>Port of <c>get-from-api.test.ts</c> &gt; <c>getFromApi</c>.</summary>
[Collection("ApiCallGlobals")]
public sealed class GetFromApiTests
{
    private const string Prefix = "packages/provider-utils/src/get-from-api.test.ts::getFromApi::";

    private static readonly MockValue MockSuccessResponse = new("test", 123);

    private static Task<JsonResponseHandlerResult<MockValue>> Get(
        FetchFunction? fetch,
        IReadOnlyDictionary<string, string?>? headers = null,
        CancellationToken abortSignal = default
    )
    {
        return Vercel.AI.ProviderUtils.GetFromApi.GetFromApiAsync(
            "https://api.test.com/data",
            ResponseHandlers.CreateJsonResponseHandler(ValidateMockValue),
            ResponseHandlers.CreateStatusCodeErrorResponseHandler(),
            headers,
            abortSignal,
            fetch,
            validateUrl: false
        );
    }

    private static string ExpectedUserAgent =>
        "ai-sdk-provider-utils/" + Vercel.AI.Operations.AiSdkVersion.Version + " test-env";

    private static async Task WithTestRuntime(Func<Task> test)
    {
        var original = ApiCall.GetRuntimeEnvironmentUserAgent;
        ApiCall.GetRuntimeEnvironmentUserAgent = () => "test-env";
        try
        {
            await test();
        }
        finally
        {
            ApiCall.GetRuntimeEnvironmentUserAgent = original;
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should successfully fetch and parse data",
        Coverage = UpstreamCoverage.Covered
    )]
    public Task Should_successfully_fetch_and_parse_data() =>
        WithTestRuntime(async () =>
        {
            var mock = new ApiFetchMock(Json(MockSuccessResponse));

            var result = await Get(
                mock.Fetch,
                new Dictionary<string, string?> { ["Authorization"] = "Bearer test" }
            );

            Assert.Equal(MockSuccessResponse, result.Value);
            var call = Assert.Single(mock.Calls);
            Assert.Equal("https://api.test.com/data", call.Url);
            Assert.Equal("GET", call.Init.Method);
            Assert.Equal(
                new Dictionary<string, string>
                {
                    ["authorization"] = "Bearer test",
                    ["user-agent"] = ExpectedUserAgent,
                },
                call.Init.Headers
            );
        });

    [Fact]
    [UpstreamTest(Prefix + "should handle API errors", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_handle_API_errors()
    {
        var mock = new ApiFetchMock(Json(new { error = "Not Found" }, 404));

        await Assert.ThrowsAsync<ApiException>(() => Get(mock.Fetch));
    }

    [Fact]
    [UpstreamTest(Prefix + "should handle network errors", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_handle_network_errors()
    {
        FetchFunction fetch = (_, _) =>
            throw new HttpRequestException("fetch failed", new Exception("Failed to connect"));

        var error = await Assert.ThrowsAnyAsync<Exception>(() => Get(fetch));

        Assert.Contains("Cannot connect to API: Failed to connect", error.Message);
    }

    [Fact]
    [UpstreamTest(Prefix + "should handle abort signals", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_handle_abort_signals()
    {
        using var abortController = new CancellationTokenSource();
        FetchFunction fetch = (_, _) =>
        {
            abortController.Cancel();
            throw new OperationCanceledException("Aborted");
        };

        var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Get(fetch, abortSignal: abortController.Token)
        );

        Assert.Contains("Aborted", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should remove undefined header entries",
        Coverage = UpstreamCoverage.Covered
    )]
    public Task Should_remove_undefined_header_entries() =>
        WithTestRuntime(async () =>
        {
            var mock = new ApiFetchMock(Json(MockSuccessResponse));

            await Get(
                mock.Fetch,
                new Dictionary<string, string?>
                {
                    ["Authorization"] = "Bearer test",
                    ["X-Custom-Header"] = null,
                }
            );

            Assert.Equal(
                new Dictionary<string, string>
                {
                    ["authorization"] = "Bearer test",
                    ["user-agent"] = ExpectedUserAgent,
                },
                Assert.Single(mock.Calls).Init.Headers
            );
        });

    [Fact]
    [UpstreamTest(
        Prefix + "should handle errors in response handlers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_errors_in_response_handlers()
    {
        var mock = new ApiFetchMock(Text("invalid json"));

        await Assert.ThrowsAsync<ApiException>(() => Get(mock.Fetch));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use default fetch when not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_default_fetch_when_not_provided()
    {
        var mock = new ApiFetchMock(Json(MockSuccessResponse));
        FetchFunctions.GlobalFetch = mock.Fetch;
        try
        {
            await Get(null);

            Assert.NotEmpty(mock.Calls);
        }
        finally
        {
            FetchFunctions.GlobalFetch = null;
        }
    }
}

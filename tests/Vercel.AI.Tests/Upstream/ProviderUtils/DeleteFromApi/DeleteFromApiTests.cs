// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.ProviderUtils.ApiFetchMock;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.DeleteFromApi;

/// <summary>Port of <c>delete-from-api.test.ts</c> &gt; <c>deleteFromApi</c>.</summary>
public sealed class DeleteFromApiTests
{
    private const string Prefix =
        "packages/provider-utils/src/delete-from-api.test.ts::deleteFromApi::";

    private sealed record DeleteResponse(string Id, bool Deleted);

    private static DeleteResponse Validate(object? value)
    {
        if (
            value is Dictionary<string, object?> map
            && map.TryGetValue("id", out var id)
            && id is string text
            && map.TryGetValue("deleted", out var deleted)
            && deleted is bool flag
        )
        {
            return new DeleteResponse(text, flag);
        }

        throw new InvalidOperationException("Invalid response");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends a DELETE request and parses the response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_a_DELETE_request_and_parses_the_response()
    {
        var mock = new ApiFetchMock(Json(new { id = "file-123", deleted = true }));

        var result = await Vercel.AI.ProviderUtils.DeleteFromApi.DeleteFromApiAsync(
            "https://api.test.com/files/file-123",
            ResponseHandlers.CreateJsonResponseHandler(Validate),
            ResponseHandlers.CreateStatusCodeErrorResponseHandler(),
            new Dictionary<string, string?> { ["Authorization"] = "Bearer test" },
            fetch: mock.Fetch
        );

        Assert.Equal(new DeleteResponse("file-123", true), result.Value);
        var (url, init) = Assert.Single(mock.Calls);
        Assert.Equal("https://api.test.com/files/file-123", url);
        Assert.Equal("DELETE", init.Method);
        Assert.Equal("Bearer test", init.Headers["authorization"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws an APICallError for a failed response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Throws_an_APICallError_for_a_failed_response()
    {
        var mock = new ApiFetchMock(Text("not found", 404, reason: "Not Found"));

        await Assert.ThrowsAsync<ApiException>(() =>
            Vercel.AI.ProviderUtils.DeleteFromApi.DeleteFromApiAsync(
                "https://api.test.com/files/file-missing",
                ResponseHandlers.CreateJsonResponseHandler(Validate),
                ResponseHandlers.CreateStatusCodeErrorResponseHandler(),
                fetch: mock.Fetch
            )
        );
    }
}

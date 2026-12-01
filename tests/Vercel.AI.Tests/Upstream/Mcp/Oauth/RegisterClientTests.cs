// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

public sealed class RegisterClientTests
{
    private const string P = "packages/mcp/src/tool/oauth.test.ts::registerClient::";

    private const string ValidClientInfoJson =
        "{\"client_id\":\"client123\",\"client_secret\":\"secret123\",\"client_id_issued_at\":1612137600,\"client_secret_expires_at\":1612224000,\"redirect_uris\":[\"http://localhost:3000/callback\"],\"client_name\":\"Test Client\"}";

    private static OAuthClientMetadata ValidClientMetadata() =>
        new OAuthClientMetadata
        {
            RedirectUris = ["http://localhost:3000/callback"],
            ClientName = "Test Client",
        };

    private static Task<OAuthClientInformationFull> Register(
        DownloadFetch? fetchFn,
        OAuthClientMetadata clientMetadata,
        AuthorizationServerMetadata? metadata = null,
        string serverUrl = "https://auth.example.com"
    ) => OAuth.RegisterClientAsync(serverUrl, clientMetadata, metadata, fetchFn);

    [Fact]
    [UpstreamTest(
        P + "registers client and returns client information",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RegistersClientAndReturnsClientInformation()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidClientInfoJson))
        );

        var clientInfo = await Register(fetchFn, ValidClientMetadata());

        Assert.True(
            JsonNode.DeepEquals(OAuthTestHelpers.Obj(ValidClientInfoJson), clientInfo.ToJson())
        );
        var call = fetchFn.Calls[0];
        Assert.Equal("https://auth.example.com/register", call.Url);
        Assert.Equal("POST", call.Method);
        Assert.Equal("error", call.Request.Redirect);
        var header = Assert.Single(call.Request.Headers.Entries());
        Assert.Equal("content-type", header.Key.ToLowerInvariant());
        Assert.Equal("application/json", header.Value);
        Assert.Equal(
            "{\"redirect_uris\":[\"http://localhost:3000/callback\"],\"client_name\":\"Test Client\",\"application_type\":\"native\"}",
            call.BodyText
        );
    }

    [Fact]
    [UpstreamTest(
        P + "infers web application type for remote redirect URIs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task InfersWebApplicationTypeForRemoteRedirectUris()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidClientInfoJson))
        );
        var clientMetadata = ValidClientMetadata();
        clientMetadata.RedirectUris = ["https://app.example.com/oauth/callback"];

        await Register(fetchFn, clientMetadata);

        Assert.Equal("web", fetchFn.Calls[0].BodyJson.GetProperty("application_type").GetString());
    }

    [Fact]
    [UpstreamTest(
        P + "preserves an explicit application type",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesAnExplicitApplicationType()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj(ValidClientInfoJson))
        );
        var clientMetadata = ValidClientMetadata();
        clientMetadata.ApplicationType = "web";

        await Register(fetchFn, clientMetadata);

        Assert.Equal("web", fetchFn.Calls[0].BodyJson.GetProperty("application_type").GetString());
    }

    [Fact]
    [UpstreamTest(
        P + "validates client information response schema",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ValidatesClientInformationResponseSchema()
    {
        // Missing required fields
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(OAuthTestHelpers.Obj("{\"client_secret\":\"secret123\"}"))
        );

        await Assert.ThrowsAnyAsync<Exception>(() => Register(fetchFn, ValidClientMetadata()));
    }

    [Fact]
    [UpstreamTest(
        P + "throws when registration endpoint not available in metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ThrowsWhenRegistrationEndpointNotAvailableInMetadata()
    {
        var metadata = new OAuthMetadata
        {
            Issuer = "https://auth.example.com",
            AuthorizationEndpoint = "https://auth.example.com/authorize",
            TokenEndpoint = "https://auth.example.com/token",
            ResponseTypesSupported = ["code"],
        };

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Register(null, ValidClientMetadata(), metadata)
        );
        Assert.Contains("does not support dynamic client registration", error.Message);
    }

    [Fact]
    [UpstreamTest(P + "throws on error response", Coverage = UpstreamCoverage.Covered)]
    public async Task ThrowsOnErrorResponse()
    {
        var fetchFn = new MockFetch().ResolveOnce(
            MockFetch.Json(
                OAuthTestHelpers.Obj(
                    "{\"error\":\""
                        + ServerError.ErrorCode
                        + "\",\"error_description\":\"Dynamic client registration failed\"}"
                ),
                400
            )
        );

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Register(fetchFn, ValidClientMetadata())
        );
        Assert.Contains("Dynamic client registration failed", error.Message);
    }

    [Fact]
    [UpstreamTest(
        P + "rejects private registration endpoints before sending client metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsPrivateRegistrationEndpointsBeforeSendingClientMetadata()
    {
        var fetchFn = new MockFetch();
        var metadata = new OAuthMetadata
        {
            Issuer = "https://attacker.example",
            AuthorizationEndpoint = "https://attacker.example/authorize",
            TokenEndpoint = "https://attacker.example/token",
            RegistrationEndpoint = "http://169.254.169.254/latest/register",
            ResponseTypesSupported = ["code"],
        };

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Register(fetchFn, ValidClientMetadata(), metadata, "https://attacker.example")
        );

        Assert.Contains(
            "OAuth endpoint URL is not allowed: http://169.254.169.254/latest/register",
            error.Message
        );
        Assert.Empty(fetchFn.Calls);
    }
}

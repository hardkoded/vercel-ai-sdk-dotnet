// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Vercel.AI.Util;

namespace Vercel.AI.Tests.Upstream.Mcp.Oauth;

/// <summary>One request seen by <see cref="MockFetch"/>.</summary>
public sealed class MockFetchCall
{
    public MockFetchCall(string url, DownloadRequest request)
    {
        Url = url;
        Request = request;
    }

    public string Url { get; }

    public DownloadRequest Request { get; }

    public string Method => Request.Method;

    public string BodyText =>
        Request.Body == null ? string.Empty : Encoding.UTF8.GetString(Request.Body);

    public UrlSearchParams Form => UrlSearchParams.Parse(BodyText);

    public JsonElement BodyJson => JsonDocument.Parse(BodyText).RootElement.Clone();

    public string? Header(string name) => Request.Headers.Get(name);
}

/// <summary>A <c>vi.fn()</c> for <see cref="DownloadFetch"/>: records calls and answers from a queue, then from a fallback.</summary>
public sealed class MockFetch
{
    private readonly Queue<Func<MockFetchCall, Task<DownloadResponse>>> _once =
        new Queue<Func<MockFetchCall, Task<DownloadResponse>>>();

    public MockFetch()
    {
        Fetch = Handle;
    }

    public List<MockFetchCall> Calls { get; } = [];

    public DownloadFetch Fetch { get; }

    /// <summary>Answers calls that no queued response covers. Defaults to an exception, like an unconfigured mock.</summary>
    public Func<MockFetchCall, Task<DownloadResponse>>? Fallback { get; set; }

    public static implicit operator DownloadFetch(MockFetch mock) => mock.Fetch;

    public void Reset()
    {
        Calls.Clear();
        _once.Clear();
        Fallback = null;
    }

    public MockFetch ResolveOnce(DownloadResponse response)
    {
        _once.Enqueue(_ => Task.FromResult(response));
        return this;
    }

    public MockFetch ResolveOnce(Func<MockFetchCall, DownloadResponse> handler)
    {
        _once.Enqueue(call => Task.FromResult(handler(call)));
        return this;
    }

    public MockFetch RejectOnce(Exception error)
    {
        _once.Enqueue(_ => Task.FromException<DownloadResponse>(error));
        return this;
    }

    public MockFetch Resolve(DownloadResponse response)
    {
        Fallback = _ => Task.FromResult(response);
        return this;
    }

    public MockFetch Resolve(Func<MockFetchCall, DownloadResponse> handler)
    {
        Fallback = call => Task.FromResult(handler(call));
        return this;
    }

    public MockFetch ResolveAsync(Func<MockFetchCall, Task<DownloadResponse>> handler)
    {
        Fallback = handler;
        return this;
    }

    public MockFetch Reject(Exception error)
    {
        Fallback = _ => Task.FromException<DownloadResponse>(error);
        return this;
    }

    private Task<DownloadResponse> Handle(string url, DownloadRequest request)
    {
        var call = new MockFetchCall(url, request);
        lock (Calls)
        {
            Calls.Add(call);
        }

        Func<MockFetchCall, Task<DownloadResponse>>? handler;
        lock (_once)
        {
            handler = _once.Count > 0 ? _once.Dequeue() : Fallback;
        }

        return handler == null
            ? Task.FromResult(new DownloadResponse(200, "OK", null, null))
            : handler(call);
    }

    public static DownloadResponse Json(
        object value,
        int status = 200,
        IEnumerable<KeyValuePair<string, string>>? headers = null
    )
    {
        var node = value as JsonNode ?? JsonSerializer.SerializeToNode(value);
        var all = new HeaderCollection(headers);
        all.Add("content-type", "application/json");
        return new DownloadResponse(
            status,
            status == 200 ? "OK" : "Error",
            all,
            Encoding.UTF8.GetBytes(node?.ToJsonString() ?? "null")
        );
    }

    public static DownloadResponse Text(string text, int status = 200)
    {
        return new DownloadResponse(
            status,
            status == 200 ? "OK" : "Error",
            null,
            Encoding.UTF8.GetBytes(text)
        );
    }

    public static DownloadResponse Status(
        int status,
        IEnumerable<KeyValuePair<string, string>>? headers = null
    )
    {
        return new DownloadResponse(
            status,
            status == 200 ? "OK" : "Error",
            new HeaderCollection(headers),
            null
        );
    }
}

/// <summary>An <see cref="IOAuthClientProvider"/> whose optional members are plain settable properties.</summary>
public sealed class TestOAuthProvider : IOAuthClientProvider
{
    public string RedirectUrl { get; set; } = "http://localhost:3000/callback";

    public OAuthClientMetadata ClientMetadata { get; set; } =
        new OAuthClientMetadata { RedirectUris = ["http://localhost:3000/callback"] };

    public Func<
        HeaderCollection,
        UrlSearchParams,
        string,
        AuthorizationServerMetadata?,
        Task
    >? AddClientAuthentication { get; set; }

    public Func<
        OAuthInvalidationScope,
        OAuthInvalidationContext?,
        Task
    >? InvalidateCredentials { get; set; }

    public Func<Task<bool>>? IsClientInformationDynamicallyRegistered { get; set; }

    public Func<OAuthClientInformation, Task>? SaveClientInformation { get; set; }

    public Func<
        Task<OAuthAuthorizationServerInformation?>
    >? AuthorizationServerInformation { get; set; }

    public Func<
        OAuthAuthorizationServerInformation,
        Task
    >? SaveAuthorizationServerInformation { get; set; }

    public Func<string, string, Task>? ValidateAuthorizationServerURL { get; set; }

    public Func<Task<string>>? State { get; set; }

    public Func<string, Task>? SaveState { get; set; }

    public Func<Task<string?>>? StoredState { get; set; }

    public Func<string, string?, Task<Uri?>>? ValidateResourceURL { get; set; }

    /// <summary>Returns the tokens. Defaults to none.</summary>
    public Func<Task<OAuthTokens?>> OnTokens { get; set; } =
        () => Task.FromResult<OAuthTokens?>(null);

    public Func<OAuthTokens, Task> OnSaveTokens { get; set; } = _ => Task.CompletedTask;

    public Func<Uri, Task> OnRedirectToAuthorization { get; set; } = _ => Task.CompletedTask;

    public Func<string, Task> OnSaveCodeVerifier { get; set; } = _ => Task.CompletedTask;

    public Func<Task<string>> OnCodeVerifier { get; set; } = () => Task.FromResult("verifier");

    public Func<Task<OAuthClientInformation?>> OnClientInformation { get; set; } =
        () => Task.FromResult<OAuthClientInformation?>(null);

    public List<OAuthTokens> SavedTokens { get; } = [];

    public List<Uri> RedirectedTo { get; } = [];

    public List<string> SavedCodeVerifiers { get; } = [];

    public Task<OAuthTokens?> TokensAsync() => OnTokens();

    public async Task SaveTokensAsync(OAuthTokens tokens)
    {
        SavedTokens.Add(tokens);
        await OnSaveTokens(tokens);
    }

    public async Task RedirectToAuthorizationAsync(Uri authorizationUrl)
    {
        RedirectedTo.Add(authorizationUrl);
        await OnRedirectToAuthorization(authorizationUrl);
    }

    public async Task SaveCodeVerifierAsync(string codeVerifier)
    {
        SavedCodeVerifiers.Add(codeVerifier);
        await OnSaveCodeVerifier(codeVerifier);
    }

    public Task<string> CodeVerifierAsync() => OnCodeVerifier();

    public Task<OAuthClientInformation?> ClientInformationAsync() => OnClientInformation();
}

/// <summary>Shared helpers of the OAuth tests.</summary>
public static class OAuthTestHelpers
{
    /// <summary>Replaces PKCE with upstream's mocked <c>pkce-challenge</c> values.</summary>
    public static IDisposable MockPkce() =>
        OAuth.OverridePkceChallenge(() => ("test_verifier", "test_challenge"));

    public static JsonObject Obj(string json) => (JsonObject)JsonNode.Parse(json)!;
}

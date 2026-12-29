// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using Vercel.AI.Gateway.VercelOidc;

namespace Vercel.AI.Tests.VercelOidc.CreateVercelAppTokenProvider;

/// <summary>Port of <c>create-vercel-app-token-provider.test.ts</c> &gt; <c>createVercelAppTokenProvider</c> (in <c>@vercel/oidc</c>).</summary>
// The catalog covers vercel/ai only, and upstream is vercel/vercel packages/oidc, so these methods carry no UpstreamTest attribute.
public sealed class CreateVercelAppTokenProviderTests : VercelOidcTestBase
{
    private const string TimeoutMessage = "The operation was aborted due to timeout";

    private readonly FetchMock _fetch = new();
    private readonly List<FakeTimer> _timers = [];
    private long _now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    private double _random = 0.5;
    private int _randomCalls;

    public CreateVercelAppTokenProviderTests()
    {
        OAuth.HandlerOverride = _fetch;
        OidcRuntime.NowOverride = () => Interlocked.Read(ref _now);
        // A random factor of 1, so that the first wait after a failure is exactly 5 seconds.
        OidcRuntime.RandomOverride = () =>
        {
            Interlocked.Increment(ref _randomCalls);
            return _random;
        };
    }

    private static VercelAppTokenProviderOptions App(
        string? oidcToken = null,
        Func<Task<string>>? getOidcToken = null,
        string? clientSecret = null,
        string? teamId = "team_test",
        double? expirationBufferMs = null
    ) =>
        new()
        {
            ClientId = "cl_test",
            TeamId = teamId,
            OidcToken = oidcToken,
            GetOidcToken = getOidcToken,
            ClientSecret = clientSecret,
            ExpirationBufferMs = expirationBufferMs,
        };

    private static Func<Task<string>> Provider(VercelAppTokenProviderOptions options)
    {
        var getToken = VercelAppToken.CreateVercelAppTokenProvider(options);
        return () => getToken(CancellationToken.None);
    }

    private static HttpResponseMessage TokenResponse(string accessToken, int expiresIn = 600) =>
        FetchMock.Json(
            "{\"access_token\":\""
                + accessToken
                + "\",\"token_type\":\"Bearer\",\"expires_in\":"
                + expiresIn
                + ",\"scope\":\"\"}"
        );

    private static HttpResponseMessage ServerError() =>
        FetchMock.Json("{\"error\":\"server_error\",\"error_description\":\"Down.\"}", 500);

    private void SetTime(string time) =>
        Interlocked.Exchange(ref _now, DateTimeOffset.Parse(time).ToUnixTimeMilliseconds());

    private void UseClock() => SetTime("2026-01-01T00:00:00Z");

    private void UseClockAndTimers()
    {
        UseClock();
        OidcRuntime.DelayOverride = (delay, cancellationToken) =>
        {
            var timer = new FakeTimer { RemainingMs = delay.TotalMilliseconds };
            cancellationToken.Register(() => timer.Done.TrySetCanceled());
            lock (_timers)
            {
                _timers.Add(timer);
            }

            return timer.Done.Task;
        };
    }

    private void AdvanceTimers(long milliseconds)
    {
        Interlocked.Add(ref _now, milliseconds);
        lock (_timers)
        {
            foreach (var timer in _timers)
            {
                timer.RemainingMs -= milliseconds;
                if (timer.RemainingMs <= 0)
                {
                    timer.Done.TrySetResult();
                }
            }
        }
    }

    private int PendingTimers()
    {
        lock (_timers)
        {
            return _timers.Count(timer => !timer.Done.Task.IsCompleted);
        }
    }

    private static async Task<bool> IsSettledAsync(Task task)
    {
        await Task.WhenAny(task, Task.Delay(50));
        return task.IsCompleted;
    }

    /// <summary>Waits until a refresh has failed. A later call then sees the failure, under the provider's lock.</summary>
    private Task FailedRefreshesAsync(int count) =>
        EventuallyAsync(() =>
        {
            Assert.Equal(count, Volatile.Read(ref _randomCalls));
            return Task.CompletedTask;
        });

    private static async Task EventuallyAsync(Func<Task> check)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await check();
                return;
            }
            catch (Exception) when (attempt < 500)
            {
                await Task.Delay(10);
            }
        }
    }

    private Task FetchCallsAsync(int count) =>
        EventuallyAsync(() =>
        {
            Assert.Equal(count, _fetch.Calls.Count);
            return Task.CompletedTask;
        });

    private static Task BecomesAsync(Func<Task<string>> getToken, string expected) =>
        EventuallyAsync(async () => Assert.Equal(expected, await getToken()));

    private static async Task RejectsAsync(Func<Task<string>> getToken, string message)
    {
        var error = await Assert.ThrowsAnyAsync<Exception>(getToken);
        Assert.Contains(message, error.Message);
    }

    private Dictionary<string, string> SentForm(int call = 0) =>
        _fetch
            .Calls[call]
            .Body.Split('&')
            .Select(pair => pair.Split('='))
            .ToDictionary(
                pair => WebUtility.UrlDecode(pair[0]),
                pair => WebUtility.UrlDecode(pair[1])
            );

    /// <summary>A JWT with these claims and no valid signature.</summary>
    private static string Jwt(string claims) =>
        Base64Url("{\"alg\":\"RS256\"}") + "." + Base64Url(claims) + ".signature";

    private static string Base64Url(string text) =>
        Convert
            .ToBase64String(Encoding.UTF8.GetBytes(text))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    [Fact]
    public async Task Sends_the_OIDC_token_with_the_client_credentials_grant()
    {
        _fetch.Returns(() => TokenResponse("vca_abc"));
        var timeouts = new List<TimeSpan>();
        CancellationTokenSource? deadline = null;
        OidcRuntime.TimeoutOverride = timeout =>
        {
            timeouts.Add(timeout);
            return deadline = new CancellationTokenSource();
        };
        var getToken = Provider(App(oidcToken: "header.payload.signature"));

        Assert.Equal("vca_abc", await getToken());

        var (request, _) = Assert.Single(_fetch.Calls);
        Assert.Equal("https://api.vercel.com/login/oauth/token", request.RequestUri!.AbsoluteUri);
        Assert.Equal(HttpMethod.Post, request.Method);
        // The exact set of headers: no Authorization header next to the assertion.
        Assert.Equal(
            ["Accept", "User-Agent"],
            request.Headers.Select(header => header.Key).Order()
        );
        Assert.Equal("application/json", request.Headers.Accept.ToString());
        Assert.StartsWith("@vercel/oidc@", request.Headers.UserAgent.ToString());
        Assert.Equal(
            "application/x-www-form-urlencoded",
            request.Content!.Headers.ContentType!.ToString()
        );
        Assert.Equal([TimeSpan.FromMilliseconds(30_000)], timeouts);
        // The exact set of fields: no client secret next to the client assertion.
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = "cl_test",
                ["client_assertion_type"] =
                    "urn:vercel:params:oauth:client-assertion-type:oidc-bearer",
                ["client_assertion"] = "header.payload.signature",
                ["team_id"] = "team_test",
            },
            SentForm()
        );

        // The request is aborted by the refresh's deadline.
        var aborted = false;
        _fetch.Always = token =>
        {
            deadline!.Cancel();
            aborted = token.IsCancellationRequested;
            token.ThrowIfCancellationRequested();
            return Task.FromResult(TokenResponse("vca_abc"));
        };
        await RejectsAsync(Provider(App(oidcToken: "jwt")), TimeoutMessage);
        Assert.True(aborted);
    }

    [Fact]
    public async Task Sends_the_client_secret_with_client_secret_post()
    {
        _fetch.Returns(() => TokenResponse("vca_abc"));
        var getToken = Provider(App(clientSecret: "secret+/="));

        Assert.Equal("vca_abc", await getToken());

        // The exact set of fields: no client assertion next to the client secret.
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = "cl_test",
                ["client_secret"] = "secret+/=",
                ["team_id"] = "team_test",
            },
            SentForm()
        );
    }

    [Fact]
    public async Task Form_encodes_the_request_body()
    {
        _fetch.Returns(() => TokenResponse("vca_abc"));
        var getToken = Provider(App(oidcToken: "a+b/c=d&e"));

        await getToken();

        Assert.Contains("client_assertion=a%2Bb%2Fc%3Dd%26e", _fetch.Calls[0].Body);
    }

    [Theory]
    [InlineData("https://oidc.vercel.com/acme")]
    [InlineData("https://oidc.vercel.com")]
    public async Task Sends_the_owner_id_claim_of_a_Vercel_OIDC_token_as_the_team_id(string issuer)
    {
        _fetch.Returns(() => TokenResponse("vca_abc"));
        var getToken = Provider(
            App(
                oidcToken: Jwt("{\"iss\":\"" + issuer + "\",\"owner_id\":\"team_owner\"}"),
                teamId: null
            )
        );

        Assert.Equal("vca_abc", await getToken());

        Assert.Equal("team_owner", SentForm()["team_id"]);
    }

    [Fact]
    public async Task Sends_the_teamId_instead_of_the_owner_id_claim()
    {
        _fetch.Returns(() => TokenResponse("vca_abc"));
        var getToken = Provider(
            App(
                oidcToken: Jwt(
                    "{\"iss\":\"https://oidc.vercel.com/acme\",\"owner_id\":\"team_owner\"}"
                )
            )
        );

        await getToken();

        Assert.Equal("team_test", SentForm()["team_id"]);
    }

    public static TheoryData<string, string> TokensWithoutTeam =>
        new()
        {
            {
                "a JWT without an owner_id claim",
                Jwt(
                    "{\"iss\":\"https://kubernetes.default.svc\",\"sub\":\"system:serviceaccount:default:app\"}"
                )
            },
            {
                "a non-Vercel JWT with an owner_id claim",
                Jwt("{\"iss\":\"https://idp.example.com\",\"owner_id\":\"eng-platform\"}")
            },
            {
                "a non-Vercel JWT whose issuer only shares the Vercel prefix",
                Jwt("{\"iss\":\"https://oidc.vercel.com.example\",\"owner_id\":\"team_other\"}")
            },
            {
                "a Vercel JWT whose owner_id is not a team ID",
                Jwt("{\"iss\":\"https://oidc.vercel.com/acme\",\"owner_id\":\"user_123\"}")
            },
            { "a token without a payload", "jwt" },
            { "a payload that is not JSON", "header." + Base64Url("not json") + ".signature" },
        };

    [Theory]
    [MemberData(nameof(TokensWithoutTeam))]
    public async Task Sends_no_team_id_without_a_teamId(string name, string oidcToken)
    {
        _fetch.Returns(() => TokenResponse("vca_abc"));
        var getToken = Provider(App(oidcToken: oidcToken, teamId: null));

        Assert.True(await getToken() == "vca_abc", name);

        Assert.False(SentForm().ContainsKey("team_id"), name);
    }

    [Fact]
    public async Task Reuses_the_cached_token_until_60_seconds_before_it_expires()
    {
        UseClock();
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(() => TokenResponse("vca_second"));
        var getToken = Provider(App(oidcToken: "jwt"));

        Assert.Equal("vca_first", await getToken());
        SetTime("2026-01-01T00:08:59Z");
        Assert.Equal("vca_first", await getToken());
        Assert.Single(_fetch.Calls);

        // 600 seconds of lifetime minus the 60-second buffer. The cached token is still valid, so the new token is
        // fetched in the background.
        SetTime("2026-01-01T00:09:00Z");
        Assert.Equal("vca_first", await getToken());
        await BecomesAsync(getToken, "vca_second");
        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Uses_expirationBufferMs_to_decide_when_to_get_a_new_token()
    {
        UseClock();
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(() => TokenResponse("vca_second"));
        var getToken = Provider(App(oidcToken: "jwt", expirationBufferMs: 300_000));

        Assert.Equal("vca_first", await getToken());
        SetTime("2026-01-01T00:04:59Z");
        Assert.Equal("vca_first", await getToken());
        Assert.Single(_fetch.Calls);
        SetTime("2026-01-01T00:05:00Z");
        Assert.Equal("vca_first", await getToken());
        await BecomesAsync(getToken, "vca_second");
        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Limits_the_buffer_to_half_of_the_token_lifetime()
    {
        UseClock();
        _fetch.Once(() => TokenResponse("vca_first", 60));
        _fetch.Once(() => TokenResponse("vca_second", 60));
        // The default 60-second buffer equals the 60-second lifetime.
        var getToken = Provider(App(oidcToken: "jwt"));

        Assert.Equal("vca_first", await getToken());
        SetTime("2026-01-01T00:00:29Z");
        Assert.Equal("vca_first", await getToken());
        Assert.Single(_fetch.Calls);
        SetTime("2026-01-01T00:00:30Z");
        Assert.Equal("vca_first", await getToken());
        await BecomesAsync(getToken, "vca_second");
        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Returns_the_cached_token_while_it_is_valid_if_an_early_swap_fails()
    {
        UseClock();
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Returns(ServerError);
        var getToken = Provider(App(oidcToken: "jwt"));

        Assert.Equal("vca_first", await getToken());
        // The second half of the 60-second buffer: the call waits for the swap. The swap fails, and the cached token
        // is still valid.
        SetTime("2026-01-01T00:09:30Z");
        Assert.Equal("vca_first", await getToken());
        await FailedRefreshesAsync(1);
        Assert.Equal("vca_first", await getToken());
        Assert.Equal(2, _fetch.Calls.Count);

        // After the token expires, the failure is returned.
        SetTime("2026-01-01T00:10:00Z");
        await RejectsAsync(getToken, "server_error: Down.");
    }

    [Fact]
    public async Task Does_not_cache_a_token_without_expires_in()
    {
        _fetch.Returns(() =>
            FetchMock.Json("{\"access_token\":\"vca_abc\",\"token_type\":\"Bearer\"}")
        );
        var getToken = Provider(App(oidcToken: "jwt"));

        await getToken();
        await getToken();

        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Reads_the_OIDC_token_file_again_for_each_new_token()
    {
        UseClock();
        var tokenFile = Path.Combine(RootDir, "token");
        File.WriteAllText(tokenFile, "first.jwt.token\n");
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(() => TokenResponse("vca_second"));
        var getToken = Provider(App(getOidcToken: OidcTokenFile.OidcTokenFromFile(tokenFile)));

        Assert.Equal("vca_first", await getToken());
        File.WriteAllText(tokenFile, "second.jwt.token\n");
        Assert.Equal("vca_first", await getToken());
        SetTime("2026-01-01T00:09:00Z");
        Assert.Equal("vca_first", await getToken());
        await BecomesAsync(getToken, "vca_second");

        Assert.Equal("first.jwt.token", SentForm(0)["client_assertion"]);
        Assert.Equal("second.jwt.token", SentForm(1)["client_assertion"]);
    }

    [Fact]
    public async Task Calls_the_OIDC_token_function_only_to_get_a_new_token()
    {
        UseClock();
        var reads = 0;
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(() => TokenResponse("vca_second"));
        var getToken = Provider(
            App(getOidcToken: () =>
                Task.FromResult(Interlocked.Increment(ref reads) == 1 ? "first.jwt" : "second.jwt")
            )
        );

        await getToken();
        await getToken();
        Assert.Equal(1, reads);

        SetTime("2026-01-01T00:09:00Z");
        Assert.Equal("vca_first", await getToken());
        await BecomesAsync(getToken, "vca_second");
        Assert.Equal(2, reads);
        Assert.Equal("second.jwt", SentForm(1)["client_assertion"]);
    }

    [Fact]
    public async Task Shares_one_request_between_calls_that_run_at_the_same_time()
    {
        var response = new TaskCompletionSource<HttpResponseMessage>();
        _fetch.Always = _ => response.Task;
        var reads = 0;
        var getToken = Provider(
            App(getOidcToken: () =>
            {
                Interlocked.Increment(ref reads);
                return Task.FromResult("jwt");
            })
        );

        Task<string>[] calls = [getToken(), getToken(), getToken()];
        await FetchCallsAsync(1);
        response.SetResult(TokenResponse("vca_shared"));

        Assert.Equal(["vca_shared", "vca_shared", "vca_shared"], await Task.WhenAll(calls));
        Assert.Single(_fetch.Calls);
        Assert.Equal(1, reads);
    }

    [Fact]
    public async Task Gives_up_on_an_OIDC_token_read_that_never_settles_then_reads_again()
    {
        UseClock();
        OidcRuntime.TimeoutOverride = _ => new CancellationTokenSource(20);
        _fetch.Returns(() => TokenResponse("vca_abc"));
        var reads = 0;
        var getToken = Provider(
            App(getOidcToken: () =>
                Interlocked.Increment(ref reads) == 1
                    ? new TaskCompletionSource<string>().Task
                    : Task.FromResult("jwt")
            )
        );

        await RejectsAsync(getToken, TimeoutMessage);
        OidcRuntime.TimeoutOverride = null;
        SetTime("2026-01-01T00:00:05Z");
        Assert.Equal("vca_abc", await getToken());
        Assert.Equal(2, reads);
        Assert.Single(_fetch.Calls);
    }

    [Fact]
    public async Task Waits_for_the_same_OIDC_token_file_read_until_that_read_settles()
    {
        // Each read that never settles blocks a thread, so a retry must not start another read.
        UseClock();
        // Only the first refresh gets a short deadline. The last refresh reads a real file.
        var deadlines = 0;
        OidcRuntime.TimeoutOverride = timeout =>
            Interlocked.Increment(ref deadlines) == 1
                ? new CancellationTokenSource(20)
                : new CancellationTokenSource(timeout);
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(() => TokenResponse("vca_second"));
        var firstRead = new TaskCompletionSource<string>();
        var reads = 0;
        OidcTokenFile.ReadFileOverride = path =>
            Interlocked.Increment(ref reads) == 1
                ? firstRead.Task
                : Task.FromResult(File.ReadAllText(path));
        var tokenFile = Path.Combine(RootDir, "token");
        var getToken = Provider(App(getOidcToken: OidcTokenFile.OidcTokenFromFile(tokenFile)));
        try
        {
            await RejectsAsync(getToken, TimeoutMessage);
            SetTime("2026-01-01T00:00:05Z");
            var retry = getToken();
            firstRead.SetResult("late.jwt.token\n");
            Assert.Equal("vca_first", await retry);
            Assert.Equal(1, reads);
            Assert.Equal("late.jwt.token", SentForm(0)["client_assertion"]);

            // The read has settled, so the next new token reads the file again.
            File.WriteAllText(tokenFile, "fresh.jwt.token\n");
            SetTime("2026-01-01T00:09:05Z");
            Assert.Equal("vca_first", await getToken());
            await BecomesAsync(getToken, "vca_second");
            Assert.Equal(2, reads);
            Assert.Equal("fresh.jwt.token", SentForm(1)["client_assertion"]);
        }
        finally
        {
            OidcTokenFile.ReadFileOverride = null;
        }
    }

    [Fact]
    public async Task Sends_no_new_request_for_5_seconds_after_a_failed_refresh()
    {
        UseClock();
        _fetch.Once(ServerError);
        _fetch.Once(() => TokenResponse("vca_retry"));
        var getToken = Provider(App(oidcToken: "jwt"));

        await RejectsAsync(getToken, "server_error: Down.");
        SetTime("2026-01-01T00:00:04.999Z");
        await RejectsAsync(getToken, "server_error: Down.");
        Assert.Single(_fetch.Calls);

        SetTime("2026-01-01T00:00:05Z");
        Assert.Equal("vca_retry", await getToken());
        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Doubles_the_wait_after_each_failed_refresh_up_to_30_seconds()
    {
        UseClock();
        _fetch.Returns(ServerError);
        var getToken = Provider(App(oidcToken: "jwt"));

        var at = _now;
        long[] waits = [5_000, 10_000, 20_000, 30_000, 30_000];
        for (var index = 0; index < waits.Length; index++)
        {
            await RejectsAsync(getToken, "server_error: Down.");
            Assert.Equal(index + 1, _fetch.Calls.Count);
            Interlocked.Exchange(ref _now, at + waits[index] - 1);
            await RejectsAsync(getToken, "server_error: Down.");
            Assert.Equal(index + 1, _fetch.Calls.Count);
            at += waits[index];
            Interlocked.Exchange(ref _now, at);
        }
    }

    [Fact]
    public async Task Waits_5_seconds_again_after_a_successful_refresh()
    {
        UseClock();
        _fetch.Once(ServerError);
        _fetch.Once(ServerError);
        _fetch.Once(() => TokenResponse("vca_first", 60));
        _fetch.Once(ServerError);
        _fetch.Once(() => TokenResponse("vca_second", 60));
        var getToken = Provider(App(oidcToken: "jwt"));

        await RejectsAsync(getToken, "Down.");
        SetTime("2026-01-01T00:00:05Z");
        await RejectsAsync(getToken, "Down.");
        // The second failure waits 10 seconds.
        SetTime("2026-01-01T00:00:15Z");
        Assert.Equal("vca_first", await getToken());
        // After the token expires, the first failure since the success waits 5 seconds.
        SetTime("2026-01-01T00:01:15Z");
        await RejectsAsync(getToken, "Down.");
        SetTime("2026-01-01T00:01:20Z");
        Assert.Equal("vca_second", await getToken());
        Assert.Equal(5, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Multiplies_the_wait_by_a_random_factor_from_0_5_to_1_5()
    {
        UseClock();
        _fetch.Returns(ServerError);
        var getToken = Provider(App(oidcToken: "jwt"));

        // 5 seconds times 0.5.
        _random = 0;
        await RejectsAsync(getToken, "Down.");
        SetTime("2026-01-01T00:00:02.499Z");
        await RejectsAsync(getToken, "Down.");
        Assert.Single(_fetch.Calls);

        // 10 seconds times 1.25.
        _random = 0.75;
        SetTime("2026-01-01T00:00:02.500Z");
        await RejectsAsync(getToken, "Down.");
        Assert.Equal(2, _fetch.Calls.Count);
        SetTime("2026-01-01T00:00:14.999Z");
        await RejectsAsync(getToken, "Down.");
        Assert.Equal(2, _fetch.Calls.Count);
        SetTime("2026-01-01T00:00:15Z");
        await RejectsAsync(getToken, "Down.");
        Assert.Equal(3, _fetch.Calls.Count);
    }

    private static HttpResponseMessage RateLimited(string message, string retryAfter) =>
        FetchMock.Json(
            "{\"error\":{\"code\":\"rate_limited\",\"message\":\""
                + message.Replace("\"", "\\\"")
                + "\"}}",
            429,
            retryAfter
        );

    private const string TooManyRequests =
        "Too many requests - try again in 23 seconds (more than 300, code: \"api-login-oauth2-token-ip\").";

    [Fact]
    public async Task Keeps_the_Retry_After_time_of_a_rate_limited_response()
    {
        UseClock();
        _fetch.Once(() => RateLimited(TooManyRequests, "23"));
        _fetch.Once(() => TokenResponse("vca_abc"));
        var getToken = Provider(App(oidcToken: "jwt"));

        var error = await Assert.ThrowsAsync<VercelAppTokenError>(getToken);

        Assert.Equal(429, error.Status);
        Assert.Equal(23_000, error.RetryAfterMs);
        SetTime("2026-01-01T00:00:22.999Z");
        Assert.Same(error, await Assert.ThrowsAsync<VercelAppTokenError>(getToken));
        Assert.Single(_fetch.Calls);
        SetTime("2026-01-01T00:00:23Z");
        Assert.Equal("vca_abc", await getToken());
    }

    [Theory]
    [InlineData("30", 30_000)]
    [InlineData("Thu, 01 Jan 2026 00:00:30 GMT", 30_000)]
    [InlineData("3600", 300_000)]
    public async Task Waits_for_a_Retry_After_time(string retryAfter, long waitMs)
    {
        UseClock();
        _fetch.Once(() =>
            FetchMock.Json("{\"error\":\"temporarily_unavailable\"}", 503, retryAfter)
        );
        _fetch.Once(() => TokenResponse("vca_abc"));
        var getToken = Provider(App(oidcToken: "jwt"));
        var start = _now;

        await RejectsAsync(getToken, "temporarily_unavailable");
        Interlocked.Exchange(ref _now, start + waitMs - 1);
        await RejectsAsync(getToken, "temporarily_unavailable");
        Assert.Single(_fetch.Calls);
        Interlocked.Exchange(ref _now, start + waitMs);
        Assert.Equal("vca_abc", await getToken());
    }

    // The server sends whole seconds, and 0 after its limit has reset.
    [Theory]
    [InlineData("1")]
    [InlineData("0")]
    public async Task Keeps_the_5_second_backoff_for_a_Retry_After_time_of_seconds(
        string retryAfter
    )
    {
        UseClock();
        _fetch.Once(() => RateLimited("Too many requests.", retryAfter));
        _fetch.Once(() => TokenResponse("vca_abc"));
        var getToken = Provider(App(oidcToken: "jwt"));

        await RejectsAsync(getToken, "rate_limited");
        SetTime("2026-01-01T00:00:04.999Z");
        await RejectsAsync(getToken, "rate_limited");
        Assert.Single(_fetch.Calls);
        SetTime("2026-01-01T00:00:05Z");
        Assert.Equal("vca_abc", await getToken());
    }

    [Fact]
    public async Task Returns_the_cached_token_without_a_request_for_5_seconds_after_a_failed_early_swap()
    {
        UseClock();
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(ServerError);
        _fetch.Once(() => TokenResponse("vca_second"));
        var getToken = Provider(App(oidcToken: "jwt"));

        Assert.Equal("vca_first", await getToken());
        // The first half of the 60-second buffer, so the swap runs in the background.
        SetTime("2026-01-01T00:09:05Z");
        Assert.Equal("vca_first", await getToken());
        await FailedRefreshesAsync(1);
        for (var i = 0; i < 10; i++)
        {
            Assert.Equal("vca_first", await getToken());
        }

        Assert.Equal(2, _fetch.Calls.Count);

        SetTime("2026-01-01T00:09:10Z");
        Assert.Equal("vca_first", await getToken());
        await BecomesAsync(getToken, "vca_second");
        Assert.Equal(3, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Refreshes_in_the_background_while_the_cached_token_is_valid()
    {
        UseClock();
        var response = new TaskCompletionSource<HttpResponseMessage>();
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(_ => response.Task);
        var getToken = Provider(App(oidcToken: "jwt"));

        Assert.Equal("vca_first", await getToken());
        SetTime("2026-01-01T00:09:00Z");
        // The token endpoint has not answered, but no call waits for it.
        Assert.Equal(
            ["vca_first", "vca_first", "vca_first"],
            await Task.WhenAll(getToken(), getToken(), getToken())
        );
        await FetchCallsAsync(2);

        response.SetResult(TokenResponse("vca_second"));
        await BecomesAsync(getToken, "vca_second");
        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Waits_for_the_new_token_in_the_second_half_of_the_buffer()
    {
        UseClock();
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(() => TokenResponse("vca_second"));
        var getToken = Provider(App(oidcToken: "jwt"));

        Assert.Equal("vca_first", await getToken());
        // 30 seconds before the token expires: the second half of the 60-second buffer.
        SetTime("2026-01-01T00:09:30Z");
        Assert.Equal("vca_second", await getToken());
        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Gets_the_cached_token_when_a_refresh_in_the_second_half_hangs()
    {
        UseClockAndTimers();
        // The real deadline is 30 seconds. The test ends the refresh itself.
        using var deadline = new CancellationTokenSource();
        var deadlines = 0;
        OidcRuntime.TimeoutOverride = _ =>
            Interlocked.Increment(ref deadlines) == 1 ? new CancellationTokenSource() : deadline;
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(async token =>
        {
            await Task.Delay(Timeout.Infinite, token);
            throw new InvalidOperationException("Unreachable.");
        });
        var getToken = Provider(App(oidcToken: "jwt"));

        Assert.Equal("vca_first", await getToken());
        // The token expires at 00:10:00. The first call in the buffer comes at 00:09:40, in the second half, and the
        // token endpoint hangs. The cached token has 20 seconds left, so the call waits for at most 10 seconds.
        SetTime("2026-01-01T00:09:40Z");
        var first = getToken();
        AdvanceTimers(9_999);
        Assert.False(await IsSettledAsync(first));
        AdvanceTimers(1);
        Assert.Equal("vca_first", await first);

        // A later call has less time left, so it waits for a shorter time.
        SetTime("2026-01-01T00:09:56Z");
        var second = getToken();
        AdvanceTimers(1_999);
        Assert.False(await IsSettledAsync(second));
        AdvanceTimers(1);
        Assert.Equal("vca_first", await second);
        Assert.Equal(2, _fetch.Calls.Count);

        // After the cached token expires, a call waits for the refresh that still runs, and gets its error when the
        // deadline ends it.
        SetTime("2026-01-01T00:10:10Z");
        var late = getToken();
        deadline.Cancel();
        await RejectsAsync(() => late, TimeoutMessage);
        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Gets_the_new_token_when_a_slow_refresh_in_the_second_half_finishes_in_time()
    {
        UseClockAndTimers();
        var response = new TaskCompletionSource<HttpResponseMessage>();
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(_ => response.Task);
        var getToken = Provider(App(oidcToken: "jwt"));

        Assert.Equal("vca_first", await getToken());
        // At 00:09:40, the call waits for at most 10 seconds. The token endpoint answers after 9 seconds.
        SetTime("2026-01-01T00:09:40Z");
        var call = getToken();
        AdvanceTimers(9_000);
        Assert.False(await IsSettledAsync(call));
        response.SetResult(TokenResponse("vca_second"));

        Assert.Equal("vca_second", await call);
        // The wait of the call has no timer left.
        Assert.Equal(0, PendingTimers());
    }

    [Fact]
    public async Task Keeps_the_refresh_running_after_a_call_in_the_second_half_gets_the_cached_token()
    {
        UseClockAndTimers();
        var response = new TaskCompletionSource<HttpResponseMessage>();
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(_ => response.Task);
        var getToken = Provider(App(oidcToken: "jwt"));

        Assert.Equal("vca_first", await getToken());
        SetTime("2026-01-01T00:09:40Z");
        var call = getToken();
        AdvanceTimers(10_000);
        Assert.Equal("vca_first", await call);

        // The token endpoint answers the same request later, before the cached token expires. A call then gets the
        // new token with no new request.
        SetTime("2026-01-01T00:09:55Z");
        var next = getToken();
        response.SetResult(TokenResponse("vca_second"));
        Assert.Equal("vca_second", await next);
        Assert.Equal("vca_second", await getToken());
        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Waits_for_the_new_token_when_the_cached_token_has_expired()
    {
        UseClock();
        var response = new TaskCompletionSource<HttpResponseMessage>();
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(_ => response.Task);
        var getToken = Provider(App(oidcToken: "jwt"));

        Assert.Equal("vca_first", await getToken());
        SetTime("2026-01-01T00:10:00Z");
        var call = getToken();
        await FetchCallsAsync(2);
        response.SetResult(TokenResponse("vca_second"));

        Assert.Equal("vca_second", await call);
    }

    [Fact]
    public async Task Keeps_the_error_of_a_background_refresh_for_the_next_call()
    {
        UseClock();
        var response = new TaskCompletionSource<HttpResponseMessage>();
        _fetch.Once(() => TokenResponse("vca_first"));
        _fetch.Once(_ => response.Task);
        var getToken = Provider(App(oidcToken: "jwt"));

        Assert.Equal("vca_first", await getToken());
        SetTime("2026-01-01T00:09:15Z");
        Assert.Equal("vca_first", await getToken());
        await FetchCallsAsync(2);
        // The cached token expires while the request runs. When the request fails, no call waits for it.
        SetTime("2026-01-01T00:10:00Z");
        response.SetException(new HttpRequestException("network down"));
        await FailedRefreshesAsync(1);

        await RejectsAsync(getToken, "network down");
        Assert.Equal(2, _fetch.Calls.Count);
    }

    [Fact]
    public async Task Includes_the_OAuth_error_and_description_in_the_error()
    {
        _fetch.Returns(() =>
            FetchMock.Json(
                "{\"error\":\"invalid_client\",\"error_description\":\"Invalid client credentials.\"}",
                400
            )
        );
        var getToken = Provider(App(oidcToken: "jwt"));

        var error = await Assert.ThrowsAsync<VercelAppTokenError>(getToken);

        Assert.Equal(
            "Failed to get a Vercel App token (HTTP 400): invalid_client: Invalid client credentials.",
            error.Message
        );
        Assert.Equal("invalid_client", error.Code);
        Assert.Equal(400, error.Status);
    }

    [Fact]
    public async Task Includes_the_code_and_message_of_a_rate_limited_response()
    {
        // A rate-limited request gets the Vercel API error object, not an OAuth error.
        _fetch.Returns(() => RateLimited(TooManyRequests, "23"));
        var getToken = Provider(App(oidcToken: "jwt"));

        var error = await Assert.ThrowsAsync<VercelAppTokenError>(getToken);

        Assert.Equal(
            "Failed to get a Vercel App token (HTTP 429): rate_limited: " + TooManyRequests,
            error.Message
        );
        Assert.Equal("rate_limited", error.Code);
        Assert.Equal(429, error.Status);
        Assert.Equal(23_000, error.RetryAfterMs);
    }

    [Fact]
    public async Task Uses_the_status_text_when_the_error_body_is_not_JSON()
    {
        _fetch.Returns(() =>
            new HttpResponseMessage(HttpStatusCode.BadGateway)
            {
                ReasonPhrase = "Bad Gateway",
                Content = new StringContent("<html>"),
            }
        );
        var getToken = Provider(App(oidcToken: "jwt"));

        await RejectsAsync(getToken, "Failed to get a Vercel App token (HTTP 502): Bad Gateway");
    }

    [Fact]
    public async Task Passes_on_a_timeout_while_the_body_of_a_success_response_is_read()
    {
        var timeoutError = new TimeoutException(TimeoutMessage);
        _fetch.Returns(() =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new FailingContent(timeoutError),
            }
        );
        var getToken = Provider(App(oidcToken: "jwt"));

        Assert.Same(timeoutError, await Assert.ThrowsAsync<TimeoutException>(getToken));
    }

    [Theory]
    [InlineData(
        "{\"token_type\":\"Bearer\",\"expires_in\":600}",
        "response did not contain an access token"
    )]
    [InlineData(
        "{\"access_token\":\"vca_abc\",\"token_type\":\"DPoP\",\"expires_in\":600}",
        "response did not contain a Bearer token"
    )]
    [InlineData("\"vca_abc\"", "response was not a JSON object")]
    public async Task Rejects_a_response_with(string body, string message)
    {
        _fetch.Returns(() => FetchMock.Json(body));
        var getToken = Provider(App(oidcToken: "jwt"));

        var error = await Assert.ThrowsAsync<VercelAppTokenError>(getToken);

        Assert.Equal("Failed to get a Vercel App token: " + message, error.Message);
    }

    [Fact]
    public async Task Does_not_cache_a_failed_request()
    {
        UseClock();
        _fetch.Once(() =>
            FetchMock.Json(
                "{\"error\":\"temporarily_unavailable\",\"error_description\":\"Try again later.\"}",
                503
            )
        );
        _fetch.Once(() => TokenResponse("vca_retry"));
        var getToken = Provider(App(oidcToken: "jwt"));

        await RejectsAsync(getToken, "temporarily_unavailable");
        SetTime("2026-01-01T00:00:05Z");
        Assert.Equal("vca_retry", await getToken());
    }

    [Fact]
    public async Task Includes_the_file_path_when_the_OIDC_token_file_is_empty()
    {
        var tokenFile = Path.Combine(RootDir, "token");
        File.WriteAllText(tokenFile, " \n");
        var getToken = Provider(App(getOidcToken: OidcTokenFile.OidcTokenFromFile(tokenFile)));

        await RejectsAsync(getToken, "The OIDC token file is empty: " + tokenFile);
        Assert.Empty(_fetch.Calls);
    }

    [Fact]
    public async Task Rejects_a_missing_OIDC_token_file()
    {
        var getToken = Provider(
            App(getOidcToken: OidcTokenFile.OidcTokenFromFile(Path.Combine(RootDir, "missing")))
        );

        // Upstream matches ENOENT, which .NET reports as this exception.
        await Assert.ThrowsAsync<FileNotFoundException>(getToken);
    }

    [Fact]
    public void Validates_the_options()
    {
        static void Throws(VercelAppTokenProviderOptions options, string message) =>
            Assert.Contains(
                message,
                Assert.Throws<ArgumentException>(() => Provider(options)).Message
            );

        var noClientId = App(oidcToken: "jwt");
        noClientId.ClientId = "";
        Throws(noClientId, "`clientId` is required.");
        foreach (var expirationBufferMs in new[] { -1, double.NaN })
        {
            Throws(
                App(oidcToken: "jwt", expirationBufferMs: expirationBufferMs),
                "`expirationBufferMs` must be 0 or more."
            );
        }

        Throws(App(), "Pass exactly one of `oidcToken` or `clientSecret`.");
        Throws(
            App(oidcToken: "jwt", clientSecret: "secret"),
            "Pass exactly one of `oidcToken` or `clientSecret`."
        );
        Throws(App(clientSecret: ""), "`clientSecret` must not be empty.");
        Throws(App(oidcToken: ""), "`oidcToken` must not be empty.");
        Assert.Contains(
            "`filePath` is required.",
            Assert.Throws<ArgumentException>(() => OidcTokenFile.OidcTokenFromFile("")).Message
        );
    }

    [Fact]
    public async Task Builds_the_auth_headers_of_a_request_with_the_cached_token()
    {
        _fetch.Returns(() => TokenResponse("vca_headers"));
        var getAuthHeaders = VercelAppToken.CreateVercelAppAuthHeaders(App(oidcToken: "jwt"));
        var expected = new Dictionary<string, string> { ["authorization"] = "Bearer vca_headers" };

        Assert.Equal(
            expected,
            await getAuthHeaders(
                "POST",
                "https://api.vercel.com/v1/connect/token/x",
                CancellationToken.None
            )
        );
        Assert.Equal(
            expected,
            await getAuthHeaders("GET", "https://api.vercel.com/v2/user", CancellationToken.None)
        );
        Assert.Single(_fetch.Calls);
    }

    private sealed class FakeTimer
    {
        public double RemainingMs { get; set; }

        public TaskCompletionSource Done { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private sealed class FailingContent(Exception error) : HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
            Task.FromException(error);

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }
}

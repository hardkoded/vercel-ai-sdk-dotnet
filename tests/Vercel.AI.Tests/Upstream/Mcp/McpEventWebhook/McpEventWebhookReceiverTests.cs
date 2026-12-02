// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Webhook = Vercel.AI.Mcp.McpEventWebhook;

namespace Vercel.AI.Tests.Upstream.Mcp.McpEventWebhook;

/// <summary>Port of <c>mcp-event-webhook.test.ts</c> &gt; <c>MCP event webhook receiver</c>.</summary>
public sealed class McpEventWebhookReceiverTests
{
    private const string Prefix =
        "packages/mcp/src/tool/mcp-event-webhook.test.ts::MCP event webhook receiver::";

    private static readonly DateTimeOffset Now = new(2026, 10, 5, 12, 0, 0, TimeSpan.Zero);

    private readonly MemoryEventStore _inner = new();
    private readonly FailingStore _store;
    private readonly McpEventSubscription _subscription;
    private readonly List<McpEventDelivered> _events = [];
    private readonly List<McpEventGapDelivered> _gaps = [];
    private readonly List<McpEventTerminatedDelivered> _terminations = [];
    private readonly List<Exception> _errors = [];
    private readonly Func<
        HttpRequestMessage,
        CancellationToken,
        Task<HttpResponseMessage>
    > _webhook;
    private bool _failNextEvent;
    private bool _failNextGap;
    private bool _failNextTerminated;

    public McpEventWebhookReceiverTests()
    {
        _store = new FailingStore(_inner);
        _subscription = new McpEventSubscription
        {
            Key = "local_1",
            Id = "sub_1",
            Name = McpEventsFixtures.EventDefinition.Name,
            Arguments = new JsonObject { ["document_id"] = "doc_1" },
            Definition = McpEventsFixtures.EventDefinition,
            Delivery = new McpEventDelivery(
                "https://app.example/events?mcp_event_subscription=local_1",
                "whsec_" + Convert.ToBase64String(Enumerable.Repeat((byte)1, 32).ToArray())
            ),
            Cursor = "cursor_1",
            Truncated = false,
            RefreshBefore = Iso(Now.AddSeconds(60)),
            Status = McpEventSubscriptionStatus.Active,
        };
        _inner.SetAsync(_subscription).GetAwaiter().GetResult();
        _webhook = Webhook.Create(CreateOptions());
    }

    private static JsonObject Event(
        string name = "comment.created",
        string timestamp = "2026-10-05T12:00:00Z",
        JsonNode? data = null
    ) =>
        new()
        {
            ["eventId"] = "evt_1",
            ["name"] = name,
            ["timestamp"] = timestamp,
            ["data"] = data ?? new JsonObject { ["text"] = "Please review this ✨" },
            ["cursor"] = "cursor_2",
        };

    private static JsonObject Gap() => new() { ["type"] = "gap", ["cursor"] = "cursor_fresh" };

    private static JsonObject Terminated() =>
        new()
        {
            ["type"] = "terminated",
            ["error"] = new JsonObject
            {
                ["code"] = -32012,
                ["message"] = "Forbidden",
                ["data"] = new JsonObject { ["reason"] = "Access revoked" },
            },
        };

    private static JsonObject Control(string type) => type == "gap" ? Gap() : Terminated();

    private static string Iso(DateTimeOffset value) =>
        value.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);

    private McpEventWebhookOptions CreateOptions() =>
        new()
        {
            Store = _store,
            OnEvent = (delivered, _) =>
            {
                _events.Add(delivered);
                return Reject(ref _failNextEvent);
            },
            OnGap = (delivered, _) =>
            {
                _gaps.Add(delivered);
                return Reject(ref _failNextGap);
            },
            OnTerminated = (delivered, _) =>
            {
                _terminations.Add(delivered);
                return Reject(ref _failNextTerminated);
            },
            OnError = _errors.Add,
            ValidatePayload = (validation, _) =>
            {
                Assert.Equal(McpEventsFixtures.EventDefinition.Name, validation.Definition.Name);
                var properties = validation.Data.ToList();
                if (
                    properties.Count != 1
                    || properties[0].Key != "text"
                    || properties[0].Value is not JsonValue value
                    || value.GetValueKind() != JsonValueKind.String
                )
                {
                    throw new InvalidOperationException("Invalid payload");
                }

                return Task.CompletedTask;
            },
            Now = () => Now,
        };

    private static Task Reject(ref bool flag)
    {
        if (!flag)
        {
            return Task.CompletedTask;
        }

        flag = false;
        throw new InvalidOperationException("Queue unavailable");
    }

    private static string Timestamp(int seconds = 0) =>
        (Now.ToUnixTimeSeconds() + seconds).ToString(CultureInfo.InvariantCulture);

    private HttpRequestMessage Signed(
        JsonNode? value,
        string id = "evt_1",
        string? timestamp = null,
        string? secret = null,
        string? body = null
    ) =>
        McpEventsFixtures.SignedRequest(
            _subscription,
            value,
            id,
            timestamp ?? Timestamp(),
            secret,
            body
        );

    private static HttpRequestMessage Rebuild(
        HttpRequestMessage signed,
        string? url = null,
        string? body = null
    )
    {
        var request = new HttpRequestMessage(HttpMethod.Post, url ?? signed.RequestUri!.ToString())
        {
            Content = new StringContent(
                body ?? signed.Content!.ReadAsStringAsync().GetAwaiter().GetResult(),
                Encoding.UTF8,
                "application/json"
            ),
        };
        foreach (var header in signed.Headers)
        {
            request.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        return request;
    }

    private static void SetHeader(HttpRequestMessage request, string name, string value)
    {
        request.Headers.Remove(name);
        request.Headers.TryAddWithoutValidation(name, value);
    }

    private Task<HttpResponseMessage> Send(HttpRequestMessage request) =>
        _webhook(request, CancellationToken.None);

    private async Task<int> StatusOf(HttpRequestMessage request) =>
        (int)(await Send(request)).StatusCode;

    private string Snapshot(McpEventSubscription? value)
    {
        if (value is null)
        {
            return "undefined";
        }

        return new JsonObject
        {
            ["key"] = value.Key,
            ["id"] = value.Id,
            ["name"] = value.Name,
            ["arguments"] = value.Arguments.DeepClone(),
            ["definition"] = value.Definition.ToJson(),
            ["delivery"] = new JsonObject
            {
                ["mode"] = value.Delivery.Mode,
                ["url"] = value.Delivery.Url,
                ["secret"] = value.Delivery.Secret,
            },
            ["refreshBefore"] = value.RefreshBefore,
            ["cursor"] = value.Cursor,
            ["truncated"] = value.Truncated,
            ["status"] = value.Status.ToString(),
        }.ToJsonString();
    }

    private async Task<McpEventSubscription?> Stored() => await _inner.GetAsync(_subscription.Key);

    private async Task AssertUnchanged(McpEventSubscriptionStatus? status = null)
    {
        var expected = _subscription.Clone();
        if (status is { } s)
        {
            expected.Status = s;
        }

        Assert.Equal(Snapshot(expected), Snapshot(await Stored()));
    }

    private void AssertInfo(McpEventSubscriptionInfo info)
    {
        Assert.Equal(_subscription.Id, info.Id);
        Assert.Equal(_subscription.Name, info.Name);
        Assert.Equal(_subscription.Arguments.ToJsonString(), info.Arguments.ToJsonString());
        Assert.Equal("webhook", info.Delivery.Mode);
        Assert.Equal(_subscription.Delivery.Url, info.Delivery.Url);
        Assert.Equal(_subscription.RefreshBefore, info.RefreshBefore);
    }

    private static void AssertEvent(JsonObject expected, McpEvent actual)
    {
        Assert.Equal(expected["eventId"]!.GetValue<string>(), actual.EventId);
        Assert.Equal(expected["name"]!.GetValue<string>(), actual.Name);
        Assert.Equal(expected["timestamp"]!.GetValue<string>(), actual.Timestamp);
        Assert.Equal(expected["data"]!.ToJsonString(), actual.Data.ToJsonString());
        Assert.Equal(expected["cursor"]!.GetValue<string>(), actual.Cursor);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "verifies exact body bytes and forwards validated data without exposing the secret",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task VerifiesExactBodyBytesAndForwardsValidatedDataWithoutExposingTheSecret()
    {
        var evt = Event();
        var body = evt.ToJsonString(
            new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            }
        );

        var response = await Send(Signed(evt, body: body));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var delivered = Assert.Single(_events);
        Assert.Empty(_gaps);
        Assert.Empty(_terminations);
        AssertInfo(delivered.Subscription);
        AssertEvent(evt, delivered.Event);
        Assert.Equal("cursor_2", (await Stored())!.Cursor);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "automatically echoes signed verification while the subscription is pending",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AutomaticallyEchoesSignedVerificationWhileTheSubscriptionIsPending()
    {
        _subscription.Status = McpEventSubscriptionStatus.Pending;
        _subscription.Id = null;
        await _inner.SetAsync(_subscription);

        var response = await Send(
            Signed(
                new JsonObject { ["type"] = "verification", ["challenge"] = "single_use_nonce" },
                id: "msg_verification_1"
            )
        );

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            "{\"challenge\":\"single_use_nonce\"}",
            JsonNode.Parse(await response.Content.ReadAsStringAsync())!.ToJsonString()
        );
        Assert.Empty(_gaps);
        Assert.Empty(_terminations);
        Assert.Empty(_events);
        var stored = (await Stored())!;
        Assert.Equal(McpEventSubscriptionStatus.Pending, stored.Status);
        Assert.Equal("cursor_1", stored.Cursor);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "passes event data through when no payload validator is supplied",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesEventDataThroughWhenNoPayloadValidatorIsSupplied()
    {
        var options = CreateOptions();
        options.ValidatePayload = null;
        var handler = Webhook.Create(options);
        var delivered = Event(data: new JsonObject { ["different"] = true });

        var response = await handler(Signed(delivered), CancellationToken.None);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        AssertEvent(delivered, Assert.Single(_events).Event);
        Assert.Equal("cursor_2", (await Stored())!.Cursor);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not echo an unsigned verification challenge",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DoesNotEchoAnUnsignedVerificationChallenge()
    {
        var request = Signed(new JsonObject { ["type"] = "verification", ["challenge"] = "nonce" });
        request.Headers.Remove("webhook-signature");

        Assert.Equal(401, await StatusOf(request));
        Assert.Empty(_events);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns a retryable status for events received before activation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsARetryableStatusForEventsReceivedBeforeActivation()
    {
        await _inner.UpdateAsync(
            _subscription.Key,
            new McpEventSubscriptionPatch { Status = McpEventSubscriptionStatus.Pending }
        );

        Assert.Equal(503, await StatusOf(Signed(Event())));
        Assert.Empty(_events);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a tampered body and does not advance the cursor",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsATamperedBodyAndDoesNotAdvanceTheCursor()
    {
        var tampered = Rebuild(
            Signed(Event()),
            body: Event(data: new JsonObject { ["text"] = "tampered" }).ToJsonString()
        );

        Assert.Equal(401, await StatusOf(tampered));
        Assert.Empty(_events);
        Assert.Equal("cursor_1", (await Stored())!.Cursor);
    }

    [Theory]
    [InlineData(-300)]
    [InlineData(300)]
    [UpstreamTest(
        Prefix + "accepts signing timestamps %s seconds from now at the tolerance boundary",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AcceptsSigningTimestampsSecondsFromNowAtTheToleranceBoundary(int seconds)
    {
        Assert.Equal(204, await StatusOf(Signed(Event(), timestamp: Timestamp(seconds))));
        Assert.Single(_events);
    }

    [Theory]
    [InlineData(-301)]
    [InlineData(301)]
    [UpstreamTest(
        Prefix + "rejects signing timestamps %s seconds from now",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsSigningTimestampsSecondsFromNow(int seconds)
    {
        Assert.Equal(401, await StatusOf(Signed(Event(), timestamp: Timestamp(seconds))));
        Assert.Empty(_events);
        Assert.Equal("cursor_1", (await Stored())!.Cursor);
    }

    [Theory]
    [InlineData("webhook-id")]
    [InlineData("webhook-timestamp")]
    [InlineData("webhook-signature")]
    [InlineData("X-MCP-Subscription-Id")]
    [UpstreamTest(Prefix + "requires the %s header", Coverage = UpstreamCoverage.Covered)]
    public async Task RequiresTheHeader(string header)
    {
        var request = Signed(Event());
        request.Headers.Remove(header);

        Assert.Equal(401, await StatusOf(request));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts a per-message webhook-id that differs from the eventId",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AcceptsAPerMessageWebhookIdThatDiffersFromTheEventId()
    {
        Assert.Equal(204, await StatusOf(Signed(Event(), id: "msg_2KWPBgLlAfxdpx2AI54pPJ85f4W")));
        Assert.Single(_events);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts a valid rotation signature alongside an invalid signature",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AcceptsAValidRotationSignatureAlongsideAnInvalidSignature()
    {
        var request = Signed(Event());
        var signature = request.Headers.GetValues("webhook-signature").Single();
        SetHeader(request, "webhook-signature", "v1,malformed v2,unknown " + signature);

        Assert.Equal(204, await StatusOf(request));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a signature made with another secret",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsASignatureMadeWithAnotherSecret()
    {
        var secret = "whsec_" + Convert.ToBase64String(Enumerable.Repeat((byte)2, 32).ToArray());

        Assert.Equal(401, await StatusOf(Signed(Event(), secret: secret)));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects an unknown routing key or a substituted subscription header",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsAnUnknownRoutingKeyOrASubstitutedSubscriptionHeader()
    {
        var request = Signed(Event());
        SetHeader(request, "X-MCP-Subscription-Id", "sub_other");
        Assert.Equal(401, await StatusOf(request));

        var unknown = Rebuild(
            request,
            url: "https://app.example/events?mcp_event_subscription=missing",
            body: Event().ToJsonString()
        );
        Assert.Equal(401, await StatusOf(unknown));
    }

    [Theory]
    [InlineData("name")]
    [InlineData("timestamp")]
    [InlineData("data-type")]
    [InlineData("data-extra")]
    [UpstreamTest(
        Prefix + "rejects invalid event envelopes or payloads",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsInvalidEventEnvelopesOrPayloads(string variant)
    {
        var invalid = variant switch
        {
            "name" => Event(name: "other.event"),
            "timestamp" => Event(timestamp: "invalid"),
            "data-type" => Event(data: new JsonObject { ["text"] = 42 }),
            _ => Event(data: new JsonObject { ["text"] = "comment", ["unexpected"] = true }),
        };

        Assert.Equal(400, await StatusOf(Signed(invalid)));
        Assert.Empty(_events);
        Assert.Equal("cursor_1", (await Stored())!.Cursor);
    }

    [Theory]
    [InlineData("gap")]
    [InlineData("terminated")]
    [UpstreamTest(
        Prefix + "handles signed $type controls separately from events",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task HandlesSignedControlsSeparatelyFromEvents(string type)
    {
        var control = Control(type);
        var messageId = "msg_" + type + "_1";

        Assert.Equal(204, await StatusOf(Signed(control, id: messageId)));

        Assert.Empty(_events);
        if (type == "gap")
        {
            var delivered = Assert.Single(_gaps);
            Assert.Empty(_terminations);
            AssertInfo(delivered.Subscription);
            Assert.Equal(messageId, delivered.MessageId);
            Assert.Equal("cursor_fresh", delivered.Gap.Cursor);
            Assert.True(delivered.Gap.Truncated);
            var stored = (await Stored())!;
            Assert.Equal("cursor_fresh", stored.Cursor);
            Assert.True(stored.Truncated);
            Assert.Equal(McpEventSubscriptionStatus.Active, stored.Status);
            Assert.Equal(204, await StatusOf(Signed(Event())));
        }
        else
        {
            var delivered = Assert.Single(_terminations);
            Assert.Empty(_gaps);
            AssertInfo(delivered.Subscription);
            Assert.Equal(messageId, delivered.MessageId);
            Assert.Equal(-32012, delivered.Termination.Error.Code);
            Assert.Equal("Forbidden", delivered.Termination.Error.Message);
            Assert.Equal(
                "{\"reason\":\"Access revoked\"}",
                delivered.Termination.Error.Data!.Value.GetRawText()
            );
            Assert.Null(await Stored());
        }
    }

    [Theory]
    [InlineData("gap")]
    [InlineData("terminated")]
    [UpstreamTest(
        Prefix + "returns 503 and preserves state when $type control handling fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns503AndPreservesStateWhenControlHandlingFails(string type)
    {
        if (type == "gap")
        {
            _failNextGap = true;
        }
        else
        {
            _failNextTerminated = true;
        }

        Assert.Equal(503, await StatusOf(Signed(Control(type))));
        Assert.Equal(Snapshot(_subscription), Snapshot(await Stored()));
        Assert.Single(_errors);
        Assert.Empty(_events);
        Assert.Equal(204, await StatusOf(Signed(Control(type))));
    }

    [Theory]
    [InlineData("gap")]
    [InlineData("terminated")]
    [UpstreamTest(
        Prefix + "returns 503 if saving $type control state fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns503IfSavingControlStateFails(string type)
    {
        _store.FailUpdate = true;
        _store.FailDelete = true;

        Assert.Equal(503, await StatusOf(Signed(Control(type))));
        Assert.Equal(Snapshot(_subscription), Snapshot(await Stored()));
        Assert.Single(_errors);
        _store.FailUpdate = false;
        _store.FailDelete = false;
        Assert.Equal(204, await StatusOf(Signed(Control(type))));
    }

    [Theory]
    [InlineData("gap")]
    [InlineData("terminated")]
    [UpstreamTest(
        Prefix + "updates $type control state when no lifecycle callbacks are configured",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UpdatesControlStateWhenNoLifecycleCallbacksAreConfigured(string type)
    {
        var options = CreateOptions();
        options.OnGap = null;
        options.OnTerminated = null;
        var handler = Webhook.Create(options);

        var response = await handler(Signed(Control(type)), CancellationToken.None);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(_events);
        if (type == "gap")
        {
            var stored = (await Stored())!;
            Assert.Equal("cursor_fresh", stored.Cursor);
            Assert.True(stored.Truncated);
        }
        else
        {
            Assert.Null(await Stored());
        }
    }

    [Theory]
    [InlineData("onGap")]
    [InlineData("onTerminated")]
    [UpstreamTest(
        Prefix + "allows configuring only %s and still handles both control types",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AllowsConfiguringOnlyOneCallbackAndStillHandlesBothControlTypes(
        string callbackName
    )
    {
        var gaps = new List<McpEventGapDelivered>();
        var terminations = new List<McpEventTerminatedDelivered>();
        var options = new McpEventWebhookOptions
        {
            Store = _store,
            OnEvent = (delivered, _) =>
            {
                _events.Add(delivered);
                return Task.CompletedTask;
            },
        };
        if (callbackName == "onGap")
        {
            options.OnGap = (delivered, _) =>
            {
                gaps.Add(delivered);
                return Task.CompletedTask;
            };
        }
        else
        {
            options.OnTerminated = (delivered, _) =>
            {
                terminations.Add(delivered);
                return Task.CompletedTask;
            };
        }

        var handler = Webhook.Create(options);
        options.Now = () => Now;
        foreach (var control in new[] { Gap(), Terminated() })
        {
            var response = await handler(Signed(control), CancellationToken.None);
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        if (callbackName == "onGap")
        {
            Assert.Equal("cursor_fresh", Assert.Single(gaps).Gap.Cursor);
        }
        else
        {
            Assert.Equal(-32012, Assert.Single(terminations).Termination.Error.Code);
        }

        Assert.Null(await Stored());
        Assert.Empty(_events);
    }

    [Theory]
    [InlineData("gap")]
    [InlineData("terminated")]
    [UpstreamTest(
        Prefix + "handles $type controls even when the local expiration has passed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task HandlesControlsEvenWhenTheLocalExpirationHasPassed(string type)
    {
        await _inner.UpdateAsync(
            _subscription.Key,
            new McpEventSubscriptionPatch { RefreshBefore = Iso(Now.AddSeconds(-1)) }
        );

        Assert.Equal(204, await StatusOf(Signed(Control(type))));
        Assert.Single(type == "gap" ? _gaps.Cast<object>() : _terminations.Cast<object>());
        Assert.Empty(_events);
    }

    [Theory]
    [InlineData("gap")]
    [InlineData("terminated")]
    [UpstreamTest(
        Prefix + "returns 503 for $type controls while subscription activation is pending",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns503ForControlsWhileSubscriptionActivationIsPending(string type)
    {
        await _inner.UpdateAsync(
            _subscription.Key,
            new McpEventSubscriptionPatch
            {
                Status = McpEventSubscriptionStatus.Pending,
                Id = new McpOptional<string?>(null),
            }
        );

        Assert.Equal(503, await StatusOf(Signed(Control(type))));
        Assert.Empty(_gaps);
        Assert.Empty(_terminations);
        var stored = (await Stored())!;
        Assert.Equal(McpEventSubscriptionStatus.Pending, stored.Status);
        Assert.Equal(_subscription.Cursor, stored.Cursor);
        Assert.False(stored.Truncated);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns 503 for gap controls while renewal is pending",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns503ForGapControlsWhileRenewalIsPending()
    {
        await _inner.UpdateAsync(
            _subscription.Key,
            new McpEventSubscriptionPatch { Status = McpEventSubscriptionStatus.Pending }
        );

        Assert.Equal(503, await StatusOf(Signed(Gap())));
        Assert.Empty(_gaps);
        Assert.Empty(_terminations);
        var stored = (await Stored())!;
        Assert.Equal(_subscription.Id, stored.Id);
        Assert.Equal(McpEventSubscriptionStatus.Pending, stored.Status);
        Assert.Equal(_subscription.Cursor, stored.Cursor);
        Assert.False(stored.Truncated);
    }

    [Theory]
    [InlineData("callback")]
    [InlineData("storage")]
    [UpstreamTest(
        Prefix + "returns 503 and preserves a pending renewal when termination %s fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns503AndPreservesAPendingRenewalWhenTerminationFails(string failure)
    {
        await _inner.UpdateAsync(
            _subscription.Key,
            new McpEventSubscriptionPatch { Status = McpEventSubscriptionStatus.Pending }
        );
        if (failure == "callback")
        {
            _failNextTerminated = true;
        }
        else
        {
            _store.FailDelete = true;
        }

        Assert.Equal(503, await StatusOf(Signed(Terminated())));
        await AssertUnchanged(McpEventSubscriptionStatus.Pending);
        Assert.Single(_errors);
        Assert.Empty(_events);
        Assert.Empty(_gaps);

        _store.FailDelete = false;
        Assert.Equal(204, await StatusOf(Signed(Terminated())));
        Assert.Null(await Stored());
    }

    [Theory]
    [InlineData("unsigned")]
    [InlineData("wrong signature")]
    [InlineData("wrong subscription")]
    [InlineData("malformed")]
    [UpstreamTest(
        Prefix + "rejects %s termination while renewal is pending",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsTerminationWhileRenewalIsPending(string invalid)
    {
        await _inner.UpdateAsync(
            _subscription.Key,
            new McpEventSubscriptionPatch { Status = McpEventSubscriptionStatus.Pending }
        );
        var request = Signed(
            invalid == "malformed" ? new JsonObject { ["type"] = "terminated" } : Terminated()
        );
        if (invalid == "unsigned")
        {
            request.Headers.Remove("webhook-signature");
        }

        if (invalid == "wrong signature")
        {
            SetHeader(request, "webhook-signature", "v1,invalid");
        }

        if (invalid == "wrong subscription")
        {
            SetHeader(request, "X-MCP-Subscription-Id", "sub_other");
        }

        Assert.Equal(invalid == "malformed" ? 400 : 401, await StatusOf(request));
        Assert.Empty(_terminations);
        await AssertUnchanged(McpEventSubscriptionStatus.Pending);
    }

    [Theory]
    [InlineData("gap")]
    [InlineData("terminated")]
    [UpstreamTest(
        Prefix + "rejects unsigned $type controls without notifying or changing state",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsUnsignedControlsWithoutNotifyingOrChangingState(string type)
    {
        var request = Signed(Control(type));
        request.Headers.Remove("webhook-signature");

        Assert.Equal(401, await StatusOf(request));
        Assert.Empty(_gaps);
        Assert.Empty(_terminations);
        Assert.Empty(_events);
        await AssertUnchanged();
    }

    [Theory]
    [InlineData("{\"type\":\"unknown\",\"cursor\":\"cursor_3\"}")]
    [InlineData("{\"type\":\"gap\"}")]
    [InlineData("{\"type\":\"gap\",\"cursor\":42}")]
    [InlineData("{\"type\":\"terminated\"}")]
    [InlineData(
        "{\"type\":\"terminated\",\"error\":{\"code\":\"invalid\",\"message\":\"Forbidden\"}}"
    )]
    [UpstreamTest(
        Prefix + "rejects invalid control envelopes without notifying or changing state: %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsInvalidControlEnvelopesWithoutNotifyingOrChangingState(string json)
    {
        Assert.Equal(400, await StatusOf(Signed(JsonNode.Parse(json))));
        Assert.Empty(_events);
        Assert.Empty(_gaps);
        Assert.Empty(_terminations);
        await AssertUnchanged();
    }

    [Fact]
    [UpstreamTest(Prefix + "rejects signed invalid JSON", Coverage = UpstreamCoverage.Covered)]
    public async Task RejectsSignedInvalidJson()
    {
        Assert.Equal(400, await StatusOf(Signed(new JsonObject(), body: "{ invalid")));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns 503 on application failure and saves no cursor",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns503OnApplicationFailureAndSavesNoCursor()
    {
        _failNextEvent = true;

        Assert.Equal(503, await StatusOf(Signed(Event())));
        Assert.Equal("cursor_1", (await Stored())!.Cursor);
        Assert.Single(_errors);
        Assert.Equal(204, await StatusOf(Signed(Event())));
    }

    [Fact]
    [UpstreamTest(Prefix + "returns 503 on storage failure", Coverage = UpstreamCoverage.Covered)]
    public async Task Returns503OnStorageFailure()
    {
        _store.FailGet = true;

        Assert.Equal(503, await StatusOf(Signed(Event())));
        Assert.Empty(_events);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns 410 for expired subscriptions",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns410ForExpiredSubscriptions()
    {
        await _inner.UpdateAsync(
            _subscription.Key,
            new McpEventSubscriptionPatch { RefreshBefore = Iso(Now.AddSeconds(-1)) }
        );

        Assert.Equal(410, await StatusOf(Signed(Event())));
        Assert.Empty(_events);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts a subscription with no expiration",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AcceptsASubscriptionWithNoExpiration()
    {
        await _inner.UpdateAsync(
            _subscription.Key,
            new McpEventSubscriptionPatch { RefreshBefore = new McpOptional<string?>(null) }
        );

        Assert.Equal(204, await StatusOf(Signed(Event())));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects oversized bodies even without Content-Length",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsOversizedBodiesEvenWithoutContentLength()
    {
        var signed = Signed(Event(), body: new string(' ', 256 * 1024 + 1));
        var request = new HttpRequestMessage(HttpMethod.Post, signed.RequestUri)
        {
            Content = new UnknownLengthContent(
                Encoding.UTF8.GetBytes(await signed.Content!.ReadAsStringAsync())
            ),
        };
        foreach (var header in signed.Headers)
        {
            request.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        Assert.Null(request.Content.Headers.ContentLength);
        Assert.Equal(413, await StatusOf(request));
        Assert.Empty(_events);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects oversized Content-Length before reading the body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsOversizedContentLengthBeforeReadingTheBody()
    {
        var signed = Signed(Event());
        var content = new UnknownLengthContent(
            Encoding.UTF8.GetBytes(await signed.Content!.ReadAsStringAsync())
        );
        content.Headers.ContentLength = 256 * 1024 + 1;
        var request = new HttpRequestMessage(HttpMethod.Post, signed.RequestUri)
        {
            Content = content,
        };
        foreach (var header in signed.Headers)
        {
            request.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        Assert.Equal(413, await StatusOf(request));
        Assert.False(content.Consumed);
    }

    [Fact]
    [UpstreamTest(Prefix + "requires POST and JSON content", Coverage = UpstreamCoverage.Covered)]
    public async Task RequiresPostAndJsonContent()
    {
        var response = await Send(
            new HttpRequestMessage(HttpMethod.Get, _subscription.Delivery.Url)
        );
        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
        Assert.Equal("POST", Assert.Single(response.Content.Headers.Allow));

        var request = Signed(Event());
        request.Content!.Headers.ContentType = new("text/plain");
        Assert.Equal(415, await StatusOf(request));
    }

    private sealed class UnknownLengthContent : HttpContent
    {
        private readonly byte[] _bytes;

        public UnknownLengthContent(byte[] bytes)
        {
            _bytes = bytes;
            Headers.ContentType = new("application/json");
        }

        public bool Consumed { get; private set; }

        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            Consumed = true;
            return stream.WriteAsync(_bytes, 0, _bytes.Length);
        }

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }

    private sealed class FailingStore : IMcpEventStore
    {
        private readonly IMcpEventStore _inner;

        public FailingStore(IMcpEventStore inner)
        {
            _inner = inner;
        }

        public bool FailGet { get; set; }

        public bool FailUpdate { get; set; }

        public bool FailDelete { get; set; }

        public Task<McpEventSubscription?> GetAsync(
            string key,
            CancellationToken cancellationToken = default
        ) =>
            FailGet
                ? throw new InvalidOperationException("Database unavailable")
                : _inner.GetAsync(key, cancellationToken);

        public Task<McpEventSubscription?> GetByIdAsync(
            string id,
            CancellationToken cancellationToken = default
        ) => _inner.GetByIdAsync(id, cancellationToken);

        public Task SetAsync(
            McpEventSubscription subscription,
            CancellationToken cancellationToken = default
        ) => _inner.SetAsync(subscription, cancellationToken);

        public Task UpdateAsync(
            string key,
            McpEventSubscriptionPatch patch,
            CancellationToken cancellationToken = default
        ) =>
            FailUpdate
                ? throw new InvalidOperationException("Database unavailable")
                : _inner.UpdateAsync(key, patch, cancellationToken);

        public Task DeleteAsync(string key, CancellationToken cancellationToken = default) =>
            FailDelete
                ? throw new InvalidOperationException("Database unavailable")
                : _inner.DeleteAsync(key, cancellationToken);
    }
}

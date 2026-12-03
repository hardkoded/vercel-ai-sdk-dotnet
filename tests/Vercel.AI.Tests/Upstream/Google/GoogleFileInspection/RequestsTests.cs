// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.Google;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleFileInspection.GoogleFileInspectionSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleFileInspection;

/// <summary>Port of <c>google-file-inspection.test.ts</c> &gt; <c>%s requests</c>.</summary>
public sealed class RequestsTests
{
    public static TheoryData<string, bool> Matrix =>
        new()
        {
            { "generateContent", false },
            { "generateContent", true },
            { "interactions", false },
            { "interactions", true },
        };

    [Theory]
    [MemberData(nameof(Matrix))]
    [UpstreamTest(
        Id + "%s requests::sends inspection fields to v1beta with streaming: %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_inspection_fields_to_v1beta_with_streaming(
        string surface,
        bool streaming
    )
    {
        var interactions = surface == "interactions";
        var handler = new RecordingFetch(interactions, streaming);
        var provider = GoogleProvider.Create(new GoogleOptions { ApiKey = "test-key" }, handler);
        var model = interactions ? provider.Interactions(ModelId) : provider.LanguageModel(ModelId);
        var document = Cases[0];
        var prompt = ToPrompt(
            File(
                "provider reference",
                document.MediaType,
                interactions ? document.Options : document.Metadata
            ),
            true
        );
        var options = new LanguageModelCallOptions { Prompt = prompt };

        if (streaming)
        {
            var result = await model.DoStreamAsync(options, CancellationToken.None);
            var parts = await GoogleTestSupport.Collect(result.Stream);
            Assert.DoesNotContain(parts, part => part is ErrorStreamPart);
            Assert.Contains(parts, part => part is FinishStreamPart);
        }
        else
        {
            var result = await model.DoGenerateAsync(options, CancellationToken.None);
            Assert.Contains(result.Content, part => part is GeneratedText);
        }

        Assert.Contains("/v1beta/", handler.RequestUrl);
        var body = JsonNode.Parse(handler.RequestBody)!.AsObject();
        if (interactions)
        {
            Assert.Equal(ModelId, (string?)body["model"]);
            var block = Merge(
                Json(document.Expected).AsObject(),
                $$"""{"uri":"{{FileUri}}","mime_type":"application/pdf"}"""
            );
            var expected = new JsonObject
            {
                ["type"] = "function_result",
                ["call_id"] = "call-1",
                ["name"] = "view_file",
                ["result"] = new JsonArray(block),
            };
            GoogleTestSupport.JsonEqual(body["input"], new JsonArray(expected).ToJsonString());
        }
        else
        {
            Assert.Contains(
                $"/models/{ModelId}:{(streaming ? "streamGenerateContent" : "generateContent")}",
                handler.RequestUrl
            );
            var expected = Merge(
                Json($$$"""{"fileData":{"fileUri":"{{{FileUri}}}","mimeType":"application/pdf"}}""")
                    .AsObject(),
                document.Metadata
            );
            GoogleTestSupport.JsonEqual(
                body["contents"]![0]!["parts"]![0]!["functionResponse"]!["parts"]![0],
                expected.ToJsonString()
            );
        }

        Assert.True(
            model.SupportedUrls.TryGetValue("*", out var pattern) && Regex.IsMatch(FileUri, pattern)
        );
    }

    private sealed class RecordingFetch(bool interactions, bool streaming) : HttpMessageHandler
    {
        public string RequestUrl { get; private set; } = string.Empty;

        public string RequestBody { get; private set; } = string.Empty;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            RequestUrl = request.RequestUri!.ToString();
            RequestBody = await request.Content!.ReadAsStringAsync().ConfigureAwait(false);
            var mediaType = streaming ? "text/event-stream" : "application/json";
            if (interactions)
            {
                // A user_input wrapper uses a different nested-result schema.
                // Native top-level function_result inputs accept EAP files.
                foreach (var step in JsonNode.Parse(RequestBody)!["input"]!.AsArray())
                {
                    foreach (var content in step!["content"]?.AsArray() ?? [])
                    {
                        if (
                            content!["type"]?.GetValue<string>() == "function_result"
                            && content["result"] is JsonArray result
                            && result.Any(part =>
                                part!["type"]?.GetValue<string>()
                                    is not ("function" or "image" or "text" or "video")
                            )
                        )
                        {
                            return Reply(
                                HttpStatusCode.BadRequest,
                                "application/json",
                                """{"error":{"code":"invalid_request","message":"Unsupported content type in function_result.result."}}"""
                            );
                        }
                    }
                }

                var body = streaming
                    ? GoogleInteractionsStreamSupport.Sse(
                        GoogleInteractionsStreamSupport.FixtureEvents("basic")
                    )
                    : GoogleInteractionsStreamSupport.JsonFixture("basic");

                return Reply(HttpStatusCode.OK, mediaType, body);
            }

            const string response =
                """{"candidates":[{"content":{"role":"model","parts":[{"text":"ok"}]},"finishReason":"STOP"}]}""";
            return Reply(
                HttpStatusCode.OK,
                mediaType,
                streaming ? "data: " + response + "\n\n" : response
            );
        }

        private static HttpResponseMessage Reply(
            HttpStatusCode status,
            string mediaType,
            string body
        )
        {
            return new HttpResponseMessage(status)
            {
                Content = new StringContent(body, Encoding.UTF8, mediaType),
            };
        }
    }
}

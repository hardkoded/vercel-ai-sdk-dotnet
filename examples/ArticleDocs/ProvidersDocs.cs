// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Builder;
using Vercel.AI;
using Vercel.AI.Alibaba;
using Vercel.AI.AmazonBedrock;
using Vercel.AI.Anthropic;
using Vercel.AI.AspNetCore;
using Vercel.AI.AssemblyAI;
using Vercel.AI.Azure;
using Vercel.AI.Baseten;
using Vercel.AI.BlackForestLabs;
using Vercel.AI.ByteDance;
using Vercel.AI.Cartesia;
using Vercel.AI.Cerebras;
using Vercel.AI.Cohere;
using Vercel.AI.Deepgram;
using Vercel.AI.DeepInfra;
using Vercel.AI.DeepSeek;
using Vercel.AI.ElevenLabs;
using Vercel.AI.Fal;
using Vercel.AI.Fireworks;
using Vercel.AI.FishAudio;
using Vercel.AI.Gateway;
using Vercel.AI.Gateway.VercelOidc;
using Vercel.AI.GenerateObject;
using Vercel.AI.GenerateText;
using Vercel.AI.Gladia;
using Vercel.AI.GmiCloud;
using Vercel.AI.Google;
using Vercel.AI.Groq;
using Vercel.AI.HeyGen;
using Vercel.AI.HuggingFace;
using Vercel.AI.Hume;
using Vercel.AI.KlingAI;
using Vercel.AI.Liquid;
using Vercel.AI.Luma;
using Vercel.AI.Mcp;
using Vercel.AI.MiniMax;
using Vercel.AI.Mistral;
using Vercel.AI.Moonshot;
using Vercel.AI.OpenAI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.OpenResponses;
using Vercel.AI.OpenTelemetry;
using Vercel.AI.Operations;
using Vercel.AI.Parallel;
using Vercel.AI.Perplexity;
using Vercel.AI.Prodia;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.QuiverAI;
using Vercel.AI.Replicate;
using Vercel.AI.RevAI;
using Vercel.AI.ScaleDown;
using Vercel.AI.Tencent;
using Vercel.AI.Testing;
using Vercel.AI.TogetherAI;
using Vercel.AI.TypeSafeAi;
using Vercel.AI.Ui;
using Vercel.AI.Util;
using Vercel.AI.Voyage;
using Vercel.AI.WebFetch;
using Vercel.AI.Xai;
using Vercel.AI.Zai;
using static ArticleDocs.AppCode;

namespace ArticleDocs;

internal static class ProvidersDocs
{
    public static async Task Example1(Microsoft.AspNetCore.Builder.WebApplication app)
    {
        #region articles-providers-1
        app.Use(
            async (context, next) =>
            {
                var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
                foreach (var name in new[] { "x-vercel-id", "x-vercel-oidc-token" })
                {
                    if (context.Request.Headers.TryGetValue(name, out var values))
                    {
                        headers[name] = values.ToString(); // StringValues -> string
                    }
                }

                using var scope = VercelRequestContext.Use(headers);
                await next(context); // keep the scope open while the request runs
            }
        );

        #endregion
    }

    public static async Task Example2(ElevenLabsProvider elevenlabs)
    {
        #region articles-providers-2
        var model = (ElevenLabsProvider.ElevenLabsTranscriptionModel)
            elevenlabs.TranscriptionModel("scribe_v2");
        var result = await model.TranscribeAsync(
            new AudioInput(Array.Empty<byte>(), "audio/mpeg", null),
            new ElevenLabsTranscriptionRequest
            {
                ProviderOptions = JsonDocument
                    .Parse("{\"elevenlabs\":{\"sourceUrl\":\"https://example.com/meeting.mp3\"}}")
                    .RootElement.Clone(),
            },
            CancellationToken.None
        );
        #endregion
    }

    public static async Task Example3()
    {
        #region articles-providers-3
        var video = new FileContentPart(
            "video/mp4",
            "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
            data: null,
            fileName: null
        )
        {
            ProviderOptions = new Dictionary<string, JsonElement>
            {
                ["google"] = JsonSerializer.SerializeToElement(
                    new
                    {
                        videoMetadata = new GoogleVideoMetadata
                        {
                            StartOffset = "60s",
                            EndOffset = "600s",
                            Fps = 1,
                        },
                    }
                ),
            },
        };

        #endregion
    }

    public static async Task Example4()
    {
        #region articles-providers-4
        var extension = new OpenResponsesExtension
        {
            Id = "acme.document_search",
            ToolType = "acme:document_search",
            ItemTypes = new[] { "acme:document_search_receipt" },
            EncodeTool = context => new JsonObject
            {
                ["name"] = context.Name,
                ["index"] = context.Args.GetProperty("index").GetString(),
            },
            DecodeItem = context =>
                new GeneratedContent[]
                {
                    new GeneratedToolCall(
                        (string)context.Item["call_id"]!,
                        (string)context.Item["name"]!,
                        context.Item["query"]!.ToJsonString()
                    )
                    {
                        ProviderExecuted = true,
                    },
                    new GeneratedToolResult(
                        (string)context.Item["call_id"]!,
                        (string)context.Item["name"]!,
                        context.Item["result"]!.ToJsonString()
                    ),
                },
        };

        var acme = OpenResponsesProvider.Create(
            new OpenResponsesOptions
            {
                Name = "acme",
                BaseUrl = "https://api.acme.example/v1",
                Extensions = new[] { extension },
            }
        );
        #endregion
    }

    public static async Task Example5()
    {
        #region articles-providers-5
        var webSearch = new OpenResponsesExtension
        {
            Id = "acme.web_search",
            AllowBareTypes = true,
            BareToolType = "web_search",
            BareItemTypes = new[] { "web_search_call" },
            BareEventTypes = new[] { "response.web_search_call.completed" },
            EncodeTool = context => new JsonObject
            {
                ["name"] = context.Name,
                ["search_context_size"] = context.Args.GetProperty("searchContextSize").GetString(),
            },
            DecodeItem = context =>
                new GeneratedContent[]
                {
                    new GeneratedToolCall(
                        (string)context.Item["call_id"]!,
                        (string)context.Item["name"]!,
                        new JsonObject
                        {
                            ["query"] = context.Item["query"]!.DeepClone(),
                        }.ToJsonString()
                    )
                    {
                        ProviderExecuted = true,
                    },
                },
            DecodeEvent = _ => null,
        };
        #endregion
    }

    public static async Task Example6()
    {
        #region articles-providers-6
        var system = new SystemModelMessage(
            "You are a helpful assistant. [... long system prompt ...]",
            new Dictionary<string, JsonElement>
            {
                ["alibaba"] = JsonDocument
                    .Parse("{\"cacheControl\":{\"type\":\"ephemeral\"}}")
                    .RootElement.Clone(),
            }
        );
        #endregion
    }

    public static async Task Example7(string longDocument)
    {
        #region articles-providers-7
        var message = new UserModelMessage(
            new UserContentPart[]
            {
                new TextContentPart("Context: Please analyze this document."),
                new TextContentPart(longDocument)
                {
                    ProviderOptions = new Dictionary<string, JsonElement>
                    {
                        ["alibaba"] = JsonDocument
                            .Parse("{\"cacheControl\":{\"type\":\"ephemeral\"}}")
                            .RootElement.Clone(),
                    },
                },
            }
        );
        #endregion
    }

    public static async Task Example8()
    {
        #region articles-providers-8
        var model = AlibabaProvider.Create().Video("wan2.6-t2v");
        #endregion
    }

    public static async Task Example9(string apiKey, CancellationToken cancellationToken)
    {
        #region articles-providers-9
        var model = CohereProvider
            .Create(new CohereOptions { ApiKey = apiKey })
            .LanguageModel("command-a-03-2025");
        var options = new LanguageModelCallOptions
        {
            Prompt = new ModelMessage[]
            {
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new TextContentPart("What is the capital of Zephyria?"),
                        new FileContentPart(
                            "text/plain",
                            null,
                            File.ReadAllBytes("data/zephyria.txt"),
                            "zephyria.txt"
                        ),
                    }
                ),
            },
        };

        await foreach (var part in await model.DoStreamAsync(options, cancellationToken))
        {
            if (part is DocumentSourceStreamPart source)
            {
                Console.WriteLine(source.Title); // zephyria.txt
                Console.WriteLine(source.ProviderMetadata); // { "cohere": { ... } }
            }
        }
        #endregion
    }

    public static async Task Example10()
    {
        #region articles-providers-10
        var provider = MistralProvider.Create();
        var model = provider.Conversation("mistral-medium-latest");
        var result = await model.DoGenerateAsync(
            new LanguageModelCallOptions
            {
                Prompt =
                [
                    new UserModelMessage(
                        "Use web search to find Mistral AI's official website. Cite your source."
                    ),
                ],
                Tools = [MistralTools.WebSearch()],
            },
            CancellationToken.None
        );

        Console.WriteLine(result.Text);
        #endregion
    }

    public static async Task Example11(MistralProvider mistral)
    {
        #region articles-providers-11
        var result = await Transcribe.TranscribeAsync(
            new TranscribeRequest
            {
                Model = (ITranscriptionCaller)
                    mistral.TranscriptionModel("voxtral-mini-transcribe-3-0"),
                Audio = await File.ReadAllBytesAsync("audio.mp3"),
            }
        );
        #endregion
    }

    public static async Task Example12(
        RealtimeModelV4SessionConfig sessionConfig,
        MistralProvider mistral
    )
    {
        #region articles-providers-12
        var session = await mistral.ExperimentalRealtime.CreateSessionAsync(
            "mistral-small-latest",
            sessionConfig
        );
        // Hand session.Id, session.ParticipantToken and session.ServerUrl to the browser.
        await mistral.ExperimentalRealtime.CloseSessionAsync(session.Id);
        #endregion
    }

    public static async Task Example13()
    {
        #region articles-providers-13
        var mistral = MistralProvider.Create(
            new MistralOptions { ApiKey = Environment.GetEnvironmentVariable("MISTRAL_API_KEY") }
        );
        var result = StreamTranscribe.Start(
            new StreamTranscribeRequest
            {
                Model = (ITranscriptionCaller)
                    mistral.TranscriptionModel("voxtral-mini-transcribe-realtime-3"),
                // Audio, InputAudioFormat = new AudioFormat("audio/pcm", 24000), ...
            }
        );
        #endregion
    }

    public static async Task Example14(GenerateVideoRequest request)
    {
        #region articles-providers-14
        var result = await GenerateVideo.GenerateVideoAsync(request);
        if (result.Videos.Count == 0)
        {
            Console.WriteLine("Videos delivered by the provider: " + result.UploadedVideos);
        }
        #endregion
    }

    public static async Task Example15(GatewayProvider gateway)
    {
        #region articles-providers-15
        var result = await GenerateImage.GenerateImageAsync(
            new GenerateImageRequest
            {
                Model = gateway.ImageModel("bfl/flux-kontext-pro"),
                Text = "A mountain lake at sunrise",
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["gateway"] = JsonSerializer.SerializeToElement(
                        new { experimental_streamingImageDecoding = true }
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example16()
    {
        #region articles-providers-16
        var heygen = HeyGenProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = Environment.GetEnvironmentVariable("HEYGEN_API_KEY"),
            }
        );
        #endregion
    }

    public static async Task Example17(HeyGenProvider heygen)
    {
        #region articles-providers-17
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = heygen.VideoModel("heygen-video-1"),
                Prompt =
                    "A paper boat floats down a quiet stream. Static camera, soft morning light, the sound of flowing water. No music.",
                Duration = 5,
                AspectRatio = "16:9",
            }
        );
        #endregion
    }

    public static async Task Example18(HeyGenProvider heygen)
    {
        #region articles-providers-18
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = heygen.VideoModel("heygen-video-1"),
                Prompt = new VideoPrompt(
                    "The subject moves slowly. Preserve the composition and natural lighting.",
                    "https://example.com/first-frame.jpg"
                ),
                Duration = 5,
            }
        );
        #endregion
    }

    public static async Task Example19(HeyGenProvider heygen)
    {
        #region articles-providers-19
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = heygen.VideoModel("heygen-video-1"),
                Prompt = "The product in <Picture 1> sits on a desk beside a sunlit window.",
                InputReferences = new[]
                {
                    new VideoReference("https://example.com/product.jpg", "image/jpeg"),
                },
                Duration = 5,
                AspectRatio = "16:9",
            }
        );
        #endregion
    }

    public static async Task Example20(HeyGenProvider heygen)
    {
        #region articles-providers-20
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = heygen.VideoModel("heygen-video-1"),
                Prompt = "The product in <Picture 1> rotates slowly on a table. No music.",
                AspectRatio = "16:9",
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["heygen"] = JsonSerializer.SerializeToElement(
                        new
                        {
                            resolution = "1080p",
                            promptEnhancement = "disabled",
                            referenceImages = new[]
                            {
                                new { type = "asset_id", assetId = "YOUR_ASSET_ID" },
                            },
                        }
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example21(HeyGenProvider heygen)
    {
        #region articles-providers-21
        var result = await Decide.DecideAsync(
            new DecideRequest
            {
                Model = heygen.DecisionModel("heygen-decision-1"),
                State =
                    "Video export fails for everyone on our team after today's update. We have no workaround.",
                Questions = new Dictionary<string, DecisionQuestion>
                {
                    ["team"] = new(
                        "choice",
                        "Which support team should handle this request?",
                        new DecisionChoiceCriteria(
                            new Dictionary<string, DecisionInput?>
                            {
                                ["video"] = "Video creation, rendering, or export problems",
                                ["account"] = "Sign-in, access, or workspace administration",
                                ["billing"] = "Payments, invoices, or subscription charges",
                            }
                        )
                    ),
                    ["blocked"] = new(
                        "boolean",
                        "Is the customer unable to work without a workaround?"
                    ),
                    ["impact"] = new(
                        "score",
                        "How much does this issue affect the customer's work?",
                        new DecisionScoreCriteria([
                            "Cosmetic",
                            "Slower, with a workaround",
                            "Blocked",
                        ])
                    ),
                },
            }
        );

        var blocked = result.Answers["blocked"].Probability; // P(true), from 0 to 1
        var team = result.Answers["team"].Choice; // "video", "account", or "billing"
        var impact = result.Answers["impact"].Score; // Expected zero-based level, from 0 to 2
        #endregion
    }

    public static async Task Example22()
    {
        #region articles-providers-22
        var liquid = LiquidProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = Environment.GetEnvironmentVariable("LIQUID_API_KEY"),
            }
        );
        #endregion
    }

    public static async Task Example23(LiquidProvider liquid)
    {
        #region articles-providers-23
        var result = await Decide.DecideAsync(
            new DecideRequest
            {
                Model = liquid.DecisionModel("d1.2"),
                State =
                    "Our production API is returning 500 errors on every request. All customers are affected.",
                Questions = new Dictionary<string, DecisionQuestion>
                {
                    ["team"] = new(
                        "choice",
                        "Which team should handle this ticket?",
                        new DecisionChoiceCriteria(
                            new Dictionary<string, DecisionInput?>
                            {
                                ["billing"] = "Charges, invoices, refunds, or payment methods",
                                ["engineering"] = "Bugs, outages, and technical malfunctions",
                                ["account"] = "Sign-in, permissions, or plan changes",
                            }
                        )
                    ),
                    ["outage"] = new("boolean", "Is the customer reporting a service outage?"),
                    ["urgency"] = new(
                        "score",
                        "How urgent is this ticket?",
                        new DecisionScoreCriteria([
                            "Can wait",
                            "Handle today",
                            "Time-sensitive",
                            "Blocking revenue",
                        ])
                    ),
                },
            }
        );

        var outage = result.Answers["outage"].Probability; // P(true), from 0 to 1
        var team = result.Answers["team"].Choice; // "billing", "engineering", or "account"
        var urgency = result.Answers["urgency"].Score; // Expected zero-based level, from 0 to 3
        #endregion
    }

    public static async Task Example24()
    {
        #region articles-providers-24
        var klingai = KlingAIProvider.Create(
            new KlingAIOptions { ApiKey = Environment.GetEnvironmentVariable("KLINGAI_API_KEY") }
        );
        #endregion
    }

    public static async Task Example25(KlingAIProvider klingai)
    {
        #region articles-providers-25
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = klingai.VideoModel("kling-v3.0-t2v"),
                Prompt = "A chicken flying into the sunset in the style of 90s anime.",
                AspectRatio = "16:9",
                Duration = 5,
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["klingai"] = JsonSerializer.SerializeToElement(new { mode = "std" }),
                },
            }
        );
        #endregion
    }

    public static async Task Example26(KlingAIProvider klingai)
    {
        #region articles-providers-26
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = klingai.VideoModel("kling-v3.0-i2v"),
                Prompt = new VideoPrompt(
                    "The cat slowly turns its head and blinks",
                    "https://example.com/start-frame.png"
                ),
                Duration = 5,
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["klingai"] = JsonSerializer.SerializeToElement(
                        new { mode = "pro", imageTail = "https://example.com/end-frame.png" }
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example27(KlingAIProvider klingai)
    {
        #region articles-providers-27
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = klingai.VideoModel("kling-v3.0-t2v"),
                Prompt = "",
                AspectRatio = "16:9",
                Duration = 10,
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["klingai"] = JsonSerializer.SerializeToElement(
                        new
                        {
                            mode = "pro",
                            multiShot = true,
                            shotType = "customize",
                            multiPrompt = new[]
                            {
                                new
                                {
                                    index = 1,
                                    prompt = "A sunrise over a calm ocean, warm golden light.",
                                    duration = "4",
                                },
                                new
                                {
                                    index = 2,
                                    prompt = "A flock of seagulls take flight from the beach.",
                                    duration = "3",
                                },
                                new
                                {
                                    index = 3,
                                    prompt = "Waves crash against rocky cliffs at sunset.",
                                    duration = "3",
                                },
                            },
                            sound = "on",
                        }
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example28(KlingAIProvider klingai)
    {
        #region articles-providers-28
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = klingai.VideoModel("kling-v1.6-i2v"),
                Prompt = "The two characters meet and walk together through a sunny park",
                InputReferences = new[]
                {
                    new VideoReference("https://example.com/character-1.png", "image/png"),
                    new VideoReference("https://example.com/character-2.png", "image/png"),
                },
                AspectRatio = "16:9",
                Duration = 5,
            }
        );
        #endregion
    }

    public static async Task Example29(KlingAIProvider klingai)
    {
        #region articles-providers-29
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = klingai.VideoModel("kling-v3.0-motion-control"),
                Prompt = new VideoPrompt(
                    "The character performs a smooth dance move",
                    "https://example.com/character.png"
                ),
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["klingai"] = JsonSerializer.SerializeToElement(
                        new
                        {
                            videoUrl = "https://example.com/reference-motion.mp4",
                            characterOrientation = "image",
                            mode = "std",
                            elementList = new[] { new { element_id = 829836802793406551 } },
                        }
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example30()
    {
        #region articles-providers-30
        var tencent = TencentProvider.Create(
            new TencentOptions
            {
                ApiKey = Environment.GetEnvironmentVariable("TENCENT_TOKENHUB_API_KEY"),
            }
        );
        #endregion
    }

    public static async Task Example31(TencentProvider tencent)
    {
        #region articles-providers-31
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = tencent.Video("kling-video-v3"),
                Prompt = "A chicken flying into the sunset in the style of 90s anime.",
                AspectRatio = "16:9",
                Duration = 5,
            }
        );
        #endregion
    }

    public static async Task Example32(TencentProvider tencent)
    {
        #region articles-providers-32
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = tencent.Video("kling-video-v3"),
                Prompt =
                    "shot 1, 3, a wide shot of a lighthouse at dawn; shot 2, 3, a close-up of the lighthouse lamp turning;",
                Duration = 6,
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["tencent"] = JsonSerializer.SerializeToElement(new { multiShot = true }),
                },
            }
        );
        #endregion
    }

    public static async Task Example33()
    {
        #region articles-providers-33
        var minimax = MiniMaxProvider.Create(
            new MiniMaxOptions { ApiKey = Environment.GetEnvironmentVariable("MINIMAX_API_KEY") }
        );
        var model = minimax.LanguageModel("minimax-m3.1-flash");
        #endregion
    }

    public static async Task Example34()
    {
        #region articles-providers-34
        var part = new TextContentPart("Long reference material reused across requests...")
        {
            ProviderOptions = new Dictionary<string, JsonElement>
            {
                ["minimax"] = JsonDocument
                    .Parse("{\"cacheControl\":{\"type\":\"ephemeral\"}}")
                    .RootElement.Clone(),
            },
        };
        #endregion
    }

    public static async Task Example35(TokenStore tokenStore)
    {
        #region articles-providers-35
        var xai = XaiProvider.Create(
            new XaiOptions
            {
                ApiKey = Resolvable<string>.From(async ct => await tokenStore.GetKeyAsync(ct)),
            }
        );
        #endregion
    }

    public static async Task Example36()
    {
        #region articles-providers-36
        var xai = XaiProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = Environment.GetEnvironmentVariable("XAI_API_KEY"),
            }
        );
        var model = xai.LanguageModel("grok-4.3");
        #endregion
    }

    public static async Task Example37(ILanguageModel model)
    {
        #region articles-providers-37
        var result = await model.DoGenerateAsync(
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[]
                {
                    new UserModelMessage("What are the latest developments in AI?"),
                },
                Tools = new[]
                {
                    LanguageModelTool.ProviderDefined(
                        "xai.web_search",
                        "web_search",
                        JsonDocument
                            .Parse(
                                """{"allowedDomains":["arxiv.org","openai.com"],"enableImageUnderstanding":true}"""
                            )
                            .RootElement
                    ),
                },
            },
            CancellationToken.None
        );
        #endregion
    }

    public static async Task Example38()
    {
        #region articles-providers-38
        var xai = XaiProvider.Create();
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = xai.Video("grok-imagine-video-1.5"),
                Prompt = "A yorkie among dandelions at Crissy Field in San Francisco.",
                AspectRatio = "16:9",
                Duration = 5,
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["xai"] = JsonSerializer.SerializeToElement(
                        new { user = "user-123", pollTimeoutMs = 600000 }
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example39(XaiProvider xai, string signedPutUrl)
    {
        #region articles-providers-39
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = xai.Video("grok-imagine-video-1.5"),
                Prompt = "A blue ball rolls across a white surface.",
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["xai"] = JsonSerializer.SerializeToElement(
                        new JsonObject
                        {
                            ["output"] = new JsonObject { ["uploadUrl"] = signedPutUrl },
                        }
                    ),
                },
            }
        );
        Console.WriteLine("Videos delivered by xAI: " + result.UploadedVideos);
        #endregion
    }

    public static async Task Example40()
    {
        #region articles-providers-40
        var deepSeek = DeepSeekProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = Environment.GetEnvironmentVariable("DEEPSEEK_API_KEY"),
            }
        );
        var model = deepSeek.ResponsesModel("deepseek-v4-pro");
        #endregion
    }

    public static async Task Example41(DeepSeekProvider deepSeek)
    {
        #region articles-providers-41
        var result = await Ai.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = deepSeek.ResponsesModel("deepseek-v4-pro"),
                Prompt = "What is the official Python website?",
                Tools = new[] { DeepSeekTools.WebSearch() },
            }
        );

        Console.WriteLine(result.Text);
        #endregion
    }

    public static async Task Example42(
        GladiaProvider provider,
        byte[] audio,
        CancellationToken cancellationToken
    )
    {
        #region articles-providers-42
        var options = JsonDocument
            .Parse(
                """
                {
                  "languageConfig": { "languages": ["en"], "codeSwitching": false },
                  "piiRedaction": true,
                  "piiRedactionConfig": { "processedTextType": "MARKER" }
                }
                """
            )
            .RootElement;

        var model = (GladiaProvider.GladiaTranscriptionModel)
            provider.TranscriptionModel("solaria-3");
        var result = await model.TranscribeAsync(
            new AudioInput(audio, "audio/wav", null),
            new GladiaTranscriptionRequest
            {
                ProviderOptions = new Dictionary<string, JsonElement> { ["gladia"] = options },
            },
            cancellationToken
        );
        #endregion
    }

    public static async Task Example43(
        string apiKey,
        byte[] audio,
        CancellationToken cancellationToken
    )
    {
        #region articles-providers-43
        var provider = GladiaProvider.Create(
            new GladiaOptions
            {
                ApiKey = apiKey,
                PollIntervalMs = 2000,
                PollTimeoutMs = 20 * 60 * 1000,
            }
        );

        // Per-call values win over the provider settings.
        var result = await provider
            .Transcription()
            .TranscribeAsync(
                new AudioInput(audio, "audio/wav", null),
                new GladiaTranscriptionRequest { PollTimeoutMs = 30 * 60 * 1000 },
                cancellationToken
            );
        #endregion
    }

    public static async Task Example44(string apiKey)
    {
        #region articles-providers-44
        var provider = QuiverAIProvider.Create(new OpenAICompatibleOptions { ApiKey = apiKey });
        var model = provider.LanguageModel("arrow-2");
        #endregion
    }

    public static async Task Example45()
    {
        #region articles-providers-45
        var options = new JsonObject
        {
            ["quiverai"] = new JsonObject
            {
                ["operation"] = "edit",
                ["referenceImages"] = new JsonArray(
                    JsonSerializer.SerializeToNode(
                        QuiverAIImageReference.Prepare(File.ReadAllBytes("blue-reference.png"))
                    ),
                    new JsonObject { ["url"] = "https://example.com/second-reference.png" }
                ),
            },
        };
        #endregion
    }

    public static async Task Example46()
    {
        #region articles-providers-46
        var part = FileContentPart.FromProviderReference(
            "application/pdf",
            new Dictionary<string, string> { ["my-provider"] = "file-123" },
            "document.pdf"
        );
        #endregion
    }

    public static async Task Example47(AnthropicProvider anthropic, CancellationToken ct)
    {
        #region articles-providers-47
        var files = anthropic.Files();
        var uploaded = await files.UploadAsync(
            "notes.txt",
            Encoding.UTF8.GetBytes("Notes for Claude."),
            "text/plain",
            null,
            ct
        );
        try
        {
            var metadata = await files.GetFileMetadataAsync(
                uploaded.ProviderReference.ToDictionary(p => p.Key, p => (string?)p.Value),
                ct
            );
            Console.WriteLine($"{metadata.FileName} {metadata.MediaType} {metadata.ByteSize}");
        }
        finally
        {
            await files.DeleteFileAsync(
                uploaded.ProviderReference.ToDictionary(p => p.Key, p => (string?)p.Value),
                ct
            );
        }
        #endregion
    }

    public static async Task Example48(
        AiClient client,
        AnthropicProvider anthropic,
        IReadOnlyList<Tool> tools
    )
    {
        #region articles-providers-48
        var result = await client.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = anthropic.LanguageModel("claude-sonnet-4-5"),
                StopWhen = StopWhen.IsStepCount(10),
                Tools = tools,
                PrepareStep = context => AnthropicContainer.ForwardFromLastStep(context.Steps),
            }
        );
        #endregion
    }

    public static async Task Example49(AnthropicProvider anthropic, AiClient client)
    {
        #region articles-providers-49
        var model = anthropic.LanguageModel("claude-sonnet-4-6");

        var first = await client.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = model,
                System = "Keep replies brief.",
                Prompt = "Remember that my favorite color is cobalt blue.",
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["anthropic"] = JsonSerializer.SerializeToElement(
                        new { thread = new { type = "create" } }
                    ),
                },
            }
        );

        var second = await client.GenerateTextAsync(
            new GenerateTextOptions
            {
                Model = model,
                Prompt = "What is my favorite color?",
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["anthropic"] = JsonSerializer.SerializeToElement(
                        new
                        {
                            thread = new
                            {
                                type = "continue",
                                previousMessageId = first.Response.Id,
                            },
                        }
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example50()
    {
        #region articles-providers-50
        var computer = AnthropicTools.ComputerToolset20260801(
            new Dictionary<string, AnthropicComputerToolsetMemberConfig>
            {
                ["wait"] = new() { Enabled = false },
                ["zoom"] = new() { DeferLoading = true },
            }
        );
        #endregion
    }

    public static async Task Example51()
    {
        var options = new GenerateTextOptions
        {
            #region articles-providers-51
            ProviderOptions = new Dictionary<string, JsonElement>
            {
                ["openai"] = OperationJson.Parse(
                    """
                    {
                      "safetyIdentifier": "user-123",
                      "promptCacheKey": "tenant-42"
                    }
                    """
                ),
            },
            #endregion
        };
    }

    public static async Task Example52()
    {
        #region articles-providers-52
        var result = await Rerank.RerankAsync(
            new RerankRequest
            {
                Model = GatewayProvider.Create().Reranking("cohere/rerank-v3.5"),
                Query = "What is the capital of France?",
                Documents =
                [
                    "Paris is the capital of France.",
                    "Berlin is the capital of Germany.",
                    "Madrid is the capital of Spain.",
                ],
                TopN = 2,
            }
        );
        #endregion
    }

    public static async Task Example53()
    {
        #region articles-providers-53
        var result = await Extract.ExtractAsync(
            new ExtractRequest
            {
                Model = GatewayProvider.Create().ExtractionModel("scaledown/extract-1"),
                State = "Invoice INV-2041 from Acme Corp. Contacts: Ana, Bo.",
                Fields = new Dictionary<string, ExtractionField>
                {
                    ["invoiceNumber"] = new("text", DecisionInput.From("The invoice number")),
                    ["contacts"] = new("list", DecisionInput.From("Contact names"))
                    {
                        Items = "text",
                    },
                },
            }
        );
        #endregion
    }

    public static async Task Example54(OpenAIProvider openai)
    {
        #region articles-providers-54
        var registry = new ProviderRegistry();
        registry.Register(
            "invoices",
            new CustomProvider { FallbackProvider = openai }
                .AddExtractionModel("fast", openai.ExtractionModel("gpt-6.1-sol"))
                .AddExtractionModel("careful", openai.ExtractionModel("gpt-6-luna"))
        );

        DecisionModels.DefaultProvider = new CustomProvider().AddExtractionModel(
            "careful",
            registry.ExtractionModel("invoices:careful")
        );

        var result = await Extract.ExtractAsync(
            new ExtractRequest
            {
                ModelId = "careful",
                State = "Invoice INV-2041, total due $1,250.00 by March 3.",
                Fields = new Dictionary<string, ExtractionField>
                {
                    ["total"] = new("number") { Decimals = 2 },
                },
            }
        );
        #endregion
    }

    public static async Task Example55(
        IImageModelMiddleware myImageMiddleware,
        OpenAIProvider openai
    )
    {
        #region articles-providers-55
        var registry = new ProviderRegistry { ImageModelMiddleware = new[] { myImageMiddleware } };
        registry.Register("openai", openai);
        var image = registry.ImageModel("openai:gpt-image-2");
        #endregion
    }

    public static async Task Example56()
    {
        #region articles-providers-56
        var anthropic = AnthropicProvider.Create(
            new AnthropicOptions
            {
                BatchResultDownloads = new BatchResultDownloads { MaxLineBytes = 16 * 1024 * 1024 },
            }
        );
        #endregion
    }

    public static async Task Example57(string prompt)
    {
        #region articles-providers-57
        var options = new LanguageModelCallOptions
        {
            Prompt = [new UserModelMessage(prompt)],
            ProviderOptions = new Dictionary<string, JsonElement>
            {
                ["openai"] = JsonDocument
                    .Parse(
                        "{\"promptCacheOptions\":{\"mode\":\"implicit\",\"ttl\":\"12h\",\"prewarm\":true}}"
                    )
                    .RootElement.Clone(),
            },
        };
        #endregion
    }

    public static async Task Example58()
    {
        #region articles-providers-58
        var alice = new UserModelMessage("My favorite color is blue.")
        {
            ProviderOptions = new Dictionary<string, JsonElement>
            {
                ["openai"] = JsonDocument.Parse("{\"name\":\"alice\"}").RootElement.Clone(),
            },
        };
        #endregion
    }

    public static async Task Example59(AmazonBedrockProvider provider)
    {
        #region articles-providers-59
        var profileArn =
            "arn:aws:bedrock:us-east-1:123456789012:application-inference-profile/qibm5eutlkcy";
        var model = provider.EmbeddingModel(
            profileArn,
            new AmazonBedrockEmbeddingModelSettings
            {
                ModelFamily = AmazonBedrockEmbeddingModelFamily.Cohere,
            }
        );
        #endregion
    }

    public static async Task Example60(TokenStore tokenCache)
    {
        #region articles-providers-60
        var provider = FireworksProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = Resolvable<string>.From(async ct => await tokenCache.GetAsync(ct)),
            }
        );
        #endregion
    }

    public static async Task Example61(string key)
    {
        #region articles-providers-61
        var provider = CartesiaProvider.Create(new CartesiaOptions { ApiKey = key });
        var audio = new AudioChunkStream();
        var result = StreamTranscribe.Start(
            new StreamTranscribeRequest
            {
                Model = (ITranscriptionCaller)provider.TranscriptionModel("ink-2"),
                Audio = audio,
                InputAudioFormat = new AudioFormat("audio/pcm", 24000),
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["cartesia"] = JsonSerializer.SerializeToElement(
                        new
                        {
                            language = "en",
                            streaming = new
                            {
                                keyterms = new[] { "Cartesia", "Sonic" },
                                turnEndTimeoutMs = 800,
                            },
                        }
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example62(string key, byte[] pcmBytes)
    {
        #region articles-providers-62
        var provider = DeepgramProvider.Create(new DeepgramOptions { ApiKey = key });
        var audio = new AudioChunkStream();
        var result = StreamTranscribe.Start(
            new StreamTranscribeRequest
            {
                Model = (ITranscriptionCaller)provider.TranscriptionModel("nova-3"),
                Audio = audio,
                InputAudioFormat = new AudioFormat("audio/pcm", 16000),
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["deepgram"] = JsonSerializer.SerializeToElement(
                        new
                        {
                            language = "en",
                            streaming = new { interimResults = true, endpointing = 300 },
                        }
                    ),
                },
            }
        );

        audio.Write(pcmBytes); // or audio.Write(base64String)
        audio.Complete(); // flushes the remaining transcript

        await foreach (var part in result.FullStream)
        {
            if (part.Type is "transcript-partial" or "transcript-final")
            {
                Console.WriteLine(part.Type + " " + part.Text);
            }
        }

        Console.WriteLine(await result.Text);
        #endregion
    }

    public static async Task Example63(OpenAIProvider provider, byte[] wavBytes)
    {
        #region articles-providers-63
        var result = await Transcribe.TranscribeAsync(
            new TranscribeRequest
            {
                Model = (ITranscriptionCaller)provider.TranscriptionModel("gpt-transcribe"),
                Audio = wavBytes,
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["openai"] = JsonSerializer.SerializeToElement(
                        new
                        {
                            languages = new[] { "en", "fr" },
                            keywords = new[] { "premium plan", "AC-42" },
                            prompt = "A customer support call.",
                        }
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example64(OpenAIProvider provider)
    {
        #region articles-providers-64
        var audio = new AudioChunkStream();
        var result = StreamTranscribe.Start(
            new StreamTranscribeRequest
            {
                Model = (ITranscriptionCaller)provider.TranscriptionModel("gpt-realtime-whisper"),
                Audio = audio,
                InputAudioFormat = new AudioFormat("audio/pcm", 24000),
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["openai"] = JsonSerializer.SerializeToElement(
                        new { language = "en", streaming = new { delay = "low" } }
                    ),
                },
            }
        );
        #endregion
    }

    public static async Task Example65(GoogleProvider google)
    {
        #region articles-providers-65
        var audio = new AudioChunkStream();
        var result = StreamTranslate.Start(
            new StreamTranslateRequest
            {
                Model = (ISpeechTranslationCaller)
                    google.SpeechTranslationModel("gemini-3.5-live-translate-preview"),
                Audio = audio,
                InputAudioFormat = new AudioFormat("audio/pcm", 16000),
                TargetLanguage = "es",
            }
        );
        #endregion
    }

    public static async Task Example66(OpenAIProvider provider)
    {
        #region articles-providers-66
        var audio = new AudioChunkStream();
        var result = StreamTranslate.Start(
            new StreamTranslateRequest
            {
                Model = (ISpeechTranslationCaller)
                    provider.SpeechTranslationModel("gpt-realtime-translate"),
                Audio = audio,
                InputAudioFormat = new AudioFormat("audio/pcm", 24000),
                TargetLanguage = "es",
            }
        );
        #endregion
    }

    public static async Task Example67(ITranscriptionCaller model, byte[] audio)
    {
        #region articles-providers-67
        var transcript = await Transcribe.TranscribeAsync(
            new TranscribeRequest
            {
                Model = model,
                Audio = audio,
                TimestampGranularities = new[] { "word", "segment" },
            }
        );

        var words = transcript.Words;
        var segments = transcript.Segments;
        #endregion
    }

    public static async Task Example68(GroqProvider groq)
    {
        #region articles-providers-68
        var result = await Transcribe.TranscribeAsync(
            new TranscribeRequest
            {
                Model = (ITranscriptionCaller)groq.TranscriptionModel("whisper-large-v3-turbo"),
                AudioUrl = "https://example.com/large-audio.mp3",
            }
        );
        #endregion
    }

    public static async Task Example69()
    {
        #region articles-providers-69
        var options = new GoogleRealtimeModelOptions
        {
            TranslationConfig = new GoogleRealtimeTranslationConfig
            {
                TargetLanguageCode = "pl",
                EchoTargetLanguage = true,
            },
        };
        var config = new RealtimeModelV4SessionConfig
        {
            ProviderOptions = new JsonObject { ["google"] = options.ToJsonObject() },
        };
        #endregion
    }

    public static async Task Example70()
    {
        #region articles-providers-70
        var xai = XaiProvider.Create(
            new XaiOptions { ApiKey = Environment.GetEnvironmentVariable("XAI_API_KEY") }
        );
        var result = await GenerateSpeech.GenerateSpeechAsync(
            new GenerateSpeechRequest
            {
                Model = xai.SpeechModel(),
                Text = "Hello from the AI SDK!",
                Voice = "ara",
                Language = "en",
                OutputFormat = "mp3",
                Speed = 1.1,
            }
        );
        #endregion
    }

    public static async Task Example71()
    {
        #region articles-providers-71
        var xai = XaiProvider.Create(
            new XaiOptions { ApiKey = Environment.GetEnvironmentVariable("XAI_API_KEY") }
        );
        var result = await GenerateImage.GenerateImageAsync(
            new GenerateImageRequest
            {
                Model = xai.ImageModel("grok-imagine-image"),
                Text = "A futuristic cityscape at sunset",
                AspectRatio = "16:9",
            }
        );
        #endregion
    }

    public static async Task Example72(byte[] audio)
    {
        #region articles-providers-72
        var xai = XaiProvider.Create(
            new XaiOptions { ApiKey = Environment.GetEnvironmentVariable("XAI_API_KEY") }
        );
        var result = await Transcribe.TranscribeAsync(
            new TranscribeRequest
            {
                Model = xai.TranscriptionModel(),
                Audio = audio,
                TimestampGranularities = new[] { "word" },
            }
        );
        #endregion
    }

    public static async Task Example73(string key, byte[] wavBytes)
    {
        #region articles-providers-73
        var provider = AzureOpenAIProvider.Create(
            new AzureOpenAIOptions { ResourceName = "my-resource", ApiKey = key }
        );
        var result = await Transcribe.TranscribeAsync(
            new TranscribeRequest
            {
                Model = (ITranscriptionCaller)provider.Transcription("mai-transcribe-2"),
                Audio = wavBytes,
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["azure"] = JsonSerializer.SerializeToElement(
                        new { timestamps = "word", diarization = new { enabled = true } }
                    ),
                },
            }
        );
        #endregion
    }
}

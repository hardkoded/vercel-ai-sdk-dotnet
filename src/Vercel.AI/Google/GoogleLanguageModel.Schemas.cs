// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Google;

public sealed partial class GoogleLanguageModel
{
    /// <summary>Maps to <c>getGroundingMetadataSchema</c> in <c>google-language-model.ts</c>.</summary>
    internal static GoogleSchema GetGroundingMetadataSchema()
    {
        var str = GoogleSchema.String;
        var num = GoogleSchema.Number;
        var strings = GoogleSchema.Array(str);
        var numbers = GoogleSchema.Array(num);

        return GoogleSchema.Object(
            ("webSearchQueries", strings, true),
            ("imageSearchQueries", strings, true),
            ("retrievalQueries", strings, true),
            ("searchEntryPoint", GoogleSchema.Object(("renderedContent", str, false)), true),
            (
                "groundingChunks",
                GoogleSchema.Array(
                    GoogleSchema.Object(
                        (
                            "web",
                            GoogleSchema.Object(("uri", str, false), ("title", str, true)),
                            true
                        ),
                        (
                            "image",
                            GoogleSchema.Object(
                                ("sourceUri", str, false),
                                ("imageUri", str, false),
                                ("title", str, true),
                                ("domain", str, true)
                            ),
                            true
                        ),
                        (
                            "retrievedContext",
                            GoogleSchema.Object(
                                ("uri", str, true),
                                ("title", str, true),
                                ("text", str, true),
                                ("fileSearchStore", str, true),
                                (
                                    "customMetadata",
                                    GoogleSchema.Array(
                                        GoogleSchema.Object(
                                            ("key", str, false),
                                            ("stringValue", str, true),
                                            ("numericValue", num, true),
                                            (
                                                "stringListValue",
                                                GoogleSchema.Object(("values", strings, true)),
                                                true
                                            )
                                        )
                                    ),
                                    true
                                )
                            ),
                            true
                        ),
                        (
                            "maps",
                            GoogleSchema.Object(
                                ("uri", str, true),
                                ("title", str, true),
                                ("text", str, true),
                                ("placeId", str, true)
                            ),
                            true
                        )
                    )
                ),
                true
            ),
            (
                "groundingSupports",
                GoogleSchema.Array(
                    GoogleSchema.Object(
                        (
                            "segment",
                            GoogleSchema.Object(
                                ("startIndex", num, true),
                                ("endIndex", num, true),
                                ("text", str, true)
                            ),
                            true
                        ),
                        ("segment_text", str, true),
                        ("groundingChunkIndices", numbers, true),
                        ("supportChunkIndices", numbers, true),
                        ("confidenceScores", numbers, true),
                        ("confidenceScore", numbers, true)
                    )
                ),
                true
            ),
            (
                "retrievalMetadata",
                GoogleSchema.Union(
                    GoogleSchema.Object(("webDynamicRetrievalScore", num, false)),
                    GoogleSchema.Object()
                ),
                true
            )
        );
    }

    /// <summary>Maps to <c>getUrlContextMetadataSchema</c> in <c>google-language-model.ts</c>.</summary>
    internal static GoogleSchema GetUrlContextMetadataSchema() =>
        GoogleSchema.Object(
            (
                "urlMetadata",
                GoogleSchema.Array(
                    GoogleSchema.Object(
                        ("retrievedUrl", GoogleSchema.String, false),
                        ("urlRetrievalStatus", GoogleSchema.String, true)
                    )
                ),
                true
            )
        );
}

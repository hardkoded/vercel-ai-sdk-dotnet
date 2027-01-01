// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections;
using System.Text.Json.Nodes;
using Vercel.AI.Ui;

namespace Vercel.AI.Tests.Upstream.ProcessUiMessageStream;

/// <summary>Port of <c>process-ui-message-stream.test.ts</c> &gt; <c>processUIMessageStream</c> &gt; <c>tool part indexing edge cases</c>.</summary>
public sealed class ToolPartIndexingEdgeCasesTests
{
    private const string Prefix =
        "packages/ai/src/ui/process-ui-message-stream.test.ts::processUIMessageStream > tool part indexing edge cases::";

    private const string Commit = "fec9dbf2e8f2efd7308224948150276f47a65199";

    private const string ApprovalChunks = """
        [{"type":"start","messageId":"msg"},{"type":"tool-input-available","toolCallId":"call-1","toolName":"weather","input":{"city":"NYC"}},{"type":"tool-approval-request","approvalId":"approval-1","toolCallId":"call-1"},{"type":"tool-approval-response","approvalId":"approval-1","approved":false},{"type":"tool-output-denied","toolCallId":"call-1"},{"type":"finish"}]
        """;

    private const string DeniedWeather = """
        [{"type":"tool-weather","toolCallId":"call-1","state":"output-denied","input":{"city":"NYC"},"approval":{"id":"approval-1","approved":false}}]
        """;

    [Fact]
    [UpstreamTest(
        Prefix + "rebuilds the tool index when state.message.parts is externally replaced",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rebuilds_the_tool_index_when_state_message_parts_is_externally_replaced()
    {
        var harness = new ProcessUIMessageStreamHarness();
        harness.CreateState("msg-replace", null);

        var replaced = false;
        await harness.ProcessAsync(ApprovalChunks, OnWrite(harness, () =>
            {
                // Mirror Chat.addToolApprovalResponse / addToolOutput replacing
                // state.message.parts with cloned part objects mid-stream.
                if (
                    !replaced
                    && harness.Parts.Any(part =>
                        (string?)part!["type"] == "tool-weather"
                        && (string?)part["state"] == "approval-requested"
                    )
                )
                {
                    replaced = true;
                    harness.Message["parts"] = harness.Parts.DeepClone();
                }
            }));

        Assert.True(replaced);
        ProcessUIMessageStreamHarness.AssertJson(DeniedWeather, harness.Parts);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reflects in-place replacement of an individual part in state.message.parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Reflects_in_place_replacement_of_an_individual_part_in_state_message_parts()
    {
        var harness = new ProcessUIMessageStreamHarness();
        harness.CreateState("msg-in-place", null);

        var replaced = false;
        await harness.ProcessAsync(ApprovalChunks, OnWrite(harness, () =>
            {
                if (!replaced && IsApprovalRequested(harness))
                {
                    replaced = true;
                    // Mutate element in place without changing array identity or length.
                    harness.Parts[0] = harness.Parts[0]!.DeepClone();
                }
            }));

        Assert.True(replaced);
        ProcessUIMessageStreamHarness.AssertJson(DeniedWeather, harness.Parts);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rebuilds on stale position when state.message.parts is reordered in place",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rebuilds_on_stale_position_when_state_message_parts_is_reordered_in_place()
    {
        var harness = new ProcessUIMessageStreamHarness();
        harness.CreateState(
            "msg-reorder",
            """
            {"id":"msg-reorder","role":"assistant","parts":[{"type":"tool-weather","toolCallId":"call-a","state":"input-available","input":{"city":"NYC"}},{"type":"tool-weather","toolCallId":"call-b","state":"input-available","input":{"city":"LA"}}]}
            """
        );

        var reversed = false;
        await harness.ProcessAsync(
            """
            [{"type":"start","messageId":"msg-reorder"},{"type":"tool-approval-request","approvalId":"approval-a","toolCallId":"call-a"},{"type":"tool-output-denied","toolCallId":"call-a"},{"type":"finish"}]
            """,
            OnWrite(harness, () =>
            {
                if (!reversed && IsApprovalRequested(harness))
                {
                    reversed = true;
                    var first = harness.Parts[0];
                    harness.Parts.RemoveAt(0);
                    harness.Parts.Add(first);
                }
            })
        );

        Assert.True(reversed);
        ProcessUIMessageStreamHarness.AssertJson(
            """
            [{"type":"tool-weather","toolCallId":"call-b","state":"input-available","input":{"city":"LA"}},{"type":"tool-weather","toolCallId":"call-a","state":"output-denied","input":{"city":"NYC"},"approval":{"id":"approval-a"}}]
            """,
            harness.Parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws instead of mutating a non-tool part when a tool part is replaced in place",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Throws_instead_of_mutating_a_non_tool_part_when_a_tool_part_is_replaced_in_place()
    {
        var harness = new ProcessUIMessageStreamHarness();
        harness.CreateState(
            "msg-replace-kind",
            """
            {"id":"msg-replace-kind","role":"assistant","parts":[{"type":"tool-weather","toolCallId":"call-a","state":"input-available","input":{"city":"NYC"}}]}
            """
        );

        var replaced = false;
        var exception = await Assert.ThrowsAnyAsync<Exception>(() =>
            harness.ProcessAsync(
                """
                [{"type":"start","messageId":"msg-replace-kind"},{"type":"tool-approval-request","approvalId":"approval-a","toolCallId":"call-a"},{"type":"tool-output-denied","toolCallId":"call-a"},{"type":"finish"}]
                """,
                OnWrite(harness, () =>
                {
                    if (!replaced && IsApprovalRequested(harness))
                    {
                        replaced = true;
                        harness.Parts[0] = new JsonObject { ["type"] = "text", ["text"] = "hello" };
                    }
                })
            )
        );

        Assert.Contains("No tool invocation found for tool call ID \"call-a\".", exception.Message);
        ProcessUIMessageStreamHarness.AssertJson(
            """[{"type":"text","text":"hello"}]""",
            harness.Parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "restores earlier step lookup after reset-step removes a reused toolCallId",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Restores_earlier_step_lookup_after_reset_step_removes_a_reused_toolCallId()
    {
        var harness = new ProcessUIMessageStreamHarness();
        harness.CreateState("msg-reset-step", null);

        await harness.ProcessAsync(
            """
            [{"type":"start","messageId":"msg-reset-step"},{"type":"start-step"},{"type":"tool-input-available","toolCallId":"call-1","toolName":"weather","input":{"city":"Step 1"}},{"type":"start-step"},{"type":"tool-input-available","toolCallId":"call-1","toolName":"weather","input":{"city":"Step 2"}},{"type":"reset-step"},{"type":"tool-output-denied","toolCallId":"call-1"},{"type":"finish"}]
            """
        );

        ProcessUIMessageStreamHarness.AssertJson(
            """
            [{"type":"step-start"},{"type":"tool-weather","toolCallId":"call-1","state":"output-denied","input":{"city":"Step 1"}},{"type":"step-start"}]
            """,
            harness.Parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "handles prototype property names as toolCallId and approvalId",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Handles_prototype_property_names_as_toolCallId_and_approvalId()
    {
        var harness = new ProcessUIMessageStreamHarness();
        harness.CreateState("msg-proto", null);

        await harness.ProcessAsync(
            """
            [{"type":"start","messageId":"msg-proto"},{"type":"tool-input-available","toolCallId":"constructor","toolName":"weather","input":{"city":"SF"}},{"type":"tool-approval-request","approvalId":"toString","toolCallId":"constructor"},{"type":"tool-approval-response","approvalId":"toString","approved":false},{"type":"tool-output-denied","toolCallId":"constructor"},{"type":"finish"}]
            """
        );

        ProcessUIMessageStreamHarness.AssertJson(
            """
            [{"type":"tool-weather","toolCallId":"constructor","state":"output-denied","input":{"city":"SF"},"approval":{"id":"toString","approved":false}}]
            """,
            harness.Parts
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "reads message parts linearly when replaying thousands of refused tool calls and approval responses",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Reads_message_parts_linearly_when_replaying_thousands_of_refused_tool_calls_and_approval_responses()
    {
        const int count = 4000;
        var parts = new JsonArray();
        var chunks = new JsonArray(
            new JsonObject { ["type"] = "start", ["messageId"] = "msg-many" }
        );

        for (var i = 0; i < count; i++)
        {
            var id = $"call-{i}";
            parts.Add(
                (JsonNode)
                    new JsonObject
                    {
                        ["type"] = "dynamic-tool",
                        ["toolName"] = "a",
                        ["toolCallId"] = id,
                        ["state"] = "approval-requested",
                        ["input"] = 0,
                        ["approval"] = new JsonObject { ["id"] = id },
                    }
            );
            chunks.Add(
                (JsonNode)
                    new JsonObject
                    {
                        ["type"] = "tool-approval-response",
                        ["approvalId"] = id,
                        ["approved"] = false,
                    }
            );
            chunks.Add(
                (JsonNode)new JsonObject { ["type"] = "tool-output-denied", ["toolCallId"] = id }
            );
        }

        chunks.Add((JsonNode)new JsonObject { ["type"] = "finish" });

        CountingList? trackedParts = null;
        var harness = new ProcessUIMessageStreamHarness();
        harness.CreateState(
            "msg-many",
            new JsonObject
            {
                ["id"] = "msg-many",
                ["role"] = "assistant",
                ["parts"] = parts,
            }.ToJsonString(),
            array => trackedParts = new CountingList(array)
        );

        await harness.ProcessAsync(chunks.ToJsonString(), OnWrite(harness, () => { }));

        // Linear in `count` (initial state scan + one index build + two lookups
        // per call), rather than O(count^2) rescans.
        Assert.InRange(trackedParts!.ElementReads, 1, count * 6);
        Assert.Equal(count, harness.Parts.Count);
        Assert.All(harness.Parts, part =>
        {
            Assert.Equal("dynamic-tool", (string?)part!["type"]);
            Assert.Equal("output-denied", (string?)part["state"]);
            Assert.False((bool)part["approval"]!["approved"]!);
        });
    }

    // Upstream's Proxy on the parts array: every element read goes through the indexer.
    private sealed class CountingList(IList<JsonNode?> target) : IList<JsonNode?>
    {
        public int ElementReads { get; private set; }

        public JsonNode? this[int index]
        {
            get
            {
                ElementReads++;
                return target[index];
            }
            set => target[index] = value;
        }

        public int Count => target.Count;

        public bool IsReadOnly => target.IsReadOnly;

        public void Add(JsonNode? item) => target.Add(item);

        public void Clear() => target.Clear();

        public bool Contains(JsonNode? item) => IndexOf(item) >= 0;

        public void CopyTo(JsonNode?[] array, int arrayIndex)
        {
            for (var i = 0; i < Count; i++)
            {
                array[arrayIndex + i] = this[i];
            }
        }

        public IEnumerator<JsonNode?> GetEnumerator()
        {
            for (var i = 0; i < Count; i++)
            {
                yield return this[i];
            }
        }

        public int IndexOf(JsonNode? item)
        {
            for (var i = 0; i < Count; i++)
            {
                if (ReferenceEquals(this[i], item))
                {
                    return i;
                }
            }

            return -1;
        }

        public void Insert(int index, JsonNode? item) => target.Insert(index, item);

        public bool Remove(JsonNode? item) => target.Remove(item);

        public void RemoveAt(int index) => target.RemoveAt(index);

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private static bool IsApprovalRequested(ProcessUIMessageStreamHarness harness) =>
        harness.Parts.Count > 0
        && (string?)harness.Parts[0]!["type"] == "tool-weather"
        && (string?)harness.Parts[0]!["state"] == "approval-requested";

    // A runUpdateMessageJob of one test, with its own write callback.
    private static ProcessUIMessageStreamOptions OnWrite(
        ProcessUIMessageStreamHarness harness,
        Action write
    ) =>
        new(
            job => job(new UpdateMessageJobContext(harness.State, _ => write())),
            error => throw error
        );
}

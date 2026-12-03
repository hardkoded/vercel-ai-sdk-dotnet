// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.CloneModelMessage;

/// <summary>Port of <c>clone-model-message.test.ts</c> &gt; <c>cloneModelMessages</c>.</summary>
public sealed class CloneModelMessagesTests
{
    [Fact]
    [UpstreamTest(
        "packages/ai/src/prompt/clone-model-message.test.ts::cloneModelMessages::clones Uint8Array and ArrayBuffer instances",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ClonesUint8ArrayAndArrayBufferInstances()
    {
        var bytes = new byte[] { 1, 2, 3, 4 };
        var original = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart("application/octet-stream", null, bytes, null),
                }
            ),
            new AssistantModelMessage(
                new AssistantContentPart[]
                {
                    new AssistantFilePart("application/octet-stream", null, bytes),
                    new AssistantReasoningFilePart("application/octet-stream", null, bytes),
                }
            ),
        };

        var cloned = Vercel.AI.Prompt.CloneModelMessage.CloneModelMessages(original);

        var userFile = Assert.IsType<FileContentPart>(((UserModelMessage)cloned[0]).Content[0]);
        Assert.Equal(new byte[] { 1, 2, 3, 4 }, userFile.Data);
        Assert.NotSame(bytes, userFile.Data);

        var parts = ((AssistantModelMessage)cloned[1]).Parts;
        foreach (var part in parts)
        {
            var file = Assert.IsAssignableFrom<AssistantFilePart>(part);
            Assert.Equal(new byte[] { 1, 2, 3, 4 }, file.Data);
            Assert.NotSame(bytes, file.Data);
        }

        Assert.IsType<AssistantReasoningFilePart>(parts[1]);
        Assert.NotSame(original, cloned);
    }
}

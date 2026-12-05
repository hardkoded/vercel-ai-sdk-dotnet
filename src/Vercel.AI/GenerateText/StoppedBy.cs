// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.GenerateText;

/// <summary>
/// Why a generation stopped its tool loop. Maps to <c>StoppedBy</c>.
/// </summary>
public enum StoppedBy
{
    /// <summary>
    /// The model finished without tool calls that continue the loop, e.g. it gave a final answer, hit the output limit,
    /// or its call was interrupted. <see cref="GenerateTextResult.FinishReason"/> tells how the last model call finished (<c>model</c>).
    /// </summary>
    Model,

    /// <summary>A <c>stopWhen</c> condition was met (<c>stop-condition</c>).</summary>
    StopCondition,

    /// <summary>A tool call needs a result from a tool without an <c>execute</c> function (<c>tool-without-execute</c>).</summary>
    ToolWithoutExecute,

    /// <summary>A tool call needs an approval (<c>approval</c>).</summary>
    Approval,
}

/// <summary>Maps to the functions of <c>stopped-by.ts</c>.</summary>
internal static class StoppedByResolver
{
    /// <summary>Maps to <c>getPendingToolCallStoppedBy</c>.</summary>
    public static StoppedBy GetPendingToolCallStoppedBy(StepResult step)
    {
        if (!ToolExecution.IsToolExecutionAllowedFinishReason(step.FinishReason))
        {
            return StoppedBy.Model;
        }

        return HasPendingApproval(step) ? StoppedBy.Approval : StoppedBy.ToolWithoutExecute;
    }

    /// <summary>Maps to <c>getModelStoppedBy</c>.</summary>
    public static StoppedBy GetModelStoppedBy(StepResult step) =>
        HasPendingApproval(step) ? StoppedBy.Approval : StoppedBy.Model;

    private static bool HasPendingApproval(StepResult step)
    {
        foreach (var part in step.Content)
        {
            if (part is GeneratedToolApprovalRequest { IsAutomatic: false })
            {
                return true;
            }
        }

        return false;
    }
}

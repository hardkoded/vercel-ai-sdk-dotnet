// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.OpenAI;

/// <summary>The input and output schemas of the OpenAI tool factories. Each maps to the schema in <c>tool/*.ts</c>.</summary>
internal static class OpenAIToolSchemas
{
    internal const string EmptyInput = """{"type":"object","properties":{}}""";

    private const string Action =
        """{"anyOf":[{"type":"object","properties":{"type":{"const":"search"},"query":{"type":"string"},"queries":{"type":"array","items":{"type":"string"}}},"required":["type"]},{"type":"object","properties":{"type":{"const":"openPage"},"url":{"type":["string","null"]}},"required":["type"]},{"type":"object","properties":{"type":{"const":"findInPage"},"url":{"type":["string","null"]},"pattern":{"type":["string","null"]}},"required":["type"]}]}""";

    private const string PreviewAction =
        """{"anyOf":[{"type":"object","properties":{"type":{"const":"search"},"query":{"type":"string"}},"required":["type"]},{"type":"object","properties":{"type":{"const":"openPage"},"url":{"type":["string","null"]}},"required":["type"]},{"type":"object","properties":{"type":{"const":"findInPage"},"url":{"type":["string","null"]},"pattern":{"type":["string","null"]}},"required":["type"]}]}""";

    private const string SearchResult =
        """{"anyOf":[{"type":"object","properties":{"type":{"const":"imageResult"},"imageUrl":{"type":"string"},"sourceWebsiteUrl":{"type":"string"},"thumbnailUrl":{"type":"string"},"caption":{"type":"string"},"imageWidth":{"type":"number"},"imageHeight":{"type":"number"},"thumbnailWidth":{"type":"number"},"thumbnailHeight":{"type":"number"}},"required":["type","imageUrl","sourceWebsiteUrl"]},{"type":"object","properties":{"type":{"const":"textResult"},"url":{"type":"string"},"title":{"type":"string"},"snippet":{"type":"string"}},"required":["type"]}]}""";

    private const string Source =
        """{"anyOf":[{"type":"object","properties":{"type":{"const":"url"},"url":{"type":"string"}},"required":["type","url"]},{"type":"object","properties":{"type":{"const":"api"},"name":{"type":"string"}},"required":["type","name"]}]}""";

    internal const string WebSearchOutput =
        $$"""{"type":"object","properties":{"action":{{Action}},"results":{"type":"array","items":{{SearchResult}}},"sources":{"type":"array","items":{{Source}}}"""
        + "}}";

    internal const string WebSearchPreviewOutput =
        $$"""{"type":"object","properties":{"action":{{PreviewAction}}""" + "}}";

    internal const string CodeInterpreterInput =
        """{"type":"object","properties":{"code":{"type":["string","null"]},"containerId":{"type":"string"}},"required":["containerId"]}""";

    internal const string CodeInterpreterOutput =
        """{"type":"object","properties":{"outputs":{"anyOf":[{"type":"array","items":{"anyOf":[{"type":"object","properties":{"type":{"const":"logs"},"logs":{"type":"string"}},"required":["type","logs"]},{"type":"object","properties":{"type":{"const":"image"},"url":{"type":"string"}},"required":["type","url"]}]}},{"type":"null"}]}}}""";

    internal const string FileSearchOutput =
        """{"type":"object","properties":{"queries":{"type":"array","items":{"type":"string"}},"results":{"anyOf":[{"type":"array","items":{"type":"object","properties":{"attributes":{"type":"object","additionalProperties":{}},"fileId":{"type":"string"},"filename":{"type":"string"},"score":{"type":"number"},"text":{"type":"string"}},"required":["attributes","fileId","filename","score","text"]}},{"type":"null"}]}},"required":["queries","results"]}""";

    internal const string ImageGenerationOutput =
        """{"type":"object","properties":{"result":{"type":"string"}},"required":["result"]}""";

    internal const string McpOutput =
        """{"type":"object","properties":{"type":{"const":"call"},"serverLabel":{"type":"string"},"name":{"type":"string"},"arguments":{"type":"string"},"output":{"type":["string","null"]},"error":{}},"required":["type","serverLabel","name","arguments"]}""";

    internal const string ProgrammaticToolCallingInput =
        """{"type":"object","properties":{"code":{"type":"string"},"fingerprint":{"type":"string"}},"required":["code","fingerprint"]}""";

    internal const string ProgrammaticToolCallingOutput =
        """{"type":"object","properties":{"result":{"type":"string"},"status":{"enum":["completed","incomplete"]}},"required":["result","status"]}""";

    internal const string LocalShellInput =
        """{"type":"object","properties":{"action":{"type":"object","properties":{"type":{"const":"exec"},"command":{"type":"array","items":{"type":"string"}},"timeoutMs":{"type":"number"},"user":{"type":"string"},"workingDirectory":{"type":"string"},"env":{"type":"object","additionalProperties":{"type":"string"}}},"required":["type","command"]}},"required":["action"]}""";

    internal const string LocalShellOutput =
        """{"type":"object","properties":{"output":{"type":"string"}},"required":["output"]}""";

    internal const string CustomInput = """{"type":"string"}""";

    internal const string ToolSearchInput =
        """{"type":"object","properties":{"arguments":{},"call_id":{"type":["string","null"]}}}""";

    internal const string ToolSearchOutput =
        """{"type":"object","properties":{"tools":{"type":"array","items":{"type":"object","additionalProperties":{}}}},"required":["tools"]}""";

    private const string SafetyChecks =
        """{"type":"array","items":{"type":"object","properties":{"id":{"type":"string"},"code":{"type":"string"},"message":{"type":"string"}},"required":["id"]}}""";

    private const string Keys = """{"type":"array","items":{"type":"string"}}""";

    private const string Point =
        """{"type":"object","properties":{"x":{"type":"number"},"y":{"type":"number"}},"required":["x","y"]}""";

    private static readonly string ComputerAction =
        """{"anyOf":[{"type":"object","properties":{"type":{"const":"click"},"button":{"enum":["left","right","wheel","back","forward"]},"x":{"type":"number"},"y":{"type":"number"},"keys":"""
        + Keys
        + """},"required":["type","button","x","y"]},{"type":"object","properties":{"type":{"const":"double_click"},"x":{"type":"number"},"y":{"type":"number"},"keys":"""
        + Keys
        + """},"required":["type","x","y"]},{"type":"object","properties":{"type":{"const":"drag"},"path":{"type":"array","items":"""
        + Point
        + """},"keys":"""
        + Keys
        + """},"required":["type","path"]},{"type":"object","properties":{"type":{"const":"keypress"},"keys":"""
        + Keys
        + """},"required":["type","keys"]},{"type":"object","properties":{"type":{"const":"move"},"x":{"type":"number"},"y":{"type":"number"},"keys":"""
        + Keys
        + """},"required":["type","x","y"]},{"type":"object","properties":{"type":{"const":"screenshot"}},"required":["type"]},{"type":"object","properties":{"type":{"const":"scroll"},"x":{"type":"number"},"y":{"type":"number"},"scrollX":{"type":"number"},"scrollY":{"type":"number"},"keys":"""
        + Keys
        + """},"required":["type","x","y","scrollX","scrollY"]},{"type":"object","properties":{"type":{"const":"type"},"text":{"type":"string"}},"required":["type","text"]},{"type":"object","properties":{"type":{"const":"wait"}},"required":["type"]}]}""";

    internal static readonly string ComputerInput =
        """{"type":"object","properties":{"actions":{"type":"array","items":"""
        + ComputerAction
        + """},"pendingSafetyChecks":"""
        + SafetyChecks
        + ""","status":{"enum":["in_progress","completed","incomplete"]}},"required":["actions","pendingSafetyChecks","status"]}""";

    internal static readonly string ComputerOutput =
        """{"type":"object","properties":{"output":{"anyOf":[{"type":"object","properties":{"type":{"const":"computer_screenshot"},"imageUrl":{"type":"string"},"fileId":{"type":"string"},"detail":{"enum":["auto","low","high","original"]}},"required":["type","imageUrl"]},{"type":"object","properties":{"type":{"const":"computer_screenshot"},"fileId":{"type":"string"},"imageUrl":{"type":"string"},"detail":{"enum":["auto","low","high","original"]}},"required":["type","fileId"]}]},"acknowledgedSafetyChecks":"""
        + SafetyChecks
        + """},"required":["output"]}""";

    internal const string ApplyPatchOutput =
        """{"type":"object","properties":{"status":{"enum":["completed","failed"]},"output":{"type":"string"}},"required":["status"]}""";

    internal const string ShellOutput =
        """{"type":"object","properties":{"maxOutputLength":{"type":"number"},"output":{"type":"array","items":{"type":"object","properties":{"stdout":{"type":"string"},"stderr":{"type":"string"},"outcome":{"anyOf":[{"type":"object","properties":{"type":{"const":"timeout"}},"required":["type"]},{"type":"object","properties":{"type":{"const":"exit"},"exitCode":{"type":"number"}},"required":["type","exitCode"]}]}},"required":["stdout","stderr","outcome"]}}},"required":["output"]}""";
}

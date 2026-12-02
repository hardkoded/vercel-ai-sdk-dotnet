// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.GmiCloud;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>GmiCloud</c> classes.</summary>
internal static class GmiCloudTestSupport
{
    internal const string MaxTokensBody =
        "{\"error\":{\"message\":\"Backend request failed with status 400\",\"type\":\"backend_error\",\"code\":400,\"details\":\"{\\\"error\\\":{\\\"type\\\":\\\"invalid_request_error\\\",\\\"code\\\":\\\"400001\\\",\\\"message\\\":\\\"The request is invalid: Invalid max_tokens value, the valid range of max_tokens is [1, 393216]. Please check the request body, required fields, and request format.\\\",\\\"message_zh\\\":\\\"请求不合法：Invalid max_tokens value, the valid range of max_tokens is [1, 393216]，请检查请求体、必填字段及请求格式是否正确。\\\",\\\"source\\\":\\\"client\\\",\\\"request_id\\\":\\\"6d6429ae-0ee8-49c1-9308-cbd2e2889b45\\\"}}\"}}";

    internal const string ThinkingBody =
        "{\"error\":{\"message\":\"Backend request failed with status 400\",\"type\":\"backend_error\",\"code\":400,\"details\":\"{\\\"error\\\":{\\\"type\\\":\\\"invalid_request_error\\\",\\\"code\\\":\\\"400001\\\",\\\"message\\\":\\\"The request is invalid: Thinking mode does not support this tool_choice. Please check the request body, required fields, and request format.\\\",\\\"message_zh\\\":\\\"请求不合法：Thinking mode does not support this tool_choice，请检查请求体、必填字段及请求格式是否正确。\\\",\\\"source\\\":\\\"client\\\",\\\"request_id\\\":\\\"42068987-101f-4872-b45c-ca3ea683886a\\\"}}\"}}";

    internal const string ImageBody =
        "{\"error\":{\"message\":\"Backend request failed with status 400\",\"type\":\"backend_error\",\"code\":400,\"details\":\"{\\\"error\\\":{\\\"type\\\":\\\"invalid_request_error\\\",\\\"code\\\":\\\"400001\\\",\\\"message\\\":\\\"The request is invalid: Failed to deserialize the JSON body into the target type: messages[0]: unknown variant `image_url`, expected `text` at line 1 column 265. Please check the request body, required fields, and request format.\\\",\\\"message_zh\\\":\\\"请求不合法：Failed to deserialize the JSON body into the target type: messages[0]: unknown variant `image_url`, expected `text` at line 1 column 265，请检查请求体、必填字段及请求格式是否正确。\\\",\\\"source\\\":\\\"client\\\",\\\"request_id\\\":\\\"266609a9-b5f3-4e94-9f11-f61b5904c1e3\\\"}}\"}}";
}

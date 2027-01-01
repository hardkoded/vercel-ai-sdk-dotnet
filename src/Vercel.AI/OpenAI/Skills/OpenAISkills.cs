// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.OpenAI;

/// <summary>OpenAI Skills API.</summary>
public sealed class OpenAISkills : ISkillStore
{
    private readonly OpenAIProvider _provider;

    /// <summary>Creates a skills client.</summary>
    public OpenAISkills(OpenAIProvider provider)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
    }

    /// <summary>Specification version.</summary>
    public string SpecificationVersion => "v4";

    /// <summary>Provider id.</summary>
    public string Provider => _provider.Name + ".skills";

    /// <summary>Uploads skill files as <c>files[]</c>. A display title is warned and omitted.</summary>
    public async Task<UploadSkillResult> UploadSkillAsync(
        UploadSkillCall call,
        CancellationToken cancellationToken
    )
    {
        if (call is null)
        {
            throw new ArgumentNullException(nameof(call));
        }

        var warnings = new List<OperationWarning>();
        if (call.DisplayTitle != null)
        {
            warnings.Add(OperationWarning.Unsupported("displayTitle"));
        }

        using var content = new MultipartFormDataContent();
        MultipartForm.UseUtf8Headers(content);
        foreach (var file in call.Files)
        {
            var bytes = new ByteArrayContent(
                FileDataConversions.ConvertInlineFileDataToUint8Array(file.Data)
            );
            bytes.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            MultipartForm.AddFile(
                content,
                bytes,
                "files[]",
                MultipartForm.Utf8HeaderValue(file.Path ?? "blob")
            );
        }

        var response = await _provider
            .Http.SendBinaryAsync(
                HttpMethod.Post,
                ApiKeys.Combine(_provider.Options.BaseUrl, "skills"),
                content,
                await _provider
                    .CreateOpenAIHeadersAsync(null, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        var skill = ResponseHandlers.ParseJsonResponse(
            Encoding.UTF8.GetString(response.Body),
            200,
            ApiKeys.Combine(_provider.Options.BaseUrl, "skills").AbsoluteUri,
            response.Headers,
            OpenAISkillsApi.OpenAISkillResponseSchema,
            response.RequestBodyValues?.Invoke()
        );
        var metadata = new JsonObject();
        if (skill.DefaultVersion != null)
        {
            metadata["defaultVersion"] = JsonStrings.Node(skill.DefaultVersion);
        }

        metadata["createdAt"] = skill.CreatedAt;
        if (skill.UpdatedAt != null)
        {
            metadata["updatedAt"] = skill.UpdatedAt;
        }

        return new UploadSkillResult(
            new Dictionary<string, string> { ["openai"] = skill.Id },
            name: skill.Name,
            description: skill.Description,
            latestVersion: skill.LatestVersion,
            providerMetadata: new JsonObject { ["openai"] = metadata }.ToElement(),
            warnings: warnings
        );
    }
}

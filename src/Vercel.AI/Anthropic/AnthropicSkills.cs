// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http.Headers;
using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Anthropic;

/// <summary>Anthropic Skills API.</summary>
public sealed class AnthropicSkills : ISkillStore
{
    private readonly ProviderHttp _http;
    private readonly Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> _headers;
    private readonly Func<string> _baseUrl;

    /// <summary>Creates a skills client.</summary>
    public AnthropicSkills(
        ProviderHttp http,
        Func<string> baseUrl,
        Func<IReadOnlyDictionary<string, string?>> headers,
        string provider
    )
        : this(http, baseUrl, WrapHeaders(headers), provider) { }

    /// <summary>Creates a skills client whose provider headers resolve asynchronously on every call.</summary>
    public AnthropicSkills(
        ProviderHttp http,
        Func<string> baseUrl,
        Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers,
        string provider
    )
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _baseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));
        _headers = headers ?? throw new ArgumentNullException(nameof(headers));
        Provider = provider ?? "anthropic.skills";
    }

    /// <summary>Specification version.</summary>
    public string SpecificationVersion => "v4";

    /// <summary>Provider id.</summary>
    public string Provider { get; }

    private static Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> WrapHeaders(
        Func<IReadOnlyDictionary<string, string?>> headers
    )
    {
        if (headers == null)
        {
            throw new ArgumentNullException(nameof(headers));
        }

        return _ => Task.FromResult(headers());
    }

    /// <summary>Uploads skill files, then reads the metadata of the latest version when the response names one.</summary>
    public async Task<UploadSkillResult> UploadSkillAsync(
        UploadSkillCall call,
        CancellationToken cancellationToken
    )
    {
        if (call is null)
        {
            throw new ArgumentNullException(nameof(call));
        }

        using var form = new MultipartFormDataContent();
        MultipartForm.UseUtf8Headers(form);
        if (call.DisplayTitle != null)
        {
            form.Add(new StringContent(call.DisplayTitle), "display_title");
        }

        foreach (var file in call.Files)
        {
            var content = new ByteArrayContent(
                FileDataConversions.ConvertInlineFileDataToUint8Array(file.Data)
            );
            content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            MultipartForm.AddFile(
                form,
                content,
                "files[]",
                MultipartForm.Utf8HeaderValue(file.Path ?? "blob")
            );
        }

        var createUri = new Uri(ApiKeys.Combine(_baseUrl(), "skills").AbsoluteUri);
        var created = await _http
            .SendBinaryAsync(
                HttpMethod.Post,
                createUri,
                form,
                await GetHeadersAsync(cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        var response = ResponseHandlers.ParseJsonResponse(
            System.Text.Encoding.UTF8.GetString(created.Body),
            200,
            createUri.ToString(),
            created.Headers,
            AnthropicSkillsApi.AnthropicSkillResponseSchema,
            created.RequestBodyValues?.Invoke()
        );

        var versionMetadata =
            response.LatestVersion != null
                ? await FetchVersionMetadataAsync(
                        response.Id,
                        response.LatestVersion,
                        cancellationToken
                    )
                    .ConfigureAwait(false)
                : null;

        var providerMetadata = new Dictionary<string, Dictionary<string, string>>
        {
            ["anthropic"] = new Dictionary<string, string>
            {
                ["source"] = response.Source,
                ["createdAt"] = response.CreatedAt,
                ["updatedAt"] = response.UpdatedAt,
            },
        };

        return new UploadSkillResult(
            new Dictionary<string, string> { ["anthropic"] = response.Id },
            response.DisplayTitle,
            versionMetadata?.Name ?? response.Name,
            versionMetadata?.Description ?? response.Description,
            response.LatestVersion,
            JsonStrings.SerializeToElement(providerMetadata)
        );
    }

    private async Task<AnthropicSkillVersionResponse> FetchVersionMetadataAsync(
        string skillId,
        string version,
        CancellationToken cancellationToken
    )
    {
        var response = await _http
            .SendJsonStringAsync(
                HttpMethod.Get,
                ApiKeys.Combine(
                    _baseUrl(),
                    "skills/"
                        + PathSegments.Encode(skillId)
                        + "/versions/"
                        + PathSegments.Encode(version)
                ),
                null,
                await GetHeadersAsync(cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        return ResponseHandlers.ParseJsonResponse(
            response,
            AnthropicSkillsApi.AnthropicSkillVersionResponseSchema
        );
    }

    // upstream's getHeaders: the provider headers are resolved again for each request
    private async Task<IReadOnlyDictionary<string, string?>> GetHeadersAsync(
        CancellationToken cancellationToken
    )
    {
        var copy = new Dictionary<string, string?>();
        foreach (var pair in await _headers(cancellationToken).ConfigureAwait(false))
        {
            copy[pair.Key] = pair.Value;
        }

        copy["anthropic-beta"] = "skills-2025-10-02";
        return copy;
    }
}

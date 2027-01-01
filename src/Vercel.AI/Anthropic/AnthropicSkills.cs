// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http.Headers;
using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Anthropic;

/// <summary>A skill file sent as multipart <c>files[]</c>.</summary>
public sealed class AnthropicSkillFile
{
    /// <summary>Creates a skill file.</summary>
    public AnthropicSkillFile(string path, byte[] data)
    {
        Path = path ?? "skill";
        Data = data ?? Array.Empty<byte>();
    }

    /// <summary>Relative path inside the skill.</summary>
    public string Path { get; }

    /// <summary>File bytes.</summary>
    public byte[] Data { get; }
}

/// <summary>Result of uploading a skill.</summary>
public sealed class AnthropicSkillUpload
{
    /// <summary>Creates an upload result.</summary>
    public AnthropicSkillUpload(
        string id,
        string? name,
        IReadOnlyDictionary<string, string> providerReference,
        string? displayTitle = null,
        string? description = null,
        string? latestVersion = null,
        JsonElement? providerMetadata = null,
        IReadOnlyList<AnthropicWarning>? warnings = null
    )
    {
        Id = id;
        Name = name;
        ProviderReference = providerReference
            ?? throw new ArgumentNullException(nameof(providerReference));
        DisplayTitle = displayTitle;
        Description = description;
        LatestVersion = latestVersion;
        ProviderMetadata = providerMetadata;
        Warnings = warnings ?? Array.Empty<AnthropicWarning>();
    }

    /// <summary>Skill id.</summary>
    public string Id { get; }

    /// <summary>Skill name from the version metadata, or from the skill response when the metadata has none.</summary>
    public string? Name { get; }

    /// <summary>Map from provider name to the skill id. <c>anthropic</c> is set to the skill id.</summary>
    public IReadOnlyDictionary<string, string> ProviderReference { get; }

    /// <summary>Human-readable title of the skill.</summary>
    public string? DisplayTitle { get; }

    /// <summary>Description from the version metadata, or from the skill response when the metadata has none.</summary>
    public string? Description { get; }

    /// <summary>Latest version of the skill.</summary>
    public string? LatestVersion { get; }

    /// <summary>Metadata under <c>anthropic</c>: <c>source</c>, <c>createdAt</c> and <c>updatedAt</c>.</summary>
    public JsonElement? ProviderMetadata { get; }

    /// <summary>Warnings of the call. The upload produces none.</summary>
    public IReadOnlyList<AnthropicWarning> Warnings { get; }
}

/// <summary>Anthropic Skills API.</summary>
public sealed class AnthropicSkills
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
    public async Task<AnthropicSkillUpload> UploadSkillAsync(
        IReadOnlyList<AnthropicSkillFile> files,
        string? displayTitle,
        CancellationToken cancellationToken
    )
    {
        using var form = new MultipartFormDataContent();
        MultipartForm.UseUtf8Headers(form);
        if (displayTitle != null)
        {
            form.Add(new StringContent(displayTitle), "display_title");
        }

        foreach (var file in files)
        {
            var content = new ByteArrayContent(file.Data);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            MultipartForm.AddFile(
                form,
                content,
                "files[]",
                MultipartForm.Utf8HeaderValue(file.Path)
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

        return new AnthropicSkillUpload(
            response.Id,
            versionMetadata?.Name ?? response.Name,
            new Dictionary<string, string> { ["anthropic"] = response.Id },
            response.DisplayTitle,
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

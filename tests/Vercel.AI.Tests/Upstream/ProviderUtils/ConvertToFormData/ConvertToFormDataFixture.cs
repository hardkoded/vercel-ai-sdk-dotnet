// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using System.Text.RegularExpressions;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.ConvertToFormData;

internal static class ConvertToFormDataFixture
{
    public static HttpContent Blob(string text, string type) =>
        new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(text))
        {
            Headers = { ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(type) },
        };

    public static KeyValuePair<string, object?> Entry(string key, object? value) => new(key, value);

    public static List<HttpContent> GetAll(MultipartFormDataContent form, string name) =>
        form.Where(part => NameOf(part) == name).ToList();

    public static bool IsFile(HttpContent? part) =>
        part is not null
        && part.Headers.GetValues("Content-Disposition")
            .Any(value => value.Contains("filename=", StringComparison.Ordinal));

    public static bool Has(MultipartFormDataContent form, string name) =>
        GetAll(form, name).Count > 0;

    public static HttpContent? Get(MultipartFormDataContent form, string name) =>
        GetAll(form, name).FirstOrDefault();

    public static Task<string> GetStringAsync(MultipartFormDataContent form, string name) =>
        Get(form, name)!.ReadAsStringAsync();

    private static string? NameOf(HttpContent part)
    {
        foreach (var disposition in part.Headers.GetValues("Content-Disposition"))
        {
            var match = Regex.Match(disposition, "(?<![a-z])name=\"?([^\";]*)\"?");
            if (match.Success)
            {
                return match.Groups[1].Value;
            }
        }

        return null;
    }
}

// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Vercel.AI.ProviderUtils;

/// <summary>Builds multipart parts whose names cannot break out of the <c>Content-Disposition</c> header.</summary>
internal static class MultipartForm
{
    /// <summary>
    /// Quotes a field or file name like the WHATWG <c>FormData</c> encoder that upstream uses:
    /// a double quote, CR, and LF become <c>%22</c>, <c>%0D</c>, and <c>%0A</c>.
    /// </summary>
    public static string Quote(string value)
    {
        var escaped = (value ?? string.Empty)
            .Replace("\"", "%22")
            .Replace("\r", "%0D")
            .Replace("\n", "%0A");
        return "\"" + escaped + "\"";
    }

    /// <summary>Adds a file part with a quoted <c>name</c> and <c>filename</c>.</summary>
    public static void AddFile(
        MultipartFormDataContent form,
        HttpContent content,
        string name,
        string fileName
    )
    {
        content.Headers.Remove("Content-Disposition");
        content.Headers.TryAddWithoutValidation(
            "Content-Disposition",
            "form-data; name=" + Quote(name) + "; filename=" + Quote(fileName)
        );
        form.Add(content);
    }

    /// <summary>
    /// Makes a header value reach the wire as UTF-8, like the <c>FormData</c> encoder that upstream uses. The
    /// form must also pass through <see cref="UseUtf8Headers"/>.
    /// </summary>
    public static string Utf8HeaderValue(string value)
    {
#if NET
        return value;
#else
        // netstandard2.0 writes headers as Latin-1 and has no HeaderEncodingSelector. Re-read the UTF-8 bytes as
        // Latin-1 characters so the wire bytes are UTF-8.
        return System
            .Text.Encoding.GetEncoding("ISO-8859-1")
            .GetString(System.Text.Encoding.UTF8.GetBytes(value));
#endif
    }

    /// <summary>Writes the part headers as UTF-8 where the default is Latin-1.</summary>
    public static void UseUtf8Headers(MultipartFormDataContent form)
    {
#if NET
        form.HeaderEncodingSelector = static (_, _) => System.Text.Encoding.UTF8;
#endif
    }

    /// <summary>
    /// Converts an input dictionary to multipart form data. Maps to <c>convertToFormData</c>. A null value is
    /// skipped, a single-element array is added as a single value, and a multi-element array is added with a
    /// <c>[]</c> suffix unless <paramref name="useArrayBrackets"/> is false. A value is an
    /// <see cref="HttpContent"/> (a blob, sent with the file name <c>blob</c>), a <see cref="MultipartFile"/>, or
    /// text.
    /// </summary>
    public static MultipartFormDataContent ConvertToFormData(
        IEnumerable<KeyValuePair<string, object?>> input,
        bool useArrayBrackets = true
    )
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        var formData = new MultipartFormDataContent();
        UseUtf8Headers(formData);
        try
        {
            foreach (var pair in input)
            {
                if (pair.Value is null)
                {
                    continue;
                }

                if (pair.Value is IEnumerable items and not string)
                {
                    var values = items.Cast<object?>().ToList();
                    if (values.Count == 1)
                    {
                        Append(formData, pair.Key, values[0] ?? "null");
                        continue;
                    }

                    var arrayKey = useArrayBrackets ? pair.Key + "[]" : pair.Key;
                    foreach (var item in values)
                    {
                        // FormData writes a null array element as the text "null".
                        Append(formData, arrayKey, item ?? "null");
                    }

                    continue;
                }

                Append(formData, pair.Key, pair.Value);
            }
        }
        catch
        {
            formData.Dispose();
            throw;
        }

        return formData;
    }

    private static void Append(MultipartFormDataContent formData, string name, object? value)
    {
        name = Utf8HeaderValue(name);
        if (value is HttpContent blob)
        {
            value = new MultipartFile(blob);
        }

        if (value is MultipartFile file)
        {
            AddFile(formData, file.Content, name, Utf8HeaderValue(file.FileName));
            return;
        }

        var content = new StringContent(
            Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty
        );
        content.Headers.ContentType = null;
        content.Headers.TryAddWithoutValidation(
            "Content-Disposition",
            "form-data; name=" + Quote(name)
        );
        formData.Add(content);
    }
}

/// <summary>A blob with a file name. Maps to a <c>File</c> value in <c>FormData</c>.</summary>
internal sealed record MultipartFile(HttpContent Content, string FileName = "blob");

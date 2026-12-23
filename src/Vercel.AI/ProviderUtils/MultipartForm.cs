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
#if NET
        // The WHATWG FormData encoder that upstream uses writes names as UTF-8; the default is Latin-1.
        formData.HeaderEncodingSelector = static (_, _) => System.Text.Encoding.UTF8;
#endif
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
#if !NET
        // netstandard2.0 writes headers as Latin-1 and has no HeaderEncodingSelector. Re-read the UTF-8 bytes of
        // the name as Latin-1 characters so the wire bytes are UTF-8, like the FormData encoder upstream uses.
        name = System
            .Text.Encoding.GetEncoding("ISO-8859-1")
            .GetString(System.Text.Encoding.UTF8.GetBytes(name));
#endif
        if (value is HttpContent blob)
        {
            value = new MultipartFile(blob);
        }

        if (value is MultipartFile file)
        {
            var fileName = file.FileName;
#if !NET
            fileName = System
                .Text.Encoding.GetEncoding("ISO-8859-1")
                .GetString(System.Text.Encoding.UTF8.GetBytes(fileName));
#endif
            AddFile(formData, file.Content, name, fileName);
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

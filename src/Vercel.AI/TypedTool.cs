// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.Prompt;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI;

// The typed forms of `tool()`. Upstream infers the types from a schema; here the schema comes from the type.
public sealed partial class Tool
{
    /// <summary>
    /// Creates a tool whose input schema comes from <typeparamref name="TInput"/>. The input of a call is deserialized before
    /// <paramref name="execute"/> runs, and its result is serialized to JSON. Maps to <c>tool()</c>.
    /// <see cref="OutputSchema"/> stays unset; set it with <see cref="JsonSchemas.FromType{T}"/> to declare one.
    /// </summary>
    /// <param name="name">Tool name.</param>
    /// <param name="description">Tool description.</param>
    /// <param name="execute">Runs the tool.</param>
    /// <param name="strict">Responses strict mode.</param>
    /// <param name="needsApproval">Decides for each call, from its input, whether it needs approval.</param>
    /// <param name="serializerOptions">Options that shape the schema and convert the input and the result. Defaults to <see cref="JsonSchemas.TypeOptions"/>.</param>
    public static Tool Function<TInput, TOutput>(
        string name,
        string? description,
        Func<TInput, CancellationToken, Task<TOutput>> execute,
        bool? strict = null,
        Func<TInput, ToolNeedsApprovalOptions, Task<bool>>? needsApproval = null,
        JsonSerializerOptions? serializerOptions = null
    )
    {
        if (execute is null)
        {
            throw new ArgumentNullException(nameof(execute));
        }

        return Typed<TInput>(
            name,
            description,
            async (input, cancellationToken) =>
                TypedJson.Serialize(
                    await execute(Read<TInput>(input, serializerOptions), cancellationToken)
                        .ConfigureAwait(false),
                    serializerOptions
                ),
            strict,
            needsApproval,
            serializerOptions
        );
    }

    /// <summary>
    /// Creates a typed tool that receives the options of the call, such as its messages. See <see cref="ExecuteWithOptions"/>.
    /// </summary>
    /// <param name="name">Tool name.</param>
    /// <param name="description">Tool description.</param>
    /// <param name="execute">Runs the tool.</param>
    /// <param name="strict">Responses strict mode.</param>
    /// <param name="needsApproval">Decides for each call, from its input, whether it needs approval.</param>
    /// <param name="serializerOptions">Options that shape the schema and convert the input and the result. Defaults to <see cref="JsonSchemas.TypeOptions"/>.</param>
    public static Tool Function<TInput, TOutput>(
        string name,
        string? description,
        Func<TInput, ToolExecutionOptions, Task<TOutput>> execute,
        bool? strict = null,
        Func<TInput, ToolNeedsApprovalOptions, Task<bool>>? needsApproval = null,
        JsonSerializerOptions? serializerOptions = null
    )
    {
        if (execute is null)
        {
            throw new ArgumentNullException(nameof(execute));
        }

        var tool = Typed<TInput>(name, description, null, strict, needsApproval, serializerOptions);
        tool.ExecuteWithOptions = async (input, options) =>
            TypedJson.Serialize(
                await execute(Read<TInput>(input, serializerOptions), options)
                    .ConfigureAwait(false),
                serializerOptions
            );
        return tool;
    }

    /// <summary>
    /// Creates a typed tool that streams its results. Each one but the last is a preliminary result. See <see cref="ExecuteStream"/>.
    /// </summary>
    /// <param name="name">Tool name.</param>
    /// <param name="description">Tool description.</param>
    /// <param name="execute">Runs the tool.</param>
    /// <param name="strict">Responses strict mode.</param>
    /// <param name="needsApproval">Decides for each call, from its input, whether it needs approval.</param>
    /// <param name="serializerOptions">Options that shape the schema and convert the input and the results. Defaults to <see cref="JsonSchemas.TypeOptions"/>.</param>
    public static Tool Function<TInput, TOutput>(
        string name,
        string? description,
        Func<TInput, ToolExecutionOptions, IAsyncEnumerable<TOutput>> execute,
        bool? strict = null,
        Func<TInput, ToolNeedsApprovalOptions, Task<bool>>? needsApproval = null,
        JsonSerializerOptions? serializerOptions = null
    )
    {
        if (execute is null)
        {
            throw new ArgumentNullException(nameof(execute));
        }

        var tool = Typed<TInput>(name, description, null, strict, needsApproval, serializerOptions);
        tool.ExecuteStream = (input, options) =>
            SerializeEach(
                execute(Read<TInput>(input, serializerOptions), options),
                serializerOptions
            );
        return tool;
    }

    /// <summary>
    /// Creates a typed tool that the caller runs, so it has no executor. <see cref="OutputSchema"/> comes from
    /// <typeparamref name="TOutput"/>.
    /// </summary>
    /// <param name="name">Tool name.</param>
    /// <param name="description">Tool description.</param>
    /// <param name="strict">Responses strict mode.</param>
    /// <param name="needsApproval">Decides for each call, from its input, whether it needs approval.</param>
    /// <param name="serializerOptions">Options that shape the schemas and convert the input. Defaults to <see cref="JsonSchemas.TypeOptions"/>.</param>
    public static Tool Function<TInput, TOutput>(
        string name,
        string? description,
        bool? strict = null,
        Func<TInput, ToolNeedsApprovalOptions, Task<bool>>? needsApproval = null,
        JsonSerializerOptions? serializerOptions = null
    )
    {
        var tool = Typed<TInput>(name, description, null, strict, needsApproval, serializerOptions);
        tool.OutputSchema = JsonSchemas.FromType<TOutput>(serializerOptions);
        return tool;
    }

    /// <summary>
    /// Creates a typed tool without an executor or an output schema, such as one whose calls the application answers.
    /// </summary>
    /// <param name="name">Tool name.</param>
    /// <param name="description">Tool description.</param>
    /// <param name="strict">Responses strict mode.</param>
    /// <param name="needsApproval">Decides for each call, from its input, whether it needs approval.</param>
    /// <param name="serializerOptions">Options that shape the schema and convert the input. Defaults to <see cref="JsonSchemas.TypeOptions"/>.</param>
    public static Tool Function<TInput>(
        string name,
        string? description,
        bool? strict = null,
        Func<TInput, ToolNeedsApprovalOptions, Task<bool>>? needsApproval = null,
        JsonSerializerOptions? serializerOptions = null
    )
    {
        return Typed<TInput>(name, description, null, strict, needsApproval, serializerOptions);
    }

    private static Tool Typed<TInput>(
        string name,
        string? description,
        Func<JsonElement, CancellationToken, Task<string>>? execute,
        bool? strict,
        Func<TInput, ToolNeedsApprovalOptions, Task<bool>>? needsApproval,
        JsonSerializerOptions? serializerOptions
    )
    {
        var tool = new Tool(
            name,
            description,
            JsonSchemas.FromType<TInput>(serializerOptions),
            execute,
            strict
        )
        {
            ToModelOutput = ToModelOutputValue,
            // An input that does not fit the type makes the call invalid, as a Zod schema does.
            InputTransform = input =>
            {
                Read<TInput>(input, serializerOptions);
                return input;
            },
        };
        if (needsApproval != null)
        {
            tool.NeedsApprovalFunction = (input, options) =>
                needsApproval(Read<TInput>(input, serializerOptions), options);
        }

        return tool;
    }

    // A string result reaches the model as text and any other result as JSON, as `createToolModelOutput` does.
    internal static ToolModelOutput ToModelOutputValue(ToolModelOutputCall call)
    {
        var json = call.Output as string ?? "null";
        try
        {
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
            using var document = JsonStrings.ParseDocument(json);
#pragma warning restore RS0030
            return document.RootElement.ValueKind == JsonValueKind.String
                ? new TextToolModelOutput(document.RootElement.GetStringValue()!)
                : new JsonToolModelOutput(document.RootElement.Clone());
        }
        catch (JsonException)
        {
            // Not JSON, so it is the text itself.
            return new TextToolModelOutput(json);
        }
    }

    private static TInput Read<TInput>(JsonElement input, JsonSerializerOptions? serializerOptions)
    {
        return input.Deserialize<TInput>(serializerOptions ?? JsonSchemas.TypeOptions)!;
    }

    private static async IAsyncEnumerable<string> SerializeEach<TOutput>(
        IAsyncEnumerable<TOutput> outputs,
        JsonSerializerOptions? serializerOptions,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        await foreach (
            var output in outputs.WithCancellation(cancellationToken).ConfigureAwait(false)
        )
        {
            yield return TypedJson.Serialize(output, serializerOptions);
        }
    }
}

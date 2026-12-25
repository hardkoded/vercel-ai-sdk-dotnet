// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using Vercel.AI.AspNetCore;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Ui;

/// <summary>Options of <see cref="DirectChatTransport"/>. Maps to <c>DirectChatTransportOptions</c>.</summary>
public class DirectChatTransportOptions
{
    /// <summary>The agent to use for generating responses. Maps to <c>agent</c>.</summary>
    public IAgent? Agent { get; init; }

    /// <summary>
    /// The UI message stream options, the <c>...UIMessageStreamOptions</c> rest of the upstream options.
    /// Its <see cref="UIMessageStreamOptions.OnFinish"/> is ignored, and its
    /// <see cref="UIMessageStreamOptions.OriginalMessages"/> default to the validated messages.
    /// </summary>
    public UIMessageStreamOptions? UIMessageStreamOptions { get; init; }
}

/// <summary>Options of <see cref="DirectChatTransport{TCallOptions}"/>. Maps to <c>DirectChatTransportOptions</c> with a <c>CALL_OPTIONS</c> type.</summary>
/// <typeparam name="TCallOptions">The type of the call options of the agent. Maps to <c>CALL_OPTIONS</c>.</typeparam>
public class DirectChatTransportOptions<TCallOptions>
{
    /// <summary>The agent to use for generating responses. Maps to <c>agent</c>.</summary>
    public IAgent<TCallOptions>? Agent { get; init; }

    /// <summary>Options to pass to the agent when calling it. Maps to <c>options</c>.</summary>
    public TCallOptions? Options { get; init; }

    /// <summary>
    /// The UI message stream options, the <c>...UIMessageStreamOptions</c> rest of the upstream options.
    /// Its <see cref="UIMessageStreamOptions.OnFinish"/> is ignored, and its
    /// <see cref="UIMessageStreamOptions.OriginalMessages"/> default to the validated messages.
    /// </summary>
    public UIMessageStreamOptions? UIMessageStreamOptions { get; init; }
}

/// <summary>
/// A transport that directly communicates with an <see cref="IAgent"/> in-process, without going through HTTP.
/// Useful for server-side rendering, testing without network and single-process applications. Maps to <c>DirectChatTransport</c>.
/// </summary>
public class DirectChatTransport : IChatTransport
{
    private readonly IAgent _agent;
    private readonly UIMessageStreamOptions? _uiMessageStreamOptions;

    /// <summary>Creates a transport.</summary>
    public DirectChatTransport(DirectChatTransportOptions options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        _agent = options.Agent
            ?? throw new ArgumentException("Agent is required.", nameof(options));
        _uiMessageStreamOptions = options.UIMessageStreamOptions;
    }

    /// <inheritdoc />
    public bool ResumeStreamIsReplay => false;

    /// <inheritdoc />
    public void Close() { }

    /// <inheritdoc />
    public Task<IAsyncEnumerable<JsonObject>> SendMessagesAsync(
        ChatTransportSendMessagesOptions options,
        CancellationToken cancellationToken = default
    ) =>
        DirectChatTransportCore.SendMessagesAsync(
            options,
            _agent.Tools,
            _uiMessageStreamOptions,
            (messages, abortSignal) => _agent.Stream(messages, cancellationToken, abortSignal),
            cancellationToken
        );

    /// <summary>
    /// Direct transport does not support reconnection since there is no persistent server-side stream to reconnect to.
    /// Always returns null.
    /// </summary>
    public Task<IAsyncEnumerable<JsonObject>?> ReconnectToStreamAsync(
        ChatTransportReconnectToStreamOptions options,
        CancellationToken cancellationToken = default
    ) => Task.FromResult<IAsyncEnumerable<JsonObject>?>(null);
}

/// <summary>
/// A <see cref="DirectChatTransport"/> for an agent that takes call options. Maps to <c>DirectChatTransport</c> with a <c>CALL_OPTIONS</c> type.
/// </summary>
/// <typeparam name="TCallOptions">The type of the call options of the agent. Maps to <c>CALL_OPTIONS</c>.</typeparam>
public class DirectChatTransport<TCallOptions> : IChatTransport
{
    private readonly IAgent<TCallOptions> _agent;
    private readonly TCallOptions? _agentOptions;
    private readonly UIMessageStreamOptions? _uiMessageStreamOptions;

    /// <summary>Creates a transport.</summary>
    public DirectChatTransport(DirectChatTransportOptions<TCallOptions> options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        _agent = options.Agent
            ?? throw new ArgumentException("Agent is required.", nameof(options));
        _agentOptions = options.Options;
        _uiMessageStreamOptions = options.UIMessageStreamOptions;
    }

    /// <inheritdoc />
    public bool ResumeStreamIsReplay => false;

    /// <inheritdoc />
    public void Close() { }

    /// <inheritdoc />
    public Task<IAsyncEnumerable<JsonObject>> SendMessagesAsync(
        ChatTransportSendMessagesOptions options,
        CancellationToken cancellationToken = default
    ) =>
        DirectChatTransportCore.SendMessagesAsync(
            options,
            _agent.Tools,
            _uiMessageStreamOptions,
            (messages, abortSignal) =>
                _agent.Stream(messages, _agentOptions!, cancellationToken, abortSignal),
            cancellationToken
        );

    /// <summary>
    /// Direct transport does not support reconnection since there is no persistent server-side stream to reconnect to.
    /// Always returns null.
    /// </summary>
    public Task<IAsyncEnumerable<JsonObject>?> ReconnectToStreamAsync(
        ChatTransportReconnectToStreamOptions options,
        CancellationToken cancellationToken = default
    ) => Task.FromResult<IAsyncEnumerable<JsonObject>?>(null);
}

// The body of sendMessages shared by both transports: the .NET split of the generic CALL_OPTIONS parameter.
internal static class DirectChatTransportCore
{
    internal static async Task<IAsyncEnumerable<JsonObject>> SendMessagesAsync(
        ChatTransportSendMessagesOptions options,
        IReadOnlyList<Tool>? agentTools,
        UIMessageStreamOptions? streamOptions,
        Func<IReadOnlyList<ModelMessage>, Vercel.AI.Util.AbortSignal?, StreamTextResult> stream,
        CancellationToken cancellationToken
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        // A JS Record cannot repeat a key: the last tool of a name wins.
        Dictionary<string, Tool>? tools = null;
        if (agentTools is not null)
        {
            tools = new Dictionary<string, Tool>(StringComparer.Ordinal);
            foreach (var tool in agentTools)
            {
                tools[tool.Name] = tool;
            }
        }

        // Validate the incoming UI messages
        var validatedMessages = await UIMessageValidation
            .ValidateUIMessagesForAgentAsync(
                new ValidateUIMessagesOptions { Messages = options.Messages, Tools = tools }
            )
            .ConfigureAwait(false);

        // Convert UI messages to model messages
        var modelMessages = UIMessageConversion.ConvertToModelMessages(
            validatedMessages,
            new ConvertToModelMessagesOptions { Tools = tools }
        );

        // Stream from the agent
        var link = HttpChatTransport.LinkSignal(options.AbortSignal, cancellationToken);
        StreamTextResult result;
        try
        {
            result = stream(modelMessages, link.Signal);
        }
        catch
        {
            link.Dispose();
            throw;
        }

        // Return the UI message stream
#pragma warning disable CS0618
        var chunkOptions = new UIMessageStreamOptions
        {
            Tools = agentTools,
            SendReasoning = streamOptions?.SendReasoning ?? true,
            SendSources = streamOptions?.SendSources ?? false,
            SendStart = streamOptions?.SendStart ?? true,
            SendFinish = streamOptions?.SendFinish ?? true,
            OnError = streamOptions?.OnError,
            RedactToolErrors = streamOptions?.RedactToolErrors,
            MessageMetadata = streamOptions?.MessageMetadata,
            GenerateMessageId = streamOptions?.GenerateMessageId,
            OriginalMessages = streamOptions?.OriginalMessages ?? validatedMessages,
            OnStepEnd = streamOptions?.OnStepEnd,
            OnStepFinish = streamOptions?.OnStepFinish,
            OnEnd = streamOptions?.OnEnd,
        };
#pragma warning restore CS0618

        var chunks = UIMessageStreamConverter.ToUIMessageStream(
            result.Stream(cancellationToken),
            chunkOptions,
            cancellationToken
        );
        return new CancelUnreadEnumerable<JsonObject>(
            ReleaseLinkAsync(chunks, link, cancellationToken),
            async () =>
            {
                try
                {
                    // disposed directly, so an error of OnEnd reaches the caller
                    await chunks.GetAsyncEnumerator().DisposeAsync().ConfigureAwait(false);
                }
                finally
                {
                    link.Dispose();
                }
            }
        );
    }

    // Releases the link when the response stream ends or the consumer stops.
    private static async IAsyncEnumerable<JsonObject> ReleaseLinkAsync(
        IAsyncEnumerable<JsonObject> source,
        HttpChatTransport.LinkedAbortSignal link,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        try
        {
            await foreach (
                var chunk in source.WithCancellation(cancellationToken).ConfigureAwait(false)
            )
            {
                yield return chunk;
            }
        }
        finally
        {
            link.Dispose();
        }
    }
}

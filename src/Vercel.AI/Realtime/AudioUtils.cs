// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI;

/// <summary>PCM16 audio helpers. Maps to <c>audio-utils.ts</c>.</summary>
public static class AudioUtils
{
    /// <summary>
    /// Converts float samples in the range [-1, 1] to a base64 encoded PCM16 string (16-bit signed, little-endian).
    /// Maps to <c>encodeRealtimeAudio</c>.
    /// </summary>
    public static string EncodeRealtimeAudio(float[] float32Array)
    {
        if (float32Array == null)
        {
            throw new ArgumentNullException(nameof(float32Array));
        }

        var bytes = new byte[float32Array.Length * 2];
        for (var i = 0; i < float32Array.Length; i++)
        {
            // DataView.setInt16 writes 0 for NaN.
            var sample = float.IsNaN(float32Array[i]) ? 0f : float32Array[i];
            var s = Math.Max(-1f, Math.Min(1f, sample));
            // DataView.setInt16 truncates toward zero.
            var value = (short)(s < 0 ? s * 0x8000 : (double)s * 0x7fff);
            bytes[i * 2] = (byte)(value & 0xff);
            bytes[(i * 2) + 1] = (byte)((value >> 8) & 0xff);
        }

        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Converts a base64 encoded PCM16 string back to float samples in the range [-1, 1]. Maps to
    /// <c>decodeRealtimeAudio</c>.
    /// </summary>
    public static float[] DecodeRealtimeAudio(string base64Audio)
    {
        if (base64Audio == null)
        {
            throw new ArgumentNullException(nameof(base64Audio));
        }

        var bytes = ByteEncoding.Atob(base64Audio);
        if (bytes.Length % 2 != 0)
        {
            // `new Int16Array(buffer)` throws a RangeError for a partial sample.
            throw new FormatException("Realtime PCM16 audio must hold whole 16-bit samples");
        }

        var float32 = new float[bytes.Length / 2];
        for (var i = 0; i < float32.Length; i++)
        {
            var pcm16 = (short)(bytes[i * 2] | (bytes[(i * 2) + 1] << 8));
            float32[i] = pcm16 / 32768f;
        }

        return float32;
    }

    /// <summary>Resamples audio by linear interpolation. Suitable for voice. Maps to <c>resampleAudio</c>.</summary>
    public static float[] ResampleAudio(float[] input, int inputRate, int outputRate)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        if (inputRate == outputRate)
        {
            return input;
        }

        var ratio = (double)inputRate / outputRate;
        var outputLength = (int)Math.Round(input.Length / ratio, MidpointRounding.AwayFromZero);
        var output = new float[outputLength];
        for (var i = 0; i < outputLength; i++)
        {
            var srcIndex = i * ratio;
            var srcIndexFloor = (int)Math.Floor(srcIndex);
            var srcIndexCeil = Math.Min(srcIndexFloor + 1, input.Length - 1);
            var fraction = srcIndex - srcIndexFloor;
            output[i] = (float)(
                (input[srcIndexFloor] * (1 - fraction)) + (input[srcIndexCeil] * fraction)
            );
        }

        return output;
    }
}

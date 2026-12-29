// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Util;

namespace Vercel.AI.ProviderUtils;

/// <summary>Maps to <c>load-setting.ts</c>.</summary>
internal static class SettingLoader
{
    /// <summary>
    /// Returns <paramref name="settingValue"/>, then the environment variable. Throws <see cref="LoadSettingError"/>
    /// when neither is set. Maps to <c>loadSetting</c>.
    /// </summary>
    internal static string LoadSetting(
        string? settingValue,
        string environmentVariableName,
        string settingName,
        string description
    ) =>
        settingValue
        ?? Environment.GetEnvironmentVariable(environmentVariableName)
        ?? throw new LoadSettingError(
            $"{description} setting is missing. Pass it using the '{settingName}' parameter or the {environmentVariableName} environment variable."
        );
}

// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license.
using System;
using System.Configuration;
using System.Security;
using Microsoft.Dynamics365.UIAutomation.Browser;

namespace Microsoft.Dynamics365.UIAutomation.Sample
{
    /// <summary>
    /// Helper to read environment-specific configuration values.
    /// Priority: ENV var `TEST_ENVIRONMENT` -> appSettings["Environment"] -> "Default"
    /// Lookup order for keys: {Environment}.{Key} -> {Key}
    /// </summary>
    public static class EnvironmentSettings
    {
        private static string CurrentEnvironment
        {
            get
            {
                var env = System.Environment.GetEnvironmentVariable("TEST_ENVIRONMENT");
                if (string.IsNullOrWhiteSpace(env))
                {
                    env = ConfigurationManager.AppSettings["Environment"];
                }

                return string.IsNullOrWhiteSpace(env) ? "Default" : env;
            }
        }

        public static string Get(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return null;

            var prefixed = $"{CurrentEnvironment}.{key}";
            var value = ConfigurationManager.AppSettings[prefixed];

            if (!string.IsNullOrWhiteSpace(value))
                return value;

            return ConfigurationManager.AppSettings[key];
        }

        public static SecureString GetSecure(string key)
        {
            var value = Get(key) ?? string.Empty;
            return value.ToSecureString();
        }
    }
}

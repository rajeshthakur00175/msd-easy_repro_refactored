// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license.

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Dynamics365.UIAutomation.Api.UCI;
using Microsoft.Dynamics365.UIAutomation.Browser;
using System;
using System.Security;

namespace Microsoft.Dynamics365.UIAutomation.Sample.UCI
{
    [TestClass]
    public class PortalAdminUci
    {
        private readonly SecureString _username = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.GetSecure("OnlineUsername");
        private readonly SecureString _password = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.GetSecure("OnlinePassword");
        private readonly SecureString _mfaSecretKey = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.GetSecure("MfaSecretKey");
        private readonly Uri _xrmUri = new Uri(Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.Get("OnlineCrmUrl"));

        [TestMethod]
        public void UCITestOpenPortalAdmin()
        {
            var client = new WebClient(TestSettings.Options);

            // The performance widget overlays on top of these settings. In order for them to be clickable, you have to disable PerformanceMode on these tests.
            // Otherwise, you get the following error: OpenQA.Selenium.ElementClickInterceptedException: element click intercepted
            client.Browser.Options.UCIPerformanceMode = false;

            using (var xrmApp = new XrmApp(client))
            {
                xrmApp.OnlineLogin.Login(_xrmUri, _username, _password, _mfaSecretKey);
                xrmApp.Navigation.OpenApp(UCIAppName.Sales);
                xrmApp.Navigation.OpenPortalAdmin();
            }
        }
    }
}
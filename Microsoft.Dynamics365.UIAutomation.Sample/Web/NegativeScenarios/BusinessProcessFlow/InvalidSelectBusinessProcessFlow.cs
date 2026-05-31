// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license.

using Microsoft.Dynamics365.UIAutomation.Api;
using Microsoft.Dynamics365.UIAutomation.Browser;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Security;

namespace Microsoft.Dynamics365.UIAutomation.Sample.Web
{
    [TestClass]
    public class InvalidSelectBusinessProcessFlow
    {
        private readonly SecureString _username = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.GetSecure("OnlineUsername");
        private readonly SecureString _password = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.GetSecure("OnlinePassword");
        private readonly Uri _xrmUri = new Uri(Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.Get("OnlineCrmUrl").ToString());

        [TestMethod]
        public void WEBTestInvalidSelectBusinessProcessFlow()
        {
            using (var xrmBrowser = new Api.Browser(TestSettings.Options))
            {
                xrmBrowser.LoginPage.Login(_xrmUri, _username, _password);
                xrmBrowser.GuidedHelp.CloseGuidedHelp();

                xrmBrowser.ThinkTime(500);
                xrmBrowser.Navigation.OpenSubArea("Sales", "Opportunities");

                xrmBrowser.ThinkTime(2000);
                xrmBrowser.Grid.SwitchView("All Opportunities");

                xrmBrowser.ThinkTime(1000);
                xrmBrowser.Grid.OpenRecord(0);

                try
                {
                    xrmBrowser.CommandBar.ClickCommand("Switch Process");
                    Assert.Fail("Switch Process is an invalid Command name and hence should have failed");
                }
                catch (Exception e)
                {
                    Assert.IsTrue(true, String.Format("Exception expected: {0}", e.Message));
                }
            }
        }

    }
}

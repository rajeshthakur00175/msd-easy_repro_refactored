// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license.

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Dynamics365.UIAutomation.Api;
using Microsoft.Dynamics365.UIAutomation.Browser;
using System;
using System.Security;

namespace Microsoft.Dynamics365.UIAutomation.Sample.Web
{
    [TestClass]
    public class InvalidRunWorkFlow
    {

        private readonly SecureString _username = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.GetSecure("OnlineUsername");
        private readonly SecureString _password = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.GetSecure("OnlinePassword");
        private readonly Uri _xrmUri = new Uri(Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.Get("OnlineCrmUrl").ToString());

        [TestMethod]
        public void WEBTestInvalidRunWorkFlow()
        {
            using (var xrmBrowser = new Api.Browser(TestSettings.Options))
            {
                xrmBrowser.LoginPage.Login(_xrmUri, _username, _password);
                xrmBrowser.GuidedHelp.CloseGuidedHelp();

                xrmBrowser.Navigation.OpenSubArea("Sales", "Accounts");

                xrmBrowser.Grid.SwitchView("Active Accounts");

                xrmBrowser.Grid.OpenRecord(0);

                xrmBrowser.CommandBar.ClickCommand("Run Workflow", "", true);

                try
                {
                    xrmBrowser.Dialogs.RunWorkflow("Account Number");
                    Assert.Fail("Account Number is an invalid Process name and hence should have failed");
                }
                catch (Exception e)
                {
                    Assert.IsTrue(true, String.Format("Exception expected: {0}", e.Message));
                }
            }
        }
    }
}
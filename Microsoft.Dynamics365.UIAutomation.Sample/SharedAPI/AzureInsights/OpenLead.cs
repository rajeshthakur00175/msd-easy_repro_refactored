// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license.

using Microsoft.Dynamics365.UIAutomation.Browser;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Security;

namespace Microsoft.Dynamics365.UIAutomation.Sample.SharedAPI
{
    [TestClass]
    public class OpenLeadforAzure
    {

        private readonly SecureString _username = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.GetSecure("OnlineUsername");
        private readonly SecureString _password = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.GetSecure("OnlinePassword");
        private readonly Uri _xrmUri = new Uri(Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.Get("OnlineCrmUrl").ToString());
        private readonly string _azureKey = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.Get("AzureKey").ToString();

        [TestMethod]
        public void SharedTestOpenActiveLead()
        {
            using (var xrmBrowser = new Api.Browser(TestSettings.Options))
            {
                xrmBrowser.LoginPage.Login(_xrmUri, _username, _password);
                xrmBrowser.GuidedHelp.CloseGuidedHelp();
                
                xrmBrowser.Navigation.OpenSubArea("Sales", "Leads");
                
                xrmBrowser.Grid.SwitchView("All Leads");
                
                xrmBrowser.Grid.OpenRecord(0);


                var telemetry = new Microsoft.ApplicationInsights.TelemetryClient();
                telemetry.InstrumentationKey = _azureKey;


                foreach (ICommandResult result in xrmBrowser.CommandResults)
                {
                    
                    var properties = new Dictionary<string, string>();
                    var metrics = new Dictionary<string, double>();

                    properties.Add("StartTime", result.StartTime.Value.ToLongDateString());
                    properties.Add("EndTime", result.StopTime.Value.ToLongDateString());

                    metrics.Add("ThinkTime", result.ThinkTime);
                    metrics.Add("TransitionTime", result.TransitionTime);
                    metrics.Add("ExecutionTime", result.ExecutionTime);
                    metrics.Add("ExecutionAttempts", result.ExecutionAttempts);

                    telemetry.TrackEvent(result.CommandName, properties, metrics);
                                      
                }

                telemetry.Flush();
            }
        }
    }
}
using System;
using System.Configuration;
using System.Security;
using Microsoft.Dynamics365.UIAutomation.Api.UCI;
using Microsoft.Dynamics365.UIAutomation.Browser;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Microsoft.Dynamics365.UIAutomation.Sample.UCI
{
    [TestClass]
    public class LoginWhitoutTestBase
    {
        private readonly SecureString _username = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.GetSecure("OnlineUsername");
        private readonly SecureString _password = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.GetSecure("OnlinePassword");
        private readonly SecureString _mfaSecretKey = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.GetSecure("MfaSecretKey");
        private readonly Uri _xrmUri = new Uri(Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.Get("OnlineCrmUrl"));

        [TestMethod]
        public void LoginFail_DontPassMfaSecretKey()
        {
            var requireMfa = Microsoft.Dynamics365.UIAutomation.Sample.EnvironmentSettings.Get("MfaSecretKey") != null;
            if(!requireMfa) 
                return;
            
            var client = new WebClient(TestSettings.Options);
            using (var xrmApp = new XrmApp(client))
            {
                try
                {
                    xrmApp.OnlineLogin.Login(_xrmUri, _username, _password);
                }
                catch (InvalidOperationException e)
                {
                    var errorMessage = "The application is wait for the OTC but your MFA-SecretKey is not set.";
                    Assert.IsTrue(e.Message.Contains(errorMessage));
                }
            }
        }
        
        [TestMethod]
        public void LoginSuccess_PassMfaSecretKey()
        {
            var client = new WebClient(TestSettings.Options);
            using (var xrmApp = new XrmApp(client))
            {
                xrmApp.OnlineLogin.Login(_xrmUri, _username, _password, _mfaSecretKey);

                xrmApp.Navigation.OpenApp(UCIAppName.Sales);
            }
        }
    }
}
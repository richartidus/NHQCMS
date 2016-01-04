using System;
using System.Configuration;
using Microsoft.SharePoint.Client;

namespace DocumentMigrationTool.Migration
{
    static class SharePoint
    {
        public static ClientContext Context { get; private set; }

        public static void Initialise()
        {
            var sharePointSiteUrl = ConfigurationManager.AppSettings["SharePoint_Site_Url"];

            var sharePointAddress = default(Uri);
            if (!Uri.TryCreate(sharePointSiteUrl, UriKind.Absolute, out sharePointAddress))
            {
                throw new Exception("SharePoint_Site_Url is in an invalid format.");
            }

            var loginInfo = GetFormsAuthenticationLoginInfo();

            Context = new ClientContext(sharePointAddress)
            {
                AuthenticationMode = ClientAuthenticationMode.FormsAuthentication,
                FormsAuthenticationLoginInfo = loginInfo
            };
        }

        public static void VerifySite()
        {
            ConsoleHelpers.WriteTitle("Connecting to SharePoint site");

            Output.Write("Getting SharePoint site... ");
            var topLevelSite = Context.Web;
            Context.Load(topLevelSite);
            Context.ExecuteQuery();
            ConsoleHelpers.WriteSuccessString("Done");

            Output.Write("Verifying top-level site template... ");
            if (topLevelSite.WebTemplate != Nato.Cms.SharePoint.SharePointSiteDefinitions.SITE_DEFINITION)
            {
                throw new Exception("Top level site is not using the correct NATO CMS site template.");
            }
            ConsoleHelpers.WriteSuccessString("OK");
        }

        public static ClientObject Load(ClientObject clientObject)
        {
            Context.Load(clientObject);
            Context.ExecuteQuery();

            return clientObject;
        }

        public static void Dispose()
        {
            if (Context != null)
            {
                Context.Dispose();
            }
        }

        public static FormsAuthenticationLoginInfo GetFormsAuthenticationLoginInfo()
        {
            var systemAccountUsername = ConfigurationManager.AppSettings["CMS_System_Username"];
            var systemAccountPassword = ConfigurationManager.AppSettings["CMS_System_Password"];

            var loginInfo = new FormsAuthenticationLoginInfo(systemAccountUsername, systemAccountPassword);
            return loginInfo;
        }
    }
}

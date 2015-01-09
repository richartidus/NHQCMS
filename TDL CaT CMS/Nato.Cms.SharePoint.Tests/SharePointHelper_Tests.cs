using System;
using System.Linq;
using System.Net;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Logging;

namespace Nato.Cms.SharePoint.Tests
{
    /// <summary>
    /// Tests for the SharePointHelper class.
    /// </summary>
    [TestClass]
    public class SharePointHelper_Tests
    {
        /// <summary>
        /// Username to use when running tests which access the SharePoint server.
        /// </summary>
        private const string SP_TEST_USERNAME = "cms-support@borwell.com";

        /// <summary>
        /// Password to use when running tests which access the SharePoint server.
        /// </summary>
        private const string SP_TEST_PASSWORD = "B0rw3ll!";

        /// <summary>
        /// Makes sure that strings are correctly encoded for use in URLs.
        /// </summary>
        [TestMethod]
        public void GetUrlOfString_Test()
        {
            var tests = new[]
            {
                new { Value = "TDL CaT", Expected = "TDL_CaT" },
                new { Value = "C3 Board", Expected = "C3_Board" },
                new { Value = "MC3 CaT", Expected = "MC3_CaT" },
                new { Value = "NTDLS", Expected = "NTDLS" },
                new { Value = "LOS Comms CaT", Expected = "LOS_Comms_CaT" },
                new { Value = "BLOS Comms", Expected = "BLOS_Comms" },
                new { Value = "CaP/2 Nav/Ident", Expected = "CaP_2_Nav_Ident" }
            };

            foreach (var test in tests)
            {
                var url = SharePointHelper.GetUrlOfString(test.Value);
                Assert.AreEqual(test.Expected, url);
            }
        }

        /// <summary>
        /// Make sure that site titles are converted to full site URLs correctly.
        /// </summary>
        [TestMethod]
        public void GetSiteUrl_Test()
        {
            var tests = new[]
            {
                new { Value = "TDL CaT", Expected = SharePointHelper.SHAREPOINT_URL + "TDL_CaT" },
                new { Value = "C3 Board", Expected = SharePointHelper.SHAREPOINT_URL + "C3_Board" },
                new { Value = "MC3 CaT", Expected = SharePointHelper.SHAREPOINT_URL + "MC3_CaT" },
                new { Value = "NTDLS", Expected = SharePointHelper.SHAREPOINT_URL + "NTDLS" },
                new { Value = "LOS Comms CaT", Expected = SharePointHelper.SHAREPOINT_URL + "LOS_Comms_CaT" },
                new { Value = "BLOS Comms", Expected = SharePointHelper.SHAREPOINT_URL + "BLOS_Comms" },
                new { Value = "CaP/2 Nav/Ident", Expected = SharePointHelper.SHAREPOINT_URL + "CaP_2_Nav_Ident" }
            };

            foreach (var test in tests)
            {
                var siteUrl = SharePointHelper.GetSiteUrl(test.Value);
                Assert.AreEqual(test.Expected, siteUrl);
            }
        }

        /// <summary>
        /// Makes sure that FindAuthCookie returns the correct cookie, or null if it can't be found
        /// </summary>
        [TestMethod]
        public void FindAuthCookie_Test()
        {
            var testCollections = new[]
            {
                new {
                    Values = new CookieCollection
                    {
                        new Cookie("TestCookie", "IrrelevantValue"),
                        new Cookie("FedAuth", "TokenWouldBeHere")
                    }, ContainsAuthCookie = true
                },
                new {
                    Values = new CookieCollection
                    {
                        new Cookie("FedAuth", "TokenWouldBeHere")
                    }, ContainsAuthCookie = true
                },
                new
                {
                    Values = new CookieCollection
                    {
                        new Cookie("AnotherCookie", "This cookie is not the SP token!")
                    }, ContainsAuthCookie = false
                }
            };

            foreach (var collection in testCollections)
            {
                var cookie = SharePointHelper.FindAuthCookie(collection.Values);

                if (collection.ContainsAuthCookie)
                {
                    Assert.IsNotNull(cookie);
                }
                else
                {
                    Assert.IsNull(cookie);
                }
            }
        }

        ///// <summary>
        ///// Makes sure that GetAuthCookie returns a FedAuth cookie.
        ///// TODO: Use integration tests for this.
        ///// </summary>
        //[TestMethod]
        //public void GetAuthCookie_Test()
        //{
        //    var cookie = SharePointHelper.GetAuthCookie(SP_TEST_USERNAME, SP_TEST_PASSWORD);
        //    Assert.AreEqual(SharePointHelper.AUTH_COOKIE_NAME, cookie.Name);
        //}

        ///// <summary>
        ///// Makes sure that new SharePoint sites can be correctly added to the parent site.
        ///// TODO: Use integration tests for this.
        ///// </summary>
        //[TestMethod]
        //public void AddSite_Test()
        //{
        //    var helper = GetInitialisedSharePointHelper();
        //    var newSiteTitle = "UnitTestSite_" + Guid.NewGuid().ToString();

        //    //Create the site
        //    helper.AddSite(newSiteTitle);

        //    //Make sure the site exists
        //    var context = helper.GetContext();
        //    context.Load(context.Web.Webs);
        //    context.ExecuteQuery();

        //    var siteResult = context.Web.Webs.First(web => web.Title == newSiteTitle);

        //    Assert.AreEqual(newSiteTitle, siteResult.Title);

        //    //Cleanup by removing the test site
        //    siteResult.DeleteObject();
        //    context.ExecuteQuery();
        //}

        ///// <summary>
        ///// Makes sure that a SharePoint site can be correctly renamed.
        ///// TODO: Use integration tests for this.
        ///// </summary>
        //[TestMethod]
        //public void RenameSite_Test()
        //{
        //    var helper = GetInitialisedSharePointHelper();

        //    //Create a site to rename.
        //    var siteTitle = "UnitTestSite_" + Guid.NewGuid().ToString();
        //    helper.AddSite(siteTitle);

        //    //Rename the site.
        //    var newSiteTitle = siteTitle + "_Renamed";
        //    helper.RenameSite(siteTitle, newSiteTitle);

        //    //Get the renamed site and check title.
        //    var context = helper.GetContext();
        //    context.Load(context.Web.Webs);
        //    context.ExecuteQuery();

        //    var site = context.Web.Webs.First(web => web.Title == newSiteTitle);
        //    Assert.AreEqual(newSiteTitle, site.Title);

        //    //Cleanup by removing the test site.
        //    site.DeleteObject();
        //    context.ExecuteQuery();
        //}

        /// <summary>
        /// Gets a new SharePointHelper object using auth cookie.
        /// </summary>
        /// <returns>New SharePointHelper.</returns>
        private SharePointHelper GetInitialisedSharePointHelper()
        {
            var logger = new Mock<ILogger>().Object;
            var authCookie = SharePointHelper.GetAuthCookie(SP_TEST_USERNAME, SP_TEST_PASSWORD, logger);
            var helper = new SharePointHelper(authCookie, logger);

            return helper;
        }
    }
}

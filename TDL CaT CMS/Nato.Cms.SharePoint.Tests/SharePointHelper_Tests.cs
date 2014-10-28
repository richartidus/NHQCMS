using System.Net;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.SharePoint.Tests
{
    /// <summary>
    /// Tests for the SharePointHelper class.
    /// </summary>
    [TestClass]
    public class SharePointHelper_Tests
    {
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
    }
}

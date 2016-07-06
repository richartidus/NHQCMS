using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Tests.Helpers;
using Nato.Cms.Domain.Models.Enums;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Tests.Helpers
{
    /// <summary>
    /// Tests for the EnumHelper class.
    /// </summary>
    [TestClass]
    public class WebEnumHelper_Tests
    {
        /// <summary>
        /// Makes sure that the GetSelectListWithOnlyAttributes returns the correct SelectList.
        /// </summary>
        [TestMethod]
        public void GetSelectListWithOnlyAttributes_Test()
        {
            var expectedValues = new Dictionary<int, string>();
            expectedValues.Add(1, "Value2");
            expectedValues.Add(3, "This Value Should Have Spaces In It When Displayed");

            var selectList =
                WebEnumHelper.GetSelectListWithOnlyAttributes<EnumHelper_Tests.TestEnum>(typeof(TestInclusionAttribute));

            if (selectList.Count() != expectedValues.Count())
            {
                Assert.Fail("Different number of values in expected and select list.");
            }

            var existsInSelectList = false;
            foreach (var expectedValue in expectedValues)
            {
                foreach (var selectListItem in selectList)
                {
                    if (Convert.ToInt32(selectListItem.Value) == expectedValue.Key &&
                        selectListItem.Text == expectedValue.Value)
                    {
                        existsInSelectList = true;
                    }
                }
            }

            Assert.IsTrue(existsInSelectList);
        }

        /// <summary>
        /// Tests that <see cref="WebEnumHelper.GetSelectListWithRole(AccountRole)"/> returns a select list with the provided
        /// role.
        /// </summary>
        [TestMethod]
        public void GetSelectListWithRole_GivenRole_GivesSelectList()
        {
            var role = AccountRole.HeadOfDelegation;
            var selectList = WebEnumHelper.GetSelectListWithRole(role);
            var expectedSelectListItem = new SelectListItem
            {
                Text = "Head of Delegation",
                Value = Convert.ToInt32(AccountRole.HeadOfDelegation).ToString()
            };
            var items = selectList.Items.Cast<List<SelectListItem>>();
            Assert.IsTrue(selectList.Count() == 1);
            Assert.IsTrue(selectList.Any(selectListItem => selectListItem.Value == expectedSelectListItem.Value));
            Assert.IsTrue(selectList.Any(selectListItem => selectListItem.Text == expectedSelectListItem.Text));
        }
    }
}

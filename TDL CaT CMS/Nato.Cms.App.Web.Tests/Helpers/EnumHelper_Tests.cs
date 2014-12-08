using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Helpers;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Tests.Helpers
{
    /// <summary>
    /// Attribute for testing inclusion when getting enum values with an attribute.
    /// </summary>
    [AttributeUsage(System.AttributeTargets.Field, Inherited = false, AllowMultiple = true)]
    public class TestInclusionAttribute : System.Attribute
    {
        public TestInclusionAttribute() { }
    }

    /// <summary>
    /// Tests for the EnumHelper class.
    /// </summary>
    [TestClass]
    public class EnumHelper_Tests
    {
        /// <summary>
        /// Test enum for testing the EnumHelper class.
        /// </summary>
        public enum TestEnum
        {
            Value1 = 0,
            [TestInclusion]
            Value2 = 1,
            Value3 = 2,
            [Display(Name = "This Value Should Have Spaces In It When Displayed")]
            [TestInclusion]
            ThisValueShouldHaveSpacesInItWhenDisplayed = 3
        }

        /// <summary>
        /// Makes sure that the GetSelectListWithOnlyAttributes returns the correct SelectList.
        /// </summary>
        [TestMethod]
        public void GetSelectListWithOnlyAttributes_Test()
        {
            var expectedValues = new Dictionary<int, string>();
            expectedValues.Add(1, "Value2");
            expectedValues.Add(3, "This Value Should Have Spaces In It When Displayed");

            var selectList = EnumHelper.GetSelectListWithOnlyAttributes<TestEnum>(typeof(TestInclusionAttribute));

            if (selectList.Count() != expectedValues.Count())
            {
                Assert.Fail("Different number of values in expected and select list.");
            }

            var existsInSelectList = false;
            foreach (var expectedValue in expectedValues)
            {
                foreach (var selectListItem in selectList)
                {
                    if (Convert.ToInt32(selectListItem.Value) == expectedValue.Key && selectListItem.Text == expectedValue.Value)
                    {
                        existsInSelectList = true;
                    }
                }
            }
            Assert.IsTrue(existsInSelectList);
        }

        /// <summary>
        /// Makes sure that CheckIfAttributeExistsOnValue returns false when the attribute does not exist on the value.
        /// </summary>
        [TestMethod]
        public void CheckIfAttributeExistsOnValueWhenAttributeDoesNotExist_Test()
        {
            var attributeCheckResult = EnumHelper.CheckIfAttributeExistsOnValue<TestEnum>(TestEnum.Value1, typeof(TestInclusionAttribute));
            Assert.IsFalse(attributeCheckResult);
        }

        /// <summary>
        /// Makes sure that CheckIfAttributeExistsOnValue returns true when the attribute does exist on the value.
        /// </summary>
        [TestMethod]
        public void CheckIfAttributeExistsOnValueWhenAttributeExists_Test()
        {
            var attributeCheckResult = EnumHelper.CheckIfAttributeExistsOnValue<TestEnum>(TestEnum.Value2, typeof(TestInclusionAttribute));
            Assert.IsTrue(attributeCheckResult);
        }

        /// <summary>
        /// Makes sure the GetValueDisplayName returns correct values when the field has a Display attribute on it.
        /// </summary>
        [TestMethod]
        public void GetValueDisplayName_WithAttribute_Test()
        {
            var expected = "This Value Should Have Spaces In It When Displayed";
            var result = EnumHelper.GetValueDisplayName<TestEnum>(TestEnum.ThisValueShouldHaveSpacesInItWhenDisplayed);

            Assert.AreEqual(expected, result);
        }

        /// <summary>
        /// Makes sure the GetValueDisplayName returns correct values when the field does not have a Display attribute on it.
        /// </summary>
        [TestMethod]
        public void GetValueDisplayName_WithoutAttribute_Test()
        {
            var expected = "Value1";
            var result = EnumHelper.GetValueDisplayName<TestEnum>(TestEnum.Value1);

            Assert.AreEqual(expected, result);
        }
    }
}

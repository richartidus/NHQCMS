using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Contains unit tests for the nation model class
    /// </summary>
    [TestClass]
    public class Nation_Tests
    {

        /// <summary>
        /// Ensure that Nation is constructed with name
        /// </summary>
        [TestMethod]
        public void NationConstructorTest()
        {
            var nationName = "United Kingdom";

            var nation = new Nation(nationName);

            Assert.AreEqual(nationName, nation.Name);
        }


        /// <summary>
        /// Ensures valid values for nation name pass validation
        /// </summary>
        [TestMethod]
        public void SetNationName_Test()
        {
            var nationNames = new string[] { "United States", "United Kingdom", "Germany", "France", "The United States Of America" };
            var nation = new Nation("Portugal");
            AssignValidValuesToProperty_TestHelper(nation, nationNames, x => x.Name);
        }

        /// <summary>
        /// Ensures validation stops invalid characters for a nations name
        /// </summary>
        [TestMethod]
        public void SetInvalidCharactersInName_Test()
        {
            var invalidNames = new string[] { "!UnitedStates", "", " ", "1United Kingdom", "United>Kingdom", "United Kingdom)" };
            var nation = new Nation("Portugal");

            AssignInvalidValuesToProperty_TestHelper<Nation, ArgumentException>(nation, invalidNames, x => x.Name);
        }

        /// <summary>
        /// Ensures that leading and trailing whitespace is removed
        /// </summary>
        [TestMethod]
        public void TrimWhitesSpaceOnNameSet_Test()
        {
            var expectedValue = "United States";            
            var untrimmedValues = new string[]
                {
                    " United States",
                    "United States ",
                    " United States ",
                    "   United States  "
                };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var nation = new Nation(untrimmedValue);
                Assert.AreEqual(nation.Name,expectedValue);
            }
        }

        /// <summary>
        /// Ensure validation of abbreviation property allows valid input
        /// </summary>  
        [TestMethod]
        public void SetAbbreviation_Test()
        {
            var abbreviations = new string[] { "USA", "GBR", "TUR", "POL" };

            var nation = new Nation("Test");
            AssignValidValuesToProperty_TestHelper(nation, abbreviations, x => x.Abbreviation);

        }

        /// <summary>
        /// Ensures that a nations abbreviation is only 3 characters long
        /// </summary>
        [TestMethod]
        public void InvalidAbbreviationLength_Test()
        {
            var invalidAbbreviations = new string[] { "US", "USAA", "U", "GBRWER" };
            var nation = new Nation("Test");
            AssignInvalidValuesToProperty_TestHelper<Nation, ArgumentException>(nation, invalidAbbreviations, x => x.Abbreviation);
        }

        /// <summary>
        /// Ensure invalid abbreviations cannot be added set
        /// </summary>
        [TestMethod]
        public void IllegalCharactersAbbreviation_Test()
        {
            var invalidAbbreviations = new string[] { "!US", "US@", "U1K", "U K", " U ", "gBr", "gbr" };
            var nation = new Nation("Test");
            AssignInvalidValuesToProperty_TestHelper<Nation, ArgumentException>(nation, invalidAbbreviations, x => x.Abbreviation);
        }

        /// <summary>
        /// Ensures trailing and leading white space are trimmed from the abbreviation 
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnAbbreviationSet_Test()
        {
            var expectedValue = "USA";
            var untrimmedValues = new string[]
                {
                    " USA",
                    "USA ",
                    " USA ",
                    "   USA  "
                };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var nation = new Nation("United States");
                nation.Abbreviation = untrimmedValue;
                Assert.AreEqual(expectedValue,nation.Abbreviation);
            }
        }

        /// <summary>
        /// Ensure that valid short abbreviations pass validation
        /// </summary>
        [TestMethod]
        public void SetShortAbbreviation_Test()
        {
            var shortAbbreviations = new string[] { "US", "UK", "DA", "IT" };
            var nation = new Nation("Test");
            AssignValidValuesToProperty_TestHelper(nation, shortAbbreviations, x => x.ShortAbbreviation);
        }

        /// <summary>
        /// Ensure setting incorrect short abbreviation length throws exception
        /// </summary>
        [TestMethod]
        public void InvalidShortAbbreviationLength_Test()
        {
            var invalidShortAbbreviations = new string[] { "U", "K", "GBR", "USA" };
            var nation = new Nation("Test");
            AssignInvalidValuesToProperty_TestHelper<Nation, ArgumentException>(nation, invalidShortAbbreviations, x => nation.ShortAbbreviation);
        }

        /// <summary>
        /// Ensure setting illegal characters for short abbreviation fails 
        /// </summary>
        [TestMethod]
        public void IllgealCharactersShortAbbreviation_Test()
        {
            var invalidShortAbbreviations = new string[] { "U!", " K", "uk", "uK", "1K" };
            var nation = new Nation("Test");
            AssignInvalidValuesToProperty_TestHelper<Nation, ArgumentException>(nation, invalidShortAbbreviations, x => x.ShortAbbreviation);
        }

        /// <summary>
        /// Ensures leading and trailing white space is trimmed from a short abbreviation
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnShortAbbreviationSet_Test()
        {
            var expectedValue = "US";
            var untrimmedValues = new string[]
                {
                    " US",
                    "US ",
                    " US ",
                    "   US  "
                };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var nation = new Nation("United States");
                nation.ShortAbbreviation = untrimmedValue;
                Assert.AreEqual(expectedValue,nation.ShortAbbreviation);
            }
        }

        /// <summary>
        /// Helper that enables a caller to quickly test that a series of values can be assigned to a property.
        /// </summary>
        /// <typeparam name="TPropertyHolder">Type containing the property</typeparam>
        /// <param name="property">Property as expression</param>
        /// <param name="propertyHolder">Holder of the property</param>
        /// <param name="values">Series of values to test</param>
        /// <example>
        /// Invocation example:
        /// 
        /// var person = new Person();
        /// var validValues = string[]{"Robert","Gareth","Simon"};
        /// AssignValidValuesToProperty_TestHelper(person,validValues,x=>x.FirstName);
        /// 
        /// </example>
        private void AssignValidValuesToProperty_TestHelper<TPropertyHolder>(TPropertyHolder propertyHolder, IEnumerable<string> values, Expression<Func<TPropertyHolder, string>> property)
        {
            foreach (var value in values)
            {
                var memberExpression = (MemberExpression)property.Body;
                var member = (PropertyInfo)memberExpression.Member;
                member.SetValue(propertyHolder, value, null);
                Assert.AreEqual(value, (string)member.GetValue(propertyHolder));
            }
        }

        /// <summary>
        /// Helper function that enables quick testing of assigning invalid values to a property.  Ensures correct exception is thrown
        /// </summary>
        /// <typeparam name="TPropertyHolder">Type containing the property</typeparam>
        /// <typeparam name="TException">Type of exception expected</typeparam>
        /// <param name="propertyHolder">Holder of property</param>
        /// <param name="values">Series of values to test</param>
        /// <param name="property">Property as expression</param>
        /// <example>
        /// Invocation example:
        /// 
        /// var person = new Person();
        /// var invalidValues = string[]{"!Robert","1Gareth","_Simon"};
        /// AssignInvalidValuesToProperty_TestHelper<Person,ArgumentException>person,invalidValues,x=>x.FirstName);
        /// 
        /// </example>
        private void AssignInvalidValuesToProperty_TestHelper<TPropertyHolder, TException>(TPropertyHolder propertyHolder, IEnumerable<string> values, Expression<Func<TPropertyHolder, string>> property) where TException : Exception
        {
            foreach (var value in values)
            {
                try
                {
                    var memberExpression = (MemberExpression)property.Body;
                    var member = (PropertyInfo)memberExpression.Member;
                    member.SetValue(propertyHolder, value, null);
                    Assert.Fail("Property value changed to {0}", member.GetValue(propertyHolder));
                }
                catch (TargetInvocationException exception) //The exception to check for is inner exception of exception thrown by reflection
                {
                    if (exception.InnerException.GetType() != typeof(TException)) //Not correct exception throw 
                        throw;
                    //Pass
                }
            }

        }

    }
}

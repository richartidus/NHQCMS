using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Helper methods for unit tests
    /// </summary>
    internal static class TestHelpers
    {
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
        public static void AssignValidValuesToProperty_TestHelper<TPropertyHolder>(
            TPropertyHolder propertyHolder,
            IEnumerable<string> values,
            Expression<Func<TPropertyHolder, string>> property)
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
        /// AssignInvalidValuesToProperty_TestHelper&lt;Person,ArgumentException&gt;person,invalidValues,x=>x.FirstName);
        ///
        /// </example>
        public static void AssignInvalidValuesToProperty_TestHelper<TPropertyHolder, TException, TValues>(
            TPropertyHolder propertyHolder,
            IEnumerable<TValues> values,
            Expression<Func<TPropertyHolder, TValues>> property)
            where TException : Exception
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
                catch (TargetInvocationException exception)
                {
                    // The exception to check for is inner exception of exception thrown by reflection
                    if (exception.InnerException.GetType() != typeof(TException))
                    {
                        // Not correct exception throw
                        throw;
                    }

                    // Pass
                }
            }
        }

        /// <summary>
        /// Helper class that attempts to set the
        /// </summary>
        /// <typeparam name="TPropertyHolder"></typeparam>
        /// <param name="propertyHolder"></param>
        /// <param name="property"></param>
        public static void AssignNullValueFails_TestHelper<TPropertyHolder, TProperty>(
            TPropertyHolder propertyHolder,
            Expression<Func<TPropertyHolder, TProperty>> property)
        {
            try
            {
                var memberExpression = (MemberExpression)property.Body;
                var member = (PropertyInfo)memberExpression.Member;
                member.SetValue(propertyHolder, null, null);
                Assert.Fail("Property value changed to {0}", member.GetValue(propertyHolder));
            }
            catch (TargetInvocationException exception)
            {
                // The exception to check for is inner exception of exception thrown by reflection
                if (exception.InnerException.GetType() != typeof(ArgumentNullException))
                {
                    // Not correct exception throw
                    throw;
                }

                // Pass
            }
        }
    }
}

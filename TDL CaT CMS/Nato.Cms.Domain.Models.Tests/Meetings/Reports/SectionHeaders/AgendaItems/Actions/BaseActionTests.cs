using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Tests for <see cref="BaseAction"/>.
    /// </summary>
    [TestClass]
    public class BaseActionTests
    {
        /// <summary>
        /// Ensures <see cref="BaseAction.Position"/> stores valid values.
        /// </summary>
        [TestMethod]
        public void Position_Valid_Sets()
        {
            const int validPosition = 1;
            var action = GetDerivedBaseAction();

            action.Position = validPosition;

            Assert.AreEqual(validPosition, action.Position);
        }

        /// <summary>
        /// Ensures <see cref="BaseAction.Position"/> throws if set to zero.
        /// </summary>
        [TestMethod]
        public void Position_Zero_Throws()
        {
            const int zeroPosition = 0;
            var action = GetDerivedBaseAction();

            try
            {
                action.Position = zeroPosition;
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(BaseAction.Position)));
            }
        }

        /// <summary>
        /// Ensures <see cref="BaseAction.Position"/> throws if set to a negative position.
        /// </summary>
        [TestMethod]
        public void Position_Negative_Throws()
        {
            const int negativePosition = -1;
            var action = GetDerivedBaseAction();

            try
            {
                action.Position = negativePosition;
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(BaseAction.Position)));
            }
        }

        /// <summary>
        /// Ensures <see cref="BaseAction.Description"/> stores valid values.
        /// </summary>
        [TestMethod]
        public void Description_Valid_Sets()
        {
            const string validAction = "Description of an action.";
            var action = GetDerivedBaseAction();

            action.Description = validAction;

            Assert.AreEqual(validAction, action.Description);
        }

        /// <summary>
        /// Ensures <see cref="BaseAction.Description"/> throws if a null value is provided.
        /// </summary>
        [TestMethod]
        public void Description_Null_Throws()
        {
            var actionItem = GetDerivedBaseAction();

            try
            {
                actionItem.Description = null;
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(nameof(BaseAction.Description), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="BaseAction.Description"/> throws if white-space is provided.
        /// </summary>
        [TestMethod]
        public void Description_WhiteSpace_Throws()
        {
            var action = GetDerivedBaseAction();
            var whiteSpaceValues = new[]
            {
                string.Empty,
                " ",
                "      ",
                "          \n\r         "
            };

            foreach (var whiteSpaceValue in whiteSpaceValues)
            {
                try
                {
                    action.Description = whiteSpaceValue;
                    Assert.Fail($"{nameof(ArgumentException)} not thrown for value '{whiteSpaceValue}'.");
                }
                catch (ArgumentException exception)
                {
                    Assert.AreEqual(nameof(BaseAction.Description), exception.ParamName);
                }
            }
        }

        /// <summary>
        /// Ensures <see cref="BaseAction.Description"/> throws if the provided value exceeds
        /// <see cref="BaseAction.DescriptionMaxLength"/>.
        /// </summary>
        [TestMethod]
        public void Description_TooLong_Throws()
        {
            var action = GetDerivedBaseAction();
            var tooLongDescription = new string('a', BaseAction.DescriptionMaxLength + 1);

            try
            {
                action.Description = tooLongDescription;
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(nameof(BaseAction.Description), exception.ParamName);
            }
        }

        /// <summary>
        /// Gets a <see cref="BaseAction"/> derived using Moq for testing the abstract class.
        /// </summary>
        /// <returns>Derived <see cref="BaseAction"/>.</returns>
        private static BaseAction GetDerivedBaseAction()
        {
            return new Mock<BaseAction>().Object;
        }
    }
}

using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Unit tests for the <see cref="BaseActionItem"/> domain model.
    /// </summary>
    [TestClass]
    public class BaseActionItemTests
    {
        /// <summary>
        /// Ensures <see cref="BaseActionItem.Number"/> stores a valid value.
        /// </summary>
        [TestMethod]
        public void Number_Valid_Stores()
        {
            const int expectedNumber = 10;
            var actionItem = GetDerivedBaseActionItem();

            actionItem.Number = expectedNumber;

            Assert.AreEqual(expectedNumber, actionItem.Number);
        }

        /// <summary>
        /// Ensures <see cref="BaseActionItem.Action"/> throws if a null value is provided.
        /// </summary>
        [TestMethod]
        public void Action_Null_Throws()
        {
            var actionItem = GetDerivedBaseActionItem();

            try
            {
                actionItem.Action = null;
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(nameof(BaseActionItem.Action), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="BaseActionItem.Action"/> throws if white-space is provided.
        /// </summary>
        [TestMethod]
        public void Action_WhiteSpace_Throws()
        {
            var actionItem = GetDerivedBaseActionItem();
            var whiteSpaceValues = new[]
            {
                " ",
                "      ",
                "          \n\r         "
            };

            foreach (var whiteSpaceValue in whiteSpaceValues)
            {
                try
                {
                    actionItem.Action = whiteSpaceValue;
                    Assert.Fail($"{nameof(ArgumentException)} not thrown for value '{whiteSpaceValue}'.");
                }
                catch (ArgumentException exception)
                {
                    Assert.AreEqual(nameof(BaseActionItem.Action), exception.ParamName);
                }
            }
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.Action"/> trims any trailing white space.
        /// </summary>
        [TestMethod]
        public void Action_TrailingWhiteSpace_Trims()
        {
            const string expectedValue = "Test Action";
            var actionItem = GetDerivedBaseActionItem();
            var untrimmedValues = new[]
            {
                $"                         {expectedValue}",
                $"{expectedValue}               ",
                $"        {expectedValue}    ",
                $"{expectedValue}\r\n"
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                actionItem.Action = untrimmedValue;
                Assert.AreEqual(expectedValue, actionItem.Action);
            }
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.Action"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void Action_Valid_Stores()
        {
            const string expectedValue = "Test Action";
            var actionItem = GetDerivedBaseActionItem();

            actionItem.Action = expectedValue;

            Assert.AreEqual(expectedValue, actionItem.Action);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.Deadline"/> throws if a default date is provided.
        /// </summary>
        [TestMethod]
        public void Deadline_Default_Throws()
        {
            var actionItem = GetDerivedBaseActionItem();

            try
            {
                actionItem.Deadline = default(DateTimeOffset);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(nameof(BaseActionItem.Deadline), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.Deadline"/> stores if a valid date is provided.
        /// </summary>
        [TestMethod]
        public void Deadline_Valid_Stores()
        {
            var actionItem = GetDerivedBaseActionItem();
            var expectedDateTime = new DateTimeOffset(2016, 07, 27, 14, 15, 0, TimeSpan.Zero);

            actionItem.Deadline = expectedDateTime;

            Assert.AreEqual(expectedDateTime, actionItem.Deadline);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.SilentProcedure"/> defaults to false for a new item.
        /// </summary>
        [TestMethod]
        public void SilentProcedure_NewActionItem_False()
        {
            var actionItem = GetDerivedBaseActionItem();

            Assert.IsFalse(actionItem.SilentProcedure);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.SilentProcedure"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void SilentProcedure_Valid_Stores()
        {
            var actionItem = GetDerivedBaseActionItem();

            actionItem.SilentProcedure = true;

            Assert.IsTrue(actionItem.SilentProcedure);
        }

        /// <summary>
        /// Ensures <see cref="BaseActionItem.IncludeAllActionees"/> can be set when changed to false.
        /// </summary>
        [TestMethod]
        public void IncludeAllActionees_False_Stores()
        {
            var actionItem = GetDerivedBaseActionItem();

            actionItem.IncludeAllActionees = false;

            Assert.IsFalse(actionItem.IncludeAllActionees);
        }

        /// <summary>
        /// Ensures <see cref="BaseActionItem.ExplicitlyIncludedActionees"/> throws if
        /// <see cref="BaseActionItem.IncludeAllActionees"/> is set to true.
        /// </summary>
        [TestMethod]
        public void ExplicitlyIncludedActionees_IncludeAllActioneesTrue_Throws()
        {
            var actionItem = GetDerivedBaseActionItem();
            actionItem.IncludeAllActionees = true;

            try
            {
                var includedActionees = actionItem.ExplicitlyIncludedActionees;
                Assert.Fail($"{nameof(IncludesAllActioneesException)} not thrown.");
            }
            catch (IncludesAllActioneesException exception)
            {
                Assert.IsInstanceOfType(exception, typeof(IncludesAllActioneesException));
            }
        }

        /// <summary>
        /// Gets a <see cref="BaseActionItem"/> derived using Moq for testing the abstract class.
        /// </summary>
        /// <returns>Derived <see cref="BaseActionItem"/>.</returns>
        private static BaseActionItem GetDerivedBaseActionItem()
        {
            var baseActionItemMock = new Mock<BaseActionItem>();

            // Set up virtual properties so they are not null and can be changed.
            baseActionItemMock.SetupProperty(baseActionItem => baseActionItem.IncludeAllActionees);
            baseActionItemMock.SetupProperty(
                baseActionItem => baseActionItem.ExplicitlyIncludedActioneesStorage,
                new List<DocumentOwner>());
            baseActionItemMock.SetupProperty(
                baseActionItem => baseActionItem.SelfExemptedActionees,
                new List<DocumentOwner>());

            // Assign a sample meeting to the derived base.
            baseActionItemMock
                .Setup(baseActionItem => baseActionItem.Meeting)
                .Returns(MeetingModels.GetValidMeeting());

            return baseActionItemMock.Object;
        }
    }
}

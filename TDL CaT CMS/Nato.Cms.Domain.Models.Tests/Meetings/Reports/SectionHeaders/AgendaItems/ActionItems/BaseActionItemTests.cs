using System;
using System.Collections.Generic;
using System.Linq;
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
                string.Empty,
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
        /// Ensures <see cref="BaseActionItem.IncludeAllActionees"/> removes all explicitly included actionees from
        /// <see cref="BaseActionItem.ExplicitlyIncludedActioneesStorage"/> when set to true.
        /// </summary>
        [TestMethod]
        public void IncludeAllActionees_True_ClearsIncludedActionees()
        {
            // Get an action item to test against.
            var actionItem = GetDerivedBaseActionItem();

            // Add an explicitly included actionee to the item. This actionee should be removed when
            // IncludeAllActionees is changed to true.
            actionItem.ExplictlyIncludeActionee(NationModels.GetValidNation());

            // Change the property to true.
            actionItem.IncludeAllActionees = true;

            // Assert that the explicitly included actionees are cleared.
            Assert.IsFalse(actionItem.ExplicitlyIncludedActioneesStorage.Any());
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.SelfExemptActionee"/> correctly exempts the provided actionee when
        /// the actionee is not currently in <see cref="BaseActionItem.ExplicitlyIncludedActionees"/> or
        /// <see cref="BaseActionItem.SelfExemptedActionees"/>.
        /// </summary>
        [TestMethod]
        public void SelfExemptActionee_NonExisting_Exempts()
        {
            // Gets the action item to run the test on along with the actionee that will be exempt later.
            var actionItem = GetDerivedBaseActionItem();
            var actioneeBeingExempted = NationModels.GetValidNation();

            // Set property to an empty list to ensure actionee is not already in the list.
            actionItem.SelfExemptedActionees = new List<DocumentOwner>();

            // Exempt the actionee.
            actionItem.SelfExemptActionee(actioneeBeingExempted);

            // Assert that the actionee appears in the exempt list.
            CollectionAssert.Contains(actionItem.SelfExemptedActionees.ToList(), actioneeBeingExempted);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.SelfExemptActionee"/> correctly exempts the provided actionee when
        /// the actionee is currently in <see cref="BaseActionItem.ExplicitlyIncludedActionees"/>.
        /// </summary>
        [TestMethod]
        public void SelfExemptActionee_CurrentlyIncluded_Exempts()
        {
            // Gets the action item to run the test on along with the actionee that will be exempt later.
            var actionItem = GetDerivedBaseActionItem();
            var actioneeBeingExempted = NationModels.GetValidNation();

            // Add the actionee to be exempted to the included list.
            actionItem.ExplictlyIncludeActionee(actioneeBeingExempted);

            // Exempt the actionee.
            actionItem.SelfExemptActionee(actioneeBeingExempted);

            // Assert that the actionee only appears in the exempt list.
            CollectionAssert.Contains(actionItem.SelfExemptedActionees.ToList(), actioneeBeingExempted);
            CollectionAssert.DoesNotContain(actionItem.ExplicitlyIncludedActionees.ToList(), actioneeBeingExempted);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.SelfExemptActionee"/> does nothing if the actionee has already
        /// self-exempted.
        /// </summary>
        [TestMethod]
        public void SelfExemptActionee_AlreadyExempt_DoesNotDuplicate()
        {
            // Gets the action item to run the test on along with the actionee that will be exempt later.
            var actionItem = GetDerivedBaseActionItem();
            var actioneeBeingExempted = NationModels.GetValidNation();

            // Add the actionee to be exempted to the exempt list.
            actionItem.SelfExemptActionee(actioneeBeingExempted);

            // Exempt the exempted actionee.
            actionItem.SelfExemptActionee(actioneeBeingExempted);

            // Assert that the actionee is only in exempt list once.
            var alreadyExemptActionee = actionItem.SelfExemptedActionees.Single(actionee =>
                actionee.Id == actioneeBeingExempted.Id);
            Assert.AreEqual(actioneeBeingExempted, alreadyExemptActionee);

            // Assert that the actionee only appears in the exempt list.
            CollectionAssert.DoesNotContain(actionItem.ExplicitlyIncludedActionees.ToList(), actioneeBeingExempted);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.SelfExemptActionee"/> throws if a null actionee is provided.
        /// </summary>
        [TestMethod]
        public void SelfExemptActionee_Null_Throws()
        {
            var actionItem = GetDerivedBaseActionItem();

            try
            {
                actionItem.SelfExemptActionee(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("actionee", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.ExplictlyIncludeActionee"/> correctly includes the provided
        /// actionee when the actionee is not currently in <see cref="BaseActionItem.ExplicitlyIncludedActionees"/> or
        /// <see cref="BaseActionItem.SelfExemptedActionees"/>.
        /// </summary>
        [TestMethod]
        public void ExplicitlyIncludedActionee_NonExisting_Includes()
        {
            // Gets the action item to run the test on along with the actionee that will be included later.
            var actionItem = GetDerivedBaseActionItem();
            var actioneeBeingIncluded = NationModels.GetValidNation();

            // Include the actionee.
            actionItem.ExplictlyIncludeActionee(actioneeBeingIncluded);

            // Assert that the actionee only appears in the included list.
            CollectionAssert.Contains(actionItem.ExplicitlyIncludedActionees.ToList(), actioneeBeingIncluded);
            CollectionAssert.DoesNotContain(actionItem.SelfExemptedActionees.ToList(), actioneeBeingIncluded);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.ExplictlyIncludeActionee"/> does nothing if the actionee is
        /// already included.
        /// </summary>
        [TestMethod]
        public void ExplicitlyIncludeActionee_AlreadyIncluded_DoesNotDuplicate()
        {
            // Gets the action item to run the test on along with the actionee that will be included later.
            var actionItem = GetDerivedBaseActionItem();
            var actioneeBeingIncluded = NationModels.GetValidNation();

            // Add the actionee to be included to the included list.
            actionItem.ExplictlyIncludeActionee(actioneeBeingIncluded);

            // Include the included actionee.
            actionItem.ExplictlyIncludeActionee(actioneeBeingIncluded);

            // Assert that the actionee is only in included list once.
            var alreadyIncludedActionee = actionItem.ExplicitlyIncludedActionees.Single(actionee =>
                actionee.Id == actioneeBeingIncluded.Id);
            Assert.AreEqual(actioneeBeingIncluded, alreadyIncludedActionee);

            // Assert that the actionee only appears in the included list.
            CollectionAssert.DoesNotContain(actionItem.SelfExemptedActionees.ToList(), actioneeBeingIncluded);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.ExplictlyIncludeActionee"/> throws if a null actionee is provided.
        /// </summary>
        [TestMethod]
        public void ExplicitlyIncludeActionee_Null_Throws()
        {
            var actionItem = GetDerivedBaseActionItem();

            try
            {
                actionItem.ExplictlyIncludeActionee(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("actionee", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="BaseActionItem.ExplictlyIncludeActionee"/> throws if
        /// <see cref="BaseActionItem.IncludeAllActionees"/> is true.
        /// </summary>
        [TestMethod]
        public void ExplicitlyIncludeActionee_IncludeAllActioneesTrue_Throws()
        {
            var actionItem = GetDerivedBaseActionItem();
            actionItem.IncludeAllActionees = true;

            try
            {
                actionItem.ExplictlyIncludeActionee(NationModels.GetValidNation());
                Assert.Fail($"{nameof(IncludesAllActioneesException)} not thrown.");
            }
            catch (IncludesAllActioneesException exception)
            {
                Assert.IsInstanceOfType(exception, typeof(IncludesAllActioneesException));
            }
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.GetMeetingRaisedAt"/> returns the current meeting if the item is not
        /// carried over.
        /// </summary>
        [TestMethod]
        public void GetMeetingRaisedAt_NotCarriedOver_ReturnsCurrentMeeting()
        {
            var actionItem = GetDerivedBaseActionItem();
            var expectedMeeting = actionItem.Meeting;

            Assert.AreEqual(expectedMeeting, actionItem.GetMeetingRaisedAt());
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.IsInitialRaising"/> returns true if the item is the initial raising.
        /// </summary>
        [TestMethod]
        public void IsInitialRaising_Initial_True()
        {
            // Gets the action item to run the test on.
            var actionItem = GetDerivedBaseActionItem();

            // Removes any previous item that the test item was carried over from, causing this to be the initial
            // raising.
            actionItem.CarriedOverFrom = null;

            // Make sure this is the initial meeting.
            Assert.IsTrue(actionItem.IsInitialRaising);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.IsInitialRaising"/> returns false if the item is not the initial
        /// raising.
        /// </summary>
        [TestMethod]
        public void IsInitialRaising_NotInitial_False()
        {
            var previousActionItemMock = new Mock<BaseActionItem>();
            previousActionItemMock
                .Setup(previousActionItem => previousActionItem.Meeting)
                .Returns(MeetingModels.GetValidMeeting(999999));

            // Gets the action item to run the test on.
            var actionItem = GetDerivedBaseActionItem();

            // Set the meeting raised at to be a different meeting to the meeting the item belongs to.
            actionItem.CarriedOverFrom = previousActionItemMock.Object;

            // Make sure this is the initial meeting.
            Assert.IsFalse(actionItem.IsInitialRaising);
        }

        /// <summary>
        /// Gets a <see cref="BaseActionItem"/> derived using Moq for testing the abstract class.
        /// </summary>
        /// <returns>Derived <see cref="BaseActionItem"/>.</returns>
        private static BaseActionItem GetDerivedBaseActionItem()
        {
            var baseActionItemMock = new Mock<BaseActionItem>();

            // Set up virtual properties so they are not null and can be changed.
            baseActionItemMock.SetupProperty(
                baseActionItem => baseActionItem.ExplicitlyIncludedActioneesStorage,
                new List<DocumentOwner>());
            baseActionItemMock.SetupProperty(
                baseActionItem => baseActionItem.SelfExemptedActionees,
                new List<DocumentOwner>());
            baseActionItemMock.SetupProperty(baseActionItem => baseActionItem.CarriedOverFrom);

            // Assign a sample meeting to the derived base.
            baseActionItemMock
                .Setup(baseActionItem => baseActionItem.Meeting)
                .Returns(MeetingModels.GetValidMeeting());

            return baseActionItemMock.Object;
        }
    }
}

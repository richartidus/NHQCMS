using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.Enums;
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
        /// Ensures that <see cref="BaseActionItem.Status"/> defaults to <see cref="ActionItemStatus.Closed"/> for a new
        /// item.
        /// </summary>
        [TestMethod]
        public void Status_NewActionItem_Open()
        {
            var actionItem = GetDerivedBaseActionItem();

            Assert.AreEqual(ActionItemStatus.Open, actionItem.Status);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.Status"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void Status_Valid_Stores()
        {
            const ActionItemStatus expectedStatus = ActionItemStatus.Closed;
            var actionItem = GetDerivedBaseActionItem();

            actionItem.Status = expectedStatus;

            Assert.AreEqual(expectedStatus, actionItem.Status);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.ExplicitlyIncludedActionees"/> only returns actionees which are
        /// <see cref="ActioneeInclusionType.ExplictlyIncluded"/>.
        /// </summary>
        [TestMethod]
        public void ExplictlyIncludedActionees_IncludedAndExemeptActionees_OnlyIncluded()
        {
            // Create list of actionees we expect the method to return.
            var expectedIncludedActionees = new DocumentOwner[]
            {
                DocumentOwnerModels.GetValidSupportStaff(1),
                DocumentOwnerModels.GetValidNatoBody(2)
            };

            // Create list of actionees we don't expect the method to return (to ensure method filters correctly).
            var exemptActionees = new DocumentOwner[]
            {
                NationModels.GetValidNation(3)
            };

            // Create the action item that will be used in the test.
            var actionItemMock = GetBaseActionItemMock();
            var actionItemObject = actionItemMock.Object;

            // Convert above lists of DocumentOwner to ActionItemActionees.
            var actionItemActionees = new List<ActionItemActionee>();
            actionItemActionees.AddRange(expectedIncludedActionees.Select(actionee =>
                new ActionItemActionee(actionItemObject, actionee, ActioneeInclusionType.ExplictlyIncluded)));
            actionItemActionees.AddRange(exemptActionees.Select(actionee =>
                new ActionItemActionee(actionItemObject, actionee, ActioneeInclusionType.SelfExempt)));

            // Assign all the actionees to the action item.
            actionItemMock.Setup(actionItem => actionItem.Actionees).Returns(actionItemActionees);

            // Call the property to get the actionees.
            var includedActionees = actionItemObject.ExplicitlyIncludedActionees;

            // Assert only the included actionees are returned.
            CollectionAssert.AreEqual(expectedIncludedActionees, includedActionees.ToList());
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.SelfExemptedActionees"/> only returns actionees which are
        /// <see cref="ActioneeInclusionType.SelfExempt"/>.
        /// </summary>
        [TestMethod]
        public void SelfExemptedActionees_IncludedAndExemptActionees_OnlyExempt()
        {
            // Create list of actionees we expect the method to return.
            var expectedExemptActionees = new DocumentOwner[]
            {
                DocumentOwnerModels.GetValidNatoBody(1),
                NationModels.GetValidNation(2)
            };

            // Create list of actionees we don't expect the method to return (to ensure method filters correctly).
            var includedActionees = new DocumentOwner[]
            {
                NationModels.GetValidNation(3)
            };

            // Create the action item that will be used in the test.
            var actionItemMock = GetBaseActionItemMock();
            var actionItemObject = actionItemMock.Object;

            // Convert above lists of DocumentOwner to ActionItemActionees.
            var actionItemActionees = new List<ActionItemActionee>();
            actionItemActionees.AddRange(expectedExemptActionees.Select(actionee =>
                new ActionItemActionee(actionItemObject, actionee, ActioneeInclusionType.SelfExempt)));
            actionItemActionees.AddRange(includedActionees.Select(actionee =>
                new ActionItemActionee(actionItemObject, actionee, ActioneeInclusionType.ExplictlyIncluded)));

            // Assign all the actionees to the action item.
            actionItemMock.Setup(actionItem => actionItem.Actionees).Returns(actionItemActionees);

            // Call the property to get the actionees.
            var exemptActionees = actionItemObject.SelfExemptedActionees;

            // Assert only the included actionees are returned.
            CollectionAssert.AreEqual(expectedExemptActionees, exemptActionees.ToList());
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

            // Set property to an empty list to ensure actionee is not already in the lists.
            actionItem.Actionees = new List<ActionItemActionee>();

            // Exempt the actionee.
            actionItem.SelfExemptActionee(actioneeBeingExempted);

            // Assert that the actionee only appears in the exempt list.
            CollectionAssert.Contains(actionItem.SelfExemptedActionees.ToList(), actioneeBeingExempted);
            CollectionAssert.DoesNotContain(actionItem.ExplicitlyIncludedActionees.ToList(), actioneeBeingExempted);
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
            actionItem.Actionees = new List<ActionItemActionee>
            {
                new ActionItemActionee(actionItem, actioneeBeingExempted, ActioneeInclusionType.ExplictlyIncluded)
            };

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
            actionItem.Actionees = new List<ActionItemActionee>
            {
                new ActionItemActionee(actionItem, actioneeBeingExempted, ActioneeInclusionType.SelfExempt)
            };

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
        /// Ensures that <see cref="BaseActionItem.ExplictlyIncludeActionee"/> correctly includes the provided actionee when the
        /// actionee is not currently in <see cref="BaseActionItem.ExplicitlyIncludedActionees"/> or
        /// <see cref="BaseActionItem.SelfExemptedActionees"/>.
        /// </summary>
        [TestMethod]
        public void ExplicitlyIncludedActionee_NonExisting_Includes()
        {
            // Gets the action item to run the test on along with the actionee that will be included later.
            var actionItem = GetDerivedBaseActionItem();
            var actioneeBeingIncluded = NationModels.GetValidNation();

            // Set property to an empty list to ensure actionee is not already in the lists.
            actionItem.Actionees = new List<ActionItemActionee>();

            // Include the actionee.
            actionItem.ExplictlyIncludeActionee(actioneeBeingIncluded);

            // Assert that the actionee only appears in the included list.
            CollectionAssert.Contains(actionItem.ExplicitlyIncludedActionees.ToList(), actioneeBeingIncluded);
            CollectionAssert.DoesNotContain(actionItem.SelfExemptedActionees.ToList(), actioneeBeingIncluded);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.ExplictlyIncludeActionee"/> correctly includes the provided actionee when the
        /// actionee is currently in <see cref="BaseActionItem.SelfExemptedActionees"/>.
        /// </summary>
        [TestMethod]
        public void ExplicitlyIncludeActionee_CurrentlyExempt_Includes()
        {
            // Gets the action item to run the test on along with the actionee that will be included later.
            var actionItem = GetDerivedBaseActionItem();
            var actioneeBeingIncluded = NationModels.GetValidNation();

            // Add the actionee to be included to the exempt list.
            actionItem.Actionees = new List<ActionItemActionee>
            {
                new ActionItemActionee(actionItem, actioneeBeingIncluded, ActioneeInclusionType.SelfExempt)
            };

            // Include the actionee.
            actionItem.ExplictlyIncludeActionee(actioneeBeingIncluded);

            // Assert that the actionee only appears in the included list.
            CollectionAssert.Contains(actionItem.ExplicitlyIncludedActionees.ToList(), actioneeBeingIncluded);
            CollectionAssert.DoesNotContain(actionItem.SelfExemptedActionees.ToList(), actioneeBeingIncluded);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.ExplictlyIncludeActionee"/> does nothing if the actionee is already included.
        /// </summary>
        [TestMethod]
        public void ExplicitlyIncludeActionee_AlreadyIncluded_DoesNotDuplicate()
        {
            // Gets the action item to run the test on along with the actionee that will be included later.
            var actionItem = GetDerivedBaseActionItem();
            var actioneeBeingIncluded = NationModels.GetValidNation();

            // Add the actionee to be included to the included list.
            actionItem.Actionees = new List<ActionItemActionee>
            {
                new ActionItemActionee(actionItem, actioneeBeingIncluded, ActioneeInclusionType.ExplictlyIncluded)
            };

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
        /// Ensures <see cref="BaseActionItem.AcceptingResponses"/> returns true if the action item is in a state where
        /// it can accept responses.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_AcceptingState_True()
        {
            // Get a mock action item to test against.
            var actionItemMock = GetBaseActionItemMock();

            // Ensure the action item is in a state where it can accept responses (open, before deadline and has open
            // meeting).
            actionItemMock.Object.Status = ActionItemStatus.Open;
            actionItemMock.Object.Deadline = DateTimeOffset.UtcNow.AddDays(1);
            var openMeeting = MeetingModels.GetValidMeeting();
            openMeeting.Status = MeetingStatus.Open;
            actionItemMock.Setup(baseActionItem => baseActionItem.Meeting).Returns(openMeeting);

            // Assert returns correct value.
            Assert.IsTrue(actionItemMock.Object.AcceptingResponses);
        }

        /// <summary>
        /// Ensures <see cref="BaseActionItem.AcceptingResponses"/> returns false if
        /// <see cref="BaseActionItem.Status"/> is not open.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_NotOpen_False()
        {
            var actionItem = GetDerivedBaseActionItem();

            actionItem.Status = ActionItemStatus.Closed;

            Assert.IsFalse(actionItem.AcceptingResponses);
        }

        /// <summary>
        /// Ensures <see cref="BaseActionItem.AcceptingResponses"/> returns false if the
        /// <see cref="BaseActionItem.Deadline"/> has passed.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_PastDeadline_False()
        {
            var actionItem = GetDerivedBaseActionItem();

            // Set deadline in the past.
            actionItem.Deadline = DateTimeOffset.UtcNow.AddHours(-1);

            Assert.IsFalse(actionItem.AcceptingResponses);
        }

        /// <summary>
        /// Ensures <see cref="BaseActionItem.AcceptingResponses"/> returns false if the
        /// <see cref="BaseActionItem.Meeting"/> is not open.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_ClosedMeeting_False()
        {
            // Get a mock action item to test against.
            var actionItemMock = GetBaseActionItemMock();

            // Ensure the action item is assigned to a closed meeting.
            var closedMeeting = MeetingModels.GetValidMeeting();
            closedMeeting.Status = MeetingStatus.Closed;
            actionItemMock.Setup(baseActionItem => baseActionItem.Meeting).Returns(closedMeeting);

            // Assert returns correct value.
            Assert.IsFalse(actionItemMock.Object.AcceptingResponses);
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
        /// Ensures <see cref="BaseActionItem.IncludeAllActionees"/> removes all explicitly included actionees from
        /// <see cref="BaseActionItem.Actionees"/> when set to true.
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
            Assert.IsFalse(actionItem.Actionees.Any(actionee =>
                actionee.InclusionType == ActioneeInclusionType.ExplictlyIncluded));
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
        /// Gets a <see cref="BaseActionItem"/> derived using Moq for testing the abstract class.
        /// </summary>
        /// <returns>Derived <see cref="BaseActionItem"/>.</returns>
        private static BaseActionItem GetDerivedBaseActionItem()
        {
            return GetBaseActionItemMock().Object;
        }

        /// <summary>
        /// Gets a Moq object for <see cref="BaseActionItem"/>.
        /// </summary>
        /// <returns>Moq <see cref="BaseActionItem"/>.</returns>
        private static Mock<BaseActionItem> GetBaseActionItemMock()
        {
            var baseActionItemMock = new Mock<BaseActionItem>();

            // Set up virtual properties so they are not null and can be changed.
            baseActionItemMock.Object.Status = ActionItemStatus.Open;
            baseActionItemMock.SetupProperty(baseActionItem => baseActionItem.Actionees);
            baseActionItemMock.Object.Actionees = new List<ActionItemActionee>();

            // Assign a sample meeting to the derived base.
            baseActionItemMock
                .Setup(baseActionItem => baseActionItem.Meeting)
                .Returns(MeetingModels.GetValidMeeting());

            return baseActionItemMock;
        }
    }
}

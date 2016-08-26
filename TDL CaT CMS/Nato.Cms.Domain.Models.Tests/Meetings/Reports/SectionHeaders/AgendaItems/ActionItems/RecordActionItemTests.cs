using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Unit tests for the <see cref="RecordActionItemTests"/> domain model.
    /// </summary>
    [TestClass]
    public class RecordActionItemTests
    {
        /// <summary>
        /// Ensures <see cref="BaseActionItem.FormattedNumber"/> returns a correctly formatted string.
        /// </summary>
        [TestMethod]
        public void FormattedNumber_ValidObject_Formats()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
            var expectedString =
                $"{actionItem.ReportAgendaItem.Report_Section_Header.Report.Meeting.Number:D2}/{actionItem.Number:D2}";

            var formattedNumber = actionItem.FormattedNumber;

            Assert.AreEqual(expectedString, formattedNumber);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItem.ReportAgendaItem"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void ReportAgendaItem_Valid_Stores()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
            var expectedAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();

            actionItem.ReportAgendaItem = expectedAgendaItem;

            Assert.AreEqual(expectedAgendaItem, actionItem.ReportAgendaItem);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.IsInitialRaising"/> returns true if the item is the initial raising.
        /// </summary>
        [TestMethod]
        public void IsInitialRaising_Initial_True()
        {
            // Gets the action item to run the test on.
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

            // Set the meeting raised at to be the same as the meeting the item belongs to.
            actionItem.MeetingRaisedAt = actionItem.Meeting;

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
            // Gets the action item to run the test on.
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

            // Set the meeting raised at to be a different meeting to the meeting the item belongs to.
            actionItem.MeetingRaisedAt = MeetingModels.GetValidMeeting(99999);

            // Make sure this is the initial meeting.
            Assert.IsFalse(actionItem.IsInitialRaising);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItem.State"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void State_Valid_Stores()
        {
            const RecordActionItemState expectedState = RecordActionItemState.Closed;
            var recordActionItem = RecordActionItemModels.GetValidRecordActionItem();

            recordActionItem.State = expectedState;

            Assert.AreEqual(expectedState, recordActionItem.State);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItem.State"/> defaults to <see cref="RecordActionItemState.Open"/> for
        /// a new item.
        /// </summary>
        [TestMethod]
        public void State_NewActionItem_NotDiscussed()
        {
            var actionItem = new RecordActionItem();

            Assert.AreEqual(RecordActionItemState.Open, actionItem.State);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItem.Status"/> defaults to <see cref="RecordActionItemStatus.NotDiscussed"/>
        /// for a new item.
        /// </summary>
        [TestMethod]
        public void Status_NewActionItem_NotDiscussed()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

            Assert.AreEqual(RecordActionItemStatus.NotDiscussed, actionItem.Status);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItem.Status"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void Status_Valid_Stores()
        {
            const RecordActionItemStatus expectedStatus = RecordActionItemStatus.Discussed;
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

            actionItem.Status = expectedStatus;

            Assert.AreEqual(expectedStatus, actionItem.Status);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItem.SelfExemptActionee"/> correctly exempts the provided actionee when
        /// the actionee is not currently in <see cref="BaseActionItem.ExplicitlyIncludedActionees"/> or
        /// <see cref="BaseActionItem.SelfExemptedActionees"/>.
        /// </summary>
        [TestMethod]
        public void SelfExemptActionee_NonExisting_Exempts()
        {
            // Gets the action item to run the test on along with the actionee that will be exempt later.
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
            var actioneeBeingExempted = NationModels.GetValidNation();

            // Set property to an empty list to ensure actionee is not already in the list.
            actionItem.SelfExemptedActionees = new List<DocumentOwner>();

            // Exempt the actionee.
            actionItem.SelfExemptActionee(actioneeBeingExempted);

            // Assert that the actionee appears in the exempt list.
            CollectionAssert.Contains(actionItem.SelfExemptedActionees.ToList(), actioneeBeingExempted);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItem.SelfExemptActionee"/> correctly exempts the provided actionee when
        /// the actionee is currently in <see cref="BaseActionItem.ExplicitlyIncludedActionees"/>.
        /// </summary>
        [TestMethod]
        public void SelfExemptActionee_CurrentlyIncluded_Exempts()
        {
            // Gets the action item to run the test on along with the actionee that will be exempt later.
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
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
        /// Ensures that <see cref="RecordActionItem.SelfExemptActionee"/> does nothing if the actionee has already
        /// self-exempted.
        /// </summary>
        [TestMethod]
        public void SelfExemptActionee_AlreadyExempt_DoesNotDuplicate()
        {
            // Gets the action item to run the test on along with the actionee that will be exempt later.
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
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
        /// Ensures that <see cref="RecordActionItem.SelfExemptActionee"/> throws if a null actionee is provided.
        /// </summary>
        [TestMethod]
        public void SelfExemptActionee_Null_Throws()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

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
        /// Ensures that <see cref="RecordActionItem.ExplictlyIncludeActionee"/> correctly includes the provided
        /// actionee when the actionee is not currently in <see cref="BaseActionItem.ExplicitlyIncludedActionees"/> or
        /// <see cref="BaseActionItem.SelfExemptedActionees"/>.
        /// </summary>
        [TestMethod]
        public void ExplicitlyIncludedActionee_NonExisting_Includes()
        {
            // Gets the action item to run the test on along with the actionee that will be included later.
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
            var actioneeBeingIncluded = NationModels.GetValidNation();

            // Include the actionee.
            actionItem.ExplictlyIncludeActionee(actioneeBeingIncluded);

            // Assert that the actionee only appears in the included list.
            CollectionAssert.Contains(actionItem.ExplicitlyIncludedActionees.ToList(), actioneeBeingIncluded);
            CollectionAssert.DoesNotContain(actionItem.SelfExemptedActionees.ToList(), actioneeBeingIncluded);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItem.ExplictlyIncludeActionee"/> does nothing if the actionee is
        /// already included.
        /// </summary>
        [TestMethod]
        public void ExplicitlyIncludeActionee_AlreadyIncluded_DoesNotDuplicate()
        {
            // Gets the action item to run the test on along with the actionee that will be included later.
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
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
        /// Ensures that <see cref="RecordActionItem.ExplictlyIncludeActionee"/> throws if a null actionee is provided.
        /// </summary>
        [TestMethod]
        public void ExplicitlyIncludeActionee_Null_Throws()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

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
        /// Ensures <see cref="RecordActionItem.AcceptingResponses"/> returns true if the action item is in a state where
        /// it can accept responses.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_AcceptingState_True()
        {
            // Get a mock action item to test against.
            var actionItemMock = RecordActionItemModels.GetValidRecordActionItem();

            // Ensure the action item is in a state where it can accept responses (not discussed, before deadline and
            // has open meeting).
            actionItemMock.Status = RecordActionItemStatus.NotDiscussed;
            actionItemMock.Deadline = DateTimeOffset.UtcNow.AddDays(1);

            // Assert returns correct value.
            Assert.IsTrue(actionItemMock.AcceptingResponses);
        }

        /// <summary>
        /// Ensures <see cref="RecordActionItem.AcceptingResponses"/> returns false if
        /// <see cref="RecordActionItem.State"/> is <see cref="RecordActionItemState.Closed"/>.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_Closed_False()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

            actionItem.State = RecordActionItemState.Closed;

            Assert.IsFalse(actionItem.AcceptingResponses);
        }

        /// <summary>
        /// Ensures <see cref="RecordActionItem.AcceptingResponses"/> returns false if the
        /// <see cref="BaseActionItem.Deadline"/> has passed.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_PastDeadline_False()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

            // Set deadline in the past.
            actionItem.Deadline = DateTimeOffset.UtcNow.AddHours(-1);

            Assert.IsFalse(actionItem.AcceptingResponses);
        }

        /// <summary>
        /// Ensures <see cref="RecordActionItem.IncludeAllActionees"/> removes all explicitly included actionees from
        /// <see cref="BaseActionItem.ExplicitlyIncludedActioneesStorage"/> when set to true.
        /// </summary>
        [TestMethod]
        public void IncludeAllActionees_True_ClearsIncludedActionees()
        {
            // Get an action item to test against.
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

            // Add an explicitly included actionee to the item. This actionee should be removed when
            // IncludeAllActionees is changed to true.
            actionItem.ExplictlyIncludeActionee(NationModels.GetValidNation());

            // Change the property to true.
            actionItem.IncludeAllActionees = true;

            // Assert that the explicitly included actionees are cleared.
            Assert.IsFalse(actionItem.ExplicitlyIncludedActioneesStorage.Any());
        }

        /// <summary>
        /// Ensures <see cref="RecordActionItem.ExplictlyIncludeActionee"/> throws if
        /// <see cref="BaseActionItem.IncludeAllActionees"/> is true.
        /// </summary>
        [TestMethod]
        public void ExplicitlyIncludeActionee_IncludeAllActioneesTrue_Throws()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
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
        /// Ensures <see cref="RecordActionItem.Discussed"/> returns true when <see cref="RecordActionItem.Status"/>
        /// is set to <see cref="RecordActionItemStatus.Discussed"/>.
        /// </summary>
        [TestMethod]
        public void Discussed_Discussed_True()
        {
            // Arrange.
            var recordActionItem = RecordActionItemModels.GetValidRecordActionItem();

            // Act.
            recordActionItem.Status = RecordActionItemStatus.Discussed;
            var actual = recordActionItem.Discussed;

            // Assert.
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Ensures <see cref="RecordActionItem.Discussed"/> returns false when <see cref="RecordActionItem.Status"/>
        /// is set to <see cref="RecordActionItemStatus.NotDiscussed"/>.
        /// </summary>
        [TestMethod]
        public void Discussed_NotDiscussed_False()
        {
            // Arrange.
            var recordActionItem = RecordActionItemModels.GetValidRecordActionItem();

            // Act.
            recordActionItem.Status = RecordActionItemStatus.NotDiscussed;
            var actual = recordActionItem.Discussed;

            // Assert.
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Ensures <see cref="RecordActionItem.Discussed"/> returns false when <see cref="RecordActionItem.Status"/>
        /// is set to <see cref="RecordActionItemStatus.ToBeRevisited"/>.
        /// </summary>
        [TestMethod]
        public void Discussed_ToBeRevisited_False()
        {
            // Arrange.
            var recordActionItem = RecordActionItemModels.GetValidRecordActionItem();

            // Act.
            recordActionItem.Status = RecordActionItemStatus.ToBeRevisited;
            var actual = recordActionItem.Discussed;

            // Assert.
            Assert.IsFalse(actual);
        }
    }
}

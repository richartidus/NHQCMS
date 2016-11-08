using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Unit tests for the plain data object pertaining to AgendaItems.
    /// There is some glue logic in the properties which is tested within this class.
    /// </summary>
    [TestClass]
    public class AgendaItemTests
    {
        /// <summary>
        /// We should not be able to set the name of the property to null.
        /// We should be thrown an ArgumentNullException.
        /// </summary>
        [TestMethod]
        public void When_Setting_Null_Name_Exception_Is_Thrown()
        {
            var agendaItem = new AgendaAgendaItem();

            try
            {
                agendaItem.Name = null;
                Assert.Fail(); // We should never get this far, thus we force fail at this point.
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// We should not be able to set the string to String.Empty.
        /// We should be thrown an ArgumentException
        /// </summary>
        [TestMethod]
        public void When_Setting_String_To_Empty_Exception_Is_Thown()
        {
            var agendaItem = new AgendaAgendaItem();

            try
            {
                agendaItem.Name = string.Empty; // Same as "" and " ".
                Assert.Fail();
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// When we set a name, we expect the whitespace at the start and at the end to be removed.
        /// </summary>
        [TestMethod]
        public void When_Setting_Name_Ensure_That_Result_Is_Trimmed()
        {
            var agendaItem = new AgendaAgendaItem();
            var expected = "Some Agenda Name";

            agendaItem.Name = "  Some Agenda Name  "; // This is trimmed in the property when set.

            Assert.AreEqual(expected, agendaItem.Name);
        }

        /// <summary>
        /// Ensures <see cref="AgendaAgendaItem.GetNextActionPosition"/> returns 1 if there are no actions in
        /// <see cref="AgendaAgendaItem.AgendaActions"/> yet.
        /// </summary>
        [TestMethod]
        public void GetNextActionPosition_NoActions_One()
        {
            const int firstPosition = 1;

            // Get an agenda item and ensure that there are no associated actions.
            var agendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem();
            agendaItem.AgendaActions = new List<AgendaAction>();

            Assert.AreEqual(firstPosition, agendaItem.GetNextActionPosition());
        }

        /// <summary>
        /// Ensures <see cref="AgendaAgendaItem.GetNextActionPosition"/> returns the next number if there are existing
        /// actions in <see cref="AgendaAgendaItem.AgendaActions"/>.
        /// </summary>
        [TestMethod]
        public void GetNextActionPosition_ExistingActions_NextNumber()
        {
            // Get an agenda item and ensure that there are no associated actions to start with.
            var agendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem();
            agendaItem.AgendaActions = new List<AgendaAction>();

            // Loop over multiple actions to ensure that the next number is always returned.
            for (var actionCount = 1; actionCount < 10; actionCount++)
            {
                var highestAction = AgendaActionModels.GetValidAgendaAction();
                highestAction.Position = actionCount;
                agendaItem.AgendaActions.Add(highestAction);

                var expectedNextActionPosition = actionCount + 1;
                var nextActionPosition = agendaItem.GetNextActionPosition();
                Assert.AreEqual(expectedNextActionPosition, nextActionPosition);
            }
        }
    }
}

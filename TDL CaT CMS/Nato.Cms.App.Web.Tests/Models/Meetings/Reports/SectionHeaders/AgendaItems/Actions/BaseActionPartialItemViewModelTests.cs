using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Tests for <see cref="BaseActionPartialItemViewModel"/>.
    /// </summary>
    [TestClass]
    public class BaseActionPartialItemViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="BaseActionPartialItemViewModel"/> throws if a null
        /// <see cref="BaseAction"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullAction_Throws()
        {
            try
            {
                new BaseActionPartialItemViewModel(null, false);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("action", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="BaseActionPartialItemViewModel"/> correctly sets the
        /// <see cref="BaseActionPartialItemViewModel.Id"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsId()
        {
            const int expectedId = 99999;
            var validAction = AgendaActionModels.GetValidAgendaAction(expectedId);

            var viewModel = new BaseActionPartialItemViewModel(validAction, true);

            Assert.AreEqual(expectedId, viewModel.Id);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="BaseActionPartialItemViewModel"/> correctly sets the
        /// <see cref="BaseActionPartialItemViewModel.Position"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsPosition()
        {
            var validAction = AgendaActionModels.GetValidAgendaAction();
            var expectedPosition = validAction.Position;

            var viewModel = new BaseActionPartialItemViewModel(validAction, true);

            Assert.AreEqual(expectedPosition, viewModel.Position);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="BaseActionPartialItemViewModel"/> correctly sets the
        /// <see cref="BaseActionPartialItemViewModel.Description"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsDescription()
        {
            var validAction = AgendaActionModels.GetValidAgendaAction();
            var expectedDescription = validAction.Description;

            var viewModel = new BaseActionPartialItemViewModel(validAction, true);

            Assert.AreEqual(expectedDescription, viewModel.Description);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="BaseActionPartialItemViewModel"/> correctly sets the
        /// <see cref="BaseActionPartialItemViewModel.Description"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsRelatedToActionItem()
        {
            var validAction = AgendaActionModels.GetValidAgendaAction();
            var expectedRelatedToActionItem = false;

            var viewModel = new BaseActionPartialItemViewModel(validAction, false);

            Assert.AreEqual(expectedRelatedToActionItem, viewModel.RelatedToActionItem);
        }
    }
}

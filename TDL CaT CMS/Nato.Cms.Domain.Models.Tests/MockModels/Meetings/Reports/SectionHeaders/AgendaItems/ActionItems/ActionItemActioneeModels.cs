using Moq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Sample <see cref="ActionItemActioneeModels"/> models for use in tests.
    /// </summary>
    public static class ActionItemActioneeModels
    {
        /// <summary>
        /// Gets a <see cref="ActionItemActionee"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static ActionItemActionee GetValidActionItemActioneeModel(int id = 1)
        {
            var mockActionItemActionee = new Mock<ActionItemActionee>();

            mockActionItemActionee.SetupAllProperties();

            mockActionItemActionee.Setup(actionItemActionee => actionItemActionee.ActionItem).Returns(() => RecordActionItemModels.GetValidRecordActionItem());
            mockActionItemActionee.Setup(actionItemActionee => actionItemActionee.Actionee).Returns(() => NationModels.GetValidNation());
            mockActionItemActionee.Object.InclusionType = ActioneeInclusionType.ExplictlyIncluded;

            return mockActionItemActionee.Object;
        }
    }
}

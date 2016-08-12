using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Services.MeetingServices.ReportServices.SectionHeaderServices.AgendaItemServices.RecordActionItemServices
{
    /// <summary>
    /// Interface for services that work with <see cref="RecordActionItem"/>.
    /// </summary>
    public interface IRecordActionItemService
    {
        /// <summary>
        /// Saves an <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="actionItem">The item to save.</param>
        void Save(RecordActionItem actionItem);
    }
}

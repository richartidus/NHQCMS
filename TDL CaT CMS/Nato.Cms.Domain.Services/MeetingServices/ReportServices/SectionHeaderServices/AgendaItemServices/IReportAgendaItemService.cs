using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.MeetingServices.ReportServices.SectionHeaderServices.AgendaItemServices
{
    /// <summary>
    /// Interface for services that work with <see cref="ReportAgendaItem"/>.
    /// </summary>
    public interface IReportAgendaItemService
    {
        /// <summary>
        /// Gets an active (unarchived) <see cref="ReportAgendaItem"/>.
        /// </summary>
        /// <param name="id">Data store ID of the entity to retrieve.</param>
        /// <returns>Retrieved entity.</returns>
        ReportAgendaItem GetActiveReportAgendaItem(int id);
    }
}

using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Agenda.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="UpdateAgendaActionItemViewModel"/>.
    /// </summary>
    public class UpdateAgendaActionItemViewModelBuilder
        : UpdateBaseActionItemViewModelBuilder<AgendaActionItem, UpdateAgendaActionItemViewModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaActionItemViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public UpdateAgendaActionItemViewModelBuilder(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Gets the <see cref="AgendaActionItem"/> that should be used to populate an existing view model.
        /// </summary>
        /// <returns><see cref="AgendaActionItem"/> to populate view model from.</returns>
        protected override AgendaActionItem GetDomainObject()
        {
            return UnitOfWork.GetRepository<AgendaActionItem>().Get(ViewModel.Id);
        }

        /// <summary>
        /// Creates a new instance of <see cref="UpdateAgendaActionItemViewModel"/> to populate.
        /// </summary>
        /// <returns>Newly create view model.</returns>
        protected override UpdateAgendaActionItemViewModel CreateNewViewModel()
        {
            return new UpdateAgendaActionItemViewModel();
        }

        /// <summary>
        /// Populates properties unique to <see cref="UpdateAgendaActionItemViewModel"/>.
        /// </summary>
        protected override void PopulateAdditionalProperties()
        {
            ViewModel.Id = ActionItem.Id;
            ViewModel.AgendaAgendaItemId = ActionItem.AgendaAgendaItem.Id;
        }
    }
}
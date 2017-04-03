using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="UpdateRecordActionItemViewModel"/>.
    /// </summary>
    public class UpdateRecordActionItemViewModelBuilder
        : UpdateBaseActionItemViewModelBuilder<RecordActionItem, UpdateRecordActionItemViewModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordActionItemViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public UpdateRecordActionItemViewModelBuilder(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Gets the <see cref="RecordActionItem"/> that should be used to populate an existing view model.
        /// </summary>
        /// <returns><see cref="RecordActionItem"/> to populate view model from.</returns>
        protected override RecordActionItem GetDomainObject()
        {
            return UnitOfWork.GetRepository<RecordActionItem>().Get(ViewModel.Id);
        }

        /// <summary>
        /// Creates a new instance of <see cref="UpdateRecordActionItemViewModel"/> to populate.
        /// </summary>
        /// <returns>Newly create view model.</returns>
        protected override UpdateRecordActionItemViewModel CreateNewViewModel()
        {
            return new UpdateRecordActionItemViewModel();
        }

        /// <summary>
        /// Populates properties unique to <see cref="UpdateRecordActionItemViewModel"/>.
        /// </summary>
        protected override void PopulateAdditionalProperties()
        {
            ViewModel.Id = ActionItem.Id;
            ViewModel.RecordActionDescription = ActionItem.RecordAction.Description;
            ViewModel.State = ActionItem.State;
            ViewModel.RecordAgendaItemId = ActionItem.RecordAgendaItem.Id;
        }
    }
}
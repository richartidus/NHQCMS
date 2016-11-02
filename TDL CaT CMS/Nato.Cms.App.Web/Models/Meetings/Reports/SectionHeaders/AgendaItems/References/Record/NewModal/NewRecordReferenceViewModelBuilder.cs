using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="NewRecordReferenceViewModel"/>.
    /// </summary>
    public class NewRecordReferenceViewModelBuilder
    {
        /// <summary>
        /// <see cref="UnitOfWork"/> to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private NewRecordReferenceViewModel _viewModel;

        /// <summary>
        /// <see cref="RecordAgendaItem"/> the reference is being raised against.
        /// </summary>
        private RecordAgendaItem _recordAgendaItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordReferenceViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewRecordReferenceViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="RecordAgendaItem"/> the <see cref="RecordReference"/> is being raised against.
        /// </summary>
        /// <param name="recordAgendaItem"><see cref="RecordAgendaItem"/> being raised against.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the agenda item is optional if using <see cref="SetViewModel"/> (it will be set using the value of
        /// <see cref="NewRecordReferenceViewModel.RecordAgendaItemId"/>).
        /// </remarks>
        public NewRecordReferenceViewModelBuilder SetRecordAgendaItem(RecordAgendaItem recordAgendaItem)
        {
            _recordAgendaItem = recordAgendaItem;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="NewRecordReferenceViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public NewRecordReferenceViewModelBuilder SetViewModel(NewRecordReferenceViewModel viewModel)
        {
            _viewModel = viewModel;
            SetRecordAgendaItem(_unitOfWork.GetRepository<RecordAgendaItem>().Get(_viewModel.RecordAgendaItemId));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="NewRecordReferenceViewModel"/>.</returns>
        public NewRecordReferenceViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new NewRecordReferenceViewModel();
            }

            _viewModel.RecordAgendaItemId = _recordAgendaItem.Id;

            _viewModel.Groups = _unitOfWork.GetRepository<Group>().Get()
                .OrderBy(group => group.Name)
                .Select(group => new SelectListItem
                {
                    Value = group.Id.ToString(),
                    Text = group.Name,
                    Selected = group.Id == _recordAgendaItem.Report_Section_Header.Record.Meeting.Group.Id
                });

            _viewModel.DocumentTypes = _unitOfWork.GetRepository<DocumentType>().Get()
                .OrderBy(documentType => documentType.GroupTypeSubmissibleTo)
                .ThenBy(documentType => documentType.Name)
                .Select(documentType => new SelectListItem
                {
                    Value = documentType.Id.ToString(),
                    Text = documentType.Name
                });

            return _viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_recordAgendaItem == null)
            {
                throw new BuilderException(
                    $"{nameof(SetRecordAgendaItem)} not called or set to null.",
                    nameof(SetRecordAgendaItem));
            }
        }
    }
}
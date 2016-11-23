using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="NewAgendaReferenceViewModel"/>.
    /// </summary>
    public class NewAgendaReferenceViewModelBuilder
    {
        /// <summary>
        /// <see cref="UnitOfWork"/> to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private NewAgendaReferenceViewModel _viewModel;

        /// <summary>
        /// <see cref="AgendaAgendaItem"/> the reference is being raised against.
        /// </summary>
        private AgendaAgendaItem _agendaAgendaItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAgendaReferenceViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewAgendaReferenceViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="AgendaAgendaItem"/> the <see cref="AgendaReference"/> is being raised against.
        /// </summary>
        /// <param name="agendaAgendaItem"><see cref="AgendaAgendaItem"/> being raised against.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the agenda item is optional if using <see cref="SetViewModel"/> (it will be set using the value of
        /// <see cref="NewAgendaReferenceViewModel.AgendaAgendaItemId"/>).
        /// </remarks>
        public NewAgendaReferenceViewModelBuilder SetAgendaAgendaItem(AgendaAgendaItem agendaAgendaItem)
        {
            _agendaAgendaItem = agendaAgendaItem;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="NewAgendaReferenceViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public NewAgendaReferenceViewModelBuilder SetViewModel(NewAgendaReferenceViewModel viewModel)
        {
            _viewModel = viewModel;
            SetAgendaAgendaItem(_unitOfWork.GetRepository<AgendaAgendaItem>().Get(_viewModel.AgendaAgendaItemId));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="NewAgendaReferenceViewModel"/>.</returns>
        public NewAgendaReferenceViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new NewAgendaReferenceViewModel();
            }

            _viewModel.AgendaAgendaItemId = _agendaAgendaItem.Id;

            _viewModel.Groups = _unitOfWork.GetRepository<Group>().Get()
                .OrderBy(group => group.Name)
                .Select(group => new SelectListItem
                {
                    Value = group.Id.ToString(),
                    Text = group.Name,
                    Selected = group.Id == _agendaAgendaItem.AgendaSectionHeader.Agenda.Meeting.Group.Id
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
            if (_agendaAgendaItem == null)
            {
                throw new BuilderException(
                    $"{nameof(SetAgendaAgendaItem)} not called or set to null.",
                    nameof(SetAgendaAgendaItem));
            }
        }
    }
}
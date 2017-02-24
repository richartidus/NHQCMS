using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Agenda.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="NewAgendaSectionHeaderViewModel"/>.
    /// </summary>
    public class NewAgendaSectionHeaderViewModelBuilder
    {
        /// <summary>
        /// <see cref="UnitOfWork"/> to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private NewAgendaSectionHeaderViewModel _viewModel;

        /// <summary>
        /// <see cref="Agenda"/> the header is being created on.
        /// </summary>
        private Domain.Models.Meetings.Reports.Agenda _agenda;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAgendaSectionHeaderViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewAgendaSectionHeaderViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="Agenda"/> the <see cref="AgendaSectionHeader"/> is being created on.
        /// </summary>
        /// <param name="agenda"><see cref="Agenda"/> being created on.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the agenda is optional if using <see cref="SetViewModel"/> (it will be set using the value
        /// of <see cref="NewAgendaSectionHeaderViewModel.AgendaId"/>).
        /// </remarks>
        public NewAgendaSectionHeaderViewModelBuilder SetAgenda(Domain.Models.Meetings.Reports.Agenda agenda)
        {
            _agenda = agenda;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="NewAgendaSectionHeaderViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public NewAgendaSectionHeaderViewModelBuilder SetViewModel(NewAgendaSectionHeaderViewModel viewModel)
        {
            _viewModel = viewModel;
            SetAgenda(_unitOfWork.GetRepository<Domain.Models.Meetings.Reports.Agenda>().Get(_viewModel.AgendaId));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="NewAgendaSectionHeaderViewModel"/>.</returns>
        public NewAgendaSectionHeaderViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new NewAgendaSectionHeaderViewModel();
            }

            _viewModel.AgendaId = _agenda.Id;

            return _viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_agenda == null)
            {
                throw new BuilderException(
                    $"{nameof(SetAgenda)} not called or set to null.",
                    nameof(SetAgenda));
            }
        }
    }
}
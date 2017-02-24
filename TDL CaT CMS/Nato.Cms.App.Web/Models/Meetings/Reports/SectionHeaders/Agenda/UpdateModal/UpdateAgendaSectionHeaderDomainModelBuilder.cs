using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Agenda.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="AgendaSectionHeader"/> from a <see cref="UpdateAgendaSectionHeaderViewModel"/>.
    /// </summary>
    public class UpdateAgendaSectionHeaderDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="AgendaSectionHeader"/> entities.
        /// </summary>
        private readonly AgendaSectionHeaderService _agendaSectionHeaderService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private UpdateAgendaSectionHeaderViewModel _viewModel;

        /// <summary>
        /// Domain model being built.
        /// </summary>
        private AgendaSectionHeader _agendaSectionHeader;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaSectionHeaderDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public UpdateAgendaSectionHeaderDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _agendaSectionHeaderService = new AgendaSectionHeaderService(unitOfWork);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateAgendaSectionHeaderViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public UpdateAgendaSectionHeaderDomainModelBuilder SetViewModel(UpdateAgendaSectionHeaderViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Updated <see cref="AgendaSectionHeader"/>.</returns>
        public AgendaSectionHeader Build()
        {
            Validate();

            _agendaSectionHeader = _agendaSectionHeaderService.Get(_viewModel.Id);
            _agendaSectionHeader.Name = _viewModel.Name;

            return _agendaSectionHeader;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException(
                    $"{nameof(SetViewModel)} not called or set to null.",
                    nameof(SetViewModel));
            }
        }
    }
}
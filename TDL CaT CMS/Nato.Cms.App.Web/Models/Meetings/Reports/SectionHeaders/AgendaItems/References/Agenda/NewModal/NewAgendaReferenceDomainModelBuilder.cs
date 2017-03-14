using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="AgendaReference"/> from a <see cref="NewAgendaReferenceViewModel"/>.
    /// </summary>
    public class NewAgendaReferenceDomainModelBuilder
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service to use when working with <see cref="AgendaItem"/> entities.
        /// </summary>
        private readonly AgendaAgendaItemService _agendaAgendaItemService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private NewAgendaReferenceViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAgendaReferenceDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewAgendaReferenceDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
            _agendaAgendaItemService = new AgendaAgendaItemService(_unitOfWork);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="NewAgendaReferenceViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public NewAgendaReferenceDomainModelBuilder SetViewModel(NewAgendaReferenceViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="AgendaReference"/>.</returns>
        public AgendaReference Build()
        {
            Validate();

            // Get the AgendaAgendaItem that the reference will be raised against.
            var agendaAgendaItemRaisingAgainst = _agendaAgendaItemService.Get(_viewModel.AgendaAgendaItemId);
            var revisionReferencing = _unitOfWork.GetRepository<Revision>().Get(_viewModel.RevisionId.Value);

            return new AgendaReference
            {
                AgendaAgendaItem = agendaAgendaItemRaisingAgainst,
                Position = agendaAgendaItemRaisingAgainst.GetNextReferencePosition(),
                Revision = revisionReferencing,
                MeetingRaisedAt = agendaAgendaItemRaisingAgainst.AgendaSectionHeader.Agenda.Meeting
            };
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
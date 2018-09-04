using System;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="RecordAction"/> from a <see cref="UpdateRecordActionViewModel"/>.
    /// </summary>
    public class UpdateRecordActionDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="RecordAction"/> entities.
        /// </summary>
        private readonly RecordActionService _recordActionService;

        /// <summary>
        /// Service for interaction with <see cref="Classification"/> entities.
        /// </summary>
        private readonly IClassificationService _classificationService;

        /// <summary>
        /// Helper for determining the <see cref="Releasability"/> from the view model.
        /// </summary>
        private readonly ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private UpdateRecordActionViewModel _viewModel;

        /// <summary>
        /// Domain model being built.
        /// </summary>
        private RecordAction _recordAction;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordActionDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityMembersHelper">Helper for determining the <see cref="Releasability"/> from the view model.</param>
        public UpdateRecordActionDomainModelBuilder(
            UnitOfWork unitOfWork,
            IClassificationService classificationService,
            ReleasabilityMembersHelper releasabilityMembersHelper)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _recordActionService = new RecordActionService(unitOfWork);
            _classificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService), "Cannot be null.");
            _releasabilityMembersHelper = releasabilityMembersHelper
                ?? throw new ArgumentNullException(nameof(releasabilityMembersHelper), "Cannot be null.");
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateRecordActionViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public UpdateRecordActionDomainModelBuilder SetViewModel(UpdateRecordActionViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Updated <see cref="RecordAction"/>.</returns>
        public RecordAction Build()
        {
            Validate();

            _recordAction = _recordActionService.Get(_viewModel.Id);
            _recordAction.Description = _viewModel.Description;
            _recordAction.State = _viewModel.State;

            if (_viewModel.UseMeetingsSecurityClassification)
            {
                _recordAction.InheritMeetingsSecurity = true;

                // Needed to set the navigational property to null.
                var classification = _recordAction.Classification;
                var releasability = _recordAction.Releasability;

                _recordAction.Classification = null;
                _recordAction.Releasability = null;
            }
            else
            {
                _recordAction.InheritMeetingsSecurity = false;
                _recordAction.Classification = _classificationService.Get(_viewModel.Classification.ClassificationId.Value);
                _recordAction.Releasability = _releasabilityMembersHelper
                    .DetermineReleasabilityFromViewModel(_viewModel.Releasability.ReleasabilityId, _viewModel.Releasability.OriginatorsChoiceMembers);
            }

            return _recordAction;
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
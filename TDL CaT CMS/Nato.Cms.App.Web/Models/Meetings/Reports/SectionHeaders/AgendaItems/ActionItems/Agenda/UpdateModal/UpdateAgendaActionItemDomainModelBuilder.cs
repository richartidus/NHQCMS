using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Agenda.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="AgendaActionItem"/> from a <see cref="UpdateAgendaActionItemViewModel"/>.
    /// </summary>
    public class UpdateAgendaActionItemDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="AgendaActionItem"/> entities.
        /// </summary>
        private readonly AgendaActionItemService _agendaActionItemService;

        /// <summary>
        /// Service to use when working with <see cref="DocumentOwner"/> entities.
        /// </summary>
        private readonly DocumentOwnerService<DocumentOwner> _documentOwnerService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private UpdateAgendaActionItemViewModel _viewModel;

        /// <summary>
        /// Domain model being built.
        /// </summary>
        private AgendaActionItem _agendaActionItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaActionItemDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="permissionChecker">Permission Checker.</param>
        public UpdateAgendaActionItemDomainModelBuilder(
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            PermissionChecker permissionChecker)
        {
            _agendaActionItemService = new AgendaActionItemService(unitOfWork);
            _documentOwnerService = new DocumentOwnerService<DocumentOwner>(unitOfWork, sharePointWebService, permissionChecker);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateAgendaActionItemViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public UpdateAgendaActionItemDomainModelBuilder SetViewModel(UpdateAgendaActionItemViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="AgendaActionItem"/>.</returns>
        public AgendaActionItem Build()
        {
            Validate();

            _agendaActionItem = _agendaActionItemService.Get(_viewModel.Id);

            PopulateProperties();
            PopulateActionees();

            return _agendaActionItem;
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

        /// <summary>
        /// Populates properties which are not related to other entities (only to the item itself).
        /// </summary>
        private void PopulateProperties()
        {
            _agendaActionItem.Description = _viewModel.Description;
            _agendaActionItem.Deadline = _viewModel.Deadline.Value;
            _agendaActionItem.SilenceProcedure = _viewModel.SilenceProcedure;
        }

        /// <summary>
        /// Populates actionee properties of the entity.
        /// </summary>
        private void PopulateActionees()
        {
            _agendaActionItem.IncludeAllActionees = _viewModel.Actionees.IncludeAllActionees;

            // Only attempt to add explicitly included actionees when include all is false.
            if (_agendaActionItem.IncludeAllActionees == false)
            {
                UpdateExplicitlyIncludedActionees();
            }
        }

        /// <summary>
        /// Populates entity with actionees that have been explicitly included.
        /// </summary>
        private void UpdateExplicitlyIncludedActionees()
        {
            var actioneeItems = _viewModel.Actionees.ExplicitlyIncludedActionees.Items;

            foreach (var actioneeListViewModelItem in actioneeItems)
            {
                var actionee = _documentOwnerService.Get(actioneeListViewModelItem.Value);
                if (actioneeListViewModelItem.Checked)
                {
                    _agendaActionItem.ExplictlyIncludeActionee(actionee);
                }
                else
                {
                    _agendaActionItem.RemoveExplicitlyIncludedActionee(actionee);
                }
            }
        }
    }
}
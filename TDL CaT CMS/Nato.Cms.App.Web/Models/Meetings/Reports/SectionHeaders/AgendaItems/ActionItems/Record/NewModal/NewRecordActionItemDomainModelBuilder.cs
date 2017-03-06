using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Services.SharePointServices;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="RecordActionItem"/> from a <see cref="NewRecordActionItemViewModel"/>.
    /// </summary>
    public class NewRecordActionItemDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="RecordAgendaItem"/> entities.
        /// </summary>
        private readonly RecordAgendaItemService _recordAgendaItemService;

        /// <summary>
        /// Service to use when working with <see cref="RecordAction"/> entities.
        /// </summary>
        private readonly RecordActionService _recordActionService;

        /// <summary>
        /// Service to use when working with <see cref="DocumentOwner"/> entities.
        /// </summary>
        private readonly DocumentOwnerService<DocumentOwner> _documentOwnerService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private NewRecordActionItemViewModel _viewModel;

        /// <summary>
        /// Domain model being built.
        /// </summary>
        private RecordActionItem _recordActionItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordActionItemDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        public NewRecordActionItemDomainModelBuilder(UnitOfWork unitOfWork, ISharePointWebService sharePointWebService)
        {
            _recordAgendaItemService = new RecordAgendaItemService(unitOfWork);
            _recordActionService = new RecordActionService(unitOfWork);
            _documentOwnerService = new DocumentOwnerService<DocumentOwner>(unitOfWork, sharePointWebService);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="NewRecordActionItemViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public NewRecordActionItemDomainModelBuilder SetViewModel(NewRecordActionItemViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="RecordActionItem"/>.</returns>
        public RecordActionItem Build()
        {
            Validate();

            _recordActionItem = new RecordActionItem();

            PopulateProperties();
            PopulateAssociations();
            PopulateActionees();

            return _recordActionItem;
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

            // Ensure at least one actionee has been selected.
            if (_viewModel.Actionees.IncludeAllActionees == false
                && _viewModel.Actionees.ExplicitlyIncludedActionees.Items.Any(actionee => actionee.Checked) == false)
            {
                throw new ModelInvalidException(
                    nameof(_viewModel.Actionees),
                    "At least one actionee must be included.");
            }
        }

        /// <summary>
        /// Populates properties which are not related to other entities (only to the item itself).
        /// </summary>
        private void PopulateProperties()
        {
            _recordActionItem.Description = _viewModel.Description;
            _recordActionItem.Deadline = _viewModel.Deadline.Value;
            _recordActionItem.SilenceProcedure = _viewModel.SilenceProcedure;
        }

        /// <summary>
        /// Populates properties which associate the item with a <see cref="RecordAgendaItem"/>.
        /// </summary>
        private void PopulateAssociations()
        {
            var recordAgendaItemRaisedAgainst = _recordAgendaItemService.Get(_viewModel.RecordAgendaItemId);
            var recordActionRaisedAgainst = _recordActionService.Get(_viewModel.RecordActionId);

            _recordActionItem.RecordAgendaItem = recordAgendaItemRaisedAgainst;
            _recordActionItem.RecordAction = recordActionRaisedAgainst;
            _recordActionItem.Number = recordAgendaItemRaisedAgainst.RecordSectionHeader.Record.GetNextRecordActionItemNumber(
                _recordActionItem.MeetingRaisedAt);
            _recordActionItem.MeetingRaisedAt = recordAgendaItemRaisedAgainst.RecordSectionHeader.Record.Meeting;

            // Add comment to record action for establishing action item.
            recordActionRaisedAgainst.Comments.Add(new RecordActionComment { RecordActionItem = _recordActionItem, RecordActionItemState = AgendaItemElementState.Open });
        }

        /// <summary>
        /// Populates actionee properties of the entity.
        /// </summary>
        private void PopulateActionees()
        {
            _recordActionItem.IncludeAllActionees = _viewModel.Actionees.IncludeAllActionees;

            // Only attempt to add explicitly included actionees when include all is false.
            if (_recordActionItem.IncludeAllActionees == false)
            {
                AddExplicitlyIncludedActionees();
            }
        }

        /// <summary>
        /// Populates entity with actionees that have been explicitly included.
        /// </summary>
        private void AddExplicitlyIncludedActionees()
        {
            var checkedActioneeItems = _viewModel.Actionees.ExplicitlyIncludedActionees.Items
                .Where(item => item.Checked);

            foreach (var actioneeListViewModelItem in checkedActioneeItems)
            {
                var actionee = _documentOwnerService.Get(actioneeListViewModelItem.Value);
                _recordActionItem.ExplictlyIncludeActionee(actionee);
            }
        }
    }
}
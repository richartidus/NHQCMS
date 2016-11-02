using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.SharePointServices;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="RecordActionItem"/> from a <see cref="UpdateRecordActionItemViewModel"/>.
    /// </summary>
    public class UpdateRecordActionItemDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="RecordActionItem"/> entities.
        /// </summary>
        private readonly RecordActionItemService _recordActionItemService;

        /// <summary>
        /// Service to use when working with <see cref="DocumentOwner"/> entities.
        /// </summary>
        private readonly DocumentOwnerService<DocumentOwner> _documentOwnerService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private UpdateRecordActionItemViewModel _viewModel;

        /// <summary>
        /// Domain model being built.
        /// </summary>
        private RecordActionItem _recordActionItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordActionItemDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        public UpdateRecordActionItemDomainModelBuilder(UnitOfWork unitOfWork, ISharePointWebService sharePointWebService)
        {
            _recordActionItemService = new RecordActionItemService(unitOfWork);
            _documentOwnerService = new DocumentOwnerService<DocumentOwner>(unitOfWork, sharePointWebService);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateRecordActionItemViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public UpdateRecordActionItemDomainModelBuilder SetViewModel(UpdateRecordActionItemViewModel viewModel)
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

            _recordActionItem = _recordActionItemService.Get(_viewModel.Id);

            PopulateProperties();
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
                    "At lease one actionee must be included.");
            }
        }

        /// <summary>
        /// Populates properties which are not related to other entities (only to the item itself).
        /// </summary>
        private void PopulateProperties()
        {
            // Add comment to record action for closed action item, if state is changes to closed.
            if (_recordActionItem.State != _viewModel.State && _viewModel.State == AgendaItemElementState.Closed)
            {
                _recordActionItem.RecordAction.Comments.Add(new RecordActionComment { RecordActionItem = _recordActionItem, RecordActionItemState = _viewModel.State });
            }

            _recordActionItem.Description = _viewModel.Description;
            _recordActionItem.Deadline = _viewModel.Deadline.Value;
            _recordActionItem.SilentProcedure = _viewModel.SilentProcedure;
            _recordActionItem.State = _viewModel.State;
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
                    _recordActionItem.ExplictlyIncludeActionee(actionee);
                }
                else
                {
                    _recordActionItem.RemoveExplicitlyIncludedActionee(actionee);
                }
            }
        }
    }
}
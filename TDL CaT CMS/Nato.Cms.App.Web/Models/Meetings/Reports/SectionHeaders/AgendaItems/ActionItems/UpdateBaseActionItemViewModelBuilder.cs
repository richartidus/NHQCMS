using System.Linq;
using Nato.Cms.App.Web.Models.Editors.ActioneeList;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Builder containing logic shared by all view model builders for updating <see cref="BaseActionItem"/> entities.
    /// </summary>
    /// <typeparam name="TDomainObject">Type of <see cref="BaseActionItem"/> being updated.</typeparam>
    /// <typeparam name="TViewModel">
    /// Type of <see cref="BaseActionItemViewModel"/> representing the domain object.
    /// </typeparam>
    public abstract class UpdateBaseActionItemViewModelBuilder<TDomainObject, TViewModel>
        : BaseActionItemViewModelBuilder
        where TDomainObject : BaseActionItem
        where TViewModel : BaseActionItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="UpdateBaseActionItemViewModelBuilder{TDomainObject, TViewModel}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        protected UpdateBaseActionItemViewModelBuilder(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Gets the <see cref="BaseActionItem"/> to build the view model from.
        /// </summary>
        protected TDomainObject ActionItem { get; private set; }

        /// <summary>
        /// Gets the <see cref="BaseActionItemViewModel"/> to populate.
        /// </summary>
        protected TViewModel ViewModel { get; private set; }

        /// <summary>
        /// Gets the <see cref="Meeting"/> that the <see cref="BaseActionItem"/> is associated with.
        /// </summary>
        protected override Meeting Meeting => ActionItem.Meeting;

        /// <summary>
        /// Sets the <see cref="BaseActionItem"/> that the view model represents.
        /// </summary>
        /// <param name="actionItem"><see cref="BaseActionItem"/> being edited.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the item is optional if using <see cref="SetViewModel"/> (it will instead be set internally using
        /// <see cref="GetDomainObject"/>).
        /// </remarks>
        public UpdateBaseActionItemViewModelBuilder<TDomainObject, TViewModel> SetActionItem(TDomainObject actionItem)
        {
            ActionItem = actionItem;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel">View model to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public UpdateBaseActionItemViewModelBuilder<TDomainObject, TViewModel> SetViewModel(TViewModel viewModel)
        {
            ViewModel = viewModel;
            SetActionItem(GetDomainObject());

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated view model.</returns>
        public TViewModel Build()
        {
            Validate();

            if (ViewModel == null)
            {
                // View model was not provided, make a new one and populate it.
                ViewModel = CreateNewViewModel();
                PopulateProperties();
            }

            PopulateActionees();

            return ViewModel;
        }

        /// <summary>
        /// Gets the domain object that should be used to populate the view model from <see cref="ViewModel"/>.
        /// </summary>
        /// <returns>Domain object to represent in <see cref="ViewModel"/>.</returns>
        protected abstract TDomainObject GetDomainObject();

        /// <summary>
        /// Creates a new model to use in <see cref="ViewModel"/>.
        /// </summary>
        /// <returns>Newly create <see cref="ViewModel"/>.</returns>
        protected abstract TViewModel CreateNewViewModel();

        /// <summary>
        /// Populates additional properties that are unique to view models used by builders inheriting from this one.
        /// </summary>
        protected abstract void PopulateAdditionalProperties();

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (ActionItem == null)
            {
                throw new BuilderException(
                    $"{nameof(SetActionItem)} not called or set to null.",
                    nameof(SetActionItem));
            }
        }

        /// <summary>
        /// Populates the property fields of the view model.
        /// </summary>
        private void PopulateProperties()
        {
            ViewModel.Description = ActionItem.Description;
            ViewModel.Deadline = ActionItem.Deadline;
            ViewModel.SilenceProcedure = ActionItem.SilenceProcedure;

            PopulateAdditionalProperties();
        }

        /// <summary>
        /// Populates <see cref="BaseActionItemViewModel.Actionees"/>.
        /// </summary>
        private void PopulateActionees()
        {
            // Get available actionees.
            var actionees = GetAvailableActionees();

            // Convert actionees to view models and re-order.
            var listItems = actionees
                .Where(actionee => ActionItem.SelfExemptedActionees.Contains(actionee) == false)
                .Select(actionee => new ActioneeListViewModelItem(actionee))
                .OrderBy(actionee => actionee.Label)
                .ToList();

            // Assign actionees to view model.
            ViewModel.Actionees.ExplicitlyIncludedActionees.Items = listItems;

            // Assign self-exempted actionees to view model.
            if (ActionItem.SelfExemptedActionees.Any())
            {
                ViewModel.Actionees.SelfExemptedActionees = string.Join(
                    ", ",
                    ActionItem.SelfExemptedActionees.Select(actionee => actionee.Abbreviation));
            }

            // Assign the IncludeAllActionees property to the view model.
            ViewModel.Actionees.IncludeAllActionees = ActionItem.IncludeAllActionees;

            // If not including all actionees, check the ones that are explicitly included.
            if (ActionItem.IncludeAllActionees == false)
            {
                foreach (var actioneeOption in ViewModel.Actionees.ExplicitlyIncludedActionees.Items)
                {
                    if (
                        ActionItem.ExplicitlyIncludedActionees.Select(actionee => actionee.Id)
                            .Contains(actioneeOption.Value))
                    {
                        actioneeOption.Checked = true;
                    }
                }
            }
        }
    }
}
using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// Populates an <see cref="AccessRequestViewModel"/>.
    /// </summary>
    public class AccessRequestViewModelBuilder
    {
        /// <summary>
        /// Unit of Work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model being populated.
        /// </summary>
        private AccessRequestViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public AccessRequestViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel">View model to populate.</param>
        /// <returns>The current builder object.</returns>
        public AccessRequestViewModelBuilder SetViewModel(AccessRequestViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Populates properties on the provided <see cref="AccessRequestViewModel"/>.
        /// </summary>
        /// <returns>Populated view model.</returns>
        public AccessRequestViewModel Build()
        {
            Validate();

            PopulateSelectLists();

            return _viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException($"{nameof(SetViewModel)} not called or set to null.", nameof(SetViewModel));
            }
        }

        /// <summary>
        /// Populates the select list properties of the view model.
        /// </summary>
        private void PopulateSelectLists()
        {
            _viewModel.Groups = GetGroupSelectList();
        }

        /// <summary>
        /// Gets a <see cref="SelectList"/> of <see cref="Group"/> that can be joined.
        /// </summary>
        /// <returns>List of joinable groups.</returns>
        private SelectList GetGroupSelectList()
        {
            return new SelectList(
                _unitOfWork.GetRepository<Group>().GetJoinable().OrderBy(group => group.Name),
                "Id",
                "Name");
        }
    }
}

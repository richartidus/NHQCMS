using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.DraftSubmissions;
using Nato.Cms.Domain.Repositories;
using System;

namespace Nato.Cms.App.Web.Builders
{
    /// <summary>
    /// Builder for the <see cref="DraftSubmissionsViewModel"/>
    /// </summary>
    public class DraftSubmissionsViewModelBuilder
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="DraftSubmissionsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public DraftSubmissionsViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Build the view model.
        /// </summary>
        /// <returns>View model containing the draft submissions for the current user.</returns>
        public DraftSubmissionsViewModel Build()
        {
            var viewModel = new DraftSubmissionsViewModel();
            return viewModel;
        }
    }
}
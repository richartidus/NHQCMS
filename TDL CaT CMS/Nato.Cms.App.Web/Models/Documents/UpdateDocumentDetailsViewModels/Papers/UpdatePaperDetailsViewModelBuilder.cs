using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Papers
{
    /// <summary>
    /// Builder for creating a <see cref="UpdatePaperDetailsViewModel"/>.
    /// </summary>
    public class UpdatePaperDetailsViewModelBuilder : BaseUpdateCapabilityTeamDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatePaperDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="user">User that is creating the view model.</param>
        public UpdatePaperDetailsViewModelBuilder(UnitOfWork unitOfWork, User user)
            : base(unitOfWork, user)
        {
        }

        /// <summary>
        /// Set the <see cref="UpdatePaperDetailsViewModel"/> to construct the view model from.
        /// </summary>
        /// <param name="viewModel">View model to construct the view model form.</param>
        /// <returns>Builder with the <see cref="UpdatePaperDetailsViewModel"/> set to construct from. </returns>
        public UpdatePaperDetailsViewModelBuilder WithViewModel(UpdatePaperDetailsViewModel viewModel)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Set the <see cref="Domain.Models.Paper"/> to construct the view model from.
        /// </summary>
        /// <param name="paper">Paper to construct the view model from.</param>
        /// <returns>Builder with the <see cref="Domain.Models.Paper"/> set to construct from.</returns>
        public UpdatePaperDetailsViewModelBuilder WithPaper(Paper paper)
        {
            Document = paper;
            return this;
        }

        /// <summary>
        /// Build the <see cref="UpdatePaperDetailsViewModel"/>.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        /// <exception cref="BuilderException">Thrown if an incorrect build has occured.</exception>
        public UpdatePaperDetailsViewModel Build()
        {
            throw new NotImplementedException();
        }
    }
}
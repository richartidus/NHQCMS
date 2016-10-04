using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposalViewModels;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Factory for constructing correct partial view results for a document.
    /// </summary>
    public class UpdateDocumentPartialViewFactory
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private UnitOfWork _unitOfWork;

        /// <summary>
        /// The current user retrieving the view.
        /// </summary>
        private User _currentUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDocumentPartialViewFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interactionw with the database.</param>
        /// <param name="currentUser">Current user that is retrieving the view.</param>
        public UpdateDocumentPartialViewFactory(UnitOfWork unitOfWork, User currentUser)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), $"Unit of Work cannot be null.");
            }

            if (currentUser == null)
            {
                throw new ArgumentNullException(nameof(currentUser), $"Current user cannot be null.");
            }

            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>
        /// Retrieve the <see cref="PartialViewResult"/> for a <see cref="ChangeProposal"/>, based on its
        /// <see cref="Document.PaperType"/>.
        /// </summary>
        /// <param name="changeProposal">Change Proposal to retrieve partial view for.</param>
        /// <returns>Partial view result containing the details of the provided <see cref="ChangeProposal"/>.</returns>
        public ViewDto GetViewForDocument(ChangeProposal changeProposal)
        {
            if (changeProposal == null)
            {
                throw new ArgumentNullException(nameof(changeProposal), "Change Proposal cannot be null.");
            }

            var partialViewToReturn = default(ViewDto);

            switch (changeProposal.PaperType)
            {
                case PaperType.ChangeProposal:
                    partialViewToReturn = GetChangeProposalPartialView(changeProposal);
                break;
            }

            return partialViewToReturn;
        }

        /// <summary>
        /// Retrieve the partial view result for a <see cref="ChangeProposal"/>.
        /// </summary>
        /// <param name="revision">Revision to retrieve partial view for.</param>
        /// <returns>Partial View result for a <see cref="ChangeProposal"/>.</returns>
        private ViewDto GetChangeProposalPartialView(ChangeProposal revision)
        {
            var builder = new UpdateChangeProposalDetailsViewModelBuilder(_unitOfWork, _currentUser);
            var viewModel = builder.WithChangeProposal(revision).Build();

            return new ViewDto("~/Views/DocumentMetadataModification/_UpdateChangeProposalMetadata.cshtml", viewModel);
        }
    }
}
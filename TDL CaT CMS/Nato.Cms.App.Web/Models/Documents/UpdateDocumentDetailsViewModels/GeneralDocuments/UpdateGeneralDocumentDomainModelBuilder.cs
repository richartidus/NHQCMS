using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.GeneralDocuments
{
    /// <summary>
    /// Builder for constructing <see cref="Paper"/> entities, from a <see cref="UpdateGeneralDocumentViewModel"/>.
    /// </summary>
    public class UpdateGeneralDocumentDomainModelBuilder : BaseUpdateCapabilityDocumentDomainModelBuilder
    {
        /// <summary>
        /// View model to construct the domain model with.
        /// </summary>
        private UpdateGeneralDocumentViewModel _paperViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateGeneralDocumentDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="releasabilityHelper">Releasability Helper to retrieve a <see cref="Releasability"/> from the view model.</param>
        public UpdateGeneralDocumentDomainModelBuilder(UnitOfWork unitOfWork, ReleasabilityMembersHelper releasabilityHelper)
            : base
            (unitOfWork, releasabilityHelper)
        {
        }

        /// <summary>
        /// Set the view model to use to construct the domain model.
        /// </summary>
        /// <param name="viewModel">View model to construct the domain model with.</param>
        /// <returns>Builder with the view model set.</returns>
        public UpdateGeneralDocumentDomainModelBuilder WithViewModel(UpdateGeneralDocumentViewModel viewModel)
        {
            _paperViewModel = viewModel;

            return this;
        }

        /// <summary>
        /// Construct the domain model from the view model set.
        /// </summary>
        /// <returns>Domain model, constructed from the view model set.</returns>
        public GeneralDocument Build()
        {
            Validate();

            var generalDocument = UnitOfWork.GetRepository<GeneralDocument>().Get(_paperViewModel.DocumentId);
            var revision = generalDocument.Revisions.FirstOrDefault(paperRevision => paperRevision.Id == _paperViewModel.RevisionId);

            if (generalDocument.OnlyContainsDrafts)
            {
                generalDocument.Title = _paperViewModel.Title;
            }

            revision.Releasability = ReleasabilityMembersHelper
                .DetermineReleasabilityFromViewModel(_paperViewModel.ReleasabilityId, _paperViewModel.OriginatorsChoice.Members);
            revision.Classification = UnitOfWork.GetRepository<Classification>().Get(_paperViewModel.ClassificationId);

            return generalDocument;
        }

        /// <summary>
        /// Validate that the builder is in a state to build.
        /// </summary>
        /// <exception cref="BuilderException">Thrown if the builder is not in a state to call <see cref="Build"/>.</exception>
        private void Validate()
        {
            if (_paperViewModel == null)
            {
                throw new BuilderException($"{nameof(WithViewModel)} not called or set to null.", nameof(WithViewModel));
            }
        }
    }
}
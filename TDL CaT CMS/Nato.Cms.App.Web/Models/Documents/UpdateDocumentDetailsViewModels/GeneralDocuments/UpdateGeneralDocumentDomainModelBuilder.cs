using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.GeneralDocuments
{
    /// <summary>
    /// Builder for constructing <see cref="GeneralDocument"/> entities, from a <see cref="UpdateGeneralDocumentDetailsViewModel"/>.
    /// </summary>
    public class UpdateGeneralDocumentDomainModelBuilder : BaseUpdateCapabilityDocumentDomainModelBuilder
    {
        /// <summary>
        /// View model to construct the domain model with.
        /// </summary>
        private UpdateGeneralDocumentDetailsViewModel _generalDocumentViewModel;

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
        public UpdateGeneralDocumentDomainModelBuilder WithViewModel(UpdateGeneralDocumentDetailsViewModel viewModel)
        {
            _generalDocumentViewModel = viewModel;

            return this;
        }

        /// <summary>
        /// Construct the domain model from the view model set.
        /// </summary>
        /// <returns>Domain model, constructed from the view model set.</returns>
        public GeneralDocument Build()
        {
            Validate();

            var generalDocument = UnitOfWork.GetRepository<GeneralDocument>().Get(_generalDocumentViewModel.DocumentId);
            var revision = generalDocument.Revisions.FirstOrDefault(generalDocumentRevision => generalDocumentRevision.Id == _generalDocumentViewModel.RevisionId);

            if (generalDocument.OnlyContainsDrafts)
            {
                generalDocument.Title = _generalDocumentViewModel.Title;
            }

            var releasability = default(Releasability);

            if (_generalDocumentViewModel.Releasability.ReleasabilityId == null)
            {
                releasability = UnitOfWork.GetRepository<Releasability>()
                    .UnderlyingDbSet()
                    .Where(x => x.Name == Releasability.NoneName)
                    .SingleOrDefault();
            }
            else
            {
                releasability = ReleasabilityMembersHelper
                .DetermineReleasabilityFromViewModel(_generalDocumentViewModel.Releasability.ReleasabilityId.Value, _generalDocumentViewModel.Releasability.OriginatorsChoiceMembers);
            }

            revision.Releasability = releasability;
            revision.Classification = UnitOfWork.GetRepository<Classification>().Get(_generalDocumentViewModel.Classification.ClassificationId.Value);

            return generalDocument;
        }

        /// <summary>
        /// Validate that the builder is in a state to build.
        /// </summary>
        /// <exception cref="BuilderException">Thrown if the builder is not in a state to call <see cref="Build"/>.</exception>
        private void Validate()
        {
            if (_generalDocumentViewModel == null)
            {
                throw new BuilderException($"{nameof(WithViewModel)} not called or set to null.", nameof(WithViewModel));
            }
        }
    }
}
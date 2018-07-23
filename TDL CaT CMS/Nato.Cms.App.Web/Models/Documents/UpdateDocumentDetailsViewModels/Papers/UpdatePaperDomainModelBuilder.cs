using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Papers
{
    /// <summary>
    /// Builder for constructing <see cref="Paper"/> entities, from a <see cref="UpdatePaperDetailsViewModel"/>.
    /// </summary>
    public class UpdatePaperDomainModelBuilder : BaseUpdateCapabilityDocumentDomainModelBuilder
    {
        /// <summary>
        /// View model to construct the domain model with.
        /// </summary>
        private UpdatePaperDetailsViewModel _paperViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatePaperDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="releasabilityHelper">Releasability Helper to retrieve a <see cref="Releasability"/> from the view model.</param>
        public UpdatePaperDomainModelBuilder(UnitOfWork unitOfWork, ReleasabilityMembersHelper releasabilityHelper)
            : base
            (unitOfWork, releasabilityHelper)
        {
        }

        /// <summary>
        /// Set the view model to use to construct the domain model.
        /// </summary>
        /// <param name="viewModel">View model to construct the domain model with.</param>
        /// <returns>Builder with the view model set.</returns>
        public UpdatePaperDomainModelBuilder WithViewModel(UpdatePaperDetailsViewModel viewModel)
        {
            _paperViewModel = viewModel;

            return this;
        }

        /// <summary>
        /// Construct the domain model from the view model set.
        /// </summary>
        /// <returns>Domain model, constructed from the view model set.</returns>
        public Paper Build()
        {
            Validate();

            var paper = UnitOfWork.GetRepository<Paper>().Get(_paperViewModel.DocumentId);
            var revision = paper.Revisions.FirstOrDefault(paperRevision => paperRevision.Id == _paperViewModel.RevisionId);
            var releasability = default(Releasability);

            if (_paperViewModel.Releasability.ReleasabilityId == null)
            {
                releasability = UnitOfWork.GetRepository<Releasability>()
                    .UnderlyingDbSet()
                    .Where(x => x.Name == Releasability.NoneName)
                    .SingleOrDefault();
            }
            else
            {
                releasability = ReleasabilityMembersHelper
                .DetermineReleasabilityFromViewModel(_paperViewModel.Releasability.ReleasabilityId.Value, _paperViewModel.Releasability.OriginatorsChoiceMembers);
            }

            if (paper.OnlyContainsDrafts)
            {
                paper.Title = _paperViewModel.Title;
            }

            revision.Releasability = releasability;
            revision.Classification = UnitOfWork.GetRepository<Classification>().Get(_paperViewModel.Classification.ClassificationId.Value);

            return paper;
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
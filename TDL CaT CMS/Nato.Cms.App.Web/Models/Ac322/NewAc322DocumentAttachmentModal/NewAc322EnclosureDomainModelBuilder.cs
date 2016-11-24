using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Ac322.NewAc322DocumentAttachmentModal
{
    /// <summary>
    /// Builder to populate a <see cref="Ac322DocumentEnclosure"/> from a
    /// <see cref="NewAc322DocumentAttachmentViewModel"/>.
    /// </summary>
    public class NewAc322EnclosureDomainModelBuilder
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private NewAc322DocumentAttachmentViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAc322EnclosureDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewAc322EnclosureDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="NewAc322DocumentAttachmentViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public NewAc322EnclosureDomainModelBuilder SetViewModel(NewAc322DocumentAttachmentViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="Ac322DocumentEnclosure"/>.</returns>
        public Ac322DocumentEnclosure Build()
        {
            Validate();

            // Get the Ac322Document that the enclosure will be raised against.
            var ac322DocumentRaisingAgainst = _unitOfWork.GetRepository<Ac322Document>().Get(_viewModel.Ac322DocumentId);
            var revisionReferencing = _unitOfWork.GetRepository<Revision>().Get(_viewModel.RevisionId.Value);

            return new Ac322DocumentEnclosure(
                ac322DocumentRaisingAgainst,
                revisionReferencing,
                ac322DocumentRaisingAgainst.GetNextEnclosurePosition());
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
        }
    }
}
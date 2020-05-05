using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Nhqc3s.NewNhqc3sDocumentAttachmentModal
{
    /// <summary>
    /// Builder to populate a <see cref="Nhqc3sDocumentAnnex"/> from a
    /// <see cref="NewNhqc3sDocumentAttachmentViewModel"/>.
    /// </summary>
    public class NewNhqc3sAnnexDomainModelBuilder
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private NewNhqc3sDocumentAttachmentViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewNhqc3sAnnexDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewNhqc3sAnnexDomainModelBuilder(UnitOfWork unitOfWork)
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
        /// <param name="viewModel"><see cref="NewNhqc3sDocumentAttachmentViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public NewNhqc3sAnnexDomainModelBuilder SetViewModel(NewNhqc3sDocumentAttachmentViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="Nhqc3sDocumentAnnex"/>.</returns>
        public Nhqc3sDocumentAnnex Build()
        {
            Validate();

            // Get the Nhqc3sDocument that the annex will be raised against.
            var ac322DocumentRaisingAgainst = _unitOfWork.GetRepository<Nhqc3sDocument>().Get(_viewModel.Nhqc3sDocumentId);
            var revisionAnnexing = _unitOfWork.GetRepository<Revision>().Get(_viewModel.Revision.Id);

            return new Nhqc3sDocumentAnnex(
                ac322DocumentRaisingAgainst,
                revisionAnnexing,
                ac322DocumentRaisingAgainst.GetNextAnnexPosition());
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
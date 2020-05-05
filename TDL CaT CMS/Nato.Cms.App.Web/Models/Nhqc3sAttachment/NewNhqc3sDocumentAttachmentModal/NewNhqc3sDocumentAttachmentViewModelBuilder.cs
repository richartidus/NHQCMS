using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Nhqc3s.NewNhqc3sDocumentAttachmentModal
{
    /// <summary>
    /// Builder to populate a <see cref="NewNhqc3sDocumentAttachmentViewModel"/>.
    /// </summary>
    public class NewNhqc3sDocumentAttachmentViewModelBuilder
    {
        /// <summary>
        /// <see cref="UnitOfWork"/> to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private NewNhqc3sDocumentAttachmentViewModel _viewModel;

        /// <summary>
        /// <see cref="Nhqc3sDocument"/> the attachment is being raised against.
        /// </summary>
        private Nhqc3sDocument _nhqc3sDocument;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewNhqc3sDocumentAttachmentViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewNhqc3sDocumentAttachmentViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="Nhqc3sDocument"/> the <see cref="Nhqc3sDocumentAttachment"/> is being raised against.
        /// </summary>
        /// <param name="nhqc3sDocument"><see cref="Nhqc3sDocument"/> being raised against.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the document is optional if using <see cref="SetViewModel"/> (it will be set using the value of
        /// <see cref="NewNhqc3sDocumentAttachmentViewModel.Nhqc3sDocumentId"/>).
        /// </remarks>
        public NewNhqc3sDocumentAttachmentViewModelBuilder SetNhqc3sDocument(Nhqc3sDocument nhqc3sDocument)
        {
            _nhqc3sDocument = nhqc3sDocument;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="NewNhqc3sDocumentAttachmentViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public NewNhqc3sDocumentAttachmentViewModelBuilder SetViewModel(NewNhqc3sDocumentAttachmentViewModel viewModel)
        {
            _viewModel = viewModel;
            SetNhqc3sDocument(_unitOfWork.GetRepository<Nhqc3sDocument>().Get(_viewModel.Nhqc3sDocumentId));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="NewNhqc3sDocumentAttachmentViewModel"/>.</returns>
        public NewNhqc3sDocumentAttachmentViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new NewNhqc3sDocumentAttachmentViewModel();
            }

            _viewModel.Nhqc3sDocumentId = _nhqc3sDocument.Id;

            _viewModel.Groups = _unitOfWork.GetRepository<Group>().Get()
                .OrderBy(group => group.Name)
                .Select(group => new SelectListItem
                {
                    Value = group.Id.ToString(),
                    Text = group.Name,
                    Selected = group.Id == _nhqc3sDocument.Group.Id
                });

            _viewModel.DocumentTypes = _unitOfWork.GetRepository<DocumentType>().Get()
                .OrderBy(documentType => documentType.GroupTypeSubmissibleTo)
                .ThenBy(documentType => documentType.Name)
                .Select(documentType => new SelectListItem
                {
                    Value = documentType.Id.ToString(),
                    Text = documentType.Name
                });

            return _viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_nhqc3sDocument == null)
            {
                throw new BuilderException(
                    $"{nameof(SetNhqc3sDocument)} not called or set to null.",
                    nameof(SetNhqc3sDocument));
            }
        }
    }
}
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Ac322.NewAc322DocumentAttachmentModal
{
    /// <summary>
    /// Builder to populate a <see cref="NewAc322DocumentAttachmentViewModel"/>.
    /// </summary>
    public class NewAc322DocumentAttachmentViewModelBuilder
    {
        /// <summary>
        /// <see cref="UnitOfWork"/> to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private NewAc322DocumentAttachmentViewModel _viewModel;

        /// <summary>
        /// <see cref="Ac322Document"/> the attachment is being raised against.
        /// </summary>
        private Ac322Document _ac322Document;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAc322DocumentAttachmentViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewAc322DocumentAttachmentViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="Ac322Document"/> the <see cref="Ac322DocumentAttachment"/> is being raised against.
        /// </summary>
        /// <param name="ac322Document"><see cref="Ac322Document"/> being raised against.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the document is optional if using <see cref="SetViewModel"/> (it will be set using the value of
        /// <see cref="NewAc322DocumentAttachmentViewModel.Ac322DocumentId"/>).
        /// </remarks>
        public NewAc322DocumentAttachmentViewModelBuilder SetAc322Document(Ac322Document ac322Document)
        {
            _ac322Document = ac322Document;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="NewAc322DocumentAttachmentViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public NewAc322DocumentAttachmentViewModelBuilder SetViewModel(NewAc322DocumentAttachmentViewModel viewModel)
        {
            _viewModel = viewModel;
            SetAc322Document(_unitOfWork.GetRepository<Ac322Document>().Get(_viewModel.Ac322DocumentId));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="NewAc322DocumentAttachmentViewModel"/>.</returns>
        public NewAc322DocumentAttachmentViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new NewAc322DocumentAttachmentViewModel();
            }

            _viewModel.Ac322DocumentId = _ac322Document.Id;

            _viewModel.Groups = _unitOfWork.GetRepository<Group>().Get()
                .OrderBy(group => group.Name)
                .Select(group => new SelectListItem
                {
                    Value = group.Id.ToString(),
                    Text = group.Name,
                    Selected = group.Id == _ac322Document.SubmittedTo().Id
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
            if (_ac322Document == null)
            {
                throw new BuilderException(
                    $"{nameof(SetAc322Document)} not called or set to null.",
                    nameof(SetAc322Document));
            }
        }
    }
}
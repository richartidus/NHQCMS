using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Ac322.ChangeAc322HeaderLogoModal
{
    /// <summary>
    /// Builder for <see cref="ChangeAc322HeaderLogoViewModel"/>.
    /// </summary>
    public class ChangeAc322HeaderLogoViewModelBuilder
    {
        /// <summary>
        /// <see cref="UnitOfWork"/> to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private ChangeAc322HeaderLogoViewModel _viewModel;

        /// <summary>
        /// <see cref="Ac322Document"/> the reference is being raised against.
        /// </summary>
        private Ac322Document _ac322Document;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeAc322HeaderLogoViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public ChangeAc322HeaderLogoViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="Ac322Document"/> the <see cref="Ac322DocumentReference"/> is being raised against.
        /// </summary>
        /// <param name="ac322Document"><see cref="Ac322Document"/> being raised against.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the document is optional if using <see cref="SetViewModel"/> (it will be set using the value of
        /// <see cref="ChangeAc322HeaderLogoViewModel.Ac322DocumentId"/>).
        /// </remarks>
        public ChangeAc322HeaderLogoViewModelBuilder SetAc322Document(Ac322Document ac322Document)
        {
            _ac322Document = ac322Document;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="ChangeAc322HeaderLogoViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public ChangeAc322HeaderLogoViewModelBuilder SetViewModel(ChangeAc322HeaderLogoViewModel viewModel)
        {
            _viewModel = viewModel;
            SetAc322Document(_unitOfWork.GetRepository<Ac322Document>().Get(_viewModel.Ac322DocumentId));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="ChangeAc322HeaderLogoViewModel"/>.</returns>
        public ChangeAc322HeaderLogoViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new ChangeAc322HeaderLogoViewModel();
            }

            _viewModel.Ac322DocumentId = _ac322Document.Id;
            _viewModel.HeaderLogos = new SelectList(
                _unitOfWork.GetRepository<ImsHeaderLogo>().Get()
                    .OrderBy(headerLogo => headerLogo.DisplayName),
                nameof(ImsHeaderLogo.Id),
                nameof(ImsHeaderLogo.DisplayName));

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
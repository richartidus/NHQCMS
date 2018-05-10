using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models.Builders
{
    /// <summary>
    /// Builds a domain model of <see cref="UpdateDataLinkListItemViewModel"/>.
    /// </summary>
    public class DataLinkDomainModelBuilder
    {
        /// <summary>
        /// Service for interacting with <see cref="DataLink"/> entities.
        /// </summary>
        private readonly IDataLinkService _dataLinkService;

        /// <summary>
        /// Service for interacting with the <see cref="DataLinkImplementationDetail"/> entitites.
        /// </summary>
        private readonly IDataLinkImplementationService _dataLinkImplementationService;

        /// <summary>
        /// Service for interacting with <see cref="DataLinkImplementationPriority"/>.
        /// </summary>
        private readonly IPriorityService _priorityService;

        /// <summary>
        /// View model used to handle <see cref="DataLink"/> CRUD functions.
        /// </summary>
        private UpdateDataLinkListItemViewModel _viewModel;

        /// <summary>
        /// The domain model to build.
        /// </summary>
        private DataLinkImplementationDetail _dataLinkImplementationDetail;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataLinkDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="dataLinkService">Service to use when working with <see cref="DataLink"/>s.</param>
        public DataLinkDomainModelBuilder(UnitOfWork unitOfWork, IDataLinkService dataLinkService)
        {
            _dataLinkImplementationService = new DataLinkImplementationService(unitOfWork);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateDataLinkListItemViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public DataLinkDomainModelBuilder SetViewModel(UpdateDataLinkListItemViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="DataLinkImplementationDetail"/>.</returns>
        public DataLinkImplementationDetail Build()
        {
            Validate();

            // TODO \\
            _dataLinkImplementationDetail.PlatformId = _viewModel.PlatformId;

            return _dataLinkImplementationDetail;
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
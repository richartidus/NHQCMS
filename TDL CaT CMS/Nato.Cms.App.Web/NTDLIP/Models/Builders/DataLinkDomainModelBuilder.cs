using System;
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
        /// Service for interacting with the <see cref="Platform"/> entities.
        /// </summary>
        private readonly IPlatformService _platformService;

        /// <summary>
        /// View model used to handle <see cref="DataLink"/> CRUD functions.
        /// </summary>
        private UpdateDataLinkListItemViewModel _viewModel;

        /// <summary>
        /// The domain model to post to the database.
        /// </summary>
        private DataLinkImplementationDetail _domainModel;

        /// <summary>
        /// The <see cref="DataLink"/> to pass into the constructor of the domain model.
        /// </summary>
        private DataLink _dataLink;

        /// <summary>
        /// The <see cref="Platform"/> to pass into the constructor of the domain model.
        /// </summary>
        private Platform _platform;

        /// <summary>
        /// The <see cref="DataLinkImplementationPriority"/> to pass into the constructor of the domain model.
        /// </summary>
        private DataLinkImplementationPriority _priority;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataLinkDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        /// <param name="dataLinkService">Service to use when working with <see cref="DataLink"/>s.</param>
        /// <param name="platformService">Service for interacting with the <see cref="Platform"/> entities.</param>
        /// <param name="priorityService">Service for interacting with the <see cref="DataLinkImplementationPriority"/> entities.</param>
        public DataLinkDomainModelBuilder(UnitOfWork unitOfWork, IDataLinkService dataLinkService, IPlatformService platformService, IPriorityService priorityService)
        {
            _dataLinkImplementationService = new DataLinkImplementationService(unitOfWork);
            _platformService = platformService
                ?? throw new ArgumentNullException(nameof(platformService), "Platform Service cannot be null.");
            _dataLinkService = dataLinkService
                ?? throw new ArgumentNullException(nameof(dataLinkService), "Data Link Service cannot be null.");
            _priorityService = priorityService
                ?? throw new ArgumentNullException(nameof(priorityService), "Priority service cannot be null.");
        }

        /// <summary>
        /// Sets the <see cref="UpdateDataLinkListItemViewModel"/> to get data from.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateDataLinkListItemViewModel"/> to get data from.</param>
        /// <returns>This builder.</returns>
        public DataLinkDomainModelBuilder SetViewModel(UpdateDataLinkListItemViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Sets the parameters needed by the <see cref="DataLinkImplementationDetail"/>.
        /// </summary>
        /// <returns>This builder.</returns>
        public DataLinkDomainModelBuilder GetDomainModelParameters()
        {
            _platform = _platformService.Get(_viewModel.PlatformId);
            _dataLink = _dataLinkService.Get((int)_viewModel.DataLinkId);
            _priority = _priorityService.Get(_viewModel.PriorityId);
            return this;
        }

        /// <summary>
        /// Sets the StartDate and EndDate properties of the <see cref="DataLinkImplementationDetail"/>.
        /// </summary>
        public void DefineImplementationDetails()
        {
            _domainModel.StartDate = new DateTime(_viewModel.StartYear, 1, 1);
            _domainModel.EndDate = new DateTime(_viewModel.EndYear, 1, 1);
        }

        /// <summary>
        /// Builds the <see cref="DataLinkImplementationDetail"/>.
        /// </summary>
        /// <returns>Populated <see cref="DataLinkImplementationDetail"/>.</returns>
        public DataLinkImplementationDetail BuildNew()
        {
            Validate();
            GetDomainModelParameters();
            _domainModel = new DataLinkImplementationDetail(_platform, _dataLink, _priority);
            DefineImplementationDetails();
            return _domainModel;
        }

        /// <summary>
        /// Builds the <see cref="DataLinkImplementationDetail"/>.
        /// </summary>
        /// <returns>Populated <see cref="DataLinkImplementationDetail"/>.</returns>
        public DataLinkImplementationDetail Build()
        {
            Validate();
            GetDomainModelParameters();
            _domainModel = new DataLinkImplementationDetail(_platform, _dataLink, _priority, _viewModel.Id);
            DefineImplementationDetails();
            return _domainModel;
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
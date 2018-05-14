using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.NTDLIP.Models.Builders
{
    /// <summary>
    /// Builds a <see cref="UpdatePlatformModalViewModel"/>.
    /// </summary>
    public class UpdatePlatformModalViewModelBuilder
    {
        /// <summary>
        /// Service for interacting with <see cref="Platform"/> entities.
        /// </summary>
        private readonly IPlatformService _platformService;

        /// <summary>
        /// Service for interacting with <see cref="Service"/> entities.
        /// </summary>
        private readonly IServiceService _serviceService;

        /// <summary>
        /// Service for interacting with <see cref="PlatformRole"/> entities.
        /// </summary>
        private readonly IPlatformRoleService _platformRoleService;

        /// <summary>
        /// The <see cref="Platform"/> that the <see cref="PlatformDetailsViewModel"/> will represent.
        /// </summary>
        private Platform _domainModel;

        /// <summary>
        /// The <see cref="PlatformDetailsViewModel"/> that will get converted to <see cref="Platform"/>.
        /// </summary>
        private PlatformDetailsViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatePlatformModalViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        /// <param name="platformService">Service for interacting with the <see cref="Platform"/> entities.</param>
        /// <param name="serviceService">Service for interacting with <see cref="Service"/> entities.</param>
        /// <param name="platformRoleService">Service for interacting with <see cref="PlatformRole"/> entities.</param>
        public UpdatePlatformModalViewModelBuilder(
            UnitOfWork unitOfWork,
            IPlatformService platformService,
            IServiceService serviceService,
            IPlatformRoleService platformRoleService)
        {
            _platformService = platformService ?? throw new ArgumentNullException(nameof(platformService));
            _serviceService = serviceService ?? throw new ArgumentNullException(nameof(serviceService));
            _platformRoleService = platformRoleService ?? throw new ArgumentNullException(nameof(serviceService));
        }

        /// <summary>
        /// Sets the <see cref="Platform"/> to build for.
        /// </summary>
        /// <param name="platform"><see cref="Platform"/> building for.</param>
        /// <returns>This builder.</returns>
        public UpdatePlatformModalViewModelBuilder SetPlatform(Platform platform)
        {
            _domainModel = platform;
            return this;
        }

        /// <summary>
        /// Takes in the <see cref="PlatformDetailsViewModel"/> to convert to <see cref="Platform"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="PlatformDetailsViewModel"/> to convert.</param>
        /// <returns>This builder.</returns>
        public UpdatePlatformModalViewModelBuilder SetViewModel(PlatformDetailsViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the <see cref="Platform"/> to post to the database.
        /// </summary>
        /// <returns>The <see cref="Platform"/> to post to the database.</returns>
        public Platform BuildDomainModel()
        {
            Validate();
            _domainModel = _platformService.Get(_viewModel.Id);
            _domainModel.Name = _viewModel.Name;
            if (_viewModel.RetirementYear != 0)
            {
                _domainModel.RetirementDate = new DateTime(_viewModel.RetirementYear, 1, 1);
            }

            if (_viewModel.SourceReleaseDate != 0)
            {
                _domainModel.SourceReleaseDate = new DateTime(_viewModel.SourceReleaseDate, 1, 1);
            }
            _domainModel.Service = _serviceService.Get(_viewModel.ServiceId);
            _domainModel.Role = _platformRoleService.Get(_viewModel.RoleId);
            _domainModel.Version = _viewModel.Version;
            _domainModel.Comment = _viewModel.Comment;

            if (_viewModel.StartYear != 0)
            {
                _domainModel.StartDate = new DateTime(_viewModel.StartYear, 1, 1);
            }

            if (_viewModel.EndYear != 0)
            {
                _domainModel.EndDate = new DateTime(_viewModel.EndYear, 1, 1);
            }

            return _domainModel;
        }

        /// <summary>
        /// Ensures that the <see cref="PlatformDetailsViewModel"/> is in a valid state.
        /// </summary>
        public void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException(
                    $"{nameof(SetViewModel)} not called or set to null.",
                    nameof(SetViewModel));
            }
        }

        /// <summary>
        /// Builds the <see cref="UpdatePlatformModalViewModel"/>.
        /// </summary>
        /// <returns><see cref="UpdatePlatformModalViewModel"/>.</returns>
        public UpdatePlatformModalViewModel Build()
        {
            var viewModelBuilding = new UpdatePlatformModalViewModel
            {
                Id = _domainModel.Id,
                Nation = _domainModel.Owner.Name,
                Name = _domainModel.Name,
                ServiceId = _domainModel.Service.Id,
                Version = _domainModel.Version,
                RoleId = _domainModel.Role?.Id,
                Comment = _domainModel.Comment,
                RetirementYear = _domainModel.RetirementDate?.Year,
                ReleaseDate = _domainModel.SourceReleaseDate.Year
            };

            // Populates the ComboBox for Service.
            viewModelBuilding.AvailableServices = new SelectList(
                _serviceService.GetAll().OrderBy(service => service.Name),
                nameof(Service.Id),
                nameof(Service.Name));

            // Populates the ComboBox for PlatformRole.
            viewModelBuilding.AvailableRoles = new SelectList(
                _platformRoleService.GetAll().OrderBy(platformRole => platformRole.Name),
                nameof(PlatformRole.Id),
                nameof(PlatformRole.Name));

            return viewModelBuilding;
        }
    }
}
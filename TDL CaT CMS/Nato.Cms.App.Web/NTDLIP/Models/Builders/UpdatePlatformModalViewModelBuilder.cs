using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.NTDLIP.Models.Builders
{
    /// <summary>
    /// Builds a <see cref="UpdatePlatformModalViewModel"/>.
    /// </summary>
    public class UpdatePlatformModalViewModelBuilder
    {
        /// <summary>
        /// Service for interacting with <see cref="Service"/> entities.
        /// </summary>
        private readonly IServiceService _serviceService;

        /// <summary>
        /// Service for interacting with <see cref="PlatformRole"/> entities.
        /// </summary>
        private readonly IPlatformRoleService _platformRoleService;

        /// <summary>
        /// The platform that the view model will represent.
        /// </summary>
        private Platform _platform;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatePlatformModalViewModelBuilder"/> class.
        /// </summary>
        /// <param name="serviceService">Service for interacting with <see cref="Service"/> entities.</param>
        /// <param name="platformRoleService">Service for interacting with <see cref="PlatformRole"/> entities.</param>
        public UpdatePlatformModalViewModelBuilder(IServiceService serviceService, IPlatformRoleService platformRoleService)
        {
            _serviceService = serviceService ?? throw new ArgumentNullException(nameof(serviceService));
            _platformRoleService = platformRoleService ?? throw new ArgumentNullException(nameof(serviceService));
        }

        /// <summary>
        /// Sets the <see cref="Platform"/> to build for.
        /// </summary>
        /// <param name="platform">Platform building for.</param>
        /// <returns>Updated builder.</returns>
        public UpdatePlatformModalViewModelBuilder SetPlatform(Platform platform)
        {
            _platform = platform;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Built view model.</returns>
        public UpdatePlatformModalViewModel Build()
        {
            var viewModelBuilding = new UpdatePlatformModalViewModel
            {
                Id = _platform.Id,
                Nation = _platform.Owner.Name,
                Name = _platform.Name,
                ServiceId = _platform.Service.Id,
                Version = _platform.Version,
                RoleId = _platform.Role?.Id,
                Comment = _platform.Comment,
                RetirementYear = _platform.RetirementDate?.Year,
                ReleaseDate = _platform.SourceReleaseDate.Year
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
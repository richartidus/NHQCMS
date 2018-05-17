using System;
using System.Collections.Generic;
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
    public class PlatformViewModelBuilder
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
        /// Initializes a new instance of the <see cref="PlatformViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        /// <param name="platformService">Service for interacting with the <see cref="Platform"/> entities.</param>
        /// <param name="serviceService">Service for interacting with <see cref="Service"/> entities.</param>
        /// <param name="platformRoleService">Service for interacting with <see cref="PlatformRole"/> entities.</param>
        public PlatformViewModelBuilder(
            UnitOfWork unitOfWork,
            IPlatformService platformService,
            IServiceService serviceService,
            IPlatformRoleService platformRoleService)
        {
            _platformService = platformService
                ?? throw new ArgumentNullException(nameof(platformService));
            _serviceService = serviceService
                ?? throw new ArgumentNullException(nameof(serviceService));
            _platformRoleService = platformRoleService
                ?? throw new ArgumentNullException(nameof(serviceService));
        }

        /// <summary>
        /// Sets the <see cref="Platform"/> to build the view model with.
        /// </summary>
        /// <param name="domainModel"><see cref="Platform"/> to build the view model with.</param>
        /// <returns>This builder.</returns>
        public PlatformViewModelBuilder SetDomainModel(Platform domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Builds the <see cref="UpdatePlatformModalViewModel"/>.
        /// </summary>
        /// <returns><see cref="UpdatePlatformModalViewModel"/>.</returns>
        public UpdatePlatformModalViewModel Build()
        {
            Validate();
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

            viewModelBuilding.AvailableServices = CreateServicesSelectList();

            viewModelBuilding.AvailableRoles = CreateRolesSelectList();

            return viewModelBuilding;
        }

        /// <summary>
        /// Ensures that the <see cref="Platform"/> is in a valid state.
        /// </summary>
        private void Validate()
        {
            if (_domainModel == null)
            {
                throw new BuilderException(
                    $"{nameof(SetDomainModel)} not called or set to null.",
                    nameof(SetDomainModel));
            }
        }

        /// <summary>
        /// Gets all available <see cref="Service"/>s to populate the <see cref="SelectList"/>.
        /// </summary>
        /// <returns>A <see cref="SelectList"/> populated with <see cref="Service"/>s.</returns>
        private SelectList CreateRolesSelectList()
        {
            return new SelectList(
                GetRoles(),
                nameof(PlatformRole.Id),
                nameof(PlatformRole.Name));
        }

        /// <summary>
        /// Gets an <see cref="IOrderedQueryable{PlatformRole}"/> to build a <see cref="SelectList"/> with.
        /// </summary>
        /// <returns>An <see cref="IOrderedQueryable{PlatformRole}"/>.</returns>
        private IOrderedQueryable<PlatformRole> GetRoles()
        {
            return _platformRoleService.GetAll().OrderBy(platformRole => platformRole.Name);
        }

        /// <summary>
        /// Gets all available <see cref="PlatformRole"/>s to populate the <see cref="SelectList"/>.
        /// </summary>
        /// <returns>A <see cref="SelectList"/> populated with <see cref="PlatformRole"/>s.</returns>
        private SelectList CreateServicesSelectList()
        {
            return new SelectList(
                GetServices(),
                nameof(PlatformRole.Id),
                nameof(PlatformRole.Name));
        }

        /// <summary>
        /// Gets an <see cref="IOrderedQueryable{Service}"/> to build a <see cref="SelectList"/> with.
        /// </summary>
        /// <returns>An <see cref="IOrderedQueryable{Service}"/>.</returns>
        private IOrderedQueryable<Service> GetServices()
        {
            return _serviceService.GetAll().OrderBy(service => service.Name);
        }
    }
}
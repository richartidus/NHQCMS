using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.NTDLIP.Models.Builders
{
    /// <summary>
    /// Builds a <see cref="Platform"/>.
    /// </summary>
    public class PlatformDomainModelBuilder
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
        /// The <see cref="PlatformDetailsViewModel"/> that will get converted to <see cref="Platform"/>.
        /// </summary>
        private PlatformDetailsViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="PlatformDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        /// <param name="platformService">Service for interacting with the <see cref="Platform"/> entities.</param>
        /// <param name="serviceService">Service for interacting with <see cref="Service"/> entities.</param>
        /// <param name="platformRoleService">Service for interacting with <see cref="PlatformRole"/> entities.</param>
        public PlatformDomainModelBuilder(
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
                ?? throw new ArgumentNullException(nameof(platformRoleService));
        }

        /// <summary>
        /// Sets the view model to build a domain model with.
        /// </summary>
        /// <param name="viewModel">The view model to build with.</param>
        /// <returns>This builder.</returns>
        public PlatformDomainModelBuilder SetViewModel(PlatformDetailsViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the <see cref="Platform"/> to post to the database.
        /// </summary>
        /// <returns>The <see cref="Platform"/> to post to the database.</returns>
        public Platform Build()
        {
            Validate();
            var domainModel = _platformService.Get(_viewModel.Id);

            if (_viewModel.RetirementYear != 0)
            {
                domainModel.RetirementDate = new DateTime(_viewModel.RetirementYear, 1, 1);
            }

            if (_viewModel.SourceReleaseDate != 0)
            {
                domainModel.SourceReleaseDate = new DateTime(_viewModel.SourceReleaseDate, 1, 1);
            }

            if (_viewModel.StartYear != 0)
            {
                domainModel.StartDate = new DateTime(_viewModel.StartYear, 1, 1);
            }

            if (_viewModel.EndYear != 0)
            {
                domainModel.EndDate = new DateTime(_viewModel.EndYear, 1, 1);
            }

            domainModel.Name = _viewModel.Name;
            domainModel.Service = _serviceService.Get(_viewModel.ServiceId);
            domainModel.Role = _platformRoleService.Get(_viewModel.RoleId);
            domainModel.Version = _viewModel.Version;
            domainModel.Comment = _viewModel.Comment;

            return domainModel;
        }

        /// <summary>
        /// Ensures that the <see cref="PlatformDetailsViewModel"/> is in a valid state.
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
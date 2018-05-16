using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.NTDLIP.Models.Builders
{
    /// <summary>
    /// Builds a <see cref="DataLinkImplementationListItemViewModel"/>.
    /// </summary>
    public class DataLinkImplementationViewModelBuilder
    {
        /// <summary>
        /// Service for interacting with <see cref="DataLink"/> entities.
        /// </summary>
        private readonly IDataLinkService _dataLinkService;

        /// <summary>
        /// Service for interacting with <see cref="DataLinkImplementationPriority"/>.
        /// </summary>
        private readonly IPriorityService _priorityService;

        /// <summary>
        /// The <see cref="DataLinkImplementationDetail"/> to construct a new view model from.
        /// </summary>
        private DataLinkImplementationDetail _dataLinkImplementation;

        /// <summary>
        /// The <see cref="Platform"/> to construct a new view model from.
        /// </summary>
        private Platform _platform;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataLinkImplementationViewModelBuilder"/> class.
        /// </summary>
        /// <param name="datalinkService">Service for interacting with <see cref="DataLink"/> entities.</param>
        /// <param name="priorityService">Service for interacting with <see cref="DataLinkImplementationPriority"/> entitites.</param>
        public DataLinkImplementationViewModelBuilder(IDataLinkService datalinkService, IPriorityService priorityService)
        {
            _dataLinkService = datalinkService
                ?? throw new ArgumentNullException(nameof(datalinkService));
            _priorityService = priorityService
                ?? throw new ArgumentNullException(nameof(priorityService));
        }

        /// <summary>
        /// Sets the <see cref="Platform"/>.
        /// </summary>
        /// <param name="platform">The <see cref="Platform"/> to set.</param>
        /// <returns>This builder.</returns>
        public DataLinkImplementationViewModelBuilder SetPlatform(Platform platform)
        {
            _platform = platform;
            return this;
        }

        /// <summary>
        /// Builds <see cref="DataLinkImplementationListItemViewModel"/>.
        /// </summary>
        /// <returns><see cref="DataLinkImplementationListItemViewModel"/>.</returns>
        public DataLinkImplementationListItemViewModel Build()
        {
            Validate();
            var viewModelBuilding = new DataLinkImplementationListItemViewModel();
            viewModelBuilding.DataLinks = GetDataLinksSelectList();
            viewModelBuilding.Priorities = GetPrioritiesSelectList();
            viewModelBuilding.PlatformId = _platform.Id;

            if (_dataLinkImplementation != null)
            {
                viewModelBuilding.Id = _dataLinkImplementation.Id;
                viewModelBuilding.Name = _dataLinkImplementation.DataLink.Name;
                viewModelBuilding.Priority = _dataLinkImplementation.DataLinkImplementationPriority.Name;
                viewModelBuilding.StartYear = _dataLinkImplementation.StartDate.Year;
                viewModelBuilding.EndYear = _dataLinkImplementation.EndDate.Year;
                viewModelBuilding.PriorityId = _dataLinkImplementation.PriorityId;
                viewModelBuilding.DataLinkId = _dataLinkImplementation.DataLink.Id;
                _dataLinkImplementation = null;
            }

            return viewModelBuilding;
        }

        /// <summary>
        /// Sets the <see cref="DataLinkImplementationDetail"/> to build a <see cref="DataLinkImplementationListItemViewModel"/> with.
        /// </summary>
        /// <param name="model"><see cref="DataLinkImplementationDetail"/> to build with.</param>
        /// <returns>This builder.</returns>
        public DataLinkImplementationViewModelBuilder SetDataLinkImplementation(DataLinkImplementationDetail model)
        {
            _dataLinkImplementation = model;
            return this;
        }

        /// <summary>
        /// Retrieves a <see cref="SelectList"/> showing the <see cref="DataLink"/>s available.
        /// </summary>
        /// <returns>A <see cref="SelectList"/> showing the available <see cref="DataLink"/>s.</returns>
        private SelectList GetDataLinksSelectList()
        {
            var dataLinks = _dataLinkService.GetAll()
                .Select(dataLink => new { Id = dataLink.Id, Name = dataLink.Name })
                .OrderBy(dataLink => dataLink.Name);

            return new SelectList(dataLinks, "Id", "Name");
        }

        /// <summary>
        /// Retrieves a <see cref="SelectList"/> showing the <see cref="DataLinkImplementationPriority"/>s available.
        /// </summary>
        /// <returns>A <see cref="SelectList"/> showing the available <see cref="DataLinkImplementationPriority"/>s.</returns>
        private SelectList GetPrioritiesSelectList()
        {
            var priorities = _priorityService.GetAll()
                .Select(priority => new { Id = priority.Id, Name = priority.Name });

            return new SelectList(priorities, "Id", "Name");
        }

        private void Validate()
        {
            if (_platform == null)
            {
                throw new BuilderException(
                    $"{nameof(SetPlatform)} not called or set to null",
                    nameof(SetPlatform));
            }
        }
    }
}
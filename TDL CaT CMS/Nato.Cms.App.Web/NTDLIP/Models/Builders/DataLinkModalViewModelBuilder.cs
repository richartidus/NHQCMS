using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.NTDLIP.Models.Builders
{
    /// <summary>
    /// Builds a <see cref="UpdateDataLinkListItemViewModel"/>.
    /// </summary>
    public class DataLinkModalViewModelBuilder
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
        /// Initializes a new instance of the <see cref="DataLinkModalViewModelBuilder"/> class.
        /// </summary>
        /// <param name="datalinkService">Service for interacting with <see cref="DataLink"/> entities.</param>
        /// <param name="priorityService">Service for interacting with <see cref="DataLinkImplementationPriority"/> entitites.</param>
        public DataLinkModalViewModelBuilder(IDataLinkService datalinkService, IPriorityService priorityService)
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
        public DataLinkModalViewModelBuilder SetPlatform(Platform platform)
        {
            _platform = platform;
            return this;
        }

        /// <summary>
        /// Builds a <see cref="UpdateDataLinkListItemViewModel"/>.
        /// </summary>
        /// <returns><see cref="UpdateDataLinkListItemViewModel"/>.</returns>
        public UpdateDataLinkListItemViewModel Build()
        {
            var viewModelBuilding = new UpdateDataLinkListItemViewModel
            {
                DataLinks = GetDataLinksSelectList(),
                Priorities = GetPrioritiesSelectList()
            };

            return viewModelBuilding;
        }

        /// <summary>
        /// Builds <see cref="UpdateDataLinkListItemViewModel"/>.
        /// </summary>
        /// <param name="model">The <see cref="DataLinkImplementationDetail"/> to construct a view model with.</param>
        /// <returns><see cref="UpdateDataLinkListItemViewModel"/>.</returns>
        public UpdateDataLinkListItemViewModel Build(DataLinkImplementationDetail model)
        {
            SetDataLinkImplementation(model);
            var viewModelBuilding = new UpdateDataLinkListItemViewModel
            {
                Id = _dataLinkImplementation.Id,
                Name = _dataLinkImplementation.DataLink.Name,
                Priority = _dataLinkImplementation.DataLinkImplementationPriority.Name,
                StartYear = _dataLinkImplementation.StartDate.Year,
                EndYear = _dataLinkImplementation.EndDate.Year,
                PriorityId = _dataLinkImplementation.PriorityId,
                DataLinks = GetDataLinksSelectList(),
                Priorities = GetPrioritiesSelectList(),
                DataLinkId = _dataLinkImplementation.DataLink.Id,
                PlatformId = _platform.Id
            };

            return viewModelBuilding;
        }

        /// <summary>
        /// Sets the <see cref="DataLinkImplementationDetail"/> to build a <see cref="UpdateDataLinkListItemViewModel"/> with.
        /// </summary>
        /// <param name="model"><see cref="DataLinkImplementationDetail"/> to build with.</param>
        /// <returns>This builder.</returns>
        private DataLinkModalViewModelBuilder SetDataLinkImplementation(DataLinkImplementationDetail model)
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
    }
}
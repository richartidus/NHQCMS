using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Builders
{
    /// <summary>
    /// Builder for the <see cref="MilitaryServiceViewModel"/>.
    /// </summary>
    public class MilitaryServiceViewModelBuilder
    {
        /// <summary>
        /// The military service that the <see cref="_viewModel"/> will be constructed of.
        /// </summary>
        private MilitaryService _militaryService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryServiceViewModelBuilder"/> class.
        /// </summary>
        private MilitaryServiceViewModelBuilder()
        {
        }

        /// <summary>
        /// Create and return a new builder.
        /// </summary>
        /// <returns>A new <see cref="MilitaryServiceViewModel"/> builder.</returns>
        public static MilitaryServiceViewModelBuilder NewBuilder()
        {
            return new MilitaryServiceViewModelBuilder();
        }

        /// <summary>
        /// Create a new builder and return it to the caller.
        /// </summary>
        /// <param name="militaryService">Military service to construct view model for.</param>
        /// <returns>Builder with the provided service stored as a value to construct a view model for.</returns>
        public MilitaryServiceViewModelBuilder CreateViewModel(MilitaryService militaryService)
        {
            _militaryService = militaryService;
            return this;
        }

        /// <summary>
        /// Construct a new <see cref="MilitaryServiceViewModel"/> from the values provided.
        /// </summary>
        /// <returns>View model constructed from the values provided.</returns>
        public MilitaryServiceViewModel Build()
        {
            return new MilitaryServiceViewModel()
            {
                Id = _militaryService.Id,
                Abbreviation = _militaryService.Abbreviation,
                Name = _militaryService.Name,
                Archived = _militaryService.Archived
            };
        }
    }
}
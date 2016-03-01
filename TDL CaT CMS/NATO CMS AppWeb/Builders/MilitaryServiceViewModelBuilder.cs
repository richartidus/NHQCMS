using Nato.Cms.App.Web.Builders.Exceptions;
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
        /// The domain model to construct the view model with.
        /// </summary>
        private MilitaryService _militaryService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryServiceViewModelBuilder"/> class.
        /// </summary>
        public MilitaryServiceViewModelBuilder()
        {
        }

        /// <summary>
        /// Set the <see cref="MilitaryService"/> model.
        /// </summary>
        /// <param name="model">The model to set.</param>
        /// <returns>This object.</returns>
        public MilitaryServiceViewModelBuilder SetDomainModel(MilitaryService model)
        {
            _militaryService = model;

            return this;
        }

        /// <summary>
        /// Construct a new <see cref="MilitaryServiceViewModel"/> from the values provided.
        /// </summary>
        /// <returns>View model constructed from the values provided.</returns>
        public MilitaryServiceViewModel Build()
        {
            Validate();
            return new MilitaryServiceViewModel()
            {
                Id = _militaryService.Id,
                Abbreviation = _militaryService.Abbreviation,
                Name = _militaryService.Name,
                Archived = _militaryService.Archived
            };
        }

        /// <summary>
        /// Validate the setup before building.
        /// </summary>
        private void Validate()
        {
            if (_militaryService == null)
            {
                throw new BuilderException("The Military Service was null", nameof(_militaryService));
            }
        }
    }
}
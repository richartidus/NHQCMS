using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Converters
{
    /// <summary>
    /// Responsible for converting configuration edition from domain to view model
    /// </summary>
    public class ConfigurationItemEditionModelConverter
    {

        /// <summary>
        /// Converts from domain model to view model
        /// </summary>
        /// <param name="edition">Domain model to convert</param>
        /// <returns>Converted view model</returns>
        public ConfigurationItemEditionViewModel ConvertToViewModel(ConfigurationItemEdition edition)
        {
            var viewModel = new ConfigurationItemEditionViewModel()
            {
                Id = edition.Id,
                Name = edition.Name,
                ConfigurationItemId = edition.ConfigurationItem.Id
            };
            return viewModel;
        }

    }
}
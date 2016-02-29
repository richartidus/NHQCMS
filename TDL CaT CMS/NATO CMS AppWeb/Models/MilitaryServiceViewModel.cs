using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// A view model for a <see cref="MilitaryService"/> entity.
    /// </summary>
    public class MilitaryServiceViewModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for the view model.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the service.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation of the service.
        /// </summary>
        public string Abbreviation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the view model is archived.
        /// </summary>
        public bool Archived { get; set; }
    }
}
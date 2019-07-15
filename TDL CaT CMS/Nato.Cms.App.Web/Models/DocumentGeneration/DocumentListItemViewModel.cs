using Nato.Cms.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.DocumentGeneration
{
    /// <summary>
    /// View model for a list item of a NATO Document type.
    /// </summary>
    public class DocumentListItemViewModel
    {
        /// <summary>
        /// Gets or sets the identifier of the <see cref="DocumentType"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Name of the <see cref="DocumentType"/>.
        /// </summary>
        public string Name { get; set; }
    }
}
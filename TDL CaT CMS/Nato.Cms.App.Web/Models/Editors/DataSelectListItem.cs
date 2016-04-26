using System.Collections.Generic;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.Editors
{
    /// <summary>
    /// <see cref="SelectListItem"/> which can also store HTML data attributes.
    /// </summary>
    public class DataSelectListItem : SelectListItem
    {
        /// <summary>
        /// Gets or sets the dictionary of items to add as data attributes.
        /// </summary>
        public IDictionary<string, string> DataAttributes { get; set; }
    }
}
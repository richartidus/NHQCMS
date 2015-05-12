using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// The document that the change proposal has been raised against.
    /// </summary>
    public class MovementRecordStandardDocumentViewModel
    {
        /// <summary>
        /// The order that the single link change proposals should be in.
        /// </summary>
        public int CiOrder { get; set; }

        /// <summary>
        /// The name of the standard that the change proposal is raised against.
        /// </summary>
        public string Name { get; set; }
    }
}
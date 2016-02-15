using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for use with the stop collaoration views
    /// </summary>
    public class StopCollaborationViewModel
    {
        /// <summary>
        /// Id of the document to stop collaboration on
        /// </summary>
        public int DocumentId { get; set; }
    }
}
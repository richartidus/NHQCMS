using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model data for start collaboration modal
    /// </summary>
    public class StartCollaborationViewModel
    {

        /// <summary>
        /// The date the collaboration will be set to end
        /// </summary>
        [Required]
        public DateTime EndDate { get; set; }

        /// <summary>
        /// The id of the document the collaboration phase is for
        /// </summary>
        [Required]
        public int DocumentId { get; set; }
    
    }
}
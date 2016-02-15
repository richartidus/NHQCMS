using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// View model for the search bar
    /// </summary>
    public class SearchBarViewModel
    {

        /// <summary>
        /// Nations for drop down list
        /// </summary>
        public SelectList Nations { get; set; }
        
        /// <summary>
        /// Datalinks for drop down list
        /// </summary>
        public SelectList DataLinks { get; set; }

        /// <summary>
        /// Id of the selected nation
        /// </summary>
        public int? NationId { get; set; }
        
        /// <summary>
        /// Id of the data link to use
        /// </summary>
        public int? DataLinkId { get; set; }
        
        /// <summary>
        /// Match only platforms with a source release greater than this date
        /// </summary>
        public DateTime? SourceReleaseFrom { get; set; }
        
        /// <summary>
        /// Match only platforms with a source release lower than this date
        /// </summary>
        public DateTime? SourceReleaseTo { get; set; }
        
        /// <summary>
        /// Free text search value
        /// </summary>
        public string SearchText { get; set; }

        /// <summary>
        /// Match only data links with a service date from the year specified
        /// </summary>
        public int? DataLinkServiceFrom { get; set; }
        
        /// <summary>
        /// Match only data links with a service date less than the year specified
        /// </summary>
        public int? DataLinkServiceTo { get; set; }

        /// <summary>
        /// Type of form submit
        /// </summary>
        public string Submit { get; set; }
    }
}
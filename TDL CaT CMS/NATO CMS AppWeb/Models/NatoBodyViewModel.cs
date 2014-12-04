using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the NATO body views.
    /// </summary>
    public class NatoBodyViewModel
    {
        /// <summary>
        /// Database Id of the Nato Body
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the Nato Body
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Abbreviation of the NATO body
        /// </summary>
        public string Abbreviation { get; set; }
        
    }
    
}
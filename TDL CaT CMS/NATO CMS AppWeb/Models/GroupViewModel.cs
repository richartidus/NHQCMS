using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Basic view model for the Group 
    /// </summary>
    public class GroupViewModel
    {
        /// <summary>
        /// Database Id for the Group
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the group
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Parent of the group
        /// </summary>
        [DisplayName("Parent")]
        public int? ParentId { get; set; }

        /// <summary>
        /// Contains the data for the parent
        /// </summary>
        [DisplayName("Parent")]
        public string ParentName { get; set; }
        
        /// <summary>
        /// The algorithm type to use when determining document number
        /// </summary>
        [DisplayName("Document Algorithm")]
        [Required]
        public DocumentNumberGenerationType NumberGenerationAlgorithm { get; set; }

        /// <summary>
        /// The identifier used for the group used within the document number
        /// </summary>
        [DisplayName("Document Prefix")]
        public string DocumentPrefix { get; set; }
    }
}
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model to be used when generating a new AC322 document
    /// </summary>
    public class NewAc322DocumentViewModel : NewAc322DocumentBaseViewModel
    {
        /// <summary>
        /// Year of the document
        /// </summary>
        [Required]
        public int Year { get; set; }

        /// <summary>
        /// Id of the Community that owns this document
        /// </summary>
        [Required]
        [DisplayName("Caveat")]
        public int? CommunityId { get; set; }

        /// <summary>
        /// Valid years the user can select from
        /// </summary>
        public SelectList ValidYears { get; set; }

        /// <summary>
        /// Id of Substructure element (e.g. C3 Board or Capability Panel) the document is being submitted to
        /// </summary>
        [Required]
        [DisplayName("Panel")]
        public int? TargetSubstructureId { get; set; }

        /// <summary>
        /// Substructure element (e.g. C3 Board or Capability Panel) the document is being submitted to
        /// </summary>
        public SelectList TargetSubstructures { get; set; }

        /// <summary>
        /// The Source group of the document
        /// </summary>
        [Required]
        public int SourceSubstructureId { get; set; }

        public NewAc322DocumentViewModel()
        {
        }

    }
}
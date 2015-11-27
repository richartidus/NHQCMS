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
    public class NewAc322DocumentViewModel : NewImsDocumentViewModel
    {

        /// <summary>
        /// Substructure element (e.g. C3 Board or Capability Panel) the document is being submitted to
        /// </summary>
        public SelectList TargetSubstructures { get; set; }

        /// <summary>
        /// The Source group of the document
        /// </summary>
        [Required]
        public int SourceSubstructureId { get; set; }

        /// <summary>
        /// Subtype of the document
        /// </summary>
        [Required]
        [DisplayName("Document Type")]
        public Ac322DocumentSubType? SubType { get; set; }

        /// <summary>
        /// Id of the Community that owns this document
        /// </summary>
        [Required]
        [DisplayName("Caveat")]
        public int? CommunityId { get; set; }

        /// <summary>
        /// List of communities
        /// </summary>
        public SelectList Communities { get; set; }

        /// <summary>
        /// Id of Substructure element (e.g. C3 Board or Capability Panel) the document is being submitted to
        /// </summary>
        [Required]
        [DisplayName("Panel")]
        public int? TargetSubstructureId { get; set; }

        /// <summary>
        /// The database ID of the IMS header logo to use on the document.
        /// </summary>
        [Required]
        [DisplayName("Header Logo")]
        public int ImsHeaderLogoId { get; set; }

        /// <summary>
        /// Select list of IMS header logos. Used during AC/322 generation.
        /// </summary>
        public SelectList ImsHeaderLogos { get; set; }

    }
}
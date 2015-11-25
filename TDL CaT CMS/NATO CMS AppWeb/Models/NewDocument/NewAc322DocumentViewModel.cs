using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model to be used when generating a new AC322 document
    /// </summary>
    public class NewAc322DocumentViewModel : NewAc322DocumentBaseViewModel
    {
        ///<summary>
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
        /// Id of the substructure document is being submitted to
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


    }
}
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    public class NewNhqc3sDocumentViewModel : NewImsDocumentViewModel
    {
        /// <summary>
        /// Id of the Branch selected by the user
        /// </summary>
        [Required]
        [DisplayName("NHQC3S Branch")]
        public int? BranchId { get; set; }

        /// <summary>
        /// List of available branches
        /// </summary>
        public SelectList Branches { get; set; }
    }
}

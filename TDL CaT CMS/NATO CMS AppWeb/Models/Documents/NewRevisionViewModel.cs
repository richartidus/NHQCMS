using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.Documents
{
    public class NewRevisionViewModel
    {
        [Required]
        public int DocumentId { get; set; }
        
        [DisplayName("Document Number")]
        public string DocumentNumber { get; set; }

        [DisplayName("Classification")]
        [Required]
        public int ClassificationId { get; set; }

        [DisplayName("Releasability")]
        public int? ReleasabilityId { get; set; }

        public SelectList Classifications { get; set; }
        public SelectList Releasabilities { get; set; }
    }
}
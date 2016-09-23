using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    public class EditVotingRevisionViewModel
    {
        [Required]
        [DisplayName("Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTimeOffset End { get; set; }

        [Required]
        public int RevisionId { get; set; }

        public int GroupId { get; set; }

        public string DocumentName { get; set; }
    }
}

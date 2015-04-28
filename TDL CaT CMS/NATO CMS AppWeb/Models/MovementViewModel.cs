using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    public class MovementViewModel
    {
        public int Id { get; set; }
        public string Section { get; set; }
        [DisplayFormat(DataFormatString = "{0:D2}")]
        public int Meeting { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime Date { get; set; }

        [DisplayName("Change Proposal")]
        public string ChangeProposalNumber { get; set; }

        public int ChangeProposalId { get; set; }
    
    
    }
}
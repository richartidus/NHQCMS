using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Contains display data on a paper that matched the search criteria 
    /// </summary>
    public class PaperSearchHitViewModel
    {
        public int Id { get; set; }
        public string DocumentNumber { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime DateSubmitted { get; set; }
        public int MeetingSubmittedId { get; set; }
        public string MeetingSubmitted { get; set; }
        public string SubmittingNation { get; set; }
        public string DocumentType { get; set; }
        public string Classification { get; set; }
    
    }
}
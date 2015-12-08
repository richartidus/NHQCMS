using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class DataLinkImplementationViewModel
    {
       public int Id { get; set; }
       public Guid Reference { get; set; }
       [Required]
       [DisplayName("Start Year")]
       [Range(1900, 9999, ErrorMessage = "Start Year must be between 1900 and 9999")]
       public int StartDate { get; set; }

       [Required]
       [DisplayName("End Year")]
       [Range(1900, 9999, ErrorMessage = "End Year must be between 1900 and 9999")]
       public int EndDate { get; set; }
       public int PlatformID { get; set; }
       public int PriorityID { get; set; }
       public int DataLinkID { get; set; }
       public string Priority { get; set; }
       public SelectList Priorities { get; set; }
    }
}
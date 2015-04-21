using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class DataLinkImplementationViewModel
    {
       public int Id { get; set; }
       public int StartDate { get; set; }
       public int EndDate { get; set; }
       public int PlatformID { get; set; }
       public int PriorityID { get; set; }
       public int DataLinkID { get; set; }
       public string Priority { get; set; }
       public SelectList Priorities { get; set; }
    }
}
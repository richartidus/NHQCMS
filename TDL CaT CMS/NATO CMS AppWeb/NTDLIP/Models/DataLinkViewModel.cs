using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class DataLinkViewModel
    {
        public int PlatformID { get; set; }
        public int DataLinkID { get; set; }
        [DisplayName("Data Link Name")]
        public string DataLinkName { get; set; }
        public string Priority { get; set; }
        [DisplayName("Start Year")]
        public int StartYear { get; set; }
        [DisplayName("End Year")]
        public int EndYear { get; set; }

     
        public string DataLinkCategory { get; set; }
        public SelectList DataLinkCategories { get; set; }

    }
}
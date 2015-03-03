using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class DataLinkViewModel
    {
        public int DataLinkID { get; set; }
        public string DataLinkName { get; set; }
        public string Priority { get; set; }
        public int StartYear { get; set; }
        public int EndYear { get; set; }
    }
}
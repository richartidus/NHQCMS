using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class DataLinkViewModel
    {
        public int DataLinkID { get; set; }
        public string DataLinkName { get; set; }
        public string Priority { get; set; }
        [DisplayName("Start Year")]
        public int StartYear { get; set; }
        [DisplayName("End Year")]
        public int EndYear { get; set; }
    }
}
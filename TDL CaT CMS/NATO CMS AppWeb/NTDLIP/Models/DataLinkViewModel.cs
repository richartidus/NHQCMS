using Nato.Cms.Models.Domain.NTDLIP;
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
       
        public int DataLinkID { get; set; }
        [DisplayName("Name")]
        public string DataLinkName { get; set; }

        public SelectList DataLinks { get; set; }
        public DataLinkImplementationViewModel ImplementationDetail { get; set; }


   

    }
}
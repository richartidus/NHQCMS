using Nato.Cms.Models.Domain.NTDLIP;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class DataLinkViewModel
    {
        public int PlatformId { get; set; }
        public int DataLinkID { get; set; }
        [DisplayName("Name")]
        [Required()]
        public string DataLinkName { get; set; }
         [DisplayName("Category Name")]
        public string CategoryName { get; set; }
        public int CategoryID { get; set; }
        public SelectList Categories { get; set; }
        public SelectList DataLinks { get; set; }
        public DataLinkImplementationViewModel ImplementationDetail { get; set; }

        public DataLinkViewModel()
        {
            DataLinkName = "New Data Link";

        }

   

    }
}
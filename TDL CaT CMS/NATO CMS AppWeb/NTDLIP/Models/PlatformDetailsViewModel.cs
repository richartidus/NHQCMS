using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.NTDLIP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class PlatformDetailsViewModel
    {
        
        public string Name { get; set; }
        public string Nation { get; set; }

        public string RoleName { get; set; }
        public string Version { get; set; }
        public string Comment { get; set; }
        public string Service { get; set; }
        public int ServiceID { get; set; }
        

    }
}
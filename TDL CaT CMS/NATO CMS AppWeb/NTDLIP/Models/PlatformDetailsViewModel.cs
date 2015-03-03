using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.NTDLIP;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class PlatformDetailsViewModel
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Nation { get; set; }
          [DisplayName("Retirement Year")]
        public string RoleName { get; set; }
        public string Comment { get; set; }
        public string Service { get; set; }

        [DisplayName("Data Links")]
        public IEnumerable<DataLinkViewModel> DataLinks { get; set; }

        public string Version { get; set; }

        [DisplayName("Retirement Year")]
        public string RetirementYear {get; set;}

    [DisplayName("Source Release Date")]
        public string SourceReleaseDate { get; set; }

    }
}
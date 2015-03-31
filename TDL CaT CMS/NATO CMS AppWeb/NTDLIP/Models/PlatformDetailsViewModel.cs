using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.NTDLIP;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class PlatformDetailsViewModel
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int NationID { get; set; }
        public string Nation { get; set; }

         [DisplayName("Role Name")]
        public int RoleID { get; set; }

          [DisplayName("Role Name")]
        public string RoleName { get; set; }

        public SelectList Roles { get; set; }

        public string Comment { get; set; }

         [DisplayName("Service")]
        public int ServiceID { get; set; }


        public string Service { get; set; }
        public SelectList Services { get; set; }

        [DisplayName("Data Links")]
        public IEnumerable<DataLinkViewModel> DataLinks { get; set; }

        public string Version { get; set; }

        [DisplayName("Retirement Year")]
        public string RetirementYear {get; set;}

    [DisplayName("Source Release Date")]
        public string SourceReleaseDate { get; set; }

      
    }
}
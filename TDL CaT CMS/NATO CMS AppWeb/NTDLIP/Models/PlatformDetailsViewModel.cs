using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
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
    public class PlatformDetailsViewModel
    {
        public int ID { get; set; }
        [Required(ErrorMessage = "Name of the platform is required")]
        public string Name { get; set; }
        public int NationID { get; set; }
        public string Nation { get; set; }

         [DisplayName("Role Name")]
         [Required]
        public int RoleID { get; set; }

          [DisplayName("Role Name")]
        public string RoleName { get; set; }

        public SelectList Roles { get; set; }

        public string Comment { get; set; }

        [Required]
         [DisplayName("Service")]
        public int ServiceID { get; set; }


        public string Service { get; set; }
        public SelectList Services { get; set; }

        [DisplayName("Data Links")]
        public IEnumerable<DataLinkViewModel> DataLinks { get; set; }

        public string Version { get; set; }

        [Range(1949, 9999, ErrorMessage = "Retirement Year must be between 1949 and 9999")]
        [DisplayName("Retirement Year")]
        public int RetirementYear {get; set;}

        [Range(1949, 9999, ErrorMessage="Source Release must be between 1949 and 9999")]
    [DisplayName("Source Release Date")]
        public int SourceReleaseDate { get; set; }

        /// <summary>
        /// Used for displaying message to user
        /// </summary>
        public string FeedbackMessage { get; set; }


      
    }
}
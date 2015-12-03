using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Models;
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

        public ProcessViewModelMessage Message { get; set; }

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

        /// <summary>
        /// List of available data links for the user to add to the platform
        /// </summary>
         [DisplayName("Data Link")]
        public SelectList AvailableDataLinks { get; set; }

        /// <summary>
        /// Id of the avaiable data link id
        /// </summary>
        [DisplayName("Data Link")]
        public int AvailableDataLinkID { get; set; }


        /// <summary>
        /// The submitted priority of the a data link
        /// </summary>
        public int PriorityId { get; set; }

        /// <summary>
        /// A select list of priorities
        /// </summary>
        [DisplayName("Priority")]
        public SelectList Priorities { get; set; }

        /// <summary>
        /// The start year for a data link implementation
        /// </summary>
        [DisplayName("Start Year")]
        [Range(1900, 9999, ErrorMessage = "Start Year must be between 1900 and 9999")]
        public int StartYear { get; set; }

        /// <summary>
        /// The end year for a data link implementation
        /// </summary>
        [DisplayName("End Year")]
        [Range(1900, 9999, ErrorMessage = "End Year must be between 1900 and 9999")]
        public int EndYear { get; set; }


        public string Comment { get; set; }

        [Required]
         [DisplayName("Service")]
        public int ServiceID { get; set; }


        public string Service { get; set; }
        public SelectList Services { get; set; }

        [DisplayName("Data Links")]
        public List<DataLinkViewModel> DataLinks { get; set; }

        public string Version { get; set; }

        [Range(1900, 9999, ErrorMessage = "Retirement Year must be between 1900 and 9999")]
        [DisplayName("Retirement Year")]
        public int RetirementYear {get; set;}

        [Range(1900, 9999, ErrorMessage="Source Release must be between 1900 and 9999")]
    [DisplayName("Source Release Date")]
        public int SourceReleaseDate { get; set; }

        /// <summary>
        /// Used for displaying message to user
        /// </summary>
        public string FeedbackMessage { get; set; }


      
    }
}
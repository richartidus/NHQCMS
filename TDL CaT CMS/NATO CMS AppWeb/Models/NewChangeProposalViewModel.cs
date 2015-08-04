using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used on the NewWorkingPaper view.
    /// </summary>
    public class NewChangeProposalViewModel : NewWorkingInformationPaperViewModel
    {
        /// <summary>
        /// Whether the proposal is a single or multi-link.
        /// </summary>
        [Required]
        public ChangeProposalType? Type { get; set; }

        /// <summary>
        /// Whether the change proposal is creating a new multi link or using an existing one.
        /// </summary>
        [DisplayName("New / Existing Multi Document")]
        public ChangeProposalExistingMultiLink? ExistingMultiLink { get; set; }

        /// <summary>
        /// The database ID of the existing multi link (not the ML number).
        /// </summary>
        [DisplayName("Existing Multi Document Number")]
        public int? ExistingMultilinkId { get; set; }

        /// <summary>
        /// Database ID of the configuration item the document is for.
        /// </summary>
        [DisplayName("Configuration Item")]
        public int ConfigurationItemId { get; set; }

        [DisplayName("Target Configuration Item Edition")]
        public int? ConfigurationItemEditionId { get; set; }

        
        [DisplayName("NED")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? Ned { get; set; }

        [DisplayName("CIR")]
        public bool Cir { get; set; }

        public string GroupAbbreviation { get; set; }

        public string OwnerAbbreviation { get; set; }

        public int CurrentMeeting { get; set; }

        public SelectList ConfigurationItems { get; set; }
        public SelectList ExistingMultiLinkNumbers { get; set; }
    }
}
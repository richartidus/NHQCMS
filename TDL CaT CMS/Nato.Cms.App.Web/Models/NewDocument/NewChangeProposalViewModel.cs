using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model used on the NewWorkingPaper view.
    /// </summary>
    public class NewChangeProposalViewModel : NewCapabilityTeamDocumentViewModel
    {
        /// <summary>
        /// Whether the proposal is Single or Multi Document.
        /// </summary>
        [Required]
        public ChangeProposalType? Type { get; set; }

        /// <summary>
        /// Whether the change proposal is creating a new Multi Document or using an existing one.
        /// </summary>
        [DisplayName("New / Existing Multi Document")]
        public ChangeProposalExistingMultiLink? ExistingMultiLink { get; set; }

        /// <summary>
        /// The database ID of the existing Multi Document (not the MD number).
        /// </summary>
        [DisplayName("Existing Multi Document Number")]
        public int? ExistingMultilinkId { get; set; }

        /// <summary>
        /// Database ID of the configuration item the document is for.
        /// </summary>
        [DisplayName("Configuration Item")]
        public int ConfigurationItemId { get; set; }

        [DisplayName("Configuration Item Edition")]
        public int? ConfigurationItemEditionId { get; set; }

        [DisplayName("NED")]
        [DataType(DataType.Date)]
        public DateTime? Ned { get; set; }

        [DisplayName("CIR")]
        public bool Cir { get; set; }

        public string GroupAbbreviation { get; set; }

        public string OwnerAbbreviation { get; set; }

        public int CurrentMeeting { get; set; }

        [DisplayName("National Code")]
        public string NationalCode { get; set; }

        public SelectList ConfigurationItems { get; set; }

        public SelectList ExistingMultiLinkNumbers { get; set; }
    }
}

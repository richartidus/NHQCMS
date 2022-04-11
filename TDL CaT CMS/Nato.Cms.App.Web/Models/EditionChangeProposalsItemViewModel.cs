using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;

namespace Nato.Cms.App.Web.Models
{
    // Viewmodel representing a change proposal which is available to associate with a Configuration Item Edition.
    public class EditionChangeProposalsItemViewModel
    {
        [DisplayName("Change Proposal Id")]
        public int Id { get; set; }

        [DisplayName("Change Proposal Number")]
        public string ChangeProposalNumber { get; set; }

        [DisplayName("Change Proposal Title")]
        public string ChangeProposalTitle { get; set; }

        [DisplayName("Section")]
        public string Section { get; set; }

        [DisplayName("Is Selected")]
        public bool IsSelected { get; set; }
    }
}
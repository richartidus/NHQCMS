using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;

namespace Nato.Cms.App.Web.Models
{
    // Viewmodel representing a Configuration Item Edition and list of available change proposals.
    public class EditionChangeProposalsViewModel
    {
        [DisplayName("Edition name")]
        public string EditionName { get; set; }

        [DisplayName("Edition Id")]
        public int Id { get; set; }

        [DisplayName("Configuration Item Id")]
        public int ConfigurationItemId { get; set; }

        public List<EditionChangeProposalsItemViewModel> ChangeProposals { get; set; }

        public EditionChangeProposalsViewModel()
        {
            ChangeProposals = new List<EditionChangeProposalsItemViewModel>();
        }
    }

}
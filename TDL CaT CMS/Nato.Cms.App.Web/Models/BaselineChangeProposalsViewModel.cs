using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;

namespace Nato.Cms.App.Web.Models
{
    public class BaselineChangeProposalsViewModel
    {
        [DisplayName("Edition name")]
        public string EditionName { get; set; }

        [DisplayName("Edition Id")]
        public int Id { get; set; }

        [DisplayName("Configuration Item Id")]
        public int ConfigurationItemId { get; set; }

        [DisplayName("Configuration Item Name")]
        public string ConfigurationItemName { get; set; }

        public int GroupId { get; set; }

        public List<EditionChangeProposalsItemViewModel> ChangeProposals { get; set; }

        public BaselineChangeProposalsViewModel()
        {
            ChangeProposals = new List<EditionChangeProposalsItemViewModel>();
        }

    }
}